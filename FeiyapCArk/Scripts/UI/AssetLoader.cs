using FeiyapCArk.Core.Data;
using Godot;

namespace FeiyapCArk.UI;

public static class AssetLoader
{
    private const string ChronoUiRoot = "res://Assets/ChronoArkUI/";

    private static readonly Dictionary<string, Texture2D?> _texCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, AudioStream?> _audioCache = new(StringComparer.OrdinalIgnoreCase);

    public static void ClearCache()
    {
        _texCache.Clear();
        _audioCache.Clear();
    }

    public static Texture2D? LoadTexture(string? rawPath, string? fallbackKey = null)
    {
        string resPath = ModDatabase.Instance.ResolveImagePath(rawPath, fallbackKey);
        if (string.IsNullOrEmpty(resPath)) return null;
        return LoadTextureDirect(resPath);
    }

    public static Texture2D? LoadChronoTex(string relPath)
    {
        if (string.IsNullOrWhiteSpace(relPath)) return null;
        return LoadTextureDirect(ChronoUiRoot + relPath.TrimStart('/'));
    }

    private static Texture2D? LoadTextureDirect(string resPath)
    {
        if (_texCache.TryGetValue(resPath, out var cached)) return cached;

        Texture2D? tex = null;
        try
        {
            string globalPath = ProjectSettings.GlobalizePath(resPath);
            if (File.Exists(globalPath))
            {
                var img = new Image();
                if (img.Load(globalPath) == Error.Ok)
                    tex = ImageTexture.CreateFromImage(img);
            }
            if (tex == null && ResourceLoader.Exists(resPath))
                tex = ResourceLoader.Load<Texture2D>(resPath);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[AssetLoader] Failed to load texture {resPath}: {ex.Message}");
        }

        _texCache[resPath] = tex;
        return tex;
    }

    public static AudioStream? LoadAudio(string audioKey)
    {
        string resPath = ModDatabase.Instance.ResolveAudioPath(audioKey);
        if (string.IsNullOrEmpty(resPath)) return null;
        return LoadAudioDirect(resPath, loop: true);
    }

    public static AudioStream? LoadChronoAudio(string relPath, bool loop = false)
    {
        if (string.IsNullOrWhiteSpace(relPath)) return null;
        return LoadAudioDirect(ChronoUiRoot + relPath.TrimStart('/'), loop);
    }

    private static AudioStream? LoadAudioDirect(string resPath, bool loop)
    {
        string cacheKey = $"{resPath}|{(loop ? "1" : "0")}";
        if (_audioCache.TryGetValue(cacheKey, out var cached)) return cached;

        AudioStream? stream = null;
        try
        {
            string globalPath = ProjectSettings.GlobalizePath(resPath);
            if (File.Exists(globalPath))
            {
                if (globalPath.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                {
                    var mp3 = AudioStreamMP3.LoadFromFile(globalPath);
                    if (mp3 != null)
                    {
                        mp3.Loop = loop;
                        stream = mp3;
                    }
                }
                else if (globalPath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                {
                    var wav = AudioStreamWav.LoadFromFile(globalPath);
                    if (wav != null)
                    {
                        wav.LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled;
                        stream = wav;
                    }
                }
            }
            if (stream == null && ResourceLoader.Exists(resPath))
                stream = ResourceLoader.Load<AudioStream>(resPath);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[AssetLoader] Failed to load audio {resPath}: {ex.Message}");
        }

        _audioCache[cacheKey] = stream;
        return stream;
    }

    public static StyleBoxFlat MakePanelStyle(Color bg, Color border, int borderWidth = 2, int radius = 8, int pad = 8)
    {
        return new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = border,
            BorderWidthLeft = borderWidth,
            BorderWidthRight = borderWidth,
            BorderWidthTop = borderWidth,
            BorderWidthBottom = borderWidth,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
            ContentMarginLeft = pad,
            ContentMarginRight = pad,
            ContentMarginTop = pad,
            ContentMarginBottom = pad
        };
    }

    public static StyleBox MakeTextureStyle(
        string chronoRelPath,
        int marginL = 12, int marginT = 12, int marginR = 12, int marginB = 12,
        int padL = 8, int padT = 8, int padR = 8, int padB = 8,
        Color? modulate = null,
        Color? fallbackBg = null, Color? fallbackBorder = null)
    {
        var tex = LoadChronoTex(chronoRelPath);
        if (tex == null)
            return MakePanelStyle(fallbackBg ?? new Color(0.06f, 0.08f, 0.14f, 0.92f), fallbackBorder ?? new Color("#C8A86B"), 2, 6, padL);

        return new StyleBoxTexture
        {
            Texture = tex,
            TextureMarginLeft = marginL,
            TextureMarginTop = marginT,
            TextureMarginRight = marginR,
            TextureMarginBottom = marginB,
            ContentMarginLeft = padL,
            ContentMarginTop = padT,
            ContentMarginRight = padR,
            ContentMarginBottom = padB,
            ModulateColor = modulate ?? Colors.White
        };
    }

    public static StyleBox MakeButtonTextureStyle(string chronoRelPath, int padX = 8, int padY = 4, Color? modulate = null)
    {
        var tex = LoadChronoTex(chronoRelPath);
        if (tex == null)
            return MakePanelStyle(new Color("#1A1718"), new Color("#C8A86B"), 1, 4, padX);

        return new StyleBoxTexture
        {
            Texture = tex,
            ContentMarginLeft = padX,
            ContentMarginTop = padY,
            ContentMarginRight = padX,
            ContentMarginBottom = padY,
            ModulateColor = modulate ?? Colors.White
        };
    }

    public static TextureRect MakeIconRect(string chronoRelPath, Vector2 size, Color? modulate = null)
    {
        return new TextureRect
        {
            Texture = LoadChronoTex(chronoRelPath),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = size,
            Modulate = modulate ?? Colors.White,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
    }

    public static Color GetCharAccentColor(string charKey) => charKey switch
    {
        "HakureiReimu" => new Color("#D94A4A"),
        "RemiliaScarlet" => new Color("#B8255F"),
        "HinanawiTenshi" => new Color("#3A86FF"),
        "PatchouliKnowledge" => new Color("#9B5DE5"),
        "Lucy" or "AllyDummy" => new Color("#E9C46A"),
        _ => new Color("#64748B")
    };
}
