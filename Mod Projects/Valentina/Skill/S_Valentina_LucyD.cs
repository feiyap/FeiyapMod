using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 老伯威士忌：抽 2。瓦伦希娜存活时获得呼吸法并装填。
    /// </summary>
    public class S_Valentina_LucyD : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(2);
            foreach (BattleChar ally in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (ally == null || ally.Info == null || ally.Info.KeyData != ModItemKeys.Character_Valentina)
                {
                    continue;
                }
                for (int i = 0; i < 2; i++)
                {
                    ally.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, ally, false, 0, false, -1, false);
                }
                Buff bullet = ally.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
                int current = bullet != null && !bullet.DestroyBuff ? bullet.StackNum : 0;
                for (int i = current; i < 5; i++)
                {
                    ally.BuffAdd(ModItemKeys.Buff_B_Valentina_Bullet, ally, false, 0, false, -1, false);
                }
                if (current < 5)
                {
                    ValentinaAudio.Play(ValentinaAudio.Reload);
                }
                break;
            }
        }
    }
}
