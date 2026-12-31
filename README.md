# Island Desk

A small Dynamic Island-style floating widget for Windows, written in C# with WPF in a single file (`IslandDesk.cs`). It sits at the top centre of the screen, always on top, with no taskbar icon.

## What it does

- Compact pill showing the current time and status; click it to expand, click again (or press `Esc`) to collapse.
- Focus timer with 5, 15, 25 and 50 minute presets — Start / Pause / Resume / Reset, with a sound and auto-expand when it finishes.
- Media controls: Previous, Play / Pause and Next, sent as Windows media keys so they work with whatever player is running.
- Drag the pill to move it anywhere on screen. Right-click (or the `×` button when expanded) closes it.

## Run it

Windows only (WPF + `user32.dll` media keys).

**Prebuilt:** `IslandDesk.zip` in this repo contains a ready-to-run build — unzip it and run the executable inside.

**From source:** you need the .NET Framework developer tools / Visual Studio with the desktop (WPF) workload. Compile the single file against the WPF assemblies, for example from a Developer Command Prompt:

```bat
csc /target:winexe /out:IslandDesk.exe ^
  /reference:PresentationFramework.dll ^
  /reference:PresentationCore.dll ^
  /reference:WindowsBase.dll ^
  /reference:System.Xaml.dll ^
  IslandDesk.cs
IslandDesk.exe
```

Or create a new WPF App project in Visual Studio, replace its code with `IslandDesk.cs` (remove the generated `MainWindow`/`App` files), and run it.

There is a small built-in self-check: `IslandDesk.exe --test` exercises the timer start/pause/finish logic and exits with code 0 if it passes.

## Notes

- Everything — window, layout, animation, timer, media keys — is in the one `IslandDesk.cs` file; there are no other dependencies.
- The widget is transparent and topmost by design; it does not appear in the taskbar.
