# WinForms: .NET Framework → .NET 10, the field guide (free edition)

A practical, copy-paste guide for moving an **old Windows Forms app** from
.NET Framework 4.x to **.NET 10 (LTS, supported to November 2028)** — written for
the apps that run factories, labs and back offices: serial ports, vendor DLLs,
32-bit builds, settings files, and forms laid out by hand fifteen years ago.

> .NET 8 and .NET 9 went out of support on **2026-11-10**. If you are migrating now,
> target .NET 10.

## Why another guide?

Microsoft's docs now centre on the GitHub Copilot modernization agent. It is useful,
but it needs Visual Studio 2026 (or 2022 17.14.16+), a Copilot plan, Git and an
internet connection, and it can still leave you with an app that **builds but does not run**.
This guide is the manual path: every step is something you can check yourself,
with or without an AI agent.

## What is in the free edition

| Part | What you get |
|---|---|
| [00 · Pre-flight checklist](guide/00-preflight-checklist.md) | 20 questions that tell you how hard your migration will be, before you change a line |
| [01 · Convert and retarget](guide/01-convert-and-retarget.md) | The manual, step-by-step path from an old `.csproj` to an SDK-style `net10.0-windows` project |
| [02 · "It compiles" is not "it works"](guide/02-compiles-is-not-done.md) | Five traps the compiler will not catch, each with the fix |
| [samples/before](samples/before/EquipmentMonitor) | A small .NET Framework 4.8 serial-port monitor app (classic project format) |
| [samples/after](samples/after/EquipmentMonitor) | The same app on .NET 10, with every change commented |

## The sample app

`EquipmentMonitor` is a tiny shop-floor tool: it opens a COM port, sends commands,
logs replies to a text file, and remembers the last port in `Settings.settings`.
It uses `MainMenu`, `ContextMenu`, `System.IO.Ports`, `App.config` and an x86 build —
the usual suspects.

Build the "after" project:

```
cd samples/after/EquipmentMonitor
dotnet build
```

## What was checked, and what was not

- `samples/after` builds with the .NET 10 SDK (10.0.116): **0 errors, 0 warnings**.
- The C# code in `samples/before` compiles against the .NET Framework 4.8 reference
  assemblies. The classic `.csproj` file itself was not opened in Visual Studio.
- Both builds ran on Linux. **Neither app has been run on Windows yet**, and no form was
  opened in the Visual Studio designer. Treat the screenshots-free layout notes as untested
  until that is done.

## The full edition

The full edition covers what usually stops a migration halfway: 32-bit vendor DLLs
and COM/ActiveX controls, the out-of-process designer and third-party controls,
BinaryFormatter in `.resx` files, installers (`.vdproj`, ClickOnce → WiX/Inno Setup/MSIX),
moving shared libraries one at a time, and a review checklist for changes made by
an AI agent. *(Link to be added.)*

## License

- **Sample code** (`samples/`): [MIT License](LICENSE). Use it however you like, including in commercial projects.
- **Guide text** (README files and `guide/`): [CC BY-NC 4.0](LICENSE-docs). You may share and adapt it with credit, but not for commercial purposes.
