using Godot;

namespace FeiyapCArk.UI;

/// <summary>
/// Foreground combat VFX & particle engine combining procedural danmaku trails with
/// official Chrono Ark spritesheet impact animations, slash arcs, magic circles,
/// soft glow sprites, floating combat numbers, and golden/arcane spell cut-in banners.
/// </summary>
public partial class BattleVfxLayer : Control
{
    private readonly List<Particle> _particles = new();
    private readonly List<Projectile> _projectiles = new();
    private readonly List<ShockRing> _rings = new();
    private readonly List<SlashSprite> _slashes = new();
    private readonly List<SpriteAnim> _spriteAnims = new();
    private readonly List<LightBeam> _beams = new();
    private readonly List<MagicSeal> _seals = new();
    private readonly Random _rng = new();

    private Texture2D? _hitSlashSheet;
    private Texture2D? _hitFireSheet;
    private Texture2D? _slashArcTex;
    private Texture2D? _glowSoftTex;
    private Texture2D? _magicCircleTex;
    private Texture2D? _bannerGoldTex;
    private Texture2D? _bannerBlueTex;

    private float _flashAlpha;
    private Color _flashColor = Colors.White;
    private float _bannerTimer;
    private float _bannerDuration = 1.6f;

    private Control _bannerRoot = null!;
    private TextureRect _bannerBgTex = null!;
    private Label _bannerTitleLbl = null!;
    private Label _bannerSubLbl = null!;

    private struct Particle
    {
        public Vector2 Pos;
        public Vector2 Vel;
        public Color Color;
        public float Size;
        public float Age;
        public float Life;
        public float Gravity;
    }

    private struct Projectile
    {
        public Vector2 Start;
        public Vector2 Control;
        public Vector2 End;
        public Color Color;
        public float Age;
        public float Life;
        public float Size;
    }

    private struct ShockRing
    {
        public Vector2 Center;
        public Color Color;
        public float MaxRadius;
        public float Age;
        public float Life;
        public float Width;
    }

    private struct SlashSprite
    {
        public Vector2 Center;
        public float Angle;
        public float Scale;
        public Color Color;
        public float Age;
        public float Life;
    }

    private struct SpriteAnim
    {
        public Texture2D Texture;
        public int Frames;
        public Vector2 Center;
        public float DrawSize;
        public float Rotation;
        public Color Tint;
        public float Age;
        public float Life;
    }

    private struct LightBeam
    {
        public Vector2 BasePos;
        public Color Color;
        public float Width;
        public float Height;
        public float Age;
        public float Life;
    }

    private struct MagicSeal
    {
        public Vector2 Center;
        public Color Color;
        public float MaxSize;
        public float Age;
        public float Life;
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 50;

        _hitSlashSheet = AssetLoader.LoadChronoTex("VFX/hit_slash_8x1.png");
        _hitFireSheet = AssetLoader.LoadChronoTex("VFX/hit_fire_7x1.png");
        _slashArcTex = AssetLoader.LoadChronoTex("VFX/slash_arc.png");
        _glowSoftTex = AssetLoader.LoadChronoTex("VFX/glow_soft.png");
        _magicCircleTex = AssetLoader.LoadChronoTex("VFX/magic_circle.png");
        _bannerGoldTex = AssetLoader.LoadChronoTex("UI/banner_gold_fx.png");
        _bannerBlueTex = AssetLoader.LoadChronoTex("UI/banner_blue_fx.png");

        BuildBannerUI();
    }

    private void BuildBannerUI()
    {
        _bannerRoot = new Control
        {
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore,
            AnchorLeft = 0.22f,
            AnchorRight = 0.78f,
            AnchorTop = 0.11f,
            AnchorBottom = 0.11f,
            OffsetBottom = 112
        };
        AddChild(_bannerRoot);

        _bannerBgTex = new TextureRect
        {
            Texture = _bannerGoldTex,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _bannerBgTex.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _bannerRoot.AddChild(_bannerBgTex);

        var vbox = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        vbox.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        vbox.AddThemeConstantOverride("separation", 2);
        _bannerRoot.AddChild(vbox);

        _bannerSubLbl = new Label { HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        _bannerSubLbl.AddThemeFontSizeOverride("font_size", 13);
        _bannerSubLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _bannerSubLbl.AddThemeConstantOverride("outline_size", 4);
        vbox.AddChild(_bannerSubLbl);

        _bannerTitleLbl = new Label { HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        _bannerTitleLbl.AddThemeFontSizeOverride("font_size", 24);
        _bannerTitleLbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        _bannerTitleLbl.AddThemeConstantOverride("outline_size", 6);
        vbox.AddChild(_bannerTitleLbl);
    }

    public void SpawnSpellBanner(string casterName, string skillName, Color accent, bool isDramatic = false)
    {
        _bannerDuration = isDramatic ? 2.1f : 1.35f;
        _bannerTimer = _bannerDuration;

        _bannerBgTex.Texture = isDramatic ? (_bannerGoldTex ?? _bannerBlueTex) : (_bannerBlueTex ?? _bannerGoldTex);
        _bannerBgTex.Modulate = isDramatic ? Colors.White : accent.Lightened(0.25f) with { A = 0.92f };
        _bannerTitleLbl.Text = $"✦  {skillName}  ✦";
        _bannerTitleLbl.AddThemeColorOverride("font_color", isDramatic ? new Color("#FEF08A") : Colors.White);
        _bannerSubLbl.Text = casterName;
        _bannerSubLbl.AddThemeColorOverride("font_color", accent.Lightened(0.4f));

        _bannerRoot.Visible = true;
        _bannerRoot.Modulate = new Color(1, 1, 1, 0);
        var tw = CreateTween();
        tw.TweenProperty(_bannerRoot, "modulate:a", 1f, 0.14f);

        if (isDramatic)
        {
            TriggerFlash(accent, 0.34f);
            SpawnBurst(Size * new Vector2(0.5f, 0.34f), accent, 42, 260f);
            if (_magicCircleTex != null)
            {
                _seals.Add(new MagicSeal
                {
                    Center = Size * new Vector2(0.52f, 0.40f),
                    Color = accent.Lightened(0.2f),
                    MaxSize = 340f,
                    Age = 0f,
                    Life = 0.85f
                });
            }
        }
    }

    public void TriggerFlash(Color color, float alpha = 0.28f)
    {
        _flashColor = color;
        _flashAlpha = Math.Max(_flashAlpha, alpha);
    }

    public void SpawnAttackEffect(Vector2 from, Vector2 to, Color color, bool isCrit, bool isPain)
    {
        Color c = isPain ? new Color("#C084FC") : (isCrit ? new Color("#FACC15") : color);

        // Curved energy projectile / danmaku orb
        Vector2 mid = (from + to) * 0.5f + new Vector2((float)(_rng.NextDouble() * 140 - 70), -60f - (float)_rng.NextDouble() * 60f);
        _projectiles.Add(new Projectile
        {
            Start = from,
            Control = mid,
            End = to,
            Color = c,
            Age = 0f,
            Life = 0.22f,
            Size = isCrit ? 12f : 8f
        });

        // Official Chrono Ark spritesheet impact animation
        if (_hitSlashSheet != null)
        {
            _spriteAnims.Add(new SpriteAnim
            {
                Texture = _hitSlashSheet,
                Frames = 8,
                Center = to + new Vector2((float)(_rng.NextDouble() * 20 - 10), (float)(_rng.NextDouble() * 20 - 10)),
                DrawSize = isCrit ? 220f : 165f,
                Rotation = (float)(_rng.NextDouble() * Mathf.Tau),
                Tint = c.Lightened(0.2f),
                Age = 0f,
                Life = 0.30f
            });
        }
        if ((isCrit || isPain) && _hitFireSheet != null)
        {
            _spriteAnims.Add(new SpriteAnim
            {
                Texture = _hitFireSheet,
                Frames = 7,
                Center = to,
                DrawSize = isCrit ? 245f : 185f,
                Rotation = (float)(_rng.NextDouble() * 0.8 - 0.4),
                Tint = isPain ? new Color("#D8B4FE") : Colors.White,
                Age = 0f,
                Life = 0.36f
            });
        }

        // Official slash arc texture(s)
        int slashCount = isCrit ? 2 : 1;
        for (int i = 0; i < slashCount; i++)
        {
            _slashes.Add(new SlashSprite
            {
                Center = to + new Vector2((float)(_rng.NextDouble() * 24 - 12), (float)(_rng.NextDouble() * 24 - 12)),
                Angle = -0.6f + i * 1.25f + (float)(_rng.NextDouble() * 0.35 - 0.175),
                Scale = isCrit ? 210f : 155f,
                Color = c,
                Age = 0f,
                Life = 0.28f
            });
        }

        // Shockwave ring & spark burst
        _rings.Add(new ShockRing
        {
            Center = to,
            Color = c,
            MaxRadius = isCrit ? 125f : 82f,
            Age = 0f,
            Life = 0.36f,
            Width = isCrit ? 4.5f : 3f
        });

        SpawnBurst(to, c, isCrit ? 30 : 16, isCrit ? 275f : 180f);
        if (isCrit) TriggerFlash(new Color("#FDE047"), 0.22f);
    }

    public void SpawnHealEffect(Vector2 target, bool isCrit)
    {
        Color c = isCrit ? new Color("#A7F3D0") : new Color("#4ADE80");
        _beams.Add(new LightBeam
        {
            BasePos = target,
            Color = c,
            Width = isCrit ? 96f : 68f,
            Height = 210f,
            Age = 0f,
            Life = 0.55f
        });
        _rings.Add(new ShockRing
        {
            Center = target,
            Color = c,
            MaxRadius = 78f,
            Age = 0f,
            Life = 0.45f,
            Width = 2.5f
        });
        if (_magicCircleTex != null)
        {
            _seals.Add(new MagicSeal
            {
                Center = target,
                Color = c,
                MaxSize = isCrit ? 180f : 140f,
                Age = 0f,
                Life = 0.62f
            });
        }
        for (int i = 0; i < 18; i++)
        {
            _particles.Add(new Particle
            {
                Pos = target + new Vector2((float)(_rng.NextDouble() * 70 - 35), (float)(_rng.NextDouble() * 30)),
                Vel = new Vector2((float)(_rng.NextDouble() * 40 - 20), -80f - (float)_rng.NextDouble() * 110f),
                Color = c,
                Size = 3.5f + (float)_rng.NextDouble() * 4f,
                Age = 0f,
                Life = 0.65f + (float)_rng.NextDouble() * 0.35f,
                Gravity = -20f
            });
        }
    }

    public void SpawnBuffEffect(Vector2 target, bool isDebuff)
    {
        Color c = isDebuff ? new Color("#F43F5E") : new Color("#38BDF8");
        _rings.Add(new ShockRing
        {
            Center = target,
            Color = c,
            MaxRadius = 70f,
            Age = 0f,
            Life = 0.38f,
            Width = 2.5f
        });
        if (_magicCircleTex != null)
        {
            _seals.Add(new MagicSeal
            {
                Center = target,
                Color = c,
                MaxSize = 118f,
                Age = 0f,
                Life = 0.45f
            });
        }
        SpawnBurst(target, c, 12, 120f);
    }

    public void SpawnBurst(Vector2 center, Color color, int count, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = (float)(_rng.NextDouble() * Mathf.Tau);
            float spd = speed * (0.35f + (float)_rng.NextDouble() * 0.75f);
            _particles.Add(new Particle
            {
                Pos = center,
                Vel = new Vector2(Mathf.Cos(ang) * spd, Mathf.Sin(ang) * spd),
                Color = i % 3 == 0 ? Colors.White.Lerp(color, 0.4f) : color,
                Size = 3.0f + (float)_rng.NextDouble() * 4.8f,
                Age = 0f,
                Life = 0.35f + (float)_rng.NextDouble() * 0.35f,
                Gravity = 190f
            });
        }
    }

    public void SpawnFloatingText(Vector2 pos, string text, Color color, int fontSize = 24)
    {
        Vector2 jitter = new((float)(_rng.NextDouble() * 64 - 32), (float)(_rng.NextDouble() * 24 - 12));
        var lbl = new Label
        {
            Text = text,
            Position = pos + jitter - new Vector2(72, 22),
            CustomMinimumSize = new Vector2(144, 34),
            PivotOffset = new Vector2(72, 17),
            Scale = new Vector2(1.32f, 1.32f),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        lbl.AddThemeFontSizeOverride("font_size", fontSize);
        lbl.AddThemeColorOverride("font_color", color);
        lbl.AddThemeColorOverride("font_outline_color", Colors.Black);
        lbl.AddThemeConstantOverride("outline_size", 5);
        AddChild(lbl);

        var tw = CreateTween();
        tw.SetParallel(true);
        tw.TweenProperty(lbl, "scale", Vector2.One, 0.18f)
          .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Back);
        tw.TweenProperty(lbl, "position:y", lbl.Position.Y - 72f, 0.95f)
          .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
        tw.TweenProperty(lbl, "modulate:a", 0f, 0.45f).SetDelay(0.5f);
        tw.Chain().TweenCallback(Callable.From(() => lbl.QueueFree()));
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        bool dirty = false;

        if (_flashAlpha > 0f)
        {
            _flashAlpha = Math.Max(0f, _flashAlpha - dt * 1.4f);
            dirty = true;
        }

        if (_bannerTimer > 0f)
        {
            _bannerTimer -= dt;
            if (_bannerTimer <= 0f)
                _bannerRoot.Visible = false;
            else if (_bannerTimer < 0.35f)
                _bannerRoot.Modulate = new Color(1, 1, 1, _bannerTimer / 0.35f);
        }

        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Age += dt;
            if (p.Age >= p.Life) { _particles.RemoveAt(i); dirty = true; continue; }
            p.Vel.Y += p.Gravity * dt;
            p.Vel *= 0.96f;
            p.Pos += p.Vel * dt;
            _particles[i] = p;
            dirty = true;
        }

        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            var pr = _projectiles[i];
            pr.Age += dt;
            if (pr.Age >= pr.Life) { _projectiles.RemoveAt(i); dirty = true; continue; }
            _projectiles[i] = pr;
            dirty = true;
        }

        for (int i = _rings.Count - 1; i >= 0; i--)
        {
            var r = _rings[i];
            r.Age += dt;
            if (r.Age >= r.Life) { _rings.RemoveAt(i); dirty = true; continue; }
            _rings[i] = r;
            dirty = true;
        }

        for (int i = _slashes.Count - 1; i >= 0; i--)
        {
            var s = _slashes[i];
            s.Age += dt;
            if (s.Age >= s.Life) { _slashes.RemoveAt(i); dirty = true; continue; }
            _slashes[i] = s;
            dirty = true;
        }

        for (int i = _spriteAnims.Count - 1; i >= 0; i--)
        {
            var a = _spriteAnims[i];
            a.Age += dt;
            if (a.Age >= a.Life) { _spriteAnims.RemoveAt(i); dirty = true; continue; }
            _spriteAnims[i] = a;
            dirty = true;
        }

        for (int i = _beams.Count - 1; i >= 0; i--)
        {
            var b = _beams[i];
            b.Age += dt;
            if (b.Age >= b.Life) { _beams.RemoveAt(i); dirty = true; continue; }
            _beams[i] = b;
            dirty = true;
        }

        for (int i = _seals.Count - 1; i >= 0; i--)
        {
            var sl = _seals[i];
            sl.Age += dt;
            if (sl.Age >= sl.Life) { _seals.RemoveAt(i); dirty = true; continue; }
            _seals[i] = sl;
            dirty = true;
        }

        if (dirty) QueueRedraw();
    }

    public override void _Draw()
    {
        if (_flashAlpha > 0.005f)
            DrawRect(new Rect2(Vector2.Zero, Size), _flashColor with { A = _flashAlpha });

        // Magic seals
        if (_magicCircleTex != null)
        {
            foreach (var sl in _seals)
            {
                float t = sl.Age / sl.Life;
                float size = Mathf.Lerp(sl.MaxSize * 0.45f, sl.MaxSize, 1f - (1f - t) * (1f - t));
                float alpha = Mathf.Sin(t * Mathf.Pi) * 0.65f;
                DrawSetTransform(sl.Center, t * 1.4f, Vector2.One);
                DrawTextureRect(_magicCircleTex, new Rect2(-size * 0.5f, -size * 0.5f, size, size), false, sl.Color with { A = alpha });
                DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
            }
        }

        // Heal light pillars
        foreach (var b in _beams)
        {
            float t = b.Age / b.Life;
            float alpha = Mathf.Sin(t * Mathf.Pi) * 0.45f;
            float w = b.Width * (1f - t * 0.25f);
            DrawRect(new Rect2(b.BasePos.X - w * 0.5f, b.BasePos.Y - b.Height * 0.7f, w, b.Height), b.Color with { A = alpha });
            DrawRect(new Rect2(b.BasePos.X - w * 0.2f, b.BasePos.Y - b.Height * 0.75f, w * 0.4f, b.Height), Colors.White with { A = alpha * 0.75f });
            if (_glowSoftTex != null)
                DrawTextureRect(_glowSoftTex, new Rect2(b.BasePos.X - w, b.BasePos.Y - w, w * 2f, w * 2f), false, b.Color with { A = alpha * 0.9f });
        }

        // Shockwave rings
        foreach (var r in _rings)
        {
            float t = r.Age / r.Life;
            float rad = Mathf.Lerp(14f, r.MaxRadius, 1f - (1f - t) * (1f - t));
            DrawArc(r.Center, rad, 0, Mathf.Tau, 36, r.Color with { A = (1f - t) * 0.85f }, r.Width * (1f - t * 0.5f), true);
        }

        // Official Chrono Ark Slash arcs
        foreach (var s in _slashes)
        {
            float t = s.Age / s.Life;
            float alpha = 1f - t;
            if (_slashArcTex != null)
            {
                float sz = s.Scale * (0.72f + 0.45f * t);
                DrawSetTransform(s.Center, s.Angle, Vector2.One);
                DrawTextureRect(_slashArcTex, new Rect2(-sz * 0.5f, -sz * 0.5f, sz, sz), false, s.Color with { A = alpha * 0.92f });
                DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
            }
            else
            {
                Vector2 dir = new(Mathf.Cos(s.Angle), Mathf.Sin(s.Angle));
                float half = s.Scale * 0.45f * Mathf.Min(1f, t * 5f);
                DrawLine(s.Center - dir * half, s.Center + dir * half, s.Color with { A = alpha }, 7f * alpha, true);
            }
        }

        // Official Spritesheet Impact Animations (8x1 slash / 7x1 fire)
        foreach (var a in _spriteAnims)
        {
            float t = Mathf.Clamp(a.Age / a.Life, 0f, 0.999f);
            int frame = Math.Clamp((int)(t * a.Frames), 0, a.Frames - 1);
            float fw = a.Texture.GetWidth() / (float)a.Frames;
            float fh = a.Texture.GetHeight();
            var src = new Rect2(frame * fw, 0, fw, fh);
            float sz = a.DrawSize;
            float alpha = t > 0.72f ? (1f - (t - 0.72f) / 0.28f) : 1f;

            DrawSetTransform(a.Center, a.Rotation, Vector2.One);
            DrawTextureRectRegion(a.Texture, new Rect2(-sz * 0.5f, -sz * 0.5f, sz, sz), src, a.Tint with { A = alpha });
            DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
        }

        // Curved projectiles
        foreach (var pr in _projectiles)
        {
            float t = pr.Age / pr.Life;
            Vector2 pos = QuadBezier(pr.Start, pr.Control, pr.End, t);
            Vector2 prev = QuadBezier(pr.Start, pr.Control, pr.End, Math.Max(0f, t - 0.22f));
            DrawLine(prev, pos, pr.Color with { A = 0.75f }, pr.Size * 0.7f, true);
            if (_glowSoftTex != null)
            {
                float gs = pr.Size * 3.8f;
                DrawTextureRect(_glowSoftTex, new Rect2(pos.X - gs * 0.5f, pos.Y - gs * 0.5f, gs, gs), false, pr.Color with { A = 0.85f });
            }
            DrawCircle(pos, pr.Size * 0.55f, Colors.White);
        }

        // Soft glow particles
        foreach (var p in _particles)
        {
            float t = p.Age / p.Life;
            float sz = p.Size * (1f - t * 0.5f);
            if (_glowSoftTex != null)
            {
                float gs = sz * 4.2f;
                DrawTextureRect(_glowSoftTex, new Rect2(p.Pos.X - gs * 0.5f, p.Pos.Y - gs * 0.5f, gs, gs), false, p.Color with { A = (1f - t) * 0.9f });
            }
            else
            {
                DrawCircle(p.Pos, sz, p.Color with { A = 1f - t });
            }
        }
    }

    private static Vector2 QuadBezier(Vector2 a, Vector2 b, Vector2 c, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }
}
