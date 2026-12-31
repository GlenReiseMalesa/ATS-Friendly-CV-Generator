# ATS Friendly CV Generator

Write your CV in the browser and download it as a one-column PDF with real, selectable text and working links, so applicant tracking systems can read it.

Built with Blazor WebAssembly (.NET 8). There is no server: the CV is saved in the browser's localStorage, and the PDF is made in the browser with [pdfmake](https://pdfmake.github.io/docs/).

## Run it locally

```sh
cd "ATS Friendly CV Generator"
dotnet run
```

Then open http://localhost:5097. In Visual Studio, open `ATS Friendly CV Generator.sln` and press F5.

## Change the template

| To change | Edit |
| --- | --- |
| Sections, their order and wording | `Services/CvLayout.cs` (used by both the preview and the PDF) |
| Sizes and colours in the PDF | `Services/CvPdf.cs` |
| Sizes and colours in the preview | `wwwroot/css/cv.css` |

## Deploy to Cloudflare Workers

From GitHub, so that every push to `master` is deployed:

1. In the [Cloudflare dashboard](https://dash.cloudflare.com), go to **Workers & Pages** → **Create application** → **GitHub**, and select this repository.
2. Use these settings:
   - Project name: `ats-friendly-cv-generator` (must match `name` in `wrangler.jsonc`)
   - Production branch: `master`
   - Build command: `./build.sh`
   - Deploy command: `npx wrangler deploy`
   - Root directory: leave it as the repository root
3. Select **Save and Deploy**.

Or from your own computer, with the .NET 8 SDK and Node.js installed (use Git Bash on Windows):

```sh
./build.sh
npx wrangler login
npx wrangler deploy
```
