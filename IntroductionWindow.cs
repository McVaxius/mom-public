using System.Numerics;
using AethertekUI;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Utility;

namespace mom.PublicShell;

internal sealed class IntroductionWindow : Window
{
    private readonly AethertekUI.Dalamud.MaterialAppearanceTitleBar appearanceTitleBar;
    private readonly AethertekUI.Dalamud.MaterialSupportLog supportLog = new();
    private readonly IDalamudPluginInterface supportPluginInterface;
    private readonly AethertekUI.Dalamud.MaterialWindowMotion motion = new();
    private bool materialBackdropStylePushed;
    private readonly MaterialWindowOpacity windowOpacity = new();
    private const string DiscordUrl = "https://discord.gg/ac6gjDvR8R";
    private const string SupportUrl = "https://ko-fi.com/mcvaxius";
    private readonly ISharedImmediateTexture icon;
    private readonly ModuleLoader loader;
    private readonly Action refresh;
    private readonly PublicUi ui;
    public IntroductionWindow(IDalamudPluginInterface pi, ITextureProvider textures, ModuleLoader loader, Action refresh, PublicUi ui)
        : base($"MOM v{BuildInfo.Version}##Information")
    {
        supportPluginInterface = pi;
        this.loader = loader; this.refresh = refresh; this.ui = ui;
        Size = new Vector2(1472, 932);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(360, 380), MaximumSize = new Vector2(float.MaxValue) };
        icon = textures.GetFromFile(Path.Combine(pi.AssemblyLocation.DirectoryName!, "icon.png"));
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Cog, Priority = 0, IconOffset = new(2, 1),
            Click = button =>
            {
                if (button != ImGuiMouseButton.Left) return;
                ui.RequestAppearance();
                ImGui.SetWindowCollapsed(WindowName, false);
            },
            ShowTooltip = () => MaterialText.SetTooltip(ui.T("Window appearance")),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Sync, Priority = -10, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) refresh(); },
            ShowTooltip = () => MaterialText.SetTooltip(ui.T("Refresh access") + "\n"
                + ui.T(loader.Failed ? "Access needs attention" : loader.Module != null ? "Active" : "No access module installed")),
        });
        appearanceTitleBar = ui.RegisterTitleBar(this);
    }
    public override void PreDraw()
    {
        ui.PrepareTitleBar(this, appearanceTitleBar);
        appearanceTitleBar.RefreshVisibility();
        UiStyle.ReserveImageTitleSpace(this, $"MOM v{BuildInfo.Version}");
        if (MaterialTheme.Current.IsGlassmorphism || MaterialTheme.Current.IsSpatial || MaterialTheme.Current.IsCyberpunk)
        {
            ImGui.PushStyleColor(ImGuiCol.WindowBg, Vector4.Zero);
            materialBackdropStylePushed = true;
        }
        motion.Prepare(this, reducedMotion: false, roundedCorners: true);
    }
    public override void PostDraw()
    {
        motion.Restore(this);
        ReleaseMaterialBackdropStyle();
        UiStyle.PaintTitleImage(this, $"MOM v{BuildInfo.Version}", icon);
        appearanceTitleBar.DrawPopups();
        ui.ApplyWindowOpacity(windowOpacity, WindowName);
    }

    private void ReleaseMaterialBackdropStyle()
    {
        if (!materialBackdropStylePushed) return;
        ImGui.PopStyleColor();
        materialBackdropStylePushed = false;
    }

    public override void Draw()
    {
        ReleaseMaterialBackdropStyle();
        MaterialSkin.Backdrop();
        motion.DrawChrome();
        var narrow = ImGui.GetWindowSize().X < 620 * ImGui.GetIO().FontGlobalScale;
        using var scale = ui.WindowBody(narrow);
        if (MaterialTheme.Current.IsLcars) MaterialLcars.Header("MOM");
        DrawContent();
    }
    private void DrawContent()
    {
        var scale = ImGui.GetIO().FontGlobalScale;
        ImGui.BeginGroup();
        var iconMin = ImGui.GetCursorScreenPos();
        var iconSize = new Vector2(ui.Compact ? 32 : 44) * scale;
        if (icon.TryGetWrap(out var texture, out _))
            MaterialCanvas.DrawImage(ImGui.GetWindowDrawList(), texture.Handle, new(texture.Width, texture.Height), iconMin, iconMin + iconSize);
        ImGui.Dummy(iconSize); ImGui.SameLine();
        using (ui.Font(UiFontRole.Title))
        {
            using var titleScale = new UiStyle.TextScale(42f * 11 / (24 * 18));
            MaterialText.TextColored(MaterialTheme.Current.Colors.Primary, "M");
            ImGui.SameLine(0, MaterialText.Measure(" ").X + (ui.Compact ? 6 : 10) * scale);
            MaterialText.TextColored(MaterialTheme.Current.Colors.Primary, "O");
            ImGui.SameLine(0, MaterialText.Measure(" ").X + (ui.Compact ? 6 : 10) * scale);
            MaterialText.TextColored(MaterialTheme.Current.Colors.Primary, "M");
        }
        ImGui.EndGroup();
        if (ImGui.GetContentRegionAvail().X > 550 * scale) ImGui.SameLine();
        ImGui.BeginGroup();
        using (ui.Font(UiFontRole.Caption))
        {
            MaterialText.TextDisabled("v" + BuildInfo.Version);
            MaterialText.TextDisabled(ui.T("By DhogGPT"));
        }
        ImGui.EndGroup();
        ui.Appearance();
        DrawAccessStatus();
        if (loader.OutdatedVersion is { } installed)
        {
            MaterialText.TextColored(UiStyle.Warning, ui.T("Private access update required"));
            MaterialText.TextWrapped($"MOM {BuildInfo.Version} requires private access {BuildInfo.Version} or newer. You have {installed} installed.");
            ui.Paragraph("Get the update from the MOM Discord channel and install it with Aethertek Plugin Manager (APM). Then click Refresh access.");
        }
        ImGui.Separator();
        var wide = ImGui.GetContentRegionAvail().X >= (ui.Compact ? 720 : 1000) * scale;
        if (!ImGui.BeginTable("##MomPublicIntroductionColumns", wide ? 2 : 1,
                ImGuiTableFlags.SizingStretchSame | ImGuiTableFlags.NoSavedSettings)) return;
        try
        {
            ImGui.TableNextColumn();
            DrawAccessInstructions();
            if (!wide) ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(wide ? 1 : 0);
            DrawAboutAndCommunity();
        }
        finally { ImGui.EndTable(); }
    }

    private void DrawAccessStatus()
    {
        var scale = ImGui.GetIO().FontGlobalScale;
        var left = ImGui.GetCursorScreenPos();
        var width = ImGui.GetContentRegionAvail().X;
        var status = ui.T(loader.Failed ? "Access needs attention" : loader.Module != null ? "Active" : "No access module installed");
        var refreshLabel = ui.T("Refresh access");
        var actionWidth = MaterialText.Measure(refreshLabel).X + ImGui.GetFrameHeight() + 3 * ImGui.GetStyle().FramePadding.X;
        var gap = ImGui.GetStyle().ItemSpacing.X;
        ImGui.BeginGroup();
        ui.Paragraph("Public access host");
        ImGui.PushStyleColor(ImGuiCol.Text, loader.Failed ? UiStyle.Warning
            : loader.Module != null ? UiStyle.Ready : MaterialTheme.Current.Colors.OnSurfaceVariant);
        try { ui.Text(ui.T("Access status") + " ? " + status); }
        finally { ImGui.PopStyleColor(); }
        ImGui.EndGroup();
        if (ImGui.GetItemRectMax().X + gap + actionWidth <= left.X + width && width >= 300 * scale)
            ImGui.SameLine(0, Math.Max(gap, left.X + width - ImGui.GetItemRectMax().X - actionWidth));
        if (UiStyle.NativeButton("Refresh access", refreshLabel,
                new(Math.Min(actionWidth, ImGui.GetContentRegionAvail().X), 0), true, MaterialIcon.Refresh))
            refresh();
    }

    private void DrawAccessInstructions()
    {
        Section("Already have an access download?", MaterialIcon.Download, () =>
        {
            var instructions = ui.T("InstallAccess").Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < instructions.Length; i++) ui.Text($"{i + 1}.  {instructions[i]}");
            ImGui.Spacing();
            using (ui.Font(UiFontRole.Caption)) ui.Paragraph("RefreshExplanation");
            if (loader.Failed && loader.OutdatedVersion == null) ui.Paragraph("AccessFailure");
        });
    }

    private void DrawAboutAndCommunity()
    {
        var scale = ImGui.GetIO().FontGlobalScale;
        Section("Welcome to MOM", MaterialIcon.Group, () =>
        {
            ui.Paragraph("Welcome");
            ImGui.Spacing(); ui.Paragraph("AccessBoundary");
            ImGui.Spacing(); ImGui.Separator();
            using (ui.Font(UiFontRole.Caption)) ui.Paragraph("CommunityCredit");
        });
        Section("Help and discussion", MaterialIcon.Chat, () =>
        {
            ui.Paragraph("CommunityHelp");
            ImGui.Spacing();
            using (ui.Font(UiFontRole.Caption))
            {
                if (CommunityButton("Join Discord", ui.T("Join Discord"), new(0, 34 * scale), discord: true)) Util.OpenLink(DiscordUrl);
                var supportWidth = MaterialText.Measure(ui.T("Support on Ko-fi")).X + 2.4f * ImGui.GetFontSize()
                    + 2 * ImGui.GetStyle().FramePadding.X;
                var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
                if (ImGui.GetItemRectMax().X + ImGui.GetStyle().ItemSpacing.X + supportWidth <= right) ImGui.SameLine();
                if (CommunityButton("Support on Ko-fi", ui.T("Support on Ko-fi"), new(0, 34 * scale), discord: false)) Util.OpenLink(SupportUrl);
            }
            ui.Paragraph("SupportBoundary");
            supportLog.Draw(supportPluginInterface, key => ui.T(key),
                path => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = path, UseShellExecute = true }), ex => Plugin.Log.Error(ex, "Dalamud log export failed."), Plugin.CommandManager);
        });
    }
    private static bool CommunityButton(string native, string visible, Vector2 size, bool discord)
    {
        var colors = MaterialTheme.Current.Colors;
        var fontSize = ImGui.GetFontSize();
        var logoSize = fontSize * 2;
        var logoWidth = fontSize * 2.4f;
        var textSize = MaterialText.Measure(visible);
        size.X = MaterialLayout.FitNextItemWidth(size.X, textSize.X + ImGui.GetStyle().FramePadding.X * 2 + logoWidth);
        if (MaterialText.RequiresShaping(visible)) size.Y = Math.Max(size.Y,textSize.Y + 2 * ImGui.GetStyle().FramePadding.Y);
        using var primaryStyle = new MaterialStyleScope();
        if (discord)
        {
            primaryStyle.Color(ImGuiCol.Button, colors.PrimaryContainer);
            primaryStyle.Color(ImGuiCol.ButtonHovered, Vector4.Lerp(colors.PrimaryContainer, colors.Primary, .25f));
            primaryStyle.Color(ImGuiCol.ButtonActive, Vector4.Lerp(colors.PrimaryContainer, colors.Primary, .4f));
        }
        using var material = MaterialSkin.NativeButtonStyle();
        var captionInk = ImGui.GetStyle().Colors[(int)ImGuiCol.Text];
        ImGui.PushStyleColor(ImGuiCol.Text, Vector4.Zero);
        bool pressed;
        try
        {
            using var face = MaterialSkin.TransparentButtonFace();
            pressed = ImGui.Button(native, size);
        }
        finally
        {
            ImGui.PopStyleColor();
        }
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        MaterialSkin.PaintButton(min, max, ImGui.GetStyle().Alpha);
        var centerY = (min.Y + max.Y) * .5f;
        var x = min.X + (max.X - min.X - textSize.X - logoWidth) * .5f;
        var alpha = ImGui.GetStyle().Alpha;
        var ink = captionInk;
        ink.W *= alpha;
        var drawList = ImGui.GetWindowDrawList();
        drawList.PushClipRect(min, max, true);
        try
        {
            var origin = new Vector2(x, centerY - logoSize * .5f);
            MaterialIcons.Draw(discord ? MaterialIcon.Discord : MaterialIcon.KoFi, drawList, origin, logoSize, Vector4.One, alpha);
            MaterialText.AddText(drawList, ImGui.GetFont(), fontSize, new(x + logoWidth, centerY - textSize.Y * .5f), ImGui.ColorConvertFloat4ToU32(ink), visible);
        }
        finally { drawList.PopClipRect(); }
        MaterialLcars.Feedback(pressed);
        return pressed;
    }
    private void Section(string label, MaterialIcon symbol, Action draw)
    {
        var scale = MaterialTheme.Metrics.Scale;
        var start = ImGui.GetCursorScreenPos();
        var width = ImGui.GetContentRegionAvail().X;
        ImGui.BeginGroup();
        ImGui.Indent(10 * scale);
        ImGui.Dummy(new Vector2(0, 4 * scale));
        var heading = ImGui.GetCursorScreenPos();
        MaterialIcons.Draw(symbol, heading, 20 * scale, MaterialTheme.Current.Colors.Primary);
        ImGui.Dummy(new Vector2(20 * scale));
        ImGui.SameLine();
        ui.Heading(label);
        ImGui.Spacing();
        draw();
        ImGui.Dummy(new Vector2(0, 4 * scale));
        ImGui.Unindent(10 * scale);
        ImGui.EndGroup();
        ImGui.GetWindowDrawList().AddRect(start, new Vector2(start.X + width, ImGui.GetItemRectMax().Y),
            MaterialCanvas.Color(MaterialTheme.Current.Colors.OutlineVariant), 6 * scale);
        ImGui.Spacing();
    }
}
