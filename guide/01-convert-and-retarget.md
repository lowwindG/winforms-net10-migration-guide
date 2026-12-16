# 01 · Convert and retarget (the manual path)

The goal of this chapter is a project that **builds** on .NET 10. Chapter 02 covers
making it **run** correctly. Commit after every numbered step, so any step can be undone.

The examples use the sample in `samples/before/EquipmentMonitor`.

## Step 1 — Retarget to .NET Framework 4.8 and update packages

In Visual Studio: project **Properties → Application → Target framework → .NET Framework 4.8**.
Build and run once. Then update NuGet packages to their newest versions that still support 4.8,
and build and run again. Fixing problems here is cheaper because the app still runs as before.

## Step 2 — Move `packages.config` to `PackageReference`

Right-click `packages.config` → **Migrate packages.config to PackageReference**.
Skip this step if the project has no `packages.config` (the sample has none).

## Step 3 — Replace the project file

Write a new SDK-style project file by hand. It is shorter than it looks, and writing it
yourself means you know every line in it. For the sample, the whole file is:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <RootNamespace>EquipmentMonitor</RootNamespace>
    <AssemblyName>EquipmentMonitor</AssemblyName>
    <PlatformTarget>x86</PlatformTarget>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

Notes:

- **Every `.cs` file in the folder and its subfolders is now compiled** (the SDK "globs"
  them). If the old project excluded some files, or the folder sits above other projects,
  remove or exclude those files now. A project at the root of a repository can silently
  pull in other projects' source.
- **Delete `Properties/AssemblyInfo.cs`**, or add `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`.
  Otherwise you get "duplicate attribute" errors. Move the version into `<Version>`.
- **Keep the old bitness** (`x86` here) until every native DLL is checked (chapter 02, trap 5).
- Turn `Nullable` and `ImplicitUsings` off for now. Switching them on is a separate job.

## Step 4 — Build and read the errors

Here is the **real output** from building the sample's original code against `net10.0-windows`
with only the project file changed (SDK 10.0.116):

```
EquipmentLink.cs(14,26): error CS1069: The type name 'SerialPort' could not be found in the
  namespace 'System.IO.Ports'. This type has been forwarded to assembly 'System.IO.Ports ...'
  Consider adding a reference to that assembly.
EquipmentLink.cs(51,52): error CS1069: The type name 'SerialDataReceivedEventArgs' ...
MainForm.Designer.cs(151,17): warning WFDEV006: 'MainMenu' is obsolete: '`MainMenu` is provided
  for binary compatibility with .NET Framework and is not intended to be used directly from
  your code. Use `MenuStrip` instead.'
MainForm.Designer.cs(...): warning WFDEV006: 'MenuItem' is obsolete ...   (×6)
MainForm.Designer.cs(...): warning WFDEV006: 'ContextMenu' is obsolete ...
```

Two errors and eight warnings. That looks like an easy afternoon. **It is not**:
fix only the errors and the app builds, starts, and then crashes as soon as the main
window is created. Chapter 02 explains why.

## Step 5 — Fix the errors

| Error | Fix |
|---|---|
| `CS1069 … System.IO.Ports` | `dotnet add package System.IO.Ports --version 10.0.16` (use the 10.0.x line to match .NET 10) |
| `System.Configuration` types missing (other apps) | `dotnet add package System.Configuration.ConfigurationManager` — in the sample it was not needed: the Windows Desktop framework already includes it |
| Registry, Event Log, WMI, other Windows-only APIs (other apps) | `dotnet add package Microsoft.Windows.Compatibility` as a bridge, then replace one by one |

## Step 6 — Treat every WFDEV006 warning as an error

Add this to the project file while migrating:

```xml
<WarningsAsErrors>$(WarningsAsErrors);WFDEV006</WarningsAsErrors>
```

Then replace the old controls. In the sample (`samples/after/EquipmentMonitor/MainForm.Designer.cs`):

| Old (.NET Framework) | New |
|---|---|
| `MainMenu` + `MenuItem` | `MenuStrip` + `ToolStripMenuItem` (`"-"` items become `ToolStripSeparator`) |
| `this.Menu = mainMenu;` | `this.Controls.Add(mainMenu); this.MainMenuStrip = mainMenu;` |
| `ContextMenu` | `ContextMenuStrip` |
| `listBox.ContextMenu = …` | `listBox.ContextMenuStrip = …` |
| `DataGrid` | `DataGridView` |
| `StatusBar` / `ToolBar` | `StatusStrip` / `ToolStrip` |

`MenuStrip` is a control that takes about 24 pixels at the top of the form, while `MainMenu`
sat outside the client area. Move hand-placed controls down (the sample shifts everything by 24
and makes the form 24 pixels taller), or dock a panel under the menu.

## Step 7 — Clean up the config file

`App.config` still works and is copied next to the program as `EquipmentMonitor.dll.config`.
Remove the `<startup><supportedRuntime …/></startup>` section: .NET ignores it, and the runtime
version now comes from the project file. `ConfigurationManager.AppSettings` and
`Settings.settings` keep working.

The sample now builds with 0 errors and 0 warnings. Next: [02 · "It compiles" is not "it works"](02-compiles-is-not-done.md).
