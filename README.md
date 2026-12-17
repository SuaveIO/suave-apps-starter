# Suave apps starter

Three small web apps in F#, ready to fork and deploy to [Suave apps](https://suaveapps.com), the hosting for [Suave](https://suave.io) web apps.

[![Deploy to Suave apps](.github/deploy-button.svg)](https://suaveapps.com/deploy?repo=SuaveIO/suave-apps-starter)

The button deploys the three apps to your Suave apps account in one click, after signing in with GitHub. You can edit them in the dashboard. To deploy from your own copy instead, follow the steps below; linking your copy takes the apps over.

| App | What it is | File |
|---|---|---|
| **links** | Your own links page: a picture, a line about you, your links. | [`apps/links/`](apps/links) |
| **hello** | The smallest app there is. | [`apps/hello.fsx`](apps/hello.fsx) |
| **guestbook** | Visitors leave a line, kept in the app's storage. | [`apps/guestbook.fsx`](apps/guestbook.fsx) |

## Deploy it

1. **Fork** this repository, or use it as a template.
2. **Sign in** at [suaveapps.com](https://suaveapps.com) with GitHub.
3. On the dashboard's [GitHub](https://suaveapps.com/github) page, **install the GitHub App** on your account and choose your copy of the repository.
4. **Link** the repository there. Its apps are found and deployed, each at its own address, over HTTPS.

From then on, every push to the default branch deploys the apps it changed. Each commit gets a *Suave apps* check on GitHub with the addresses, or the build errors at their lines.

## Make the links page yours

Edit [`apps/links/Profile.fs`](apps/links/Profile.fs): your name, a line about you, your GitHub login for the picture, your links and a colour. Push, and your page is live a few seconds later. You can do it all in GitHub's editor.

To give it a nicer address, change it in the app's **Settings** on the dashboard (for example `ada.suave.run`). On the Hobby plan you can also connect your own domain.

## How it fits together

- **Apps live in `apps/`.** Every `<name>.fsx` there is a script app called `<name>`. Every `<name>/` folder holding one `.fsproj` is a project app called `<name>`. You can choose another folder on the GitHub page.
- **An app is a value named `app` of type `WebPart`.** Suave apps serves it: there is no `startWebServer` and no port to pick. Everything else is plain [Suave](https://suave.io/docs/).
- **Storage and secrets.** The guestbook keeps its entries with `Kv` from `Suave.Hosting`, the key-value store every app has. API keys go in the app's **Secrets** tab and are read with `Secrets.get`. `Suave.Hosting` is provided on Suave apps. Outside it, use plain Suave, or keep data in memory.
- **Free plan.** The three apps here fit the Free plan, which runs 3 apps. Hobby runs 25 and adds custom domains, and a preview of every pull request.

Add an app by adding a file or folder to `apps/` and pushing. To drop one, delete it here, then delete the app on the dashboard.

## Run the links page on your machine

```sh
cd apps/links
dotnet build
```

To serve it locally, add a `Program.fs` after `App.fs` with `Suave.Web.startWebServer Suave.Web.defaultConfig App.app` and run it with `dotnet run`. Don't commit that file: on Suave apps the platform starts the server.

## More apps

- [Suave shop](https://github.com/SuaveIO/suave-shop): an online shop with Stripe Checkout, stock kept in the app's SQL database, and pictures in your own bucket. It deploys in one click too.

## More

- [Docs](https://suaveapps.com/docs): writing, deploying and running apps.
- [Suave documentation](https://suave.io/docs/).

Licensed under the [MIT license](LICENSE). Your copy is yours: change anything.
