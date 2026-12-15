/// The page, built from Profile.fs.
module Page

open System.Net
open System.Text.RegularExpressions

let private enc (s : string) = WebUtility.HtmlEncode s

/// Only web and mail links: nothing that runs script.
let private safeLink (url : string) =
  url.StartsWith "https://" || url.StartsWith "http://" || url.StartsWith "mailto:"

/// A colour as CSS takes it: #rgb, #rrggbb, or a name.
let private colour (c : string) =
  if Regex.IsMatch(c, "^(#[0-9a-fA-F]{3}|#[0-9a-fA-F]{6}|[a-zA-Z]{3,20})$") then c else "#e8590c"

let private picture =
  if Profile.github = "" then ""
  else
    sprintf """<img class="avatar" src="https://github.com/%s.png?size=192" alt="" width="96" height="96">"""
      (enc (System.Uri.EscapeDataString Profile.github))

let private links =
  Profile.links
  |> List.filter (snd >> safeLink)
  |> List.map (fun (text, url) -> sprintf """<li><a href="%s" rel="me noopener">%s</a></li>""" (enc url) (enc text))
  |> String.concat "\n    "

let html =
  sprintf """<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>%s</title>
<meta name="description" content="%s">
<link rel="icon" href="/favicon.svg">
<style>
  :root { --accent: %s; --bg: #faf8f5; --card: #ffffff; --text: #1d1b18; --muted: #6b6560; }
  @media (prefers-color-scheme: dark) {
    :root { --bg: #161412; --card: #211e1b; --text: #f2eee9; --muted: #a39d96; }
  }
  * { box-sizing: border-box; }
  body { margin: 0; min-height: 100vh; display: grid; place-items: center; padding: 48px 20px;
         background: var(--bg); color: var(--text); font: 16px/1.5 system-ui, -apple-system, "Segoe UI", sans-serif; }
  main { width: 100%%; max-width: 440px; text-align: center; }
  .avatar { border-radius: 50%%; border: 3px solid var(--accent); }
  h1 { font-size: 26px; margin: 16px 0 4px; letter-spacing: -0.01em; }
  p { color: var(--muted); margin: 0 0 28px; }
  ul { list-style: none; padding: 0; margin: 0; display: grid; gap: 12px; }
  a { display: block; padding: 14px 18px; border-radius: 12px; background: var(--card); color: var(--text);
      text-decoration: none; font-weight: 600; border: 2px solid transparent; box-shadow: 0 1px 3px rgb(0 0 0 / 0.08);
      transition: border-color .15s, transform .15s; }
  a:hover, a:focus-visible { border-color: var(--accent); transform: translateY(-1px); outline: none; }
  footer { margin-top: 36px; font-size: 13px; color: var(--muted); }
  footer a { display: inline; padding: 0; background: none; box-shadow: none; border: 0; color: var(--accent); font-weight: 500; }
</style>
</head>
<body>
<main>
  %s
  <h1>%s</h1>
  <p>%s</p>
  <ul>
    %s
  </ul>
  <footer>Made with <a href="https://suave.io">Suave</a>, hosted on <a href="https://suaveapps.com">Suave apps</a></footer>
</main>
</body>
</html>
"""
    (enc Profile.name) (enc Profile.bio) (colour Profile.accent) picture (enc Profile.name) (enc Profile.bio) links

/// A round favicon in the page's colour.
let favicon =
  sprintf """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><circle cx="16" cy="16" r="14" fill="%s"/></svg>"""
    (colour Profile.accent)
