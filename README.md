# OnTopReplica 5.0

**A real-time always-on-top "replica" of a window of your choice, for Windows 10/11.**

OnTopReplica shows a live thumbnail clone of any window and keeps it always on top, using native DWM thumbnails (no custom capture pipeline). Version 5.0 builds on the 4.0 .NET 8 rebuild and turns it into a lightweight desktop overlay manager.

> 4.0 remains available on its branch/tag (`v4.0.0` / `v4-push`) so both versions can be built and tried.

## What's new in 5.0

### New functions
- **Multiple independent replicas**: open several clone windows at once (`Ctrl+Alt+N` or menu). Each replica has its own source, crop, opacity, click-through, borderless/fullscreen, and position state.
- **Control Center**: manage active replicas from one dashboard (`Ctrl+Alt+O` or menu/tray). Controls include show/hide, close, new replica, select source, clone foreground, opacity, click-through, borderless, always-on-top, crop/clear crop, fullscreen, quick position, and workspace save/restore.
- **Workspaces**: save the current set of replicas as a named workspace and restore it later. The last workspace can also be restored on launch.
- **Smart edge snapping**: while moving a replica, it snaps to screen working-area edges and to other replica windows (toggleable).
- **Group window cycling**: cycle through windows selected in Group Switch mode with a hotkey (`Ctrl+Alt+G`).
- **Startup restore option**: optional Windows startup launch and optional workspace restore on launch.

### UI / behavior changes
- Reorganized right-click/tray menus (grouped by Source / View / Behavior / Scenes & Workspaces / App) and removed duplicate settings entries from the context menu.
- Control Center redesigned with a modern card layout, clearer sectioning, and scrollable controls.
- Rounded-corner/border appearance support (DWM attributes, Windows 11).

### New / updated settings
- `RestoreWorkspaceOnLaunch` - restore last workspace when the app starts.
- `SnapToEdges` - snap replicas to screen edges and other replicas while moving.
- `ClickThroughOpacity` - opacity used when the mouse is over a click-through replica (controllable from Options and Control Center).
- `HotkeyNewReplica` - default `Ctrl+Alt+N`.
- `HotkeyControlCenter` - default `Ctrl+Alt+O`.
- `HotkeyCycleGroup` - default `Ctrl+Alt+G`.
- `RoundedCornersDefault` - enable rounded corners (Windows 11 DWM).
- `StartWithWindows` - launch OnTopReplica at Windows sign-in.
- Workspace storage (`Workspaces`, `LastWorkspace`) in settings.

## Existing features (from 4.0)

- Clone any window and keep it always-on-top (DWM thumbnails)
- Crop a sub-region (drag on clone, numeric region editor, saved regions)
- Scenes (save/recall source, geometry, opacity, click-through, crop, borderless, aspect lock)
- Auto-resize / fit presets and fullscreen modes (Standard / Fullscreen / All screens)
- Position lock (corners/center)
- Adjustable opacity
- Click forwarding
- Click-through overlay
- Group switch mode (clone least-recently-used window in a selected group)
- Borderless move/resize
- Global hotkeys
- Tray icon and window list
- Command-line options

## Hotkeys (defaults)

| Action | Default |
|---|---|
| Show / hide | `Ctrl+Alt+T` |
| Clone foreground window | `Ctrl+Alt+C` |
| Toggle click-through | `Ctrl+Alt+H` |
| New replica window | `Ctrl+Alt+N` |
| Open Control Center | `Ctrl+Alt+O` |
| Cycle group window | `Ctrl+Alt+G` |

Hotkeys can be changed in **Options**.

## Requirements

- Windows 10 or 11 (DWM thumbnails)
- .NET 8 Desktop runtime (framework-dependent build) or a self-contained publish

## Build / run

```powershell
dotnet build src/OnTopReplica.App/OnTopReplica.App.csproj -c Release
dotnet publish src/OnTopReplica.App/OnTopReplica.App.csproj -c Release -r win-x64 -o publish
# self-contained:
dotnet publish src/OnTopReplica.App/OnTopReplica.App.csproj -c Release -r win-x64 --self-contained true -o publish
```

## Usage

1. Run `OnTopReplica.exe`.
2. Right-click the clone window (or tray icon) -> **Select a window...** (or use `Ctrl+Alt+C` on the target).
3. Use the context menu or **Control Center** for opacity, crop, click-through, position, workspaces, and replicas.
4. For multiple overlays, use **New replica window** and arrange/snap them as needed.

Settings/workspaces are stored in `%LocalAppData%\OnTopReplica\settings.json`; diagnostics in `%LocalAppData%\OnTopReplica\ontopreplica.log`.

## Project layout

| Path | Contents |
|---|---|
| `src/OnTopReplica.App` | WinForms UI (replica windows, control center, menus, dialogs, tray) |
| `src/OnTopReplica.Core` | Core: DWM thumbnail manager, settings/workspaces, geometry, hotkey parsing, logging |
| `tests/OnTopReplica.Tests` | xUnit unit tests |
| `Docs/` | Architecture notes |

## Version history

- **5.0** - Multi-replica manager, Control Center, workspaces, edge snapping, cycle-group hotkey, controllable click-through hover opacity, startup/workspace restore options, menu/UI refresh.
- **4.0** - .NET 8 rebuild of the original OnTopReplica (DWM thumbnail cloning, scenes, crop, hotkeys, CLI, tray).

## License / credits

**OnTopReplica** is licensed under the [MS-RL (Microsoft Reciprocal License)](LICENSE).

Original project by **Lorenz Cuno Klopfenstein**: [LorenzCK/OnTopReplica](https://github.com/LorenzCK/OnTopReplica).
This 5.0 branch builds on the 4.0 .NET 8 rebuild and keeps 4.0 available for reference/builds.
