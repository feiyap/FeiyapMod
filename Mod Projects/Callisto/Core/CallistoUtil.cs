using GameDataEditor;
using UnityEngine;

namespace Callisto
{
    /// <summary>
    /// 活体材料和痛苦减益的共用方法。
    /// </summary>
    public static class CallistoUtil
    {
        public const string BleedKey = "B_FeiyapLib_Bleed";

        /// <summary>
        /// 攻击技能正在结算。作品名据此给流血加层。
        /// </summary>
        public static bool AttackApplying;

        static int grantDepth;

        /// <summary>
        /// 日炎把伤害丢进延迟输入，BuffAdd 返回后才打出。这段时间里，延迟来的痛苦不再叠素材。
        /// </summary>
        static float blockEchoUntil;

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

        public static bool Has(BattleChar owner, string key)
        {
            return Stacks(owner, key) > 0;
        }

        public static bool HasBleed(BattleChar owner)
        {
            return Has(owner, BleedKey);
        }

        public static bool IsPainDebuff(Buff buff)
        {
            if (buff == null || buff.DestroyBuff || buff.BuffData == null || !buff.BuffData.Debuff)
            {
                return false;
            }
            if (buff.BuffData.BuffTag == null)
            {
                return false;
            }
            return buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT;
        }

        public static int PainStacks(BattleChar owner)
        {
            if (owner == null || owner.Buffs == null)
            {
                return 0;
            }
            int sum = 0;
            foreach (Buff buff in owner.Buffs)
            {
                if (IsPainDebuff(buff))
                {
                    sum += buff.StackNum;
                }
            }
            return sum;
        }

        public static int RegPercent(BattleChar owner, float rate)
        {
            if (owner == null)
            {
                return 0;
            }
            return Mathf.Max(0, (int)(owner.GetStat.reg * rate));
        }

        /// <summary>
        /// 加活体材料。深度大于 0 时直接返回，避免日炎在加层过程里再叠一层。
        /// 日炎的伤害晚 0.1 秒才落地，所以同时把回声屏蔽留到这段延迟结束。
        /// </summary>
        public static void GainMaterial(BattleChar owner, int count)
        {
            if (owner == null || owner.IsDead || count <= 0)
            {
                return;
            }
            if (grantDepth > 0)
            {
                return;
            }
            grantDepth++;
            blockEchoUntil = Mathf.Max(blockEchoUntil, Time.realtimeSinceStartup + 0.5f);
            try
            {
                for (int i = 0; i < count; i++)
                {
                    owner.BuffAdd(ModItemKeys.Buff_B_Callisto_Material, owner, false, 0, false, -1, false);
                }
            }
            finally
            {
                grantDepth--;
            }
        }

        public static void ConsumeMaterial(BattleChar owner, int count)
        {
            if (owner == null || count <= 0)
            {
                return;
            }
            Buff buff = owner.BuffReturn(ModItemKeys.Buff_B_Callisto_Material, false);
            if (buff == null || buff.DestroyBuff)
            {
                return;
            }
            for (int i = 0; i < count && buff != null && !buff.DestroyBuff && buff.StackNum > 0; i++)
            {
                buff.SelfStackDestroy();
            }
        }

        public static int ConsumeAllMaterial(BattleChar owner)
        {
            int count = Stacks(owner, ModItemKeys.Buff_B_Callisto_Material);
            ConsumeMaterial(owner, count);
            return count;
        }

        /// <summary>
        /// 敌人受到的痛苦伤害。回合跳伤带 NOEFFECT，不叠素材。
        /// 加层引发的日炎用假人当攻击者，并且晚于加层落地，这段回声不再叠素材。
        /// </summary>
        public static void OnEnemyPain(BattleChar owner, BattleChar damageUser, int damage, bool pain, bool noEffect)
        {
            if (!pain || noEffect || damage <= 0 || owner == null || owner.IsDead)
            {
                return;
            }
            if (grantDepth > 0)
            {
                return;
            }
            if (IsDummy(damageUser) && Time.realtimeSinceStartup < blockEchoUntil)
            {
                return;
            }
            GainMaterial(owner, 1);
        }

        public static void AddBleed(BattleChar target, BattleChar user, int stacks)
        {
            if (target == null || target.IsDead || user == null || stacks <= 0)
            {
                return;
            }
            for (int i = 0; i < stacks; i++)
            {
                target.BuffAdd(BleedKey, user, false, 20, false, -1, false);
            }
        }

        public static void HealFlat(BattleChar target, BattleChar user, int amount, bool overheal)
        {
            if (target == null || target.IsDead || user == null || amount <= 0)
            {
                return;
            }
            target.Heal(user, (float)amount, false, overheal, null);
        }

        public static void ForEachAlly(System.Action<BattleChar> action)
        {
            if (action == null || BattleSystem.instance == null || BattleSystem.instance.AllyList == null)
            {
                return;
            }
            foreach (BattleAlly ally in BattleSystem.instance.AllyList)
            {
                if (ally != null && !ally.IsDead)
                {
                    action(ally);
                }
            }
        }

        public static void ForEachEnemy(System.Action<BattleChar> action)
        {
            if (action == null || BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return;
            }
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy != null && !enemy.IsDead)
                {
                    action(enemy);
                }
            }
        }

        public static void Stamp(BattleChar target, BattleChar user, string key)
        {
            if (target == null || target.IsDead || user == null || string.IsNullOrEmpty(key))
            {
                return;
            }
            if (target.BuffFind(key))
            {
                return;
            }
            target.BuffAdd(key, user, false, 0, false, -1, false);
        }

        static bool IsDummy(BattleChar damageUser)
        {
            if (damageUser == null)
            {
                return true;
            }
            if (damageUser.Dummy)
            {
                return true;
            }
            return BattleSystem.instance != null && damageUser == BattleSystem.instance.DummyChar;
        }
    }
}
