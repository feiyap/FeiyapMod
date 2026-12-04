using ChronoArkMod;
namespace FeiyapLib
{
    public static class ModItemKeys
    {
		/// <summary>
		/// <sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>
		/// </summary>
        public static string Buff_B_FeiyapLib_Bleed = "B_FeiyapLib_Bleed";
		/// <summary>
		/// <sprite name="FeiyapLib_Breath"><color=#3DDC97>呼吸法</color>
		/// </summary>
        public static string Buff_B_FeiyapLib_Breath = "B_FeiyapLib_Breath";
		/// <summary>
		/// <sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>
		/// 回合结束时，每层受到<color=purple> &a 痛苦伤害</color><color=#FF7A33>(&user攻击力的20%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapLib_Burn = "B_FeiyapLib_Burn";
		/// <summary>
		/// <sprite name="FeiyapLib_Paralysis"><color=#FFD23A>麻痹</color>
		/// </summary>
        public static string Buff_B_FeiyapLib_Paralysis = "B_FeiyapLib_Paralysis";
		/// <summary>
		/// <sprite name="FeiyapLib_Sinking"><color=#2EC4FF>沉沦</color>
		/// 受到攻击时，每层额外受到<color=purple> &a 痛苦伤害</color><color=#FF7A33>(&user攻击力的10%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapLib_Sinking = "B_FeiyapLib_Sinking";
		/// <summary>
		/// <sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>
		/// 受到<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>时，每层造成<color=purple> &a 痛苦伤害</color><color=#FF7A33>(&user攻击力的15%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapLib_Tremor = "B_FeiyapLib_Tremor";
		/// <summary>
		/// <sprite name="FeiyapLib_TremorHeat"><color=#FF6A1A>震颤-灼热</color>
		/// 受到<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>时，每层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>造成<color=purple> &a 痛苦伤害</color><color=#FF7A33>(&user攻击力的15%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapLib_TremorHeat = "B_FeiyapLib_TremorHeat";
		/// <summary>
		/// <sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>
		/// 触发目标持有的“<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>”以及“<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>-”系列减益的<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>特效。
		/// </summary>
        public static string SkillKeyword_Keyword_FeiyapLib_TremorBurst = "Keyword_FeiyapLib_TremorBurst";
		/// <summary>
		/// <sprite name="FeiyapLib_TremorChange"><color=#5BC0EB>振幅转换</color>
		/// 使目标的“<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>”以及“<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>-”系列减益转化为指定减益，不改变层数和持续时间。
		/// </summary>
        public static string SkillKeyword_Keyword_FeiyapLib_TremorChange = "Keyword_FeiyapLib_TremorChange";
		/// <summary>
		/// <sprite name="FeiyapLib_TremorHeat"><color=#FF6A1A>震颤-灼热</color>
		/// 受到<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>时，每层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>造成<color=purple>痛苦伤害</color><color=#FF7A33>(攻击力的15%)</color>。
		/// </summary>
        public static string SkillKeyword_Keyword_FeiyapLib_TremorHeat = "Keyword_FeiyapLib_TremorHeat";
        public static string SkillEffect_SE_Tick_B_FeiyapLib_Bleed = "SE_Tick_B_FeiyapLib_Bleed";
        public static string SkillEffect_SE_Tick_B_FeiyapLib_Burn = "SE_Tick_B_FeiyapLib_Burn";
        public static string SkillEffect_SE_Tick_B_FeiyapLib_Sinking = "SE_Tick_B_FeiyapLib_Sinking";

    }

    public static class ModLocalization
    {

    }
}