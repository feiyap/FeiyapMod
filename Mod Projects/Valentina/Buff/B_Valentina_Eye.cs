using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 预知眼：回合开始加层，打出技能扣层，受击掉层，归零后转入过热。
    /// </summary>
    public class B_Valentina_Eye : Buff, IP_PlayerTurn, IP_SkillUse_User, IP_Hit
    {
        public bool ForesightUsed;

        public void Turn()
        {
            this.ForesightUsed = false;
            for (int i = 0; i < 5; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Eye, this.BChar, false, 0, false, -1, false);
            }
        }

        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (SkillD == null || SkillD.Master != this.BChar || this.StackNum <= 0 || this.DestroyBuff)
            {
                return;
            }
            if (SkillD.PlusHit || SkillD.FreeUse || SkillD.BasicSkill)
            {
                return;
            }
            if (SkillD.MySkill != null && SkillD.MySkill.KeyID != null && SkillD.MySkill.KeyID.StartsWith("S_Valentina_Plus"))
            {
                return;
            }
            this.Consume(1);
            this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Future, this.BChar, false, 0, false, -1, false);
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP == null || SP.SkillData == null || Dmg <= 0 || SP.SkillData.Master == this.BChar)
            {
                return;
            }
            if (this.DestroyBuff || this.StackNum <= 0)
            {
                return;
            }
            if (!this.DestroyBuff && this.StackNum > 0)
            {
                this.Consume(3);
            }
        }

        /// <summary>
        /// 这次攻击原本会命中时，消耗 5 层并闪避它，装填加速弹，再对攻击者触发解鹿。
        /// </summary>
        public bool TryDodgeThisAttack(SkillParticle SP)
        {
            if (this.ForesightUsed || this.DestroyBuff || this.StackNum < 5)
            {
                return false;
            }
            if (SP == null || SP.SkillData == null || !SP.SkillData.IsDamage || SP.SkillData.Master == this.BChar)
            {
                return false;
            }
            if (ValentinaDodgePatch.FromAlly(this.BChar, SP))
            {
                return false;
            }
            if (SP.SkillData.MySkill != null && SP.SkillData.MySkill.NODOD)
            {
                return false;
            }
            this.ForesightUsed = true;
            BattleChar attacker = SP.SkillData.Master;
            this.Consume(5);
            this.Reload();
            this.CastDeer(attacker);
            ValentinaAudio.Play(ValentinaAudio.Dodge);
            return true;
        }

        private void Reload()
        {
            if (this.BChar == null)
            {
                return;
            }
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            int current = bullet != null && !bullet.DestroyBuff ? bullet.StackNum : 0;
            for (int i = current; i < 5; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Bullet, this.BChar, false, 0, false, -1, false);
            }
            if (current < 5)
            {
                ValentinaAudio.Play(ValentinaAudio.Reload);
            }
        }

        private void CastDeer(BattleChar attacker)
        {
            if (attacker == null || attacker.IsDead || attacker == this.BChar || attacker.Info == null || attacker.Info.Ally)
            {
                return;
            }
            if (this.BChar == null || this.BChar.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_Valentina_4, this.BChar, this.BChar.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.NotCount = true;
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, attacker, false, false, false, null));
        }

        private void Consume(int stacks)
        {
            int spend = Mathf.Min(this.StackNum, stacks);
            for (int i = 0; i < spend; i++)
            {
                if (this.DestroyBuff || this.StackNum <= 0)
                {
                    break;
                }
                bool last = this.StackNum <= 1;
                this.SelfStackDestroy();
                if (last)
                {
                    this.EnterOverheat();
                    return;
                }
            }
        }

        private void EnterOverheat()
        {
            P_Valentina passive = this.BChar.Info != null ? this.BChar.Info.Passive as P_Valentina : null;
            if (passive != null && passive.Overheated)
            {
                return;
            }
            if (passive != null)
            {
                passive.Overheated = true;
            }
            ValentinaAudio.Play(ValentinaAudio.Overheat);
            if (this.BChar.Buffs != null)
            {
                List<Buff> remove = new List<Buff>();
                foreach (Buff buff in this.BChar.Buffs)
                {
                    if (buff == null || buff.DestroyBuff || buff.BuffData == null || buff == this)
                    {
                        continue;
                    }
                    if (buff.BuffData.Debuff && !buff.BuffData.Cantdisable && !buff.BuffData.Hide
                        && buff.BuffData.BuffTag != null
                        && buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
                    {
                        remove.Add(buff);
                    }
                }
                foreach (Buff buff in remove)
                {
                    buff.SelfDestroy(false);
                }
            }
            Buff old = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Heat, false);
            if (old != null)
            {
                old.SelfDestroy(false);
            }
            B_Valentina_Heat heat = this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Heat, this.BChar, false, 0, false, -1, false) as B_Valentina_Heat;
            if (heat != null)
            {
                heat.Meter = 0;
            }
            if (passive == null || passive.HeartPlayed || this.BChar.MyTeam == null || BattleSystem.instance == null)
            {
                return;
            }
            passive.HeartPlayed = true;
            string key = ModItemKeys.Skill_S_Valentina_Rare_2;
            Skill found = this.TakeSkill(this.BChar.MyTeam.Skills, key);
            if (found == null)
            {
                found = this.TakeSkill(this.BChar.MyTeam.Skills_Deck, key);
            }
            if (found == null)
            {
                found = this.TakeSkill(this.BChar.MyTeam.Skills_UsedDeck, key);
            }
            if (found == null)
            {
                return;
            }
            found.FreeUse = true;
            found.APChange = -1;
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
    }
}
