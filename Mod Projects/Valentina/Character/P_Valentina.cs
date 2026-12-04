using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;

namespace Valentina
{
    /// <summary>
    /// 战斗开始获得预知眼。扣层和转入过热写在预知眼上。
    /// 心-不光彩的自动打出也从这里找牌。
    /// </summary>
    public class P_Valentina : Passive_Char, IP_BattleStart_Ones, IP_DamageTake, IP_SomeOneDead, IP_BuffAddAfter
    {
        public bool Overheated;
        public bool HeartPlayed;
        public bool CrowdControlPlayed;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStart(BattleSystem Ins)
        {
            this.Overheated = false;
            this.HeartPlayed = false;
            this.CrowdControlPlayed = false;
            for (int i = 0; i < 30; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Eye, this.BChar, false, 0, false, -1, false);
            }
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Pain || Dmg <= 0 || (Target != null && Target != this.BChar))
            {
                return;
            }
            ValentinaAudio.PlayHurt();
        }

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (this.CrowdControlPlayed || BuffTaker != this.BChar || addedbuff == null || addedbuff.DestroyBuff || addedbuff.BuffData == null)
            {
                return;
            }
            if (!addedbuff.BuffData.Debuff || addedbuff.BuffData.Hide || addedbuff.BuffData.BuffTag == null
                || addedbuff.BuffData.BuffTag.Key != GDEItemKeys.BuffTag_CrowdControl)
            {
                return;
            }
            this.CrowdControlPlayed = true;
            this.TryPlayHeart();
        }

        /// <summary>
        /// 从手牌、牌库、弃牌库和固定技栏打出心-不光彩。牌不在场上就什么都不做。
        /// </summary>
        public void TryPlayHeart()
        {
            if (this.BChar == null || this.BChar.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            string key = ModItemKeys.Skill_S_Valentina_Rare_2;
            BattleTeam team = this.BChar.MyTeam;
            Skill found = this.TakeSkill(team.Skills, key);
            if (found == null)
            {
                found = this.TakeSkill(team.Skills_Deck, key);
            }
            if (found == null)
            {
                found = this.TakeSkill(team.Skills_UsedDeck, key);
            }
            if (found == null)
            {
                found = this.TakeBasic(key);
            }
            if (found == null)
            {
                return;
            }
            found.FreeUse = true;
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(found, this.BChar, false, false, false, null));
        }

        private Skill TakeSkill(List<Skill> pile, string key)
        {
            if (pile == null)
            {
                return null;
            }
            Skill found = pile.Find(skill => skill != null && skill.Master == this.BChar && skill.MySkill != null && skill.MySkill.KeyID == key);
            if (found != null)
            {
                pile.Remove(found);
            }
            return found;
        }

        private Skill TakeBasic(string key)
        {
            BattleAlly ally = this.BChar as BattleAlly;
            if (ally == null)
            {
                return null;
            }
            if (ally.MyTeam != null && ally.MyTeam.Skills_Basic != null)
            {
                Skill[] slots = ally.MyTeam.Skills_Basic;
                for (int i = 0; i < slots.Length; i++)
                {
                    Skill skill = slots[i];
                    if (skill == null || skill.Master != this.BChar || skill.MySkill == null || skill.MySkill.KeyID != key)
                    {
                        continue;
                    }
                    slots[i] = null;
                    if (ally.BasicSkill == skill)
                    {
                        ally.BasicSkill = null;
                    }
                    if (ally.BattleBasicskillRefill == skill)
                    {
                        ally.BattleBasicskillRefill = null;
                    }
                    return skill;
                }
            }
            if (ally.BasicSkill != null && ally.BasicSkill.Master == this.BChar && ally.BasicSkill.MySkill != null && ally.BasicSkill.MySkill.KeyID == key)
            {
                Skill skill = ally.BasicSkill;
                ally.BasicSkill = null;
                if (ally.BattleBasicskillRefill == skill)
                {
                    ally.BattleBasicskillRefill = null;
                }
                return skill;
            }
            if (ally.MyBasicSkill != null && ally.MyBasicSkill.buttonData != null && ally.MyBasicSkill.buttonData.Master == this.BChar
                && ally.MyBasicSkill.buttonData.MySkill != null && ally.MyBasicSkill.buttonData.MySkill.KeyID == key)
            {
                return ally.MyBasicSkill.buttonData;
            }
            return null;
        }

        public void SomeOneDead(BattleChar DeadChar)
        {
            if (DeadChar == null || DeadChar.Info == null || DeadChar.Info.Ally)
            {
                return;
            }
            Buff prey = DeadChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Prey, false);
            if (prey == null || prey.DestroyBuff)
            {
                return;
            }
            ValentinaAudio.Play(ValentinaAudio.HuntEnd);
        }
    }
}
