using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Content;
using FeiyapCArk.Core.Data;
using Godot;

namespace FeiyapCArk.UI;

public partial class PartySetupView : Control
{
    public event Action<BattleSetupConfig>? OnStartBattle;

    private BattleSetupConfig _config = new();
    private string _selectedCharKey = "HakureiReimu";

    private VBoxContainer _charListBox = null!;
    private VBoxContainer _skillListBox = null!;
    private VBoxContainer _deckListBox = null!;
    private RichTextLabel _charDescLabel = null!;
    private Label _selectedHeaderLabel = null!;
    private SpinBox _levelSpin = null!;
    private SpinBox _apSpin = null!;
    private Label _partySummaryLabel = null!;
    private InspectorPopup _inspector = null!;

    private static readonly string[] PlayableKeys =
    {
        "HakureiReimu",
        "RemiliaScarlet",
        "HinanawiTenshi",
        "PatchouliKnowledge"
    };

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ClipContents = true;
        _config = CommonContentRegistrar.CreateDefaultTouhouPartySetup();
        BuildLayout();
        RefreshAll();
    }

    private void BuildLayout()
    {
        var backdrop = new BattleBackdrop { Mode = BattleBackdrop.BackdropMode.Setup };
        AddChild(backdrop);

        var rootMargin = new MarginContainer { ClipContents = true };
        rootMargin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        rootMargin.AddThemeConstantOverride("margin_left", 18);
        rootMargin.AddThemeConstantOverride("margin_right", 18);
        rootMargin.AddThemeConstantOverride("margin_top", 14);
        rootMargin.AddThemeConstantOverride("margin_bottom", 14);
        AddChild(rootMargin);

        var rootVBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        rootVBox.AddThemeConstantOverride("separation", 10);
        rootMargin.AddChild(rootVBox);

        // Header Bar framed with official CharacterWindow + Chrono Ark Logo
        var topPanel = new PanelContainer { CustomMinimumSize = new Vector2(0, 56) };
        topPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/char_window.png", 12, 10, 12, 10, 14, 8, 14, 8,
            new Color(1f, 1f, 1f, 0.95f), new Color(0.06f, 0.08f, 0.15f, 0.90f), new Color("#D4AF37")));
        rootVBox.AddChild(topPanel);

        var topBar = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        topBar.AddThemeConstantOverride("separation", 14);
        topPanel.AddChild(topBar);

        var logoTex = AssetLoader.LoadChronoTex("UI/chrono_logo.png");
        if (logoTex != null)
        {
            topBar.AddChild(new TextureRect
            {
                Texture = logoTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(124, 42),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var title = new Label
        {
            Text = "幻想乡调查团 — 编队与卡组构筑",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 22);
        title.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        title.AddThemeColorOverride("font_outline_color", Colors.Black);
        title.AddThemeConstantOverride("outline_size", 4);
        topBar.AddChild(title);

        var tip = new Label { Text = "提示：悬停任意技能可查看完整效果与关联 Buff 详情", VerticalAlignment = VerticalAlignment.Center };
        tip.AddThemeFontSizeOverride("font_size", 12);
        tip.AddThemeColorOverride("font_color", new Color("#93C5FD"));
        topBar.AddChild(tip);

        var presetBtn = new Button { Text = "恢复推荐 4 人全明星构筑", CustomMinimumSize = new Vector2(196, 36), FocusMode = FocusModeEnum.None };
        presetBtn.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 10, 4));
        presetBtn.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 10, 4));
        presetBtn.AddThemeStyleboxOverride("pressed", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_pressed.png", 10, 4));
        presetBtn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.CardShuffle, -7f);
            _config = CommonContentRegistrar.CreateDefaultTouhouPartySetup();
            RefreshAll();
        };
        topBar.AddChild(presetBtn);

        // Main 3-Column Split
        var columns = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        columns.AddThemeConstantOverride("separation", 12);
        rootVBox.AddChild(columns);

        // LEFT: Character Roster (320px)
        var leftPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(320, 0),
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ClipContents = true
        };
        leftPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 12, 12, 12, 12,
            new Color(1f, 1f, 1f, 0.94f), new Color(0.06f, 0.09f, 0.16f, 0.92f), new Color("#334155")));
        columns.AddChild(leftPanel);

        var leftVBox = new VBoxContainer();
        leftVBox.AddThemeConstantOverride("separation", 8);
        leftPanel.AddChild(leftVBox);

        var leftTitle = new Label { Text = "调查团成员（1~4 人出战）" };
        leftTitle.AddThemeFontSizeOverride("font_size", 16);
        leftTitle.AddThemeColorOverride("font_color", new Color("#93C5FD"));
        leftVBox.AddChild(leftTitle);

        _charListBox = new VBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        _charListBox.AddThemeConstantOverride("separation", 8);
        leftVBox.AddChild(_charListBox);

        _partySummaryLabel = new Label { AutowrapMode = TextServer.AutowrapMode.Word };
        _partySummaryLabel.AddThemeFontSizeOverride("font_size", 12);
        _partySummaryLabel.AddThemeColorOverride("font_color", new Color("#CBD5E1"));
        leftVBox.AddChild(_partySummaryLabel);

        // CENTER: Skill Pool & Current Deck
        var centerPanel = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ClipContents = true
        };
        centerPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 14, 12, 14, 12,
            new Color(1f, 1f, 1f, 0.94f), new Color(0.06f, 0.09f, 0.16f, 0.92f), new Color("#334155")));
        columns.AddChild(centerPanel);

        var centerVBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        centerVBox.AddThemeConstantOverride("separation", 8);
        centerPanel.AddChild(centerVBox);

        var headerRow = new HBoxContainer();
        headerRow.AddThemeConstantOverride("separation", 10);
        centerVBox.AddChild(headerRow);

        _selectedHeaderLabel = new Label { SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipText = true };
        _selectedHeaderLabel.AddThemeFontSizeOverride("font_size", 19);
        _selectedHeaderLabel.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        headerRow.AddChild(_selectedHeaderLabel);

        headerRow.AddChild(new Label { Text = "等级:" });
        _levelSpin = new SpinBox { MinValue = 1, MaxValue = 6, Value = 5, Step = 1 };
        _levelSpin.ValueChanged += v =>
        {
            var m = GetMember(_selectedCharKey);
            if (m != null) { m.Level = (int)v; RefreshCharacterDetail(); }
        };
        headerRow.AddChild(_levelSpin);

        _charDescLabel = new RichTextLabel
        {
            BbcodeEnabled = true,
            CustomMinimumSize = new Vector2(0, 105),
            ScrollActive = true
        };
        _charDescLabel.AddThemeFontSizeOverride("normal_font_size", 12);
        centerVBox.AddChild(_charDescLabel);

        var skillSplit = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        skillSplit.AddThemeConstantOverride("separation", 10);
        centerVBox.AddChild(skillSplit);

        var availVBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        skillSplit.AddChild(availVBox);
        var availLbl = new Label { Text = "可选技能池（悬停查看完整 Buff / 点击添加到卡组）" };
        availLbl.AddThemeColorOverride("font_color", new Color("#FCD34D"));
        availVBox.AddChild(availLbl);
        var availScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        availVBox.AddChild(availScroll);
        _skillListBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _skillListBox.AddThemeConstantOverride("separation", 5);
        availScroll.AddChild(_skillListBox);

        var deckVBox = new VBoxContainer { CustomMinimumSize = new Vector2(265, 0), SizeFlagsVertical = SizeFlags.ExpandFill };
        skillSplit.AddChild(deckVBox);
        var deckLbl = new Label { Text = "已携带技能 / 固定能力 / 装备" };
        deckLbl.AddThemeColorOverride("font_color", new Color("#86EFAC"));
        deckVBox.AddChild(deckLbl);
        var deckScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        deckVBox.AddChild(deckScroll);
        _deckListBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _deckListBox.AddThemeConstantOverride("separation", 5);
        deckScroll.AddChild(_deckListBox);

        // RIGHT: Boss Info & Launch (320px)
        var rightPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(320, 0),
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ClipContents = true
        };
        rightPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 12, 12, 12, 12,
            new Color(1.0f, 0.92f, 0.98f, 0.96f), new Color(0.11f, 0.07f, 0.16f, 0.94f), new Color("#A855F7")));
        columns.AddChild(rightPanel);

        var rightVBox = new VBoxContainer();
        rightVBox.AddThemeConstantOverride("separation", 8);
        rightPanel.AddChild(rightVBox);

        var bossTitleRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        bossTitleRow.AddThemeConstantOverride("separation", 6);
        rightVBox.AddChild(bossTitleRow);

        var bossCrest = AssetLoader.MakeIconRect("UI/icon_boss.png", new Vector2(26, 24));
        if (bossCrest.Texture != null) bossTitleRow.AddChild(bossCrest);

        var bossTitle = new Label { Text = "目标首领：比那名居天子", HorizontalAlignment = HorizontalAlignment.Center };
        bossTitle.AddThemeFontSizeOverride("font_size", 19);
        bossTitle.AddThemeColorOverride("font_color", new Color("#F9A8D4"));
        bossTitleRow.AddChild(bossTitle);

        var bossSub = new Label { Text = "非想非非想天之女  |  HP 750  |  双阶段", HorizontalAlignment = HorizontalAlignment.Center };
        bossSub.AddThemeFontSizeOverride("font_size", 12);
        bossSub.AddThemeColorOverride("font_color", new Color("#E2E8F0"));
        rightVBox.AddChild(bossSub);

        var bossTexRect = new TextureRect
        {
            Texture = AssetLoader.LoadTexture("Boss_Tenshih/Boss_TenshihMainImage.png", "Boss_Tenshih"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(260, 240),
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        rightVBox.AddChild(bossTexRect);

        var bossInfo = new RichTextLabel
        {
            BbcodeEnabled = true,
            CustomMinimumSize = new Vector2(0, 155),
            Text = "[color=#FBBF24][b]首领核心机制：[/b][/color]\n" +
                   "• [b]天人之体[/b]：≥2回合减益持续-1；单次超100伤对数衰减并获5随机天气；无天气增益时减伤90%。\n" +
                   "• [b]绯想之剑（一阶段）[/b]：每回合获5天气，受击被夺天气；集齐20种天气立刻转入二阶段。\n" +
                   "• [b]全人类之绯想天（二阶段）[/b]：免疫一切减益，999回合全天气，每回合+1行动，10回合黑雾。"
        };
        bossInfo.AddThemeFontSizeOverride("normal_font_size", 12);
        rightVBox.AddChild(bossInfo);

        var apRow = new HBoxContainer();
        apRow.AddChild(new Label { Text = "初始最大法力值：", SizeFlagsHorizontal = SizeFlags.ExpandFill });
        _apSpin = new SpinBox { MinValue = 3, MaxValue = 10, Value = _config.StartingMaxAP, Step = 1 };
        _apSpin.ValueChanged += v => _config.StartingMaxAP = (int)v;
        apRow.AddChild(_apSpin);
        rightVBox.AddChild(apRow);

        var startBtn = new Button { Text = "⚔ 进入战斗 — 挑战比那名居天子", CustomMinimumSize = new Vector2(0, 52), FocusMode = FocusModeEnum.None };
        startBtn.AddThemeFontSizeOverride("font_size", 17);
        startBtn.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        startBtn.AddThemeColorOverride("font_outline_color", Colors.Black);
        startBtn.AddThemeConstantOverride("outline_size", 4);
        startBtn.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 10, 8, new Color(1.35f, 0.65f, 0.65f, 1f)));
        startBtn.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 10, 8, new Color(1.5f, 0.80f, 0.72f, 1f)));
        startBtn.AddThemeStyleboxOverride("pressed", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_pressed.png", 10, 8, new Color(1.2f, 0.55f, 0.55f, 1f)));
        startBtn.Pressed += () =>
        {
            if (_config.Party.Count == 0) return;
            SfxManager.Play(SfxManager.UiClick, -6f);
            _inspector.HideInspector();
            OnStartBattle?.Invoke(_config);
        };
        rightVBox.AddChild(startBtn);

        _inspector = new InspectorPopup();
        AddChild(_inspector);
    }

    private PartyMemberBuild? GetMember(string key) =>
        _config.Party.FirstOrDefault(m => m.CharacterKey.Equals(key, StringComparison.OrdinalIgnoreCase));

    private void RefreshAll()
    {
        RefreshRoster();
        RefreshCharacterDetail();
    }

    private void RefreshRoster()
    {
        foreach (Node c in _charListBox.GetChildren()) c.QueueFree();

        foreach (string key in PlayableKeys)
        {
            if (!ModDatabase.Instance.Characters.TryGetValue(key, out var cData)) continue;
            bool inParty = GetMember(key) != null;
            bool isSelected = key == _selectedCharKey;
            Color accent = AssetLoader.GetCharAccentColor(key);

            var card = new PanelContainer { CustomMinimumSize = new Vector2(0, 108), ClipContents = true };
            Color border = isSelected ? new Color("#FACC15") : (inParty ? accent : new Color("#334155"));
            card.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                isSelected ? new Color("#1A253D") : new Color("#0E1525"), border, isSelected ? 3 : 1, 8, 6));
            _charListBox.AddChild(card);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 4);
            card.AddChild(vbox);

            // Authentic wide 405x117 character banner!
            var bannerBtn = new TextureButton
            {
                TextureNormal = AssetLoader.LoadTexture(cData.FacePath, key),
                IgnoreTextureSize = true,
                StretchMode = TextureButton.StretchModeEnum.KeepAspectCovered,
                CustomMinimumSize = new Vector2(0, 62),
                Modulate = inParty ? Colors.White : new Color(0.5f, 0.5f, 0.55f, 0.8f)
            };
            bannerBtn.Pressed += () =>
            {
                SfxManager.Play(SfxManager.UiClick, -10f);
                _selectedCharKey = key;
                RefreshAll();
            };
            vbox.AddChild(bannerBtn);

            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 6);
            vbox.AddChild(row);

            var roleIcon = AssetLoader.MakeIconRect(GetRoleIconRel(key), new Vector2(22, 22));
            if (roleIcon.Texture != null) row.AddChild(roleIcon);

            var member = GetMember(key);
            var infoLbl = new Label
            {
                Text = member != null ? $"{cData.Name} · LV.{member.Level} · {member.SkillKeys.Count}卡" : $"{cData.Name} (未出战)",
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                ClipText = true
            };
            infoLbl.AddThemeFontSizeOverride("font_size", 13);
            infoLbl.AddThemeColorOverride("font_color", member != null ? new Color("#F8FAFC") : new Color("#94A3B8"));
            row.AddChild(infoLbl);

            var toggleBtn = new Button { Text = inParty ? "移出" : "出战", CustomMinimumSize = new Vector2(54, 26), FocusMode = FocusModeEnum.None };
            toggleBtn.AddThemeFontSizeOverride("font_size", 12);
            toggleBtn.Pressed += () =>
            {
                SfxManager.Play(SfxManager.UiClick, -9f);
                if (inParty)
                {
                    if (_config.Party.Count > 1) _config.Party.RemoveAll(m => m.CharacterKey == key);
                }
                else if (_config.Party.Count < 4)
                {
                    var def = CommonContentRegistrar.CreateDefaultTouhouPartySetup().Party.First(p => p.CharacterKey == key);
                    _config.Party.Add(def);
                }
                _selectedCharKey = key;
                RefreshAll();
            };
            row.AddChild(toggleBtn);
        }

        _partySummaryLabel.Text = $"出战：{_config.Party.Count}/4 人  |  露西卡：{_config.LucySkillKeys.Count} 张  |  遗物：{_config.RelicKeys.Count} 件";
    }

    private void RefreshCharacterDetail()
    {
        foreach (Node c in _skillListBox.GetChildren()) c.QueueFree();
        foreach (Node c in _deckListBox.GetChildren()) c.QueueFree();

        if (!ModDatabase.Instance.Characters.TryGetValue(_selectedCharKey, out var cData)) return;
        var member = GetMember(_selectedCharKey);

        _selectedHeaderLabel.Text = $"{cData.Name} — 被动「{cData.PassiveName}」";
        _levelSpin.Editable = member != null;
        if (member != null) _levelSpin.SetValueNoSignal(member.Level);

        int lv = member?.Level ?? 5;
        string statLine = $"[color=#7DD3FC]LV.{lv} 属性：[/color]HP {(int)MathF.Round(cData.MaxHP.AtLevel(lv))} · ATK {(int)MathF.Round(cData.Atk.AtLevel(lv))} · REG {(int)MathF.Round(cData.Reg.AtLevel(lv))} · DEF {(int)MathF.Round(cData.Def.AtLevel(lv))}% · CRI {(int)MathF.Round(cData.Cri.AtLevel(lv))}% · DOD {(int)MathF.Round(cData.Dodge.AtLevel(lv))}%";
        _charDescLabel.Text = statLine + "\n" + RichTextHelper.ToBBCode(cData.PassiveDes);

        var pool = ModDatabase.Instance.GetLearnableSkillsForCharacter(_selectedCharKey);
        foreach (var sk in pool)
        {
            var capturedSk = sk;
            var row = new PanelContainer();
            row.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
                "UI/char_window.png", 8, 6, 8, 6, 6, 5, 6, 5,
                sk.Rare ? new Color(1.08f, 0.98f, 0.78f, 0.95f) : new Color(1f, 1f, 1f, 0.90f),
                new Color("#141E33"), sk.Rare ? new Color("#EAB308") : new Color("#334155")));
            row.MouseEntered += () =>
            {
                SfxManager.Play(SfxManager.UiHover, -18f, 1.05f, 70);
                _inspector.ShowSkill(
                    InspectorHelper.DescribeSkillData(capturedSk, cData.Name, cData.Key),
                    row.GetGlobalRect().GetCenter());
            };
            row.MouseExited += () => _inspector.HideInspector();
            _skillListBox.AddChild(row);

            var hbox = new HBoxContainer();
            hbox.AddThemeConstantOverride("separation", 8);
            row.AddChild(hbox);

            var barLine = AssetLoader.MakeIconRect(sk.Rare ? "UI/skill_bar_line_rare.png" : "UI/skill_bar_line_normal.png", new Vector2(6, 40));
            if (barLine.Texture != null) hbox.AddChild(barLine);

            hbox.AddChild(new TextureRect
            {
                Texture = AssetLoader.LoadTexture(sk.Image0, sk.Key),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(42, 42)
            });

            var apGem = new DiamondGemControl { CustomMinimumSize = new Vector2(30, 30), SizeFlagsVertical = SizeFlags.ShrinkCenter };
            apGem.SetupOfficial(sk.UseAp.ToString(), sk.NotCount ? ManaGemStyle.Swift : ManaGemStyle.Normal);
            hbox.AddChild(apGem);

            var txt = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
            hbox.AddChild(txt);

            string tags = (sk.NotCount ? "[迅速] " : "") + (sk.Rare ? "[稀有] " : "") + (sk.Counting > 0 ? $"[倒计{sk.Counting}]" : "");
            var titleLbl = new Label { Text = string.IsNullOrEmpty(tags) ? sk.Name : $"{sk.Name}  {tags}", ClipText = true };
            titleLbl.AddThemeFontSizeOverride("font_size", 13);
            titleLbl.AddThemeColorOverride("font_color", sk.Rare ? new Color("#FEF08A") : Colors.White);
            txt.AddChild(titleLbl);

            var descLbl = new Label
            {
                Text = RichTextHelper.ToPlainText(sk.Description).Replace("\n", " "),
                AutowrapMode = TextServer.AutowrapMode.Word,
                MaxLinesVisible = 2,
                ClipText = true
            };
            descLbl.AddThemeFontSizeOverride("font_size", 11);
            descLbl.AddThemeColorOverride("font_color", new Color("#94A3B8"));
            txt.AddChild(descLbl);

            if (member != null)
            {
                var addBtn = new Button { Text = "+添加", CustomMinimumSize = new Vector2(54, 30), FocusMode = FocusModeEnum.None };
                addBtn.Pressed += () => { SfxManager.Play(SfxManager.CardPick, -8f); member.SkillKeys.Add(capturedSk.Key); RefreshAll(); };
                hbox.AddChild(addBtn);

                if (string.IsNullOrEmpty(cData.FixedBasicSkill) && !sk.Rare && !sk.NoBasicSkill)
                {
                    var fixBtn = new Button { Text = "固定", CustomMinimumSize = new Vector2(44, 30), FocusMode = FocusModeEnum.None };
                    fixBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -9f); member.FixedSkillKey = capturedSk.Key; RefreshCharacterDetail(); };
                    hbox.AddChild(fixBtn);
                }
            }
        }

        if (member == null)
        {
            _deckListBox.AddChild(new Label { Text = "（点击左侧「出战」加入队伍后配置技能）" });
            return;
        }

        string fixKey = !string.IsNullOrEmpty(cData.FixedBasicSkill) ? cData.FixedBasicSkill : member.FixedSkillKey;
        var fixSk = ModDatabase.Instance.GetSkill(fixKey);
        var fixLbl = new Label { Text = $"★ 固定能力：{fixSk?.Name ?? fixKey}", ClipText = true };
        fixLbl.AddThemeColorOverride("font_color", new Color("#FDE047"));
        _deckListBox.AddChild(fixLbl);

        for (int i = 0; i < member.SkillKeys.Count; i++)
        {
            int idx = i;
            var sk = ModDatabase.Instance.GetSkill(member.SkillKeys[i]);
            var hbox = new HBoxContainer();
            var lbl = new Label { Text = $"{i + 1}. {sk?.Name ?? member.SkillKeys[i]} ({sk?.UseAp ?? 0}费)", SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipText = true };
            lbl.AddThemeFontSizeOverride("font_size", 12);
            if (sk != null)
            {
                var csk = sk;
                lbl.MouseFilter = MouseFilterEnum.Stop;
                lbl.MouseEntered += () => _inspector.ShowSkill(InspectorHelper.DescribeSkillData(csk, cData.Name, cData.Key), lbl.GetGlobalRect().GetCenter());
                lbl.MouseExited += () => _inspector.HideInspector();
            }
            hbox.AddChild(lbl);
            var rmBtn = new Button { Text = "×", CustomMinimumSize = new Vector2(28, 24), FocusMode = FocusModeEnum.None };
            rmBtn.Pressed += () => { SfxManager.Play(SfxManager.UiCancel, -11f); member.SkillKeys.RemoveAt(idx); RefreshAll(); };
            hbox.AddChild(rmBtn);
            _deckListBox.AddChild(hbox);
        }

        var modEquips = ModDatabase.Instance.Equips.Values
            .Where(e => e.ModName.Equals(cData.ModName, StringComparison.OrdinalIgnoreCase)).ToList();
        if (modEquips.Count > 0)
        {
            var eqHeader = new Label { Text = "\n专属装备：" };
            eqHeader.AddThemeColorOverride("font_color", new Color("#38BDF8"));
            _deckListBox.AddChild(eqHeader);
            foreach (var eq in modEquips)
            {
                var cb = new CheckBox
                {
                    Text = eq.Name,
                    ButtonPressed = member.EquipKeys.Contains(eq.Key),
                    TooltipText = RichTextHelper.ToPlainText(eq.Description)
                };
                cb.Toggled += on =>
                {
                    SfxManager.Play(SfxManager.UiClick, -10f);
                    if (on && !member.EquipKeys.Contains(eq.Key)) member.EquipKeys.Add(eq.Key);
                    else if (!on) member.EquipKeys.Remove(eq.Key);
                };
                _deckListBox.AddChild(cb);
            }
        }
    }

    private static string GetRoleIconRel(string charKey) => charKey switch
    {
        "HakureiReimu" => "UI/role_heal.png",
        "HinanawiTenshi" => "UI/role_tank.png",
        _ => "UI/role_deal.png"
    };
}
