using System.Runtime.InteropServices;

namespace OnTopReplica.Core.Native;

[StructLayout(LayoutKind.Sequential)]
public struct RectNative { public int Left, Top, Right, Bottom; }

// DWM_TNP_* values from dwmapi.h. (Getting these wrong is silent: DwmUpdateThumbnailProperties
// still returns S_OK, it just ignores the rect/visibility you meant to set - black clone window.)
[Flags]
public enum DwmThumbnailFlags : uint {
    Destination = 0x00000001,
    Source = 0x00000002,
    Opacity = 0x00000004,
    Visible = 0x00000008,
    SourceClientAreaOnly = 0x00000010,
}

[StructLayout(LayoutKind.Sequential)]
public struct DwmThumbnailProperties {
    public DwmThumbnailFlags Flags;
    public RectNative Destination;
    public RectNative Source;
    public byte Opacity;
    [MarshalAs(UnmanagedType.Bool)] public bool FVisible;
    [MarshalAs(UnmanagedType.Bool)] public bool FSourceClientAreaOnly;
}

[StructLayout(LayoutKind.Sequential)]
public struct SizeNative { public int Cx, Cy; }

public static class DwmApi {
    [DllImport("dwmapi.dll")] public static extern int DwmRegisterThumbnail(IntPtr dest, IntPtr src, out IntPtr thumb);
    [DllImport("dwmapi.dll")] public static extern int DwmUnregisterThumbnail(IntPtr thumb);
    [DllImport("dwmapi.dll")] public static extern int DwmUpdateThumbnailProperties(IntPtr thumb, ref DwmThumbnailProperties props);
    [DllImport("dwmapi.dll")] public static extern int DwmQueryThumbnailSourceSize(IntPtr thumb, out SizeNative size);
    [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    public const int DWMWA_BORDER_COLOR = 34;
    public const int DWMWCP_DEFAULT = 0;
    public const int DWMWCP_DONOTROUND = 1;
    public const int DWMWCP_ROUND = 2;
    public const int DWMWCP_ROUNDSMALL = 3;
    public const int DWMWA_COLOR_NONE = unchecked((int)0xFFFFFFFE);
    public const int DWMWA_COLOR_DEFAULT = unchecked((int)0xFFFFFFFF);

    public static void ApplyRoundedCorners(IntPtr hwnd, bool rounded) {
        if (hwnd == IntPtr.Zero) return;
        try { int pref = rounded ? DWMWCP_ROUND : DWMWCP_DONOTROUND; DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int)); } catch { }
    }

    /// <param name="colorBgr">0x00BBGGRR or special DWMWA_COLOR_* value.</param>
    public static void ApplyBorderColor(IntPtr hwnd, int colorBgr) {
        if (hwnd == IntPtr.Zero) return;
        try { DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref colorBgr, sizeof(int)); } catch { }
    }

    public static int ParseColorBgr(string? hex, int fallback = DWMWA_COLOR_DEFAULT) {
        if (string.IsNullOrWhiteSpace(hex)) return fallback;
        string s = hex.Trim().TrimStart('#');
        if (s.Length == 6 && int.TryParse(s, System.Globalization.NumberStyles.HexNumber, null, out int rgb)) {
            int r = (rgb >> 16) & 0xFF, g = (rgb >> 8) & 0xFF, b = rgb & 0xFF;
            return (b << 16) | (g << 8) | r; // COLORREF 0x00BBGGRR
        }
        return fallback;
    }
}
