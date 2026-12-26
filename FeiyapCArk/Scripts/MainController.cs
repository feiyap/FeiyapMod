using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Content;
using FeiyapCArk.Core.Data;
using FeiyapCArk.UI;
using Godot;

namespace FeiyapCArk;

public partial class MainController : Control
{
    private PartySetupView _setupView = null!;
    private BattleView _battleView = null!;
    private AudioStreamPlayer _bgmPlayer = null!;
    private SfxManager _sfxManager = null!;
    private string _playingBgm = "";

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        string projectRoot = ProjectSettings.GlobalizePath("res://").TrimEnd('/', '\\');
        ModDatabase.LoadFromDirectory(projectRoot);
        AllContentRegistrar.RegisterAll();

        var cursorTex = AssetLoader.LoadChronoTex("UI/cursor_arrow.png");
        if (cursorTex != null)
            Input.SetCustomMouseCursor(cursorTex, Input.CursorShape.Arrow, new Vector2(2, 2));

        _sfxManager = new SfxManager();
        AddChild(_sfxManager);

        _bgmPlayer = new AudioStreamPlayer { VolumeDb = -10f };
        AddChild(_bgmPlayer);

        _setupView = new PartySetupView();
        _setupView.OnStartBattle += StartBattle;
        AddChild(_setupView);
        _setupView.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        _battleView = new BattleView { Visible = false };
        _battleView.OnReturnToSetup += ReturnToSetup;
        _battleView.OnBgmRequested += PlayBgm;
        AddChild(_battleView);
        _battleView.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        GD.Print($"[FeiyapCArk] Loaded {ModDatabase.Instance.Characters.Count} chars, {ModDatabase.Instance.Skills.Count} skills, {ModDatabase.Instance.Buffs.Count} buffs.");

        var userArgs = OS.GetCmdlineUserArgs();
        foreach (string arg in userArgs)
        {
            if (arg.StartsWith("--smoke-shot=", StringComparison.OrdinalIgnoreCase))
                _smokeShotPath = arg["--smoke-shot=".Length..];
        }

        if (userArgs.Contains("--smoke-battle"))
        {
            StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
            GD.Print($"[FeiyapCArk] Smoke battle initialized cleanly. Playing BGM: {_playingBgm}");
            CallDeferred(MethodName.PrintSmokeDiagnostics);
        }
        else if (!string.IsNullOrEmpty(_smokeShotPath))
        {
            CallDeferred(MethodName.PrintSmokeDiagnostics);
        }
    }

    private int _smokeFramesLeft;
    private string _smokeShotPath = "";

    public override void _Process(double delta)
    {
        if (_smokeFramesLeft > 0)
        {
            _smokeFramesLeft--;
            if (_smokeFramesLeft == 0)
            {
                if (_battleView.Visible)
                    GD.Print($"[FeiyapCArk] Layout check: {_battleView.GetLayoutDiagnostics()}");
                if (!string.IsNullOrEmpty(_smokeShotPath))
                {
                    var img = GetViewport().GetTexture()?.GetImage();
                    if (img != null)
                    {
                        img.SavePng(_smokeShotPath);
                        GD.Print($"[FeiyapCArk] Saved smoke screenshot: {_smokeShotPath}");
                    }
                }
            }
        }
    }

    private void PrintSmokeDiagnostics()
    {
        _smokeFramesLeft = 4;
    }

    public override void _ExitTree()
    {
        Input.SetCustomMouseCursor(null, Input.CursorShape.Arrow);
        _bgmPlayer?.Stop();
        if (_bgmPlayer != null) _bgmPlayer.Stream = null;
        ChronoSkillStrip.ClearSharedResources();
        AssetLoader.ClearCache();
    }

    private void StartBattle(BattleSetupConfig config)
    {
        _setupView.Visible = false;
        _battleView.Visible = true;
        _battleView.StartNewBattle(config);
    }

    private void ReturnToSetup()
    {
        _bgmPlayer.Stop();
        _playingBgm = "";
        _battleView.Visible = false;
        _setupView.Visible = true;
    }

    private void PlayBgm(string bgmKey)
    {
        if (string.IsNullOrEmpty(bgmKey))
        {
            _bgmPlayer.Stop();
            _playingBgm = "";
            return;
        }
        if (bgmKey == _playingBgm && _bgmPlayer.Playing) return;
        var stream = AssetLoader.LoadAudio(bgmKey);
        if (stream == null) return;
        _playingBgm = bgmKey;
        _bgmPlayer.Stream = stream;
        _bgmPlayer.Play();
    }
}
