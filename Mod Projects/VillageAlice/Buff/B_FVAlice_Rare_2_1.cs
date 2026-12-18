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

namespace VillageAlice
{
    /// <summary>
    /// 处于梦境……
    /// 除了&user以外，无法使用手中的技能。
    /// </summary>
    public class B_FVAlice_Rare_2_1 : Buff, IP_TurnEnd, IP_Draw
    {
        private static bool HasRare2Lock(Skill skill)
        {
            if (skill == null || skill.AllExtendeds == null)
            {
                return false;
            }
            for (int i = 0; i < skill.AllExtendeds.Count; i++)
            {
                Skill_Extended ex = skill.AllExtendeds[i];
                if (ex is SE_FVAlice_Rare_2_1 && !ex.isDestroy)
                {
                    return true;
                }
            }
            return false;
        }

        private void LockHandSkills()
        {
            if (BattleSystem.instance == null || this.BChar == null || this.BChar.IsLucyNoC)
            {
                return;
            }
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != null && skill.Master == this.BChar && !HasRare2Lock(skill))
                {
                    skill.ExtendedAdd(new SE_FVAlice_Rare_2_1());
                }
            }
        }

        public override void Init()
        {
            base.Init();
            this.NoShowTimeNum_Tooltip = true;
            this.OnePassive = true;
            // Buff 挂载瞬间立即锁定当前手牌中该角色的技能（原 IP_Awake 在挂 Buff 时不会触发）
            this.LockHandSkills();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            // 同步覆盖回合中通过非抽牌（如 AllyTeam.Add）进入手牌的该角色技能
            this.LockHandSkills();
        }

        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            yield return new WaitForFixedUpdate();
            if (!NotDraw && Drawskill != null && Drawskill.Master == this.BChar && !HasRare2Lock(Drawskill))
            {
                Drawskill.ExtendedAdd(new SE_FVAlice_Rare_2_1());
            }
            yield break;
        }

        public void TurnEnd()
        {
            base.SelfDestroy(false);
        }

        public override string DescExtended()
        {
            string userName = this.Usestate_F != null && this.Usestate_F.Info != null ? this.Usestate_F.Info.Name : "";
            return base.DescExtended().Replace("&user", userName);
        }
    }
}
