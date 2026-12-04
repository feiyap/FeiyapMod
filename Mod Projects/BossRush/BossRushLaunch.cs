using System;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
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
    /// 一条可选队列。Label 是第一波敌人的名字。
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
        static List<BossRushRegion> regionCache;

        public static List<BossRushQueueChoice> ListQueues()
        {
            if (queueCache != null)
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
                        choice.Label = FirstWaveLabel(key);
                        result.Add(choice);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[BossRush] 读取敌人队列失败: " + ex);
            }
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
            return queueCache;
        }

        public static List<BossRushRegion> ListRegions()
        {
            if (regionCache != null)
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
            return regionCache;
        }

        /// <summary>
        /// 只读第一波敌人的名字，不构造整份队列数据。
        /// </summary>
        static string FirstWaveLabel(string queueKey)
        {
            List<string> enemies = ReadStringList(queueKey, "Enemys");
            if (enemies.Count == 0)
            {
                return queueKey;
            }
            List<string> names = new List<string>();
            for (int i = 0; i < enemies.Count; i++)
            {
                string enemyKey = enemies[i];
                if (string.IsNullOrEmpty(enemyKey) || enemyKey == "null")
                {
                    continue;
                }
                string name = ReadString(enemyKey, "name");
                if (string.IsNullOrEmpty(name))
                {
                    name = enemyKey;
                }
                names.Add(name);
            }
            if (names.Count == 0)
            {
                return queueKey;
            }
            return string.Join("、", names.ToArray());
        }

        /// <summary>
        /// 从主数据读字段。GetString 只查玩家改档和模组覆盖，原版队列和区域会读成空。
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

        static string ReadString(string key, string field)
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
            try
            {
                string fallback = GDEDataManager.GetString(key, field, "");
                if (!string.IsNullOrEmpty(fallback) && fallback != "null")
                {
                    return fallback;
                }
            }
            catch
            {
            }
            return "";
        }

        static List<string> ReadStringList(string key, string field)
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
            if (result.Count > 0)
            {
                return result;
            }
            try
            {
                List<string> fallback = GDEDataManager.GetStringList(key, field);
                if (fallback != null)
                {
                    return fallback;
                }
            }
            catch
            {
            }
            return result;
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
