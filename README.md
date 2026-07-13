# Taj Muhammad - Blazor WebAssembly Portfolio

A premium, static, GitHub Pages-compatible portfolio website built with **.NET 9**, **Blazor WebAssembly Standalone**, **C#**, **Razor Components**, **Bootstrap 5**, and **CSS3**.

## Tech Stack

- .NET 9
- Blazor WebAssembly Standalone
- C#
- Razor Components
- Bootstrap 5
- CSS3
- Minimal JavaScript
- SVG/CSS animations
- GitHub Pages deployment

## Requirements

Install the .NET 9 SDK.

## Local Development

```bash
dotnet restore
dotnet build
dotnet run
```

Open the local URL shown in the terminal.

## Publish Locally

```bash
dotnet publish --configuration Release
```

The static output is generated under:

```text
bin/Release/net9.0/publish/wwwroot
```

## GitHub Pages Deployment

This project includes a ready-to-use workflow:

```text
.github/workflows/publish.yml
```

### Steps

1. Push the project to your GitHub repository.
2. Go to **Repository Settings**.
3. Open **Pages**.
4. Under **Build and deployment**, choose **GitHub Actions**.
5. Push to the `main` branch.
6. The workflow will build, publish, configure the correct base href, create `.nojekyll`, copy `index.html` to `404.html`, and deploy the static output.

## Repository Name Guidance

For a clean personal GitHub Pages URL, rename the repository to match your GitHub username:

```text
iamtajmk.github.io
```

Then the website URL will be:

```text
https://iamtajmk.github.io
```

If you keep another repository name, the workflow automatically sets the base path for project-site deployment.

## Replace Placeholder Assets

Replace these files with your real assets:

```text
wwwroot/images/profile/avatar-placeholder.png
wwwroot/images/profile/og-image.png
wwwroot/images/projects/hrms.png
wwwroot/images/projects/trackk.png
wwwroot/images/projects/legacy.png
wwwroot/images/certificates/certificate-1.png
wwwroot/images/certificates/certificate-2.png
wwwroot/images/certificates/certificate-3.png
wwwroot/resume/Taj_Muhammad_Resume.pdf
```

## Configure Personal Data

Update this file:

```text
Services/PortfolioDataService.cs
```

This contains:

- Name
- Role
- Email
- WhatsApp
- GitHub username
- Social links
- Skills
- Experience
- Projects
- Certificates
- Testimonials
- Blog placeholders

## Static Contact Form Options

The contact form currently uses FormSubmit:

```html
https://formsubmit.co/mktajmuhammad@gmail.com
```

You can replace it later with:

- `mailto:` link
- FormSubmit
- EmailJS

No backend is required.

## Build Commands

```bash
dotnet restore
dotnet build
dotnet publish
```
