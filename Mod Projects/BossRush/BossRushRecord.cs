using System;
using System.Collections.Generic;
using System.IO;
using GameDataEditor;
using Newtonsoft.Json;
using UnityEngine;

namespace BossRush
{
    /// <summary>
    /// 一张技能的可保存快照。
    /// </summary>
    public class BossRushSkillSnap
    {
        public string Key;
        public string ExtendedKey;
        public int Seed;
    }

    /// <summary>
    /// 一件装备或遗物的可保存快照。空键表示空栏。
    /// </summary>
    public class BossRushItemSnap
    {
        public string Key;
        public int Stack;
        public int UseStack;
        public string EnchantKey;
        public string CurseKey;
    }

    /// <summary>
    /// 一名队员的阵容快照。
    /// </summary>
    public class BossRushMemberSnap
    {
        public string Key;
        public string Name;
        public int Level;
        public int Hp;
        public BossRushSkillSnap BasicSkill;
        public List<BossRushSkillSnap> Skills = new List<BossRushSkillSnap>();
        public List<BossRushItemSnap> Equips = new List<BossRushItemSnap>();
    }

    /// <summary>
    /// 一次通关的阵容、装备、遗物和牌库。
    /// </summary>
    public class BossRushClearRecord
    {
        public string Id;
        public string TimeText;
        public int Difficulty;
        public string DifficultyName;
        public int Ap;
        public int PartySpeed;
        public int SoulAp;
        public int SoulSpd;
        public int SkillDraw;
        public int SkillSlot;
        public bool HopeMode;
        public int HopeModeLevel;
        public List<string> LucySkills = new List<string>();
        public List<BossRushItemSnap> Relics = new List<BossRushItemSnap>();
        public List<BossRushMemberSnap> Members = new List<BossRushMemberSnap>();

        public string Label()
        {
            string names = "";
            if (Members != null)
            {
                for (int i = 0; i < Members.Count; i++)
                {
                    BossRushMemberSnap member = Members[i];
                    if (member == null)
                    {
                        continue;
                    }
                    string name = string.IsNullOrEmpty(member.Name) ? member.Key : member.Name;
                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }
                    if (names.Length > 0)
                    {
                        names += "、";
                    }
                    names += name;
                }
            }
            if (string.IsNullOrEmpty(names))
            {
                names = "空阵容";
            }
            return TimeText + "  " + DifficultyName + "  " + names;
        }
    }

    public class BossRushSaveFile
    {
        public List<BossRushClearRecord> Records = new List<BossRushClearRecord>();
    }

    /// <summary>
    /// 把通关瞬间的局内数据写成 json。
    /// </summary>
    public static class BossRushRecordStore
    {
        static bool capturePending;

        public static string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "BossRush", "clears.json"); }
        }

        /// <summary>
        /// 在 ClearUnlock 改写通关标记之前调用。
        /// </summary>
        public static void MarkBefore()
        {
            capturePending = false;
            try
            {
                if (PlayData.TSavedata == null || PlayData.TSavedata.GameClear)
                {
                    return;
                }
                if (PlayData.TSavedata.Party == null || PlayData.TSavedata.Party.Count == 0)
                {
                    return;
                }
                capturePending = true;
            }
            catch (Exception ex)
            {
                capturePending = false;
                Debug.LogError("[BossRush] 检查通关状态失败: " + ex);
            }
        }

        public static void CaptureIfNew()
        {
            if (!capturePending)
            {
                return;
            }
            capturePending = false;
            try
            {
                BossRushClearRecord record = Capture();
                if (record == null)
                {
                    return;
                }
                List<BossRushClearRecord> records = Load();
                records.Insert(0, record);
                Save(records);
                Debug.Log("[BossRush] 已记录通关: " + record.Label());
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 记录通关失败: " + ex);
            }
        }

        public static List<BossRushClearRecord> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return new List<BossRushClearRecord>();
                }
                string json = File.ReadAllText(FilePath);
                BossRushSaveFile file = JsonConvert.DeserializeObject<BossRushSaveFile>(json);
                if (file == null || file.Records == null)
                {
                    return new List<BossRushClearRecord>();
                }
                return file.Records;
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 读取记录失败: " + ex);
                return new List<BossRushClearRecord>();
            }
        }

        public static void Save(List<BossRushClearRecord> records)
        {
            if (records == null)
            {
                records = new List<BossRushClearRecord>();
            }
            string folder = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            BossRushSaveFile file = new BossRushSaveFile();
            file.Records = records;
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(file, Formatting.Indented));
        }

        public static void Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }
            List<BossRushClearRecord> records = Load();
            records.RemoveAll(delegate(BossRushClearRecord record) { return record != null && record.Id == id; });
            Save(records);
        }

        static BossRushClearRecord Capture()
        {
            TempSaveData data = PlayData.TSavedata;
            if (data == null || data.Party == null || data.Party.Count == 0)
            {
                return null;
            }

            int difficulty = 1;
            try
            {
                if (SaveManager.NowData != null)
                {
                    difficulty = SaveManager.NowData.GameOptions.Difficulty;
                }
            }
            catch
            {
                difficulty = 1;
            }

            BossRushClearRecord record = new BossRushClearRecord();
            record.Id = Guid.NewGuid().ToString("N");
            record.TimeText = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            record.Difficulty = difficulty;
            record.DifficultyName = DifficultyName(difficulty);
            record.Ap = PlayData.AP;
            record.PartySpeed = data._PartySpeed;
            record.SoulAp = data.SoulUpgrade.AP;
            record.SoulSpd = data.SoulUpgrade.SPD;
            record.SkillDraw = data.SoulUpgrade.SkillDraw;
            record.SkillSlot = data.SoulUpgrade.SkillSlot;
            record.HopeMode = data.HopeMode;
            record.HopeModeLevel = data.HopeModeLevel;
            record.LucySkills = data.LucySkills == null ? new List<string>() : new List<string>(data.LucySkills);
            record.Relics = SnapItems(data.Passive_Itembase);
            record.Members = new List<BossRushMemberSnap>();
            for (int i = 0; i < data.Party.Count; i++)
            {
                Character member = data.Party[i];
                if (member == null || string.IsNullOrEmpty(member.KeyData))
                {
                    continue;
                }
                record.Members.Add(SnapMember(member));
            }
            if (record.Members.Count == 0)
            {
                return null;
            }
            return record;
        }

        static string DifficultyName(int difficulty)
        {
            if (difficulty == 0)
            {
                return "休闲";
            }
            if (difficulty == 2)
            {
                return "专家";
            }
            return "普通";
        }

        static BossRushMemberSnap SnapMember(Character member)
        {
            BossRushMemberSnap snap = new BossRushMemberSnap();
            snap.Key = member.KeyData;
            snap.Name = member.Name;
            snap.Level = member.LV;
            snap.Hp = member.Hp;
            snap.BasicSkill = SnapSkill(member.BasicSkill);
            snap.Skills = new List<BossRushSkillSnap>();
            if (member.SkillDatas != null)
            {
                for (int i = 0; i < member.SkillDatas.Count; i++)
                {
                    BossRushSkillSnap skill = SnapSkill(member.SkillDatas[i]);
                    if (skill != null)
                    {
                        snap.Skills.Add(skill);
                    }
                }
            }
            snap.Equips = SnapItems(member.Equip);
            return snap;
        }

        static BossRushSkillSnap SnapSkill(CharInfoSkillData skill)
        {
            if (skill == null || skill.SkillInfo == null)
            {
                return null;
            }
            string key = skill.SkillInfo.KeyID;
            if (string.IsNullOrEmpty(key))
            {
                key = skill.SkillInfo.Key;
            }
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            BossRushSkillSnap snap = new BossRushSkillSnap();
            snap.Key = key;
            snap.Seed = skill.Seed;
            if (skill.SKillExtended != null && skill.SKillExtended.Data != null)
            {
                snap.ExtendedKey = skill.SKillExtended.Data.Key;
            }
            return snap;
        }

        static List<BossRushItemSnap> SnapItems(List<ItemBase> items)
        {
            List<BossRushItemSnap> result = new List<BossRushItemSnap>();
            if (items == null)
            {
                return result;
            }
            for (int i = 0; i < items.Count; i++)
            {
                result.Add(SnapItem(items[i]));
            }
            return result;
        }

        static BossRushItemSnap SnapItem(ItemBase item)
        {
            BossRushItemSnap snap = new BossRushItemSnap();
            if (item == null || string.IsNullOrEmpty(item.itemkey))
            {
                return snap;
            }
            snap.Key = item.itemkey;
            snap.Stack = item.StackCount;
            Item_Passive passive = item as Item_Passive;
            if (passive != null)
            {
                snap.UseStack = passive.UseStackNum;
            }
            Item_Equip equip = item as Item_Equip;
            if (equip != null)
            {
                if (equip.Enchant != null && !string.IsNullOrEmpty(equip.Enchant.Key))
                {
                    snap.EnchantKey = equip.Enchant.Key;
                }
                if (equip.IsCurse && equip.Curse != null && equip.Curse.GetType() != typeof(EquipCurse))
                {
                    snap.CurseKey = equip.Curse.GetType().Name;
                }
            }
            return snap;
        }
    }
}
