using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Content;
using FeiyapCArk.Core.Data;
using Godot;

namespace FeiyapCArk.UI;

/// <summary>
/// Faithful 1:1 recreation of original Chrono Ark battle UI:
/// - Top-center Turn Crest + Black Fog Cloud Counter
/// - Top-left Relic shelf, [Q] End Turn / [R] Cast List / [Shift] Exchange command bar, Mana crystals + Deck count
/// - Left vertical numbered horizontal skill strips (1..10) with owner face, Image_1 banner, diamond AP orb, exterior swift/keyword icons
/// - Center towering Boss full-body illustration with compact bottom Buff strip, crimson HP bar, and hourglass countdowns
/// - Right CASTING LIST panel showing queued enemy & ally countdown skills
/// - Bottom full-width 4-ally formation strip with floating Buff icons above, 405x117 portrait banners, overlapping Fixed Basic Skill icon + AP diamond, and iconic red+lime-green dual HP/Recovery bar
/// </summary>
public partial class BattleView : Control
{
    public event Action? OnReturnToSetup;
    public event Action<string>? OnBgmRequested;

    private BattleSystem _battle = null!;
    private BattleSetupConfig _lastConfig = null!;

    private Skill? _selectedSkill;
    private bool _exchangeMode;
    private bool _bgmMuted;
    private bool _sfxMuted;

    // Layers
    private BattleBackdrop _backdrop = null!;
    private BattleVfxLayer _vfx = null!;
    private InspectorPopup _inspector = null!;

    // Top-center Turn & Fog
    private Label _turnNumLbl = null!;
    private Label _fogNumLbl = null!;
    private Control _fogBadge = null!;
    private TextureRect? _fogCloudTex;

    // Top-left Relics, Command Bar, Mana & Hand Strips
    private HBoxContainer _relicBar = null!;
    private Button _endTurnBtn = null!;
    private TextureRect? _endTurnFx;
    private Button _castListToggleBtn = null!;
    private Button _exchangeBtn = null!;
    private TextureRect? _exchangeFx;
    private Label _manaNumLbl = null!;
    private HBoxContainer _manaCrystalsBox = null!;
    private Label _deckCountLbl = null!;
    private VBoxContainer _handColumn = null!;

    // Top-right System & Casting List
    private Button _muteBtn = null!;
    private Button _sfxMuteBtn = null!;
    private PanelContainer _castingPanel = null!;
    private VBoxContainer _castingListBox = null!;

    // Center Arena
    private HBoxContainer _enemyStageRow = null!;
    private Label _targetPromptBanner = null!;
    private TextureRect? _bossHpShotOverlay;

    // Bottom Party Dock
    private Label _pileDeckLbl = null!;
    private Label _pileDiscardLbl = null!;
    private Label _pileBanishLbl = null!;
    private Button _cancelTargetBtn = null!;
    private HBoxContainer _allyRow = null!;

    // Overlays
    private PanelContainer _logPanel = null!;
    private RichTextLabel _logText = null!;
    private PanelContainer _choiceOverlay = null!;
    private Label _choiceTitle = null!;
    private GridContainer _choiceOptionsGrid = null!;
    private Button _choiceCancelBtn = null!;
    private PanelContainer _outcomeOverlay = null!;
    private Label _outcomeTitle = null!;

    // Unit anchor registry & Boss idle breathing
    private readonly Dictionary<BattleChar, Control> _unitAnchors = new();
    private readonly List<BattleEvent> _pendingVfxEvents = new();
    private float _idleTime;
    private Control? _bossSpriteNode;
    private Vector2 _bossBasePos;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ClipContents = true;
        BuildLayout();
    }

    public override void _Process(double delta)
    {
        _idleTime += (float)delta;
        if (_bossSpriteNode != null && IsInstanceValid(_bossSpriteNode))
            _bossSpriteNode.Position = _bossBasePos + new Vector2(0, Mathf.Sin(_idleTime * 2.0f) * 6.0f);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || _battle == null || _battle.Outcome != BattleOutcome.Ongoing) return;
        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Right)
        {
            if (_selectedSkill != null || _exchangeMode)
            {
                SfxManager.Play(SfxManager.UiCancel, -10f);
                _selectedSkill = null;
                _exchangeMode = false;
                RefreshAll();
            }
            return;
        }
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (_battle.PendingChoice != null) return;

        switch (key.Keycode)
        {
            case Key.Q:
                TriggerEndTurn();
                break;
            case Key.Shift:
                ToggleExchangeMode();
                break;
            case Key.R:
                SfxManager.Play(SfxManager.UiClick, -10f);
                _castingPanel.Visible = !_castingPanel.Visible;
                break;
            case Key.Escape:
                if (_selectedSkill != null || _exchangeMode)
                    SfxManager.Play(SfxManager.UiCancel, -10f);
                _selectedSkill = null;
                _exchangeMode = false;
                RefreshAll();
                break;
            case >= Key.Key1 and <= Key.Key9:
                TriggerHandHotkey((int)(key.Keycode - Key.Key1));
                break;
            case Key.Key0:
                TriggerHandHotkey(9);
                break;
        }
    }

    private void TriggerHandHotkey(int index)
    {
        if (index < 0 || index >= _battle.AllyTeam.Skills.Count) return;
        var sk = _battle.AllyTeam.Skills[index];
        _inspector.HideInspector();
        if (_exchangeMode)
        {
            SfxManager.Play(SfxManager.CardShuffle, -6f);
            _battle.AllyTeam.ExchangeSkill(sk);
            _exchangeMode = false;
            RefreshAll();
        }
        else
        {
            SfxManager.Play(SfxManager.CardPick, -7f);
            OnSkillCardClicked(sk);
        }
    }

    private void TriggerEndTurn()
    {
        if (!_battle.IsPlayerTurn || _battle.PendingChoice != null || _battle.Outcome != BattleOutcome.Ongoing) return;
        SfxManager.Play(SfxManager.UiClick, -6f);
        _selectedSkill = null;
        _exchangeMode = false;
        _inspector.HideInspector();
        _battle.EndPlayerTurn();
        if (_battle.TurnNum >= _battle.FogTurn)
            SfxManager.Play(SfxManager.Fog, -12f, 1.0f, 1200);
        RefreshAll();
        FlushPendingVfxDeferred();
    }

    private void ToggleExchangeMode()
    {
        if (!_exchangeMode && _battle.AllyTeam.WaitCount <= 0) return;
        SfxManager.Play(SfxManager.UiClick, -8f);
        _selectedSkill = null;
        _exchangeMode = !_exchangeMode;
        RefreshAll();
    }

    public string GetLayoutDiagnostics()
    {
        var vp = GetViewportRect().Size;
        var endRect = _endTurnBtn.GetGlobalRect();
        var castRect = _castingPanel.GetGlobalRect();
        var allyRects = _allyRow.GetChildren().OfType<Control>().Select(c => c.GetGlobalRect()).ToList();
        float maxAllyRight = allyRects.Count > 0 ? allyRects.Max(r => r.End.X) : 0;
        float maxAllyBottom = allyRects.Count > 0 ? allyRects.Max(r => r.End.Y) : 0;
        return $"VP={vp.X}x{vp.Y} | AllyCount={allyRects.Count} MaxRight={maxAllyRight:0} MaxBottom={maxAllyBottom:0} | CastRight={castRect.End.X:0} | EndTurn={endRect.Position.X:0},{endRect.Position.Y:0}";
    }

    public void StartNewBattle(BattleSetupConfig config)
    {
        _lastConfig = config;
        _selectedSkill = null;
        _exchangeMode = false;
        _pendingVfxEvents.Clear();
        _inspector.HideInspector();

        _battle = new BattleSystem();
        _battle.OnEvent += HandleBattleEvent;
        _battle.StartBattle(config);

        _backdrop.IsPhase2 = false;
        UpdateBackdropState();
        SfxManager.Play(SfxManager.BattleStart, -6f, 1.0f, 300);

        if (!_bgmMuted && !string.IsNullOrEmpty(_battle.CurrentBgmKey))
            OnBgmRequested?.Invoke(_battle.CurrentBgmKey);

        RefreshAll();
        FlushPendingVfxDeferred();
    }

    private void HandleBattleEvent(BattleEvent ev)
    {
        if (ev.Type == BattleEventType.BgmChanged && !_bgmMuted && !string.IsNullOrEmpty(ev.Message))
            OnBgmRequested?.Invoke(ev.Message);

        if (ev.Type is BattleEventType.DamageDealt or BattleEventType.Healed or BattleEventType.Dodged
            or BattleEventType.TextPopup or BattleEventType.PhaseChanged or BattleEventType.SkillUsed or BattleEventType.BuffAdded)
        {
            _pendingVfxEvents.Add(ev);
        }
    }

    private void FlushPendingVfxDeferred() => CallDeferred(MethodName.PlayQueuedVfx);

    private void PlayQueuedVfx()
    {
        if (_pendingVfxEvents.Count == 0) return;
        var batch = new List<BattleEvent>(_pendingVfxEvents);
        _pendingVfxEvents.Clear();

        int buffVfxShown = 0;
        int dmgShown = 0;

        foreach (var ev in batch)
        {
            Vector2 targetPos = GetUnitCenter(ev.Target, fallbackEnemy: ev.Target != null && !ev.Target.IsAlly);
            Vector2 sourcePos = ev.Source != null
                ? GetUnitCenter(ev.Source, fallbackEnemy: !ev.Source.IsAlly)
                : new Vector2(Size.X * 0.16f, Size.Y * 0.42f);

            switch (ev.Type)
            {
                case BattleEventType.SkillUsed:
                {
                    bool isDramatic = ev.Value > 0 || (ev.Source != null && !ev.Source.IsAlly);
                    Color accent = ev.Source != null ? AssetLoader.GetCharAccentColor(ev.Source.Key) : new Color("#F59E0B");
                    if (ev.Source != null && !ev.Source.IsAlly) accent = new Color("#F43F5E");
                    _vfx.SpawnSpellBanner(ev.Source?.Name ?? "露西", ev.Message, accent, isDramatic);
                    if (ev.Source != null) PulseUnit(ev.Source, accent);
                    break;
                }
                case BattleEventType.DamageDealt:
                {
                    if (dmgShown < 12)
                    {
                        Color col = ev.Source != null ? AssetLoader.GetCharAccentColor(ev.Source.Key) : new Color("#F87171");
                        if (ev.Source != null && !ev.Source.IsAlly) col = new Color("#F43F5E");
                        _vfx.SpawnAttackEffect(sourcePos, targetPos, col, ev.IsCrit, ev.IsPain);
                        Color txtCol = ev.IsPain ? new Color("#E879F9") : (ev.IsCrit ? new Color("#FDE047") : new Color("#FCA5A5"));
                        _vfx.SpawnFloatingText(targetPos, ev.Message, txtCol, ev.IsCrit ? 32 : 24);
                        if (ev.Target != null) ShakeUnit(ev.Target);
                        if (dmgShown == 0)
                        {
                            bool enemyHit = ev.Source != null && !ev.Source.IsAlly;
                            SfxManager.Play(enemyHit ? SfxManager.SlashEnemy : SfxManager.SlashAlly, ev.IsCrit ? -4f : -7f, ev.IsCrit ? 1.12f : 1.0f, 55);
                        }
                        dmgShown++;
                    }
                    break;
                }
                case BattleEventType.Healed:
                    _vfx.SpawnHealEffect(targetPos, ev.IsCrit);
                    _vfx.SpawnFloatingText(targetPos, ev.Message, new Color("#4ADE80"), ev.IsCrit ? 26 : 22);
                    SfxManager.Play(SfxManager.Heal, -7f, 1.0f, 80);
                    break;
                case BattleEventType.Dodged:
                    _vfx.SpawnFloatingText(targetPos, "闪避!", new Color("#38BDF8"), 22);
                    SfxManager.Play(SfxManager.UiHover, -8f, 1.35f, 60);
                    break;
                case BattleEventType.TextPopup:
                    _vfx.SpawnFloatingText(targetPos, ev.Message, new Color("#BAE6FD"), 18);
                    break;
                case BattleEventType.BuffAdded:
                    if (buffVfxShown < 3)
                    {
                        _vfx.SpawnBuffEffect(targetPos, isDebuff: false);
                        if (buffVfxShown == 0)
                        {
                            bool isShield = ev.Message.Contains("护盾") || ev.Message.Contains("屏障") || ev.Message.Contains("保护");
                            SfxManager.Play(isShield ? SfxManager.Shield : SfxManager.Buff, -9f, 1.0f, 90);
                        }
                        buffVfxShown++;
                    }
                    break;
                case BattleEventType.PhaseChanged:
                    _backdrop.IsPhase2 = true;
                    _vfx.SpawnSpellBanner("比那名居天子", ev.Message, new Color("#F43F5E"), isDramatic: true);
                    SfxManager.Play(SfxManager.Phase2, -4f, 1.0f, 300);
                    break;
            }
        }
    }

    private Vector2 GetUnitCenter(BattleChar? unit, bool fallbackEnemy)
    {
        if (unit != null && _unitAnchors.TryGetValue(unit, out var ctrl) && IsInstanceValid(ctrl))
            return ctrl.GetGlobalRect().GetCenter();
        Vector2 sz = Size.X > 1 ? Size : new Vector2(1600, 900);
        return fallbackEnemy ? new Vector2(sz.X * 0.52f, sz.Y * 0.36f) : new Vector2(sz.X * 0.55f, sz.Y * 0.88f);
    }

    private void ShakeUnit(BattleChar unit)
    {
        if (!_unitAnchors.TryGetValue(unit, out var ctrl) || !IsInstanceValid(ctrl)) return;
        Color orig = ctrl.Modulate;
        var tw = CreateTween();
        tw.TweenProperty(ctrl, "modulate", new Color(1.55f, 0.55f, 0.55f, 1f), 0.06f);
        tw.TweenProperty(ctrl, "modulate", orig, 0.18f);

        if (unit is BattleEnemy enemy && enemy.IsBoss && _bossHpShotOverlay != null && IsInstanceValid(_bossHpShotOverlay))
        {
            _bossHpShotOverlay.Modulate = new Color(1f, 1f, 1f, 0.95f);
            var htw = CreateTween();
            htw.TweenProperty(_bossHpShotOverlay, "modulate:a", 0f, 0.28f);
        }
    }

    private void PulseUnit(BattleChar unit, Color accent)
    {
        if (!_unitAnchors.TryGetValue(unit, out var ctrl) || !IsInstanceValid(ctrl)) return;
        Color orig = ctrl.Modulate;
        var tw = CreateTween();
        tw.TweenProperty(ctrl, "modulate", Colors.White.Lerp(accent, 0.35f) * 1.15f, 0.08f);
        tw.TweenProperty(ctrl, "modulate", orig, 0.2f);
    }

    private void UpdateBackdropState()
    {
        if (_battle == null) return;
        float fogRatio = _battle.FogTurn <= 0 ? 1f : Math.Clamp((float)_battle.TurnNum / _battle.FogTurn, 0f, 1.2f);
        _backdrop.FogIntensity = fogRatio >= 0.6f ? (fogRatio - 0.5f) * 1.5f : 0f;
        _backdrop.HasNearDeathAlly = _battle.AllyList.Any(a => !a.IsDead && a.BuffFind("B_Neardeath"));
        var boss = _battle.EnemyList.FirstOrDefault(e => e.IsBoss);
        if (boss != null && boss.BuffReturn("Boss_B_Tenshi_P") is Boss_B_Tenshi_P bp && bp.Phase >= 2)
            _backdrop.IsPhase2 = true;
    }

    private void BuildLayout()
    {
        // 0. Fullscreen gothic/shrine Chrono Ark backdrop
        _backdrop = new BattleBackdrop();
        AddChild(_backdrop);

        // ============================================================
        // 1. CENTER GRAND BOSS BATTLEFIELD (anchors: 22%..80% X, 5%..81% Y)
        // ============================================================
        var arenaHost = new Control
        {
            AnchorLeft = 0.23f,
            AnchorRight = 0.80f,
            AnchorTop = 0.05f,
            AnchorBottom = 0.81f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(arenaHost);

        _enemyStageRow = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _enemyStageRow.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _enemyStageRow.AddThemeConstantOverride("separation", 24);
        arenaHost.AddChild(_enemyStageRow);

        // ============================================================
        // 2. TOP-CENTER OFFICIAL TURN TRIANGLE + BLACK FOG CLOUD
        // ============================================================
        var topCenterHBox = new HBoxContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0f,
            AnchorBottom = 0f,
            OffsetLeft = -114,
            OffsetRight = 124,
            OffsetTop = 0,
            OffsetBottom = 68,
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        topCenterHBox.AddThemeConstantOverride("separation", 4);
        AddChild(topCenterHBox);

        var turnCrest = new Control { CustomMinimumSize = new Vector2(154, 64), MouseFilter = MouseFilterEnum.Ignore };
        topCenterHBox.AddChild(turnCrest);

        var turnFx = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex("UI/turn_triangle_fx.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Modulate = new Color(1f, 0.92f, 0.78f, 0.55f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        turnFx.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        turnCrest.AddChild(turnFx);

        var turnBg = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex("UI/turn_triangle.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        turnBg.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        turnCrest.AddChild(turnBg);

        var turnV = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Begin, MouseFilter = MouseFilterEnum.Ignore };
        turnV.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        turnV.OffsetTop = 2;
        turnV.AddThemeConstantOverride("separation", -4);
        turnCrest.AddChild(turnV);

        _turnNumLbl = new Label { Text = "1", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        _turnNumLbl.AddThemeFontSizeOverride("font_size", 24);
        _turnNumLbl.AddThemeColorOverride("font_color", Colors.White);
        _turnNumLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _turnNumLbl.AddThemeConstantOverride("outline_size", 4);
        turnV.AddChild(_turnNumLbl);

        var turnSub = new Label { Text = "Turn", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        turnSub.AddThemeFontSizeOverride("font_size", 11);
        turnSub.AddThemeColorOverride("font_color", new Color("#E2E8F0"));
        turnSub.AddThemeColorOverride("font_outline_color", Colors.Black);
        turnSub.AddThemeConstantOverride("outline_size", 3);
        turnV.AddChild(turnSub);

        _fogBadge = new Control
        {
            CustomMinimumSize = new Vector2(68, 50),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            TooltipText = "黑雾剩余回合：归零后每回合结束全体受到递增痛苦伤害"
        };
        topCenterHBox.AddChild(_fogBadge);

        _fogCloudTex = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex("UI/fog_cloud.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _fogCloudTex.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _fogBadge.AddChild(_fogCloudTex);

        _fogNumLbl = new Label
        {
            Text = "9",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _fogNumLbl.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _fogNumLbl.OffsetTop = 4;
        _fogNumLbl.AddThemeFontSizeOverride("font_size", 19);
        _fogNumLbl.AddThemeColorOverride("font_color", new Color("#FB923C"));
        _fogNumLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _fogNumLbl.AddThemeConstantOverride("outline_size", 4);
        _fogBadge.AddChild(_fogNumLbl);

        // ============================================================
        // 3. TOP-LEFT RELICS + OFFICIAL COMMAND BAR + MANA + HAND STRIPS
        // ============================================================
        var leftDock = new VBoxContainer
        {
            AnchorLeft = 0f,
            AnchorRight = 0f,
            AnchorTop = 0f,
            AnchorBottom = 0.81f,
            OffsetLeft = 10,
            OffsetRight = 412,
            OffsetTop = 8,
            OffsetBottom = -4
        };
        leftDock.AddThemeConstantOverride("separation", 6);
        AddChild(leftDock);

        // 3a. Relic shelf (top-left) framed with official CharacterWindow + Relic Pouch
        var relicFrame = new PanelContainer { CustomMinimumSize = new Vector2(0, 42) };
        relicFrame.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/char_window.png", 10, 8, 10, 8, 6, 4, 6, 4,
            new Color(1f, 1f, 1f, 0.90f), new Color(0.06f, 0.07f, 0.13f, 0.88f), new Color("#C8A86B")));
        leftDock.AddChild(relicFrame);

        var relicOuter = new HBoxContainer();
        relicOuter.AddThemeConstantOverride("separation", 6);
        relicFrame.AddChild(relicOuter);

        var pouchIcon = AssetLoader.MakeIconRect("UI/icon_relic_pouch.png", new Vector2(28, 28));
        if (pouchIcon.Texture != null) relicOuter.AddChild(pouchIcon);

        _relicBar = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _relicBar.AddThemeConstantOverride("separation", 6);
        relicOuter.AddChild(_relicBar);

        // 3b. [Q] Official End Turn | [R] Cast List | [Shift] Exchange Bar
        var cmdRow = new HBoxContainer { CustomMinimumSize = new Vector2(0, 42) };
        cmdRow.AddThemeConstantOverride("separation", 6);
        leftDock.AddChild(cmdRow);

        var endTurnHost = new Control { CustomMinimumSize = new Vector2(158, 40) };
        cmdRow.AddChild(endTurnHost);

        _endTurnBtn = MakeOfficialEndTurnButton();
        _endTurnBtn.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _endTurnBtn.Pressed += TriggerEndTurn;
        endTurnHost.AddChild(_endTurnBtn);

        _endTurnFx = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex("UI/btn_turn_fx.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Modulate = new Color(1f, 0.92f, 0.72f, 0.70f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        _endTurnFx.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        endTurnHost.AddChild(_endTurnFx);

        _castListToggleBtn = MakeOfficialIconCmdButton("[R] 行动表", "UI/icon_action_btn.png", 104);
        _castListToggleBtn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.UiClick, -9f);
            _castingPanel.Visible = !_castingPanel.Visible;
        };
        cmdRow.AddChild(_castListToggleBtn);

        var exchHost = new Control { CustomMinimumSize = new Vector2(118, 40) };
        cmdRow.AddChild(exchHost);

        _exchangeBtn = MakeOfficialIconCmdButton("[Shift] 换牌 1", "UI/icon_exchange.png", 118);
        _exchangeBtn.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _exchangeBtn.Pressed += ToggleExchangeMode;
        exchHost.AddChild(_exchangeBtn);

        _exchangeFx = new TextureRect
        {
            Texture = AssetLoader.LoadChronoTex("UI/exchange_wait_fx.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _exchangeFx.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        exchHost.AddChild(_exchangeFx);

        // 3c. Official Mana Text + Mana Gems + Deck Icon Count row
        var manaRow = new HBoxContainer { CustomMinimumSize = new Vector2(0, 30) };
        manaRow.AddThemeConstantOverride("separation", 6);
        leftDock.AddChild(manaRow);

        var manaTitleTex = AssetLoader.MakeIconRect("UI/mana_text.png", new Vector2(62, 18));
        if (manaTitleTex.Texture != null)
        {
            manaRow.AddChild(manaTitleTex);
        }
        else
        {
            var manaTitle = new Label { Text = "Mana", VerticalAlignment = VerticalAlignment.Center };
            manaTitle.AddThemeFontSizeOverride("font_size", 13);
            manaTitle.AddThemeColorOverride("font_color", new Color("#CBD5E1"));
            manaRow.AddChild(manaTitle);
        }

        _manaNumLbl = new Label { Text = "6", VerticalAlignment = VerticalAlignment.Center };
        _manaNumLbl.AddThemeFontSizeOverride("font_size", 22);
        _manaNumLbl.AddThemeColorOverride("font_color", Colors.White);
        _manaNumLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _manaNumLbl.AddThemeConstantOverride("outline_size", 4);
        manaRow.AddChild(_manaNumLbl);

        _manaCrystalsBox = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, Alignment = BoxContainer.AlignmentMode.Begin };
        _manaCrystalsBox.AddThemeConstantOverride("separation", 2);
        manaRow.AddChild(_manaCrystalsBox);

        var deckRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Stop };
        deckRow.AddThemeConstantOverride("separation", 3);
        manaRow.AddChild(deckRow);

        var deckIcon = AssetLoader.MakeIconRect("UI/icon_deck.png", new Vector2(22, 22));
        if (deckIcon.Texture != null) deckRow.AddChild(deckIcon);

        _deckCountLbl = new Label
        {
            Text = "24",
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Stop
        };
        _deckCountLbl.AddThemeFontSizeOverride("font_size", 16);
        _deckCountLbl.AddThemeColorOverride("font_color", new Color("#F8FAFC"));
        _deckCountLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _deckCountLbl.AddThemeConstantOverride("outline_size", 3);
        deckRow.AddChild(_deckCountLbl);

        // 3d. Vertical Hand Skill Strip Stack (1..10)
        _handColumn = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        _handColumn.AddThemeConstantOverride("separation", 4);
        leftDock.AddChild(_handColumn);

        // ============================================================
        // 4. TOP-RIGHT SYSTEM BUTTONS & OFFICIAL RIGHT-SIDE CASTING LIST
        // ============================================================
        var sysRow = new HBoxContainer
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            AnchorTop = 0f,
            AnchorBottom = 0f,
            OffsetLeft = -362,
            OffsetRight = -10,
            OffsetTop = 8,
            OffsetBottom = 38,
            Alignment = BoxContainer.AlignmentMode.End
        };
        sysRow.AddThemeConstantOverride("separation", 6);
        AddChild(sysRow);

        var logBtn = MakeSmallSysBtn("日志");
        logBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -10f); _logPanel.Visible = !_logPanel.Visible; };
        sysRow.AddChild(logBtn);

        _muteBtn = MakeSmallSysBtn("BGM:开");
        _muteBtn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.UiClick, -10f);
            _bgmMuted = !_bgmMuted;
            _muteBtn.Text = _bgmMuted ? "BGM:关" : "BGM:开";
            OnBgmRequested?.Invoke(_bgmMuted ? "" : _battle.CurrentBgmKey);
        };
        sysRow.AddChild(_muteBtn);

        _sfxMuteBtn = MakeSmallSysBtn("音效:开");
        _sfxMuteBtn.Pressed += () =>
        {
            _sfxMuted = !_sfxMuted;
            SfxManager.Muted = _sfxMuted;
            _sfxMuteBtn.Text = _sfxMuted ? "音效:关" : "音效:开";
            if (!_sfxMuted) SfxManager.Play(SfxManager.UiClick, -8f);
        };
        sysRow.AddChild(_sfxMuteBtn);

        var restartBtn = MakeSmallSysBtn("重开");
        restartBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -8f); if (_lastConfig != null) StartNewBattle(_lastConfig); };
        sysRow.AddChild(restartBtn);

        var backBtn = MakeSmallSysBtn("编队");
        backBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -8f); _inspector.HideInspector(); OnReturnToSetup?.Invoke(); };
        sysRow.AddChild(backBtn);

        // Right-Side CASTING LIST Panel framed with official New_Window + Counting list header
        _castingPanel = new PanelContainer
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            AnchorTop = 0f,
            AnchorBottom = 0f,
            OffsetLeft = -308,
            OffsetRight = -10,
            OffsetTop = 148,
            OffsetBottom = 520
        };
        _castingPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 16, 16, 16, 16, 8, 8, 8, 8,
            new Color(1f, 1f, 1f, 0.90f), new Color(0.05f, 0.07f, 0.12f, 0.84f), new Color("#475569", 0.85f)));
        AddChild(_castingPanel);

        var castV = new VBoxContainer();
        castV.AddThemeConstantOverride("separation", 6);
        _castingPanel.AddChild(castV);

        var castHdrTex = AssetLoader.LoadChronoTex("UI/casting_list_header.png");
        if (castHdrTex != null)
        {
            castV.AddChild(new TextureRect
            {
                Texture = castHdrTex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                CustomMinimumSize = new Vector2(0, 38),
                MouseFilter = MouseFilterEnum.Ignore
            });
        }
        else
        {
            var castHdr = new Label { Text = "CASTING LIST", HorizontalAlignment = HorizontalAlignment.Right };
            castHdr.AddThemeFontSizeOverride("font_size", 14);
            castHdr.AddThemeColorOverride("font_color", new Color("#E2E8F0"));
            castV.AddChild(castHdr);
            castV.AddChild(new HSeparator());
        }

        var castScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        castV.AddChild(castScroll);
        _castingListBox = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _castingListBox.AddThemeConstantOverride("separation", 5);
        castScroll.AddChild(_castingListBox);

        // Target / Exchange Prompt Banner (floating quietly above bottom bar)
        _targetPromptBanner = new Label
        {
            Visible = false,
            AnchorLeft = 0.28f,
            AnchorRight = 0.76f,
            AnchorTop = 0.77f,
            AnchorBottom = 0.81f,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        _targetPromptBanner.AddThemeFontSizeOverride("font_size", 16);
        _targetPromptBanner.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        _targetPromptBanner.AddThemeColorOverride("font_outline_color", Colors.Black);
        _targetPromptBanner.AddThemeConstantOverride("outline_size", 4);
        AddChild(_targetPromptBanner);

        // ============================================================
        // 5. BOTTOM FULL-WIDTH 4-ALLY CHRONO ARK FORMATION BAR
        // ============================================================
        var bottomDock = new HBoxContainer
        {
            AnchorLeft = 0f,
            AnchorRight = 1f,
            AnchorTop = 1f,
            AnchorBottom = 1f,
            OffsetLeft = 8,
            OffsetRight = -8,
            OffsetTop = -158,
            OffsetBottom = -6
        };
        bottomDock.AddThemeConstantOverride("separation", 10);
        AddChild(bottomDock);

        // 5a. Bottom-left Lucy / Deck Piles corner (112px wide)
        var commanderPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(112, 128),
            SizeFlagsVertical = SizeFlags.ShrinkEnd
        };
        commanderPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/char_window.png", 10, 10, 10, 10, 8, 6, 8, 6,
            new Color(1f, 1f, 1f, 0.94f), new Color(0.07f, 0.08f, 0.14f, 0.90f), new Color("#C8A86B")));
        bottomDock.AddChild(commanderPanel);

        var cmdV = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        cmdV.AddThemeConstantOverride("separation", 4);
        commanderPanel.AddChild(cmdV);

        var cmdTitle = new Label { Text = "幻想乡调查团", HorizontalAlignment = HorizontalAlignment.Center };
        cmdTitle.AddThemeFontSizeOverride("font_size", 12);
        cmdTitle.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        cmdV.AddChild(cmdTitle);

        _pileDeckLbl = AddPileCounterRow(cmdV, "UI/icon_deck.png", "牌库 24", new Color("#E2E8F0"));
        _pileDiscardLbl = AddPileCounterRow(cmdV, "UI/icon_discard.png", "弃牌 0", new Color("#CBD5E1"));
        _pileBanishLbl = AddPileCounterRow(cmdV, "UI/icon_banish.png", "放逐 0", new Color("#94A3B8"));

        _cancelTargetBtn = new Button { Text = "取消(Esc)", Visible = false, CustomMinimumSize = new Vector2(0, 22) };
        _cancelTargetBtn.AddThemeFontSizeOverride("font_size", 11);
        _cancelTargetBtn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.UiCancel, -10f);
            _selectedSkill = null;
            _exchangeMode = false;
            RefreshAll();
        };
        cmdV.AddChild(_cancelTargetBtn);

        // 5b. 4 Equal Ally Plates
        _allyRow = new HBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        _allyRow.AddThemeConstantOverride("separation", 10);
        bottomDock.AddChild(_allyRow);

        // === LOG PANEL ===
        _logPanel = new PanelContainer
        {
            Visible = false,
            AnchorLeft = 0.62f,
            AnchorTop = 0.06f,
            AnchorRight = 0.99f,
            AnchorBottom = 0.72f,
            ZIndex = 45
        };
        _logPanel.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 18, 18, 18, 18, 12, 12, 12, 12,
            new Color(1f, 1f, 1f, 0.96f), new Color(0.05f, 0.07f, 0.12f, 0.96f), new Color("#64748B")));
        AddChild(_logPanel);

        var logVBox = new VBoxContainer();
        _logPanel.AddChild(logVBox);
        var logHdr = new HBoxContainer();
        logHdr.AddChild(new Label { Text = "战斗日志", SizeFlagsHorizontal = SizeFlags.ExpandFill });
        var closeLog = new Button { Text = "×" };
        closeLog.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -10f); _logPanel.Visible = false; };
        logHdr.AddChild(closeLog);
        logVBox.AddChild(logHdr);

        _logText = new RichTextLabel { SizeFlagsVertical = SizeFlags.ExpandFill, ScrollFollowing = true };
        _logText.AddThemeFontSizeOverride("normal_font_size", 12);
        logVBox.AddChild(_logText);

        // === SKILL CHOICE MODAL ===
        _choiceOverlay = new PanelContainer { Visible = false, ZIndex = 60 };
        _choiceOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _choiceOverlay.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(new Color(0, 0, 0, 0.80f), Colors.Transparent, 0, 0, 30));
        AddChild(_choiceOverlay);

        var choiceCenter = new CenterContainer();
        _choiceOverlay.AddChild(choiceCenter);

        var choiceBox = new PanelContainer { CustomMinimumSize = new Vector2(1060, 480) };
        choiceBox.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 20, 20, 20, 20, 20, 18, 20, 18,
            Colors.White, new Color("#0E1422"), new Color("#C8A86B")));
        choiceCenter.AddChild(choiceBox);

        var choiceVBox = new VBoxContainer();
        choiceVBox.AddThemeConstantOverride("separation", 12);
        choiceBox.AddChild(choiceVBox);

        _choiceTitle = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        _choiceTitle.AddThemeFontSizeOverride("font_size", 22);
        _choiceTitle.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        choiceVBox.AddChild(_choiceTitle);

        var choiceScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(1010, 350) };
        choiceVBox.AddChild(choiceScroll);
        _choiceOptionsGrid = new GridContainer { Columns = 5, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _choiceOptionsGrid.AddThemeConstantOverride("h_separation", 10);
        _choiceOptionsGrid.AddThemeConstantOverride("v_separation", 10);
        choiceScroll.AddChild(_choiceOptionsGrid);

        _choiceCancelBtn = new Button { Text = "取消选择", CustomMinimumSize = new Vector2(140, 36), SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
        _choiceCancelBtn.Pressed += () => { SfxManager.Play(SfxManager.UiCancel, -9f); _inspector.HideInspector(); _battle.CancelSkillChoice(); RefreshAll(); };
        choiceVBox.AddChild(_choiceCancelBtn);

        // === OUTCOME OVERLAY ===
        _outcomeOverlay = new PanelContainer { Visible = false, ZIndex = 70 };
        _outcomeOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _outcomeOverlay.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(new Color(0, 0, 0, 0.82f), Colors.Transparent, 0, 0, 40));
        AddChild(_outcomeOverlay);

        var outCenter = new CenterContainer();
        _outcomeOverlay.AddChild(outCenter);
        var outCard = new PanelContainer { CustomMinimumSize = new Vector2(500, 240) };
        outCard.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
            "UI/panel_window.png", 20, 20, 20, 20, 24, 24, 24, 24,
            Colors.White, new Color("#11172A"), new Color("#C8A86B")));
        outCenter.AddChild(outCard);
        var outVBox = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        outVBox.AddThemeConstantOverride("separation", 20);
        outCard.AddChild(outVBox);

        _outcomeTitle = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        _outcomeTitle.AddThemeFontSizeOverride("font_size", 28);
        outVBox.AddChild(_outcomeTitle);

        var outBtns = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        outBtns.AddThemeConstantOverride("separation", 16);
        outVBox.AddChild(outBtns);
        var retryBtn = new Button { Text = "再战一次", CustomMinimumSize = new Vector2(145, 44) };
        retryBtn.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 10, 6));
        retryBtn.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 10, 6));
        retryBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -8f); StartNewBattle(_lastConfig); };
        outBtns.AddChild(retryBtn);
        var setupBtn = new Button { Text = "返回编队", CustomMinimumSize = new Vector2(145, 44) };
        setupBtn.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 10, 6));
        setupBtn.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 10, 6));
        setupBtn.Pressed += () => { SfxManager.Play(SfxManager.UiClick, -8f); OnReturnToSetup?.Invoke(); };
        outBtns.AddChild(setupBtn);

        // === VFX LAYER & FLOATING MULTI-CARD INSPECTOR ===
        _vfx = new BattleVfxLayer();
        AddChild(_vfx);

        _inspector = new InspectorPopup();
        AddChild(_inspector);
    }

    private static Label AddPileCounterRow(VBoxContainer parent, string iconRel, string initText, Color col)
    {
        var hb = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        hb.AddThemeConstantOverride("separation", 5);
        parent.AddChild(hb);
        var ic = AssetLoader.MakeIconRect(iconRel, new Vector2(15, 15));
        if (ic.Texture != null) hb.AddChild(ic);
        var l = new Label { Text = initText, CustomMinimumSize = new Vector2(56, 0) };
        l.AddThemeFontSizeOverride("font_size", 11);
        l.AddThemeColorOverride("font_color", col);
        hb.AddChild(l);
        return l;
    }

    private static Button MakeOfficialEndTurnButton()
    {
        var b = new Button { Text = "[Q] 结束回合", FocusMode = FocusModeEnum.None };
        b.AddThemeFontSizeOverride("font_size", 14);
        b.AddThemeColorOverride("font_color", new Color("#F8FAFC"));
        b.AddThemeColorOverride("font_outline_color", Colors.Black);
        b.AddThemeConstantOverride("outline_size", 3);
        b.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 8, 4));
        b.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 8, 4));
        b.AddThemeStyleboxOverride("pressed", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_pressed.png", 8, 4));
        b.AddThemeStyleboxOverride("disabled", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_disabled.png", 8, 4, new Color(0.65f, 0.65f, 0.7f, 0.8f)));
        return b;
    }

    private static Button MakeOfficialIconCmdButton(string text, string iconRel, int width)
    {
        var b = new Button
        {
            Text = text,
            Icon = AssetLoader.LoadChronoTex(iconRel),
            ExpandIcon = true,
            CustomMinimumSize = new Vector2(width, 40),
            FocusMode = FocusModeEnum.None
        };
        b.AddThemeFontSizeOverride("font_size", 12);
        b.AddThemeColorOverride("font_color", new Color("#F1F5F9"));
        b.AddThemeColorOverride("font_outline_color", Colors.Black);
        b.AddThemeConstantOverride("outline_size", 3);
        b.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 6, 4));
        b.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 6, 4));
        b.AddThemeStyleboxOverride("pressed", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_pressed.png", 6, 4));
        b.AddThemeStyleboxOverride("disabled", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_disabled.png", 6, 4, new Color(0.6f, 0.6f, 0.65f, 0.75f)));
        return b;
    }

    private static Button MakeSmallSysBtn(string text)
    {
        var b = new Button { Text = text, CustomMinimumSize = new Vector2(64, 28), FocusMode = FocusModeEnum.None };
        b.AddThemeFontSizeOverride("font_size", 12);
        b.AddThemeStyleboxOverride("normal", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_normal.png", 6, 2));
        b.AddThemeStyleboxOverride("hover", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_hover.png", 6, 2));
        b.AddThemeStyleboxOverride("pressed", AssetLoader.MakeButtonTextureStyle("UI/btn_turn_pressed.png", 6, 2));
        return b;
    }

    public void RefreshAll()
    {
        if (_battle == null) return;
        _unitAnchors.Clear();
        _bossSpriteNode = null;
        UpdateBackdropState();

        // Top-center Turn & Fog
        _turnNumLbl.Text = _battle.TurnNum.ToString();
        int fogLeft = _battle.FogTurn - _battle.TurnNum;
        _fogNumLbl.Text = fogLeft > 0 ? fogLeft.ToString() : "雾!";
        _fogNumLbl.AddThemeColorOverride("font_color", fogLeft > 0 ? new Color("#FB923C") : new Color("#F87171"));
        if (_fogCloudTex != null)
            _fogCloudTex.Modulate = fogLeft <= 0 ? new Color(1.25f, 0.65f, 0.72f, 1f) : Colors.White;

        // Prompt banner
        if (_exchangeMode)
        {
            _targetPromptBanner.Text = "🔄 换牌模式：点击左侧任意技能条弃置并重抽 1 张（右键/Esc 取消）";
            _targetPromptBanner.Visible = true;
        }
        else if (_selectedSkill != null)
        {
            _targetPromptBanner.Text = $"🎯 请点击选择「{_selectedSkill.Name}」的目标（右键/Esc 取消）";
            _targetPromptBanner.Visible = true;
        }
        else
        {
            _targetPromptBanner.Visible = false;
        }
        _cancelTargetBtn.Visible = _selectedSkill != null || _exchangeMode;

        RefreshRelics();
        RefreshEnemies();
        RefreshCastingList();
        RefreshAllies();
        RefreshLeftHandDock();
        RefreshLog();
        RefreshChoiceModal();
        RefreshOutcomeModal();
    }

    private void RefreshRelics()
    {
        foreach (Node c in _relicBar.GetChildren()) c.QueueFree();
        if (_battle.Relics.Count == 0)
        {
            var lbl = new Label { Text = "  遗物栏（无）" };
            lbl.AddThemeFontSizeOverride("font_size", 11);
            lbl.AddThemeColorOverride("font_color", new Color("#64748B"));
            _relicBar.AddChild(lbl);
            return;
        }
        foreach (var relic in _battle.Relics)
        {
            var captured = relic;
            var slot = new PanelContainer { CustomMinimumSize = new Vector2(32, 32), MouseFilter = MouseFilterEnum.Stop };
            slot.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(new Color("#14192E"), new Color("#C8A86B"), 1, 4, 2));
            var tex = AssetLoader.LoadTexture(relic.Data.Image, relic.Data.Key);
            if (tex != null)
            {
                slot.AddChild(new TextureRect
                {
                    Texture = tex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    CustomMinimumSize = new Vector2(26, 26),
                    MouseFilter = MouseFilterEnum.Ignore
                });
            }
            else
            {
                var l = new Label { Text = "★", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
                slot.AddChild(l);
            }
            slot.MouseEntered += () => _inspector.ShowPassive(
                $"遗物：{captured.Data.Name}",
                "全局遗物效果",
                captured.Data.Image,
                captured.Data.Key,
                RichTextHelper.ToBBCode(captured.Data.Description),
                slot.GetGlobalRect().GetCenter());
            slot.MouseExited += () => _inspector.HideInspector();
            _relicBar.AddChild(slot);
        }
    }

    private void RefreshEnemies()
    {
        foreach (Node c in _enemyStageRow.GetChildren()) c.QueueFree();
        _bossHpShotOverlay = null;
        bool needsEnemyTarget = _selectedSkill != null && IsSingleEnemyTarget(_selectedSkill.TargetType);

        foreach (var enemy in _battle.EnemyList)
        {
            var slot = new VBoxContainer
            {
                Alignment = BoxContainer.AlignmentMode.End,
                SizeFlagsVertical = SizeFlags.ExpandFill,
                CustomMinimumSize = new Vector2(enemy.IsBoss ? 480 : 220, 0),
                MouseFilter = MouseFilterEnum.Ignore
            };
            slot.AddThemeConstantOverride("separation", 4);
            _enemyStageRow.AddChild(slot);

            // 1. Towering Full-Body Boss Sprite
            var spriteHost = new CenterContainer
            {
                SizeFlagsVertical = SizeFlags.ExpandFill,
                MouseFilter = MouseFilterEnum.Ignore
            };
            slot.AddChild(spriteHost);

            var tex = enemy.IsBoss
                ? AssetLoader.LoadTexture("Boss_Tenshih/Boss_TenshihMainImage.png", enemy.Key)
                : AssetLoader.LoadTexture(enemy.EnemyData.CoverPath, enemy.Key);

            var spriteBtn = new TextureButton
            {
                TextureNormal = tex,
                IgnoreTextureSize = true,
                StretchMode = TextureButton.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(enemy.IsBoss ? 440 : 190, enemy.IsBoss ? 430 : 190),
                Modulate = enemy.IsDead ? new Color(0.35f, 0.35f, 0.35f, 0.5f) : (needsEnemyTarget ? new Color(1.12f, 1.0f, 1.0f, 1f) : Colors.White)
            };
            spriteBtn.Pressed += () => OnEnemyClicked(enemy);
            spriteHost.AddChild(spriteBtn);
            _unitAnchors[enemy] = spriteBtn;

            if (enemy.IsBoss && !enemy.IsDead)
            {
                _bossSpriteNode = spriteBtn;
                _bossBasePos = spriteBtn.Position;
            }

            // 2. Official Chrono Ark Boss Foot HUD (Buffs -> Official Monster HP Bar -> Hourglass Intents)
            var footBox = new VBoxContainer
            {
                CustomMinimumSize = new Vector2(enemy.IsBoss ? 446 : 214, 0),
                SizeFlagsHorizontal = SizeFlags.ShrinkCenter
            };
            footBox.AddThemeConstantOverride("separation", 4);
            slot.AddChild(footBox);

            // Row A: Real PNG Buff Icons directly above HP bar
            var buffFlow = new HFlowContainer { Alignment = FlowContainer.AlignmentMode.Center };
            buffFlow.AddThemeConstantOverride("h_separation", 3);
            buffFlow.AddThemeConstantOverride("v_separation", 3);
            footBox.AddChild(buffFlow);
            PopulateBuffIcons(buffFlow, enemy, maxIcons: 20, iconSize: 28);

            // Row B: Official Chrono Ark Monster HP Bar (Monster hp_Empty + Monster hp + Monster hp_Shot hit glow!)
            var hpBarRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
            hpBarRow.AddThemeConstantOverride("separation", 6);
            footBox.AddChild(hpBarRow);

            if (enemy.IsBoss)
            {
                var bossCrest = AssetLoader.MakeIconRect("UI/icon_boss.png", new Vector2(28, 26));
                if (bossCrest.Texture != null) hpBarRow.AddChild(bossCrest);
            }

            float barW = enemy.IsBoss ? 410f : 206f;
            var hpHost = new Control
            {
                CustomMinimumSize = new Vector2(barW, 28),
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            hpBarRow.AddChild(hpHost);

            // Empty striped track
            var emptyTex = AssetLoader.LoadChronoTex("UI/monster_hp_empty.png");
            if (emptyTex != null)
            {
                var bgTr = new TextureRect
                {
                    Texture = emptyTex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.Scale
                };
                bgTr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                hpHost.AddChild(bgTr);
            }
            else
            {
                var bgRect = new ColorRect { Color = new Color("#1C0B10") };
                bgRect.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                hpHost.AddChild(bgRect);
            }

            // Clipped fill so texture never squashes
            float hpFrac = Math.Clamp((float)enemy.HP / Math.Max(1, enemy.MaxHP), 0f, 1f);
            AddClippedBarLayer(hpHost, hpFrac, "UI/monster_hp_fill.png", new Color("#B91C1C"), 0f, 1f);

            if (enemy.BarrierHP > 0)
            {
                float shFrac = Math.Clamp((float)enemy.BarrierHP / Math.Max(1, enemy.MaxHP), 0f, 1f);
                AddClippedBarLayer(hpHost, shFrac, "UI/char_shield_fill.png", new Color("#38BDF8", 0.85f), 0f, 0.30f, new Color("#7DD3FC"));
            }

            // Targetable gold border highlight
            if (needsEnemyTarget && !enemy.IsDead)
            {
                var tgtBorder = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
                tgtBorder.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                tgtBorder.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(Colors.Transparent, new Color("#FDE047"), 2, 3, 0));
                hpHost.AddChild(tgtBorder);
            }

            // Hit-flash overlay (Monster hp_Shot.png)
            var shotTex = AssetLoader.LoadChronoTex("UI/monster_hp_shot.png");
            if (shotTex != null && enemy.IsBoss)
            {
                _bossHpShotOverlay = new TextureRect
                {
                    Texture = shotTex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.Scale,
                    Modulate = new Color(1f, 1f, 1f, 0f),
                    MouseFilter = MouseFilterEnum.Ignore
                };
                _bossHpShotOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                _bossHpShotOverlay.OffsetLeft = -6;
                _bossHpShotOverlay.OffsetRight = 6;
                _bossHpShotOverlay.OffsetTop = -6;
                _bossHpShotOverlay.OffsetBottom = 6;
                hpHost.AddChild(_bossHpShotOverlay);
            }

            string phaseHint = enemy.BuffReturn("Boss_B_Tenshi_P") is Boss_B_Tenshi_P bp
                ? (bp.Phase >= 2 ? " ⚡P2" : $" ☀{TenkiHelper.CountTenki(enemy)}/20")
                : "";
            var hpText = new Label
            {
                Text = $"{enemy.Name}   {enemy.HP} / {enemy.MaxHP}" + (enemy.BarrierHP > 0 ? $" (+{enemy.BarrierHP})" : "") + phaseHint,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            hpText.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            hpText.AddThemeFontSizeOverride("font_size", 14);
            hpText.AddThemeColorOverride("font_color", Colors.White);
            hpText.AddThemeColorOverride("font_outline_color", Colors.Black);
            hpText.AddThemeConstantOverride("outline_size", 4);
            hpHost.AddChild(hpText);

            // Row C: Official Hourglass Countdown Intents directly below HP bar
            var intentRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
            intentRow.AddThemeConstantOverride("separation", 10);
            footBox.AddChild(intentRow);

            var myIntents = _battle.EnemyCastSkills.Where(c => c.Usestate == enemy).OrderBy(c => c.CastSpeed).ToList();
            foreach (var intent in myIntents)
            {
                var cap = intent;
                var chip = new PanelContainer { MouseFilter = MouseFilterEnum.Stop };
                chip.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
                    "UI/char_window.png", 8, 6, 8, 6, 7, 3, 7, 3,
                    new Color(1.0f, 0.85f, 0.85f, 0.94f), new Color(0.14f, 0.06f, 0.08f, 0.88f), new Color("#F59E0B")));

                var chipHb = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
                chipHb.AddThemeConstantOverride("separation", 4);
                chip.AddChild(chipHb);

                var hg = AssetLoader.MakeIconRect("UI/icon_hourglass_sm.png", new Vector2(13, 15));
                if (hg.Texture != null) chipHb.AddChild(hg);

                string dmg = intent.Skill.TargetDamage > 0 ? $" ⚔{intent.Skill.TargetDamage}" : "";
                var l = new Label
                {
                    Text = $"{intent.CastSpeed}  {intent.Skill.Name}{dmg}",
                    MouseFilter = MouseFilterEnum.Ignore
                };
                l.AddThemeFontSizeOverride("font_size", 12);
                l.AddThemeColorOverride("font_color", new Color("#FDE68A"));
                l.AddThemeColorOverride("font_outline_color", Colors.Black);
                l.AddThemeConstantOverride("outline_size", 3);
                chipHb.AddChild(l);

                chip.MouseEntered += () => _inspector.ShowSkill(
                    InspectorHelper.DescribeSkill(cap.Skill, cap.Targets.FirstOrDefault()),
                    chip.GetGlobalRect().GetCenter());
                chip.MouseExited += () => _inspector.HideInspector();
                intentRow.AddChild(chip);
            }
        }
    }

    private void RefreshCastingList()
    {
        foreach (Node c in _castingListBox.GetChildren()) c.QueueFree();

        var allCasts = _battle.CastSkills.Concat(_battle.EnemyCastSkills)
            .OrderBy(c => c.CastSpeed)
            .ToList();

        if (allCasts.Count == 0)
        {
            var empty = new Label { Text = "（当前无咏唱或待机行动）", HorizontalAlignment = HorizontalAlignment.Center };
            empty.AddThemeFontSizeOverride("font_size", 12);
            empty.AddThemeColorOverride("font_color", new Color("#64748B"));
            _castingListBox.AddChild(empty);
            return;
        }

        foreach (var cast in allCasts)
        {
            var cap = cast;
            bool isEnemy = cast.IsEnemy;
            var row = new PanelContainer { MouseFilter = MouseFilterEnum.Stop };
            row.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                isEnemy ? new Color(0.18f, 0.06f, 0.12f, 0.90f) : new Color(0.06f, 0.14f, 0.24f, 0.90f),
                isEnemy ? new Color("#F43F5E") : new Color("#38BDF8"), 1, 5, 5));

            var hb = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            hb.AddThemeConstantOverride("separation", 6);
            row.AddChild(hb);

            var spdBox = new HBoxContainer { CustomMinimumSize = new Vector2(30, 0), Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
            spdBox.AddThemeConstantOverride("separation", 2);
            hb.AddChild(spdBox);

            var hg = AssetLoader.MakeIconRect("UI/icon_hourglass_sm.png", new Vector2(13, 15));
            if (hg.Texture != null) spdBox.AddChild(hg);

            var spd = new Label { Text = cast.CastSpeed.ToString(), MouseFilter = MouseFilterEnum.Ignore };
            spd.AddThemeFontSizeOverride("font_size", 14);
            spd.AddThemeColorOverride("font_color", new Color("#FDE047"));
            spd.AddThemeColorOverride("font_outline_color", Colors.Black);
            spd.AddThemeConstantOverride("outline_size", 3);
            spdBox.AddChild(spd);

            var skTex = AssetLoader.LoadTexture(cast.Skill.MySkill.Image0, cast.Skill.MySkill.Key);
            if (skTex != null)
            {
                hb.AddChild(new TextureRect
                {
                    Texture = skTex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
                    CustomMinimumSize = new Vector2(28, 28),
                    MouseFilter = MouseFilterEnum.Ignore
                });
            }

            var txtCol = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
            hb.AddChild(txtCol);

            var title = new Label { Text = cast.Skill.Name, ClipText = true, MouseFilter = MouseFilterEnum.Ignore };
            title.AddThemeFontSizeOverride("font_size", 12);
            title.AddThemeColorOverride("font_color", Colors.White);
            txtCol.AddChild(title);

            string tgt = cast.Targets.Count > 0 ? string.Join(",", cast.Targets.Select(t => t.Name)) : "自身";
            string dmg = cast.Skill.TargetDamage > 0 ? $"⚔{cast.Skill.TargetDamage}  " : "";
            var sub = new Label { Text = $"{dmg}→ {tgt}", ClipText = true, MouseFilter = MouseFilterEnum.Ignore };
            sub.AddThemeFontSizeOverride("font_size", 11);
            sub.AddThemeColorOverride("font_color", isEnemy ? new Color("#FDA4AF") : new Color("#7DD3FC"));
            txtCol.AddChild(sub);

            row.MouseEntered += () => _inspector.ShowSkill(
                InspectorHelper.DescribeSkill(cap.Skill, cap.Targets.FirstOrDefault()),
                row.GetGlobalRect().GetCenter());
            row.MouseExited += () => _inspector.HideInspector();
            _castingListBox.AddChild(row);
        }
    }

    private void RefreshLeftHandDock()
    {
        _manaNumLbl.Text = _battle.AllyTeam.AP.ToString();
        foreach (Node c in _manaCrystalsBox.GetChildren()) c.QueueFree();
        int maxPips = Math.Max(_battle.AllyTeam.MaxAP, _battle.AllyTeam.AP);
        var fullPipTex = AssetLoader.LoadChronoTex("UI/mana_pip_full.png");
        var emptyPipTex = AssetLoader.LoadChronoTex("UI/mana_pip_empty.png");

        for (int i = 0; i < Math.Min(10, maxPips); i++)
        {
            bool filled = i < _battle.AllyTeam.AP;
            var pipTex = filled ? fullPipTex : emptyPipTex;
            if (pipTex != null)
            {
                _manaCrystalsBox.AddChild(new TextureRect
                {
                    Texture = pipTex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    CustomMinimumSize = new Vector2(21, 21),
                    MouseFilter = MouseFilterEnum.Ignore
                });
            }
            else
            {
                var pip = new Label { Text = filled ? "◆" : "◇" };
                pip.AddThemeFontSizeOverride("font_size", 17);
                pip.AddThemeColorOverride("font_color", filled ? new Color("#C084FC") : new Color("#334155"));
                _manaCrystalsBox.AddChild(pip);
            }
        }

        _deckCountLbl.Text = _battle.AllyTeam.SkillsDeck.Count.ToString();
        _deckCountLbl.TooltipText = $"牌库: {_battle.AllyTeam.SkillsDeck.Count} | 弃牌: {_battle.AllyTeam.SkillsUsedDeck.Count} | 放逐: {_battle.AllyTeam.SkillsExcept.Count}";
        _pileDeckLbl.Text = $"牌库 {_battle.AllyTeam.SkillsDeck.Count}";
        _pileDiscardLbl.Text = $"弃牌 {_battle.AllyTeam.SkillsUsedDeck.Count}";
        _pileBanishLbl.Text = $"放逐 {_battle.AllyTeam.SkillsExcept.Count}";

        _exchangeBtn.Text = _exchangeMode ? "[Shift] 取消" : $"[Shift] 换牌 {_battle.AllyTeam.WaitCount}";
        _exchangeBtn.Disabled = !_exchangeMode && _battle.AllyTeam.WaitCount <= 0;
        if (_exchangeFx != null) _exchangeFx.Visible = _exchangeMode;

        bool canEndTurn = _battle.IsPlayerTurn && _battle.PendingChoice == null && _battle.Outcome == BattleOutcome.Ongoing;
        _endTurnBtn.Disabled = !canEndTurn;
        if (_endTurnFx != null) _endTurnFx.Visible = canEndTurn && _battle.AllyTeam.AP == 0;

        foreach (Node c in _handColumn.GetChildren()) c.QueueFree();

        for (int i = 0; i < _battle.AllyTeam.Skills.Count; i++)
        {
            int slotNum = i + 1;
            var sk = _battle.AllyTeam.Skills[i];
            bool playable = _exchangeMode || _battle.CanPlaySkill(sk, out _);
            var strip = new ChronoSkillStrip();
            strip.Setup(slotNum, sk, playable, _selectedSkill == sk, _battle.AllyTeam.AP);
            strip.OnClicked += () =>
            {
                _inspector.HideInspector();
                if (_exchangeMode)
                {
                    SfxManager.Play(SfxManager.CardShuffle, -6f);
                    _battle.AllyTeam.ExchangeSkill(sk);
                    _exchangeMode = false;
                    RefreshAll();
                }
                else
                {
                    OnSkillCardClicked(sk);
                }
            };
            strip.OnHoverEntered += anchor => _inspector.ShowSkill(
                InspectorHelper.DescribeSkill(sk, _battle.EnemyTeam.AliveChars.FirstOrDefault()),
                anchor);
            strip.OnHoverExited += () => _inspector.HideInspector();
            _handColumn.AddChild(strip);
        }
    }

    private void RefreshAllies()
    {
        foreach (Node c in _allyRow.GetChildren()) c.QueueFree();
        bool needsAllyTarget = _selectedSkill != null && IsSingleAllyTarget(_selectedSkill.TargetType);

        foreach (var ally in _battle.AllyList)
        {
            bool nearDeath = ally.BuffFind("B_Neardeath");

            // Outer container: Floating Buff bar on top + Portrait/FixedSkill + Official Dual HP bar
            var plate = new VBoxContainer
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                SizeFlagsVertical = SizeFlags.ExpandFill,
                ClipContents = true
            };
            plate.AddThemeConstantOverride("separation", 3);
            _allyRow.AddChild(plate);
            _unitAnchors[ally] = plate;

            // ROW 1: Floating Buff PNG icons above portrait + Compact Stats
            var buffRow = new HBoxContainer { CustomMinimumSize = new Vector2(0, 28) };
            buffRow.AddThemeConstantOverride("separation", 4);
            plate.AddChild(buffRow);

            var buffIconsBox = new HBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, ClipContents = true };
            buffIconsBox.AddThemeConstantOverride("separation", 3);
            buffRow.AddChild(buffIconsBox);
            PopulateBuffIcons(buffIconsBox, ally, maxIcons: 8, iconSize: 26);

            var st = ally.GetStat;
            string ov = ally.Overload > 0 ? $" [过载+{ally.Overload}]" : "";
            var miniStat = new Label { Text = $"ATK{(int)MathF.Round(st.Atk)} REG{(int)MathF.Round(st.Reg)}{ov}" };
            miniStat.AddThemeFontSizeOverride("font_size", 11);
            miniStat.AddThemeColorOverride("font_color", ally.Overload > 0 ? new Color("#FCA5A5") : new Color("#CBD5E1"));
            miniStat.AddThemeColorOverride("font_outline_color", Colors.Black);
            miniStat.AddThemeConstantOverride("outline_size", 3);
            buffRow.AddChild(miniStat);

            // ROW 2: Official CharacterWindow frame + Wide Portrait Banner + Fixed Skill Slot
            var mainFrame = new PanelContainer
            {
                SizeFlagsVertical = SizeFlags.ExpandFill,
                CustomMinimumSize = new Vector2(0, 96),
                ClipContents = true
            };
            if (needsAllyTarget && !ally.IsDead)
            {
                mainFrame.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                    new Color(0.06f, 0.12f, 0.10f, 0.94f), new Color("#22C55E"), 3, 4, 2));
            }
            else if (nearDeath && !ally.IsDead)
            {
                mainFrame.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                    new Color(0.14f, 0.05f, 0.07f, 0.94f), new Color("#EF4444"), 3, 4, 2));
            }
            else
            {
                mainFrame.AddThemeStyleboxOverride("panel", AssetLoader.MakeTextureStyle(
                    "UI/char_window.png", 10, 10, 10, 10, 3, 3, 3, 3,
                    ally.IsDead ? new Color(0.5f, 0.5f, 0.55f, 0.85f) : Colors.White,
                    new Color(0.06f, 0.08f, 0.13f, 0.92f), new Color("#94A3B8", 0.8f)));
            }
            plate.AddChild(mainFrame);

            var midRow = new HBoxContainer();
            midRow.AddThemeConstantOverride("separation", 3);
            mainFrame.AddChild(midRow);

            // Character Wide Portrait
            var faceHost = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill, ClipContents = true };
            midRow.AddChild(faceHost);

            var faceBtn = new TextureButton
            {
                TextureNormal = AssetLoader.LoadTexture(ally.CharData.FacePath, ally.Key),
                IgnoreTextureSize = true,
                StretchMode = TextureButton.StretchModeEnum.KeepAspectCovered,
                Modulate = ally.IsDead ? new Color(0.32f, 0.32f, 0.35f, 0.85f) : Colors.White
            };
            faceBtn.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            faceBtn.Pressed += () => OnAllyClicked(ally);
            faceHost.AddChild(faceBtn);

            // Subtle corner Name tag (top-left)
            var nmTag = new Label
            {
                Text = $" {ally.Name} Lv.{ally.Level}" + (nearDeath ? " ⚠濒死" : (ally.IsDead ? " 阵亡" : "")),
                Position = new Vector2(2, 2),
                MouseFilter = MouseFilterEnum.Ignore
            };
            nmTag.AddThemeFontSizeOverride("font_size", 12);
            nmTag.AddThemeColorOverride("font_color", nearDeath ? new Color("#FCA5A5") : Colors.White);
            nmTag.AddThemeColorOverride("font_outline_color", Colors.Black);
            nmTag.AddThemeConstantOverride("outline_size", 4);
            faceHost.AddChild(nmTag);

            // Passive badge (bottom-right of portrait — hover for full passive!)
            var capturedAlly = ally;
            var pBadge = new TextureRect
            {
                Texture = AssetLoader.LoadTexture(ally.CharData.PassiveIconPath, ally.Key + "PassiveIcon"),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                AnchorLeft = 1f,
                AnchorRight = 1f,
                AnchorTop = 1f,
                AnchorBottom = 1f,
                OffsetLeft = -58,
                OffsetRight = -3,
                OffsetTop = -28,
                OffsetBottom = -2,
                MouseFilter = MouseFilterEnum.Stop
            };
            pBadge.MouseEntered += () => _inspector.ShowPassive(
                $"被动：{capturedAlly.CharData.PassiveName}",
                $"{capturedAlly.Name} · LV.{capturedAlly.Level} | DEF {(int)MathF.Round(capturedAlly.GetStat.Def)}% CRI {(int)MathF.Round(capturedAlly.GetStat.Cri)}% DOD {(int)MathF.Round(capturedAlly.GetStat.Dod)}%",
                capturedAlly.CharData.PassiveIconPath,
                capturedAlly.Key + "PassiveIcon",
                RichTextHelper.ToBBCode(capturedAlly.CharData.PassiveDes),
                pBadge.GetGlobalRect().GetCenter());
            pBadge.MouseExited += () => _inspector.HideInspector();
            faceHost.AddChild(pBadge);

            // Right Fixed Basic Skill Slot framed with official Basic skills effect_Line & Mana gem
            if (ally.BasicSkill != null)
            {
                var fixedSk = ally.BasicSkill;
                bool canUse = !ally.IsDead && !ally.BasicSkillUsedThisTurn && ally.BasicSkillCooldown <= 0
                              && fixedSk.AP <= _battle.AllyTeam.AP && _battle.PendingChoice == null;

                var fHost = new Control { CustomMinimumSize = new Vector2(82, 88) };
                midRow.AddChild(fHost);

                var fFrame = new PanelContainer();
                fFrame.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                fFrame.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(
                    new Color("#0E1320"), Colors.Transparent, 0, 2, 2));
                fHost.AddChild(fFrame);

                var fBtn = new TextureButton
                {
                    TextureNormal = AssetLoader.LoadTexture(fixedSk.MySkill.Image0, fixedSk.MySkill.Key),
                    IgnoreTextureSize = true,
                    StretchMode = TextureButton.StretchModeEnum.KeepAspectCovered,
                    Disabled = !canUse,
                    Modulate = canUse ? Colors.White : new Color(0.38f, 0.38f, 0.44f, 0.78f)
                };
                fBtn.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                fBtn.Pressed += () =>
                {
                    SfxManager.Play(SfxManager.CardPick, -7f);
                    OnSkillCardClicked(fixedSk);
                };
                fBtn.MouseEntered += () => _inspector.ShowSkill(
                    InspectorHelper.DescribeSkill(fixedSk, _battle.EnemyTeam.AliveChars.FirstOrDefault()),
                    fHost.GetGlobalRect().GetCenter());
                fBtn.MouseExited += () => _inspector.HideInspector();
                fFrame.AddChild(fBtn);

                // Official peaked glowing outline on top of Fixed Skill
                var fLineTex = AssetLoader.LoadChronoTex("UI/fixed_skill_frame.png");
                if (fLineTex != null)
                {
                    var fLine = new TextureRect
                    {
                        Texture = fLineTex,
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.Scale,
                        Modulate = canUse ? Colors.White : new Color(0.45f, 0.45f, 0.52f, 0.6f),
                        MouseFilter = MouseFilterEnum.Ignore
                    };
                    fLine.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                    fHost.AddChild(fLine);
                }
                if (canUse)
                {
                    var fGlowTex = AssetLoader.LoadChronoTex("UI/fixed_skill_glow.png");
                    if (fGlowTex != null)
                    {
                        fHost.AddChild(new TextureRect
                        {
                            Texture = fGlowTex,
                            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                            StretchMode = TextureRect.StretchModeEnum.Scale,
                            Position = new Vector2(0, -4),
                            Size = new Vector2(82, 24),
                            Modulate = new Color(1f, 1f, 1f, 0.85f),
                            MouseFilter = MouseFilterEnum.Ignore
                        });
                    }
                }

                // Bottom-center official Mana gem (fully unclipped inside mainFrame!)
                var apGem = new DiamondGemControl
                {
                    AnchorLeft = 0.5f,
                    AnchorRight = 0.5f,
                    AnchorTop = 1f,
                    AnchorBottom = 1f,
                    OffsetLeft = -16,
                    OffsetRight = 16,
                    OffsetTop = -33,
                    OffsetBottom = -1
                };
                ManaGemStyle fStyle = !canUse
                    ? ManaGemStyle.Unplayable
                    : (fixedSk.AP < fixedSk.MySkill.UseAp
                        ? ManaGemStyle.Reduced
                        : (fixedSk.EffectiveNotCount ? ManaGemStyle.Swift : ManaGemStyle.Normal));
                apGem.SetupOfficial(canUse ? fixedSk.AP.ToString() : "×", fStyle, canUse ? Colors.White : new Color("#94A3B8"));
                fHost.AddChild(apGem);
            }

            // ROW 3: Official Chrono Ark Dual HP Bar (Character_HP_Empty + Recovery-Gauge + Character_HP + Protection Gauge)
            var hpBar = new Control { CustomMinimumSize = new Vector2(0, 22) };
            plate.AddChild(hpBar);

            var hpEmptyTex = AssetLoader.LoadChronoTex("UI/char_hp_empty.png");
            if (hpEmptyTex != null)
            {
                var bgTr = new TextureRect
                {
                    Texture = hpEmptyTex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.Scale
                };
                bgTr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                hpBar.AddChild(bgTr);
            }
            else
            {
                var hpBg = new ColorRect { Color = new Color("#1B1920") };
                hpBg.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                hpBar.AddChild(hpBg);
            }

            // Lime-green Recovery Gauge segment
            float recFrac = Math.Clamp((float)ally.Recovery / Math.Max(1, ally.MaxHP), 0f, 1f);
            AddClippedBarLayer(hpBar, recFrac, "UI/char_recovery_fill.png", new Color("#84CC16"), 0f, 1f);
            AddClippedBarLayer(hpBar, recFrac, "UI/char_recovery_line.png", Colors.Transparent, 0f, 1f, new Color(1f, 1f, 1f, 0.8f));

            // Coral-crimson Current HP bar on top
            float hpFrac = Math.Clamp((float)Math.Max(0, ally.HP) / Math.Max(1, ally.MaxHP), 0f, 1f);
            AddClippedBarLayer(hpBar, hpFrac, "UI/char_hp_fill.png",
                nearDeath ? new Color("#7F1D1D") : new Color("#D94444"),
                0f, 1f,
                nearDeath ? new Color(0.65f, 0.35f, 0.35f, 1f) : Colors.White);

            // Cyan Shield overlay along top edge
            if (ally.BarrierHP > 0)
            {
                float shFrac = Math.Clamp((float)ally.BarrierHP / Math.Max(1, ally.MaxHP), 0f, 1f);
                AddClippedBarLayer(hpBar, shFrac, "UI/char_shield_fill.png", new Color("#38BDF8", 0.88f), 0f, 0.32f, new Color("#7DD3FC"));
            }

            var hpOverlayRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Begin, MouseFilter = MouseFilterEnum.Ignore };
            hpOverlayRow.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            hpOverlayRow.OffsetLeft = 6;
            hpOverlayRow.AddThemeConstantOverride("separation", 6);
            hpBar.AddChild(hpOverlayRow);

            var hpTxt = new Label
            {
                Text = $"{ally.HP}/{ally.MaxHP}",
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore
            };
            hpTxt.AddThemeFontSizeOverride("font_size", 13);
            hpTxt.AddThemeColorOverride("font_color", Colors.White);
            hpTxt.AddThemeColorOverride("font_outline_color", Colors.Black);
            hpTxt.AddThemeConstantOverride("outline_size", 4);
            hpOverlayRow.AddChild(hpTxt);

            if (ally.BarrierHP > 0)
            {
                var shIc = AssetLoader.MakeIconRect("UI/icon_shield.png", new Vector2(15, 15));
                if (shIc.Texture != null) hpOverlayRow.AddChild(shIc);

                var shTxt = new Label
                {
                    Text = ally.BarrierHP.ToString(),
                    VerticalAlignment = VerticalAlignment.Center,
                    MouseFilter = MouseFilterEnum.Ignore
                };
                shTxt.AddThemeFontSizeOverride("font_size", 12);
                shTxt.AddThemeColorOverride("font_color", new Color("#7DD3FC"));
                shTxt.AddThemeColorOverride("font_outline_color", Colors.Black);
                shTxt.AddThemeConstantOverride("outline_size", 4);
                hpOverlayRow.AddChild(shTxt);
            }
        }
    }

    private static void AddClippedBarLayer(
        Control host,
        float frac,
        string chronoTexRel,
        Color fallbackColor,
        float anchorTop = 0f,
        float anchorBottom = 1f,
        Color? modulate = null)
    {
        if (frac <= 0.001f) return;
        var clip = new Control
        {
            ClipContents = true,
            AnchorLeft = 0f,
            AnchorRight = frac,
            AnchorTop = anchorTop,
            AnchorBottom = anchorBottom,
            MouseFilter = MouseFilterEnum.Ignore
        };
        host.AddChild(clip);

        var tex = AssetLoader.LoadChronoTex(chronoTexRel);
        if (tex != null)
        {
            var tr = new TextureRect
            {
                Texture = tex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                Modulate = modulate ?? Colors.White,
                MouseFilter = MouseFilterEnum.Ignore
            };
            tr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            clip.AddChild(tr);
        }
        else if (fallbackColor.A > 0.01f)
        {
            var cr = new ColorRect { Color = fallbackColor, MouseFilter = MouseFilterEnum.Ignore };
            cr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            clip.AddChild(cr);
        }
    }

    private void PopulateBuffIcons(Container host, BattleChar unit, int maxIcons, int iconSize = 28)
    {
        var visibleBuffs = unit.Buffs.Where(b => b.View).Take(maxIcons).ToList();
        foreach (var b in visibleBuffs)
        {
            var captured = b;
            Color bg = b.BuffData.Debuff ? new Color("#450A0A") : new Color("#0C2744");
            Color bd = b.BuffData.Debuff ? new Color("#F87171") : new Color("#38BDF8");

            var slot = new PanelContainer
            {
                CustomMinimumSize = new Vector2(iconSize, iconSize),
                MouseFilter = MouseFilterEnum.Stop
            };
            slot.AddThemeStyleboxOverride("panel", AssetLoader.MakePanelStyle(bg, bd, 1, 3, 1));

            var inner = new Control { CustomMinimumSize = new Vector2(iconSize - 4, iconSize - 4), MouseFilter = MouseFilterEnum.Ignore };
            slot.AddChild(inner);

            var tex = AssetLoader.LoadTexture(b.BuffData.Icon, b.BuffData.Key);
            if (tex != null)
            {
                var tr = new TextureRect
                {
                    Texture = tex,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = MouseFilterEnum.Ignore
                };
                tr.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                inner.AddChild(tr);
            }
            else
            {
                string shortNm = RichTextHelper.ToPlainText(b.BuffData.Name);
                if (shortNm.Length > 2) shortNm = shortNm[..2];
                var fl = new Label { Text = shortNm, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
                fl.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                fl.AddThemeFontSizeOverride("font_size", 9);
                inner.AddChild(fl);
            }

            string badgeTxt = b.BarrierHP > 0 ? $"{b.BarrierHP}" : (b.StackNum > 1 ? $"{b.StackNum}" : (b.LifeTime > 0 && b.LifeTime < 99 ? $"{b.LifeTime}" : ""));
            if (!string.IsNullOrEmpty(badgeTxt))
            {
                var corner = new Label
                {
                    Text = badgeTxt,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    MouseFilter = MouseFilterEnum.Ignore
                };
                corner.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                corner.AddThemeFontSizeOverride("font_size", 10);
                corner.AddThemeColorOverride("font_color", b.BarrierHP > 0 ? new Color("#7DD3FC") : new Color("#FEF08A"));
                corner.AddThemeColorOverride("font_outline_color", Colors.Black);
                corner.AddThemeConstantOverride("outline_size", 3);
                inner.AddChild(corner);
            }

            slot.MouseEntered += () => _inspector.ShowBuff(InspectorHelper.DescribeLiveBuff(captured), slot.GetGlobalRect().GetCenter());
            slot.MouseExited += () => _inspector.HideInspector();
            host.AddChild(slot);
        }
    }

    private void OnSkillCardClicked(Skill sk)
    {
        if (!_battle.CanPlaySkill(sk, out _)) return;

        if (!IsSingleEnemyTarget(sk.TargetType) && !IsSingleAllyTarget(sk.TargetType))
        {
            _selectedSkill = null;
            _battle.PlaySkill(sk, null);
            RefreshAll();
            FlushPendingVfxDeferred();
            return;
        }

        if (IsSingleEnemyTarget(sk.TargetType) && _battle.EnemyTeam.AliveChars.Count == 1)
        {
            _selectedSkill = null;
            _battle.PlaySkill(sk, _battle.EnemyTeam.AliveChars[0]);
            RefreshAll();
            FlushPendingVfxDeferred();
            return;
        }

        _selectedSkill = (_selectedSkill == sk) ? null : sk;
        RefreshAll();
    }

    private void OnEnemyClicked(BattleEnemy enemy)
    {
        if (_selectedSkill == null || enemy.IsDead) return;
        if (!IsSingleEnemyTarget(_selectedSkill.TargetType)) return;
        var sk = _selectedSkill;
        _selectedSkill = null;
        _battle.PlaySkill(sk, enemy);
        RefreshAll();
        FlushPendingVfxDeferred();
    }

    private void OnAllyClicked(BattleAlly ally)
    {
        if (_selectedSkill == null || ally.IsDead) return;
        if (!IsSingleAllyTarget(_selectedSkill.TargetType)) return;
        var sk = _selectedSkill;
        _selectedSkill = null;
        _battle.PlaySkill(sk, ally);
        RefreshAll();
        FlushPendingVfxDeferred();
    }

    private static bool IsSingleEnemyTarget(string t) => t is "enemy" or "enemy_ally" or "";
    private static bool IsSingleAllyTarget(string t) => t is "ally" or "otherally";

    private void RefreshLog()
    {
        int start = Math.Max(0, _battle.BattleLogs.Count - 120);
        _logText.Text = string.Join("\n", _battle.BattleLogs.Skip(start));
    }

    private void RefreshChoiceModal()
    {
        var req = _battle.PendingChoice;
        _choiceOverlay.Visible = req != null;
        if (req == null) return;

        _choiceTitle.Text = req.Title;
        _choiceCancelBtn.Visible = req.CanCancel;
        foreach (Node c in _choiceOptionsGrid.GetChildren()) c.QueueFree();

        for (int i = 0; i < req.Options.Count; i++)
        {
            int idx = i;
            var opt = req.Options[i];
            var card = BuildChoiceOptionCard(opt, () =>
            {
                _inspector.HideInspector();
                _battle.SubmitSkillChoice(idx);
                RefreshAll();
                FlushPendingVfxDeferred();
            });
            _choiceOptionsGrid.AddChild(card);
        }
    }

    private Control BuildChoiceOptionCard(Skill sk, Action onPick)
    {
        var btn = new Button { CustomMinimumSize = new Vector2(188, 196), ClipContents = true };
        btn.AddThemeStyleboxOverride("normal", AssetLoader.MakeTextureStyle(
            "UI/char_window.png", 10, 10, 10, 10, 6, 6, 6, 6,
            new Color(1f, 1f, 1f, 0.95f), new Color("#141C2E"), new Color("#C8A86B")));
        btn.AddThemeStyleboxOverride("hover", AssetLoader.MakePanelStyle(new Color("#22304A"), new Color("#FEF08A"), 3, 8, 6));

        var m = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        m.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        m.AddThemeConstantOverride("margin_left", 7);
        m.AddThemeConstantOverride("margin_right", 7);
        m.AddThemeConstantOverride("margin_top", 6);
        m.AddThemeConstantOverride("margin_bottom", 6);
        btn.AddChild(m);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        vbox.AddThemeConstantOverride("separation", 4);
        m.AddChild(vbox);

        var art = new TextureRect
        {
            Texture = AssetLoader.LoadTexture(sk.MySkill.Image0, sk.OverrideImageKey ?? sk.MySkill.Key),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(0, 74),
            MouseFilter = MouseFilterEnum.Ignore
        };
        vbox.AddChild(art);

        var nameLbl = new Label { Text = $"{sk.Name} ({sk.AP}费)", HorizontalAlignment = HorizontalAlignment.Center, ClipText = true, MouseFilter = MouseFilterEnum.Ignore };
        nameLbl.AddThemeFontSizeOverride("font_size", 13);
        nameLbl.AddThemeColorOverride("font_color", new Color("#FEF08A"));
        vbox.AddChild(nameLbl);

        var desc = new Label
        {
            Text = RichTextHelper.ToPlainText(sk.GetResolvedDescription()),
            AutowrapMode = TextServer.AutowrapMode.Word,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        desc.AddThemeFontSizeOverride("font_size", 11);
        desc.AddThemeColorOverride("font_color", new Color("#CBD5E1"));
        vbox.AddChild(desc);

        btn.Pressed += () =>
        {
            SfxManager.Play(SfxManager.CardPick, -7f);
            onPick();
        };
        btn.MouseEntered += () =>
        {
            SfxManager.Play(SfxManager.UiHover, -16f, 1.05f, 65);
            _inspector.ShowSkill(
                InspectorHelper.DescribeSkill(sk, _battle.EnemyTeam.AliveChars.FirstOrDefault()),
                btn.GetGlobalRect().GetCenter());
        };
        btn.MouseExited += () => _inspector.HideInspector();
        return btn;
    }

    private void RefreshOutcomeModal()
    {
        _outcomeOverlay.Visible = _battle.Outcome != BattleOutcome.Ongoing;
        if (_battle.Outcome == BattleOutcome.Victory)
        {
            _outcomeTitle.Text = "🏆 战斗胜利！\n成功击败比那名居天子！";
            _outcomeTitle.AddThemeColorOverride("font_color", new Color("#FDE047"));
        }
        else if (_battle.Outcome == BattleOutcome.Defeat)
        {
            _outcomeTitle.Text = "💀 全员阵亡\n战斗失败";
            _outcomeTitle.AddThemeColorOverride("font_color", new Color("#F87171"));
        }
    }
}
