# Contributing to Atc.Wpf

Thanks for your interest in contributing! Atc.Wpf is part of the [ATC.Net](https://atc-net.github.io) family of open-source libraries. This file is a quick local pointer; the canonical contribution and coding guidelines live at the ATC umbrella site.

## 📚 Authoritative guidelines

- **[ATC contribution guidelines](https://atc-net.github.io/introduction/about-atc#how-to-contribute)** — what to expect from PRs, branch naming, etc.
- **[ATC coding guidelines](https://atc-net.github.io/introduction/about-atc#coding-guidelines)** — code style, naming, testing.
- **[Code of conduct](CODE_OF_CONDUCT.md)** — community standards.
- **[Security policy](SECURITY.md)** — how to report vulnerabilities.

## 🛠️ Getting started

```bash
git clone https://github.com/atc-net/atc-wpf.git
cd atc-wpf
dotnet build
dotnet test
dotnet run --project sample/Atc.Wpf.Sample
```

> Requires **.NET 10 Desktop Runtime** on Windows 10 or later.

## ✅ Before opening a PR

1. **Build clean in Release.** Release builds treat warnings as errors:
   ```bash
   dotnet build -c Release
   ```
2. **Run the affected test suites.** Microsoft Testing Platform requires `dotnet run`:
   ```bash
   dotnet run --project test/Atc.Wpf.Tests -c Release --no-build
   dotnet run --project test/Atc.Wpf.Controls.Tests -c Release --no-build
   # …etc per affected library
   ```
   See [`CLAUDE.md`](CLAUDE.md#testing) for the full list of test projects and per-project filter syntax.
3. **Add or update tests** for the change. Functional coverage is uneven across the libraries — new tests are always welcome.
4. **Update relevant readmes.** Each control may have a `[Control]_Readme.md` next to its source — update it if behaviour or properties change. See the **Control Readme Conventions** section in [`CLAUDE.md`](CLAUDE.md) for the discovery rules. After adding or moving a readme, run `pwsh tool/Update-ControlsToc.ps1` so it appears on the documentation site; the docs build fails while `docs/Controls/toc.yml` is out of date.
5. **Use Conventional Commits** for commit messages (e.g. `fix(controls): …`, `feat(theming): …`, `perf(layouts): …`, `docs(forms): …`). Don't edit `CHANGELOG.md` by hand: [release-please](https://github.com/googleapis/release-please) writes it from the commit messages when a release is cut.

## 🛡️ Public API compatibility

CI packs on every pull request and runs package validation against the last published release: it passes the newest `v*` tag as `PackageValidationBaselineVersion`, so a removed or changed public member fails the build and the baseline never has to be bumped by hand. To check locally, set the version of the latest release as an environment variable, as CI does (a `-p:` property would also override the empty baseline of a package that has not been released yet, see `src/Directory.Build.props`):

```powershell
$env:PackageValidationBaselineVersion = '5.3.0'   # the newest v* tag
dotnet pack -c Release
```

If a break is intentional, add `-p:GenerateCompatibilitySuppressionFile=true` to that command, review the generated `CompatibilitySuppressions.xml` next to the project, and commit it. Once the release with the break is tagged, delete the suppression files: they only apply to the old baseline, and package validation fails on a suppression that is no longer needed.

## 🧱 Project structure

The repo is organised as a four-tier control library:

```
src/
├── Atc.Wpf/                  # Core: MVVM glue, layouts, value converters
├── Atc.Wpf.Controls/         # Atomic controls (buttons, color, inputs, selectors, data display)
├── Atc.Wpf.Forms/            # Labelled form fields with validation
├── Atc.Wpf.Components/       # Composite components (dialogs, viewers, notifications, zoom, …)
├── Atc.Wpf.AppVersion/       # Update checks, update notice, Check for updates and About dialogs
├── Atc.Wpf.AppVersion.Azure/ # Azure Storage provider for the update checks
├── Atc.Wpf.Controls.Sample/  # Building blocks for the sample app (control explorer)
├── Atc.Wpf.Displays/         # Hardware display controls, chip emulators, display mirroring
├── Atc.Wpf.FontIcons/        # Font-icon rendering
├── Atc.Wpf.Theming/          # Light/dark theme infra + themed standard controls
├── Atc.Wpf.Network/          # Network scanner, discovery, diagnostics, TCP/UDP clients, VNC viewer
├── Atc.Wpf.Hardware/         # Hardware / system pickers with live device-state detection
├── Atc.Wpf.Testing/          # Test WPF views without a screen (StaRunner, OffScreenHost, …)
└── Atc.Wpf.UndoRedo/         # Undo/redo UI
sample/Atc.Wpf.Sample/        # Control explorer
test/                         # xUnit 3 / Microsoft Testing Platform tests
firmware/                     # Display mirroring: Python sender, Arduino library, protocol test vectors
```

All 14 libraries under `src/` share one version and are released together.

## 🆘 Need help?

- 🐛 **Bug reports / feature requests** → [GitHub Issues](https://github.com/atc-net/atc-wpf/issues)
- 💬 **Questions about ATC.Net in general** → [atc-net.github.io](https://atc-net.github.io)
