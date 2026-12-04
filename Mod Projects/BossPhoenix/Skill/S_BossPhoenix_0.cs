using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BossPhoenix
{
    /// <summary>
    /// 猜谜游戏
    /// 随机打开猜卡或猜图界面。
    /// </summary>
    public class S_BossPhoenix_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Co_Riddle());
        }

        private IEnumerator Co_Riddle()
        {
            B_BossPhoenix_P state = B_BossPhoenix_P.Get(this.BChar);
            if (state == null)
            {
                yield break;
            }

            state.ResetRiddle();
            bool picture = UnityEngine.Random.Range(0, 2) == 1;
            if (picture)
            {
                state.EnsureImaginedPicture();
                PictureRiddleUI.Open(state, this.BChar);
                while (PictureRiddleUI.IsOpen)
                {
                    yield return null;
                }
            }
            else
            {
                state.EnsureImagined();
                RiddleUI.Open(state, this.BChar);
                while (RiddleUI.IsOpen)
                {
                    yield return null;
                }
            }

            bool won = picture
                ? PictureRiddleUI.LastResult == PictureRiddleUI.Result.Won
                : RiddleUI.LastResult == RiddleUI.Result.Won;
            if (won)
            {
                string rewardKey = state.RewardKeyForGuess();
                PhoenixSkillUtil.GiveSkillToOwner(rewardKey);
                yield return BattleText.InstBattleText_Co(this.BChar, PhoenixLoc.RiddleCorrect, true, 0, 0f);
                state.ResetRiddle();
                yield break;
            }

            if (state.LostRiddleCount < PhoenixSkillUtil.MaxRiddleLoss)
            {
                yield return BattleText.InstBattleText_Co(this.BChar, string.Format(PhoenixLoc.Loc("Riddle/RoundLost"), state.LostRiddleCount, PhoenixSkillUtil.MaxRiddleLoss), true, 0, 0f);
                state.ResetRiddle();
                yield break;
            }

            yield break;
        }
    }
}
