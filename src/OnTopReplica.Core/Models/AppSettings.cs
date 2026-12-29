namespace OnTopReplica.Core.Models;

/// <summary>Full persisted replica state: geometry, appearance, source identity and crop.</summary>
public sealed class Scene {
    public string Name { get; set; } = "";
    public int WindowX { get; set; } public int WindowY { get; set; }
    public int WindowWidth { get; set; } = 640; public int WindowHeight { get; set; } = 400;
    public double Opacity { get; set; } = 1.0;
    public bool ClickThrough { get; set; }
    public bool Borderless { get; set; }
    public bool ClickForwarding { get; set; }
    public bool KeepAspectRatio { get; set; } = true;
    public string? PositionLock { get; set; }
    public string SourceTitle { get; set; } = "";
    public string SourceClass { get; set; } = "";
    public long SourceHwnd { get; set; }
    public int? CropX { get; set; } public int? CropY { get; set; }
    public int? CropWidth { get; set; } public int? CropHeight { get; set; }
    public bool HasCrop => CropX is not null && CropWidth is { } w && w > 0;
    // v5 appearance / layout
    public bool RoundedCorners { get; set; } = true;
    public string BorderColor { get; set; } = ""; // hex "#RRGGBB" or empty = default
    public bool ShowHoverControls { get; set; } = true;
    public string MonitorDevice { get; set; } = "";
    public bool AlwaysOnTop { get; set; } = true;
    public int ZOrderPriority { get; set; } = 0; // higher = above other replicas

    public static Scene Snapshot(string name, int x, int y, int w, int h, double opacity, bool clickThrough,
        string title, string cls, long hwnd, (int X, int Y, int W, int H)? crop, bool borderless = false, bool keepAspect = true) => new() {
        Name = name, WindowX = x, WindowY = y, WindowWidth = w, WindowHeight = h,
        Opacity = opacity, ClickThrough = clickThrough, Borderless = borderless, KeepAspectRatio = keepAspect,
        SourceTitle = title, SourceClass = cls, SourceHwnd = hwnd,
        CropX = crop?.X, CropY = crop?.Y, CropWidth = crop?.W, CropHeight = crop?.H,
    };
}

/// <summary>Named crop region (original app's SavedRegions).</summary>
public sealed class StoredRegion {
    public string Name { get; set; } = "";
    public int X { get; set; } public int Y { get; set; }
    public int Width { get; set; } public int Height { get; set; }
    public override string ToString() => Name;
}

/// <summary>A named workspace = a set of replica window states that can be restored together.</summary>
public sealed class Workspace {
    public string Name { get; set; } = "Workspace";
    public List<Scene> Replicas { get; set; } = new();
}

public sealed class AppSettings {
    public Scene LastScene { get; set; } = new() { Name = "Last session" };
    public List<Scene> Scenes { get; set; } = new();
    public bool CloseToTray { get; set; } = true;
    public bool RememberLastWindow { get; set; } = true;
    public bool RestoreSizeAndPosition { get; set; } = true;
    public string FullscreenMode { get; set; } = "Standard"; // Standard | Fullscreen | AllScreens
    public List<StoredRegion> SavedRegions { get; set; } = new();
    public bool Borderless { get; set; }
    public bool KeepAspectRatio { get; set; } = true;
    public bool KeepSourceAliveWhenMinimized { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public string HotkeyToggleVisible { get; set; } = "Ctrl+Alt+T";
    public string HotkeyCloneForeground { get; set; } = "Ctrl+Alt+C";
    public string HotkeyToggleClickThrough { get; set; } = "Ctrl+Alt+H";
    public string HotkeyNewReplica { get; set; } = "Ctrl+Alt+N";
    public string HotkeyControlCenter { get; set; } = "Ctrl+Alt+O";
    public string HotkeyCycleGroup { get; set; } = "Ctrl+Alt+G";
    public string Language { get; set; } = ""; // empty = system culture
    // v5
    public bool RestoreWorkspaceOnLaunch { get; set; } = true;
    public double ClickThroughOpacity { get; set; } = 0.6; // opacity when mouse is over a click-through replica
    public bool SnapToEdges { get; set; } = true;
    public bool RoundedCornersDefault { get; set; } = true;
    public bool ShowHoverControlsDefault { get; set; } = true;
    public string AccentColor { get; set; } = "#0F6CBD"; // default accent
    public List<Workspace> Workspaces { get; set; } = new();
    public Workspace? LastWorkspace { get; set; }
}


