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
    /// 童话
    /// 释放后，进入[梦境]。
    /// </summary>
    public class SkillExtended_Fairytale : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (BattleSystem.instance == null || this.BChar == null)
            {
                return;
            }

            // 「梦境留言」施放当回合无法进入梦境
            if (!DreamLandHelper.BlockDreamThisTurn)
            {
                this.BChar.BuffReturn("B_FVAlice_P", false)?.SelfDestroy();
                this.BChar.BuffAdd("B_FVAlice_P_1", this.BChar);

                foreach (IP_ChangeReality ip in BattleSystem.instance.IReturn<IP_ChangeReality>())
                {
                    if (ip != null)
                    {
                        ip.ChangeReality(true);
                    }
                }
            }
        }
    }
}
