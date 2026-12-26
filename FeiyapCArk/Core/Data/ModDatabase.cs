using System.Text.Json;

namespace FeiyapCArk.Core.Data;

public sealed class ModDatabase
{
    public static ModDatabase Instance { get; private set; } = new();

    public Dictionary<string, CharacterData> Characters { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, SkillData> Skills { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, SkillEffectData> SkillEffects { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, BuffData> Buffs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EnemyData> Enemies { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EnemyQueueData> EnemyQueues { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, EquipData> Equips { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, RelicData> Relics { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, string> ImageManifest { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> AudioManifest { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsLoaded { get; private set; }

    public static ModDatabase LoadFromDirectory(string projectRoot)
    {
        var db = new ModDatabase();
        db.LoadInternal(projectRoot);
        Instance = db;
        return db;
    }

    private void LoadInternal(string projectRoot)
    {
        string dataRoot = Path.Combine(projectRoot, "Data");
        string manifestPath = Path.Combine(dataRoot, "asset_manifest.json");
        if (File.Exists(manifestPath))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
            var root = doc.RootElement;
            if (root.TryGetProperty("images", out var imgs))
            {
                foreach (var prop in imgs.EnumerateObject())
                    ImageManifest[prop.Name] = prop.Value.GetString() ?? "";
            }
            if (root.TryGetProperty("audio", out var auds))
            {
                foreach (var prop in auds.EnumerateObject())
                    AudioManifest[prop.Name] = prop.Value.GetString() ?? "";
            }
        }

        RegisterBuiltinCoreData();

        string modsRoot = Path.Combine(dataRoot, "Mods");
        if (Directory.Exists(modsRoot))
        {
            foreach (string modDir in Directory.GetDirectories(modsRoot))
            {
                string modName = Path.GetFileName(modDir);
                string gdataDir = Path.Combine(modDir, "gdata");
                if (!Directory.Exists(gdataDir)) continue;

                foreach (string file in Directory.GetFiles(gdataDir, "*.json"))
                {
                    try
                    {
                        ParseGdataFile(file, modName);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"[ModDatabase] Failed parsing {file}: {ex.Message}");
                    }
                }
            }
        }

        IsLoaded = true;
    }

    private void RegisterBuiltinCoreData()
    {
        // Core Chrono Ark system buffs
        Buffs["B_Neardeath"] = new BuffData
        {
            Key = "B_Neardeath",
            Name = "濒死",
            Description = "体力降至0以下。若再次受到伤害（或保护条归零）将会陷入无法战斗状态。",
            BuffTag = "null",
            Debuff = false,
            CantDisable = true,
            MaxStack = 1,
            LifeTime = 0
        };
        Buffs["B_Taunt"] = new BuffData
        {
            Key = "B_Taunt",
            Name = "挑衅",
            Description = "强制敌人以自己为目标。",
            BuffTag = "null",
            Debuff = false,
            MaxStack = 1,
            LifeTime = 2
        };
        Buffs["B_Blockdebuff"] = new BuffData
        {
            Key = "B_Blockdebuff",
            Name = "抵御减益",
            Description = "抵挡下一次受到的减益效果。",
            BuffTag = "null",
            Debuff = false,
            MaxStack = 5,
            LifeTime = 3
        };
        Buffs["B_Common_Barrier"] = new BuffData
        {
            Key = "B_Common_Barrier",
            Name = "保护罩",
            Description = "吸收一定量的伤害。",
            BuffTag = "null",
            Debuff = false,
            Barrier = true,
            MaxStack = 1,
            LifeTime = 2
        };
        Buffs["B_Common_Stun"] = new BuffData
        {
            Key = "B_Common_Stun",
            Name = "眩晕",
            Description = "无法行动。",
            BuffTag = "CrowdControl",
            Debuff = true,
            MaxStack = 1,
            LifeTime = 1,
            TagPer = 100
        };

        // Builtin basic Lucy Draw skills so deck cycling matches authentic Chrono Ark feel
        Skills["S_LucyD_Accelerate"] = new SkillData
        {
            Key = "S_LucyD_Accelerate",
            Name = "加速",
            User = "Lucy",
            Category = "LucySkill",
            Target = "Misc",
            UseAp = 1,
            NotCount = true,
            Description = "抽取2个技能。",
            SkillExtended = new List<string> { "Core.S_LucyD_Accelerate" }
        };
        Skills["S_LucyD_Search"] = new SkillData
        {
            Key = "S_LucyD_Search",
            Name = "探索",
            User = "Lucy",
            Category = "LucySkill",
            Target = "Misc",
            UseAp = 1,
            NotCount = true,
            Description = "抽取2个技能，恢复1点法力值。",
            SkillExtended = new List<string> { "Core.S_LucyD_Search" }
        };
        Skills["S_LucyD_QuickDraw"] = new SkillData
        {
            Key = "S_LucyD_QuickDraw",
            Name = "迅速抽牌",
            User = "Lucy",
            Category = "LucySkill",
            Target = "Misc",
            UseAp = 0,
            NotCount = true,
            Disposable = true,
            Description = "抽取2个技能。一次性。",
            SkillExtended = new List<string> { "Core.S_LucyD_QuickDraw" }
        };
        Skills["S_LucyD_Barrier"] = new SkillData
        {
            Key = "S_LucyD_Barrier",
            Name = "露西的庇护",
            User = "Lucy",
            Category = "LucySkill",
            Target = "all_ally",
            UseAp = 1,
            NotCount = true,
            Description = "抽取1个技能。为全体友军施加10点保护罩。",
            SkillExtended = new List<string> { "Core.S_LucyD_Barrier" }
        };
    }

    private void ParseGdataFile(string file, string modName)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(file));
        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            if (prop.Value.ValueKind != JsonValueKind.Object) continue;
            var obj = prop.Value;
            string schema = GetStr(obj, "_gdeSchema");
            string key = prop.Name;

            switch (schema)
            {
                case "Character":
                    Characters[key] = ParseCharacter(key, modName, obj);
                    break;
                case "Skill":
                    Skills[key] = ParseSkill(key, modName, obj);
                    break;
                case "SkillEffect":
                    SkillEffects[key] = ParseSkillEffect(key, obj);
                    break;
                case "Buff":
                    Buffs[key] = ParseBuff(key, modName, obj);
                    break;
                case "Enemy":
                    Enemies[key] = ParseEnemy(key, modName, obj);
                    break;
                case "EnemyQueue":
                    EnemyQueues[key] = ParseEnemyQueue(key, obj);
                    break;
                case "Item_Equip":
                    Equips[key] = new EquipData
                    {
                        Key = key,
                        ModName = modName,
                        Name = GetStr(obj, "name"),
                        Description = GetStr(obj, "Description"),
                        EquipClass = GetStr(obj, "Equip_Script"),
                        Image = GetStr(obj, "image")
                    };
                    break;
                case "Item_Passive":
                    Relics[key] = new RelicData
                    {
                        Key = key,
                        ModName = modName,
                        Name = GetStr(obj, "name"),
                        Description = GetStr(obj, "Description"),
                        PassiveClass = GetStr(obj, "passive_script"),
                        Image = GetStr(obj, "image")
                    };
                    break;
            }
        }
    }

    private static CharacterData ParseCharacter(string key, string modName, JsonElement obj)
    {
        return new CharacterData
        {
            Key = key,
            ModName = modName,
            Name = GetStr(obj, "name"),
            Role = GetStr(obj, "Role"),
            SelectInfo = GetStr(obj, "SelectInfo"),
            PassiveName = GetStr(obj, "PassiveName"),
            PassiveDes = GetStr(obj, "PassiveDes"),
            PassiveClassName = GetStr(obj, "PassiveClassName"),
            PassiveUnlockLV1 = GetBool(obj, "PassiveUnlockLV1"),
            FirstSkill = CleanNull(GetStr(obj, "FirstSkill")),
            FixedBasicSkill = CleanNull(GetStr(obj, "FixedBasicSkill")),
            FacePath = GetStr(obj, "face"),
            CoverPath = GetStr(obj, "CollectionSprite_Cover"),
            SkillFacePath = GetStr(obj, "CollectionSprite_SkillFace"),
            PassiveIconPath = GetStr(obj, "PassiveIcon"),
            BattleStartLines = GetStrList(obj, "Text_Battle_Start"),
            BattleCriLines = GetStrList(obj, "Text_Battle_Cri"),
            BattleKillLines = GetStrList(obj, "Text_Battle_Kill"),
            BattleNearDeathLines = GetStrList(obj, "Text_Battle_ND"),
            MaxHP = GetRange(obj, "MAXHP", 25, 45),
            Atk = GetRange(obj, "ATK", 12, 22),
            Def = GetRange(obj, "DEF", 0, 5),
            Cri = GetRange(obj, "CRI", 0, 10),
            Dodge = GetRange(obj, "DODGE", 0, 10),
            Reg = GetRange(obj, "REG", 10, 18),
            Hit = GetRange(obj, "HIT", 95, 110),
            ResCC = GetRange(obj, "RES_CC", 0, 40),
            ResDebuff = GetRange(obj, "RES_DEBUFF", 0, 40),
            ResDot = GetRange(obj, "RES_DOT", 0, 40),
            HitCC = GetRange(obj, "HIT_CC", 0, 40),
            HitDebuff = GetRange(obj, "HIT_DEBUFF", 0, 40),
            HitDot = GetRange(obj, "HIT_DOT", 0, 40),
        };
    }

    private static SkillData ParseSkill(string key, string modName, JsonElement obj)
    {
        return new SkillData
        {
            Key = key,
            ModName = modName,
            Name = GetStr(obj, "Name"),
            Description = GetStr(obj, "Description"),
            User = CleanNull(GetStr(obj, "User")),
            Target = CleanNull(GetStr(obj, "Target"), "enemy"),
            Category = CleanNull(GetStr(obj, "Category")),
            UseAp = GetInt(obj, "UseAp"),
            Counting = GetInt(obj, "Counting"),
            Rare = GetBool(obj, "Rare"),
            NotCount = GetBool(obj, "NotCount"),
            NotChuck = GetBool(obj, "NotChuck"),
            HealSkill = GetBool(obj, "HealSkill"),
            Disposable = GetBool(obj, "Disposable"),
            NoDrop = GetBool(obj, "NoDrop"),
            IgnoreTaunt = GetBool(obj, "IgnoreTaunt"),
            Except = GetBool(obj, "Except"),
            NoBasicSkill = GetBool(obj, "NoBasicSkill"),
            Basic = GetBool(obj, "Basic"),
            Track = GetBool(obj, "Track"),
            Fatal = GetBool(obj, "Fatal"),
            AutoDelete = GetBool(obj, "AutoDelete"),
            NODOD = GetBool(obj, "NODOD"),
            EnemyPreview = GetBool(obj, "EnemyPreview"),
            UnknownTarget = GetBool(obj, "UnknownTarget"),
            EffectTargetKey = CleanNull(GetStr(obj, "Effect_Target")),
            EffectSelfKey = CleanNull(GetStr(obj, "Effect_Self")),
            Image0 = GetStr(obj, "Image_0"),
            Image1 = GetStr(obj, "Image_1"),
            Image2 = GetStr(obj, "Image_2"),
            SkillExtended = GetStrList(obj, "SkillExtended"),
            PlusKeyWords = GetStrList(obj, "PlusKeyWords"),
        };
    }

    private static SkillEffectData ParseSkillEffect(string key, JsonElement obj)
    {
        return new SkillEffectData
        {
            Key = key,
            Hit = obj.TryGetProperty("HIT", out _) ? GetInt(obj, "HIT") : 100,
            DmgPer = GetInt(obj, "DMG_Per"),
            DmgBase = GetInt(obj, "DMG_Base"),
            HealPer = GetInt(obj, "HEAL_Per"),
            HealBase = GetInt(obj, "HEAL_Base"),
            Cri = GetInt(obj, "CRI"),
            Ap = GetInt(obj, "AP"),
            ChainHeal = GetInt(obj, "ChainHeal"),
            Pain = GetBool(obj, "Pain"),
            ForceHeal = GetBool(obj, "ForceHeal"),
            Buffs = GetStrList(obj, "Buffs"),
            BuffPlusTagPer = GetIntList(obj, "BuffPlusTagPer"),
        };
    }

    private static BuffData ParseBuff(string key, string modName, JsonElement obj)
    {
        return new BuffData
        {
            Key = key,
            ModName = modName,
            Name = GetStr(obj, "Name"),
            Description = GetStr(obj, "Description"),
            ClassName = CleanNull(GetStr(obj, "ClassName")),
            BuffTag = CleanNull(GetStr(obj, "BuffTag")),
            Icon = GetStr(obj, "Icon"),
            TickKey = CleanNull(GetStr(obj, "Tick")),
            MaxStack = Math.Max(1, GetInt(obj, "MaxStack", 1)),
            LifeTime = GetInt(obj, "LifeTime"),
            TagPer = obj.TryGetProperty("TagPer", out _) ? GetInt(obj, "TagPer", 100) : 100,
            Debuff = GetBool(obj, "Debuff"),
            Hide = GetBool(obj, "Hide"),
            IsFieldBuff = GetBool(obj, "IsFieldBuff"),
            CantDisable = GetBool(obj, "Cantdisable"),
            UseSkillDebuff = GetBool(obj, "UseSkillDebuff"),
            Caution = GetBool(obj, "Caution"),
            Barrier = GetBool(obj, "Barrier") || key.Contains("Barrier", StringComparison.OrdinalIgnoreCase),
        };
    }

    private static EnemyData ParseEnemy(string key, string modName, JsonElement obj)
    {
        return new EnemyData
        {
            Key = key,
            ModName = modName,
            Name = GetStr(obj, "name"),
            SubName = GetStr(obj, "SubName"),
            Boss = GetBool(obj, "Boss"),
            NotCursed = GetBool(obj, "NotCursed"),
            MaxHP = Math.Max(1, GetInt(obj, "maxhp", 100)),
            Atk = GetFloat(obj, "atk", 10),
            Def = GetFloat(obj, "def"),
            Dodge = GetFloat(obj, "dodge"),
            Cri = GetFloat(obj, "cri"),
            Reg = GetFloat(obj, "reg"),
            Hit = GetFloat(obj, "hit", 100),
            ResCC = GetFloat(obj, "RES_CC"),
            ResDebuff = GetFloat(obj, "RES_DEBUFF"),
            ResDot = GetFloat(obj, "RES_DOT"),
            Spd = GetInt(obj, "spd", 1),
            PlusActCount = GetIntList(obj, "PlusActCount"),
            Passives = GetStrList(obj, "Passives"),
            Skills = GetStrList(obj, "Skills"),
            AI = CleanNull(GetStr(obj, "AI")),
            CoverPath = GetStr(obj, "CollactionSprite_Cover"),
        };
    }

    private static EnemyQueueData ParseEnemyQueue(string key, JsonElement obj)
    {
        return new EnemyQueueData
        {
            Key = key,
            CustomBGM = GetBool(obj, "CustomBGM"),
            CustomFogTurn = GetInt(obj, "CustomeFogTurn", 10),
            Enemies = GetStrList(obj, "Enemys"),
        };
    }

    public string ResolveImagePath(string? rawPath, string? fallbackKey = null)
    {
        if (!string.IsNullOrWhiteSpace(rawPath))
        {
            string norm = rawPath.Replace('\\', '/');
            if (ImageManifest.TryGetValue(norm, out string? res)) return res;
            string stem = Path.GetFileNameWithoutExtension(norm);
            if (!string.IsNullOrEmpty(stem) && ImageManifest.TryGetValue(stem, out res)) return res;
        }
        if (!string.IsNullOrWhiteSpace(fallbackKey))
        {
            if (ImageManifest.TryGetValue(fallbackKey, out string? res)) return res;
            if (ImageManifest.TryGetValue(fallbackKey + "_Image_0", out res)) return res;
            if (ImageManifest.TryGetValue(fallbackKey + "_Icon", out res)) return res;
            if (ImageManifest.TryGetValue(fallbackKey + "BattleFace", out res)) return res;
            if (ImageManifest.TryGetValue(fallbackKey + "MainImage", out res)) return res;
        }
        return "";
    }

    public string ResolveAudioPath(string key)
    {
        return AudioManifest.TryGetValue(key, out string? res) ? res : "";
    }

    public SkillEffectData? GetSkillEffect(string? key) =>
        !string.IsNullOrEmpty(key) && SkillEffects.TryGetValue(key, out var se) ? se : null;

    public SkillData? GetSkill(string? key) =>
        !string.IsNullOrEmpty(key) && Skills.TryGetValue(key, out var sk) ? sk : null;

    public BuffData? GetBuff(string? key) =>
        !string.IsNullOrEmpty(key) && Buffs.TryGetValue(key, out var bf) ? bf : null;

    public List<SkillData> GetLearnableSkillsForCharacter(string charKey)
    {
        return Skills.Values
            .Where(s => string.Equals(s.User, charKey, StringComparison.OrdinalIgnoreCase)
                        && !s.NoDrop
                        && !s.IsLucySkill
                        && !string.Equals(s.Key, "S_Pachi_P", StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Rare ? 1 : 0)
            .ThenBy(s => s.Key, StringComparer.Ordinal)
            .ToList();
    }

    public List<SkillData> GetAllLucySkills()
    {
        return Skills.Values
            .Where(s => s.IsLucySkill)
            .OrderBy(s => s.ModName)
            .ThenBy(s => s.Key)
            .ToList();
    }

    private static string CleanNull(string s, string fallback = "") =>
        string.IsNullOrWhiteSpace(s) || s.Equals("null", StringComparison.OrdinalIgnoreCase) ? fallback : s;

    private static string GetStr(JsonElement obj, string prop) =>
        obj.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static bool GetBool(JsonElement obj, string prop) =>
        obj.TryGetProperty(prop, out var v) && (v.ValueKind == JsonValueKind.True || (v.ValueKind == JsonValueKind.Number && v.GetInt32() != 0));

    private static int GetInt(JsonElement obj, string prop, int def = 0)
    {
        if (!obj.TryGetProperty(prop, out var v)) return def;
        if (v.ValueKind == JsonValueKind.Number) return (int)MathF.Round(v.GetSingle());
        return def;
    }

    private static float GetFloat(JsonElement obj, string prop, float def = 0)
    {
        if (!obj.TryGetProperty(prop, out var v)) return def;
        if (v.ValueKind == JsonValueKind.Number) return v.GetSingle();
        return def;
    }

    private static RangeStat GetRange(JsonElement obj, string prop, float defX, float defY)
    {
        if (!obj.TryGetProperty(prop, out var v) || v.ValueKind != JsonValueKind.Object)
            return new RangeStat { X = defX, Y = defY };
        return new RangeStat
        {
            X = GetFloat(v, "x", defX),
            Y = GetFloat(v, "y", defY)
        };
    }

    private static List<string> GetStrList(JsonElement obj, string prop)
    {
        var list = new List<string>();
        if (!obj.TryGetProperty(prop, out var v) || v.ValueKind != JsonValueKind.Array) return list;
        foreach (var el in v.EnumerateArray())
        {
            if (el.ValueKind == JsonValueKind.String)
            {
                string s = el.GetString() ?? "";
                if (!string.IsNullOrWhiteSpace(s) && !s.Equals("null", StringComparison.OrdinalIgnoreCase))
                    list.Add(s);
            }
        }
        return list;
    }

    private static List<int> GetIntList(JsonElement obj, string prop)
    {
        var list = new List<int>();
        if (!obj.TryGetProperty(prop, out var v) || v.ValueKind != JsonValueKind.Array) return list;
        foreach (var el in v.EnumerateArray())
        {
            if (el.ValueKind == JsonValueKind.Number) list.Add(el.GetInt32());
        }
        return list;
    }
}
