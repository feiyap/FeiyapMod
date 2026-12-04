using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;
using UnityEngine;

namespace Rien
{
    /// <summary>
    /// 生成牌、指令标记、代行层数。多张牌共用。
    /// </summary>
    public static class RienUtil
    {
        public static bool IsCommon(string key)
        {
            if (string.IsNullOrEmpty(key) || !key.StartsWith("S_Rien_"))
            {
                return false;
            }
            int number;
            return int.TryParse(key.Substring("S_Rien_".Length), out number) && number >= 1 && number <= 9;
        }

        public static bool IsAttack(Skill skill)
        {
            if (skill == null || !skill.IsDamage || skill.MySkill == null || skill.MySkill.Target == null)
            {
                return false;
            }
            string key = skill.MySkill.Target.Key;
            return key == GDEItemKeys.s_targettype_enemy || key == GDEItemKeys.s_targettype_all_enemy;
        }

        public static bool IsSingleAttack(Skill skill)
        {
            if (skill == null || !skill.IsDamage || skill.MySkill == null || skill.MySkill.Target == null)
            {
                return false;
            }
            return skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy;
        }

        public static bool IsOwn(Skill skill, BattleChar owner)
        {
            return skill != null && owner != null && skill.Master == owner;
        }

        public static int Cost(Skill skill)
        {
            if (skill == null)
            {
                return 0;
            }
            return Mathf.Max(0, skill.AP);
        }

        public static int FixedSkillCost(BattleChar owner)
        {
            return HasBuff(owner, ModItemKeys.Buff_B_Rien_Fatigue) ? 1 : 0;
        }

        public static bool HasBuff(BattleChar owner, string key)
        {
            return owner != null && owner.BuffFind(key, false);
        }

        public static int Stacks(BattleChar owner, string key)
        {
            if (owner == null || !owner.BuffFind(key, false))
            {
                return 0;
            }
            Buff buff = owner.BuffReturn(key, false);
            if (buff == null || buff.DestroyBuff)
            {
                return 0;
            }
            return buff.StackNum;
        }

        public static int HermesCap(BattleChar owner)
        {
            return Stacks(owner, ModItemKeys.Buff_B_Rien_Grace) >= 9 ? 9 : 8;
        }

        /// <summary>
        /// 加层时游戏读取增益数据里的 MaxStack。指令加护满 9 层时把代行上限写成 9。
        /// </summary>
        public static void SyncHermesCap(BattleChar owner)
        {
            int cap = HermesCap(owner);
            Buff buff = null;
            if (owner != null && owner.BuffFind(ModItemKeys.Buff_B_Rien_Hermes, false))
            {
                buff = owner.BuffReturn(ModItemKeys.Buff_B_Rien_Hermes, false);
            }
            if (buff != null && buff.BuffData != null)
            {
                if (buff.BuffData.MaxStack != cap)
                {
                    buff.BuffData.MaxStack = cap;
                }
                return;
            }
            GDEBuffData data = new GDEBuffData(ModItemKeys.Buff_B_Rien_Hermes);
            if (data.MaxStack != cap)
            {
                data.MaxStack = cap;
            }
        }

        public static void AddHermes(BattleChar owner, int amount)
        {
            if (owner == null || amount <= 0)
            {
                return;
            }
            SyncHermesCap(owner);
            int room = HermesCap(owner) - Stacks(owner, ModItemKeys.Buff_B_Rien_Hermes);
            int give = Mathf.Min(amount, room);
            for (int i = 0; i < give; i++)
            {
                owner.BuffAdd(ModItemKeys.Buff_B_Rien_Hermes, owner, false, 0, false, -1, false);
            }
        }

        public static void ClearHermes(BattleChar owner)
        {
            if (owner == null)
            {
                return;
            }
            P_Rien passive = owner.Info != null ? owner.Info.Passive as P_Rien : null;
            if (passive != null)
            {
                passive.HermesKeys.Clear();
            }
            if (!owner.BuffFind(ModItemKeys.Buff_B_Rien_Hermes, false))
            {
                return;
            }
            Buff buff = owner.BuffReturn(ModItemKeys.Buff_B_Rien_Hermes, false);
            if (buff != null)
            {
                buff.SelfDestroy();
            }
        }

        public static void AddGrace(BattleChar owner, int amount)
        {
            AddStacks(owner, ModItemKeys.Buff_B_Rien_Grace, amount);
        }

        public static void AddFortuna(BattleChar owner, int amount)
        {
            AddStacks(owner, ModItemKeys.Buff_B_Rien_Fortuna, amount);
        }

        public static void AddStacks(BattleChar owner, string key, int amount)
        {
            if (owner == null || amount <= 0)
            {
                return;
            }
            for (int i = 0; i < amount; i++)
            {
                owner.BuffAdd(key, owner, false, 0, false, -1, false);
            }
        }

        public static void RefreshFatigue(BattleChar owner)
        {
            if (owner == null)
            {
                return;
            }
            if (!owner.BuffFind(ModItemKeys.Buff_B_Rien_Fatigue, false))
            {
                owner.BuffAdd(ModItemKeys.Buff_B_Rien_Fatigue, owner, false, 0, false, -1, false);
            }
            Buff buff = owner.BuffReturn(ModItemKeys.Buff_B_Rien_Fatigue, false);
            if (buff == null || buff.StackInfo == null)
            {
                return;
            }
            for (int i = 0; i < buff.StackInfo.Count; i++)
            {
                buff.StackInfo[i].RemainTime = 2;
            }
        }

        public static void AddBarrier(BattleChar owner, int hp)
        {
            if (owner == null || hp <= 0)
            {
                return;
            }
            Buff bar = owner.BuffAdd(ModItemKeys.Buff_B_Rien_Barrier, owner, false, 0, false, -1, false);
            if (bar != null)
            {
                bar.BarrierHP += hp;
            }
        }

        /// <summary>
        /// 专属普通技能打出时给 1 层代行。同一种只记一次；当前已到上限时不记入。
        /// 仿造之心仍按费用另给，但衍生牌不算。
        /// </summary>
        public static void GrantHermes(BattleChar owner, Skill skill, List<string> granted)
        {
            if (owner == null || skill == null || skill.PlusHit || skill.FreeUse || !IsOwn(skill, owner) || skill.MySkill == null)
            {
                return;
            }
            string key = skill.MySkill.KeyID;
            if (!IsCommon(key))
            {
                return;
            }
            if (granted != null && !granted.Contains(key) && Stacks(owner, ModItemKeys.Buff_B_Rien_Hermes) < HermesCap(owner))
            {
                granted.Add(key);
                AddHermes(owner, 1);
            }
            if (HasBuff(owner, ModItemKeys.Buff_B_Rien_Imitate) && IsAttack(skill))
            {
                AddHermes(owner, Cost(skill));
            }
        }

        public static void ClearTargets()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return;
            }
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy == null)
                {
                    continue;
                }
                Buff buff = enemy.BuffReturn(ModItemKeys.Buff_B_Rien_Target, false);
                if (buff != null && !buff.DestroyBuff)
                {
                    buff.SelfDestroy();
                }
            }
        }

        public static bool HasMark(Skill skill)
        {
            return HasExtended<SE_Rien_Mark>(skill);
        }

        public static void ClearMarks(BattleChar owner)
        {
            if (owner == null || owner.MyTeam == null)
            {
                return;
            }
            ClearMarks(owner.MyTeam.Skills);
            ClearMarks(owner.MyTeam.Skills_Deck);
            ClearMarks(owner.MyTeam.Skills_UsedDeck);
        }

        public static void MarkSkill(Skill skill)
        {
            if (skill == null || HasMark(skill))
            {
                return;
            }
            skill.ExtendedAdd(ModItemKeys.SkillExtended_SE_Rien_Mark);
        }

        public static Skill AddGenerated(BattleChar owner, string key)
        {
            Skill skill = MakeGenerated(owner, key);
            if (skill == null || owner.MyTeam == null)
            {
                return null;
            }
            owner.MyTeam.Add(skill, true);
            return HandCopy(owner, skill);
        }

        /// <summary>
        /// 取实际留在手牌里的那一张。Add 若复制了技能，标记必须打在复制体上。
        /// </summary>
        public static Skill HandCopy(BattleChar owner, Skill created)
        {
            if (owner == null || owner.MyTeam == null || owner.MyTeam.Skills == null)
            {
                return created;
            }
            if (created != null && owner.MyTeam.Skills.Contains(created))
            {
                return created;
            }
            string key = created != null && created.MySkill != null ? created.MySkill.KeyID : null;
            if (string.IsNullOrEmpty(key))
            {
                return created;
            }
            Skill found = null;
            foreach (Skill skill in owner.MyTeam.Skills)
            {
                if (skill != null && skill.MySkill != null && skill.MySkill.KeyID == key && IsOwn(skill, owner))
                {
                    found = skill;
                }
            }
            return found != null ? found : created;
        }

        /// <summary>
        /// 能作为本回合指令的牌：指向敌人。不依赖 IsDamage，生成当帧该值可能还是 false。
        /// </summary>
        public static bool CanPrescript(Skill skill, BattleChar owner)
        {
            if (!IsOwn(skill, owner) || skill.MySkill == null || skill.MySkill.Target == null)
            {
                return false;
            }
            string key = skill.MySkill.Target.Key;
            return key == GDEItemKeys.s_targettype_enemy || key == GDEItemKeys.s_targettype_all_enemy;
        }

        public static Skill MakeGenerated(BattleChar owner, string key)
        {
            if (owner == null || owner.MyTeam == null || string.IsNullOrEmpty(key))
            {
                return null;
            }
            Skill skill = Skill.TempSkill(key, owner, owner.MyTeam);
            if (skill == null)
            {
                return null;
            }
            skill.isExcept = true;
            skill.AutoDelete = 2;
            return skill;
        }

        public static void Echo(BattleChar owner, string key, BattleChar target, bool half)
        {
            if (owner == null || owner.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            Skill skill = Skill.TempSkill(key, owner, owner.MyTeam);
            if (skill == null)
            {
                return;
            }
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.NotCount = true;
            if (half)
            {
                S_Rien_9 extended = skill.ExtendedFind("Rien.S_Rien_9", true) as S_Rien_9;
                if (extended != null)
                {
                    extended.Echo = true;
                }
                BattleSystem.DelayInput(DelayedEcho(skill, target));
                return;
            }
            S_Rien_Rare_2 copy = skill.ExtendedFind("Rien.S_Rien_Rare_2", true) as S_Rien_Rare_2;
            if (copy != null)
            {
                copy.Echo = true;
            }
            if (target == null || target.IsDead)
            {
                target = LivingEnemy();
            }
            if (target == null)
            {
                return;
            }
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, target, false, false, true, null));
        }

        private static IEnumerator DelayedEcho(Skill skill, BattleChar target)
        {
            yield return new WaitForSeconds(0.5f);
            if (skill == null || BattleSystem.instance == null)
            {
                yield break;
            }
            if (target == null || target.IsDead)
            {
                target = LivingEnemy();
            }
            if (target == null)
            {
                yield break;
            }
            yield return BattleSystem.instance.ForceAction(skill, target, false, false, true, null);
        }

        private static BattleChar LivingEnemy()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return null;
            }
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy != null && !enemy.IsDead)
                {
                    return enemy;
                }
            }
            return null;
        }

        public static void Refund(BattleChar owner, int amount)
        {
            if (owner == null || owner.MyTeam == null || amount <= 0 || BattleSystem.instance == null)
            {
                return;
            }
            owner.MyTeam.AP += amount;
            if (owner.MyTeam.AP > owner.MyTeam.MAXAP)
            {
                owner.MyTeam.AP = owner.MyTeam.MAXAP;
            }
        }

        public static void ToggleTaunt(BattleEnemy enemy)
        {
            if (enemy == null || enemy.IsDead)
            {
                return;
            }
            if (enemy.istaunt)
            {
                Buff taunt = enemy.BuffScriptReturn("Common_Buff_EnemyTaunt");
                if (taunt != null)
                {
                    taunt.SelfDestroy(false);
                }
                return;
            }
            enemy.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, enemy, false, 0, false, -1, false);
        }

        public static int StunChance(BattleChar target)
        {
            BattleEnemy enemy = target as BattleEnemy;
            if (enemy == null || enemy.SkillQueue == null || enemy.SkillQueue.Count == 0)
            {
                return 90;
            }
            int speed = enemy.SkillQueue[0].CastSpeed;
            if (speed == 1 || speed >= 9)
            {
                return 155;
            }
            return 90;
        }

        public static List<Skill> OwnAttacks(BattleChar owner)
        {
            List<Skill> list = new List<Skill>();
            if (owner == null || owner.MyTeam == null || owner.MyTeam.Skills == null)
            {
                return list;
            }
            foreach (Skill skill in owner.MyTeam.Skills)
            {
                if (IsOwn(skill, owner) && IsAttack(skill))
                {
                    list.Add(skill);
                }
            }
            return list;
        }

        private static void ClearMarks(List<Skill> pile)
        {
            if (pile == null)
            {
                return;
            }
            foreach (Skill skill in pile)
            {
                StripMark(skill);
            }
        }

        private static void StripMark(Skill skill)
        {
            if (skill == null)
            {
                return;
            }
            if (skill.AllExtendeds != null)
            {
                List<Skill_Extended> old = new List<Skill_Extended>();
                foreach (Skill_Extended ext in skill.AllExtendeds)
                {
                    if (ext is SE_Rien_Mark)
                    {
                        old.Add(ext);
                    }
                }
                foreach (Skill_Extended ext in old)
                {
                    SE_Rien_Mark mark = ext as SE_Rien_Mark;
                    if (mark != null)
                    {
                        mark.DropView();
                    }
                    ext.SelfDestroy();
                }
            }
        }

        private static bool HasExtended<T>(Skill skill) where T : Skill_Extended
        {
            if (skill == null || skill.AllExtendeds == null)
            {
                return false;
            }
            foreach (Skill_Extended ext in skill.AllExtendeds)
            {
                if (ext is T)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
