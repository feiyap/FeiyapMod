using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Data;
using Godot;

namespace FeiyapCArk.UI;

public enum ManaGemStyle
{
    Normal,
    Swift,
    Reduced,
    Unplayable
}

/// <summary>
/// Faithful original Chrono Ark left-side horizontal skill strip powered by extracted
/// official Skill Bar sprites, rarity/class vertical divider bars, Lucy face sprite,
/// official Mana Diamond gems (purple / swift-blue / reduced-green / unplayable-black),
/// hover/selection chevron glow, and exterior keyword badges.
/// </summary>
public partial class ChronoSkillStrip : Control
{
    public event Action? OnClicked;
    public event Action<Vector2>? OnHoverEntered;
    public event Action? OnHoverExited;

    private static GradientTexture2D? _sharedScrimTex;

    public static void ClearSharedResources()
    {
        _sharedScrimTex = null;
    }

    private int _slotNumber;
    private Skill _skill = null!;
    private bool _playable;
    private bool _isSelected;
    private int _currentAp;

    private Control _slideGroup = null!;
    private TextureRect _hoverGlow = null!;
    private DiamondGemControl _manaGem = null!;
    private Color _borderColor;
    private Color _accentColor;
    private Tween? _slideTween;

    public void Setup(int slotNumber, Skill skill, bool playable, bool isSelected, int currentAp)
    {
        _slotNumber = slotNumber;
        _skill = skill;
        _playable = playable;
        _isSelected = isSelected;
        _currentAp = currentAp;
        _accentColor = AssetLoader.GetCharAccentColor(skill.Master.Key);
        _borderColor = isSelected
            ? new Color("#FEF08A")
            : (skill.MySkill.Rare ? new Color("#F59E0B") : _accentColor.Lightened(0.12f));

        CustomMinimumSize = new Vector2(394, 48);
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        MouseFilter = MouseFilterEnum.Ignore;
        BuildVisuals();
    }

    private static GradientTexture2D GetSharedScrim()
    {
        if (_sharedScrimTex != null) return _sharedScrimTex;
        var grad = new Gradient();
        grad.Offsets = new[] { 0.0f, 0.48f, 0.82f, 1.0f };
        grad.Colors = new[]
        {
            new Color(0.03f, 0.04f, 0.08f, 0.88f),
            new Color(0.03f, 0.04f, 0.08f, 0.56f),
            new Color(0.03f, 0.04f, 0.08f, 0.22f),
            new Color(0.03f, 0.04f, 0.08f, 0.06f)
        };
        _sharedScrimTex = new GradientTexture2D
        {
            Gradient = grad,
            Width = 256,
            Height = 4,
            FillFrom = new Vector2(0, 0.5f),
            FillTo = new Vector2(1, 0.5f)
        };
        return _sharedScrimTex;
    }

    private void BuildVisuals()
    {
        // Slot index number (fixed on far left, never slides)
        var numLbl = new Label
        {
            Text = _slotNumber == 10 ? "0" : _slotNumber.ToString(),
            Position = new Vector2(0, 0),
            Size = new Vector2(20, 48),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        numLbl.AddThemeFontSizeOverride("font_size", 14);
        numLbl.AddThemeColorOverride("font_color", _playable ? new Color("#E2E8F0") : new Color("#475569"));
        numLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        numLbl.AddThemeConstantOverride("outline_size", 3);
        AddChild(numLbl);

        // Sliding container: main strip + hover chevron glow + protruding official Mana gem + exterior tags
        _slideGroup = new Control
        {
            Position = new Vector2(_isSelected ? 30 : 22, 2),
            Size = new Vector2(364, 44),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_slideGroup);

        // Official Chrono Ark hover/selected chevron glow behind the strip
        _hoverGlow = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex(_isSelected ? "UI/skill_bar_selected.png" : "UI/skill_bar_hover.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Position = new Vector2(-4, -3),
            Size = new Vector2(298, 50),
            Visible = _isSelected,
            Modulate = _isSelected ? new Color(1f, 1f, 1f, 0.85f) : new Color(1f, 1f, 1f, 0.78f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        _slideGroup.AddChild(_hoverGlow);

        // Main card strip body (286 x 44) framed with official Skill Bar_Black texture
        var stripPanel = new PanelContainer
        {
            Position = new Vector2(0, 0),
            Size = new Vector2(286, 44),
            ClipContents = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        var barBgTex = AssetLoader.LoadChronoTex("UI/skill_bar_bg.png");
        if (barBgTex != null)
        {
            stripPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
                "UI/skill_bar_bg.png", 8, 6, 8, 6, 1, 1, 1, 1,
                _playable ? Colors.White : new Color(0.55f, 0.55f, 0.62f, 0.85f)));
        }
        else
        {
            stripPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                new Color("#0C111C"), _playable ? _borderColor : new Color("#334155"), _isSelected ? 2 : 1, 3, 0));
        }
        _slideGroup.AddChild(stripPanel);

        var body = new Control { Size = new Vector2(284, 42), MouseFilter = MouseFilterEnum.Ignore };
        stripPanel.AddChild(body);

        // Full-bleed Image_0 artwork (or official Lucy bar fallback)
        var artTex = AssetLoader.LoadTexture(_skill.MySkill.Image0, _skill.OverrideImageKey ?? _skill.MySkill.Key);
        if (artTex != null)
        {
            body.AddChild(new TextureRect
            {
                Texture = artTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
                Position = new Vector2(46, 0),
                Size = new Vector2(238, 42),
                Modulate = _playable ? new Color(1f, 1f, 1f, 0.94f) : new Color(0.38f, 0.38f, 0.44f, 0.72f),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }
        else
        {
            // Clean arcane navy-violet backdrop for builtin Lucy skills (avoids lucy_bar's baked-in right diamond)
            body.AddChild(new ColorRect
            {
                Color = _playable ? new Color("#1D1B36") : new Color("#151520"),
                Position = new Vector2(46, 0),
                Size = new Vector2(238, 42),
                MouseFilter = MouseFilterEnum.Ignore
            });
            var lucyBar = AssetLoader.LoadChronoTex("UI/lucy_bar.png");
            if (lucyBar != null)
            {
                // Crop only the left decorative wave (exclude the baked diamond on the right edge)
                var atlas = new AtlasTexture
                {
                    Atlas = lucyBar,
                    Region = new Rect2(0, 0, Math.Max(1, lucyBar.GetWidth() - 48), lucyBar.GetHeight())
                };
                body.AddChild(new TextureRect
                {
                    Texture = atlas,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.Scale,
                    Position = new Vector2(46, 0),
                    Size = new Vector2(238, 42),
                    Modulate = _playable ? new Color(1f, 0.96f, 1f, 0.86f) : new Color(0.42f, 0.42f, 0.48f, 0.65f),
                    MouseFilter = MouseFilterEnum.Ignore
                });
            }
        }

        // Smooth left-to-right gradient scrim for text legibility
        body.AddChild(new TextureRect
        {
            Texture = GetSharedScrim(),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Position = new Vector2(46, 0),
            Size = new Vector2(238, 42),
            MouseFilter = MouseFilterEnum.Ignore
        });

        // Owner Face Box (46 x 42) flush left
        var facePanel = new PanelContainer
        {
            Position = new Vector2(0, 0),
            Size = new Vector2(46, 42),
            ClipContents = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        facePanel.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
            new Color("#090D16"), _accentColor, 1, 2, 0));
        body.AddChild(facePanel);

        Texture2D? faceTex = (!_skill.IsLucySkill && _skill.Master is BattleAlly ally)
            ? AssetLoader.LoadTexture(ally.CharData.SkillFacePath, ally.Key + "CollectionSprite_SkillFace")
            : AssetLoader.LoadChronoTex("UI/lucy_face.png");

        if (faceTex != null)
        {
            facePanel.AddChild(new TextureRect
            {
                Texture = faceTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
                Modulate = _playable ? Colors.White : new Color(0.48f, 0.48f, 0.54f, 0.85f),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }
        else
        {
            var lucyBg = new ColorRect { Color = new Color("#1D162C"), MouseFilter = MouseFilterEnum.Ignore };
            lucyBg.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            facePanel.AddChild(lucyBg);
            var lucyLbl = new Label
            {
                Text = "✦\n露西",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            lucyLbl.AddThemeFontSizeOverride("font_size", 11);
            lucyLbl.AddThemeColorOverride("font_color", new Color("#FEF08A"));
            facePanel.AddChild(lucyLbl);
        }

        // Official Chrono Ark vertical divider line (Rare / Lucy-Common / Normal)
        string lineRel = _skill.MySkill.Rare
            ? "UI/skill_bar_line_rare.png"
            : (_skill.IsLucySkill ? "UI/skill_bar_line_common.png" : "UI/skill_bar_line_normal.png");
        var lineTex = AssetLoader.LoadChronoTex(lineRel);
        if (lineTex != null)
        {
            body.AddChild(new TextureRect
            {
                Texture = lineTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                Position = new Vector2(44, 0),
                Size = new Vector2(10, 42),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        // Skill Name + inline Damage/Heal preview
        string preview = _skill.TargetDamage > 0
            ? $"  ⚔{_skill.TargetDamage}"
            : (_skill.TargetHeal > 0 ? $"  +{_skill.TargetHeal}" : "");
        var nameLbl = new Label
        {
            Text = $"{_skill.Name}{preview}",
            Position = new Vector2(56, 0),
            Size = new Vector2(208, 42),
            VerticalAlignment = VerticalAlignment.Center,
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        nameLbl.AddThemeFontSizeOverride("font_size", 14);
        nameLbl.AddThemeColorOverride("font_color",
            _skill.MySkill.Rare ? new Color("#FEF08A") : (_playable ? Colors.White : new Color("#94A3B8")));
        nameLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        nameLbl.AddThemeConstantOverride("outline_size", 4);
        body.AddChild(nameLbl);

        // Official Chrono Ark Mana Gem protruding across right edge
        ManaGemStyle gemStyle = _skill.AP > _currentAp
            ? ManaGemStyle.Unplayable
            : (_skill.AP < _skill.MySkill.UseAp
                ? ManaGemStyle.Reduced
                : (_skill.EffectiveNotCount ? ManaGemStyle.Swift : ManaGemStyle.Normal));

        Color numCol = _skill.AP > _currentAp
            ? new Color("#FCA5A5")
            : (_skill.AP < _skill.MySkill.UseAp
                ? new Color("#BBF7D0")
                : (_skill.AP > _skill.MySkill.UseAp ? new Color("#FDE047") : Colors.White));

        _manaGem = new DiamondGemControl();
        _manaGem.SetupOfficial(_skill.AP.ToString(), gemStyle, numCol);
        _manaGem.Position = new Vector2(265, 1);
        _manaGem.Size = new Vector2(42, 42);
        _slideGroup.AddChild(_manaGem);

        // Exterior right-side keyword badges (placed cleanly after the Mana gem)
        var extRow = new HBoxContainer
        {
            Position = new Vector2(310, 9),
            Size = new Vector2(56, 26),
            MouseFilter = MouseFilterEnum.Ignore
        };
        extRow.AddThemeConstantOverride("separation", 3);
        _slideGroup.AddChild(extRow);

        if (_skill.EffectiveNotCount) extRow.AddChild(MakeTagBox("迅", new Color("#0284C7")));
        if (_skill.Counting > 0) extRow.AddChild(MakeCountdownTagBox(_skill.Counting));
        if (_skill.MySkill.Rare) extRow.AddChild(MakeTagBox("稀", new Color("#A16207")));
        else if (_skill.EffectiveDisposable) extRow.AddChild(MakeTagBox("一", new Color("#6D28D9")));
        else if (_skill.Except) extRow.AddChild(MakeTagBox("放", new Color("#475569")));

        // Full clickable transparent overlay over strip + diamond
        var hitBtn = new Button
        {
            Position = new Vector2(0, 0),
            Size = new Vector2(307, 44),
            Flat = true,
            Disabled = !_playable,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = _playable ? CursorShape.PointingHand : CursorShape.Arrow
        };
        hitBtn.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
        hitBtn.AddThemeStyleboxOverride("hover", new StyleBoxEmpty());
        hitBtn.AddThemeStyleboxOverride("pressed", new StyleBoxEmpty());
        hitBtn.AddThemeStyleboxOverride("disabled", new StyleBoxEmpty());
        hitBtn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.CardPick, -7f);
            OnClicked?.Invoke();
        };
        hitBtn.MouseEntered += () =>
        {
            SfxManager.Play(SfxManager.UiHover, -16f, 1.08f, 65);
            AnimateSlide(_isSelected ? 34f : 32f);
            _hoverGlow.Texture = AssetLoader.LoadChronoTex(_isSelected ? "UI/skill_bar_selected.png" : "UI/skill_bar_hover.png");
            _hoverGlow.Visible = true;
            OnHoverEntered?.Invoke(new Vector2(404f, GetGlobalRect().GetCenter().Y));
        };
        hitBtn.MouseExited += () =>
        {
            AnimateSlide(_isSelected ? 30f : 22f);
            _hoverGlow.Visible = _isSelected;
            OnHoverExited?.Invoke();
        };
        _slideGroup.AddChild(hitBtn);
    }

    private void AnimateSlide(float targetX)
    {
        if (_slideTween != null && _slideTween.IsRunning()) _slideTween.Kill();
        _slideTween = CreateTween();
        _slideTween.TweenProperty(_slideGroup, "position:x", targetX, 0.10f)
                   .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
    }

    private static Control MakeTagBox(string text, Color bg)
    {
        var p = new PanelContainer
        {
            CustomMinimumSize = new Vector2(24, 24),
            MouseFilter = MouseFilterEnum.Ignore
        };
        p.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(bg, new Color("#E2E8F0", 0.78f), 1, 4, 0));
        var l = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        l.AddThemeFontSizeOverride("font_size", 11);
        l.AddThemeColorOverride("font_outline_color", Colors.Black);
        l.AddThemeConstantOverride("outline_size", 2);
        p.AddChild(l);
        return p;
    }

    private static Control MakeCountdownTagBox(int count)
    {
        var p = new PanelContainer
        {
            CustomMinimumSize = new Vector2(28, 24),
            MouseFilter = MouseFilterEnum.Ignore
        };
        p.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(new Color("#78350F", 0.92f), new Color("#FCD34D", 0.85f), 1, 4, 2));
        var hb = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        hb.AddThemeConstantOverride("separation", 1);
        p.AddChild(hb);

        var icon = AssetLoader.MakeIconRect("UI/icon_hourglass_sm.png", new Vector2(11, 13));
        if (icon.Texture != null) hb.AddChild(icon);

        var l = new Label
        {
            Text = count.ToString(),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        l.AddThemeFontSizeOverride("font_size", 11);
        l.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        l.AddThemeColorOverride("font_outline_color", Colors.Black);
        l.AddThemeConstantOverride("outline_size", 2);
        hb.AddChild(l);
        return p;
    }
}

/// <summary>
/// Official Chrono Ark Mana Diamond orb backed by extracted Mana_Big / Mana_Big_Fast /
/// Mana_Big_Fast_Color / Mana_Black textures with procedural fallback.
/// </summary>
public partial class DiamondGemControl : Control
{
    private Texture2D? _gemTex;
    private Color _fill = new("#0369A1");
    private Color _rim = new("#E0F2FE");
    private Label _lbl = null!;

    public void SetupOfficial(string text, ManaGemStyle style, Color? textColor = null)
    {
        string rel = style switch
        {
            ManaGemStyle.Swift => "UI/mana_big_fast.png",
            ManaGemStyle.Reduced => "UI/mana_big_reduced.png",
            ManaGemStyle.Unplayable => "UI/mana_big_empty.png",
            _ => "UI/mana_big.png"
        };
        _gemTex = AssetLoader.LoadChronoTex(rel);
        _fill = style switch
        {
            ManaGemStyle.Swift => new Color("#0284C7"),
            ManaGemStyle.Reduced => new Color("#15803D"),
            ManaGemStyle.Unplayable => new Color("#334155"),
            _ => new Color("#6D28D9")
        };
        _rim = style == ManaGemStyle.Unplayable ? new Color("#94A3B8") : new Color("#E0F2FE");
        BuildLabel(text, textColor ?? Colors.White);
    }

    public void Setup(string text, Color fill, Color rim)
    {
        _gemTex = null;
        _fill = fill;
        _rim = rim;
        BuildLabel(text, Colors.White);
    }

    private void BuildLabel(string text, Color textColor)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        foreach (Node c in GetChildren()) c.QueueFree();

        if (_gemTex != null)
        {
            var tr = new TextureRect
            {
                Texture = _gemTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore
            };
            tr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            AddChild(tr);
        }

        _lbl = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _lbl.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _lbl.AddThemeFontSizeOverride("font_size", 16);
        _lbl.AddThemeColorOverride("font_color", textColor);
        _lbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _lbl.AddThemeConstantOverride("outline_size", 4);
        AddChild(_lbl);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_gemTex != null) return;

        Vector2 c = Size * 0.5f;
        float r = Math.Min(c.X, c.Y) - 2f;
        var pts = new Vector2[]
        {
            new(c.X, c.Y - r),
            new(c.X + r, c.Y),
            new(c.X, c.Y + r),
            new(c.X - r, c.Y)
        };
        var shadowPts = pts.Select(p => p + new Vector2(1.5f, 1.5f)).ToArray();
        DrawColoredPolygon(shadowPts, new Color(0, 0, 0, 0.55f));
        DrawColoredPolygon(pts, _fill);
        for (int i = 0; i < 4; i++)
            DrawLine(pts[i], pts[(i + 1) % 4], _rim, 2.0f, true);
    }
}
