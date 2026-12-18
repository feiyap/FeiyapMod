using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using HarmonyLib;
using UnityEngine;

namespace DiffcultSystem
{
    /// <summary>
    /// 脑啡肽全局管理与无遗物化战斗效果控制器。
    /// 替代原先挂载在遗物栏中的 Endorphin 被动遗物。
    /// </summary>
    public static class EndorphinEffects
    {
        public static readonly List<string> EndorphinList = new List<string>
        {
            "Endorphin_Addicted",
            "Endorphin_Paranoid",
            "Endorphin_Sly",
            "Endorphin_InlandEmpire",
            "Endorphin_Mystical",
            "Endorphin_Unified",
            "Endorphin_Innovative",
            "Endorphin_Composed",
            "Endorphin_Guiding",
            "Endorphin_Persistent"
        };

        public static readonly EndorphinBattleSystemEffects BattleSystemHandler = new EndorphinBattleSystemEffects();
        public static readonly EndorphinBattleCharEffects BattleCharHandler = new EndorphinBattleCharEffects();

        public static bool IsActive(string key)
        {
            if (string.IsNullOrEmpty(key) || PlayData.TSavedata == null)
            {
                return false;
            }

            return EndorphinSave.Instance.endorphinActiveList.Exists(a => a == key);
        }

        public static void EnableEndorphin(string key)
        {
            if (string.IsNullOrEmpty(key) || IsActive(key))
            {
                return;
            }

            EndorphinSave.Instance.endorphinActiveList.Add(key);
            EndorphinSave.Instance.updateEndorphin(key, true);

            // 立刻刷新队伍属性（如同舟共济最大体力+5、坚韧不拔减伤等）
            if (PlayData.TSavedata?.Party != null)
            {
                foreach (Character ch in PlayData.TSavedata.Party)
                {
                    ch?.GetStatUpdate();
                }
            }
        }

        public static string BuildActiveTooltipText()
        {
            List<string> activeList = PlayData.TSavedata != null
                ? EndorphinSave.Instance.endorphinActiveList
                : null;

            if (activeList == null || activeList.Count == 0)
            {
                return ModLocalization.EndorphinCampTooltipEmpty;
            }

            string names = string.Join("\n", activeList.Select(key =>
            {
                ItemBase item = ItemBase.GetItem(key, 1);
                return "- " + (item?.GetName ?? key);
            }));

            return ModLocalization.EndorphinCampTooltipActiveHeader + "\n" + names;
        }
    }

    /// <summary>
    /// 通过 ModDefinition.BattleSystem_ModIReturn 注册的全局战斗事件监听器。
    /// </summary>
    public class EndorphinBattleSystemEffects :
        IP_BattleStart_Ones,
        IP_PlayerTurn,
        IP_TurnEnd,
        IP_DrawNumChange,
        IP_BattleEndRewardChange
    {
        public void BattleStart(BattleSystem Ins)
        {
            // 坚韧不拔：-敌人拥有30%濒死抵抗。
            if (!EndorphinEffects.IsActive("Endorphin_Persistent") || Ins == null)
            {
                return;
            }

            foreach (BattleEnemy enemy in Ins.EnemyList)
            {
                if (enemy != null && !enemy.IsDead)
                {
                    enemy.BuffAdd("B_Endorphin_PersistentResist", enemy, true);
                }
            }
        }

        public void Turn()
        {
            if (BattleSystem.instance == null)
            {
                return;
            }

            // 坚韧不拔：刷新角色属性以同步「场上有3个及以上敌人时获得保护体力极限」
            if (EndorphinEffects.IsActive("Endorphin_Persistent"))
            {
                foreach (BattleAlly ally in BattleSystem.instance.AllyList)
                {
                    ally?.Info?.GetStatUpdate();
                }
            }

            // 疑神疑鬼：+战斗开始时，从当前抽牌堆中的露西技能里随机复制一张加入抽牌堆。
            if (EndorphinEffects.IsActive("Endorphin_Paranoid") && BattleSystem.instance.TurnNum == 1)
            {
                BattleChar lucy = BattleSystem.instance.AllyTeam.LucyChar;
                List<Skill> lucyInDeck = BattleSystem.instance.AllyTeam.Skills_Deck
                    .Where(s => s != null && (s.Master == lucy || s.Master == BattleSystem.instance.AllyTeam.LucyAlly))
                    .ToList();
                if (lucyInDeck.Count > 0)
                {
                    Skill pick = lucyInDeck.Random(lucy.GetRandomClass().Main);
                    string lucySkillKey = pick.MySkill.KeyID;
                    Skill lucySkill = Skill.TempSkill(lucySkillKey, lucy, BattleSystem.instance.AllyTeam);
                    BattleSystem.instance.AllyTeam.Skills_Deck.Add(lucySkill);
                }
            }

            // 循循善诱：+每经过一个区域，战斗开始时获得1点法力值。
            if (EndorphinEffects.IsActive("Endorphin_Guiding") && BattleSystem.instance.TurnNum == 1)
            {
                BattleSystem.instance.AllyTeam.AP += PlayData.TSavedata.StageNum;
                if (BattleSystem.instance.AllyTeam.AP > BattleSystem.instance.AllyTeam.MAXAP)
                {
                    BattleSystem.instance.AllyTeam.AP = BattleSystem.instance.AllyTeam.MAXAP;
                }
            }
        }

        public void TurnEnd()
        {
            if (BattleSystem.instance == null)
            {
                return;
            }

            // 食髓知味：+回合结束时丢弃所有手牌；-速度小于3时，回合结束所有队员获得「食髓知味」。
            if (EndorphinEffects.IsActive("Endorphin_Addicted"))
            {
                BattleSystem.DelayInput(DiscardAllHandSkills());
                if (PlayData.PartySpeed < 3)
                {
                    foreach (BattleAlly ba in BattleSystem.instance.AllyList)
                    {
                        ba.BuffAdd("B_Endorphin_Addicted", ba);
                    }
                }
            }
        }

        static IEnumerator DiscardAllHandSkills()
        {
            yield return new WaitForFixedUpdate();

            if (BattleSystem.instance?.AllyTeam?.Skills != null)
            {
                for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
                {
                    BattleSystem.instance.AllyTeam.Skills[i].Delete(false);
                }
            }

            yield return new WaitForFixedUpdate();
        }

        // 标新立异：-战斗开始时，只会抽取1名随机队员的技能。（包括普通技能和稀有技能）
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            if (EndorphinEffects.IsActive("Endorphin_Innovative") &&
                BattleSystem.instance != null &&
                BattleSystem.instance.TurnNum == 0)
            {
                OutNum = 0;
                BattleChar only = BattleSystem.instance.AllyList.Random(BattleRandom.PassiveItem);
                for (int i = 0; i < DrawNum; i++)
                {
                    BattleSystem.instance.AllyTeam.CharacterDraw(only);
                }
            }
            else
            {
                OutNum = DrawNum;
            }
        }

        // 内陆帝国：+战斗结束时获得4个额外的随机战利品。
        public void BattleEndRewardChange()
        {
            if (!EndorphinEffects.IsActive("Endorphin_InlandEmpire"))
            {
                return;
            }

            EndorphinInlandEmpireLoot.AddExtraBattleRewards(4);
        }
    }

    /// <summary>
    /// 通过 ModDefinition.BattleChar_ModIReturn 注册的角色级战斗事件监听器（仅挂于我方 BattleAlly）。
    /// </summary>
    public class EndorphinBattleCharEffects :
        IP_SkillUse_Target,
        IP_HPChange,
        IP_DamageTake
    {
        // 鬼祟玲珑：-攻击时，随机获得法力值。（0~3）
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (!EndorphinEffects.IsActive("Endorphin_Sly") || BattleSystem.instance == null || SP == null)
            {
                return;
            }

            if (SP.LastHit && !SP.SkillData.PlusHit && SP.SkillData.IsDamage)
            {
                BattleSystem.instance.AllyTeam.AP += UnityEngine.Random.Range(0, 4);
            }
        }

        // 同舟共济：-体力值最低的队员嘲讽值 +77
        public void HPChange(BattleChar Char, bool Healed)
        {
            if (!EndorphinEffects.IsActive("Endorphin_Unified") || BattleSystem.instance == null)
            {
                return;
            }

            BattleAlly ba = BattleSystem.instance.AllyList.OrderBy(bab => bab.HP).FirstOrDefault();
            if (ba == null)
            {
                return;
            }

            if (!ba.BuffFind("B_UnifiedDebuff"))
            {
                foreach (BattleAlly ba2 in BattleSystem.instance.AllyList)
                {
                    ba2.BuffRemove("B_UnifiedDebuff");
                }

                ba.BuffAdd("B_UnifiedDebuff", ba);
            }
        }

        // 同舟共济：+濒死状态队员每受到攻击时抽取1个技能。
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (!EndorphinEffects.IsActive("Endorphin_Unified") || BattleSystem.instance == null || Target == null)
            {
                return;
            }

            if (Target.Info.Ally && Target.HP <= 0)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
    }

    /// <summary>
    /// 接管原 Endorphin 被动遗物的 PlusStat（速度/抽牌/最大体力/减伤/保护体力极限）、
    /// 露西技能 0 费词条以及旧存档遗物清理。
    /// </summary>
    [HarmonyPatch(typeof(PlayData), nameof(PlayData.PartySpeed), MethodType.Getter)]
    public static class PlayData_PartySpeed_Endorphin_Patch
    {
        [HarmonyPostfix]
        static void Postfix(ref int __result)
        {
            if (EndorphinEffects.IsActive("Endorphin_Addicted"))
            {
                __result += 2;
            }
        }
    }

    [HarmonyPatch(typeof(PlayData), nameof(PlayData.GetDraw), MethodType.Getter)]
    public static class PlayData_GetDraw_Endorphin_Patch
    {
        [HarmonyPostfix]
        static void Postfix(ref int __result)
        {
            if (EndorphinEffects.IsActive("Endorphin_Addicted"))
            {
                __result += 4;
            }
        }
    }

    [HarmonyPatch(typeof(Character), nameof(Character.GetStatUpdate))]
    public static class Character_GetStatUpdate_Endorphin_Patch
    {
        [HarmonyPrefix]
        static void Prefix(Character __instance, out int __state)
        {
            __state = __instance != null ? __instance.BeforeMaxHP : 0;
        }

        [HarmonyPostfix]
        static void Postfix(Character __instance, int __state)
        {
            if (__instance == null || !__instance.Ally || __instance.G_get_stat == null)
            {
                return;
            }

            bool statChanged = false;
            int prevMaxHp = __instance.G_get_stat.maxhp;

            // 同舟共济：+队员最大体力值+5。
            if (EndorphinEffects.IsActive("Endorphin_Unified"))
            {
                __instance.G_get_stat.maxhp += 5;
                statChanged = true;
            }

            // 坚韧不拔：+队伍受到伤害-10%；场上有3个及以上敌人时获得保护体力极限。
            if (EndorphinEffects.IsActive("Endorphin_Persistent"))
            {
                __instance.G_get_stat.DMGTaken -= 10;
                if (BattleSystem.instance != null && BattleSystem.instance.EnemyList != null)
                {
                    int aliveEnemyCount = BattleSystem.instance.EnemyList.Count(enemy => enemy != null && !enemy.IsDead);
                    if (aliveEnemyCount >= 3)
                    {
                        __instance.G_get_stat.Strength = true;
                    }
                }

                statChanged = true;
            }

            if (!statChanged)
            {
                return;
            }

            __instance.G_get_stat = Character.StatC(__instance.G_get_stat);

            int newMaxHp = __instance.G_get_stat.maxhp;
            if (newMaxHp != prevMaxHp)
            {
                if (__state != 0 && __state != newMaxHp)
                {
                    if (__instance.Hp >= 1)
                    {
                        int scaledHp = (int)Math.Round(Misc.PerToNum(__instance.Hp, Misc.NumToPer(prevMaxHp, newMaxHp)));
                        __instance.Hp = scaledHp <= 1 ? 1 : scaledHp;
                    }

                    if (BattleSystem.instance != null && __instance.GetBattleChar != null)
                    {
                        int scaledRec = (int)Misc.PerToNum(__instance.GetBattleChar.Recovery, Misc.NumToPer(prevMaxHp, newMaxHp));
                        __instance.GetBattleChar.Recovery = __instance.GetBattleChar.Recovery >= 1
                            ? (scaledRec <= 1 ? 1 : scaledRec)
                            : scaledRec;
                    }
                }

                __instance.BeforeMaxHP = newMaxHp;
            }
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "FixedUpdate")]
    public static class BattleSystem_FixedUpdate_Endorphin_Patch
    {
        static int fixCount;

        [HarmonyPostfix]
        static void Postfix(BattleSystem __instance)
        {
            if (__instance == null || __instance.AllyTeam == null)
            {
                return;
            }

            fixCount++;
            if (fixCount < 12)
            {
                return;
            }

            fixCount = 0;

            // 鬼祟玲珑：+露西技能法力值固定为0。
            if (EndorphinEffects.IsActive("Endorphin_Sly"))
            {
                foreach (Skill skill in __instance.AllyTeam.Skills)
                {
                    if (skill != null &&
                        (skill.Master == __instance.AllyTeam.LucyAlly ||
                         skill.Master == __instance.AllyTeam.LucyChar) &&
                        skill.ExtendedFind_DataName("SE_Sly_0") == null)
                    {
                        skill.ExtendedAdd(Skill_Extended.DataToExtended("SE_Sly_0"));
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(FieldSystem), nameof(FieldSystem.StageStart))]
    public static class FieldSystem_StageStart_EndorphinCleanup_Patch
    {
        [HarmonyPostfix]
        static void Postfix()
        {
            EndorphinSave.CleanupLegacyEndorphinRelic();
        }
    }
}
