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
using ChronoArkMod.ModData;
using HarmonyLib;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace VillageAlice
{
    public static class DreamLandHelper
    {
        // 「梦境留言」施放当回合禁止进入梦境的标记
        public static bool BlockDreamThisTurn = false;

        private static string _cachedDefaultName;
        private static string _cachedDefaultImagePath;
        private static Sprite _cachedDefaultSprite;
        private static Sprite _cachedDefaultHandSprite;
        private static bool _loadingDefaultSprite;

        public static bool IsFairytaleHidden(Skill skill)
        {
            if (BattleSystem.instance == null || skill == null || skill.Master == null)
            {
                return false;
            }
            if (skill.MySkill != null && skill.MySkill.KeyID == "S_FVAlice_Default")
            {
                return false;
            }
            return skill.ExtendedFind_DataName("SkillExtended_Fairytale") != null
                && !skill.Master.BuffFind("B_FVAlice_P_1", false);
        }

        public static string GetDefaultSkillName()
        {
            if (string.IsNullOrEmpty(_cachedDefaultName))
            {
                GDESkillData data = new GDESkillData("S_FVAlice_Default");
                _cachedDefaultName = data != null && !string.IsNullOrEmpty(data.Name) ? data.Name : "梦境缠绕";
            }
            return _cachedDefaultName;
        }

        public static string GetDefaultSkillImagePath()
        {
            if (string.IsNullOrEmpty(_cachedDefaultImagePath))
            {
                GDESkillData data = new GDESkillData("S_FVAlice_Default");
                if (data != null)
                {
                    _cachedDefaultImagePath = data.Image_0_Path;
                }
            }
            return _cachedDefaultImagePath;
        }

        public static Sprite GetDefaultSkillSprite()
        {
            if (_cachedDefaultSprite != null)
            {
                return _cachedDefaultSprite;
            }

            if (!_loadingDefaultSprite)
            {
                string path = GetDefaultSkillImagePath();
                if (!string.IsNullOrEmpty(path))
                {
                    _loadingDefaultSprite = true;
                    AsyncOperationHandle<Sprite> handle = Addressables.LoadAssetAsync<Sprite>(path);
                    handle.Completed += delegate (AsyncOperationHandle<Sprite> h)
                    {
                        try
                        {
                            if (h.Result != null)
                            {
                                _cachedDefaultSprite = h.Result;
                            }
                        }
                        catch
                        {
                        }
                        finally
                        {
                            _loadingDefaultSprite = false;
                        }
                    };
                }
            }

            return _cachedDefaultSprite;
        }

        // 将 S_FVAlice_Default 的卡图裁剪为原版手牌按钮标准格式（440x280 画布，仅中央 412x82 区域不透明，其余透明防溢出）
        public static Sprite GetDefaultHandSprite()
        {
            if (_cachedDefaultHandSprite != null)
            {
                return _cachedDefaultHandSprite;
            }

            Sprite src = GetDefaultSkillSprite();
            if (src == null || src.texture == null)
            {
                return null;
            }

            _cachedDefaultHandSprite = BuildCroppedHandButtonSprite(src);
            return _cachedDefaultHandSprite;
        }

        private static Sprite BuildCroppedHandButtonSprite(Sprite src)
        {
            const int canvasW = 440;
            const int canvasH = 280;
            // 原版 Image_1 有效像素区：x ∈ [13, 424] (宽 412)，y ∈ [99, 180] (高 82)
            const int cropMinX = 13;
            const int cropMaxX = 424;
            const int cropMinY = 99;
            const int cropMaxY = 180;

            Texture srcTex = src.texture;
            int texW = srcTex.width;
            int texH = srcTex.height;

            // 通过临时 RenderTexture 读取像素，兼容 AssetBundle 中不可读/压缩纹理
            RenderTexture rt = RenderTexture.GetTemporary(texW, texH, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            RenderTexture prevRt = RenderTexture.active;
            Texture2D readable = null;
            try
            {
                Graphics.Blit(srcTex, rt);
                RenderTexture.active = rt;
                readable = new Texture2D(texW, texH, TextureFormat.RGBA32, false);
                readable.ReadPixels(new Rect(0, 0, texW, texH), 0, 0);
                readable.Apply(false, false);
            }
            finally
            {
                RenderTexture.active = prevRt;
                RenderTexture.ReleaseTemporary(rt);
            }

            Rect srcRect = src.rect;
            float srcW = srcRect.width;
            float srcH = srcRect.height;

            // 等比覆盖 440x280，不拉伸变形
            float scale = Mathf.Max(canvasW / srcW, canvasH / srcH);
            float viewWInSrc = canvasW / scale;
            float viewHInSrc = canvasH / scale;
            float originX = srcRect.x + (srcW - viewWInSrc) * 0.5f;
            // 略微偏上取景（0.58），让人物上半身/头部落在手牌条中央
            float originY = srcRect.y + (srcH - viewHInSrc) * 0.58f;

            Texture2D outTex = new Texture2D(canvasW, canvasH, TextureFormat.RGBA32, false);
            outTex.wrapMode = TextureWrapMode.Clamp;
            outTex.filterMode = FilterMode.Bilinear;
            outTex.hideFlags = HideFlags.HideAndDontSave;

            Color[] pixels = new Color[canvasW * canvasH];
            for (int y = cropMinY; y <= cropMaxY; y++)
            {
                float sy = originY + (y / (float)(canvasH - 1)) * viewHInSrc;
                float v = Mathf.Clamp01(sy / texH);
                int rowOffset = y * canvasW;
                for (int x = cropMinX; x <= cropMaxX; x++)
                {
                    float sx = originX + (x / (float)(canvasW - 1)) * viewWInSrc;
                    float u = Mathf.Clamp01(sx / texW);
                    pixels[rowOffset + x] = readable.GetPixelBilinear(u, v);
                }
            }

            outTex.SetPixels(pixels);
            outTex.Apply(false, true);
            UnityEngine.Object.Destroy(readable);

            Sprite result = Sprite.Create(outTex, new Rect(0f, 0f, canvasW, canvasH), new Vector2(0.5f, 0.5f), src.pixelsPerUnit);
            result.hideFlags = HideFlags.HideAndDontSave;
            return result;
        }
    }

    // 挂载在 SkillButton 上，用于真实替换童话隐藏技能的卡名与卡图，防止通过反复按 Tab 或遮罩闪烁透视明文
    public class FairytaleButtonMask : MonoBehaviour
    {
        private bool _isHiddenApplied;
        private Skill _trackedSkill;
        private GameObject _glitchObj;

        public void Sync(SkillButton btn, bool forceRefresh = false)
        {
            if (btn == null || btn.Myskill == null)
            {
                CleanupGlitch();
                _isHiddenApplied = false;
                _trackedSkill = null;
                return;
            }

            bool shouldHide = !btn.CharStatView && DreamLandHelper.IsFairytaleHidden(btn.Myskill);
            bool skillChanged = _trackedSkill != btn.Myskill;

            if (shouldHide)
            {
                if (btn.Name != null)
                {
                    btn.Name.text = DreamLandHelper.GetDefaultSkillName();
                    btn.Name.color = Color.white;
                }

                if (btn.SkillImage != null)
                {
                    Sprite defaultSprite = btn.IsUseBig
                        ? DreamLandHelper.GetDefaultSkillSprite()
                        : DreamLandHelper.GetDefaultHandSprite();
                    if (defaultSprite != null)
                    {
                        if (!btn.SkillImage.enabled)
                        {
                            btn.SkillImage.enabled = true;
                        }
                        if (btn.SkillImage.sprite != defaultSprite)
                        {
                            btn.SkillImage.sprite = defaultSprite;
                        }
                    }
                    else
                    {
                        // 首次异步加载占位图期间暂隐卡图，防止 1 帧闪出真实卡面
                        btn.SkillImage.enabled = false;
                    }
                }

                // 挂载故障遮罩作为视觉装饰；当按钮切换或特效缺失时自动补挂
                if (_glitchObj == null)
                {
                    UnityEngine.Object prefab = Resources.Load("StoryGlitch/GlitchSkillEffect");
                    if (prefab != null)
                    {
                        _glitchObj = UnityEngine.Object.Instantiate(prefab, btn.transform) as GameObject;
                    }
                }

                _isHiddenApplied = true;
                _trackedSkill = btn.Myskill;
            }
            else
            {
                if (_isHiddenApplied || (skillChanged && _glitchObj != null))
                {
                    CleanupGlitch();
                    if (btn.SkillImage != null && !btn.SkillImage.enabled)
                    {
                        btn.SkillImage.enabled = true;
                    }
                    if (_isHiddenApplied && !forceRefresh)
                    {
                        RestoreSkillVisual(btn);
                    }
                }
                _isHiddenApplied = false;
                _trackedSkill = btn.Myskill;
            }
        }

        private void RestoreSkillVisual(SkillButton btn)
        {
            if (btn == null || btn.Myskill == null || btn.Myskill.MySkill == null)
            {
                return;
            }

            Skill skill = btn.Myskill;
            if (btn.Name != null)
            {
                btn.Name.text = skill.MySkill.Name;
                btn.Name.color = Color.white;
                if (skill.Enforce)
                {
                    btn.Name.text += "+";
                    btn.Name.color = SkillButton.EnforceColor;
                    btn.Name.fontSharedMaterial = btn.EnforceMaterial;
                }
                else if (skill.Enforce_Weak || skill.Enforce_CantUse)
                {
                    btn.Name.color = SkillButton.EnforceWeakColor;
                }
            }

            if (btn.SkillImage != null && skill.Master != null && skill.Master.Info != null)
            {
                string img0 = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 0);
                string img1 = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 1);
                if (img0.IsEmpty())
                {
                    img0 = skill.Image_Skill;
                }
                if (img1.IsEmpty())
                {
                    img1 = skill.Image_Button;
                }

                if (btn.IsUseBig)
                {
                    if (!string.IsNullOrEmpty(img0))
                    {
                        AddressableLoadManager.LoadAsyncAction(img0, AddressableLoadManager.ManageType.Stage, btn.SkillImage);
                    }
                    else
                    {
                        btn.SkillImage.sprite = btn.DefaultSkillSprite;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(img1))
                    {
                        AddressableLoadManager.LoadAsyncAction(img1, AddressableLoadManager.ManageType.Stage, btn.SkillImage);
                    }
                    else
                    {
                        btn.SkillImage.sprite = btn.DefaultSkillSprite_button;
                    }
                }
            }
        }

        private void CleanupGlitch()
        {
            if (_glitchObj != null)
            {
                UnityEngine.Object.Destroy(_glitchObj);
                _glitchObj = null;
            }
        }

        private void OnDestroy()
        {
            CleanupGlitch();
        }
    }

    // 在入口层替换 Tooltip 的 SkillData，彻底封死 PlusSkillView(LeftShift) 与描述泄露
    [HarmonyPatch(typeof(ToolTipWindow), nameof(ToolTipWindow.SkillToolTip))]
    class ToolTipWindow_SkillToolTip_Patch
    {
        [HarmonyPrefix]
        static void Prefix(ref Skill SkillData)
        {
            if (DreamLandHelper.IsFairytaleHidden(SkillData))
            {
                BattleChar master = SkillData.Master;
                SkillData = Skill.TempSkill("S_FVAlice_Default", master, master.MyTeam);
            }
        }
    }

    // 兜底：若存在直接调用 SkillToolTip.Input 的路径，同步替换 Skill 与 skillvalues.SkillData
    [HarmonyPatch(typeof(SkillToolTip), nameof(SkillToolTip.Input))]
    class SkillToolTip_Patch
    {
        [HarmonyPrefix]
        static bool InputPrefix(SkillToolTip __instance, ref Skill Skill, Stat _stat, ref ToolTipWindow.SkillTooltipValues skillvalues, bool View = false, SkillPrefab sp = null)
        {
            if (DreamLandHelper.IsFairytaleHidden(Skill))
            {
                BattleChar master = Skill.Master;
                Skill tmpSkill = Skill.TempSkill("S_FVAlice_Default", master, master.MyTeam);
                Skill = tmpSkill;
                skillvalues.SkillData = tmpSkill;
            }
            return true;
        }
    }

    // 童话技能在[现实]中无法看见右上角目标伤害/命中预览
    [HarmonyPatch(typeof(SkillTargetTooltip), nameof(SkillTargetTooltip.InputInfo))]
    class SkillTargetTooltip_Patch
    {
        [HarmonyPrefix]
        static bool InputInfoPrefix(SkillTargetTooltip __instance, BattleChar bc, ref Skill useskill)
        {
            if (DreamLandHelper.IsFairytaleHidden(useskill))
            {
                BattleChar master = useskill.Master;
                useskill = Skill.TempSkill("S_FVAlice_Default", master, master.MyTeam);
            }
            return true;
        }
    }

    // 手牌按钮显示补丁：真实替换隐藏技能卡名与卡图，且屏蔽悬停时的倒计时行动条泄密（保留法力值消耗显示）
    [HarmonyPatch(typeof(SkillButton))]
    class SkillButton_Fairytale_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(SkillButton.InputData))]
        static void InputDataPostfix(SkillButton __instance)
        {
            if (__instance == null || __instance.Myskill == null)
            {
                return;
            }
            if (!__instance.CharStatView && DreamLandHelper.IsFairytaleHidden(__instance.Myskill))
            {
                FairytaleButtonMask mask = __instance.GetComponent<FairytaleButtonMask>();
                if (mask == null)
                {
                    mask = __instance.gameObject.AddComponent<FairytaleButtonMask>();
                }
                mask.Sync(__instance, true);
            }
            else
            {
                FairytaleButtonMask mask = __instance.GetComponent<FairytaleButtonMask>();
                if (mask != null)
                {
                    mask.Sync(__instance, true);
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(SkillButton.Update))]
        static void UpdatePostfix(SkillButton __instance)
        {
            if (__instance == null || __instance.Myskill == null)
            {
                return;
            }

            FairytaleButtonMask mask = __instance.GetComponent<FairytaleButtonMask>();
            if (!__instance.CharStatView && DreamLandHelper.IsFairytaleHidden(__instance.Myskill))
            {
                if (mask == null)
                {
                    mask = __instance.gameObject.AddComponent<FairytaleButtonMask>();
                }
                mask.Sync(__instance, false);
            }
            else if (mask != null)
            {
                mask.Sync(__instance, false);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(SkillButton.OnPointerEnter), new Type[0])]
        static void OnPointerEnterPostfix(SkillButton __instance)
        {
            if (__instance != null && !__instance.CharStatView
                && DreamLandHelper.IsFairytaleHidden(__instance.Myskill)
                && BattleSystem.instance != null && BattleSystem.instance.ActWindow != null)
            {
                // 屏蔽倒计时技能悬停时的行动条预览，防止暴露「掉进兔子洞」
                BattleSystem.instance.ActWindow.CountSkillPointExit();
            }
        }
    }

    // 「梦境留言」：释放当回合内，被标记的技能目标无法被选中
    [HarmonyPatch(typeof(BattleSystem), nameof(BattleSystem.IsSelect))]
    class BattleSystem_IsSelect_Patch
    {
        [HarmonyPostfix]
        static void Postfix(BattleChar Target, Skill skill, ref bool __result)
        {
            if (!__result || Target == null)
            {
                return;
            }
            B_FVAlice_Rare_2_0 mark = Target.BuffReturn("B_FVAlice_Rare_2_0", false) as B_FVAlice_Rare_2_0;
            if (mark != null && mark.UntargetableThisTurn)
            {
                __result = false;
            }
        }
    }

    // 驱动挂载在弱化/痛苦减益上的 B_FVAlice_2_BuffEx 每回合造成混乱伤害（原版 Buff.TurnUpdate 不会调用 Buff_Ex.TurnUpdate）
    [HarmonyPatch(typeof(Buff), nameof(Buff.TurnUpdate))]
    class Buff_TurnUpdate_Patch
    {
        [HarmonyPrefix]
        static void Prefix(Buff __instance)
        {
            if (__instance == null || __instance.BuffIcon == null || !__instance.BuffIcon.activeInHierarchy)
            {
                return;
            }
            if (__instance.BChar == null || __instance.BChar.IsDead || __instance.StackNum <= 0)
            {
                return;
            }
            if (__instance.BuffExtended == null || __instance.BuffExtended.Count == 0)
            {
                return;
            }

            List<Buff_Ex> list = new List<Buff_Ex>(__instance.BuffExtended);
            foreach (Buff_Ex ex in list)
            {
                B_FVAlice_2_BuffEx stampEx = ex as B_FVAlice_2_BuffEx;
                if (stampEx != null)
                {
                    stampEx.TriggerChaosTick();
                }
            }
        }
    }
}
