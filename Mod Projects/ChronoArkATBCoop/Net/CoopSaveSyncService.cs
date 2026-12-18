using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.UI;
using HarmonyLib;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    /// <summary>
    /// 联机全量存档快照同步服务（利用原版 SaveManager 的 TempSaveData XML 序列化能力，支持重连恢复与营火续档）
    /// </summary>
    public static class CoopSaveSyncService
    {
        public static FullSaveResyncPayload BuildHostSnapshot()
        {
            if (PlayData.TSavedata == null)
            {
                return null;
            }

            string base64Xml = string.Empty;
            try
            {
                SaveManager sm = SaveManager.savemanager;
                if (sm != null)
                {
                    Type[] extraTypes = AccessTools.Field(typeof(SaveManager), "PassiveCharTypes")?.GetValue(sm) as Type[];
                    XmlSerializer ser = AccessTools.Method(typeof(SaveManager), "GetTempSaveDataSerializer")
                        ?.Invoke(sm, new object[] { extraTypes }) as XmlSerializer;
                    if (ser != null)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        using (StreamWriter writer = new StreamWriter(ms, Encoding.UTF8))
                        {
                            ser.Serialize(writer, PlayData.TSavedata);
                            writer.Flush();
                            base64Xml = Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ChronoArkATBCoop] 序列化 TempSaveData 快照失败（仍将同步种子与槽位）: {ex.Message}");
            }

            int[] allyAtbs = null;
            bool inBattle = BattleSystem.instance != null && AtbBattleController.Instance != null && AtbBattleController.Instance.IsActive;
            if (inBattle)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                allyAtbs = new int[4];
                for (int i = 0; i < ctrl.Allies.Count && i < 4; i++)
                {
                    allyAtbs[i] = ctrl.Allies[i].Atb;
                }
            }

            return new FullSaveResyncPayload
            {
                TempSaveXmlBase64 = base64Xml,
                RandomSeed = PlayData.TSavedata.randomSave != null ? PlayData.TSavedata.randomSave._seed : 0,
                Slots = PartyOwnershipManager.Instance.Slots,
                AllyAtbs = allyAtbs,
                InBattle = inBattle
            };
        }

        public static void BroadcastHostFullSnapshot(CSteamID targetOrNil)
        {
            HostAuthorityRouter router = HostAuthorityRouter.Instance;
            if (router == null || !router.IsCoopActive || !router.IsHost)
            {
                return;
            }
            FullSaveResyncPayload payload = BuildHostSnapshot();
            if (payload != null)
            {
                router.SendFullResyncTo(targetOrNil, payload);
            }
        }

        public static void ApplyReceivedSnapshot(FullSaveResyncPayload payload)
        {
            if (payload == null)
            {
                return;
            }

            if (payload.Slots != null)
            {
                PartyOwnershipManager.Instance.ApplySerializedSlots(payload.Slots);
            }

            if (!string.IsNullOrEmpty(payload.TempSaveXmlBase64))
            {
                try
                {
                    SaveManager sm = SaveManager.savemanager;
                    if (sm != null)
                    {
                        Type[] extraTypes = AccessTools.Field(typeof(SaveManager), "PassiveCharTypes")?.GetValue(sm) as Type[];
                        XmlSerializer ser = AccessTools.Method(typeof(SaveManager), "GetTempSaveDataSerializer")
                            ?.Invoke(sm, new object[] { extraTypes }) as XmlSerializer;
                        if (ser != null)
                        {
                            byte[] xmlBytes = Convert.FromBase64String(payload.TempSaveXmlBase64);
                            using (MemoryStream ms = new MemoryStream(xmlBytes))
                            {
                                TempSaveData loaded = ser.Deserialize(ms) as TempSaveData;
                                if (loaded != null)
                                {
                                    sm.TempSave = loaded;
                                    // 若当前未在战斗内，直接走原版 TempSaveLoad 拉齐整局地图与背包状态
                                    if (BattleSystem.instance == null)
                                    {
                                        sm.TempSaveLoad();
                                    }
                                    else
                                    {
                                        PlayData.TSavedata = loaded;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[ChronoArkATBCoop] 应用房主 TempSaveData 快照异常: {ex.Message}");
                }
            }

            if (payload.RandomSeed != 0 && PlayData.TSavedata != null && PlayData.TSavedata.randomSave != null)
            {
                PlayData.TSavedata.randomSave.SetRandom(payload.RandomSeed);
            }

            if (payload.InBattle && payload.AllyAtbs != null && AtbBattleController.Instance != null)
            {
                AtbBattleController ctrl = AtbBattleController.Instance;
                for (int i = 0; i < ctrl.Allies.Count && i < payload.AllyAtbs.Length; i++)
                {
                    ctrl.Allies[i].Atb = payload.AllyAtbs[i];
                    ctrl.Allies[i].DisplayAtb = payload.AllyAtbs[i];
                }
            }

            if (CoopLobbyUI.Instance != null)
            {
                CoopLobbyUI.Instance.ShowToast("已同步房主存档与行动条快照！", 3.5f);
            }
        }
    }
}
