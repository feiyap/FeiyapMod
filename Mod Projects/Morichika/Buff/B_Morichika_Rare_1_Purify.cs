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

namespace Morichika
{
    /// <summary>
    /// 卷轴净化（净化卷轴赋予）
    /// 1回合：减益抵抗率 +300%。
    /// </summary>
    public class B_Morichika_Rare_1_Purify : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.RES_CC = 300f;
            this.PlusStat.RES_DEBUFF = 300f;
            this.PlusStat.RES_DOT = 300f;
        }
    }
}
