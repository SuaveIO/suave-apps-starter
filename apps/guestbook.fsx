// A guestbook: visitors leave a line, kept in the app's key-value store.
// Suave.Hosting (the store) is provided by Suave apps.
#r "nuget: Suave"
open System
open System.Collections.Concurrent
open System.Net
open System.Text.Json
open System.Text.RegularExpressions
open Suave
open Suave.Filters
open Suave.Operators
open Suave.Hosting

/// How much is kept, so the book stays small and tidy.
let maxEntries = 100
let maxName = 40
let maxMessage = 280

type Entry = { name : string; message : string; at : DateTime }

/// Newest first: keys sort by the time left until the end of time.
let keyOf (at : DateTime) = sprintf "entry/%019d" (DateTime.MaxValue.Ticks - at.Ticks)

let entries () = async {
  let! keys = Kv.keys "entry/"
  let! values = keys |> List.truncate maxEntries |> List.map Kv.get |> Async.Sequential
  return values |> Array.choose id |> Array.map JsonSerializer.Deserialize<Entry> |> List.ofArray }

/// Drops the oldest entries past `maxEntries`.
let trim () = async {
  let! keys = Kv.keys "entry/"
  for key in keys |> List.skip (min keys.Length maxEntries) do
    let! _ = Kv.delete key
    () }

let enc (s : string) = WebUtility.HtmlEncode s

let page (notice : string) (entries : Entry list) =
  let items =
    if entries.IsEmpty then "<li class=\"empty\">No one has signed yet. Be the first!</li>"
    else
      entries
      |> List.map (fun e ->
        sprintf "<li><p>%s</p><small>%s · %s UTC</small></li>" (enc e.message) (enc e.name) (e.at.ToString "yyyy-MM-dd HH:mm"))
      |> String.concat "\n"
  sprintf """<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Guestbook</title>
<style>
  :root { --accent: #e8590c; --bg: #faf8f5; --card: #fff; --text: #1d1b18; --muted: #6b6560; --line: #e7e2dc; }
  @media (prefers-color-scheme: dark) { :root { --bg: #161412; --card: #211e1b; --text: #f2eee9; --muted: #a39d96; --line: #35302b; } }
  body { margin: 0; background: var(--bg); color: var(--text); font: 16px/1.5 system-ui, sans-serif; }
  main { max-width: 560px; margin: 0 auto; padding: 48px 20px; }
  h1 { margin: 0 0 4px; } .sub { color: var(--muted); margin: 0 0 24px; }
  form { display: grid; gap: 10px; background: var(--card); padding: 18px; border-radius: 12px; border: 1px solid var(--line); }
  input, textarea { font: inherit; padding: 10px 12px; border-radius: 8px; border: 1px solid var(--line); background: var(--bg); color: var(--text); }
  textarea { min-height: 80px; resize: vertical; }
  button { font: inherit; font-weight: 600; padding: 10px; border: 0; border-radius: 8px; background: var(--accent); color: #fff; cursor: pointer; }
  .trap { position: absolute; left: -10000px; }
  .notice { color: var(--accent); font-weight: 600; margin: 12px 0 0; }
  ul { list-style: none; padding: 0; margin: 28px 0 0; }
  li { padding: 14px 0; border-bottom: 1px solid var(--line); } li p { margin: 0; white-space: pre-wrap; overflow-wrap: anywhere; }
  small, .empty { color: var(--muted); }
</style></head>
<body><main>
<h1>Guestbook</h1>
<p class="sub">Leave a line. The newest %d are kept.</p>
<form method="post" action="/">
  <input name="name" placeholder="Your name" maxlength="%d" required>
  <textarea name="message" placeholder="Your message (no links)" maxlength="%d" required></textarea>
  <input class="trap" name="website" tabindex="-1" autocomplete="off" aria-hidden="true">
  <button>Sign the guestbook</button>
</form>
%s
<ul>%s</ul>
</main></body></html>"""
    maxEntries maxName maxMessage
    (if notice = "" then "" else sprintf "<p class=\"notice\">%s</p>" (enc notice)) items

let html (s : string) = Successful.OK s >=> Writers.setMimeType "text/html; charset=utf-8"

let show (notice : string) : WebPart = fun ctx -> async {
  let! all = entries ()
  return! html (page notice all) ctx }

/// When each address last signed: one entry per address every 20 seconds.
let lastSigned = ConcurrentDictionary<string, DateTime>()

let clientOf (ctx : HttpContext) =
  match ctx.request.header "x-forwarded-for" with
  | Choice1Of2 forwarded -> forwarded.Split(',').[0].Trim()
  | _ -> string ctx.connection.ipAddr

let field (name : string) (r : HttpRequest) =
  match r.formData name with Choice1Of2 v -> v.Trim() | _ -> ""

let sign : WebPart = fun ctx -> async {
  let r = ctx.request
  let name, message = field "name" r, field "message" r
  let client = clientOf ctx
  let now = DateTime.UtcNow
  if field "website" r <> "" then
    // Filled in by a bot, not a person: thank it and keep nothing.
    return! Redirection.FOUND "/" ctx
  elif name = "" || message = "" then return! show "Write your name and a message." ctx
  elif name.Length > maxName || message.Length > maxMessage then
    return! show (sprintf "Names are up to %d characters, messages up to %d." maxName maxMessage) ctx
  elif Regex.IsMatch(message + " " + name, @"https?://|www\.|\[url", RegexOptions.IgnoreCase) then
    return! show "No links, please." ctx
  else
    match lastSigned.TryGetValue client with
    | true, last when now - last < TimeSpan.FromSeconds 20. -> return! show "Thanks! Wait a little before signing again." ctx
    | _ ->
      if lastSigned.Count > 10000 then lastSigned.Clear()
      lastSigned.[client] <- now
      do! Kv.set (keyOf now) (JsonSerializer.Serialize { name = name; message = message; at = now })
      do! trim ()
      // Back to the page with a GET, so reloading it does not sign again.
      return! Redirection.FOUND "/" ctx }

let app : WebPart =
  choose [
    GET >=> path "/" >=> show ""
    POST >=> path "/" >=> sign
    RequestErrors.NOT_FOUND "Not here. The guestbook is at /" ]
