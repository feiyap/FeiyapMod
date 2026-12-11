using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ChronoArkMod;
using ChronoArkMod.ModData;
using ChronoArkMod.ModData.Settings;
using GameDataEditor;
using UnityEngine;

namespace BossPhoenix
{
    public enum RiddleMatch
    {
        None,
        Close,
        Exact
    }

    public static class PhoenixSkillUtil
    {
        public const int MaxGuess = 8;
        public const int MaxPictureGuess = 7;
        public const int MaxRiddleLoss = 3;
        /// <summary>原版找面包</summary>
        public const string VanillaFindBread = "S_Phoenix_10_0";
        /// <summary>原版扔面包</summary>
        public const string VanillaThrowBread = "S_Phoenix_10_1";

        private const float MinCardImageSize = 64f;
        private const int PicturePickAttempts = 48;

        private static List<GDESkillData> cachedCatalog;
        private static List<GDESkillData> cachedPictureCatalog;
        private static Dictionary<string, List<string>> cachedSkinCardPaths;
        private static List<PictureArt> cachedPictureArtPool;
        private static Dictionary<string, bool> imageLoadableCache;

        public static void InvalidateCatalog()
        {
            cachedCatalog = null;
            cachedPictureCatalog = null;
            cachedSkinCardPaths = null;
            cachedPictureArtPool = null;
            imageLoadableCache = null;
        }

        /// <summary>
        /// 猜图出题：技能键 + 实际卡图路径（含皮肤替换图）。
        /// </summary>
        public class PictureArt
        {
            public string SkillKey;
            public string ImagePath;
        }

        public static int GetCost(Skill skill)
        {
            if (skill == null)
            {
                return 0;
            }
            return skill.AP;
        }

        public static int GetCost(GDESkillData data)
        {
            if (data == null)
            {
                return 0;
            }
            return data.UseAp;
        }

        public static string GetTargetKey(Skill skill)
        {
            if (skill == null || skill.MySkill == null || skill.MySkill.Target == null)
            {
                return "";
            }
            return skill.MySkill.Target.Key;
        }

        public static string GetTargetKey(GDESkillData data)
        {
            if (data == null || data.Target == null)
            {
                return "";
            }
            return data.Target.Key;
        }

        public static string GetOwnerKey(Skill skill)
        {
            if (skill == null)
            {
                return "";
            }
            if (skill.Master != null && skill.Master.Info != null && !string.IsNullOrEmpty(skill.Master.Info.KeyData))
            {
                return skill.Master.Info.KeyData;
            }
            if (skill.MySkill != null && !string.IsNullOrEmpty(skill.MySkill.User))
            {
                return skill.MySkill.User;
            }
            return "";
        }

        public static string GetOwnerKey(GDESkillData data)
        {
            if (data == null || string.IsNullOrEmpty(data.User))
            {
                return "";
            }
            return data.User;
        }

        public static int GetMultiplier(Skill skill)
        {
            if (skill == null || skill.MySkill == null)
            {
                return 0;
            }
            return GetMultiplier(skill.MySkill);
        }

        public static int GetMultiplier(GDESkillData data)
        {
            if (data == null || data.Effect_Target == null)
            {
                return 0;
            }
            GDESkillEffectData effect = data.Effect_Target;
            if (effect.DMG_Per != 0)
            {
                return effect.DMG_Per;
            }
            return effect.HEAL_Per;
        }

        public static int GetBuffCount(GDESkillData data)
        {
            if (data == null)
            {
                return 0;
            }
            return CountEffectBuffs(data.Effect_Target) + CountEffectBuffs(data.Effect_Self);
        }

        private static int CountEffectBuffs(GDESkillEffectData effect)
        {
            if (effect == null || effect.Buffs == null)
            {
                return 0;
            }
            int n = 0;
            for (int i = 0; i < effect.Buffs.Count; i++)
            {
                if (effect.Buffs[i] != null)
                {
                    n++;
                }
            }
            return n;
        }

        public static string GetSkillTypeKey(GDESkillData data)
        {
            if (data == null)
            {
                return "Normal";
            }
            string key = data.KeyID ?? "";
            string category = "";
            if (data.Category != null)
            {
                category = data.Category.Key;
            }
            if (key.IndexOf("Curse", StringComparison.OrdinalIgnoreCase) >= 0
                || key.IndexOf("LucyCurse", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Curse";
            }
            if (category == "PublicSkill" || category == GDEItemKeys.SkillCategory_PublicSkill
                || key.StartsWith("S_Public_"))
            {
                return "Public";
            }
            if (data.Rare)
            {
                return "Rare";
            }
            return "Normal";
        }

        /// <summary>
        /// NotCount 为迅速，其余一律视为过载。
        /// </summary>
        public static string GetTimingKey(GDESkillData data)
        {
            if (data != null && data.NotCount)
            {
                return "Swift";
            }
            return "Overload";
        }

        public static int CountMatches(Skill a, Skill b)
        {
            int n = 0;
            if (GetCost(a) == GetCost(b))
            {
                n++;
            }
            if (GetTargetKey(a) == GetTargetKey(b))
            {
                n++;
            }
            if (GetOwnerKey(a) == GetOwnerKey(b))
            {
                n++;
            }
            if (GetMultiplier(a) == GetMultiplier(b))
            {
                n++;
            }
            return n;
        }

        public static bool ExactlyOneMatch(Skill a, Skill b)
        {
            return CountMatches(a, b) == 1;
        }

        public static List<Skill> CollectFightSkills()
        {
            List<Skill> result = new List<Skill>();
            HashSet<string> seen = new HashSet<string>();
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return result;
            }

            BattleTeam team = BattleSystem.instance.AllyTeam;
            AddRangeUnique(result, seen, team.Skills);
            AddRangeUnique(result, seen, team.Skills_Deck);
            AddRangeUnique(result, seen, team.Skills_UsedDeck);

            if (PlayData.TSavedata != null && PlayData.TSavedata.LucySkills != null)
            {
                foreach (string key in PlayData.TSavedata.LucySkills)
                {
                    AddTempIfNew(result, seen, key, team);
                }
            }

            AddTempIfNew(result, seen, VanillaFindBread, team);
            AddTempIfNew(result, seen, VanillaThrowBread, team);
            return result;
        }

        public static List<GDESkillData> GetSkillCatalog()
        {
            if (cachedCatalog != null)
            {
                return cachedCatalog;
            }

            List<GDESkillData> list = new List<GDESkillData>();
            HashSet<string> seen = new HashSet<string>();
            AppendCatalog(list, seen, PlayData.ALLSKILLLIST);
            AppendCatalog(list, seen, PlayData.ALLRARESKILLLIST);
            AppendSkillByKey(list, seen, "S_Phoenix_10");
            AppendSkillByKey(list, seen, VanillaFindBread);
            AppendSkillByKey(list, seen, VanillaThrowBread);
            cachedCatalog = list;
            return cachedCatalog;
        }

        /// <summary>
        /// 猜图题库：所有带卡图的技能，含露西抽牌/稀有、通用、敌人技能。
        /// </summary>
        public static List<GDESkillData> GetPictureCatalog()
        {
            if (cachedPictureCatalog != null)
            {
                return cachedPictureCatalog;
            }

            List<GDESkillData> list = new List<GDESkillData>();
            HashSet<string> seen = new HashSet<string>();
            List<string> keys;
            if (GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Skill, out keys) && keys != null)
            {
                for (int i = 0; i < keys.Count; i++)
                {
                    AppendSkillByKey(list, seen, keys[i]);
                }
            }
            else
            {
                AppendCatalog(list, seen, PlayData.ALLSKILLLIST);
                AppendCatalog(list, seen, PlayData.ALLRARESKILLLIST);
            }
            cachedPictureCatalog = list;
            return cachedPictureCatalog;
        }

        public static bool HasSkillOwner(GDESkillData data)
        {
            return !string.IsNullOrEmpty(NormalizeOwnerKey(data));
        }

        public static bool AllowModRiddle
        {
            get
            {
                try
                {
                    ModInfo info = ModManager.getModInfo("BossPhoenix");
                    if (info == null)
                    {
                        return false;
                    }
                    return info.GetSetting<ToggleSetting>("BossPhoenix_ModRiddle").Value;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static bool IsModSkill(GDESkillData data)
        {
            string key = GetSkillKey(data);
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }
            try
            {
                return ModManager.IsModAddedGDE(key);
            }
            catch
            {
                return false;
            }
        }

        public static bool CanImagine(GDESkillData data)
        {
            if (data == null || IsBannedTarget(data) || IsLucyDrawSkill(data) || !HasSkillOwner(data))
            {
                return false;
            }
            if (!AllowModRiddle && IsModSkill(data))
            {
                return false;
            }
            // 不想象露西技能，除非职业为输出
            if (NormalizeOwnerKey(data) == "Lucy" && GetOwnerRoleKey(data) != "DPS")
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 猜图出题：有卡图即可，含露西抽牌/稀有、通用、敌人技能。
        /// 找/扔面包只在耍赖皮阶段指定，不随机出题。
        /// </summary>
        public static bool CanImaginePicture(GDESkillData data)
        {
            return CanSearchPicture(data) && !IsBannedTarget(data);
        }

        public static bool AnyRiddleOpen
        {
            get { return RiddleUI.IsOpen || PictureRiddleUI.IsOpen; }
        }

        /// <summary>
        /// 按对象名清掉已打开的猜谜界面（跨程序集也能清，避免叠多层）。
        /// </summary>
        public static void DestroyExistingRiddleUi(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return;
            }
            GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go == null || go.name != objectName || !go.scene.IsValid())
                {
                    continue;
                }
                UnityEngine.Object.Destroy(go);
            }
        }

        public static bool HasSkillImage(GDESkillData data)
        {
            return HasImagePath(data != null ? data.Image_0_Path : null);
        }

        public static bool HasImagePath(string path)
        {
            return !string.IsNullOrEmpty(path) && path != "null";
        }

        public static bool IsUsableSkillSprite(Sprite sprite)
        {
            if (sprite == null)
            {
                return false;
            }
            Rect rect = sprite.rect;
            return rect.width >= MinCardImageSize && rect.height >= MinCardImageSize;
        }

        public static Sprite LoadSkillImage(GDESkillData data)
        {
            return TryLoadUsableSprite(data != null ? data.Image_0_Path : null);
        }

        /// <summary>
        /// 按路径加载卡图；路径无效、资源缺失或尺寸过小则返回 null。
        /// </summary>
        public static Sprite TryLoadUsableSprite(string path)
        {
            if (!HasImagePath(path))
            {
                return null;
            }
            if (imageLoadableCache != null)
            {
                bool known;
                if (imageLoadableCache.TryGetValue(path, out known) && !known)
                {
                    return null;
                }
            }
            Sprite sprite = null;
            try
            {
                sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(path, 0);
            }
            catch
            {
                sprite = null;
            }
            bool ok = IsUsableSkillSprite(sprite);
            if (imageLoadableCache == null)
            {
                imageLoadableCache = new Dictionary<string, bool>();
            }
            imageLoadableCache[path] = ok;
            return ok ? sprite : null;
        }

        public static string PickRandomImaginedKeyWithImage()
        {
            PictureArt art = PickRandomPictureArt();
            if (art == null || string.IsNullOrEmpty(art.SkillKey))
            {
                return PickRandomImaginedKey();
            }
            return art.SkillKey;
        }

        /// <summary>
        /// 随机抽一张能真正加载的卡图（含皮肤替换图）。加载失败则换下一张。
        /// </summary>
        public static PictureArt PickRandomPictureArt()
        {
            List<PictureArt> pool = GetPictureArtPool();
            if (pool.Count == 0)
            {
                return PictureArtFromKey(PickRandomImaginedKey());
            }

            int attempts = pool.Count < PicturePickAttempts ? pool.Count : PicturePickAttempts;
            for (int i = 0; i < attempts; i++)
            {
                PictureArt art = pool[UnityEngine.Random.Range(0, pool.Count)];
                if (art != null && TryLoadUsableSprite(art.ImagePath) != null)
                {
                    return art;
                }
            }

            int start = UnityEngine.Random.Range(0, pool.Count);
            for (int i = 0; i < pool.Count; i++)
            {
                PictureArt art = pool[(start + i) % pool.Count];
                if (art != null && TryLoadUsableSprite(art.ImagePath) != null)
                {
                    return art;
                }
            }
            return PictureArtFromKey(PickRandomImaginedKey());
        }

        private static PictureArt PictureArtFromKey(string key)
        {
            GDESkillData data = FindSkill(key);
            return new PictureArt
            {
                SkillKey = key ?? "",
                ImagePath = data != null ? data.Image_0_Path : ""
            };
        }

        private static List<PictureArt> GetPictureArtPool()
        {
            if (cachedPictureArtPool != null)
            {
                return cachedPictureArtPool;
            }

            List<PictureArt> pool = new List<PictureArt>();
            HashSet<string> seen = new HashSet<string>();
            List<GDESkillData> catalog = GetPictureCatalog();
            Dictionary<string, List<string>> skinPaths = GetSkinCardPathMap();
            for (int i = 0; i < catalog.Count; i++)
            {
                GDESkillData data = catalog[i];
                if (!CanImaginePicture(data))
                {
                    continue;
                }
                string skillKey = GetSkillKey(data);
                AddPictureArt(pool, seen, skillKey, data.Image_0_Path);
                List<string> extras;
                if (TryGetSkinPaths(skinPaths, data, out extras))
                {
                    for (int j = 0; j < extras.Count; j++)
                    {
                        AddPictureArt(pool, seen, skillKey, extras[j]);
                    }
                }
            }
            cachedPictureArtPool = pool;
            return cachedPictureArtPool;
        }

        private static void AddPictureArt(List<PictureArt> pool, HashSet<string> seen, string skillKey, string path)
        {
            if (string.IsNullOrEmpty(skillKey) || !HasImagePath(path))
            {
                return;
            }
            if (!seen.Add(skillKey + "\n" + path))
            {
                return;
            }
            pool.Add(new PictureArt
            {
                SkillKey = skillKey,
                ImagePath = path
            });
        }

        /// <summary>
        /// 皮肤 VFXChangeSkill 里替换的 Image_0。同一技能可有多套卡图。
        /// </summary>
        private static Dictionary<string, List<string>> GetSkinCardPathMap()
        {
            if (cachedSkinCardPaths != null)
            {
                return cachedSkinCardPaths;
            }

            Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
            List<string> keys;
            if (!GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out keys) || keys == null)
            {
                cachedSkinCardPaths = map;
                return cachedSkinCardPaths;
            }

            for (int i = 0; i < keys.Count; i++)
            {
                try
                {
                    GDECharacter_SkinData skin = new GDECharacter_SkinData(keys[i]);
                    if (skin == null || skin.VFXChangeSkill == null)
                    {
                        continue;
                    }
                    for (int j = 0; j < skin.VFXChangeSkill.Count; j++)
                    {
                        GDEVFXSkillData vfx = skin.VFXChangeSkill[j];
                        if (vfx == null || vfx.MySkill == null || vfx.SkillImage_Path == null || vfx.SkillImage_Path.Count <= 0)
                        {
                            continue;
                        }
                        string path = vfx.SkillImage_Path[0];
                        if (!HasImagePath(path))
                        {
                            continue;
                        }
                        AddSkinPath(map, vfx.MySkill.KeyID, path);
                        if (!string.IsNullOrEmpty(vfx.MySkill.Key) && vfx.MySkill.Key != vfx.MySkill.KeyID)
                        {
                            AddSkinPath(map, vfx.MySkill.Key, path);
                        }
                    }
                }
                catch
                {
                }
            }
            cachedSkinCardPaths = map;
            return cachedSkinCardPaths;
        }

        private static void AddSkinPath(Dictionary<string, List<string>> map, string skillKey, string path)
        {
            if (string.IsNullOrEmpty(skillKey) || !HasImagePath(path))
            {
                return;
            }
            List<string> list;
            if (!map.TryGetValue(skillKey, out list))
            {
                list = new List<string>();
                map[skillKey] = list;
            }
            if (!list.Contains(path))
            {
                list.Add(path);
            }
        }

        private static bool TryGetSkinPaths(Dictionary<string, List<string>> map, GDESkillData data, out List<string> extras)
        {
            extras = null;
            if (map == null || data == null)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(data.KeyID) && map.TryGetValue(data.KeyID, out extras) && extras != null)
            {
                return true;
            }
            if (!string.IsNullOrEmpty(data.Key) && map.TryGetValue(data.Key, out extras) && extras != null)
            {
                return true;
            }
            extras = null;
            return false;
        }

        public static string PickRandomImaginedKey()
        {
            List<GDESkillData> pool = new List<GDESkillData>();
            List<GDESkillData> catalog = GetSkillCatalog();
            for (int i = 0; i < catalog.Count; i++)
            {
                if (!CanImagine(catalog[i]))
                {
                    continue;
                }
                pool.Add(catalog[i]);
            }
            if (pool.Count == 0)
            {
                return VanillaFindBread;
            }
            return GetSkillKey(pool[UnityEngine.Random.Range(0, pool.Count)]);
        }

        public static string PickRandomImaginedKeyExcept(string exceptKey)
        {
            List<GDESkillData> pool = new List<GDESkillData>();
            List<GDESkillData> catalog = GetSkillCatalog();
            for (int i = 0; i < catalog.Count; i++)
            {
                if (!CanImagine(catalog[i]) || GetSkillKey(catalog[i]) == exceptKey)
                {
                    continue;
                }
                pool.Add(catalog[i]);
            }
            if (pool.Count == 0)
            {
                return exceptKey;
            }
            return GetSkillKey(pool[UnityEngine.Random.Range(0, pool.Count)]);
        }

        public static List<GDESkillData> SearchSkills(string pattern)
        {
            return SearchInCatalog(pattern, GetSkillCatalog(), false);
        }

        public static List<GDESkillData> SearchPictureSkills(string pattern)
        {
            return SearchInCatalog(pattern, GetPictureCatalog(), true);
        }

        private static List<GDESkillData> SearchInCatalog(string pattern, List<GDESkillData> catalog, bool picture)
        {
            List<GDESkillData> result = new List<GDESkillData>();
            if (string.IsNullOrEmpty(pattern) || catalog == null)
            {
                return result;
            }

            string trimmed = pattern.Trim();
            for (int i = 0; i < catalog.Count; i++)
            {
                GDESkillData data = catalog[i];
                if (picture)
                {
                    if (!CanSearchPicture(data))
                    {
                        continue;
                    }
                }
                else if (IsHiddenFromSearch(data))
                {
                    continue;
                }
                if (string.Equals(GetSkillName(data), trimmed, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(GetSkillKey(data), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(data);
                }
            }
            if (result.Count == 1)
            {
                return result;
            }

            Regex regex;
            try
            {
                regex = new Regex(trimmed, RegexOptions.IgnoreCase);
            }
            catch
            {
                return new List<GDESkillData>();
            }

            List<GDESkillData> regexHits = new List<GDESkillData>();
            for (int i = 0; i < catalog.Count; i++)
            {
                GDESkillData data = catalog[i];
                if (picture)
                {
                    if (!CanSearchPicture(data))
                    {
                        continue;
                    }
                }
                else if (IsHiddenFromSearch(data))
                {
                    continue;
                }
                string name = GetSkillName(data);
                string key = GetSkillKey(data);
                if ((!string.IsNullOrEmpty(name) && regex.IsMatch(name))
                    || (!string.IsNullOrEmpty(key) && regex.IsMatch(key)))
                {
                    regexHits.Add(data);
                }
            }
            return regexHits;
        }

        private static bool CanSearchPicture(GDESkillData data)
        {
            if (data == null || !HasSkillImage(data))
            {
                return false;
            }
            if (!AllowModRiddle && IsModSkill(data))
            {
                return false;
            }
            if (IsUrgentSkill(data))
            {
                return false;
            }
            if (string.IsNullOrEmpty(GetSkillName(data)))
            {
                return false;
            }
            // 面包消化剂 / 找面包 / 扔面包：有卡图的凤凰衍生牌，必须能搜。
            // 出题仍走 IsBannedTarget，不会随机抽到；耍赖皮阶段会指定找/扔面包。
            if (IsPhoenixBreadCard(GetSkillKey(data)))
            {
                return true;
            }
            return !IsBannedTarget(data);
        }

        public static GDESkillData FindSkill(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            List<GDESkillData> catalog = GetSkillCatalog();
            for (int i = 0; i < catalog.Count; i++)
            {
                if (GetSkillKey(catalog[i]) == key)
                {
                    return catalog[i];
                }
            }
            try
            {
                return new GDESkillData(key);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 技能主键：KeyID 为空时用 GDE Key（原版大量技能 KeyID 字段是空的）。
        /// </summary>
        public static string GetSkillKey(GDESkillData data)
        {
            if (data == null)
            {
                return "";
            }
            if (!string.IsNullOrEmpty(data.KeyID))
            {
                return data.KeyID;
            }
            if (!string.IsNullOrEmpty(data.Key))
            {
                return data.Key;
            }
            return "";
        }

        public static string GetSkillName(GDESkillData data)
        {
            if (data == null)
            {
                return "";
            }
            if (!string.IsNullOrEmpty(data.Name))
            {
                return data.Name;
            }
            return GetSkillKey(data);
        }

        public static string FormatSkillOption(GDESkillData data)
        {
            if (data == null)
            {
                return "";
            }
            string name = GetSkillName(data);
            string key = GetSkillKey(data);
            if (string.IsNullOrEmpty(key) || key == name)
            {
                return name;
            }
            return name + "  [" + key + "]";
        }

        public static string GetOwnerName(GDESkillData data)
        {
            string user = NormalizeOwnerKey(data);
            if (string.IsNullOrEmpty(user))
            {
                return PhoenixLoc.Loc("Riddle/OwnerNone");
            }
            if (user == "Lucy")
            {
                return PhoenixLoc.Loc("Riddle/OwnerLucy");
            }
            try
            {
                GDECharacterData ch = new GDECharacterData(user);
                if (ch != null && !string.IsNullOrEmpty(ch.name))
                {
                    return ch.name;
                }
            }
            catch
            {
            }
            return user;
        }

        public static string GetTargetName(GDESkillData data)
        {
            string key = NormalizeTargetKey(GetTargetKey(data));
            string locKey = "Riddle/Target/" + key;
            string loc = PhoenixLoc.Loc(locKey);
            if (!string.IsNullOrEmpty(loc) && loc != locKey)
            {
                return loc;
            }
            return PhoenixLoc.Loc("Riddle/Target/Misc");
        }

        public static string GetSkillTypeName(GDESkillData data)
        {
            return PhoenixLoc.Loc("Riddle/Type/" + GetSkillTypeKey(data));
        }

        public static string GetTimingName(GDESkillData data)
        {
            return PhoenixLoc.Loc("Riddle/Timing/" + GetTimingKey(data));
        }

        public static string FormatCost(int cost)
        {
            if (cost < 0)
            {
                return "X";
            }
            return cost.ToString();
        }

        public static string FormatBuff(int count)
        {
            if (count <= 0)
            {
                return PhoenixLoc.Loc("Riddle/BuffNone");
            }
            return string.Format(PhoenixLoc.Loc("Riddle/BuffYes"), count);
        }

        public static RiddleMatch CompareName(GDESkillData guess, GDESkillData target)
        {
            string a = GetSkillName(guess);
            string b = GetSkillName(target);
            if (a == b)
            {
                return RiddleMatch.Exact;
            }
            if (ShareNamePart(a, b))
            {
                return RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareOwner(GDESkillData guess, GDESkillData target)
        {
            if (NormalizeOwnerKey(guess) == NormalizeOwnerKey(target))
            {
                return RiddleMatch.Exact;
            }
            int ga = GetOwnerGender(guess);
            int gb = GetOwnerGender(target);
            if (ga >= 0 && ga == gb)
            {
                return RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        /// <summary>
        /// 0 男，1 女，-1 未知（无持有者等）。
        /// </summary>
        public static int GetOwnerGender(GDESkillData data)
        {
            string user = NormalizeOwnerKey(data);
            if (string.IsNullOrEmpty(user))
            {
                return -1;
            }
            if (user == "Lucy")
            {
                user = GDEItemKeys.Character_LucyC;
            }
            try
            {
                GDECharacterData ch = new GDECharacterData(user);
                if (ch != null && !string.IsNullOrEmpty(ch.name))
                {
                    return ch.Gender;
                }
            }
            catch
            {
            }
            return -1;
        }

        public static bool IsLucyCategorySkill(GDESkillData data)
        {
            if (data == null || data.Category == null)
            {
                return false;
            }
            string cat = data.Category.Key;
            return cat == "LucySkill" || cat == GDEItemKeys.SkillCategory_LucySkill;
        }

        public static string GetOwnerRoleKey(GDESkillData data)
        {
            string user = NormalizeOwnerKey(data);
            if (string.IsNullOrEmpty(user))
            {
                return "None";
            }
            if (user == "Lucy")
            {
                if (IsLucyCategorySkill(data))
                {
                    return "None";
                }
                user = GDEItemKeys.Character_LucyC;
            }
            try
            {
                GDECharacterData ch = new GDECharacterData(user);
                if (ch != null && ch.Role != null)
                {
                    string role = ch.Role.Key ?? "";
                    if (role.IndexOf("DPS", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return "DPS";
                    }
                    if (role.IndexOf("Support", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return "Support";
                    }
                    if (role.IndexOf("Tank", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return "Tank";
                    }
                    // 模组职业（Role_Mage 等）保留 GDE Key，对照时按 Key 相等判断
                    if (!string.IsNullOrEmpty(role))
                    {
                        return role;
                    }
                }
            }
            catch
            {
            }
            return "None";
        }

        public static string GetOwnerRoleName(GDESkillData data)
        {
            string key = GetOwnerRoleKey(data);
            if (key == "DPS" || key == "Support" || key == "Tank" || key == "None")
            {
                return PhoenixLoc.Loc("Riddle/Role/" + key);
            }
            return ResolveRoleNameFromLangSystem(key);
        }

        /// <summary>
        /// 用职业 GDE Key（如 Role_Mage）读各模组 LangSystem：System/Character/Role/{Key}。
        /// </summary>
        private static string ResolveRoleNameFromLangSystem(string roleKey)
        {
            if (string.IsNullOrEmpty(roleKey))
            {
                return PhoenixLoc.Loc("Riddle/Role/None");
            }
            string locKey = "System/Character/Role/" + roleKey;
            try
            {
                string i2 = I2.Loc.LocalizationManager.GetTranslation(locKey);
                if (IsResolvedLoc(i2, locKey))
                {
                    return i2;
                }
            }
            catch
            {
            }
            try
            {
                List<string> ids = ModManager.LoadedMods;
                if (ids == null || ids.Count == 0)
                {
                    ids = ModManager.AllModIDs;
                }
                if (ids != null)
                {
                    for (int i = 0; i < ids.Count; i++)
                    {
                        ModInfo mod = ModManager.getModInfo(ids[i]);
                        if (mod == null || mod.localizationInfo == null)
                        {
                            continue;
                        }
                        string text = mod.localizationInfo.SystemLocalizationUpdate(locKey);
                        if (IsResolvedLoc(text, locKey))
                        {
                            return text;
                        }
                    }
                }
            }
            catch
            {
            }
            return PhoenixLoc.Loc("Riddle/Role/None");
        }

        private static bool IsResolvedLoc(string text, string locKey)
        {
            return !string.IsNullOrEmpty(text) && text != locKey;
        }

        public static RiddleMatch CompareRole(GDESkillData guess, GDESkillData target)
        {
            if (GetOwnerRoleKey(guess) == GetOwnerRoleKey(target))
            {
                return RiddleMatch.Exact;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareCost(int guess, int target)
        {
            if (guess == target)
            {
                return RiddleMatch.Exact;
            }
            if (Math.Abs(guess - target) <= 1)
            {
                return RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareTarget(GDESkillData guess, GDESkillData target)
        {
            string a = NormalizeTargetKey(GetTargetKey(guess));
            string b = NormalizeTargetKey(GetTargetKey(target));
            if (a == b)
            {
                return RiddleMatch.Exact;
            }
            if (IsNoYellowTarget(a) || IsNoYellowTarget(b))
            {
                return RiddleMatch.None;
            }
            if (GetTargetFamily(a) == GetTargetFamily(b))
            {
                return RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareMultiplier(int guess, int target)
        {
            if (guess == target)
            {
                return RiddleMatch.Exact;
            }
            if (Math.Abs(guess - target) <= 50)
            {
                return RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareType(GDESkillData guess, GDESkillData target)
        {
            if (GetSkillTypeKey(guess) == GetSkillTypeKey(target))
            {
                return RiddleMatch.Exact;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareTiming(GDESkillData guess, GDESkillData target)
        {
            if (GetTimingKey(guess) == GetTimingKey(target))
            {
                return RiddleMatch.Exact;
            }
            return RiddleMatch.None;
        }

        public static RiddleMatch CompareBuff(int guess, int target)
        {
            bool ga = guess > 0;
            bool ta = target > 0;
            if (ga == ta)
            {
                return guess == target ? RiddleMatch.Exact : RiddleMatch.Close;
            }
            return RiddleMatch.None;
        }

        public static string Arrow(int guess, int target)
        {
            if (guess == target)
            {
                return "";
            }
            return guess > target ? " ↓" : " ↑";
        }

        public static Skill CreateTemp(string key)
        {
            BattleTeam team = BattleSystem.instance.AllyTeam;
            BattleChar lucy = team.LucyChar;
            return Skill.TempSkill(key, lucy, team);
        }

        public static Skill FindOrCreate(string key)
        {
            List<Skill> pool = CollectFightSkills();
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i].MySkill.KeyID == key)
                {
                    return pool[i];
                }
            }
            return CreateTemp(key);
        }

        public static void GiveSkillToOwner(string key)
        {
            if (string.IsNullOrEmpty(key) || BattleSystem.instance == null)
            {
                return;
            }

            GDESkillData data = new GDESkillData(key);
            BattleChar owner = FindOwner(data.User);
            if (owner == null)
            {
                List<BattleChar> alives = BattleSystem.instance.AllyTeam.AliveChars;
                if (alives.Count > 0)
                {
                    owner = alives[UnityEngine.Random.Range(0, alives.Count)];
                }
                else
                {
                    owner = BattleSystem.instance.AllyTeam.LucyChar;
                }
            }

            Skill gift = Skill.TempSkill(key, owner, owner.MyTeam);
            gift.ExtendedAdd(new SE_PhoenixGift());
            gift.isExcept = true;
            BattleSystem.instance.AllyTeam.Add(gift, true);
        }

        public static BattleChar FindOwner(string userKey)
        {
            if (string.IsNullOrEmpty(userKey) || BattleSystem.instance == null)
            {
                return null;
            }

            if (IsLucyUser(userKey) || IsLucyDrawUser(userKey))
            {
                return BattleSystem.instance.AllyTeam.LucyChar;
            }

            foreach (BattleChar c in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (c.Info.KeyData == userKey)
                {
                    return c;
                }
            }
            return null;
        }

        public static List<Skill> FilterExactlyOneMatch(IEnumerable<Skill> source, Skill reference)
        {
            List<Skill> list = new List<Skill>();
            if (source == null || reference == null)
            {
                return list;
            }
            foreach (Skill skill in source)
            {
                if (skill == null || skill == reference)
                {
                    continue;
                }
                if (ExactlyOneMatch(skill, reference))
                {
                    list.Add(skill);
                }
            }
            return list;
        }

        public static bool IsLucyUser(string user)
        {
            return user == "Lucy" || user == "LucyRare" || user == GDEItemKeys.Character_LucyC;
        }

        /// <summary>
        /// 露西抽牌技能：User 为 LucyDraw / LucyDraw3 等。
        /// </summary>
        public static bool IsLucyDrawUser(string user)
        {
            return !string.IsNullOrEmpty(user) && user.StartsWith("LucyDraw", StringComparison.Ordinal);
        }

        public static bool IsLucyDrawSkill(GDESkillData data)
        {
            if (data == null)
            {
                return false;
            }
            if (IsLucyDrawUser(GetOwnerKey(data)))
            {
                return true;
            }
            string key = data.KeyID ?? "";
            return key.IndexOf("_LucyDraw", StringComparison.OrdinalIgnoreCase) >= 0
                || key.IndexOf("LucyDraw", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string NormalizeOwnerKey(GDESkillData data)
        {
            if (data == null || GetSkillTypeKey(data) == "Public")
            {
                return "";
            }
            string user = GetOwnerKey(data);
            if (string.IsNullOrEmpty(user) || user == "null" || IsLucyDrawUser(user))
            {
                return "";
            }
            if (IsLucyUser(user))
            {
                return "Lucy";
            }
            return user;
        }

        public static string NormalizeTargetKey(string key)
        {
            if (string.IsNullOrEmpty(key) || key == "null" || key == "Misc")
            {
                return "Misc";
            }
            if (key == "all_allyorenemy")
            {
                return "all";
            }
            return key;
        }

        public static bool IsNoYellowTarget(string key)
        {
            string n = NormalizeTargetKey(key);
            return n == "Misc" || n == "skill" || n == "choiceskill";
        }

        /// <summary>
        /// 很急版只作猜对奖励，不进搜索下拉。
        /// </summary>
        private static bool IsHiddenFromSearch(GDESkillData data)
        {
            if (data == null)
            {
                return true;
            }
            if (!AllowModRiddle && IsModSkill(data))
            {
                return true;
            }
            string key = GetSkillKey(data);
            if (key == ModItemKeys.Skill_S_BossPhoenix_FindBread
                || key == ModItemKeys.Skill_S_BossPhoenix_ThrowBread)
            {
                return true;
            }
            return IsUrgentSkill(data);
        }

        private static bool IsUrgentSkill(GDESkillData data)
        {
            string name = GetSkillName(data);
            return !string.IsNullOrEmpty(name)
                && (name.IndexOf("很急", StringComparison.Ordinal) >= 0
                    || name.IndexOf("Urgent", StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("超急ぎ", StringComparison.Ordinal) >= 0
                    || name.IndexOf("급함", StringComparison.Ordinal) >= 0);
        }

        private static bool IsPhoenixBreadCard(string key)
        {
            return key == "S_Phoenix_10" || key == VanillaFindBread || key == VanillaThrowBread;
        }

        private static bool IsBannedTarget(GDESkillData data)
        {
            return IsBannedTarget(GetSkillKey(data));
        }

        private static bool IsBannedTarget(string key)
        {
            return key == ModItemKeys.Skill_S_BossPhoenix_0
                || key == ModItemKeys.Skill_S_BossPhoenix_1
                || key == ModItemKeys.Skill_S_BossPhoenix_2
                || key == ModItemKeys.Skill_S_BossPhoenix_FindBread
                || key == ModItemKeys.Skill_S_BossPhoenix_ThrowBread
                || key == VanillaFindBread
                || key == VanillaThrowBread
                || key == "S_Phoenix_10"
                || key == GDEItemKeys.Skill_S_Phoenix_Draw
                || key == GDEItemKeys.Skill_S_Phoenix_Draw_0
                || key == GDEItemKeys.Skill_S_Phoenix_Draw_1;
        }

        private static void AppendSkillByKey(List<GDESkillData> list, HashSet<string> seen, string key)
        {
            if (string.IsNullOrEmpty(key) || !seen.Add(key))
            {
                return;
            }
            try
            {
                GDESkillData data = new GDESkillData(key);
                if (data != null)
                {
                    list.Add(data);
                }
            }
            catch
            {
            }
        }

        private static void AppendCatalog(List<GDESkillData> list, HashSet<string> seen, List<GDESkillData> source)
        {
            if (source == null)
            {
                return;
            }
            for (int i = 0; i < source.Count; i++)
            {
                GDESkillData data = source[i];
                string skillKey = GetSkillKey(data);
                if (data == null || string.IsNullOrEmpty(skillKey) || !seen.Add(skillKey) || IsHiddenFromSearch(data))
                {
                    continue;
                }
                if (string.IsNullOrEmpty(GetSkillName(data)))
                {
                    continue;
                }
                list.Add(data);
            }
        }

        private static bool ShareNamePart(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            {
                return false;
            }
            if (SharePunctuation(a, b))
            {
                return true;
            }
            if (a.Contains(b) || b.Contains(a))
            {
                return a.Length >= 2 && b.Length >= 2;
            }
            int len = Math.Min(a.Length, b.Length);
            for (int n = 2; n <= len; n++)
            {
                for (int i = 0; i <= a.Length - n; i++)
                {
                    if (b.Contains(a.Substring(i, n)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool SharePunctuation(string a, string b)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (IsNamePunctuation(a[i]) && b.IndexOf(a[i]) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsNamePunctuation(char c)
        {
            if (char.IsPunctuation(c))
            {
                return true;
            }
            return "·～~《》〈〉、".IndexOf(c) >= 0;
        }

        private static string GetTargetFamily(string key)
        {
            string n = NormalizeTargetKey(key);
            if (n == "enemy" || n == "all_enemy" || n == "random_enemy")
            {
                return "enemy";
            }
            if (n == "ally" || n == "all_ally")
            {
                return "ally";
            }
            if (n == "all_onetarget" || n == "all")
            {
                return "any";
            }
            return n;
        }

        private static void AddRangeUnique(List<Skill> result, HashSet<string> seen, List<Skill> source)
        {
            if (source == null)
            {
                return;
            }
            for (int i = 0; i < source.Count; i++)
            {
                Skill skill = source[i];
                if (skill == null || skill.MySkill == null)
                {
                    continue;
                }
                if (seen.Add(skill.MySkill.KeyID))
                {
                    result.Add(skill);
                }
            }
        }

        private static void AddTempIfNew(List<Skill> result, HashSet<string> seen, string key, BattleTeam team)
        {
            if (string.IsNullOrEmpty(key) || !seen.Add(key))
            {
                return;
            }
            result.Add(Skill.TempSkill(key, team.LucyChar, team));
        }
    }
}
