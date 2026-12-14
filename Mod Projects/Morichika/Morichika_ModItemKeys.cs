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
		/// 保修服务
		/// 攻击力、防御力、治疗力提升 &a% (&user最大体力值的25%)。
		/// </summary>
        public static string Buff_B_Morichika_P = "B_Morichika_P";
		/// <summary>
		/// 卷轴净化
		/// </summary>
        public static string Buff_B_Morichika_Rare_1_Purify = "B_Morichika_Rare_1_Purify";
		/// <summary>
		/// 诅咒：凶残的
		/// </summary>
        public static string Buff_B_Morichika_Curse_0 = "B_Morichika_Curse_0";
		/// <summary>
		/// 诅咒：巨大的
		/// </summary>
        public static string Buff_B_Morichika_Curse_1 = "B_Morichika_Curse_1";
		/// <summary>
		/// 诅咒：坚固的
		/// </summary>
        public static string Buff_B_Morichika_Curse_2 = "B_Morichika_Curse_2";
		/// <summary>
		/// 诅咒：恐怖的
		/// </summary>
        public static string Buff_B_Morichika_Curse_3 = "B_Morichika_Curse_3";
		/// <summary>
		/// 诅咒：刽子手
		/// </summary>
        public static string Buff_B_Morichika_Curse_4 = "B_Morichika_Curse_4";
		/// <summary>
		/// 诅咒：无法停止的
		/// </summary>
        public static string Buff_B_Morichika_Curse_5 = "B_Morichika_Curse_5";
		/// <summary>
		/// 森近霖之助
		/// </summary>
        public static string Character_Morichika = "Morichika";
		/// <summary>
		/// 费用提升 1 点、造成的伤害量/治疗量提升 &a%。
		/// </summary>
        public static string SkillExtended_SE_Morichika_2 = "SE_Morichika_2";
		/// <summary>
		/// 从牌库中抽取 1 个和该技能不同名的、自己的技能。
		/// </summary>
        public static string SkillExtended_SE_Morichika_C_0 = "SE_Morichika_C_0";
		/// <summary>
		/// 自身每持有 1 个增益，额外造成10%伤害（最多40%）。
		/// </summary>
        public static string SkillExtended_SE_Morichika_C_1 = "SE_Morichika_C_1";
        public static string SkillEffect_SE_S_S_Morichika_4 = "SE_S_S_Morichika_4";
        public static string SkillEffect_SE_T_S_Morichika_0 = "SE_T_S_Morichika_0";
        public static string SkillEffect_SE_T_S_Morichika_1 = "SE_T_S_Morichika_1";
        public static string SkillEffect_SE_T_S_Morichika_2 = "SE_T_S_Morichika_2";
        public static string SkillEffect_SE_T_S_Morichika_3 = "SE_T_S_Morichika_3";
        public static string SkillEffect_SE_T_S_Morichika_4 = "SE_T_S_Morichika_4";
        public static string SkillEffect_SE_T_S_Morichika_8 = "SE_T_S_Morichika_8";
		/// <summary>
		/// 鉴识眼
		/// </summary>
        public static string Skill_S_Morichika_0 = "S_Morichika_0";
		/// <summary>
		/// 奇货可居
		/// </summary>
        public static string Skill_S_Morichika_1 = "S_Morichika_1";
		/// <summary>
		/// 溢价
		/// </summary>
        public static string Skill_S_Morichika_2 = "S_Morichika_2";
		/// <summary>
		/// 抵押
		/// </summary>
        public static string Skill_S_Morichika_3 = "S_Morichika_3";
		/// <summary>
		/// 快速谈判
		/// </summary>
        public static string Skill_S_Morichika_4 = "S_Morichika_4";
		/// <summary>
		/// 售后服务
		/// </summary>
        public static string Skill_S_Morichika_5 = "S_Morichika_5";
		/// <summary>
		/// 伪作神器
		/// </summary>
        public static string Skill_S_Morichika_6 = "S_Morichika_6";
		/// <summary>
		/// 开源节流
		/// </summary>
        public static string Skill_S_Morichika_7 = "S_Morichika_7";
		/// <summary>
		/// 资产重组
		/// </summary>
        public static string Skill_S_Morichika_8 = "S_Morichika_8";
		/// <summary>
		/// 无中生有
		/// </summary>
        public static string Skill_S_Morichika_9 = "S_Morichika_9";
		/// <summary>
		/// 运气真好
		/// </summary>
        public static string Skill_S_Morichika_LucyD = "S_Morichika_LucyD";
		/// <summary>
		/// 再利用
		/// </summary>
        public static string Skill_S_Morichika_Rare_1 = "S_Morichika_Rare_1";
		/// <summary>
		/// 再利用：卷轴效果
		/// </summary>
        public static string Skill_S_Morichika_Rare_1_View = "S_Morichika_Rare_1_View";
		/// <summary>
		/// 无理由退换
		/// </summary>
        public static string Skill_S_Morichika_Rare_3 = "S_Morichika_Rare_3";
    }

    public static class ModLocalization
    {
        private static string Get(string key, string fallback)
        {
            try
            {
                var info = ModManager.getModInfo("Morichika");
                if (info != null && info.localizationInfo != null)
                {
                    string val = info.localizationInfo.SystemLocalizationUpdate(key);
                    if (!string.IsNullOrEmpty(val) && val != key)
                    {
                        return val;
                    }
                }
            }
            catch
            {
            }
            return fallback;
        }

        public static string SelectMortgage => Get("Morichika/SelectMortgage", "选择要放逐并抵押的技能");
        public static string SelectDiscardHand => Get("Morichika/SelectDiscardHand", "选择要丢弃的手牌 ({0}/3)");
        public static string SelectMappingDeck => Get("Morichika/SelectMappingDeck", "选择要拿到手中的技能 ({0}/2)");
        public static string SelectMidasDeck => Get("Morichika/SelectMidasDeck", "选择要放逐的牌库技能");
        public static string SelectReturnSkill => Get("Morichika/SelectReturnSkill", "选择要复制的技能 ({0}/{1})");
        public static string DoNothing => Get("Morichika/DoNothing", "什么都不做");
        public static string RecycleTooltipHeader => Get("Morichika/RecycleTooltipHeader", "【再利用效果】");
        public static string RecycleScroll(string scrollKey, string fallback) => Get("Morichika/Recycle/" + scrollKey, fallback);
    }
}
