## Summary

Adds **OnTopReplica 4.0**, a .NET 8 rebuild of the app, alongside the legacy
.NET Framework 4.7 codebase (kept intact for upstream sync). This addresses
two long-standing roadmap items from the README: **stored scenarios** and
**High DPI support**.

## Changes

- **`src/OnTopReplica.App`** — WinForms UI: clone window (tool window,
  always-on-top), tray, window picker, drag-to-crop + numeric region editor
  with saved regions, **scenes** (full setup snapshots), click forwarding
  (child-window aware), click-through with hover dimming, group-switch mode,
  borderless drag/resize, fullscreen modes, configurable hotkeys
  (`Ctrl+Alt+T/C/H`), position lock, opacity.
- **`src/OnTopReplica.Core`** — direct `dwmapi` P/Invoke
  (`DwmThumbnailManager`, no WindowsFormsAero dependency), JSON
  settings/scenes store with corrupt-file backup, physical-pixel geometry,
  hotkey parsing, capped logging, CLI options.
- **`tests/OnTopReplica.Tests`** — xUnit suite (33 tests): geometry,
  settings stores, hotkey parsing, logging, keeper state machine.
- **CI** — GitHub Actions workflow (`.github/workflows/build.yml`): test +
  publish `win-x64` artifact on push/PR.
- **`CHANGELOG.md`** documenting the 4.0 changes, `Docs/ARCHITECTURE.md`,
  issue templates; README updated with a “What's new in 4.0 vs. the
  original” comparison.

## Notes

- Thumbnail registration deliberately matches the original app's parameters
  (`fVisible`, opacity 255, `fSourceClientAreaOnly=true`) and is re-applied
  only on resize/source-size change. The source window is never manipulated.
- Requirements move from .NET Framework 4.7 / Vista+ to **.NET 8 / Windows
  10+** (self-contained publish also supported).
- Known limitation (same as upstream): browsers pause frame production for
  fully occluded windows; see the README note about
  `widget.windows.window_occlusion_tracking.enabled`.

## Testing

- `dotnet test OnTopReplica.Net8.slnx -c Release` — 33/33 passed.
- `dotnet publish src/OnTopReplica.App/OnTopReplica.App.csproj -c Release -r win-x64`
  builds cleanly.
- Manual: clone windows (incl. browser video), crop, scenes, click-through/
  forwarding, hotkeys, fullscreen modes verified on Windows 11 @125% scaling.
