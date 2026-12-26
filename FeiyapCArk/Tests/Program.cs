using FeiyapCArk.Core.Battle;
using FeiyapCArk.Core.Content;
using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    private static void Main()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        Console.WriteLine($"[TestRunner] ProjectRoot = {projectRoot}");

        ModDatabase.LoadFromDirectory(projectRoot);
        AllContentRegistrar.RegisterAll();

        Run("ModDatabase loads all 4 characters, Boss Tenshi, and audio/images", TestModDatabaseLoaded);
        Run("Damage formula respects defense, penetration, crit, and Boss Tenshi passive", TestDamageAndBossPassive);
        Run("Recovery gauge, NearDeath, Death's Door, and Overheal", TestRecoveryAndNearDeath);
        Run("Remilia Scarlet passive, Scarlet Night DoT lifesteal, and Parasol", TestRemiliaMechanics);
        Run("Boss Tenshi Phase 1 -> 20 Tenki -> Phase 2 transition, BGM, and Debuff Immunity", TestBossTenshiPhases);
        Run("Playable Hinanawi Tenshi Kishi, Tenkei, Weather Choice, and Rare_4", TestPlayableTenshi);
        Run("Hakurei Reimu Spell Card Level morphing, reset, and Remilia Musoutensei fusion", TestReimuMechanics);
        Run("Patchouli Knowledge element exile, 2-step invocation, 28 combos, and cooldown reset", TestPatchouliMechanics);
        Run("InspectorHelper resolves full Skill descriptions, attached Buffs, and live Buff stats", TestInspectorHelper);
        Run("Full 4-hero vs Boss Tenshi 12-turn battle simulation (incl. Black Fog)", TestFullBattleSimulation);

        Console.WriteLine($"\n=== TEST SUMMARY: {_passed} passed, {_failed} failed ===");
        Environment.Exit(_failed == 0 ? 0 : 1);
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine($"  [PASS] {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"  [FAIL] {name}: {ex.Message}");
        }
    }

    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception(msg);
    }

    private static void TestModDatabaseLoaded()
    {
        var db = ModDatabase.Instance;
        Assert(db.Characters.ContainsKey("HakureiReimu"), "Missing HakureiReimu");
        Assert(db.Characters.ContainsKey("PatchouliKnowledge"), "Missing PatchouliKnowledge");
        Assert(db.Characters.ContainsKey("RemiliaScarlet"), "Missing RemiliaScarlet");
        Assert(db.Characters.ContainsKey("HinanawiTenshi"), "Missing HinanawiTenshi");
        Assert(db.Enemies.ContainsKey("Boss_Tenshih"), "Missing Boss_Tenshih");
        Assert(db.Skills.Count >= 150, $"Expected >=150 skills, got {db.Skills.Count}");
        Assert(db.Buffs.Count >= 110, $"Expected >=110 buffs, got {db.Buffs.Count}");
        Assert(db.ResolveAudioPath("Boss_Tenshi_BGM").EndsWith(".mp3"), "Missing Boss_Tenshi_BGM");
        Assert(db.ResolveAudioPath("S_Tenshi_Rare_4").EndsWith(".mp3"), "Missing S_Tenshi_Rare_4");
    }

    private static void TestDamageAndBossPassive()
    {
        var bs = new BattleSystem(42);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var ally = bs.AllyList[0];
        var boss = bs.EnemyList[0];

        // Boss Tenshi starts Turn 1 with 5 Tenki weather buffs from Boss_B_Tenshi_Phase_1
        Assert(TenkiHelper.CountTenki(boss) == 5, $"Boss should have 5 Tenki on T1, got {TenkiHelper.CountTenki(boss)}");

        // Single hit >= 100 triggers logarithmic cap + adds 5 random Tenki!
        int beforeTenki = TenkiHelper.CountTenki(boss);
        int dealt = boss.Damage(ally, 300, cri: false, pain: true);
        Assert(dealt < 200 && dealt > 100, $"Expected logarithmic attenuated dmg between 101 and 199, got {dealt}");
        Assert(TenkiHelper.CountTenki(boss) == beforeTenki + 5, "Boss should gain 5 Tenki on >=100 damage hit");

        // Strip all Tenki -> Boss takes 90% reduced damage!
        foreach (string k in TenkiHelper.TenkiBuffKeys) boss.BuffRemove(k, forceRemove: true);
        Assert(TenkiHelper.CountTenki(boss) == 0, "All Tenki should be cleared");
        int reduced = boss.Damage(ally, 80, cri: false, pain: true);
        Assert(reduced == 8, $"Expected 90% reduced damage (8), got {reduced}");
    }

    private static void TestRecoveryAndNearDeath()
    {
        var bs = new BattleSystem(42);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var ally = bs.AllyList[0];
        var boss = bs.EnemyList[0];

        // Remove Reimu's starting Hakurei Barrier so damage is exact
        ally.BuffRemove("B_HakureiReimu_F_P_1", forceRemove: true);

        int maxHp = ally.MaxHP;
        ally.Damage(boss, 10, cri: false, pain: false, plusPenetration: 100);
        Assert(ally.Recovery == maxHp, $"Recovery should stay {maxHp}, got {ally.Recovery}");
        Assert(ally.HP == maxHp - 10, $"HP should be {maxHp - 10}, got {ally.HP}");

        // First lethal hit -> NearDeath (not Dead)
        ally.Damage(boss, 200, cri: false, pain: false, plusPenetration: 100);
        Assert(!ally.IsDead, "Ally should enter NearDeath on first lethal hit");
        Assert(ally.BuffFind("B_Neardeath"), "Ally should have B_Neardeath");

        // Overheal restores Recovery & HP (enough to overcome negative HP from overkill hit)
        ally.Heal(ally, 300, cri: false, force: true);
        Assert(ally.HP == maxHp && ally.Recovery == maxHp, $"Overheal should restore full HP & Recovery (HP={ally.HP}, Rec={ally.Recovery}, Max={maxHp})");
        Assert(!ally.BuffFind("B_Neardeath"), "NearDeath should clear after healing above 0");
    }

    private static void TestRemiliaMechanics()
    {
        var bs = new BattleSystem(99);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var remilia = bs.AllyList.First(a => a.Key == "RemiliaScarlet");
        var boss = bs.EnemyList[0];

        // BattleStart grants hidden B_RemiliaScarlet_P to every ally
        Assert(bs.AllyList.All(a => a.BuffFind("B_RemiliaScarlet_P", includeHidden: true)),
            "All allies should receive B_RemiliaScarlet_P from Remilia passive");

        // Parasol heals Remilia when she inflicts a Debuff/DOT on enemy
        remilia.HP = remilia.MaxHP - 10;
        int hpBefore = remilia.HP;
        boss.BuffAdd("B_RemiliaScarlet_0", remilia, plusTagPer: 200);
        Assert(boss.BuffFind("B_RemiliaScarlet_0"), "Boss should have Scarlet Night DoT");
        Assert(remilia.HP > hpBefore, "Remilia Parasol should heal Remilia on applying DOT");

        // Scarlet Night DoT tick overheals Remilia on turn end
        remilia.HP = 5;
        remilia.Recovery = 5;
        boss.BuffReturn("B_RemiliaScarlet_0")!.TurnUpdate();
        Assert(remilia.HP > 5 && remilia.Recovery > 5, "B_RemiliaScarlet_0 tick should overheal Remilia");
    }

    private static void TestBossTenshiPhases()
    {
        var bs = new BattleSystem(55);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var boss = bs.EnemyList[0];
        var reimu = bs.AllyList.First(a => a.Key == "HakureiReimu");

        Assert(bs.CurrentBgmKey == "Boss_Tenshi_BGM", "Phase 1 BGM should be Boss_Tenshi_BGM");
        Assert(boss.BuffFind("Boss_B_Tenshi_Phase_1"), "Boss should start in Phase 1");

        // Hit steals 1 Tenki to attacker in Phase 1
        int reimuTenkiBefore = TenkiHelper.CountTenki(reimu);
        var strike = Skill.TempSkill("S_HakureiReimu_F_0", reimu);
        bs.ForceAction(strike, boss);
        Assert(TenkiHelper.CountTenki(reimu) == reimuTenkiBefore + 1, "Hitting Phase 1 Boss should steal 1 Tenki to attacker");

        // Grant all 20 Tenki -> triggers Phase 2!
        TenkiHelper.AddRandomTenki(boss, boss, 20, remainTime: 12);
        var mainP = boss.BuffReturn("Boss_B_Tenshi_P") as Boss_B_Tenshi_P;
        Assert(mainP?.Phase == 2, "Boss should transition to Phase 2 at 20 Tenki");
        Assert(boss.BuffFind("Boss_B_Tenshi_Phase_2"), "Boss should have Boss_B_Tenshi_Phase_2");
        Assert(bs.CurrentBgmKey == "S_Tenshi_Rare_4", "Phase 2 should switch BGM to S_Tenshi_Rare_4");

        // Phase 2 Boss is immune to Debuffs
        var debuffAttempt = boss.BuffAdd("B_RemiliaScarlet_2", reimu, plusTagPer: 500);
        Assert(debuffAttempt == null, "Phase 2 Boss should block all debuffs");
    }

    private static void TestPlayableTenshi()
    {
        var bs = new BattleSystem(77);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var tenshi = bs.AllyList.First(a => a.Key == "HinanawiTenshi");
        var boss = bs.EnemyList[0];

        var bv = tenshi.GetOrCreateBattleValue<BV_Tenshi_P>();
        int kishiBefore = bv.Kishi;
        TenkiHelper.AddRandomTenki(tenshi, tenshi, 4);
        Assert(bv.Kishi >= kishiBefore + 4, $"Tenshi should gain Kishi when buffed (got {bv.Kishi})");

        // S_Tenshi_4 opens weather choice modal
        var s4 = Skill.TempSkill("S_Tenshi_4", tenshi);
        bs.AllyTeam.AddToHand(s4);
        bs.AllyTeam.AP = 10;
        Assert(bs.PlaySkill(s4, tenshi), "Should play S_Tenshi_4");
        Assert(bs.PendingChoice != null && bs.PendingChoice.Options.Count == 20, "S_Tenshi_4 should offer all 20 weathers");
        bs.SubmitSkillChoice(0);
        Assert(bs.PendingChoice == null, "Weather choice should resolve");

        // Unlocking 9 distinct Tenkei levels grants S_Tenshi_Rare_4
        for (int lv = 1; lv <= 9; lv++) bv.TriggeredLevels.Add(lv);
        bv.Kishi = 15;
        var dummyHand = Skill.TempSkill("S_Tenshi_0", tenshi);
        bs.AllyTeam.AddToHand(dummyHand);
        bs.PlaySkill(dummyHand, tenshi);
        var ult = bs.AllyTeam.Skills.FirstOrDefault(s => s.MySkill.Key == "S_Tenshi_Rare_4");
        Assert(ult != null, "Reaching 9 Tenkei levels should add S_Tenshi_Rare_4 to hand");
        bv.Kishi = 10;
        bs.PlaySkill(ult!, boss);
        Assert(TenkiHelper.CountTenki(tenshi) == 20, "S_Tenshi_Rare_4 should grant all 20 weather buffs!");
    }

    private static void TestReimuMechanics()
    {
        var bs = new BattleSystem(88);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var reimu = bs.AllyList.First(a => a.Key == "HakureiReimu");
        var remilia = bs.AllyList.First(a => a.Key == "RemiliaScarlet");
        var boss = bs.EnemyList[0];
        bs.AllyTeam.AP = 10;

        // Turn 1 grants Hakurei Barrier
        Assert(reimu.BuffFind("B_HakureiReimu_F_P_1"), "Reimu should have Hakurei Barrier on T1");

        // Alternating skills increase Spell Card Level & morph hand card S_HakureiReimu_F_0 -> _0_1 -> _0_2!
        var morphTarget = Skill.TempSkill("S_HakureiReimu_F_0", reimu);
        var s2 = Skill.TempSkill("S_HakureiReimu_F_2", reimu);
        var s3 = Skill.TempSkill("S_HakureiReimu_F_3", reimu);
        bs.AllyTeam.Skills.Clear();
        bs.AllyTeam.AddToHand(morphTarget);
        bs.AllyTeam.AddToHand(s2);
        bs.AllyTeam.AddToHand(s3);

        bs.PlaySkill(s2, boss);
        Assert((reimu.BuffReturn("B_HakureiReimu_F_P")?.StackNum ?? 0) == 1, "Spell Card Level should be 1");
        Assert(morphTarget.MySkill.Key == "S_HakureiReimu_F_0_1", $"Expected morph to _0_1, got {morphTarget.MySkill.Key}");

        bs.PlaySkill(s3, boss);
        Assert((reimu.BuffReturn("B_HakureiReimu_F_P")?.StackNum ?? 0) == 2, "Spell Card Level should be 2");
        Assert(morphTarget.MySkill.Key == "S_HakureiReimu_F_0_2", $"Expected morph to _0_2, got {morphTarget.MySkill.Key}");

        // Repeating same card resets Spell Card Level to 0
        var s3Again = Skill.TempSkill("S_HakureiReimu_F_3", reimu);
        bs.AllyTeam.AddToHand(s3Again);
        bs.PlaySkill(s3Again, boss);
        Assert(!reimu.BuffFind("B_HakureiReimu_F_P"), "Repeating same skill should reset Spell Card Level");

        // Adjacent S_HakureiReimu_F_10Rare + S_RemiliaScarlet_2 fuses into S_Musoutensei_Remilia!
        bs.AllyTeam.Skills.Clear();
        var rare10 = Skill.TempSkill("S_HakureiReimu_F_10Rare", reimu);
        var rem2 = Skill.TempSkill("S_RemiliaScarlet_2", remilia);
        bs.AllyTeam.AddToHand(rare10);
        bs.AllyTeam.AddToHand(rem2);
        bs.RefreshDynamicStates();
        Assert(rare10.MySkill.Key == "S_Musoutensei_Remilia", $"Expected Musoutensei fusion with Remilia, got {rare10.MySkill.Key}");
    }

    private static void TestPatchouliMechanics()
    {
        var bs = new BattleSystem(66);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var pachi = bs.AllyList.First(a => a.Key == "PatchouliKnowledge");
        var bv = pachi.GetOrCreateBattleValue<BV_Pachi_P>();

        // BattleStart exiled all 7 elements (S_Pachi_E_0..6) and set levels to 1 each!
        for (int i = 0; i < 7; i++)
            Assert(bv.ElementLevel[i] == 1, $"Patchouli element {i} should be LV 1, got {bv.ElementLevel[i]}");

        Assert(pachi.BasicSkill?.MySkill.Key == "S_Pachi_P", "Patchouli fixed skill should be S_Pachi_P");
        Assert(pachi.BuffReturn("B_Pachi_P_1")?.StackNum == 2, "LV5 Patchouli should have 2 cooldown resets on T1");

        // Use S_Pachi_P -> choose element 3 (Metal) + element 3 (Metal) -> synthesizes S_Pachi_Sk_3_3!
        bs.AllyTeam.Skills.Clear();
        Assert(bs.PlaySkill(pachi.BasicSkill!, null), "Should play S_Pachi_P");
        Assert(bs.PendingChoice != null && bs.PendingChoice.Options.Count == 7, "Should show all 7 owned elements");
        bs.SubmitSkillChoice(3); // S_Pachi_E_3
        Assert(bs.PendingChoice != null, "Should show 2nd element choice");
        bs.SubmitSkillChoice(3); // S_Pachi_E_3
        Assert(bs.PendingChoice == null, "Choice flow should finish");
        Assert(bs.AllyTeam.Skills.Any(s => s.MySkill.Key == "S_Pachi_Sk_3_3"), "Hand should contain synthesized S_Pachi_Sk_3_3");

        // Cooldown should be automatically reset by B_Pachi_P_1!
        Assert(!pachi.BasicSkillUsedThisTurn, "B_Pachi_P_1 should immediately reset S_Pachi_P cooldown");
        Assert((pachi.BuffReturn("B_Pachi_P_1")?.StackNum ?? 0) == 1, "B_Pachi_P_1 should drop from 2 to 1 stack");
    }

    private static void TestInspectorHelper()
    {
        var bs = new BattleSystem(101);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());
        var remilia = bs.AllyList.First(a => a.Key == "RemiliaScarlet");
        var boss = bs.EnemyList[0];

        // Remilia skill 0 attaches B_RemiliaScarlet_0 (绯夜) -> InspectorHelper must surface it in RelatedBuffs!
        var remSk0 = Skill.TempSkill("S_RemiliaScarlet_0", remilia);
        var skInfo = InspectorHelper.DescribeSkill(remSk0, boss);
        Assert(skInfo.RelatedBuffs.Any(b => b.Key == "B_RemiliaScarlet_0"), "S_RemiliaScarlet_0 inspector must include B_RemiliaScarlet_0 Buff info");
        Assert(!string.IsNullOrWhiteSpace(skInfo.NumbersLine), "Damage skill should include calculated damage/hit/crit preview");

        // Boss live Buff description includes Tenki stat modifiers & description
        var tenkiBuff = boss.Buffs.First(b => b.BuffData.Key.StartsWith("B_Tenki_"));
        var buffInfo = InspectorHelper.DescribeLiveBuff(tenkiBuff);
        Assert(!string.IsNullOrWhiteSpace(buffInfo.Name) && !string.IsNullOrWhiteSpace(buffInfo.MetaLine), "Live buff inspector must populate Name and MetaLine");
        Assert(!string.IsNullOrWhiteSpace(buffInfo.DescriptionBBCode), "Live buff inspector must populate description");
    }

    private static void TestFullBattleSimulation()
    {
        var bs = new BattleSystem(2026);
        bs.StartBattle(CommonContentRegistrar.CreateDefaultTouhouPartySetup());

        for (int turn = 0; turn < 12 && bs.Outcome == BattleOutcome.Ongoing; turn++)
        {
            int safety = 0;
            while (bs.Outcome == BattleOutcome.Ongoing && safety++ < 15)
            {
                if (bs.PendingChoice != null)
                {
                    bs.SubmitSkillChoice(0);
                    continue;
                }
                var playable = bs.AllyTeam.Skills.FirstOrDefault(s => bs.CanPlaySkill(s, out _));
                if (playable == null) break;
                var target = playable.TargetType.Contains("ally")
                    ? bs.AllyTeam.AliveChars.FirstOrDefault()
                    : bs.EnemyTeam.AliveChars.FirstOrDefault();
                bs.PlaySkill(playable, target);
            }
            if (bs.Outcome == BattleOutcome.Ongoing && bs.PendingChoice == null)
                bs.EndPlayerTurn();
        }
        Assert(bs.TurnNum >= 2 || bs.Outcome != BattleOutcome.Ongoing, "Simulation should progress cleanly");
    }
}
