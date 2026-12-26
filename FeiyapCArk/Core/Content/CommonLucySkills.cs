using FeiyapCArk.Core.Battle;

namespace FeiyapCArk.Core.Content;

public static class CommonContentRegistrar
{
    private static bool _registered;

    public static void RegisterAll()
    {
        if (_registered) return;
        _registered = true;

        ContentRegistry.RegisterSkillExtended("Core.S_LucyD_Accelerate", () => new S_LucyD_Accelerate());
        ContentRegistry.RegisterSkillExtended("Core.S_LucyD_Search", () => new S_LucyD_Search());
        ContentRegistry.RegisterSkillExtended("Core.S_LucyD_QuickDraw", () => new S_LucyD_QuickDraw());
        ContentRegistry.RegisterSkillExtended("Core.S_LucyD_Barrier", () => new S_LucyD_Barrier());
    }

    public static BattleSetupConfig CreateDefaultTouhouPartySetup()
    {
        return new BattleSetupConfig
        {
            EnemyQueueKey = "Queue_Boss_Tenshi",
            StartingMaxAP = 6,
            Party = new List<PartyMemberBuild>
            {
                new()
                {
                    CharacterKey = "HakureiReimu",
                    Level = 5,
                    FixedSkillKey = "S_HakureiReimu_F_0",
                    SkillKeys = new List<string>
                    {
                        "S_HakureiReimu_F_0", "S_HakureiReimu_F_1", "S_HakureiReimu_F_2",
                        "S_HakureiReimu_F_3", "S_HakureiReimu_F_4", "S_HakureiReimu_F_6",
                        "S_HakureiReimu_F_10Rare"
                    },
                    EquipKeys = new List<string> { "E_HakureiReimu_F_0" }
                },
                new()
                {
                    CharacterKey = "RemiliaScarlet",
                    Level = 5,
                    FixedSkillKey = "S_RemiliaScarlet_0",
                    SkillKeys = new List<string>
                    {
                        "S_RemiliaScarlet_0", "S_RemiliaScarlet_1", "S_RemiliaScarlet_2",
                        "S_RemiliaScarlet_3", "S_RemiliaScarlet_5", "S_RemiliaScarlet_6",
                        "S_RemiliaScarlet_10Rare"
                    },
                    EquipKeys = new List<string> { "Remilia_Parasol" }
                },
                new()
                {
                    CharacterKey = "HinanawiTenshi",
                    Level = 5,
                    FixedSkillKey = "S_Tenshi_0",
                    SkillKeys = new List<string>
                    {
                        "S_Tenshi_0", "S_Tenshi_1", "S_Tenshi_2",
                        "S_Tenshi_3", "S_Tenshi_4", "S_Tenshi_7",
                        "S_Tenshi_Rare_1"
                    },
                    EquipKeys = new List<string> { "E_Tenshi_0" }
                },
                new()
                {
                    CharacterKey = "PatchouliKnowledge",
                    Level = 5,
                    FixedSkillKey = "S_Pachi_P",
                    SkillKeys = new List<string>
                    {
                        "S_Pachi_E_0", "S_Pachi_E_1", "S_Pachi_E_2",
                        "S_Pachi_E_3", "S_Pachi_E_4", "S_Pachi_E_5", "S_Pachi_E_6"
                    }
                }
            },
            LucySkillKeys = new List<string>
            {
                "S_LucyD_Accelerate", "S_LucyD_Search", "S_LucyD_QuickDraw", "S_LucyD_Barrier",
                "S_RemiliaScarlet_LucyD", "S_Tenshi_LucyD", "S_HakureiReimu_F_LucyD", "S_Pachi_LucyD"
            },
            RelicKeys = new List<string> { "R_HakureiReimu_F_0", "R_Tenshi_0" }
        };
    }
}

public sealed class S_LucyD_Accelerate : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) =>
        BattleSystem.Instance?.AllyTeam.Draw(2);
}

public sealed class S_LucyD_Search : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        bs.AllyTeam.Draw(2);
        bs.AllyTeam.AP += 1;
    }
}

public sealed class S_LucyD_QuickDraw : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets) =>
        BattleSystem.Instance?.AllyTeam.Draw(2);
}

public sealed class S_LucyD_Barrier : SkillExtended
{
    public override void SkillUseSingle(Skill skill, List<BattleChar> targets)
    {
        var bs = BattleSystem.Instance;
        if (bs == null) return;
        bs.AllyTeam.Draw(1);
        foreach (var a in bs.AllyTeam.AliveChars)
            a.AddBarrier(10, bs.AllyTeam.DummyChar);
    }
}
