using ChronoArkMod;
namespace Morichika
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 鉴识眼
		/// </summary>
        public static string Buff_B_Morichika_0 = "B_Morichika_0";
		/// <summary>
		/// 抵押
		/// 当前抵押的技能是：&skill
		/// </summary>
        public static string Buff_B_Morichika_3 = "B_Morichika_3";
		/// <summary>
		/// 受骗
		/// 攻击改为指向随机其他怪物。
		/// 触发后解除。
		/// </summary>
        public static string Buff_B_Morichika_4 = "B_Morichika_4";
		/// <summary>
		/// <color=red>诅咒：凶残的</color>
		/// </summary>
        public static string Buff_B_Morichika_Curse_0 = "B_Morichika_Curse_0";
		/// <summary>
		/// <color=red>诅咒：巨大的</color>
		/// </summary>
        public static string Buff_B_Morichika_Curse_1 = "B_Morichika_Curse_1";
		/// <summary>
		/// <color=red>诅咒：坚固的</color>
		/// 每回合开始时获得保护罩。
		/// </summary>
        public static string Buff_B_Morichika_Curse_2 = "B_Morichika_Curse_2";
		/// <summary>
		/// <color=red>诅咒：恐怖的</color>
		/// 每回合开始时恢复 1 点法力值。
		/// </summary>
        public static string Buff_B_Morichika_Curse_3 = "B_Morichika_Curse_3";
		/// <summary>
		/// <color=red>诅咒：刽子手</color>
		/// 对体力值低于 25% 的目标额外造成 30% 伤害。
		/// </summary>
        public static string Buff_B_Morichika_Curse_4 = "B_Morichika_Curse_4";
		/// <summary>
		/// <color=red>诅咒：无法停止的</color>
		/// 每回合开始时获得 1 层免疫减益。
		/// </summary>
        public static string Buff_B_Morichika_Curse_5 = "B_Morichika_Curse_5";
		/// <summary>
		/// 保修服务
		/// 攻击力、防御力、治疗力提升 &a%<color=#00BFFF>(&user最大体力值的25%)</color>。
		/// </summary>
        public static string Buff_B_Morichika_P = "B_Morichika_P";
		/// <summary>
		/// 卷轴净化
		/// </summary>
        public static string Buff_B_Morichika_Rare_1_Purify = "B_Morichika_Rare_1_Purify";
		/// <summary>
		/// 森近霖之助
		/// Passive:
		/// <b>知足不辱的旧货店</b> - 每当使用卷轴时，自身最大体力值永久提升 1 点。
		/// <b>判别物品名字和用途程度的能力</b> - 所有卷轴不再需要鉴定。每个区域开始时，随机从“地图制作卷轴”、“点金术卷轴”和“诅咒解除卷轴”中获得 1 个。
		/// </summary>
        public static string Character_Morichika = "Morichika";
		/// <summary>
		/// 费用提升 1 点、造成的伤害量/治疗量提升 &a%。
		/// </summary>
        public static string SkillExtended_SE_Morichika_2 = "SE_Morichika_2";
		/// <summary>
		/// 从牌库中抽取 1 个和该技能不同名的、自己的技能。
		/// 费用大于等于2的技能
		/// </summary>
        public static string SkillExtended_SE_Morichika_C_0 = "SE_Morichika_C_0";
		/// <summary>
		/// 自身每持有 1 个增益，额外造成10%伤害（最多40%）。
		/// 攻击技能
		/// </summary>
        public static string SkillExtended_SE_Morichika_C_1 = "SE_Morichika_C_1";
        public static string SkillEffect_SE_S_S_Morichika_4 = "SE_S_S_Morichika_4";
        public static string SkillEffect_SE_T_S_Morichika_0 = "SE_T_S_Morichika_0";
        public static string SkillEffect_SE_T_S_Morichika_1 = "SE_T_S_Morichika_1";
        public static string SkillEffect_SE_T_S_Morichika_2 = "SE_T_S_Morichika_2";
        public static string SkillEffect_SE_T_S_Morichika_3 = "SE_T_S_Morichika_3";
        public static string SkillEffect_SE_T_S_Morichika_4 = "SE_T_S_Morichika_4";
        public static string SkillEffect_SE_T_S_Morichika_8 = "SE_T_S_Morichika_8";
        public static string SkillEffect_SE_T_S_Morichika_9 = "SE_T_S_Morichika_9";
		/// <summary>
		/// 鉴识眼
		/// </summary>
        public static string Skill_S_Morichika_0 = "S_Morichika_0";
		/// <summary>
		/// 奇货可居
		/// 战斗开始时，放在牌库最上方。
		/// 展示牌库中的所有技能。选择并抽取其中 1 个。
		/// 使目标技能的持有者获得“保修服务”。
		/// </summary>
        public static string Skill_S_Morichika_1 = "S_Morichika_1";
		/// <summary>
		/// 溢价
		/// 使目标技能在本场战斗中费用提升 1 点、造成的伤害量/治疗量提升 &a%<color=#00BFFF>(&user最大体力值的100%)</color>。
		/// 使目标技能的持有者获得“保修服务”。
		/// </summary>
        public static string Skill_S_Morichika_2 = "S_Morichika_2";
		/// <summary>
		/// 抵押
		/// 展示牌库中的所有技能。选择并放逐其中 1 个，并恢复 2 点法力值。
		/// 下个回合开始时，将那个技能拿回手中，但失去 1 点法力值。
		/// 使目标技能的持有者获得“保修服务”。
		/// </summary>
        public static string Skill_S_Morichika_3 = "S_Morichika_3";
		/// <summary>
		/// 快速谈判
		/// 只能指向体力值百分比低于自身（当前为：&a%）的敌人。
		/// </summary>
        public static string Skill_S_Morichika_4 = "S_Morichika_4";
		/// <summary>
		/// 售后服务
		/// 使所有友军的“保修服务”增益的持续时间延长 2 回合，并获得“保护体力极限”。
		/// 每有 1 个未持有“保修服务”增益的友军，恢复 1 点法力值。
		/// </summary>
        public static string Skill_S_Morichika_5 = "S_Morichika_5";
		/// <summary>
		/// 伪作神器
		/// 选择并丢弃手中的 3 个技能。
		/// 那之后，生成手牌最上方的 3 个技能的完美复制，附带放逐。
		/// </summary>
        public static string Skill_S_Morichika_6 = "S_Morichika_6";
		/// <summary>
		/// 开源节流
		/// 移除所有友军的“保修服务”增益。
		/// 每有 1 个“保修服务”被移除，超额治疗自身 &a<color=#00BFFF>(最大体力值的33%)</color>，对所有敌人施加 1 层“鉴识眼”，优先抽取 1 个自己的技能，恢复 1 点法力值。
		/// </summary>
        public static string Skill_S_Morichika_7 = "S_Morichika_7";
		/// <summary>
		/// 资产重组
		/// 展示所有弃牌库中持有者为目标的技能。
		/// 从牌库最上方将那个数量的技能送入弃牌库。
		/// 将展示的技能放回牌库随机位置。
		/// </summary>
        public static string Skill_S_Morichika_8 = "S_Morichika_8";
		/// <summary>
		/// 无中生有
		/// 在所选友军的所有技能中选择 1 个，在牌库中和手中各生成 1 个。
		/// </summary>
        public static string Skill_S_Morichika_9 = "S_Morichika_9";
		/// <summary>
		/// 运气真好
		/// 抽取 2 个技能。
		/// 若这是本场战斗第 1 次打出，获得 1 个随机卷轴；否则恢复 1 点法力值。
		/// </summary>
        public static string Skill_S_Morichika_LucyD = "S_Morichika_LucyD";
		/// <summary>
		/// 再利用
		/// 展示背包中的所有卷轴。选择并消耗其中 1 个卷轴（能够触发被动“知足不辱的旧货店”的效果），并生成对应效果。
		/// （按Shift查看）
		/// </summary>
        public static string Skill_S_Morichika_Rare_1 = "S_Morichika_Rare_1";
		/// <summary>
		/// 再利用：卷轴效果
		/// <color=#FFD700>附魔卷轴</color> - 本场战斗中，使所有手中的技能获得随机强化。
		/// <color=#FFD700>鉴定卷轴</color> - 对所有敌人施加 1 层“鉴识眼”。
		/// <color=#FFD700>道具卷轴</color> - 立即获得 1 个药草和药丸，并在战斗奖励中添加 300 金币。
		/// <color=#FFD700>地图制作卷轴</color> - 展示牌库中的所有技能。选择其中 2 个拿到手中。
		/// <color=#FFD700>点金术卷轴</color> - 展示牌库中的所有技能。选择其中 1 个放逐。然后抽取 2 个技能。
		/// <color=#FFD700>净化卷轴</color> - 解除所有队友的减益效果，并施加持续 1 回合的“减益抵抗率+300%”。
		/// <color=#FFD700>加速卷轴</color> - 使所有手牌费用降低 1 点。
		/// <color=#FFD700>瞬移卷轴</color> - 使所有调查员的固定能力变为可用状态，并降低 1 点费用。
		/// <color=#FFD700>传送卷轴</color> - 抽取 2 个技能，并使它们的费用变为 0 。
		/// <color=#FFD700>诅咒解除卷轴</color> - 使所有队友获得随机诅咒增益。
		/// <color=#FFD700>活力卷轴</color> - 随机生成 2 个露西稀有技能，并使它们的费用变为 0 。
		/// </summary>
        public static string Skill_S_Morichika_Rare_1_View = "S_Morichika_Rare_1_View";
		/// <summary>
		/// 无理由退换
		/// 这个技能握在手中时，每次使用其他技能会使这个技能费用降低 1 点，同时此技能的 X 回合后弃牌的回合计数将减少 1 。
		/// 使用时，展示目标在本场战斗中使用过的所有非放逐技能。选择其中 4 个，在手中生成其复制，附带放逐。
		/// 若这个技能在费用为 0 时使用，还会使那些技能费用变为 0 。
		/// </summary>
        public static string Skill_S_Morichika_Rare_3 = "S_Morichika_Rare_3";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// 아무것도 하지 않음
		/// English:
		/// Do Nothing
		/// Japanese:
		/// 何もしない
		/// Chinese:
		/// 什么都不做
		/// Chinese-TW:
		/// 什麼都不做
		/// </summary>
        public static string MorichikaDoNothing => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/DoNothing");
		/// <summary>
		/// Korean:
		/// 이번 전투 동안 손의 모든 스킬에 무작위 강화를 부여한다.
		/// English:
		/// Grant a random upgrade to all skills in hand for this battle.
		/// Japanese:
		/// この戦闘中、手札のすべてのスキルにランダムな強化を付与する。
		/// Chinese:
		/// 在本场战斗中，使所有手中的技能获得随机强化。
		/// Chinese-TW:
		/// 在本場戰鬥中，使所有手中的技能獲得隨機強化。
		/// </summary>
        public static string MorichikaRecycleScroll_Enchant => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Enchant");
		/// <summary>
		/// Korean:
		/// 모든 적에게 '감식안' 1중첩을 부여한다.
		/// English:
		/// Inflict 1 stack of 'Appraising Eye' on all enemies.
		/// Japanese:
		/// すべての敵に「鑑識眼」を1スタック付与する。
		/// Chinese:
		/// 对所有敌人施加 1 层“鉴识眼”。
		/// Chinese-TW:
		/// 對所有敵人施加 1 層「鑑識眼」。
		/// </summary>
        public static string MorichikaRecycleScroll_Identify => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Identify");
		/// <summary>
		/// Korean:
		/// 즉시 약초 1개와 알약 1개를 획득하고, 전투 보상에 300 골드를 추가한다.
		/// English:
		/// Immediately obtain 1 Herb and 1 Tablet, and add 300 Gold to battle rewards.
		/// Japanese:
		/// 薬草と飲み薬を1個ずつ即座に獲得し、戦闘報酬に300ゴールドを追加する。
		/// Chinese:
		/// 立即获得 1 个药草和药丸，并在战斗奖励中添加 300 金币。
		/// Chinese-TW:
		/// 立即獲得 1 個藥草和藥丸，並在戰鬥獎勵中添加 300 金幣。
		/// </summary>
        public static string MorichikaRecycleScroll_Item => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Item");
		/// <summary>
		/// Korean:
		/// 덱의 모든 스킬을 확인하고 2장을 선택해 손으로 가져온다.
		/// English:
		/// View all skills in the deck and choose 2 to draw into hand.
		/// Japanese:
		/// デッキのすべてのスキルを確認し、2枚選んで手札に加える。
		/// Chinese:
		/// 展示牌库中的所有技能。选择其中 2 个拿到手中。
		/// Chinese-TW:
		/// 展示牌庫中的所有技能。選擇其中 2 個拿到手中。
		/// </summary>
        public static string MorichikaRecycleScroll_Mapping => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Mapping");
		/// <summary>
		/// Korean:
		/// 덱의 모든 스킬을 확인하고 1장을 선택해 제외한다. 그 후 스킬을 2장 뽑는다.
		/// English:
		/// View all skills in the deck and choose 1 to Exclude, then draw 2 skills.
		/// Japanese:
		/// デッキのすべてのスキルを確認し、1枚選んで除外する。その後スキルを2枚引く。
		/// Chinese:
		/// 展示牌库中的所有技能。选择其中 1 个放逐。然后抽取 2 个技能。
		/// Chinese-TW:
		/// 展示牌庫中的所有技能。選擇其中 1 個放逐。然後抽取 2 個技能。
		/// </summary>
        public static string MorichikaRecycleScroll_Midas => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Midas");
		/// <summary>
		/// Korean:
		/// 모든 아군의 디버프를 해제하고 1턴 동안 '디버프 저항력 +300%'를 부여한다.
		/// English:
		/// Remove debuffs from all allies and grant 'Debuff Resist +300%' for 1 turn.
		/// Japanese:
		/// すべての味方のデバフを解除し、1ターンの間「デバフ抵抗力+300%」を付与する。
		/// Chinese:
		/// 解除所有队友的减益效果，并施加持续 1 回合的“减益抵抗率+300%”。
		/// Chinese-TW:
		/// 解除所有隊友的減益效果，並施加持續 1 回合的「減益抵抗率+300%」。
		/// </summary>
        public static string MorichikaRecycleScroll_Purification => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Purification");
		/// <summary>
		/// Korean:
		/// 손의 모든 스킬 비용을 1 감소시킨다.
		/// English:
		/// Reduce the cost of all skills in hand by 1.
		/// Japanese:
		/// すべての手札のコストを1減少させる。
		/// Chinese:
		/// 使所有手牌费用降低 1 点。
		/// Chinese-TW:
		/// 使所有手牌費用降低 1 點。
		/// </summary>
        public static string MorichikaRecycleScroll_Quick => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Quick");
		/// <summary>
		/// Korean:
		/// 모든 조사관의 고정 능력을 사용 가능 상태로 만들고 비용을 1 감소시킨다.
		/// English:
		/// Refresh all investigators' Fixed Abilities and reduce their cost by 1.
		/// Japanese:
		/// すべての調査員の固定能力を使用可能にし、コストを1減少させる。
		/// Chinese:
		/// 使所有调查员的固定能力变为可用状态，并降低 1 点费用。
		/// Chinese-TW:
		/// 使所有調查員的固定能力變為可用狀態，並降低 1 點費用。
		/// </summary>
        public static string MorichikaRecycleScroll_Teleport => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Teleport");
		/// <summary>
		/// Korean:
		/// 스킬을 2장 뽑고 그 비용을 0으로 만든다.
		/// English:
		/// Draw 2 skills and reduce their cost to 0.
		/// Japanese:
		/// スキルを2枚引き、それらのコストを0にする。
		/// Chinese:
		/// 抽取 2 个技能，并使它们的费用变为 0 。
		/// Chinese-TW:
		/// 抽取 2 個技能，並使它們的費用變為 0 。
		/// </summary>
        public static string MorichikaRecycleScroll_Transfer => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Transfer");
		/// <summary>
		/// Korean:
		/// 모든 아군에게 무작위 저주 버프를 부여한다.
		/// English:
		/// Grant a random Curse buff to all allies.
		/// Japanese:
		/// すべての味方にランダムな呪いバフを付与する。
		/// Chinese:
		/// 使所有队友获得随机诅咒增益。
		/// Chinese-TW:
		/// 使所有隊友獲得隨機詛咒增益。
		/// </summary>
        public static string MorichikaRecycleScroll_Uncurse => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Uncurse");
		/// <summary>
		/// Korean:
		/// 무작위 루시 희귀 스킬 2장을 생성하고 비용을 0으로 만든다.
		/// English:
		/// Create 2 random Rare Lucy Skills with cost reduced to 0.
		/// Japanese:
		/// ランダムなルシーレアスキルを2枚生成し、それらのコストを0にする。
		/// Chinese:
		/// 随机生成 2 个露西稀有技能，并使它们的费用变为 0 。
		/// Chinese-TW:
		/// 隨機生成 2 個露西稀有技能，並使它們的費用變為 0 。
		/// </summary>
        public static string MorichikaRecycleScroll_Vitality => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/Recycle/Scroll_Vitality");
		/// <summary>
		/// Korean:
		/// 【재활용 효과】
		/// English:
		/// [Recycle Effect]
		/// Japanese:
		/// 【再利用効果】
		/// Chinese:
		/// 【再利用效果】
		/// Chinese-TW:
		/// 【再利用效果】
		/// </summary>
        public static string MorichikaRecycleTooltipHeader => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/RecycleTooltipHeader");
		/// <summary>
		/// Korean:
		/// 버릴 손패 선택 ({0}/3)
		/// English:
		/// Choose a skill to discard ({0}/3)
		/// Japanese:
		/// 捨てる手札を選択 ({0}/3)
		/// Chinese:
		/// 选择要丢弃的手牌 ({0}/3)
		/// Chinese-TW:
		/// 選擇要丟棄的手牌 ({0}/3)
		/// </summary>
        public static string MorichikaSelectDiscardHand => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/SelectDiscardHand");
		/// <summary>
		/// Korean:
		/// 손으로 가져올 스킬 선택 ({0}/2)
		/// English:
		/// Choose a skill to add to hand ({0}/2)
		/// Japanese:
		/// 手札に加えるスキルを選択 ({0}/2)
		/// Chinese:
		/// 选择要拿到手中的技能 ({0}/2)
		/// Chinese-TW:
		/// 選擇要拿到手中的技能 ({0}/2)
		/// </summary>
        public static string MorichikaSelectMappingDeck => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/SelectMappingDeck");
		/// <summary>
		/// Korean:
		/// 덱에서 제외할 스킬 선택
		/// English:
		/// Choose a deck skill to Exclude
		/// Japanese:
		/// デッキから除外するスキルを選択
		/// Chinese:
		/// 选择要放逐的牌库技能
		/// Chinese-TW:
		/// 選擇要放逐的牌庫技能
		/// </summary>
        public static string MorichikaSelectMidasDeck => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/SelectMidasDeck");
		/// <summary>
		/// Korean:
		/// 제외하고 저당 잡을 스킬 선택
		/// English:
		/// Choose a skill to Exclude and mortgage
		/// Japanese:
		/// 除外して抵当に入れるスキルを選択
		/// Chinese:
		/// 选择要放逐并抵押的技能
		/// Chinese-TW:
		/// 選擇要放逐並抵押的技能
		/// </summary>
        public static string MorichikaSelectMortgage => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/SelectMortgage");
		/// <summary>
		/// Korean:
		/// 복제할 스킬 선택 ({0}/{1})
		/// English:
		/// Choose a skill to copy ({0}/{1})
		/// Japanese:
		/// コピーするスキルを選択 ({0}/{1})
		/// Chinese:
		/// 选择要复制的技能 ({0}/{1})
		/// Chinese-TW:
		/// 選擇要複製的技能 ({0}/{1})
		/// </summary>
        public static string MorichikaSelectReturnSkill => ModManager.getModInfo("Morichika").localizationInfo.SystemLocalizationUpdate("Morichika/SelectReturnSkill");

    }
}