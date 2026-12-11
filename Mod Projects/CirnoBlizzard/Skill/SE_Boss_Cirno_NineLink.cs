using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;

namespace CirnoBlizzard
{
    /// <summary>
    /// 九连环（由“冰花恋曲”附加到手牌第 9 个技能）
    /// 每次推进倒计时爆炸，对技能持有者造成 12 痛苦伤害并向上移动 1 个技能位置。
    /// 移动到露西技能时不造成伤害；弃置不作处理；打出时按迅速/非迅速对应倒计时处理。
    /// 按下回合结束按钮时，立即结算剩余所有的“九连环”效果和伤害。
    /// </summary>
    public class SE_Boss_Cirno_NineLink : Skill_Extended, IP_SkillUse_Team, IP_WaitButton, IP_TurnEndButtonEnemy
    {
        private bool _resolved;
        private int _lastHandIndex = -1;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.RefreshHandIndex();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (!_resolved)
            {
                this.RefreshHandIndex();
            }
        }

        private void RefreshHandIndex()
        {
            if (BattleSystem.instance == null || this.MySkill == null)
            {
                return;
            }
            int idx = BattleSystem.instance.AllyTeam.Skills.IndexOf(this.MySkill);
            if (idx >= 0)
            {
                _lastHandIndex = idx;
            }
        }

        /// <summary>
        /// 自身被打出时的处理：非迅速推进倒计时则爆炸并向上移动；迅速不推进倒计时则直接随牌消失。
        /// </summary>
        public override void SkillUseHand(BattleChar Target)
        {
            base.SkillUseHand(Target);
            if (_resolved)
            {
                return;
            }

            if (this.MySkill != null && !this.MySkill.NotCount && !this.MySkill.IsNowCasting)
            {
                int currentIdx = BattleSystem.instance.AllyTeam.Skills.IndexOf(this.MySkill);
                int idx = currentIdx >= 0 ? currentIdx : _lastHandIndex;
                this.ExplodeAndMoveFrom(this.MySkill, idx, true);
            }
            else
            {
                _resolved = true;
                this.SelfDestroy();
            }
        }

        /// <summary>
        /// 队伍打出其他非迅速技能（含手牌和固定技能）推进倒计时时触发。
        /// </summary>
        public void SkillUseTeam(Skill skill)
        {
            if (_resolved || skill == null || skill == this.MySkill)
            {
                return;
            }
            if (skill.NotCount || skill.IsNowCasting)
            {
                return;
            }

            this.TriggerStep();
        }

        /// <summary>
        /// 点击等待按钮推进倒计时时触发。
        /// </summary>
        public void UseWaitButton()
        {
            if (_resolved)
            {
                return;
            }
            this.TriggerStep();
        }

        /// <summary>
        /// 按下回合结束按钮时，立即结算从当前位置向上所有剩余手牌位置的九连环爆炸。
        /// </summary>
        public void TurnEndButtonEnemy()
        {
            if (_resolved || BattleSystem.instance == null || this.MySkill == null)
            {
                return;
            }

            List<Skill> hand = BattleSystem.instance.AllyTeam.Skills;
            int idx = hand.IndexOf(this.MySkill);
            if (idx < 0)
            {
                _resolved = true;
                this.SelfDestroy();
                return;
            }

            _resolved = true;
            List<BattleChar> targets = new List<BattleChar>();
            for (int i = idx; i >= 0; i--)
            {
                Skill s = hand[i];
                if (s != null && s.Master != null && !s.Master.IsLucy && !s.Master.IsDead)
                {
                    targets.Add(s.Master);
                }
            }

            this.SelfDestroy();
            if (targets.Count > 0)
            {
                BattleSystem.DelayInput(this.ExplodeBatchCo(targets));
            }
        }

        private void TriggerStep()
        {
            if (BattleSystem.instance == null || this.MySkill == null)
            {
                return;
            }
            int idx = BattleSystem.instance.AllyTeam.Skills.IndexOf(this.MySkill);
            if (idx < 0)
            {
                // 已被弃置或离开手牌，不作处理
                _resolved = true;
                this.SelfDestroy();
                return;
            }

            this.ExplodeAndMoveFrom(this.MySkill, idx, false);
        }

        private void ExplodeAndMoveFrom(Skill currentSkill, int currentIdx, bool selfUsed)
        {
            _resolved = true;

            BattleChar victim = (currentSkill != null && currentSkill.Master != null && !currentSkill.Master.IsLucy && !currentSkill.Master.IsDead)
                ? currentSkill.Master
                : null;

            // 计算上一格目标技能引用（避免后续手牌变动导致索引漂移）
            Skill nextSkill = null;
            List<Skill> hand = BattleSystem.instance.AllyTeam.Skills;
            int nextIdx = currentIdx - 1;
            if (nextIdx >= 0 && nextIdx < hand.Count)
            {
                nextSkill = hand[nextIdx];
                if (nextSkill == currentSkill && nextIdx - 1 >= 0)
                {
                    nextSkill = hand[nextIdx - 1];
                }
            }

            this.SelfDestroy();
            BattleSystem.DelayInput(this.ExplodeAndAttachNextCo(victim, nextSkill));
        }

        private IEnumerator ExplodeAndAttachNextCo(BattleChar victim, Skill nextSkill)
        {
            if (victim != null && !victim.IsDead)
            {
                BattleChar attacker = BattleEvent_CirnoBlizzard.Boss ?? victim;
                AddressableLoadManager.Instantiate(
                    new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Ilya_SnowFlakeEffect).Gameobject_Path,
                    AddressableLoadManager.ManageType.Character
                ).transform.position = victim.GetTopPos();
                victim.Damage(attacker, 12, false, true, false, 0, false, false, false);
            }

            // 延迟至下一拍挂载到上一张手牌，防止在同一回合动作循环内连锁引爆
            yield return null;

            if (nextSkill != null && BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Contains(nextSkill))
            {
                AttachToSkill(nextSkill);
            }
        }

        private IEnumerator ExplodeBatchCo(List<BattleChar> targets)
        {
            BattleChar attacker = BattleEvent_CirnoBlizzard.Boss;
            foreach (BattleChar victim in targets)
            {
                if (victim != null && !victim.IsDead)
                {
                    AddressableLoadManager.Instantiate(
                        new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Ilya_SnowFlakeEffect).Gameobject_Path,
                        AddressableLoadManager.ManageType.Character
                    ).transform.position = victim.GetTopPos();
                    victim.Damage(attacker ?? victim, 12, false, true, false, 0, false, false, false);
                    yield return new WaitForSeconds(0.08f);
                }
            }
        }

        /// <summary>
        /// 给指定手牌附加一个九连环扩展。
        /// </summary>
        public static void AttachToSkill(Skill targetSkill)
        {
            if (targetSkill == null)
            {
                return;
            }
            if (targetSkill.ExtendedFind_DataName("SE_Boss_Cirno_NineLink") == null)
            {
                Skill_Extended ext = Skill_Extended.DataToExtended("SE_Boss_Cirno_NineLink");
                if (ext != null)
                {
                    targetSkill.ExtendedAdd(ext);
                }
            }
        }
    }
}
