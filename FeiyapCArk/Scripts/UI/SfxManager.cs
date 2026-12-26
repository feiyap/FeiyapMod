using Godot;

namespace FeiyapCArk.UI;

/// <summary>
/// Lightweight pooled SFX player using curated original Chrono Ark WAV clips.
/// </summary>
public partial class SfxManager : Node
{
    public const string BattleStart = "Audio/sfx_battle_start.wav";
    public const string CardPick = "Audio/sfx_card_pick.wav";
    public const string CardShuffle = "Audio/sfx_card_shuffle.wav";
    public const string UiClick = "Audio/sfx_ui_click.wav";
    public const string UiHover = "Audio/sfx_ui_hover.wav";
    public const string UiCancel = "Audio/sfx_ui_cancel.wav";
    public const string SlashAlly = "Audio/sfx_slash_ally.wav";
    public const string SlashEnemy = "Audio/sfx_slash_enemy.wav";
    public const string Heal = "Audio/sfx_heal.wav";
    public const string Shield = "Audio/sfx_shield.wav";
    public const string Buff = "Audio/sfx_buff.wav";
    public const string Debuff = "Audio/sfx_debuff.wav";
    public const string Phase2 = "Audio/sfx_phase2.wav";
    public const string Fog = "Audio/sfx_fog.wav";

    private static SfxManager? _instance;
    public static bool Muted { get; set; }

    private const int PoolSize = 10;
    private readonly AudioStreamPlayer[] _pool = new AudioStreamPlayer[PoolSize];
    private int _cursor;
    private readonly Dictionary<string, ulong> _lastPlayedMs = new(StringComparer.OrdinalIgnoreCase);

    public override void _Ready()
    {
        _instance = this;
        for (int i = 0; i < PoolSize; i++)
        {
            var p = new AudioStreamPlayer { VolumeDb = -8f };
            AddChild(p);
            _pool[i] = p;
        }
    }

    public override void _ExitTree()
    {
        if (_instance == this) _instance = null;
        foreach (var p in _pool)
        {
            p?.Stop();
            if (p != null) p.Stream = null;
        }
    }

    public static void Play(string relPath, float volumeDb = -8f, float pitchScale = 1.0f, ulong cooldownMs = 35)
    {
        if (Muted || _instance == null || string.IsNullOrEmpty(relPath)) return;
        _instance.PlayInternal(relPath, volumeDb, pitchScale, cooldownMs);
    }

    private void PlayInternal(string relPath, float volumeDb, float pitchScale, ulong cooldownMs)
    {
        ulong now = Time.GetTicksMsec();
        if (cooldownMs > 0 && _lastPlayedMs.TryGetValue(relPath, out ulong last) && now - last < cooldownMs)
            return;
        _lastPlayedMs[relPath] = now;

        var stream = AssetLoader.LoadChronoAudio(relPath, loop: false);
        if (stream == null) return;

        var player = _pool[_cursor];
        _cursor = (_cursor + 1) % PoolSize;
        player.Stop();
        player.Stream = stream;
        player.VolumeDb = volumeDb;
        player.PitchScale = pitchScale;
        player.Play();
    }
}
