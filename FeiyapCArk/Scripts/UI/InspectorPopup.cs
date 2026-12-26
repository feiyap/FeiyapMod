using FeiyapCArk.Core.Data;
using Godot;

namespace FeiyapCArk.UI;

/// <summary>
/// Authentic Chrono Ark floating multi-card inspector:
/// displays full Skill / Passive / Buff details AND side-by-side attached Buff & Keyword sub-cards,
/// automatically clamped inside the viewport so it never overflows.
/// </summary>
public partial class InspectorPopup : Control
{
    private HBoxContainer _rootHBox = null!;
    private PanelContainer _mainCard = null!;
    private VBoxContainer _mainVBox = null!;
    private VBoxContainer _subCardsCol = null!;

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 100;

        _rootHBox = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        _rootHBox.AddThemeConstantOverride("separation", 8);
        AddChild(_rootHBox);

        _mainCard = new PanelContainer
        {
            CustomMinimumSize = new Vector2(340, 0),
            SizeFlagsVertical = SizeFlags.ShrinkBegin,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _mainCard.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 14, 12, 14, 12,
            new Color(1f, 1f, 1f, 0.98f), new Color(0.06f, 0.08f, 0.14f, 0.96f), new Color("#D4AF37")));
        _rootHBox.AddChild(_mainCard);

        _mainVBox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        _mainVBox.AddThemeConstantOverride("separation", 6);
        _mainCard.AddChild(_mainVBox);

        _subCardsCol = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(290, 0),
            SizeFlagsVertical = SizeFlags.ShrinkBegin,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _subCardsCol.AddThemeConstantOverride("separation", 6);
        _rootHBox.AddChild(_subCardsCol);
    }

    public void HideInspector() => Visible = false;

    public void ShowSkill(SkillDetailInfo info, Vector2 screenAnchor)
    {
        ClearAll();

        Color accent = AssetLoader.GetCharAccentColor(info.OwnerKey);
        _mainCard.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 14, 12, 14, 12,
            Colors.White.Lerp(accent.Lightened(0.45f), 0.14f), new Color(0.06f, 0.08f, 0.14f, 0.97f), accent.Lightened(0.15f)));

        // Header: Artwork + Title + AP Gem + Owner
        var hdr = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddThemeConstantOverride("separation", 10);
        _mainVBox.AddChild(hdr);

        var iconTex = AssetLoader.LoadTexture(info.ImageRawPath, info.Key);
        if (iconTex != null)
        {
            hdr.AddChild(new TextureRect
            {
                Texture = iconTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(56, 56),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var hdrInfo = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddChild(hdrInfo);

        var titleLbl = new Label { Text = info.Name, AutowrapMode = TextServer.AutowrapMode.Word, MouseFilter = MouseFilterEnum.Ignore };
        titleLbl.AddThemeFontSizeOverride("font_size", 17);
        titleLbl.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        hdrInfo.AddChild(titleLbl);

        var metaLbl = new Label
        {
            Text = $"{info.OwnerName}  ·  目标: {info.TargetText}",
            MouseFilter = MouseFilterEnum.Ignore
        };
        metaLbl.AddThemeFontSizeOverride("font_size", 12);
        metaLbl.AddThemeColorOverride("font_color", new Color("#93C5FD"));
        hdrInfo.AddChild(metaLbl);

        bool isSwift = info.Keywords.Any(k => k.Contains("迅速"));
        var apGem = new DiamondGemControl { CustomMinimumSize = new Vector2(36, 36) };
        apGem.SetupOfficial(info.ApCost.ToString(), isSwift ? ManaGemStyle.Swift : ManaGemStyle.Normal);
        hdr.AddChild(apGem);

        if (info.Keywords.Count > 0)
        {
            var kwLbl = new Label
            {
                Text = string.Join("  ", info.Keywords.Select(k => $"[{k}]")),
                AutowrapMode = TextServer.AutowrapMode.Word,
                MouseFilter = MouseFilterEnum.Ignore
            };
            kwLbl.AddThemeFontSizeOverride("font_size", 12);
            kwLbl.AddThemeColorOverride("font_color", new Color("#FCD34D"));
            _mainVBox.AddChild(kwLbl);
        }

        if (!string.IsNullOrWhiteSpace(info.NumbersLine))
        {
            var numRt = new RichTextLabel
            {
                BbcodeEnabled = true,
                FitContent = true,
                ScrollActive = false,
                Text = info.NumbersLine,
                MouseFilter = MouseFilterEnum.Ignore
            };
            numRt.AddThemeFontSizeOverride("normal_font_size", 13);
            _mainVBox.AddChild(numRt);
        }

        _mainVBox.AddChild(new HSeparator { MouseFilter = MouseFilterEnum.Ignore });

        var descRt = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            CustomMinimumSize = new Vector2(316, 0),
            Text = string.IsNullOrWhiteSpace(info.DescriptionBBCode) ? "[color=#94A3B8]（基础效果见上方数值与关联状态）[/color]" : info.DescriptionBBCode,
            MouseFilter = MouseFilterEnum.Ignore
        };
        descRt.AddThemeFontSizeOverride("normal_font_size", 13);
        _mainVBox.AddChild(descRt);

        // Side sub-cards for EVERY related Buff / Keyword!
        _subCardsCol.Visible = info.RelatedBuffs.Count > 0;
        foreach (var b in info.RelatedBuffs)
            _subCardsCol.AddChild(BuildBuffSubCard(b));

        PresentAt(screenAnchor);
    }

    public void ShowBuff(BuffDetailInfo info, Vector2 screenAnchor)
    {
        ClearAll();
        _subCardsCol.Visible = false;

        Color border = info.IsDebuff ? new Color("#F87171") : new Color("#38BDF8");
        _mainCard.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 14, 12, 14, 12,
            info.IsDebuff ? new Color(1f, 0.88f, 0.88f, 0.98f) : new Color(0.90f, 0.96f, 1f, 0.98f),
            new Color(0.06f, 0.08f, 0.14f, 0.97f), border));

        var hdr = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddThemeConstantOverride("separation", 10);
        _mainVBox.AddChild(hdr);

        var tex = AssetLoader.LoadTexture(info.IconRawPath, info.FallbackKey);
        if (tex != null)
        {
            hdr.AddChild(new TextureRect
            {
                Texture = tex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(44, 44),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var titleCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddChild(titleCol);

        var nameLbl = new Label { Text = info.Name, MouseFilter = MouseFilterEnum.Ignore };
        nameLbl.AddThemeFontSizeOverride("font_size", 17);
        nameLbl.AddThemeColorOverride("font_color", info.IsDebuff ? new Color("#FCA5A5") : new Color("#7DD3FC"));
        titleCol.AddChild(nameLbl);

        var metaLbl = new Label { Text = info.MetaLine, AutowrapMode = TextServer.AutowrapMode.Word, MouseFilter = MouseFilterEnum.Ignore };
        metaLbl.AddThemeFontSizeOverride("font_size", 11);
        metaLbl.AddThemeColorOverride("font_color", new Color("#CBD5E1"));
        titleCol.AddChild(metaLbl);

        if (!string.IsNullOrWhiteSpace(info.StatSummary))
        {
            var stLbl = new Label { Text = $"✦ {info.StatSummary}", AutowrapMode = TextServer.AutowrapMode.Word, MouseFilter = MouseFilterEnum.Ignore };
            stLbl.AddThemeFontSizeOverride("font_size", 12);
            stLbl.AddThemeColorOverride("font_color", new Color("#86EFAC"));
            _mainVBox.AddChild(stLbl);
        }

        _mainVBox.AddChild(new HSeparator { MouseFilter = MouseFilterEnum.Ignore });

        var descRt = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            CustomMinimumSize = new Vector2(316, 0),
            Text = info.DescriptionBBCode,
            MouseFilter = MouseFilterEnum.Ignore
        };
        descRt.AddThemeFontSizeOverride("normal_font_size", 13);
        _mainVBox.AddChild(descRt);

        PresentAt(screenAnchor);
    }

    public void ShowPassive(string title, string subtitle, string iconPath, string fallbackKey, string bbCodeDesc, Vector2 screenAnchor)
    {
        ClearAll();
        _subCardsCol.Visible = false;
        _mainCard.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 14, 12, 14, 12,
            new Color(1f, 0.97f, 0.88f, 0.98f), new Color(0.07f, 0.07f, 0.14f, 0.97f), new Color("#EAB308")));

        var hdr = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddThemeConstantOverride("separation", 10);
        _mainVBox.AddChild(hdr);

        var tex = AssetLoader.LoadTexture(iconPath, fallbackKey);
        if (tex != null)
        {
            hdr.AddChild(new TextureRect
            {
                Texture = tex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(76, 38),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var tCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddChild(tCol);
        var tLbl = new Label { Text = title, MouseFilter = MouseFilterEnum.Ignore };
        tLbl.AddThemeFontSizeOverride("font_size", 16);
        tLbl.AddThemeColorOverride("font_color", new Color("#FDE047"));
        tCol.AddChild(tLbl);
        var sLbl = new Label { Text = subtitle, MouseFilter = MouseFilterEnum.Ignore };
        sLbl.AddThemeFontSizeOverride("font_size", 11);
        sLbl.AddThemeColorOverride("font_color", new Color("#94A3B8"));
        tCol.AddChild(sLbl);

        _mainVBox.AddChild(new HSeparator { MouseFilter = MouseFilterEnum.Ignore });
        var descRt = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            CustomMinimumSize = new Vector2(320, 0),
            Text = bbCodeDesc,
            MouseFilter = MouseFilterEnum.Ignore
        };
        descRt.AddThemeFontSizeOverride("normal_font_size", 12);
        _mainVBox.AddChild(descRt);

        PresentAt(screenAnchor);
    }

    private Control BuildBuffSubCard(BuffDetailInfo b)
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(285, 0), MouseFilter = MouseFilterEnum.Ignore };
        Color border = b.Key.StartsWith("KW_") ? new Color("#D4AF37") : (b.IsDebuff ? new Color("#F87171") : new Color("#38BDF8"));
        panel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/char_window.png", 10, 10, 10, 10, 10, 8, 10, 8,
            new Color(1f, 1f, 1f, 0.96f), new Color(0.08f, 0.10f, 0.17f, 0.96f), border));

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        vbox.AddThemeConstantOverride("separation", 3);
        panel.AddChild(vbox);

        var hdr = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        hdr.AddThemeConstantOverride("separation", 6);
        vbox.AddChild(hdr);

        var tex = AssetLoader.LoadTexture(b.IconRawPath, b.FallbackKey);
        if (tex != null)
        {
            hdr.AddChild(new TextureRect
            {
                Texture = tex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(26, 26),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var nameLbl = new Label { Text = $"{b.Name} [{b.TagText}]", SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        nameLbl.AddThemeFontSizeOverride("font_size", 13);
        nameLbl.AddThemeColorOverride("font_color", b.Key.StartsWith("KW_") ? new Color("#FDE047") : (b.IsDebuff ? new Color("#FCA5A5") : new Color("#7DD3FC")));
        hdr.AddChild(nameLbl);

        if (!string.IsNullOrWhiteSpace(b.MetaLine))
        {
            var ml = new Label { Text = b.MetaLine, MouseFilter = MouseFilterEnum.Ignore };
            ml.AddThemeFontSizeOverride("font_size", 10);
            ml.AddThemeColorOverride("font_color", new Color("#94A3B8"));
            vbox.AddChild(ml);
        }

        if (!string.IsNullOrWhiteSpace(b.StatSummary))
        {
            var sl = new Label { Text = b.StatSummary, AutowrapMode = TextServer.AutowrapMode.Word, MouseFilter = MouseFilterEnum.Ignore };
            sl.AddThemeFontSizeOverride("font_size", 11);
            sl.AddThemeColorOverride("font_color", new Color("#86EFAC"));
            vbox.AddChild(sl);
        }

        var rt = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            CustomMinimumSize = new Vector2(268, 0),
            Text = b.DescriptionBBCode,
            MouseFilter = MouseFilterEnum.Ignore
        };
        rt.AddThemeFontSizeOverride("normal_font_size", 11);
        vbox.AddChild(rt);
        return panel;
    }

    private void ClearAll()
    {
        foreach (Node c in _mainVBox.GetChildren()) c.QueueFree();
        foreach (Node c in _subCardsCol.GetChildren()) c.QueueFree();
    }

    private void PresentAt(Vector2 anchor)
    {
        Visible = true;
        CallDeferred(MethodName.RepositionClamped, anchor);
    }

    private void RepositionClamped(Vector2 anchor)
    {
        if (!Visible) return;
        _rootHBox.ResetSize();
        Vector2 boxSize = _rootHBox.GetCombinedMinimumSize();
        Vector2 vp = GetViewportRect().Size;
        if (vp.X <= 1 || vp.Y <= 1) vp = new Vector2(1600, 900);

        float x = anchor.X + 18f;
        if (x + boxSize.X > vp.X - 12f)
            x = anchor.X - boxSize.X - 18f;
        x = Mathf.Clamp(x, 12f, Math.Max(12f, vp.X - boxSize.X - 12f));

        float y = anchor.Y - boxSize.Y - 14f;
        if (y < 52f) y = anchor.Y + 18f;
        y = Mathf.Clamp(y, 52f, Math.Max(52f, vp.Y - boxSize.Y - 12f));

        Position = new Vector2(x, y);
    }
}
