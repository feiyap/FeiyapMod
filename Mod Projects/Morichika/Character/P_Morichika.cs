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
    /// 森近霖之助
    /// Passive:
    /// <b>知足不辱的旧货店</b> - 每当使用卷轴时，自身最大体力值永久提升 1 点。
    /// <b>判别物品名字和用途程度的能力</b> - 所有卷轴不再需要鉴定。每个区域开始时，随机从“地图制作卷轴”、“点金术卷轴”和“诅咒解除卷轴”中获得 1 个。
    /// </summary>
    public class P_Morichika : Passive_Char, IP_ScrollUse, IP_StageStart
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void ScrollUse()
        {
            if (BattleSystem.instance != null && this.BChar != null)
            {
                this.BChar.Info.OriginStat.maxhp += 1;
            }
            else if (this.MyChar != null)
            {
                this.MyChar.OriginStat.maxhp += 1;
            }
        }

        public void StageStart()
        {
            bool isLoaded = PlayData.TSavedata != null && PlayData.TSavedata.IsLoaded;
            this.OnStageStart(isLoaded);
        }

        public void OnStageStart(bool isLoaded)
        {
            if (PlayData.TSavedata == null)
            {
                return;
            }

            // 所有卷轴免鉴定（读档或任意地图均保持幂等生效）
            List<string> collection = new List<string>();
            GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out collection);
            foreach (string key in collection)
            {
                if (!PlayData.TSavedata.IdentifyItems.Contains(key))
                {
                    PlayData.TSavedata.IdentifyItems.Add(key);
                }
            }

            // 读档不重复发放卷轴
            if (isLoaded || PlayData.TSavedata.IsLoaded)
            {
                return;
            }

            // 仅在真正进入关卡场景时发放（排除篝火、剧情与教程地图）
            GDEStageData stageData = StageSystem.instance != null ? StageSystem.instance.StageData : null;
            string stageKey = stageData != null && !string.IsNullOrEmpty(stageData.Key)
                ? stageData.Key
                : PlayData.TSavedata.NowStageMapKey;

            if (!IsPlayableStageMap(stageData, stageKey))
            {
                return;
            }

            // 存档级去重：同一周目同一关卡仅发放一次
            string rewardFlag = "Morichika_StageScroll_" + PlayData.TSavedata.StageNum + "_" + stageKey;
            if (PlayData.TSavedata.IdentifyItems.Contains(rewardFlag))
            {
                return;
            }
            PlayData.TSavedata.IdentifyItems.Add(rewardFlag);

            List<string> scrollPool = new List<string>
            {
                GDEItemKeys.Item_Scroll_Scroll_Mapping,
                GDEItemKeys.Item_Scroll_Scroll_Midas,
                GDEItemKeys.Item_Scroll_Scroll_Uncurse
            };
            string chosen = scrollPool[UnityEngine.Random.Range(0, scrollPool.Count)];

            List<ItemBase> list = new List<ItemBase>
            {
                ItemBase.GetItem(chosen, 1)
            };
            InventoryManager.Reward(list);

            if (SaveManager.savemanager != null)
            {
                SaveManager.savemanager.Save();
            }
        }

        private static bool IsPlayableStageMap(GDEStageData stageData, string stageKey)
        {
            if (string.IsNullOrEmpty(stageKey))
            {
                return false;
            }
            if (stageData != null && stageData.StoryMap)
            {
                return false;
            }
            if (stageKey == GDEItemKeys.Stage_Stage_Camp
                || stageKey == GDEItemKeys.Stage_Stage2_Camp
                || stageKey == GDEItemKeys.Stage_Stage3_Camp
                || stageKey == GDEItemKeys.Stage_Stage4_Camp
                || stageKey == GDEItemKeys.Stage_StageDemo_Tutorial
                || stageKey == GDEItemKeys.Stage_Stage_Intro_0
                || stageKey == GDEItemKeys.Stage_Stage_Intro_1
                || stageKey == GDEItemKeys.Stage_Stage_LucyStory1
                || stageKey == GDEItemKeys.Stage_Stage_LucyStory1_2)
            {
                return false;
            }
            if (stageKey.IndexOf("Camp", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }
            return true;
        }
    }
}