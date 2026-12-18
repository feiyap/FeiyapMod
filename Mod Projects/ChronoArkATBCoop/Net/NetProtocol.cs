using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using ChronoArkATBCoop.Core;
using Newtonsoft.Json;

namespace ChronoArkATBCoop.Net
{
    public enum NetMsgType
    {
        None = 0,

        // 大厅与会话管理
        LobbyStateSync = 1,
        LobbySwapSlots = 2,
        LobbyAssignSlot = 3,
        Heartbeat = 4,
        RequestResync = 5,
        FullSaveResync = 6,

        // 战斗权威指令 (C2H 请求 -> H2C 编号广播)
        CmdPlaySkill = 20,
        CmdDelay = 21,
        CmdToggleReady = 22,
        CmdExchange = 23,
        CmdPopupChoice = 24,
        AtbStepSync = 25,

        // 通道 1 轻量实时交互流 (不可靠低延迟)
        HoverIntent = 40,
        QuickPing = 41,
        RelicVote = 42,

        // M4 局外同步指令
        FieldPlayerPos = 60,
        FieldMapPing = 61,
        FieldEnterBattle = 62,
        StorePurchase = 63,
        InventoryEquipSync = 64,
        RelicConfirm = 65
    }

    public enum NetTargetKind
    {
        None = 0,
        Enemy = 1,
        Ally = 2,
        HandSkill = 3
    }

    [Serializable]
    public class NetEnvelope
    {
        public byte Version = 1;
        public NetMsgType Type;
        public ulong SenderSteamId;
        public int Seq;
        public string PayloadJson;
        public string Digest;
    }

    [Serializable]
    public class LobbyStatePayload
    {
        public string ModVersion = "0.1.0";
        public int RandomSeed;
        public SlotOwnershipInfo[] Slots;
    }

    [Serializable]
    public class CmdPlaySkillPayload
    {
        public int ActorSlot;
        public bool IsBasicSkill;
        public int HandIndex;
        public string SkillKey;
        public NetTargetKind TargetKind;
        public int TargetIndex;
    }

    [Serializable]
    public class CmdDelayPayload
    {
        public int ActorSlot;
    }

    [Serializable]
    public class CmdReadyPayload
    {
        public int ActorSlot;
        public bool Ready;
    }

    [Serializable]
    public class CmdExchangePayload
    {
        public int ActorSlot;
        public int HandIndex;
        public string SkillKey;
    }

    [Serializable]
    public class CmdPopupChoicePayload
    {
        public int ActorSlot;
        public string PopupKind; // "SelectSkillList" / "SelectItemUI"
        public int OptionIndex;
        public string ItemOrSkillKey;
    }

    [Serializable]
    public class AtbStepSyncPayload
    {
        public int TurnNum;
        public int[] AllyAtbs;
        public bool[] AllyReady;
        public int[] CountdownAtbs;
        public int[] EnemyActionAtbs;
        public int HitKind;
        public int HitIndex;
        public float StepTimeUnits;
    }

    [Serializable]
    public class HoverIntentPayload
    {
        public int PlayerSeat;
        public string PlayerName;
        public NetTargetKind TargetKind;
        public int TargetIndex;
        public string HintText;
    }

    [Serializable]
    public class QuickPingPayload
    {
        public int PlayerSeat;
        public string PlayerName;
        public string Text;
        public NetTargetKind TargetKind;
        public int TargetIndex;
    }

    [Serializable]
    public class RelicVotePayload
    {
        public ulong VoterSteamId;
        public int PlayerSeat;
        public string VoterName;
        public int OptionIndex;
    }

    [Serializable]
    public class RelicConfirmPayload
    {
        public int OptionIndex;
        public string ItemKey;
    }

    [Serializable]
    public class FieldPlayerPosPayload
    {
        public float PosX;
        public float PosY;
        public float PosZ;
        public int TileX;
        public int TileY;
    }

    [Serializable]
    public class FieldMapPingPayload
    {
        public int PlayerSeat;
        public string PlayerName;
        public int TileX;
        public int TileY;
    }

    [Serializable]
    public class FieldEnterBattlePayload
    {
        public string QueueKey;
        public string MapKey;
        public bool NormalBattle;
        public bool Curse;
        public string RewardKey;
        public string Preset;
        public bool NoGameOver;
        public int RandomSeed;
    }

    [Serializable]
    public class StorePurchasePayload
    {
        public string BuyerName;
        public string ItemKey;
        public int Price;
    }

    [Serializable]
    public class InventoryEquipSyncPayload
    {
        public string ActorName;
        public int PartySlot;
        public int EquipSlot;
        public string ItemKey;
        public bool IsUnequip;
    }

    [Serializable]
    public class FullSaveResyncPayload
    {
        public string TempSaveXmlBase64;
        public int RandomSeed;
        public SlotOwnershipInfo[] Slots;
        public int[] AllyAtbs;
        public bool InBattle;
    }

    /// <summary>
    /// 协议编解码器：1 字节标记位（0=明文 JSON，1=GZip 压缩 JSON）+ UTF-8 内容
    /// </summary>
    public static class NetCodec
    {
        private const byte FlagRaw = 0;
        private const byte FlagGzip = 1;
        private const int CompressThresholdBytes = 1024;

        public static string ToJson<T>(T payload)
        {
            return JsonConvert.SerializeObject(payload);
        }

        public static T FromJson<T>(string json)
        {
            if (string.IsNullOrEmpty(json)) return default(T);
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static byte[] Encode(NetEnvelope env)
        {
            string json = JsonConvert.SerializeObject(env);
            byte[] raw = Encoding.UTF8.GetBytes(json);

            if (raw.Length < CompressThresholdBytes)
            {
                byte[] outBuf = new byte[raw.Length + 1];
                outBuf[0] = FlagRaw;
                Buffer.BlockCopy(raw, 0, outBuf, 1, raw.Length);
                return outBuf;
            }

            using (MemoryStream ms = new MemoryStream())
            {
                ms.WriteByte(FlagGzip);
                using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress, leaveOpen: true))
                {
                    gz.Write(raw, 0, raw.Length);
                }
                return ms.ToArray();
            }
        }

        public static NetEnvelope Decode(byte[] buffer, int length)
        {
            if (buffer == null || length <= 1)
            {
                return null;
            }

            byte flag = buffer[0];
            string json;
            if (flag == FlagRaw)
            {
                json = Encoding.UTF8.GetString(buffer, 1, length - 1);
            }
            else if (flag == FlagGzip)
            {
                using (MemoryStream input = new MemoryStream(buffer, 1, length - 1))
                using (GZipStream gz = new GZipStream(input, CompressionMode.Decompress))
                using (StreamReader reader = new StreamReader(gz, Encoding.UTF8))
                {
                    json = reader.ReadToEnd();
                }
            }
            else
            {
                return null;
            }

            return JsonConvert.DeserializeObject<NetEnvelope>(json);
        }
    }
}
