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
        var root = ImGui.GetID("");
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
        ui.Paragraph("Public access host");
        if (loader.OutdatedVersion is { } installed)
        {
            MaterialText.TextColored(UiStyle.Warning, ui.T("Private access update required"));
            MaterialText.TextWrapped($"MOM {BuildInfo.Version} requires private access {BuildInfo.Version} or newer. You have {installed} installed.");
            ui.Paragraph("Get the update from the MOM Discord channel and install it with Aethertek Plugin Manager (APM). Then click Refresh access.");
        }
        ImGui.Separator();
        var columns = ImGui.GetContentRegionAvail().X >= (ui.Compact ? 780 : 1230) * scale ? 3 : 1;
        var width = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X * (columns - 1)) / columns;
        var height = MathF.Max((ui.Compact ? 390 : 646) * scale, ImGui.GetContentRegionAvail().Y - ImGui.GetFrameHeightWithSpacing() - 24 * scale);
        Card("About", root, width, height, MaterialIcon.Group, () =>
        {
            ui.Heading("Welcome to MOM");
            ui.Paragraph("Welcome");
            ImGui.Spacing(); ui.Paragraph("AccessBoundary");
            ImGui.Spacing(); ImGui.Separator();
            using (ui.Font(UiFontRole.Caption)) ui.Paragraph("CommunityCredit");
        });
        if (columns > 1) ImGui.SameLine();
        Card("Community", root, width, height, MaterialIcon.Chat, () =>
        {
            ui.Heading("Help and discussion");
            ui.Paragraph("CommunityHelp");
            ImGui.Spacing();
            using (ui.Font(ImGui.GetContentRegionAvail().X < 300 * scale ? UiFontRole.Caption : UiFontRole.Action))
            {
                if (CommunityButton("Join Discord", ui.T("Join Discord"), new(-1, (ui.Compact ? 48 : 76) * scale), discord: true)) Util.OpenLink(DiscordUrl);
                if (CommunityButton("Support on Ko-fi", ui.T("Support on Ko-fi"), new(-1, (ui.Compact ? 48 : 76) * scale), discord: false)) Util.OpenLink(SupportUrl);
            }
            ui.Paragraph("SupportBoundary");
            supportLog.Draw(supportPluginInterface, key => ui.T(key),
                path => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = path, UseShellExecute = true }), ex => Plugin.Log.Error(ex, "Dalamud log export failed."), Plugin.CommandManager);
        });
        if (columns > 1) ImGui.SameLine();
        Card("Access", root, width, height, MaterialIcon.Download, () =>
        {
            ui.Heading("Already have an access download?");
            ui.Paragraph("InstallAccess");
            ImGui.Spacing();
            using (ui.Font(ImGui.GetContentRegionAvail().X < 300 * scale ? UiFontRole.Caption : UiFontRole.Action))
                if (UiStyle.NativeButton("Refresh access", ui.T("Refresh access"), new(-1, 0), true, MaterialIcon.Refresh)) refresh();
            ui.Paragraph("RefreshExplanation");
            if (loader.Failed && loader.OutdatedVersion == null)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UiStyle.Warning);
                ui.Paragraph("Access needs attention");
                ImGui.PopStyleColor();
                ui.Paragraph("AccessFailure");
            }
        });
        ImGui.Separator();
        ImGui.PushStyleColor(ImGuiCol.Text, loader.Failed ? UiStyle.Warning : loader.Module != null ? UiStyle.Ready : MaterialTheme.Current.Colors.OnSurfaceVariant);
        ui.Text(ui.T("Access status") + "  ·  " + ui.T(loader.Failed ? "Access needs attention" : loader.Module != null ? "Active" : "No access module installed"));
        ImGui.PopStyleColor();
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
    private void Card(string id, uint root, float width, float height, MaterialIcon symbol, Action draw)
    {
        UiStyle.Panel(id, root, new(width, height), () =>
        {
            var pos = ImGui.GetCursorScreenPos();
            MaterialIcons.Draw(symbol, pos, (ui.Compact ? 34 : 80) * ImGui.GetIO().FontGlobalScale, MaterialTheme.Current.Colors.Primary);
            ImGui.Dummy(new Vector2((ui.Compact ? 40 : 92) * ImGui.GetIO().FontGlobalScale));
            draw();
        }, padding: ui.Compact ? 14 : 32, radius: ui.Compact ? 4 : 8);
    }
}
