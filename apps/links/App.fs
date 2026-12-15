/// The app Suave apps serves: the page, and its icon.
module App

open Suave
open Suave.Filters
open Suave.Operators

let app : WebPart =
  choose [
    GET >=> path "/" >=> Successful.OK Page.html >=> Writers.setMimeType "text/html; charset=utf-8"
    GET >=> path "/favicon.svg" >=> Successful.OK Page.favicon >=> Writers.setMimeType "image/svg+xml"
      >=> Writers.setHeader "Cache-Control" "public, max-age=86400"
    RequestErrors.NOT_FOUND "Not here. The page is at /" ]
