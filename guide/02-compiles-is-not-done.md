# 02 · "It compiles" is not "it works"

Five problems that do not show up as build errors. Each one is in the sample app.

## Trap 1 — Old menu controls build, then throw at run time

On .NET 10, `MainMenu`, `MenuItem`, `ContextMenu`, `DataGrid`, `StatusBar` and `ToolBar` exist
again, but only so that old .NET Framework DLLs can still load. Their constructors throw
`PlatformNotSupportedException` (see the `MainMenu` source on source.dot.net), and the build only
shows warning **WFDEV006**. A form that creates one crashes inside `InitializeComponent()`.

**Fix:** chapter 01, step 6. Make WFDEV006 an error so none can slip through.

**Also check DLLs you do not build yourself.** A vendor DLL compiled for .NET Framework that
creates a `ContextMenu` internally will load fine and fail when that code runs. Search its
types with a decompiler (ILSpy, dotPeek) for `System.Windows.Forms.MainMenu`,
`ContextMenu`, `DataGrid`, `StatusBar`, `ToolBar`.

## Trap 2 — The default font changed, so hand-made layouts break

.NET Framework forms default to **Microsoft Sans Serif 8.25pt**. .NET Core 3.0 and later
default to **Segoe UI 9pt**. Text gets wider and taller; labels overlap text boxes, buttons
clip their captions, and fixed-size forms cut off their bottom row.

**Fix (sample `Program.cs`):** pin the old font first, then modernise later as a separate change.

```csharp
Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f)); // before any form is created
```

Microsoft's WinForms upgrade page also tells you to check forms and custom controls for
layout differences caused by the font change.

## Trap 3 — High-DPI behaviour is different

A .NET Framework app with no DPI settings ran "DPI unaware": on a 150% screen Windows
stretched it (blurry, but in proportion). A .NET app chooses a DPI mode at start-up, and
forms laid out at 96 DPI with absolute positions can end up misaligned.

**Fix (sample `Program.cs`):** set the mode explicitly, then test on a 100% and a 150% display.

```csharp
Application.SetHighDpiMode(HighDpiMode.SystemAware);
```

If forms still look wrong, try `HighDpiMode.DpiUnaware` to get the old stretched behaviour back,
then fix forms one by one.

## Trap 4 — Things that moved out of the framework fail late

`System.IO.Ports` (serial ports) is a NuGet package now. The compiler catches it in your own
code, but **not** in a .NET Framework DLL you reference: that DLL loads and fails with
`FileNotFoundException` or `TypeLoadException` the first time it opens a port.

**Fix:** add the package to the application project even if only a referenced DLL uses it,
and exercise every hardware code path (connect, send, receive, disconnect, cable unplugged)
before calling the migration done.

## Trap 5 — 32-bit DLLs, and the designer that runs in another process

The sample keeps `<PlatformTarget>x86</PlatformTarget>` because shop-floor apps often load
32-bit vendor DLLs. Switching to x64 or AnyCPU makes those fail with `BadImageFormatException`
at run time, not at build time.

The Visual Studio designer is also different: for .NET projects it runs in a separate process
(`DesignToolsServer.exe`). Custom controls with their own designers or property editors, and
some third-party controls, need versions written for that model. If a form will not open in the
designer, the cause is usually one of those controls, not your code.

**Fix:** list every native or vendor DLL (checklist questions 7–9) and keep x86 until each one
is replaced or confirmed. The full edition covers running a 32-bit DLL in a small helper process
so the main app can move to 64-bit.

---

## Before you call it done

- [ ] Every form opens in the Visual Studio designer.
- [ ] Every form opens at run time at 100% and 150% display scaling.
- [ ] Every hardware path was exercised with the real device (or a simulator).
- [ ] The old and new builds ran side by side on the same scenarios, and their outputs match
      (screen values, logs, saved files, data sent to devices).
- [ ] Settings are saved and read back after a restart.
- [ ] The installer installs the .NET 10 Desktop Runtime, or the app is published self-contained.
- [ ] Logs from a full shift (or a full test run) show no new exceptions.
