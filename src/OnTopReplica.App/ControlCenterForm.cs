using OnTopReplica.Core.Models;
using OnTopReplica.Core.Native;
using OnTopReplica.Core.Services;

namespace OnTopReplica.App;

sealed class ControlCenterForm : Form {
    readonly ListBox _list = new() { Dock = DockStyle.Fill, IntegralHeight = false, BorderStyle = BorderStyle.None };
    readonly Label _status = new() { Dock = DockStyle.Fill, Text = "Ready", ForeColor = Theme.Muted, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) };
    readonly Label _selection = new() { Dock = DockStyle.Top, Height = 24, Text = "No replica selected", ForeColor = Theme.Muted, AutoEllipsis = true };
    readonly TrackBar _opacity = new() { Minimum = 10, Maximum = 100, Value = 100, TickFrequency = 10, Dock = DockStyle.Fill, AutoSize = false, Height = 30 };
    readonly TrackBar _ctOpacity = new() { Minimum = 10, Maximum = 100, Value = 60, TickFrequency = 10, Dock = DockStyle.Fill, AutoSize = false, Height = 30 };
    readonly Label _opacityValue = new() { AutoSize = true, ForeColor = Theme.Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    readonly Label _ctOpacityValue = new() { AutoSize = true, ForeColor = Theme.Text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    readonly CheckBox _clickThrough = new() { Text = "Click-through", AutoSize = true };
    readonly CheckBox _borderless = new() { Text = "Borderless", AutoSize = true };
    readonly CheckBox _topMost = new() { Text = "Always on top", AutoSize = true, Checked = true };
    readonly System.Windows.Forms.Timer _refresh = new() { Interval = 1000 };
    MainForm? Selected => _list.SelectedItem is ReplicaItem ri ? ri.Form : null;

    sealed class ReplicaItem {
        public MainForm Form;
        public ReplicaItem(MainForm form) { Form = form; }
        public override string ToString() {
            string src = Form.HasSource ? Form.Text.Replace("OnTopReplica 5.0 - ", "") : "(no source)";
            string vis = Form.Visible ? "" : " [hidden]";
            return src + vis;
        }
    }

    public ControlCenterForm() {
        Text = "OnTopReplica 5.0 - Control Center";
        Width = 980; Height = 640;
        MinimumSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(24, 25, 28);
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI", 9.5f);
        try { var ip = Path.Combine(AppContext.BaseDirectory, "icon.ico"); if (File.Exists(ip)) Icon = new Icon(ip); } catch { }

        var header = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Color.FromArgb(18, 18, 20), Padding = new Padding(20, 16, 20, 10) };
        var title = new Label { Text = "OnTopReplica", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI Semibold", 17f), ForeColor = Color.White, AutoEllipsis = true };
        var subtitle = new Label { Text = "Control Center", Dock = DockStyle.Top, Height = 18, Font = new Font("Segoe UI", 9.5f), ForeColor = Theme.Muted, AutoEllipsis = true };
        header.Controls.Add(subtitle);
        header.Controls.Add(title);
        var accent = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = Theme.Accent };

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(14), BackColor = Color.FromArgb(24, 25, 28) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        // Left card: replica list
        var leftCard = MakeCard("Active replicas", "Create, switch, and manage overlay windows.");
        var leftBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        var leftBtns = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(0, 8, 0, 0) };
        leftBtns.Controls.Add(ActionButton("New replica", primary: true, click: (_, _) => { ReplicaManager.SpawnReplica(); RefreshList(); }));
        leftBtns.Controls.Add(ActionButton("Show / Hide", click: (_, _) => { if (Selected is { } f) { if (f.Visible) f.Hide(); else { f.Show(); f.Activate(); } RefreshList(); } }));
        leftBtns.Controls.Add(ActionButton("Close replica", click: (_, _) => { Selected?.Close(); RefreshList(); }));
        leftBtns.Controls.Add(ActionButton("Refresh", click: (_, _) => RefreshList()));
        _list.BackColor = Color.FromArgb(36, 37, 41); _list.ForeColor = Theme.Text;
        _list.Font = new Font("Segoe UI", 9.5f);
        leftBody.Controls.Add(_list); leftBody.Controls.Add(leftBtns);
        leftCard.Body.Controls.Add(leftBody);

        // Right card: controls
        var rightCard = MakeCard("Replica controls", "Adjust the selected replica without digging through menus.");
        rightCard.Body.AutoScroll = true;
        var stack = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Padding = new Padding(0, 6, 0, 10) };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        stack.Controls.Add(_selection);

        stack.Controls.Add(SectionLabel("Appearance"));
        stack.Controls.Add(MakeSliderRow("Opacity", _opacity, _opacityValue));
        stack.Controls.Add(MakeSliderRow("Click-through hover opacity", _ctOpacity, _ctOpacityValue));
        var toggles = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Margin = new Padding(0, 6, 0, 8) };
        foreach (var cb in new[] { _clickThrough, _borderless, _topMost }) { cb.Margin = new Padding(0, 0, 18, 0); cb.ForeColor = Theme.Text; toggles.Controls.Add(cb); }
        stack.Controls.Add(toggles);

        stack.Controls.Add(SectionLabel("Source and view"));
        stack.Controls.Add(MakeRow(ActionButton("Select source...", primary: true, click: (_, _) => Selected?.PickWindowPublic()),
            ActionButton("Clone foreground", click: (_, _) => Selected?.CloneForegroundPublic()),
            ActionButton("Switch to source", click: (_, _) => Selected?.SwitchToSourcePublic())));
        stack.Controls.Add(MakeRow(ActionButton("Crop region", click: (_, _) => Selected?.BeginCropPublic()),
            ActionButton("Clear crop", click: (_, _) => Selected?.ClearCropPublic()),
            ActionButton("Fullscreen", click: (_, _) => Selected?.ToggleFullscreenPublic())));

        stack.Controls.Add(SectionLabel("Workspace"));
        stack.Controls.Add(MakeRow(ActionButton("Save workspace", primary: true, click: (_, _) => { ReplicaManager.SaveLastWorkspace(); _status.Text = "Workspace saved."; }),
            ActionButton("Restore last", click: (_, _) => { if (ReplicaManager.Settings.LastWorkspace is { } ws) { ReplicaManager.RestoreWorkspace(ws); RefreshList(); _status.Text = "Workspace restored."; } })));

        stack.Controls.Add(SectionLabel("Quick position"));
        stack.Controls.Add(MakeRow(ActionButton("Top-left", click: (_, _) => Selected?.QuickPositionPublic(SnapCorner.TopLeft)),
            ActionButton("Top-right", click: (_, _) => Selected?.QuickPositionPublic(SnapCorner.TopRight)),
            ActionButton("Center", click: (_, _) => Selected?.QuickPositionPublic(SnapCorner.Center))));
        stack.Controls.Add(MakeRow(ActionButton("Bottom-left", click: (_, _) => Selected?.QuickPositionPublic(SnapCorner.BottomLeft)),
            ActionButton("Bottom-right", click: (_, _) => Selected?.QuickPositionPublic(SnapCorner.BottomRight))));

        rightCard.Body.Controls.Add(stack);

        root.Controls.Add(leftCard.Panel, 0, 0);
        root.Controls.Add(rightCard.Panel, 1, 0);

        var statusBar = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.FromArgb(18, 18, 20), Padding = new Padding(6, 0, 6, 0) };
        var statusDot = new Panel { Width = 8, Height = 8, BackColor = Color.FromArgb(76, 175, 80), Location = new Point(12, 13) };
        statusBar.Controls.Add(statusDot);
        statusBar.Controls.Add(_status);

        Controls.Add(root);
        Controls.Add(statusBar);
        Controls.Add(accent);
        Controls.Add(header);

        _opacity.Scroll += (_, _) => { if (Selected is { } f) { f.SetOpacityPublic(_opacity.Value / 100.0); _opacityValue.Text = $"{_opacity.Value}%"; _status.Text = $"Opacity {_opacity.Value}%"; } };
        _ctOpacity.Scroll += (_, _) => {
            ReplicaManager.Settings.ClickThroughOpacity = _ctOpacity.Value / 100.0;
            _ctOpacityValue.Text = $"{_ctOpacity.Value}%";
            _status.Text = $"Click-through hover opacity {_ctOpacity.Value}%";
            ReplicaManager.SaveSettings();
        };
        _clickThrough.CheckedChanged += (_, _) => { if (Selected is { } f) f.ApplyClickThroughPublic(_clickThrough.Checked); };
        _borderless.CheckedChanged += (_, _) => { if (Selected is { } f) f.ApplyBorderlessPublic(_borderless.Checked); };
        _topMost.CheckedChanged += (_, _) => { if (Selected is { } f) f.TopMost = _topMost.Checked; };

        _list.SelectedIndexChanged += (_, _) => SyncFromSelected();
        _refresh.Tick += (_, _) => RefreshList(preserveSelection: true);
        _refresh.Start();
        FormClosed += (_, _) => _refresh.Dispose();

        Theme.Darken(this);
        // restore intended modern colors after Darken() flattens everything
        BackColor = Color.FromArgb(24, 25, 28);
        header.BackColor = Color.FromArgb(18, 18, 20);
        subtitle.BackColor = Color.Transparent; subtitle.ForeColor = Theme.Muted;
        title.BackColor = Color.Transparent; title.ForeColor = Color.White;
        statusBar.BackColor = Color.FromArgb(18, 18, 20);
        statusDot.BackColor = Color.FromArgb(76, 175, 80);
        _list.BackColor = Color.FromArgb(36, 37, 41); _list.ForeColor = Theme.Text;
        _status.ForeColor = Theme.Muted; _status.BackColor = Color.Transparent;
        _selection.ForeColor = Theme.Muted; _selection.BackColor = Color.Transparent;
        _opacityValue.ForeColor = Theme.Text; _ctOpacityValue.ForeColor = Theme.Text;
        leftCard.Panel.BackColor = Color.FromArgb(32, 33, 37);
        rightCard.Panel.BackColor = Color.FromArgb(32, 33, 37);
        leftCard.Body.BackColor = Color.FromArgb(32, 33, 37);
        rightCard.Body.BackColor = Color.FromArgb(32, 33, 37);
        root.BackColor = Color.FromArgb(24, 25, 28);
        RefreshList();
    }

    sealed record Card(Panel Panel, Panel Body);

    static Card MakeCard(string title, string subtitle) {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 33, 37), Padding = new Padding(14), Margin = new Padding(6) };
        var titleLbl = new Label { Text = title, Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI Semibold", 13f), ForeColor = Color.White, BackColor = Color.Transparent };
        var subLbl = new Label { Text = subtitle, Dock = DockStyle.Top, Height = 22, ForeColor = Theme.Muted, BackColor = Color.Transparent, AutoEllipsis = true };
        var sep = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(58, 59, 64), Margin = new Padding(0, 6, 0, 6) };
        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 33, 37), Padding = new Padding(0, 8, 0, 0) };
        panel.Controls.Add(body);
        panel.Controls.Add(sep);
        panel.Controls.Add(subLbl);
        panel.Controls.Add(titleLbl);
        return new Card(panel, body);
    }

    static Label SectionLabel(string text) => new() {
        Text = text,
        AutoSize = true,
        ForeColor = Color.White,
        Font = new Font("Segoe UI Semibold", 9.5f),
        Margin = new Padding(0, 8, 0, 4),
        Padding = new Padding(0),
        BackColor = Color.Transparent
    };

    static Button ActionButton(string text, bool primary = false, EventHandler? click = null) {
        var b = Theme.FlatButton(text, primary, click);
        b.AutoSize = true;
        b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        b.MinimumSize = new Size(104, 32);
        b.Padding = new Padding(10, 3, 10, 3);
        b.Margin = new Padding(0, 0, 8, 8);
        return b;
    }

    static FlowLayoutPanel MakeRow(params Control[] controls) {
        var p = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Margin = new Padding(0, 0, 0, 2), Dock = DockStyle.Top };
        foreach (var c in controls) p.Controls.Add(c);
        return p;
    }

    Control MakeSliderRow(string label, TrackBar bar, Label value) {
        var wrap = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Margin = new Padding(0, 4, 0, 0) };
        wrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var lbl = new Label { Text = label, AutoSize = true, ForeColor = Theme.Muted, BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 2) };
        var row = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Margin = new Padding(0) };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.Margin = new Padding(0, 0, 8, 0);
        value.Margin = new Padding(0, 6, 0, 0);
        value.MinimumSize = new Size(44, 0);
        row.Controls.Add(bar, 0, 0);
        row.Controls.Add(value, 1, 0);
        wrap.Controls.Add(lbl);
        wrap.Controls.Add(row);
        return wrap;
    }

    public void RefreshList(bool preserveSelection = false) {
        var sel = Selected;
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var r in ReplicaManager.Replicas) _list.Items.Add(new ReplicaItem(r));
        if (preserveSelection && sel is not null) {
            for (int i = 0; i < _list.Items.Count; i++) if (_list.Items[i] is ReplicaItem ri && ri.Form == sel) { _list.SelectedIndex = i; break; }
        }
        if (_list.SelectedIndex < 0 && _list.Items.Count > 0) _list.SelectedIndex = 0;
        _list.EndUpdate();
        _status.Text = $"{ReplicaManager.Replicas.Count} replica(s) active   •   Snapping {(ReplicaManager.Settings.SnapToEdges ? "on" : "off")}   •   Workspace auto-restore {(ReplicaManager.Settings.RestoreWorkspaceOnLaunch ? "on" : "off")}";
        SyncFromSelected();
    }

    void SyncFromSelected() {
        var f = Selected;
        bool en = f is not null;
        _opacity.Enabled = _clickThrough.Enabled = _borderless.Enabled = _topMost.Enabled = en;
        _ctOpacity.Enabled = true; // global setting
        _ctOpacity.Value = Math.Clamp((int)Math.Round(ReplicaManager.Settings.ClickThroughOpacity * 100), _ctOpacity.Minimum, _ctOpacity.Maximum);
        _ctOpacityValue.Text = $"{_ctOpacity.Value}%";
        if (f is null) { _opacityValue.Text = "--"; _selection.Text = "No replica selected"; return; }
        _opacity.Value = Math.Clamp((int)Math.Round(f.Opacity * 100), _opacity.Minimum, _opacity.Maximum);
        _opacityValue.Text = $"{_opacity.Value}%";
        _clickThrough.Checked = f.IsClickThrough;
        _borderless.Checked = f.IsBorderless;
        _topMost.Checked = f.TopMost;
        _selection.Text = f.HasSource ? f.Text.Replace("OnTopReplica 5.0 - ", "Selected: ") : "Selected: (no source)";
    }
}
