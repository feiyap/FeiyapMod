using System.Text.RegularExpressions;

namespace FeiyapCArk.Core.Data;

public sealed class RangeStat
{
    public float X { get; set; }
    public float Y { get; set; }

    public float AtLevel(int level)
    {
        int clamped = Math.Clamp(level, 1, 6);
        return X + (Y - X) * (clamped - 1) / 5f;
    }
}

public sealed class CharacterData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string SelectInfo { get; set; } = "";
    public string PassiveName { get; set; } = "";
    public string PassiveDes { get; set; } = "";
    public string PassiveClassName { get; set; } = "";
    public bool PassiveUnlockLV1 { get; set; }
    public string FirstSkill { get; set; } = "";
    public string FixedBasicSkill { get; set; } = "";
    public string FacePath { get; set; } = "";
    public string CoverPath { get; set; } = "";
    public string SkillFacePath { get; set; } = "";
    public string PassiveIconPath { get; set; } = "";
    public List<string> BattleStartLines { get; set; } = new();
    public List<string> BattleCriLines { get; set; } = new();
    public List<string> BattleKillLines { get; set; } = new();
    public List<string> BattleNearDeathLines { get; set; } = new();

    public RangeStat MaxHP { get; set; } = new();
    public RangeStat Atk { get; set; } = new();
    public RangeStat Def { get; set; } = new();
    public RangeStat Cri { get; set; } = new();
    public RangeStat Dodge { get; set; } = new();
    public RangeStat Reg { get; set; } = new();
    public RangeStat Hit { get; set; } = new();
    public RangeStat ResCC { get; set; } = new();
    public RangeStat ResDebuff { get; set; } = new();
    public RangeStat ResDot { get; set; } = new();
    public RangeStat HitCC { get; set; } = new();
    public RangeStat HitDebuff { get; set; } = new();
    public RangeStat HitDot { get; set; } = new();
}

public sealed class SkillData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string User { get; set; } = "";
    public string Target { get; set; } = "enemy";
    public string Category { get; set; } = "";
    public int UseAp { get; set; }
    public int Counting { get; set; }
    public bool Rare { get; set; }
    public bool NotCount { get; set; }
    public bool NotChuck { get; set; }
    public bool HealSkill { get; set; }
    public bool Disposable { get; set; }
    public bool NoDrop { get; set; }
    public bool IgnoreTaunt { get; set; }
    public bool Except { get; set; }
    public bool NoBasicSkill { get; set; }
    public bool Basic { get; set; }
    public bool Track { get; set; }
    public bool Fatal { get; set; }
    public bool AutoDelete { get; set; }
    public bool NODOD { get; set; }
    public bool EnemyPreview { get; set; }
    public bool UnknownTarget { get; set; }
    public string EffectTargetKey { get; set; } = "";
    public string EffectSelfKey { get; set; } = "";
    public string Image0 { get; set; } = "";
    public string Image1 { get; set; } = "";
    public string Image2 { get; set; } = "";
    public List<string> SkillExtended { get; set; } = new();
    public List<string> PlusKeyWords { get; set; } = new();

    public bool IsLucySkill =>
        string.Equals(Category, "LucySkill", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(User, "Lucy", StringComparison.OrdinalIgnoreCase) ||
        Key.Contains("Lucy", StringComparison.OrdinalIgnoreCase);
}

public sealed class SkillEffectData
{
    public string Key { get; set; } = "";
    public int Hit { get; set; } = 100;
    public int DmgPer { get; set; }
    public int DmgBase { get; set; }
    public int HealPer { get; set; }
    public int HealBase { get; set; }
    public int Cri { get; set; }
    public int Ap { get; set; }
    public int ChainHeal { get; set; }
    public bool Pain { get; set; }
    public bool ForceHeal { get; set; }
    public List<string> Buffs { get; set; } = new();
    public List<int> BuffPlusTagPer { get; set; } = new();
}

public sealed class BuffData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string BuffTag { get; set; } = "";
    public string Icon { get; set; } = "";
    public string TickKey { get; set; } = "";
    public int MaxStack { get; set; } = 1;
    public int LifeTime { get; set; } = 0;
    public int TagPer { get; set; } = 100;
    public bool Debuff { get; set; }
    public bool Hide { get; set; }
    public bool IsFieldBuff { get; set; }
    public bool CantDisable { get; set; }
    public bool UseSkillDebuff { get; set; }
    public bool Caution { get; set; }
    public bool Barrier { get; set; }
}

public sealed class EnemyData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string SubName { get; set; } = "";
    public bool Boss { get; set; }
    public bool NotCursed { get; set; }
    public int MaxHP { get; set; } = 100;
    public float Atk { get; set; } = 10;
    public float Def { get; set; }
    public float Dodge { get; set; }
    public float Cri { get; set; }
    public float Reg { get; set; }
    public float Hit { get; set; } = 100;
    public float ResCC { get; set; }
    public float ResDebuff { get; set; }
    public float ResDot { get; set; }
    public int Spd { get; set; } = 1;
    public List<int> PlusActCount { get; set; } = new();
    public List<string> Passives { get; set; } = new();
    public List<string> Skills { get; set; } = new();
    public string AI { get; set; } = "";
    public string CoverPath { get; set; } = "";
}

public sealed class EnemyQueueData
{
    public string Key { get; set; } = "";
    public bool CustomBGM { get; set; }
    public int CustomFogTurn { get; set; } = 10;
    public List<string> Enemies { get; set; } = new();
}

public sealed class EquipData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string EquipClass { get; set; } = "";
    public string Image { get; set; } = "";
    public string TargetChar { get; set; } = "";
}

public sealed class RelicData
{
    public string Key { get; set; } = "";
    public string ModName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string PassiveClass { get; set; } = "";
    public string Image { get; set; } = "";
}

public static class RichTextHelper
{
    private static readonly Regex ColorOpenRegex = new(@"<color=(#[0-9A-Fa-f]{6,8}|[a-zA-Z]+)>", RegexOptions.Compiled);
    private static readonly Regex SpriteNamedRegex = new(@"<sprite\s+name=""?([^"">]+)""?>", RegexOptions.Compiled);
    private static readonly Regex SpriteIdxRegex = new(@"<sprite=(\d+)>", RegexOptions.Compiled);
    private static readonly Regex StripTagsRegex = new(@"<[^>]+>", RegexOptions.Compiled);

    public static string ToBBCode(string? input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        string s = input.Replace("\r\n", "\n");
        s = s.Replace("<b>", "[b]").Replace("</b>", "[/b]");
        s = s.Replace("<i>", "[i]").Replace("</i>", "[/i]");
        s = ColorOpenRegex.Replace(s, "[color=$1]");
        s = s.Replace("</color>", "[/color]");
        s = SpriteIdxRegex.Replace(s, m => m.Groups[1].Value switch
        {
            "0" => "[color=#FF6666][干扰][/color]",
            "1" => "[color=#CC88FF][弱化][/color]",
            "2" => "[color=#FF4488][痛苦][/color]",
            _ => ""
        });
        s = SpriteNamedRegex.Replace(s, m =>
        {
            string n = m.Groups[1].Value;
            if (n.Contains("blood", StringComparison.OrdinalIgnoreCase)) return "[color=#FF3030]♦[/color]";
            return "";
        });
        return s;
    }

    public static string ToPlainText(string? input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        string s = SpriteIdxRegex.Replace(input, m => m.Groups[1].Value switch
        {
            "0" => "[干扰]",
            "1" => "[弱化]",
            "2" => "[痛苦]",
            _ => ""
        });
        s = SpriteNamedRegex.Replace(s, "");
        return StripTagsRegex.Replace(s, "").Trim();
    }
}
