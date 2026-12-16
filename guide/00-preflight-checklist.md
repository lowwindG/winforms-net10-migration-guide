# 00 · Pre-flight checklist

Answer these before you touch the project. Each "yes" in the right-hand column is
extra work; count them to estimate the size of the job.

## Project and build

| # | Question | Extra work if… |
|---|---|---|
| 1 | Which .NET Framework version does each project target? | below 4.7.2 (retarget first) |
| 2 | Does the `.csproj` start with `<Project Sdk="Microsoft.NET.Sdk">`? | no (needs conversion) |
| 3 | Is there a `packages.config` file? | yes (move to `PackageReference`) |
| 4 | Is the build x86 only, or does "Prefer 32-bit" matter? | yes (check every native DLL) |
| 5 | Is the source in Git (or any version control)? | no (set it up first) |
| 6 | Does the solution build cleanly today, with no warnings you ignore? | no |

## Dependencies

| # | Question | Extra work if… |
|---|---|---|
| 7 | Do you reference DLLs from a vendor (PLC, scanner, camera, printer, card reader)? | yes |
| 8 | Do you have the source code or a .NET (Core/5+) build for each of them? | no |
| 9 | Do you use COM or ActiveX controls (`.ocx`, `AxInterop.*`)? | yes |
| 10 | Do you use third-party UI suites (DevExpress, Telerik, ComponentOne, Infragistics…)? | yes (check their .NET 10 version and licence) |
| 11 | Do you use Crystal Reports, ReportViewer or Office Interop? | yes |
| 12 | Any NuGet package last updated before 2019? | yes |

## Code

| # | Question | Extra work if… |
|---|---|---|
| 13 | `MainMenu`, `ContextMenu`, `DataGrid`, `StatusBar`, `ToolBar` in any form? | yes (they throw at run time on .NET 10) |
| 14 | `BinaryFormatter`, or custom objects stored in `.resx` files, clipboard or drag-and-drop? | yes |
| 15 | WCF services or clients, .NET Remoting, `AppDomain.CreateDomain`? | yes |
| 16 | `System.Web` (outside a web project), `System.EnterpriseServices`, Workflow Foundation? | yes |
| 17 | Custom controls with their own designer or property editor (`UITypeEditor`)? | yes |
| 18 | Forms laid out with absolute positions and fixed sizes? | yes (font and DPI changes will show) |

## Shipping

| # | Question | Extra work if… |
|---|---|---|
| 19 | How is it installed: ClickOnce, Visual Studio Installer Project (`.vdproj`), WiX, Inno Setup, xcopy? | ClickOnce or `.vdproj` |
| 20 | Can you install the .NET 10 Desktop Runtime on the target PCs, or must the app carry it (self-contained)? | locked-down or offline PCs |

**Rule of thumb from this guide:** 0–3 "extra work" answers is a weekend; 4–8 needs a plan;
more than 8, migrate the libraries one at a time (full edition, chapter on incremental migration).
This rule of thumb is the author's estimate, not measured data.
