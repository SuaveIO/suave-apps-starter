// The smallest app: a script with a value named `app`. Suave apps serves it.
#r "nuget: Suave"
open Suave
open Suave.Filters
open Suave.Operators
open Suave.Successful

let text (s : string) = OK s >=> Writers.setMimeType "text/plain; charset=utf-8"

let app : WebPart =
  choose [
    GET >=> path "/" >=> text "Hello from Suave apps! Try /hello/your-name"
    GET >=> pathScan "/hello/%s" (fun name -> text (sprintf "Hello, %s!" name)) ]
