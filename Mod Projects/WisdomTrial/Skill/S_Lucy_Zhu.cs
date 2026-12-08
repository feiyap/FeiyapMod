using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DarkTonic.MasterAudio;
using GameDataEditor;
using HarmonyLib;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace WisdomTrial
{
    /// <summary>
    /// 猪露西专属初始技能：哼唧！
    /// 抽到时立即释放；抽取 3 个技能；浑圆将在本回合接管你的出牌阶段。
    /// </summary>
    public class S_Lucy_Zhu : Skill_Extended
    {
        private bool autoCastQueued;

        protected virtual int RestoreMana
        {
            get { return 0; }
        }

        public override IEnumerator DrawAction()
        {
            if (!this.autoCastQueued && BattleSystem.instance != null && !BattleSystem.instance.BattleEndBool && this.MySkill != null)
            {
                this.autoCastQueued = true;
                BattleSystem.DelayInput(this.AutoCastOnDraw());
            }

            return base.DrawAction();
        }

        private IEnumerator AutoCastOnDraw()
        {
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.BattleEndBool || this.MySkill == null || battle.AllyTeam == null)
            {
                yield break;
            }

            if (!battle.AllyTeam.Skills.Contains(this.MySkill) || this.MySkill.MyButton == null)
            {
                yield break;
            }

            yield return battle.StartCoroutine(battle.ForceAction(this.MySkill, null, true, false, true, null));
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem battle = BattleSystem.instance;
            if (battle == null || battle.AllyTeam == null)
            {
                return;
            }

            battle.AllyTeam.Draw(3);
            if (this.RestoreMana > 0)
            {
                battle.AllyTeam.AP += this.RestoreMana;
            }

            WisdomTrialRuntime.TriggerPigTakeover();
        }
    }

    /// <summary>
    /// 泉水事件升级版：哼唧！+
    /// 抽到时立即释放；抽取 3 个技能，恢复 3 点法力值；浑圆将在本回合接管你的出牌阶段。
    /// </summary>
    public class S_Lucy_Zhu_Plus : S_Lucy_Zhu
    {
        protected override int RestoreMana
        {
            get { return 3; }
        }
    }

    /// <summary>
    /// 猪露西初始技能的解锁校验、开局选技能界面及忘却之泉事件接入。
    /// </summary>
    public static class ZhuLucyStarterSkill
    {
        private const int FountainPigIndex = 3;

        private static readonly FieldInfo CharSelectSkillWindowField = AccessTools.Field(typeof(CharSelectMainUIV2), "_skillSelectWindow");

        private static readonly MethodInfo CharSelectCoApplyMethod = AccessTools.Method(typeof(CharSelectMainUIV2), "Co_Apply");

        private static readonly FieldInfo SelectWindowLayoutsField = AccessTools.Field(typeof(SkinSkillSelectWindow), "Layouts");

        private static bool bypassFountainDetect;

        private static bool HasVanillaDlcStarterSkill()
        {
            return CharacterSkinData.SteamDLCCheck(2780000u) || CharacterSkinData.SteamDLCCheck(3193720u);
        }

        private static void SanitizeLockedSelection()
        {
            if (SaveManager.NowData != null
                && SaveManager.NowData._lucyBasicSkillKey == ModItemKeys.Skill_S_Lucy_Zhu
                && !ZhuLucy.IsUnlocked())
            {
                SaveManager.NowData._lucyBasicSkillKey = GDEItemKeys.Skill_S_Lucy_0;
            }
        }

        /// <summary>
        /// 无泳装/赌场 DLC 但已解锁猪露西时，先打开初始技能选择窗，再把玩家选择结果交回原版 Co_Apply。
        /// </summary>
        private static IEnumerator OpenPigSkillSelectThenApply(CharSelectMainUIV2 ui)
        {
            GameObject window = UIManager.InstantiateActiveAddressable(
                "Assets/UI/CharacterSkinUI/SkinSkillSelectWindow.prefab",
                AddressableLoadManager.ManageType.Stage);
            if (CharSelectSkillWindowField != null)
            {
                CharSelectSkillWindowField.SetValue(ui, window);
            }

            yield return new WaitUntil(() => window == null);

            if (CharSelectSkillWindowField != null)
            {
                CharSelectSkillWindowField.SetValue(ui, null);
            }

            string chosen = SaveManager.NowData != null ? SaveManager.NowData._lucyBasicSkillKey : GDEItemKeys.Skill_S_Lucy_0;
            if (CharSelectCoApplyMethod == null)
            {
                yield break;
            }

            IEnumerator original = CharSelectCoApplyMethod.Invoke(ui, null) as IEnumerator;
            if (original == null)
            {
                yield break;
            }

            // 原版 Co_Apply 第一步在无 DLC 分支里会把 _lucyBasicSkillKey 重置为 S_Lucy_0，推进该步后立即还原为玩家刚选好的键。
            if (original.MoveNext())
            {
                if (SaveManager.NowData != null && !string.IsNullOrEmpty(chosen))
                {
                    SaveManager.NowData._lucyBasicSkillKey = chosen;
                }

                yield return original.Current;
                while (original.MoveNext())
                {
                    yield return original.Current;
                }
            }
        }

        [HarmonyPatch(typeof(CharSelectMainUIV2), "Apply")]
        public static class CharSelectApplyPatch
        {
            public static bool Prefix(CharSelectMainUIV2 __instance)
            {
                SanitizeLockedSelection();
                if (__instance == null || !__instance.ApplyOn)
                {
                    return true;
                }

                GameObject currentWindow = CharSelectSkillWindowField != null
                    ? CharSelectSkillWindowField.GetValue(__instance) as GameObject
                    : null;
                if (currentWindow != null)
                {
                    return true;
                }

                if (ZhuLucy.IsUnlocked() && !HasVanillaDlcStarterSkill())
                {
                    __instance.StartCoroutine(OpenPigSkillSelectThenApply(__instance));
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(StartPartySelect), "Apply")]
        public static class StartPartySelectApplyPatch
        {
            public static void Prefix()
            {
                SanitizeLockedSelection();
            }
        }

        [HarmonyPatch(typeof(StartPartySelect), "SpecialApply")]
        public static class StartPartySelectSpecialApplyPatch
        {
            public static void Prefix()
            {
                SanitizeLockedSelection();
            }
        }

        [HarmonyPatch(typeof(SkinSkillSelectWindow), "Start")]
        public static class SkinSkillSelectWindowStartPatch
        {
            public static void Postfix(SkinSkillSelectWindow __instance)
            {
                SanitizeLockedSelection();
                if (__instance == null || !ZhuLucy.IsUnlocked() || __instance._skinSkillElement == null || __instance._align == null)
                {
                    return;
                }

                for (int i = 0; i < __instance._allSkills.Count; i++)
                {
                    if (__instance._allSkills[i] != null && __instance._allSkills[i]._data != null && __instance._allSkills[i]._data.Key == ModItemKeys.Skill_S_Lucy_Zhu)
                    {
                        return;
                    }
                }

                SkinSkillElement element = UnityEngine.Object.Instantiate(__instance._skinSkillElement, __instance._align).GetComponent<SkinSkillElement>();
                if (element == null)
                {
                    return;
                }

                element.Main = __instance;
                element.Init(ModItemKeys.Skill_S_Lucy_Zhu);
                element.gameObject.name = "ZhuLucy";
                __instance._allSkills.Add(element);

                if (SelectWindowLayoutsField != null)
                {
                    Dictionary<string, PadLayout> layouts = SelectWindowLayoutsField.GetValue(__instance) as Dictionary<string, PadLayout>;
                    if (layouts != null && layouts.TryGetValue("SkillLayout", out PadLayout skillLayout) && skillLayout != null && skillLayout.Targets != null)
                    {
                        RectTransform rect = element.GetComponent<RectTransform>();
                        if (rect != null && !skillLayout.Targets.Contains(rect))
                        {
                            skillLayout.Targets.Add(rect);
                        }
                    }
                }

                if (SaveManager.NowData != null && SaveManager.NowData._lucyBasicSkillKey == ModItemKeys.Skill_S_Lucy_Zhu)
                {
                    element.Click();
                }

                AdjustSelectWindowLayout(__instance);
            }
        }

        /// <summary>
        /// 原版选择窗按最多 3 个技能固定尺寸排版；超过 3 个时自动拉高外框并调整上下元素间距，避免第 4 项与确认按钮重叠。
        /// </summary>
        private static void AdjustSelectWindowLayout(SkinSkillSelectWindow window)
        {
            if (window == null || window._allSkills == null || window._allSkills.Count <= 3 || window._align == null)
            {
                return;
            }

            RectTransform alignRect = window._align as RectTransform;
            RectTransform applyRect = window.Btn_Apply != null ? window.Btn_Apply.transform as RectTransform : null;
            if (alignRect == null)
            {
                return;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(alignRect);

            int extraCount = window._allSkills.Count - 3;
            VerticalLayoutGroup vlg = alignRect.GetComponent<VerticalLayoutGroup>();
            float itemHeight = 64f;
            RectTransform firstItem = window._allSkills[0] != null ? window._allSkills[0].transform as RectTransform : null;
            if (firstItem != null && firstItem.rect.height > 10f)
            {
                itemHeight = firstItem.rect.height;
            }

            float spacing = vlg != null ? vlg.spacing : 24f;
            float extraHeight = extraCount * (itemHeight + spacing);

            RectTransform container = FindWindowContainer(alignRect, applyRect);
            if (container != null && Mathf.Abs(container.anchorMax.y - container.anchorMin.y) < 0.01f && container.rect.height < 950f)
            {
                float half = extraHeight * 0.5f;
                container.sizeDelta = new Vector2(container.sizeDelta.x, container.sizeDelta.y + extraHeight);

                RectTransform alignChild = FindDirectChildOf(alignRect, container);
                float alignY = alignChild != null ? alignChild.anchoredPosition.y : 0f;

                for (int i = 0; i < container.childCount; i++)
                {
                    RectTransform child = container.GetChild(i) as RectTransform;
                    if (child == null)
                    {
                        continue;
                    }

                    // 已经上下拉伸铺满的背景框随 container 自动缩放，无需手动位移。
                    if (child.anchorMax.y - child.anchorMin.y > 0.5f)
                    {
                        continue;
                    }

                    // 顶部锚定或底部锚定的元素会随 container 拉高自动贴边移动，只需处理居中锚定元素。
                    if (child.anchorMin.y > 0.7f || child.anchorMax.y < 0.3f)
                    {
                        continue;
                    }

                    if (child == alignChild)
                    {
                        if (alignRect == alignChild)
                        {
                            alignRect.sizeDelta = new Vector2(alignRect.sizeDelta.x, alignRect.sizeDelta.y + extraHeight);
                        }

                        if (child.pivot.y > 0.75f)
                        {
                            child.anchoredPosition += new Vector2(0f, half);
                        }
                        else if (child.pivot.y < 0.25f)
                        {
                            child.anchoredPosition -= new Vector2(0f, half);
                        }
                    }
                    else if (child.anchoredPosition.y > alignY)
                    {
                        child.anchoredPosition += new Vector2(0f, half);
                    }
                    else
                    {
                        child.anchoredPosition -= new Vector2(0f, half);
                    }
                }
            }
            else if (applyRect != null)
            {
                // 兜底：若外框是全屏拉伸容器，则收紧列表间距并下移确认按钮。
                if (vlg != null && vlg.spacing > 12f)
                {
                    vlg.spacing = Mathf.Max(12f, vlg.spacing - 10f);
                }

                applyRect.anchoredPosition -= new Vector2(0f, extraHeight * 0.6f);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(alignRect);
            Canvas.ForceUpdateCanvases();

            // 最终世界坐标安全校验：若最后一项底边与确认按钮顶边仍过近，继续把确认按钮下移并同步扩高外框。
            RectTransform lastItem = window._allSkills[window._allSkills.Count - 1] != null
                ? window._allSkills[window._allSkills.Count - 1].transform as RectTransform
                : null;
            if (lastItem != null && applyRect != null)
            {
                Vector3[] lastCorners = new Vector3[4];
                Vector3[] btnCorners = new Vector3[4];
                lastItem.GetWorldCorners(lastCorners);
                applyRect.GetWorldCorners(btnCorners);
                float lastBottom = lastCorners[0].y;
                float btnTop = btnCorners[1].y;
                float worldPerLocal = Mathf.Max(0.0001f, applyRect.lossyScale.y);
                float minGapWorld = 24f * worldPerLocal;
                if (btnTop + minGapWorld > lastBottom)
                {
                    float pushLocal = (btnTop + minGapWorld - lastBottom) / worldPerLocal;
                    RectTransform btnRoot = container != null ? FindDirectChildOf(applyRect, container) : applyRect;
                    if (btnRoot != null)
                    {
                        btnRoot.anchoredPosition -= new Vector2(0f, pushLocal);
                    }

                    if (container != null && Mathf.Abs(container.anchorMax.y - container.anchorMin.y) < 0.01f && container.rect.height < 1000f)
                    {
                        container.sizeDelta = new Vector2(container.sizeDelta.x, container.sizeDelta.y + pushLocal);
                    }
                }
            }
        }

        private static RectTransform FindWindowContainer(RectTransform alignRect, RectTransform applyRect)
        {
            if (alignRect == null)
            {
                return null;
            }

            if (applyRect == null)
            {
                return alignRect.parent as RectTransform;
            }

            Transform p = alignRect.parent;
            while (p != null)
            {
                if (applyRect.IsChildOf(p))
                {
                    return p as RectTransform;
                }

                p = p.parent;
            }

            return alignRect.parent as RectTransform;
        }

        private static RectTransform FindDirectChildOf(Transform descendant, Transform ancestor)
        {
            Transform cur = descendant;
            while (cur != null && cur.parent != ancestor)
            {
                cur = cur.parent;
            }

            return cur as RectTransform;
        }

        [HarmonyPatch(typeof(RE_FountainOblivion), "LucySkillDetect")]
        public static class FountainDetectPatch
        {
            public static bool Prefix(ref int __result)
            {
                if (bypassFountainDetect)
                {
                    return true;
                }

                if (PlayData.TSavedata != null && PlayData.TSavedata.LucySkills != null
                    && PlayData.TSavedata.LucySkills.Contains(ModItemKeys.Skill_S_Lucy_Zhu))
                {
                    __result = FountainPigIndex;
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(RE_FountainOblivion), "RemoveLucySkill")]
        public static class FountainRemovePatch
        {
            public static bool Prefix(ref int __result)
            {
                if (PlayData.TSavedata != null && PlayData.TSavedata.LucySkills != null)
                {
                    int index = PlayData.TSavedata.LucySkills.IndexOf(ModItemKeys.Skill_S_Lucy_Zhu);
                    if (index >= 0)
                    {
                        PlayData.TSavedata.LucySkills.RemoveAt(index);
                        __result = FountainPigIndex;
                        return false;
                    }
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(RE_FountainOblivion), "ButtonTextChange")]
        public static class FountainButtonTextPatch
        {
            public static void Prefix(RE_FountainOblivion __instance, ref string ButtonText)
            {
                if (__instance == null || __instance.LucySkillDetect() != FountainPigIndex)
                {
                    return;
                }

                string skillName = new GDESkillData(ModItemKeys.Skill_S_Lucy_Zhu).Name;
                if (!string.IsNullOrEmpty(ButtonText))
                {
                    ButtonText = ButtonText.Replace("&a", skillName);
                }

                // 让原版 switch 走 case 0 正常执行 base.ButtonTextChange（含 SaveButtonState 与 LayoutUpdate）。
                bypassFountainDetect = true;
            }

            public static void Finalizer()
            {
                bypassFountainDetect = false;
            }
        }

        [HarmonyPatch(typeof(RE_FountainOblivion), "MainEvent")]
        public static class FountainUpgradePatch
        {
            public static bool Prefix(RE_FountainOblivion __instance, int Num, int button_index)
            {
                if (__instance == null || Num != 10 || __instance.LucySkillDetect() != FountainPigIndex)
                {
                    return true;
                }

                if (PlayData.Gold < 300)
                {
                    EffectView.SimpleTextout(__instance.MyUI.ButtonList[button_index].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
                    return false;
                }

                PlayData.Gold -= 300;
                __instance.RemoveLucySkill();
                List<Skill> list = new List<Skill>
                {
                    Skill.TempSkill(ModItemKeys.Skill_S_Lucy_Zhu_Plus, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill()
                };
                SelectSkillList.NewSelectSkillList(
                    back: false,
                    ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect,
                    list,
                    delegate(SkillButton skill)
                    {
                        PlayData.TSavedata.LucySkills.Add(skill.Myskill.MySkill.KeyID);
                    },
                    ManaView: true,
                    HideButtonView: true,
                    IsShowMySkill: true);

                __instance.ChangeDesc(__instance.Orderstrings[7], true);
                MasterAudio.PlaySound("WaterSpell");
                __instance.EventDisable();
                return false;
            }
        }
    }
}
