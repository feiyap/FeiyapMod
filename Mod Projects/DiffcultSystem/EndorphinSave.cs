using System;
using System.Collections.Generic;
using Debug = UnityEngine.Debug;
using UnityEngine.UI;
using UnityEngine.Events;

namespace DiffcultSystem
{
    public class EndorphinSave : CustomValue
    {
        //实例化
        public static EndorphinSave Instance
        {
            get
            {
                EndorphinSave endorphinSave = PlayData.TSavedata.GetCustomValue<EndorphinSave>();
                if (endorphinSave == null)
                {
                    endorphinSave = new EndorphinSave();
                    PlayData.TSavedata.AddCustomValue(endorphinSave);
                }
                return endorphinSave;
            }
        }
        
        // 清理旧存档可能残留的 Endorphin 遗物与额外槽位
        public static void CleanupLegacyEndorphinRelic()
        {
            if (PlayData.TSavedata?.Passive_Itembase == null)
            {
                return;
            }

            bool removed = false;
            for (int i = PlayData.TSavedata.Passive_Itembase.Count - 1; i >= 0; i--)
            {
                ItemBase item = PlayData.TSavedata.Passive_Itembase[i];
                if (item != null && item.itemkey == "Endorphin")
                {
                    PlayData.TSavedata.Passive_Itembase.RemoveAt(i);
                    removed = true;
                }
            }

            if (EndorphinSave.Instance._PassiveSlotAdd)
            {
                if (PlayData.TSavedata.ArkPassivePlus > 0)
                {
                    PlayData.TSavedata.ArkPassivePlus--;
                }

                EndorphinSave.Instance._PassiveSlotAdd = false;
                removed = true;
            }

            if (removed && PartyInventory.Ins != null)
            {
                PartyInventory.Ins.UpdateInvenUI();
            }
        }

        //处理部分启用时效果
        public void updateEndorphin(string keyid, bool isAdd)
        {
            switch (keyid)
            {
                //内陆帝国：-背包格子数-3。
                case "Endorphin_InlandEmpire":
                    ApplyInlandEmpireInventoryChange(isAdd);
                    break;
            }
        }

        // 内陆帝国：调整背包上限。原版 ChangeMaxInventoryNum 在增加格数时不会刷新 UI。
        static void ApplyInlandEmpireInventoryChange(bool isAdd)
        {
            int delta = isAdd ? -3 : 3;
            if (PartyInventory.InvenM != null)
            {
                PartyInventory.InvenM.ChangeMaxInventoryNum(delta);
            }
            else
            {
                PlayData.TSavedata.MaxinventoryNumPlus += delta;
            }

            if (!isAdd)
            {
                PartyInventory.Init();
                if (PartyInventory.Ins != null)
                {
                    PartyInventory.Ins.UpdateInvenUI();
                }
            }
        }

        public bool _PassiveSlotAdd = false;
        
        public List<string> endorphinActiveList = new List<string>();
    }
}