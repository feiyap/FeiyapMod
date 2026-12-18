using UnityEngine;
using UnityEngine.UI;
using TMPro;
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
    /// 通用费用增减扩展（仅本战有效）
    /// </summary>
    public class SE_Morichika_CostDelta : Skill_Extended
    {
        public int Delta;
        public bool RemoveAfterUse;

        public SE_Morichika_CostDelta()
        {
        }

        public SE_Morichika_CostDelta(int delta, bool removeAfterUse = false)
        {
            this.Delta = delta;
            this.RemoveAfterUse = removeAfterUse;
        }

        public override void Init()
        {
            base.Init();
            this.APChange = this.Delta;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.RemoveAfterUse)
            {
                this.SelfDestroy();
            }
        }
    }

    /// <summary>
    /// 通用将费用变为 0 的技能扩展
    /// </summary>
    public class SE_Morichika_SetZeroCost : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.APChange = -99;
        }
    }

    /// <summary>
    /// 再利用
    /// 展示背包中的所有卷轴。选择并消耗其中 1 个卷轴（能够触发被动“知足不辱的旧货店”的效果），并生成对应效果。
    /// </summary>
    public class S_Morichika_Rare_1 : Skill_Extended
    {
        public static SelectItemUI ActiveRecycleUI;

        private static readonly Dictionary<string, string> RecycleTooltipMap = new Dictionary<string, string>
        {
            { GDEItemKeys.Item_Scroll_Scroll_Enchant, "在本场战斗中，使所有手中的技能获得随机强化。" },
            { GDEItemKeys.Item_Scroll_Scroll_Identify, "对所有敌人施加 1 层“鉴识眼”。" },
            { GDEItemKeys.Item_Scroll_Scroll_Item, "立即获得 1 个药草和药丸，并在战斗奖励中添加 300 金币。" },
            { GDEItemKeys.Item_Scroll_Scroll_Mapping, "展示牌库中的所有技能。选择其中 2 个拿到手中。" },
            { GDEItemKeys.Item_Scroll_Scroll_Midas, "展示牌库中的所有技能。选择其中 1 个放逐。然后抽取 2 个技能。" },
            { GDEItemKeys.Item_Scroll_Scroll_Purification, "解除所有队友的减益效果，并施加持续 1 回合的“减益抵抗率+300%”。" },
            { GDEItemKeys.Item_Scroll_Scroll_Quick, "使所有手牌费用降低 1 点。" },
            { GDEItemKeys.Item_Scroll_Scroll_Teleport, "使所有调查员的固定能力变为可用状态，并降低 1 点费用。" },
            { GDEItemKeys.Item_Scroll_Scroll_Transfer, "抽取 2 个技能，并使它们的费用变为 0 。" },
            { GDEItemKeys.Item_Scroll_Scroll_Uncurse, "使所有队友获得随机诅咒增益。" },
            { GDEItemKeys.Item_Scroll_Scroll_Vitality, "随机生成 2 个露西稀有技能，并使它们的费用变为 0 。" }
        };

        private static string GetLocalizedRecycleScrollDesc(string scrollKey, string fallback)
        {
            string localized = null;
            if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Enchant) localized = ModLocalization.MorichikaRecycleScroll_Enchant;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Identify) localized = ModLocalization.MorichikaRecycleScroll_Identify;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Item) localized = ModLocalization.MorichikaRecycleScroll_Item;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Mapping) localized = ModLocalization.MorichikaRecycleScroll_Mapping;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Midas) localized = ModLocalization.MorichikaRecycleScroll_Midas;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Purification) localized = ModLocalization.MorichikaRecycleScroll_Purification;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Quick) localized = ModLocalization.MorichikaRecycleScroll_Quick;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Teleport) localized = ModLocalization.MorichikaRecycleScroll_Teleport;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Transfer) localized = ModLocalization.MorichikaRecycleScroll_Transfer;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Uncurse) localized = ModLocalization.MorichikaRecycleScroll_Uncurse;
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Vitality) localized = ModLocalization.MorichikaRecycleScroll_Vitality;

            return string.IsNullOrEmpty(localized) ? fallback : localized;
        }

        public static bool TryGetRecycleTooltip(string scrollKey, out string desc)
        {
            if (!string.IsNullOrEmpty(scrollKey) && RecycleTooltipMap.TryGetValue(scrollKey, out string fallback))
            {
                desc = GetLocalizedRecycleScrollDesc(scrollKey, fallback);
                return true;
            }
            desc = null;
            return false;
        }

        private static readonly string[] CurseBuffKeys = new string[]
        {
            "B_Morichika_Curse_0",
            "B_Morichika_Curse_1",
            "B_Morichika_Curse_2",
            "B_Morichika_Curse_3",
            "B_Morichika_Curse_4",
            "B_Morichika_Curse_5"
        };

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (PartyInventory.InvenM == null || PartyInventory.InvenM.InventoryItems == null)
            {
                return;
            }

            List<ItemBase> scrolls = new List<ItemBase>();
            foreach (ItemBase item in PartyInventory.InvenM.InventoryItems)
            {
                if (item != null && item is Item_Scroll)
                {
                    scrolls.Add(item);
                }
            }

            if (scrolls.Count == 0)
            {
                return;
            }

            GameObject obj = UIManager.InstantiateActive(UIManager.inst.SelectItemUI);
            SelectItemUI selectUI = obj.GetComponent<SelectItemUI>();
            ActiveRecycleUI = selectUI;
            selectUI.Init(scrolls, new RandomItemBtn.SelectItemClickDel(this.OnScrollSelected), true);
            selectUI.BackButtonFunc = delegate (UI ui)
            {
                ActiveRecycleUI = null;
                ToolTipWindow.ToolTipDestroy();
                if (ui != null)
                {
                    ui.SelfDestroy();
                }
            };

            if (selectUI.BackButton != null)
            {
                selectUI.BackButton.SetActive(true);
                foreach (Localize loc in selectUI.BackButton.GetComponentsInChildren<Localize>(true))
                {
                    loc.enabled = false;
                }
                foreach (TextMeshProUGUI tmp in selectUI.BackButton.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    tmp.text = ModLocalization.MorichikaDoNothing;
                }
                foreach (Text txt in selectUI.BackButton.GetComponentsInChildren<Text>(true))
                {
                    txt.text = ModLocalization.MorichikaDoNothing;
                }
                Button backBtn = selectUI.BackButton.GetComponentInChildren<Button>(true);
                if (backBtn != null)
                {
                    backBtn.onClick.RemoveAllListeners();
                    backBtn.onClick.AddListener(delegate ()
                    {
                        ActiveRecycleUI = null;
                        ToolTipWindow.ToolTipDestroy();
                        selectUI.SelfDestroy();
                    });
                }
            }
        }

        private void OnScrollSelected(ItemBase selected)
        {
            ActiveRecycleUI = null;
            if (selected == null || BattleSystem.instance == null)
            {
                return;
            }

            string key = selected.itemkey;
            PartyInventory.InvenM.DelItem(key, 1);
            this.TriggerScrollUsePassive(key);
            this.ApplyScrollEffect(key);
        }

        private void TriggerScrollUsePassive(string scrollKey)
        {
            if (PlayData.TSavedata != null && !PlayData.TSavedata.IdentifyItems.Contains(scrollKey))
            {
                PlayData.TSavedata.IdentifyItems.Add(scrollKey);
            }

            HashSet<IP_ScrollUse> triggered = new HashSet<IP_ScrollUse>();
            if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
            {
                foreach (BattleChar bc in BattleSystem.instance.AllyTeam.Chars)
                {
                    if (bc != null && bc.Info != null && bc.Info.Passive is IP_ScrollUse ip && triggered.Add(ip))
                    {
                        ip.ScrollUse();
                    }
                }
            }
            if (PlayData.TSavedata != null && PlayData.TSavedata.Party != null)
            {
                foreach (Character ch in PlayData.TSavedata.Party)
                {
                    if (ch != null && ch.Passive is IP_ScrollUse ip && triggered.Add(ip))
                    {
                        ip.ScrollUse();
                    }
                }
            }
            if (PlayData.Passive != null)
            {
                foreach (Item_Passive relic in PlayData.Passive)
                {
                    if (relic != null && relic.ItemScript is IP_ScrollUse ip && triggered.Add(ip))
                    {
                        ip.ScrollUse();
                    }
                }
            }
        }

        private void ApplyScrollEffect(string scrollKey)
        {
            if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Enchant)
            {
                // 附魔卷轴：本场战斗中，使所有手中的技能获得随机强化
                List<Skill> handSkills = new List<Skill>(BattleSystem.instance.AllyTeam.Skills);

                foreach (Skill sk in handSkills)
                {
                    if (sk == null || sk == this.MySkill)
                    {
                        continue;
                    }
                    List<Skill_Extended> enforces = PlayData.GetBattleEnforce(sk);
                    if (enforces != null && enforces.Count > 0)
                    {
                        Skill_Extended chosen = enforces.Random(this.BChar.GetRandomClass().Main);
                        if (chosen != null)
                        {
                            sk.ExtendedAdd_Battle(chosen);
                        }
                    }
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Identify)
            {
                // 鉴定卷轴：对所有敌人施加 1 层“鉴识眼”
                foreach (BattleEnemy be in BattleSystem.instance.EnemyList)
                {
                    if (be != null && !be.IsDead)
                    {
                        be.BuffAdd("B_Morichika_0", this.BChar);
                    }
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Item)
            {
                // 道具卷轴：立即获得 1 个草药和药丸，并在战斗奖励中添加 300 金币
                List<ItemBase> immediate = new List<ItemBase>
                {
                    ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb, 1),
                    ItemBase.GetItem(GDEItemKeys.Item_Consume_SodaWater, 1)
                };
                BattleSystem.DelayInput(this.GrantItemScrollReward(immediate));

                BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 300));
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Mapping)
            {
                // 地图制作卷轴：展示牌库中的所有技能，选择其中 2 个拿到手中
                BattleSystem.instance.EffectDelays.Enqueue(this.MappingScrollRoutine());
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Midas)
            {
                // 点金术卷轴：展示牌库中的所有技能，选择其中 1 个放逐，然后抽取 2 个技能
                BattleSystem.instance.EffectDelays.Enqueue(this.MidasScrollRoutine());
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Purification)
            {
                // 净化卷轴：解除所有队友的减益效果，并施加持续 1 回合的“减益抵抗率+300%”
                foreach (BattleChar ally in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (ally == null || ally.IsDead)
                    {
                        continue;
                    }
                    List<Buff> debuffs = ally.Buffs
                        .Where(b => b != null && b.BuffData != null && b.BuffData.Debuff && !b.CantDisable && !b.BuffData.Hide)
                        .ToList();
                    foreach (Buff db in debuffs)
                    {
                        db.SelfDestroy();
                    }
                    ally.BuffAdd("B_Morichika_Rare_1_Purify", this.BChar);
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Quick)
            {
                // 加速卷轴：使所有手牌费用降低 1 点
                foreach (Skill sk in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (sk != null && sk != this.MySkill)
                    {
                        sk.ExtendedAdd(new SE_Morichika_CostDelta(-1, false));
                    }
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Teleport)
            {
                // 瞬移卷轴：使所有调查员的固定能力变为可用状态，并降低 1 点费用
                foreach (BattleAlly ba in BattleSystem.instance.AllyList)
                {
                    if (ba == null || ba.IsDead || ba.MyBasicSkill == null)
                    {
                        continue;
                    }
                    ba.MyBasicSkill.CoolDownNum = 0;
                    if (ba.MyBasicSkill.ThisSkillUse)
                    {
                        ba.MyBasicSkill.InActive = false;
                        ba.MyBasicSkill.ThisSkillUse = false;
                    }
                    if (ba.MyBasicSkill.InActive)
                    {
                        ba.MyBasicSkill.InActive = false;
                    }
                    if (ba.MyBasicSkill.buttonData != null)
                    {
                        ba.MyBasicSkill.buttonData.ExtendedAdd(new SE_Morichika_CostDelta(-1, true));
                    }
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Transfer)
            {
                // 传送卷轴：抽取 2 个技能，并使它们的费用变为 0
                BattleSystem.instance.AllyTeam.Draw(2, delegate (Skill drawn)
                {
                    if (drawn != null)
                    {
                        drawn.ExtendedAdd(new SE_Morichika_SetZeroCost());
                    }
                });
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Uncurse)
            {
                // 诅咒解除卷轴：使所有队友获得随机诅咒增益
                foreach (BattleChar ally in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (ally == null || ally.IsDead)
                    {
                        continue;
                    }
                    string curseKey = CurseBuffKeys[UnityEngine.Random.Range(0, CurseBuffKeys.Length)];
                    ally.BuffAdd(curseKey, this.BChar);
                }
            }
            else if (scrollKey == GDEItemKeys.Item_Scroll_Scroll_Vitality)
            {
                // 活力卷轴：随机生成 2 个露西稀有技能，并使它们的费用变为 0
                for (int i = 0; i < 2; i++)
                {
                    string lucyKey = PlayData.LucyRandomSkill();
                    if (!string.IsNullOrEmpty(lucyKey))
                    {
                        Skill lucySkill = Skill.TempSkill(lucyKey, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
                        lucySkill.ExtendedAdd(new SE_Morichika_SetZeroCost());
                        BattleSystem.instance.AllyTeam.Add(lucySkill, true);
                    }
                }
            }
        }

        private IEnumerator GrantItemScrollReward(List<ItemBase> items)
        {
            yield return null;
            if (items != null && items.Count > 0)
            {
                InventoryManager.Reward(items);
            }
        }

        private IEnumerator MappingScrollRoutine()
        {
            HashSet<Skill> picked = new HashSet<Skill>();
            for (int i = 0; i < 2; i++)
            {
                List<Skill> candidates = BattleSystem.instance.AllyTeam.Skills_Deck
                    .Where(s => s != null && !picked.Contains(s))
                    .ToList();
                if (candidates.Count == 0)
                {
                    break;
                }
                Skill chosen = null;
                yield return BattleSystem.instance.StartCoroutine(
                    BattleSystem.I_OtherSkillSelect(
                        candidates,
                        delegate (SkillButton btn)
                        {
                            if (btn != null)
                            {
                                chosen = btn.Myskill;
                            }
                        },
                        string.Format(ModLocalization.MorichikaSelectMappingDeck, i + 1),
                        false,
                        true,
                        true,
                        false,
                        true));

                if (chosen != null)
                {
                    picked.Add(chosen);
                    BattleSystem.instance.AllyTeam.Draw(chosen, null);
                    yield return null;
                }
            }
        }

        private IEnumerator MidasScrollRoutine()
        {
            if (BattleSystem.instance.AllyTeam.Skills_Deck.Count > 0)
            {
                Skill chosen = null;
                yield return BattleSystem.instance.StartCoroutine(
                    BattleSystem.I_OtherSkillSelect(
                        new List<Skill>(BattleSystem.instance.AllyTeam.Skills_Deck),
                        delegate (SkillButton btn)
                        {
                            if (btn != null)
                            {
                                chosen = btn.Myskill;
                            }
                        },
                        ModLocalization.MorichikaSelectMidasDeck,
                        false,
                        true,
                        true,
                        false,
                        true));

                if (chosen != null)
                {
                    BattleSystem.instance.AllyTeam.Skills_Deck.Remove(chosen);
                }
            }

            BattleSystem.instance.AllyTeam.Draw(2);
        }
    }
}
