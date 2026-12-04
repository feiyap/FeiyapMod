using System.Collections.Generic;

namespace WisdomTrial
{
    /// <summary>
    /// 猪只使用幻影冲撞。队列从先到后的行动倒计时固定为 3、2、1。
    /// </summary>
    public class WisdomTrial_Pig : AI
    {
        private static readonly Dictionary<BattleChar, int> countdowns = new Dictionary<BattleChar, int>();

        public static void ClearCountdowns()
        {
            countdowns.Clear();
        }

        public override Skill SkillSelect(int ActionCount)
        {
            if (this.BChar != null && this.BChar.Skills != null && this.BChar.Skills.Count > 0)
            {
                return this.BChar.Skills[0];
            }

            return base.SkillSelect(ActionCount);
        }

        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            return this.Countdown();
        }

        /// <summary>
        /// 第一次决定时按场上顺序记下倒计时，之后不再因死亡换位。
        /// </summary>
        private int Countdown()
        {
            if (this.BChar != null && countdowns.ContainsKey(this.BChar))
            {
                return countdowns[this.BChar];
            }

            AssignCountdowns();
            if (this.BChar != null && countdowns.ContainsKey(this.BChar))
            {
                return countdowns[this.BChar];
            }

            return 2;
        }

        private static void AssignCountdowns()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return;
            }

            int[] values = { 3, 2, 1 };
            int pigIndex = 0;
            for (int i = 0; i < BattleSystem.instance.EnemyList.Count; i++)
            {
                BattleEnemy enemy = BattleSystem.instance.EnemyList[i];
                if (enemy == null || enemy.Info == null || enemy.Info.KeyData != ModItemKeys.Enemy_WisdomTrial_Pig)
                {
                    continue;
                }

                if (!countdowns.ContainsKey(enemy))
                {
                    int speed = pigIndex < values.Length ? values[pigIndex] : 1;
                    countdowns[enemy] = speed;
                }

                pigIndex++;
            }
        }

        public override List<BattleChar> TargetSelect(Skill SelectedSkill)
        {
            return base.TargetSelect(SelectedSkill);
        }
    }
}
