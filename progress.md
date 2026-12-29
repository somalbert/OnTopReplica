# Project Progress

## Project Overview
- OnTopReplica 5.0 (WinForms, .NET 8) built as a new copy in `CHATGPT ONTOP` from the existing OnTopReplica 4.0 codebase (`..\OnTopReplica`).
- Goal: evolve from single-window clone utility into a desktop overlay manager (multi-replica, control center, workspaces, snapping, appearance controls).

## Current Status
- v5.0 source implemented and builds successfully (`dotnet build src\OnTopReplica.App\OnTopReplica.App.csproj -c Debug`).
- Latest runtime error from `%LocalAppData%\OnTopReplica\last-error.txt` (2026-12-30 00:32:08, `TargetParameterCountException: Parameter count mismatch`) was traced and fixed in source; build verified. Manual runtime re-test still pending.
- Original `..\OnTopReplica` project was not modified (one accidental edit was reverted immediately).

## Completed
- Copied clean source (no bin/obj) into this workspace and bumped app to version 5.0.0.
- Core model extensions (`src/OnTopReplica.Core/Models/AppSettings.cs`): replica appearance/layout fields (`RoundedCorners`, `BorderColor`, `ShowHoverControls`, `MonitorDevice`, z-order), workspace model (`Workspace`), new settings (`RestoreWorkspaceOnLaunch`, `SnapToEdges`, hotkeys for new replica/control center, accent/default appearance).
- DWM appearance helpers (`src/OnTopReplica.Core/Native/DwmApi.cs`): rounded corners and border color attributes + color parsing.
- Multi-replica management (`src/OnTopReplica.App/ReplicaManager.cs`): tracks live replicas, shared settings/log store, spawn replica windows, capture/save/restore workspaces, startup-with-Windows registry toggle.
- Main replica window upgrades (`src/OnTopReplica.App/MainForm.cs`): multi-replica spawning, control-center entry points, workspace menu (save/restore), edge/replica snapping via `WM_MOVING`, rounded-corner/border appearance apply, hover control bar for borderless mode, per-replica independent state, workspace-aware startup restore, tray/menu updates, new hotkeys (`Ctrl+Alt+N` new replica, `Ctrl+Alt+O` control center).
- Modern control center (`src/OnTopReplica.App/ControlCenterForm.cs`): lists active replicas and provides show/hide/close/new, opacity, click-through, borderless, always-on-top, source selection/foreground clone, crop/clear, fullscreen, quick snap positions, workspace save/restore.
- Options/startup (`src/OnTopReplica.App/Dialogs.cs`, `MainForm.OpenOptions`): Start with Windows, restore workspace on launch, snap toggle, rounded corners, hover controls, new hotkey bindings.
- Program/bootstrap (`src/OnTopReplica.App/Program.cs`): v5 startup, manager init, workspace restore flag handling.
- About/metadata updated (`Dialogs.cs`, `OnTopReplica.App.csproj`).
- Fixed `TargetParameterCountException` crash from `ReplicaManager.RefreshControlCenter()` (`src/OnTopReplica.App/ReplicaManager.cs:58`): `BeginInvoke(_controlCenter.RefreshList)` passed a `void RefreshList(bool preserveSelection = false)` method group, which was marshaled as a delegate expecting 1 arg but invoked with 0. Replaced with `BeginInvoke(new Action(() => _controlCenter.RefreshList()))`.

## In Progress
- Manual runtime validation on Windows desktop (UI/thumbnail behavior not executed in this session).

## Pending
- Per-replica refresh/pause controls and CPU/memory diagnostics (not implemented; needs careful DWM/UX design).
- More advanced P2 items: transparency gradient, mouse-follow mode, richer layout presets/grid arranger, per-monitor auto-reposition policy beyond current screen-clamp/snap.
- Optional: add a dedicated CLI flag for workspace selection/name (currently restores last workspace / `--restore-workspace`).

## Issues and Blockers
- Build emits pre-existing warnings (CS0108 RegionDialog.Region, CS8600 nullability, CS0649 unused `_components`, WFAC010 manifest DPI setting). No new errors.
- `%LocalAppData%\OnTopReplica\ontopreplica.log` also contains older 2026-12-29 `InvalidOperationException` entries from `MainForm.UpdateHoverBar()` ("Form that is already visible cannot be displayed as a modal dialog box"); that symbol is not present in current source, so those appear historical (from an older build) rather than current.
- No automated UI/runtime tests were run; DWM thumbnail behavior requires interactive Windows validation.

## Important Decisions
- Preserved the existing DWM thumbnail architecture (no custom capture/render pipeline).
- Implemented multi-replica as multiple `MainForm` instances in one process (shared settings/store/log) instead of a risky full rewrite.
- Did not modify the original `..\OnTopReplica` source; created the v5 copy in this workspace.

## Next Steps
1. Run the app and verify: create 2+ replicas, independent opacity/click-through/crop, control center actions, workspace save/restore.
2. Verify startup integration (`Start with Windows`) and `--restore-workspace` launch behavior.
3. Tune hover controls/snap UX after manual smoke test; then address remaining build warnings if desired.




