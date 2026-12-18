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
    /// 梦境
    /// 在[梦境]中释放未被【童话】的技能将返回[现实]。
    /// </summary>
    public class B_FVAlice_P_1 : Buff, IP_SkillUse_User_After
    {
        public void SkillUseAfter(Skill SkillD)
        {
            if (SkillD == null || SkillD.PlusHit || SkillD.FreeUse)
            {
                return;
            }

            if (SkillD.Master == this.BChar && SkillD.ExtendedFind_DataName("SkillExtended_Fairytale") == null)
            {
                this.SelfDestroy();

                // 方案 1A：队友离开梦境时不挂 [现实](B_FVAlice_P)，仅爱丽丝自己返回 [现实]
                if (this.BChar != null && this.BChar.Info != null && this.BChar.Info.KeyData == "VillageAlice")
                {
                    this.BChar.BuffAdd("B_FVAlice_P", this.BChar);
                }

                if (BattleSystem.instance != null)
                {
                    foreach (IP_ChangeReality ip in BattleSystem.instance.IReturn<IP_ChangeReality>())
                    {
                        if (ip != null)
                        {
                            ip.ChangeReality(false);
                        }
                    }
                }
            }
        }
    }
}
