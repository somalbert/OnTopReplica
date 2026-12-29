using OnTopReplica.Core.Models;
using OnTopReplica.Core.Services;

namespace OnTopReplica.App;

/// <summary>Tracks live replica windows and owns shared app-level actions (workspace, spawn, control center).</summary>
static class ReplicaManager {
    static readonly List<MainForm> _replicas = new();
    static ControlCenterForm? _controlCenter;
    static readonly object _gate = new();

    public static IReadOnlyList<MainForm> Replicas { get { lock (_gate) return _replicas.ToList(); } }
    public static SettingsStore Store { get; } = new();
    public static SimpleLog Log { get; } = new();
    public static AppSettings Settings { get; private set; } = new();
    public static bool IsExiting { get; private set; }
    public static Workspace? PendingWorkspaceRestore { get; set; }

    public static void Initialize() {
        Settings = Store.Load();
        try { StartupManager.Apply(Settings.StartWithWindows); } catch { /* best effort */ }
    }

    public static void Register(MainForm form) { lock (_gate) { if (!_replicas.Contains(form)) _replicas.Add(form); } RefreshControlCenter(); }
    public static void Unregister(MainForm form) {
        bool last;
        lock (_gate) { _replicas.Remove(form); last = _replicas.Count == 0; }
        RefreshControlCenter();
        if (last && !IsExiting) {
            // last replica closed: exit if not close-to-tray, otherwise keep tray alive via a hidden owner.
            // MainForm handles tray/close-to-tray itself; nothing extra here.
        }
    }

    public static MainForm SpawnReplica(Scene? scene = null) {
        var s = scene ?? new Scene {
            Name = "New replica",
            WindowX = 120 + (Replicas.Count * 40),
            WindowY = 120 + (Replicas.Count * 40),
            WindowWidth = 480, WindowHeight = 320,
            Opacity = 1.0,
        };
        var f = new MainForm(cli: null, sceneOverride: s, isPrimary: false);
        f.Show();
        return f;
    }

    public static void ShowControlCenter(MainForm owner) {
        if (_controlCenter is { IsDisposed: false }) { _controlCenter.Show(); _controlCenter.Activate(); _controlCenter.RefreshList(); return; }
        _controlCenter = new ControlCenterForm();
        _controlCenter.FormClosed += (_, _) => _controlCenter = null;
        _controlCenter.Show();
        _controlCenter.Activate();
    }

    public static void RefreshControlCenter() {
        if (_controlCenter is { IsDisposed: false }) {
            try { _controlCenter.BeginInvoke(new Action(() => _controlCenter.RefreshList())); } catch { }
        }
    }

    public static Workspace CaptureWorkspace(string name = "Last workspace") => new() {
        Name = name,
        Replicas = Replicas.Select(r => r.SnapshotForPersist()).ToList(),
    };

    public static void SaveWorkspace(string name) {
        var ws = CaptureWorkspace(name);
        Settings.Workspaces.RemoveAll(w => string.Equals(w.Name, name, StringComparison.OrdinalIgnoreCase));
        Settings.Workspaces.Add(ws);
        Settings.LastWorkspace = ws;
        SaveSettings();
    }

    public static void SaveLastWorkspace() {
        Settings.LastWorkspace = CaptureWorkspace("Last workspace");
        SaveSettings();
    }

    public static void RestoreWorkspace(Workspace ws) {
        if (ws.Replicas.Count == 0) return;
        // if only the initial empty primary exists, reuse it for the first replica
        var existing = Replicas;
        for (int i = 0; i < ws.Replicas.Count; i++) {
            var scene = ws.Replicas[i];
            if (i == 0 && existing.Count == 1 && !existing[0].HasSource) {
                existing[0].ApplyScene(scene);
            } else {
                SpawnReplica(scene);
            }
        }
    }

    public static void SaveSettings() {
        try { Store.Save(Settings); } catch (Exception ex) { Log.WriteException("Save settings", ex); }
    }

    public static void RequestExit() {
        IsExiting = true;
        SaveLastWorkspace();
        foreach (var r in Replicas.ToList()) {
            try { r.ForceClose(); } catch { }
        }
    }
}

/// <summary>Manages Start-with-Windows registry entry (HKCU\Software\Microsoft\Windows\CurrentVersion\Run).</summary>
static class StartupManager {
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string ValueName = "OnTopReplica";
    public static void Apply(bool enable) {
        try {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key is null) return;
            if (enable) key.SetValue(ValueName, $"\"{Application.ExecutablePath}\" --restore-workspace");
            else if (key.GetValue(ValueName) is not null) key.DeleteValue(ValueName, false);
        } catch { /* non-fatal */ }
    }
}


