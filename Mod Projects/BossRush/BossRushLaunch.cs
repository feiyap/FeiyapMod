using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BossRush
{
    /// <summary>
    /// 一个可选区域。StageNum 与游戏进入该地图时使用的层数一致。
    /// </summary>
    public class BossRushRegion
    {
        public string Key;
        public string Label;
        public int StageNum;
    }

    /// <summary>
    /// 一条可选队列。Label 按有效波次描述队列中的敌人名字。
    /// </summary>
    public class BossRushQueueChoice
    {
        public string Key;
        public string Label;
    }

    /// <summary>
    /// 把通关记录还原成一局战斗，并在结束后丢弃这局、回到城镇。
    /// </summary>
    public static class BossRushLaunch
    {
        public static bool Active;
        static List<BossRushQueueChoice> queueCache;
        static string queueCacheSignature;
        static List<BossRushRegion> regionCache;
        static string regionCacheSignature;

        public static List<BossRushQueueChoice> ListQueues()
        {
            string signature = BuildCacheSignature();
            if (queueCache != null && queueCacheSignature == signature)
            {
                return queueCache;
            }
            List<BossRushQueueChoice> result = new List<BossRushQueueChoice>();
            try
            {
                List<string> found = null;
                if (GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.EnemyQueue, out found) && found != null)
                {
                    for (int i = 0; i < found.Count; i++)
                    {
                        string key = found[i];
                        if (string.IsNullOrEmpty(key))
                        {
                            continue;
                        }
                        BossRushQueueChoice choice = new BossRushQueueChoice();
                        choice.Key = key;
                        choice.Label = QueueLabel(key);
                        result.Add(choice);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 读取敌人队列失败: " + ex);
            }
            DisambiguateQueueLabels(result);
            result.Sort(delegate(BossRushQueueChoice a, BossRushQueueChoice b)
            {
                int order = string.Compare(a.Label, b.Label, StringComparison.Ordinal);
                if (order != 0)
                {
                    return order;
                }
                return string.Compare(a.Key, b.Key, StringComparison.Ordinal);
            });
            queueCache = result;
            queueCacheSignature = signature;
            return queueCache;
        }

        public static List<BossRushRegion> ListRegions()
        {
            string signature = BuildCacheSignature();
            if (regionCache != null && regionCacheSignature == signature)
            {
                return regionCache;
            }
            List<BossRushRegion> result = new List<BossRushRegion>();
            BossRushRegion[] known = KnownRegions();
            HashSet<string> used = new HashSet<string>();
            for (int i = 0; i < known.Length; i++)
            {
                string mapKey;
                if (!TryBattleMap(known[i].Key, out mapKey))
                {
                    continue;
                }
                result.Add(known[i]);
                used.Add(known[i].Key);
            }

            try
            {
                List<string> keys = null;
                if (GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Stage, out keys) && keys != null)
                {
                    keys.Sort(StringComparer.Ordinal);
                    for (int i = 0; i < keys.Count; i++)
                    {
                        string key = keys[i];
                        if (string.IsNullOrEmpty(key) || used.Contains(key))
                        {
                            continue;
                        }
                        string mapKey;
                        if (!TryBattleMap(key, out mapKey))
                        {
                            continue;
                        }
                        BossRushRegion region = new BossRushRegion();
                        region.Key = key;
                        region.Label = key;
                        region.StageNum = 0;
                        result.Add(region);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 读取区域失败: " + ex);
            }
            regionCache = result;
            regionCacheSignature = signature;
            return regionCache;
        }

        static string BuildCacheSignature()
        {
            string language = "";
            try
            {
                language = LocalizationManager.CurrentLanguage ?? "";
            }
            catch
            {
            }
            string mods = "";
            try
            {
                if (ModManager.LoadedMods != null && ModManager.LoadedMods.Count > 0)
                {
                    mods = string.Join("|", ModManager.LoadedMods.ToArray());
                }
            }
            catch
            {
            }
            int dorchiKill = 0;
            try
            {
                if (SaveManager.NowData != null)
                {
                    dorchiKill = SaveManager.NowData.DorchiKill;
                }
            }
            catch
            {
            }
            return language + "\n" + dorchiKill + "\n" + mods;
        }

        /// <summary>
        /// 按游戏开战实际生效的波次读取队列敌人名字，不构造完整 GDE 资产对象。
        /// </summary>
        static string QueueLabel(string queueKey)
        {
            List<string> wave1 = ReadStringList(queueKey, "Enemys");
            int wave2Turn = ReadInt(queueKey, "Wave2Turn");
            int wave3Turn = ReadInt(queueKey, "Wave3Turn");
            List<string> wave2 = wave2Turn > 1 ? ReadStringList(queueKey, "Wave2") : new List<string>();
            List<string> wave3 = (wave3Turn > 1 && wave3Turn != wave2Turn) ? ReadStringList(queueKey, "Wave3") : new List<string>();

            string wave1Text = JoinWaveNames(wave1);
            string wave2Text = JoinWaveNames(wave2);
            string wave3Text = JoinWaveNames(wave3);

            bool hasExtraWave = !string.IsNullOrEmpty(wave2Text) || !string.IsNullOrEmpty(wave3Text);
            if (!hasExtraWave)
            {
                return string.IsNullOrEmpty(wave1Text) ? queueKey : wave1Text;
            }

            List<string> lines = new List<string>();
            if (!string.IsNullOrEmpty(wave1Text))
            {
                lines.Add("波1: " + wave1Text);
            }
            if (!string.IsNullOrEmpty(wave2Text))
            {
                lines.Add("波2: " + wave2Text);
            }
            if (!string.IsNullOrEmpty(wave3Text))
            {
                lines.Add("波3: " + wave3Text);
            }
            if (lines.Count == 0)
            {
                return queueKey;
            }
            return string.Join("\n", lines.ToArray());
        }

        static string JoinWaveNames(List<string> enemyKeys)
        {
            if (enemyKeys == null || enemyKeys.Count == 0)
            {
                return "";
            }
            List<string> names = new List<string>();
            for (int i = 0; i < enemyKeys.Count; i++)
            {
                string enemyKey = enemyKeys[i];
                if (string.IsNullOrEmpty(enemyKey) || enemyKey == "null")
                {
                    continue;
                }
                names.Add(ReadEnemyName(enemyKey));
            }
            if (names.Count == 0)
            {
                return "";
            }
            return string.Join("、", names.ToArray());
        }

        static string ReadEnemyName(string enemyKey)
        {
            string name = ReadString(enemyKey, "name");
            if (string.IsNullOrEmpty(name))
            {
                return enemyKey;
            }
            return FormatEnemyName(enemyKey, name);
        }

        static string FormatEnemyName(string enemyKey, string name)
        {
            if (name.IndexOf('&') >= 0)
            {
                int generation = 2;
                try
                {
                    if (SaveManager.NowData != null)
                    {
                        generation = SaveManager.NowData.DorchiKill + 2;
                    }
                }
                catch
                {
                }
                string numText = generation.ToString(CultureInfo.InvariantCulture);
                if (name.IndexOf("&sirdochixroman", StringComparison.Ordinal) >= 0)
                {
                    string roman = numText;
                    try
                    {
                        roman = Misc.ToRoman(generation);
                    }
                    catch
                    {
                    }
                    name = name.Replace("&sirdochixroman", roman);
                }
                if (name.IndexOf("&sirdochix", StringComparison.Ordinal) >= 0)
                {
                    name = name.Replace("&sirdochix", numText);
                }
                if (enemyKey == GDEItemKeys.Enemy_S1_BossDorchiX && name.IndexOf("&a", StringComparison.Ordinal) >= 0)
                {
                    name = name.Replace("&a", numText);
                }
            }
            return name.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Trim();
        }

        /// <summary>
        /// 多个队列最终显示名相同时，附加队列键以区分变体。
        /// </summary>
        static void DisambiguateQueueLabels(List<BossRushQueueChoice> choices)
        {
            if (choices == null || choices.Count < 2)
            {
                return;
            }
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < choices.Count; i++)
            {
                BossRushQueueChoice choice = choices[i];
                if (choice == null || string.IsNullOrEmpty(choice.Label))
                {
                    continue;
                }
                int count;
                counts.TryGetValue(choice.Label, out count);
                counts[choice.Label] = count + 1;
            }
            for (int i = 0; i < choices.Count; i++)
            {
                BossRushQueueChoice choice = choices[i];
                if (choice == null || string.IsNullOrEmpty(choice.Label) || string.IsNullOrEmpty(choice.Key))
                {
                    continue;
                }
                int count;
                if (counts.TryGetValue(choice.Label, out count) && count > 1 && choice.Label != choice.Key)
                {
                    choice.Label = choice.Label + " [" + choice.Key + "]";
                }
            }
        }

        /// <summary>
        /// 从主数据读原始字典。后续再经 GDEDataManager 叠加模组覆盖与运行时修改。
        /// </summary>
        static Dictionary<string, object> Master(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            try
            {
                Dictionary<string, object> data;
                if (GDEDataManager.Get(key, out data))
                {
                    return data;
                }
            }
            catch
            {
            }
            return null;
        }

        static string ReadMasterString(string key, string field)
        {
            Dictionary<string, object> data = Master(key);
            object raw;
            if (data != null && data.TryGetValue(field, out raw) && raw != null)
            {
                string text = raw as string;
                if (text == null)
                {
                    text = raw.ToString();
                }
                if (!string.IsNullOrEmpty(text) && text != "null")
                {
                    return text;
                }
            }
            return "";
        }

        static int ReadMasterInt(string key, string field)
        {
            Dictionary<string, object> data = Master(key);
            object raw;
            if (data != null && data.TryGetValue(field, out raw) && raw != null)
            {
                try
                {
                    return Convert.ToInt32(raw, CultureInfo.InvariantCulture);
                }
                catch
                {
                }
            }
            return 0;
        }

        static List<string> ReadMasterStringList(string key, string field)
        {
            List<string> result = new List<string>();
            Dictionary<string, object> data = Master(key);
            object raw;
            if (data != null && data.TryGetValue(field, out raw) && raw != null && !(raw is string))
            {
                System.Collections.IEnumerable list = raw as System.Collections.IEnumerable;
                if (list != null)
                {
                    foreach (object item in list)
                    {
                        if (item == null)
                        {
                            continue;
                        }
                        string text = item as string;
                        if (text == null)
                        {
                            text = item.ToString();
                        }
                        if (string.IsNullOrEmpty(text) || text == "null")
                        {
                            continue;
                        }
                        result.Add(text);
                    }
                }
            }
            return result;
        }

        static string ReadString(string key, string field)
        {
            string value = ReadMasterString(key, field);
            try
            {
                value = GDEDataManager.GetString(key, field, value);
            }
            catch
            {
            }
            if (string.IsNullOrEmpty(value) || value == "null")
            {
                return "";
            }
            return value;
        }

        static int ReadInt(string key, string field)
        {
            int value = ReadMasterInt(key, field);
            try
            {
                value = GDEDataManager.GetInt(key, field, value);
            }
            catch
            {
            }
            return value;
        }

        static List<string> ReadStringList(string key, string field)
        {
            List<string> baseList = ReadMasterStringList(key, field);
            List<string> resolved = null;
            try
            {
                // 传入副本作为默认值，与 GDEDataManager.GetCustomList 一致地叠加 Replace/AddItemToList/RemoveItemFromList。
                resolved = GDEDataManager.GetStringList(key, field, new List<string>(baseList));
            }
            catch
            {
            }
            List<string> cleaned = CleanStringList(resolved);
            if (cleaned.Count > 0)
            {
                return cleaned;
            }
            if (HasModifiedField(key, field))
            {
                return cleaned;
            }
            return baseList;
        }

        static List<string> CleanStringList(List<string> source)
        {
            List<string> result = new List<string>();
            if (source == null)
            {
                return result;
            }
            for (int i = 0; i < source.Count; i++)
            {
                string item = source[i];
                if (string.IsNullOrEmpty(item) || item == "null")
                {
                    continue;
                }
                result.Add(item);
            }
            return result;
        }

        static bool HasModifiedField(string key, string field)
        {
            try
            {
                Dictionary<string, object> modified;
                if (GDEDataManager.ModifiedData != null
                    && GDEDataManager.ModifiedData.TryGetValue(key, out modified)
                    && modified != null
                    && modified.ContainsKey(field))
                {
                    return true;
                }
            }
            catch
            {
            }
            return false;
        }

        public static void Begin(BossRushClearRecord record, string queueKey, BossRushRegion region)
        {
            if (Active)
            {
                return;
            }
            if (record == null || region == null || string.IsNullOrEmpty(queueKey))
            {
                return;
            }
            if (FieldSystem.instance == null)
            {
                Debug.LogError("[BossRush] 当前不在城镇或探索场景，无法开战。");
                return;
            }
            FieldSystem.instance.StartCoroutine(BeginCo(record, queueKey, region));
        }

        /// <summary>
        /// 替换正常的战后回地图流程，直接丢弃挑战局并回城。
        /// </summary>
        public static IEnumerator ReturnHome()
        {
            if (SceneManager.GetSceneByName("Battle").isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync("Battle");
            }
            Scene field = SceneManager.GetSceneByName("Field");
            if (field.IsValid() && field.isLoaded)
            {
                SceneManager.SetActiveScene(field);
            }
            yield return null;
            GoHome();
        }

        static IEnumerator BeginCo(BossRushClearRecord record, string queueKey, BossRushRegion region)
        {
            bool entered = false;
            try
            {
                Restore(record, region);
                entered = true;
                FieldSystem.instance.StageStart(region.Key);
                string mapKey;
                if (!TryBattleMap(region.Key, out mapKey))
                {
                    throw new InvalidOperationException("区域没有战斗地图: " + region.Key);
                }
                Active = true;
                FieldSystem.instance.BattleStart(new GDEEnemyQueueData(queueKey), mapKey, false, false, "", "", true);
            }
            catch (Exception ex)
            {
                Active = false;
                Debug.LogError("[BossRush] 开战失败: " + ex);
                if (entered)
                {
                    GoHome();
                }
            }
            yield break;
        }

        static void Restore(BossRushClearRecord record, BossRushRegion region)
        {
            if (PlayData.Gold > 0)
            {
                PlayData.Gold = 0;
            }
            PlayData.init();
            TempSaveData data = PlayData.TSavedata;
            data.NowStageMapKey = region.Key;
            data.StageNum = region.StageNum;
            data.HopeMode = record.HopeMode;
            data.HopeModeLevel = record.HopeModeLevel;
            data._PartySpeed = record.PartySpeed;
            data.GameStarted = true;
            PlayData.GameStarted = true;
            PlayData.AP = record.Ap > 0 ? record.Ap : 3;
            PartySoulUpgrade soul = data.SoulUpgrade;
            soul.AP = record.SoulAp;
            soul.SPD = record.SoulSpd;
            soul.SkillDraw = record.SkillDraw;
            soul.SkillSlot = record.SkillSlot;
            data.SoulUpgrade = soul;
            data.LucySkills = record.LucySkills == null ? new List<string>() : new List<string>(record.LucySkills);

            if (record.Members != null)
            {
                for (int i = 0; i < record.Members.Count; i++)
                {
                    RestoreMember(record.Members[i]);
                }
            }
            data.Passive_Itembase = RestoreItems(record.Relics);
            RestoreHp(record);
        }

        static void RestoreMember(BossRushMemberSnap snap)
        {
            if (snap == null || string.IsNullOrEmpty(snap.Key) || PlayData.TSavedata == null)
            {
                return;
            }
            int before = PlayData.TSavedata.Party.Count;
            try
            {
                FieldSystem.PartyAdd(snap.Key);
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 还原角色失败 " + snap.Key + ": " + ex);
            }
            if (PlayData.TSavedata.Party.Count <= before)
            {
                return;
            }
            Character member = PlayData.TSavedata.Party[PlayData.TSavedata.Party.Count - 1];
            member.LV = snap.Level > 0 ? snap.Level : 1;
            member.SkillDatas.Clear();
            if (snap.Skills != null)
            {
                for (int i = 0; i < snap.Skills.Count; i++)
                {
                    CharInfoSkillData skill = RestoreSkill(snap.Skills[i]);
                    if (skill != null)
                    {
                        member.SkillDatas.Add(skill);
                    }
                }
            }
            CharInfoSkillData basic = RestoreSkill(snap.BasicSkill);
            if (basic != null)
            {
                member.BasicSkill = basic;
            }
            List<ItemBase> equips = RestoreItems(snap.Equips);
            for (int i = 0; i < equips.Count; i++)
            {
                while (member.Equip.Count <= i)
                {
                    member.Equip.Add(null);
                }
                member.Equip[i] = equips[i];
            }
        }

        static void RestoreHp(BossRushClearRecord record)
        {
            if (record.Members == null || PlayData.TSavedata == null || PlayData.TSavedata.Party == null)
            {
                return;
            }
            int partyIndex = 0;
            for (int i = 0; i < record.Members.Count && partyIndex < PlayData.TSavedata.Party.Count; i++)
            {
                BossRushMemberSnap snap = record.Members[i];
                if (snap == null || string.IsNullOrEmpty(snap.Key))
                {
                    continue;
                }
                Character member = PlayData.TSavedata.Party[partyIndex];
                if (member == null || member.KeyData != snap.Key)
                {
                    continue;
                }
                partyIndex++;
                try
                {
                    int max = member.get_stat.maxhp;
                    if (max < 1)
                    {
                        max = 1;
                    }
                    member.Hp = snap.Hp > 0 && snap.Hp <= max ? snap.Hp : max;
                }
                catch
                {
                    if (snap.Hp > 0)
                    {
                        member.Hp = snap.Hp;
                    }
                }
            }
        }

        static CharInfoSkillData RestoreSkill(BossRushSkillSnap snap)
        {
            if (snap == null || string.IsNullOrEmpty(snap.Key))
            {
                return null;
            }
            try
            {
                Data_Skill data = new Data_Skill();
                data.SkillKey = snap.Key;
                data.ExtendedKey = snap.ExtendedKey;
                data.Seed = snap.Seed;
                return new CharInfoSkillData(data);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BossRush] 技能扩展还原失败，改用基础技能 " + snap.Key + ": " + ex.Message);
                try
                {
                    return new CharInfoSkillData(snap.Key);
                }
                catch
                {
                    return null;
                }
            }
        }

        static List<ItemBase> RestoreItems(List<BossRushItemSnap> snaps)
        {
            List<ItemBase> result = new List<ItemBase>();
            if (snaps == null)
            {
                return result;
            }
            for (int i = 0; i < snaps.Count; i++)
            {
                result.Add(RestoreItem(snaps[i]));
            }
            return result;
        }

        static ItemBase RestoreItem(BossRushItemSnap snap)
        {
            if (snap == null || string.IsNullOrEmpty(snap.Key))
            {
                return null;
            }
            ItemBase item;
            try
            {
                item = ItemBase.GetItem(snap.Key);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BossRush] 道具还原失败 " + snap.Key + ": " + ex.Message);
                return null;
            }
            if (item == null)
            {
                return null;
            }
            if (snap.Stack > 0)
            {
                item.StackCount = snap.Stack;
            }
            Item_Passive passive = item as Item_Passive;
            if (passive != null && snap.UseStack > 0)
            {
                passive.UseStackNum = snap.UseStack;
            }
            Item_Equip equip = item as Item_Equip;
            if (equip != null)
            {
                if (!string.IsNullOrEmpty(snap.EnchantKey))
                {
                    try
                    {
                        equip.Enchant = ItemEnchant.NewEnchant(equip, snap.EnchantKey);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[BossRush] 附魔还原失败 " + snap.EnchantKey + ": " + ex.Message);
                    }
                }
                if (!string.IsNullOrEmpty(snap.CurseKey))
                {
                    try
                    {
                        equip.Curse = EquipCurse.NewCurse(equip, snap.CurseKey);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[BossRush] 诅咒还原失败 " + snap.CurseKey + ": " + ex.Message);
                    }
                }
            }
            return item;
        }

        static void GoHome()
        {
            try
            {
                if (PlayData.TSavedata != null)
                {
                    if (PlayData.TSavedata.Party != null)
                    {
                        PlayData.TSavedata.Party.Clear();
                    }
                    PlayData.TSavedata.GameStarted = false;
                    PlayData.TSavedata.DeletedFile = true;
                    PlayData.TSavedata.NowStageMapKey = "";
                }
                PlayData.GameStarted = false;
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 清理挑战局失败: " + ex);
            }
            Active = false;
            try
            {
                PlayData.GameEndInit(true);
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 回城失败: " + ex);
            }
        }

        public static bool TryBattleMap(string stageKey, out string mapKey)
        {
            mapKey = "";
            if (string.IsNullOrEmpty(stageKey))
            {
                return false;
            }
            try
            {
                // 只取地图键。构造 GDEStageData 会把该区域引用的队列和敌人全部加载，打开界面时会卡住。
                mapKey = ReadString(stageKey, "BattleMap");
                return !string.IsNullOrEmpty(mapKey);
            }
            catch
            {
                return false;
            }
        }

        static BossRushRegion[] KnownRegions()
        {
            return new BossRushRegion[]
            {
                Region(GDEItemKeys.Stage_Stage1_1, "迷雾庭院", 0),
                Region(GDEItemKeys.Stage_Stage1_2, "迷雾庭院·深处", 1),
                Region(GDEItemKeys.Stage_Stage2_1, "血色公园", 2),
                Region(GDEItemKeys.Stage_Stage2_2, "血色公园·深处", 3),
                Region(GDEItemKeys.Stage_Stage3, "白色墓地", 4),
                Region(GDEItemKeys.Stage_Stage4, "圣域", 5),
                Region(GDEItemKeys.Stage_Stage_Crimson, "红色荒野", 0),
                Region(GDEItemKeys.Stage_Stage_Crimson_2, "红色荒野·深处", 0)
            };
        }

        static BossRushRegion Region(string key, string label, int stageNum)
        {
            BossRushRegion region = new BossRushRegion();
            region.Key = key;
            region.Label = label;
            region.StageNum = stageNum;
            return region;
        }
    }
}
