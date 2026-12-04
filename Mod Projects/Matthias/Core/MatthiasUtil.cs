using System;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

namespace Matthias
{
    /// <summary>
    /// 剑阶段、手牌生成、技能换形态、层数与加伤的共用方法。
    /// </summary>
    public static class MatthiasUtil
    {
        private static readonly Dictionary<string, string[]> Chains = new Dictionary<string, string[]>();
        private static readonly List<Skill> PendingSync = new List<Skill>();
        private static bool Syncing;
        private static bool SyncScheduled;
        private static bool UiDirty;

        static MatthiasUtil()
        {
            string[] crush = { ModItemKeys.Skill_S_Matthias_0, ModItemKeys.Skill_S_Matthias_0_1, ModItemKeys.Skill_S_Matthias_0_2 };
            string[] kick = { ModItemKeys.Skill_S_Matthias_1, ModItemKeys.Skill_S_Matthias_1_1, ModItemKeys.Skill_S_Matthias_1_2 };
            string[] foul = { ModItemKeys.Skill_S_Matthias_2, ModItemKeys.Skill_S_Matthias_2_1, ModItemKeys.Skill_S_Matthias_2_2 };
            string[] belly = { ModItemKeys.Skill_S_Matthias_3, ModItemKeys.Skill_S_Matthias_3_1, ModItemKeys.Skill_S_Matthias_3_2, ModItemKeys.Skill_S_Matthias_3_3 };
            Register(crush);
            Register(kick);
            Register(foul);
            Register(belly);
        }

        private static void Register(string[] chain)
        {
            foreach (string key in chain)
            {
                Chains[key] = chain;
            }
        }

        /// <summary>
        /// 0 封印之剑，1 一阶段，2 二阶段，3 莱瓦汀。没有剑增益时也视为 0。
        /// </summary>
        public static int Stage(BattleChar owner)
        {
            if (Has(owner, ModItemKeys.Buff_B_Matthias_Laevateinn))
            {
                return 3;
            }
            if (Has(owner, ModItemKeys.Buff_B_Matthias_Stage2))
            {
                return 2;
            }
            if (Has(owner, ModItemKeys.Buff_B_Matthias_Stage1))
            {
                return 1;
            }
            return 0;
        }

        public static bool Has(BattleChar owner, string key)
        {
            if (owner == null || string.IsNullOrEmpty(key))
            {
                return false;
            }
            Buff buff = owner.BuffReturn(key, false);
            return buff != null && !buff.DestroyBuff && buff.StackNum > 0;
        }

        public static int Stacks(BattleChar owner, string key)
        {
            if (owner == null || string.IsNullOrEmpty(key))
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

        public static void ConsumeAll(BattleChar owner, string key)
        {
            if (owner == null || string.IsNullOrEmpty(key))
            {
                return;
            }
            Buff buff = owner.BuffReturn(key, false);
            if (buff != null && !buff.DestroyBuff)
            {
                buff.SelfDestroy(false);
            }
        }

        public static void AddStacks(BattleChar target, BattleChar user, string key, int stacks, int plusTagPer)
        {
            if (target == null || target.IsDead || user == null || stacks <= 0 || string.IsNullOrEmpty(key))
            {
                return;
            }
            for (int i = 0; i < stacks; i++)
            {
                target.BuffAdd(key, user, false, plusTagPer, false, -1, false);
            }
        }

        /// <summary>
        /// 目标每层烧伤和流血按攻击力百分比加伤，自身烧伤另算一段。
        /// </summary>
        public static int WoundDamage(BattleChar user, BattleChar target, float targetRate, float selfRate)
        {
            if (user == null)
            {
                return 0;
            }
            float atk = user.GetStat.atk;
            int wounds = 0;
            if (target != null)
            {
                wounds += Stacks(target, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn);
                wounds += Stacks(target, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Bleed);
            }
            int bonus = (int)(atk * targetRate * wounds);
            if (selfRate > 0f)
            {
                bonus += (int)(atk * selfRate * Stacks(user, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn));
            }
            return bonus;
        }

        public static void ClearSword(BattleChar owner)
        {
            ConsumeAll(owner, ModItemKeys.Buff_B_Matthias_Seal);
            ConsumeAll(owner, ModItemKeys.Buff_B_Matthias_Stage1);
            ConsumeAll(owner, ModItemKeys.Buff_B_Matthias_Stage2);
            ConsumeAll(owner, ModItemKeys.Buff_B_Matthias_Laevateinn);
        }

        /// <summary>
        /// 切到指定剑阶段。grantExecution 为真时额外塞一张处刑牌到手牌。
        /// grantBuff 为假时只清掉旧剑状态，新状态交给技能效果加上。
        /// </summary>
        public static void EnterStage(BattleChar owner, int stage, bool grantExecution, Skill ignore, bool grantBuff)
        {
            if (owner == null)
            {
                return;
            }
            if (stage < 1)
            {
                stage = 1;
            }
            if (stage > 3)
            {
                stage = 3;
            }
            if (Stage(owner) > stage)
            {
                RemoveStaleUnwraps(owner, ignore);
                if (grantExecution)
                {
                    AddCard(owner, ModItemKeys.Skill_S_Matthias_3_3, false, false, 0);
                }
                return;
            }
            ClearSword(owner);
            if (grantBuff)
            {
                string buff = stage == 1 ? ModItemKeys.Buff_B_Matthias_Stage1 : stage == 2 ? ModItemKeys.Buff_B_Matthias_Stage2 : ModItemKeys.Buff_B_Matthias_Laevateinn;
                owner.BuffAdd(buff, owner, false, 0, false, -1, false);
            }
            RemoveStaleUnwraps(owner, ignore);
            if (grantExecution)
            {
                AddCard(owner, ModItemKeys.Skill_S_Matthias_3_3, false, false, 0);
            }
            else
            {
                string unwrap = UnwrapFor(stage);
                if (!string.IsNullOrEmpty(unwrap))
                {
                    GenerateIfMissing(owner, unwrap);
                }
            }
            RefreshForms(owner);
        }

        /// <summary>
        /// 露西拆开一层：只推进阶段，不消耗纹身，也不打出拆包装牌。
        /// 从二阶段拆开时，额外生成一张即刻处刑。
        /// </summary>
        public static void UnwrapOnce(BattleChar owner)
        {
            int stage = Stage(owner);
            if (stage >= 3)
            {
                return;
            }
            EnterStage(owner, stage + 1, stage == 2, null, true);
        }

        public static string UnwrapFor(int stage)
        {
            if (stage <= 0)
            {
                return ModItemKeys.Skill_S_Matthias_Unwrap1;
            }
            if (stage == 1)
            {
                return ModItemKeys.Skill_S_Matthias_Unwrap2;
            }
            if (stage == 2)
            {
                return ModItemKeys.Skill_S_Matthias_Unwrap3;
            }
            return null;
        }

        public static bool IsUnwrap(string key)
        {
            return key == ModItemKeys.Skill_S_Matthias_Unwrap1
                || key == ModItemKeys.Skill_S_Matthias_Unwrap2
                || key == ModItemKeys.Skill_S_Matthias_Unwrap3;
        }

        public static bool HandHas(BattleChar owner, string key)
        {
            if (owner == null || owner.MyTeam == null || owner.MyTeam.Skills == null)
            {
                return false;
            }
            return owner.MyTeam.Skills.Exists(skill => SameCard(skill, owner, key));
        }

        public static void GenerateIfMissing(BattleChar owner, string key)
        {
            if (owner == null || string.IsNullOrEmpty(key) || HandHas(owner, key))
            {
                return;
            }
            AddCard(owner, key, true, true, 1);
        }

        public static void AddCard(BattleChar owner, string key, bool swift, bool except, int autoDelete)
        {
            if (owner == null || owner.MyTeam == null || string.IsNullOrEmpty(key))
            {
                return;
            }
            Skill skill = Skill.TempSkill(key, owner, owner.MyTeam);
            if (skill == null)
            {
                return;
            }
            if (swift)
            {
                skill.NotCount = true;
            }
            if (except)
            {
                skill.isExcept = true;
            }
            if (autoDelete > 0)
            {
                skill.AutoDelete = autoDelete;
            }
            owner.MyTeam.Add(skill, true);
        }

        public static void RemoveStaleUnwraps(BattleChar owner, Skill ignore)
        {
            if (owner == null || owner.MyTeam == null)
            {
                return;
            }
            string keep = UnwrapFor(Stage(owner));
            Strip(owner.MyTeam.Skills, owner, keep, ignore);
            Strip(owner.MyTeam.Skills_Deck, owner, keep, ignore);
            Strip(owner.MyTeam.Skills_UsedDeck, owner, keep, ignore);
        }

        public static void CastFoul(BattleChar owner, BattleChar target)
        {
            if (owner == null || owner.MyTeam == null || target == null || target.IsDead || BattleSystem.instance == null)
            {
                return;
            }
            int stage = Stage(owner);
            string key = stage <= 0 ? ModItemKeys.Skill_S_Matthias_2 : stage == 1 ? ModItemKeys.Skill_S_Matthias_2_1 : ModItemKeys.Skill_S_Matthias_2_2;
            Skill skill = Skill.TempSkill(key, owner, owner.MyTeam);
            if (skill == null)
            {
                return;
            }
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.NotCount = true;
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, target, false, false, false, null));
        }

        public static BattleChar HighestOtherAlly(BattleChar owner)
        {
            if (owner == null || owner.MyTeam == null || owner.MyTeam.AliveChars == null)
            {
                return null;
            }
            BattleChar best = null;
            int hp = int.MinValue;
            foreach (BattleChar ally in owner.MyTeam.AliveChars)
            {
                if (ally == null || ally == owner || ally.IsDead)
                {
                    continue;
                }
                if (ally.HP > hp)
                {
                    hp = ally.HP;
                    best = ally;
                }
            }
            return best;
        }

        public static void BurnRoom(BattleChar user, int stacks, int plusTagPer)
        {
            if (user == null)
            {
                return;
            }
            AddStacks(user, user, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, stacks, plusTagPer);
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return;
            }
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }
                AddStacks(enemy, user, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, stacks, plusTagPer);
            }
        }

        /// <summary>
        /// 固定技的扩展列表正在被战斗系统遍历，换形态推迟到这一帧结束之后。
        /// </summary>
        public static void RequestSync(Skill skill)
        {
            if (!NeedsUpgrade(skill) || BattleSystem.instance == null)
            {
                return;
            }
            if (!PendingSync.Contains(skill))
            {
                PendingSync.Add(skill);
            }
            if (SyncScheduled)
            {
                return;
            }
            SyncScheduled = true;
            BattleSystem.instance.StartCoroutine(ApplyPending());
        }

        private static IEnumerator ApplyPending()
        {
            yield return null;
            SyncScheduled = false;
            List<Skill> batch = new List<Skill>(PendingSync);
            PendingSync.Clear();
            for (int i = 0; i < batch.Count; i++)
            {
                SyncForm(batch[i]);
            }
        }

        public static void SyncForm(Skill skill)
        {
            if (BattleSystem.instance == null || Syncing || skill == null)
            {
                return;
            }
            Syncing = true;
            try
            {
                TryUpgrade(skill);
            }
            finally
            {
                Syncing = false;
            }
            FlushUI();
        }

        public static void RefreshForms(BattleChar owner)
        {
            if (owner == null || owner.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            if (Syncing)
            {
                UpgradeOwned(owner);
                return;
            }
            Syncing = true;
            try
            {
                UpgradeOwned(owner);
            }
            finally
            {
                Syncing = false;
            }
            FlushUI();
        }

        private static void UpgradeOwned(BattleChar owner)
        {
            BattleAlly ally = owner as BattleAlly;
            if (ally != null && ally.MyBasicSkill != null)
            {
                TryUpgrade(ally.MyBasicSkill.buttonData);
            }
            UpgradePile(owner.MyTeam.Skills, owner);
            UpgradePile(owner.MyTeam.Skills_Deck, owner);
            UpgradePile(owner.MyTeam.Skills_UsedDeck, owner);
        }

        private static void UpgradePile(List<Skill> pile, BattleChar owner)
        {
            if (pile == null)
            {
                return;
            }
            List<Skill> snapshot = new List<Skill>(pile);
            foreach (Skill skill in snapshot)
            {
                if (skill != null && skill.Master == owner)
                {
                    TryUpgrade(skill);
                }
            }
        }

        private static bool NeedsUpgrade(Skill skill)
        {
            string want;
            return WantedKey(skill, out want);
        }

        private static bool WantedKey(Skill skill, out string want)
        {
            want = null;
            if (skill == null || skill.MySkill == null || skill.Master == null)
            {
                return false;
            }
            string key = skill.MySkill.KeyID;
            string[] chain;
            if (!Chains.TryGetValue(key, out chain))
            {
                return false;
            }
            int stage = Stage(skill.Master);
            int index = stage >= chain.Length ? chain.Length - 1 : stage;
            want = chain[index];
            return want != key;
        }

        private static void TryUpgrade(Skill skill)
        {
            string want;
            if (WantedKey(skill, out want))
            {
                ChangeTo(skill, want);
            }
        }

        private static void ChangeTo(Skill skill, string targetKey)
        {
            BattleChar owner = skill.Master;
            BattleAlly ally = owner as BattleAlly;
            if (ally != null && ally.MyBasicSkill != null && ally.MyBasicSkill.buttonData == skill)
            {
                Skill next = Skill.TempSkill(targetKey, owner, owner.MyTeam);
                if (next != null)
                {
                    ally.MyBasicSkill.SkillInput(next);
                    BindBasic(ally, next);
                    UiDirty = true;
                }
                return;
            }

            List<Skill_Extended> old = new List<Skill_Extended>();
            if (skill.AllExtendeds != null)
            {
                foreach (Skill_Extended ext in skill.AllExtendeds)
                {
                    if (ext != null && ext.GetType().Namespace == "Matthias")
                    {
                        old.Add(ext);
                    }
                }
            }
            foreach (Skill_Extended ext in old)
            {
                ext.SelfDestroy();
            }

            Type type = typeof(MatthiasUtil).Assembly.GetType("Matthias." + targetKey);
            Skill_Extended created = type == null ? null : Activator.CreateInstance(type) as Skill_Extended;
            GDESkillData data = new GDESkillData(targetKey);
            data.KeyID = targetKey;
            data.AutoDelete = skill.AutoDelete;
            data.Except = skill.isExcept;
            skill.Init(data, owner, owner.MyTeam);
            if (skill.MySkill != null)
            {
                if (data.Effect_Target != null)
                {
                    skill.MySkill.Effect_Target = data.Effect_Target;
                }
                if (data.Effect_Self != null)
                {
                    skill.MySkill.Effect_Self = data.Effect_Self;
                }
            }
            if (created != null)
            {
                skill.ExtendedAdd(created);
            }
            skill.Image_Skill = data.Image_0_Path;
            skill.Image_Button = data.Image_1_Path;
            skill.Image_Basic = data.Image_2_Path;
            UiDirty = true;
        }

        /// <summary>
        /// 开局时固定技会被复制进 Skills_Basic，战斗系统每帧遍历的是这份副本。
        /// 按钮换成新技能后，副本也要指向同一个，否则下一帧会在遍历中改扩展列表。
        /// </summary>
        private static void BindBasic(BattleAlly ally, Skill next)
        {
            if (ally == null || next == null)
            {
                return;
            }
            ally.BasicSkill = next;
            ally.BattleBasicskillRefill = next;
            if (ally.MyTeam == null || ally.MyTeam.Skills_Basic == null)
            {
                return;
            }
            Skill[] slots = ally.MyTeam.Skills_Basic;
            for (int i = 0; i < slots.Length; i++)
            {
                Skill slot = slots[i];
                if (slot != null && slot.Master == ally)
                {
                    slots[i] = next;
                    return;
                }
            }
        }

        private static void FlushUI()
        {
            if (!UiDirty || BattleSystem.instance == null || BattleSystem.instance.ActWindow == null || BattleSystem.instance.ActWindow.Window == null)
            {
                UiDirty = false;
                return;
            }
            UiDirty = false;
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
        }

        private static void Strip(List<Skill> pile, BattleChar owner, string keep, Skill ignore)
        {
            if (pile == null)
            {
                return;
            }
            List<Skill> doomed = new List<Skill>();
            foreach (Skill skill in pile)
            {
                if (skill == null || skill == ignore || skill.Master != owner || skill.MySkill == null)
                {
                    continue;
                }
                string key = skill.MySkill.KeyID;
                if (!IsUnwrap(key) || key == keep)
                {
                    continue;
                }
                doomed.Add(skill);
            }
            foreach (Skill skill in doomed)
            {
                pile.Remove(skill);
            }
        }

        private static bool SameCard(Skill skill, BattleChar owner, string key)
        {
            return skill != null && skill.Master == owner && skill.MySkill != null && skill.MySkill.KeyID == key;
        }
    }
}
