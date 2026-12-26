using Godot;

namespace FeiyapCArk.UI;

/// <summary>
/// Atmospheric Chrono Ark battlefield & setup backdrop powered by official extracted 1920x1080
/// backgrounds, rotating arcane magic circle texture, drifting fog sheets, ambient embers/petals,
/// smooth Phase 1 -> Phase 2 crimson transition, and near-death / Black Fog blood vignette.
/// </summary>
public partial class BattleBackdrop : Control
{
    public enum BackdropMode
    {
        Battle,
        Setup
    }

    public BackdropMode Mode { get; set; } = BackdropMode.Battle;
    public float FogIntensity { get; set; }
    public bool IsPhase2 { get; set; }
    public bool HasNearDeathAlly { get; set; }

    private float _time;
    private float _phase2Blend;
    private float _dangerBlend;

    private Texture2D? _bgP1;
    private Texture2D? _bgP2;
    private Texture2D? _bgSetup;
    private Texture2D? _fogTex1;
    private Texture2D? _fogTex2;
    private Texture2D? _bloodFrameTex;
    private Texture2D? _magicCircleTex;

    private readonly List<AmbientMote> _motes = new();
    private readonly Random _rng = new(1337);

    private struct AmbientMote
    {
        public Vector2 Pos;
        public Vector2 Vel;
        public float Size;
        public float Alpha;
        public float Phase;
        public bool IsPetal;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;

        _bgP1 = AssetLoader.LoadChronoTex("BG/bg_battle_p1.png");
        _bgP2 = AssetLoader.LoadChronoTex("BG/bg_battle_p2.png");
        _bgSetup = AssetLoader.LoadChronoTex("BG/bg_setup.png");
        _fogTex1 = AssetLoader.LoadChronoTex("BG/fog_layer_1.png");
        _fogTex2 = AssetLoader.LoadChronoTex("BG/fog_layer_2.png");
        _bloodFrameTex = AssetLoader.LoadChronoTex("BG/blood_frame.png");
        _magicCircleTex = AssetLoader.LoadChronoTex("VFX/magic_circle.png");

        for (int i = 0; i < 48; i++)
        {
            _motes.Add(new AmbientMote
            {
                Pos = new Vector2((float)_rng.NextDouble() * 1600f, (float)_rng.NextDouble() * 900f),
                Vel = new Vector2(-16f - (float)_rng.NextDouble() * 22f, -9f - (float)_rng.NextDouble() * 16f),
                Size = 1.8f + (float)_rng.NextDouble() * 3.2f,
                Alpha = 0.24f + (float)_rng.NextDouble() * 0.45f,
                Phase = (float)_rng.NextDouble() * Mathf.Tau,
                IsPetal = i % 3 == 0
            });
        }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _time += dt;

        float targetP2 = (Mode == BackdropMode.Battle && IsPhase2) ? 1f : 0f;
        _phase2Blend = Mathf.MoveToward(_phase2Blend, targetP2, dt * 0.9f);

        float targetDanger = (Mode == BackdropMode.Battle && (HasNearDeathAlly || FogIntensity > 0.45f)) ? 1f : 0f;
        _dangerBlend = Mathf.MoveToward(_dangerBlend, targetDanger, dt * 1.4f);

        var sz = Size;
        if (sz.X <= 1 || sz.Y <= 1) sz = new Vector2(1600, 900);

        for (int i = 0; i < _motes.Count; i++)
        {
            var m = _motes[i];
            m.Pos += m.Vel * dt;
            m.Pos.X += Mathf.Sin(_time * 1.3f + m.Phase) * 8f * dt;
            if (m.Pos.X < -20) m.Pos.X = sz.X + 20;
            if (m.Pos.Y < -20) m.Pos.Y = sz.Y + 20;
            _motes[i] = m;
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        var sz = Size;
        if (sz.X <= 1 || sz.Y <= 1) return;
        var fullRect = new Rect2(Vector2.Zero, sz);

        // 1. Official Chrono Ark 1920x1080 Background Layer
        if (Mode == BackdropMode.Setup)
        {
            if (_bgSetup != null)
                DrawTextureCover(_bgSetup, fullRect, new Color(0.68f, 0.72f, 0.84f, 1f));
            else
                DrawRect(fullRect, new Color("#08101C"));

            // Subtle dark scrim so 3-column setup panels pop cleanly
            DrawRect(fullRect, new Color(0.03f, 0.05f, 0.10f, 0.42f));
        }
        else
        {
            if (_bgP1 != null)
                DrawTextureCover(_bgP1, fullRect, new Color(0.76f, 0.78f, 0.90f, 1f));
            else
                DrawRect(fullRect, new Color("#07131B"));

            if (_phase2Blend > 0.005f && _bgP2 != null)
                DrawTextureCover(_bgP2, fullRect, new Color(0.95f, 0.72f, 0.78f, _phase2Blend * 0.88f));

            // Atmospheric readability vignette: darker at top/bottom HUD docks, brighter around central Boss
            DrawRect(new Rect2(0, 0, sz.X, sz.Y * 0.12f), new Color(0.02f, 0.03f, 0.06f, 0.48f));
            DrawRect(new Rect2(0, sz.Y * 0.72f, sz.X, sz.Y * 0.28f), new Color(0.02f, 0.03f, 0.06f, 0.62f));
            DrawRect(new Rect2(0, 0, sz.X * 0.24f, sz.Y), new Color(0.02f, 0.03f, 0.07f, 0.34f));

            // Soft Boss spotlight halo
            Vector2 haloCenter = new(sz.X * 0.52f, sz.Y * 0.38f);
            Color haloCol = _phase2Blend > 0.5f
                ? new Color(0.95f, 0.25f, 0.38f, 0.055f)
                : new Color(0.32f, 0.80f, 0.88f, 0.045f);
            for (int r = 4; r >= 1; r--)
                DrawCircle(haloCenter, r * 92f, haloCol);

            // 2. Rotating official Chrono Ark magic circle beneath Boss (perspective-squashed)
            Vector2 floorCenter = new(sz.X * 0.52f, sz.Y * 0.65f);
            if (_magicCircleTex != null)
            {
                Color ringTint = _phase2Blend > 0.5f
                    ? new Color(1.0f, 0.38f, 0.52f, 0.28f)
                    : new Color(0.45f, 0.88f, 0.96f, 0.22f);

                var rotXform = Transform2D.Identity.Translated(floorCenter)
                    * Transform2D.Identity.Scaled(new Vector2(1.0f, 0.23f))
                    * Transform2D.Identity.Rotated(_time * 0.20f);
                DrawSetTransformMatrix(rotXform);
                DrawTextureRect(_magicCircleTex, new Rect2(-260, -260, 520, 520), false, ringTint);
                DrawSetTransformMatrix(Transform2D.Identity);
            }

            // 3. Drifting official Chrono Ark fog sheets across lower arena
            float fogAlphaBase = 0.16f + Mathf.Clamp(FogIntensity, 0f, 1f) * 0.42f;
            Color fogTint = FogIntensity > 0.01f
                ? new Color(0.58f, 0.18f, 0.65f, fogAlphaBase)
                : (_phase2Blend > 0.5f
                    ? new Color(0.75f, 0.22f, 0.28f, fogAlphaBase * 0.85f)
                    : new Color(0.52f, 0.68f, 0.86f, fogAlphaBase * 0.72f));

            DrawScrollingFog(_fogTex1, sz, sz.Y * 0.56f, 190f, _time * 18f, fogTint);
            DrawScrollingFog(_fogTex2, sz, sz.Y * 0.64f, 220f, -_time * 26f, fogTint with { A = fogTint.A * 0.85f });
        }

        // 4. Drifting embers / sakura petals / spirit fireflies
        foreach (var m in _motes)
        {
            float pulse = 0.6f + 0.4f * Mathf.Sin(_time * 2.5f + m.Phase);
            Color col = m.IsPetal
                ? (_phase2Blend > 0.5f
                    ? new Color(1f, 0.44f, 0.48f, m.Alpha * pulse)
                    : new Color(0.98f, 0.74f, 0.86f, m.Alpha * pulse))
                : (_phase2Blend > 0.5f
                    ? new Color(1f, 0.82f, 0.36f, m.Alpha * pulse)
                    : new Color(0.55f, 0.92f, 1f, m.Alpha * pulse));
            DrawCircle(m.Pos, m.Size, col);
        }

        // 5. Black Fog edge veil + Near-Death BloodFrame crisis vignette
        if (Mode == BackdropMode.Battle && FogIntensity > 0.01f)
        {
            float a = Mathf.Clamp(FogIntensity, 0f, 1f) * 0.38f;
            float edge = 72f + FogIntensity * 90f;
            Color fog = new(0.36f, 0.04f, 0.45f, a);
            DrawRect(new Rect2(0, 0, sz.X, edge * 0.36f), fog);
            DrawRect(new Rect2(0, 0, edge * 0.48f, sz.Y), fog);
            DrawRect(new Rect2(sz.X - edge * 0.48f, 0, edge * 0.48f, sz.Y), fog);
        }

        if (_dangerBlend > 0.01f && _bloodFrameTex != null)
        {
            float pulse = 0.20f + 0.14f * (0.5f + 0.5f * Mathf.Sin(_time * 3.8f));
            DrawTextureRect(_bloodFrameTex, fullRect, false, new Color(1f, 1f, 1f, _dangerBlend * pulse));
        }
    }

    private void DrawScrollingFog(Texture2D? tex, Vector2 viewportSize, float yPos, float height, float scrollX, Color tint)
    {
        if (tex == null) return;
        float tileW = Math.Max(480f, height * (tex.GetWidth() / Math.Max(1f, (float)tex.GetHeight())));
        float offset = ((scrollX % tileW) + tileW) % tileW - tileW;
        for (float x = offset; x < viewportSize.X + tileW; x += tileW * 0.88f)
            DrawTextureRect(tex, new Rect2(x, yPos, tileW, height), false, tint);
    }

    private void DrawTextureCover(Texture2D tex, Rect2 dst, Color modulate)
    {
        Vector2 texSize = tex.GetSize();
        if (texSize.X <= 0 || texSize.Y <= 0) return;
        float dstAspect = dst.Size.X / Math.Max(1f, dst.Size.Y);
        float texAspect = texSize.X / texSize.Y;

        Rect2 src;
        if (texAspect > dstAspect)
        {
            float w = texSize.Y * dstAspect;
            src = new Rect2((texSize.X - w) * 0.5f, 0, w, texSize.Y);
        }
        else
        {
            float h = texSize.X / dstAspect;
            src = new Rect2(0, (texSize.Y - h) * 0.5f, texSize.X, h);
        }
        DrawTextureRectRegion(tex, dst, src, modulate);
    }
}
