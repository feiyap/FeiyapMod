using ChronoArkMod;
namespace Valentina
{
    public static class ModItemKeys
    {
		/// <summary>
		/// <sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>
		/// 使用特定技能时消耗。每消耗 1 发，获得 1 层<sprite name="FeiyapLib_Breath"><color=#3DDC97>呼吸法</color>。
		/// </summary>
        public static string Buff_B_Valentina_Bullet = "B_Valentina_Bullet";
		/// <summary>
		/// <sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>
		/// 回合开始时，获得5层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// 每次使用技能时，消耗1层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>，获得1层“<color=#7FDBFF>加速的未来</color>”。
		/// 每次受到非痛苦伤害时，失去3层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// 1回合1次，受到未被闪避的攻击时，消耗5层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>，立即闪避本次攻击，<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>不足5层时补到5层，并对攻击者触发一次解鹿。
		/// </summary>
        public static string Buff_B_Valentina_Eye = "B_Valentina_Eye";
		/// <summary>
		/// <sprite name="Valentina_Eye"><color=#7AA2FF>预知</color>
		/// 闪避下一次攻击。
		/// </summary>
        public static string Buff_B_Valentina_Foresight = "B_Valentina_Foresight";
		/// <summary>
		/// <color=#7FDBFF>加速的未来</color>
		/// </summary>
        public static string Buff_B_Valentina_Future = "B_Valentina_Future";
		/// <summary>
		/// <sprite name="Valentina_Shin"><color=#E056A0>心-不光彩</color>
		/// 施加减益时额外施加 1 层，且持续时间翻倍。
		/// 自身每有 1 层<sprite name="FeiyapLib_Breath"><color=#3DDC97>呼吸法</color>，使造成的伤害 +3%、受到的伤害 -3%，这个增益最多生效 10 层。
		/// </summary>
        public static string Buff_B_Valentina_Heart = "B_Valentina_Heart";
		/// <summary>
		/// <sprite name="Valentina_EyeHeat"><color=#FF7A33>预知眼·过热</color>
		/// 回合开始时获得10层<sprite name="Valentina_EyeHeat"><color=#FF7A33>预知眼·过热</color>，叠加至30层时转化为<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// </summary>
        public static string Buff_B_Valentina_Heat = "B_Valentina_Heat";
		/// <summary>
		/// 怎么，打不中吗？
		/// 闪避下一次攻击。
		/// 触发时，对攻击者施加 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>，然后解除。
		/// </summary>
        public static string Buff_B_Valentina_Miss = "B_Valentina_Miss";
		/// <summary>
		/// <sprite name="Valentina_Target"><color=#C6E04A>狩猎目标</color>
		/// 受到来自&user的伤害提升 15%。
		/// 击杀时，从牌库或弃牌库中抽取 1 个「狩猎开始」。
		/// </summary>
        public static string Buff_B_Valentina_Prey = "B_Valentina_Prey";
        public static string SkillEffect_SE_S_S_Valentina_4 = "SE_S_S_Valentina_4";
        public static string SkillEffect_SE_S_S_Valentina_7 = "SE_S_S_Valentina_7";
        public static string SkillEffect_SE_S_S_Valentina_8 = "SE_S_S_Valentina_8";
        public static string SkillEffect_SE_S_S_Valentina_Rare_2 = "SE_S_S_Valentina_Rare_2";
        public static string SkillEffect_SE_T_S_Valentina_0 = "SE_T_S_Valentina_0";
        public static string SkillEffect_SE_T_S_Valentina_1 = "SE_T_S_Valentina_1";
        public static string SkillEffect_SE_T_S_Valentina_2 = "SE_T_S_Valentina_2";
        public static string SkillEffect_SE_T_S_Valentina_3 = "SE_T_S_Valentina_3";
        public static string SkillEffect_SE_T_S_Valentina_4 = "SE_T_S_Valentina_4";
        public static string SkillEffect_SE_T_S_Valentina_5 = "SE_T_S_Valentina_5";
        public static string SkillEffect_SE_T_S_Valentina_6 = "SE_T_S_Valentina_6";
        public static string SkillEffect_SE_T_S_Valentina_7 = "SE_T_S_Valentina_7";
        public static string SkillEffect_SE_T_S_Valentina_Plus100 = "SE_T_S_Valentina_Plus100";
        public static string SkillEffect_SE_T_S_Valentina_Plus200 = "SE_T_S_Valentina_Plus200";
        public static string SkillEffect_SE_T_S_Valentina_Plus33 = "SE_T_S_Valentina_Plus33";
        public static string SkillEffect_SE_T_S_Valentina_Rare_1 = "SE_T_S_Valentina_Rare_1";
		/// <summary>
		/// 切割攻击
		/// </summary>
        public static string Skill_S_Valentina_0 = "S_Valentina_0";
		/// <summary>
		/// 尖端打击
		/// 目标每持有 1 层减益，额外造成 &a 伤害<color=#FF7A33>(攻击力的10%)</color>。
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，额外施加 2 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和 2 层<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>。
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，使目标<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>。
		/// </summary>
        public static string Skill_S_Valentina_1 = "S_Valentina_1";
		/// <summary>
		/// 处置
		/// 自身每有 1 点速度，额外进行 1 次 &a 伤害的攻击<color=#FF7A33>(攻击力的33%)</color>，并消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，使目标<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>。
		/// 那之后，额外进行 1 次 &b 伤害的攻击<color=#FF7A33>(攻击力的100%)</color>；当敌人的体力值低于50%，该次攻击额外造成 &a 伤害<color=#FF7A33>(攻击力的100%)</color>。
		/// </summary>
        public static string Skill_S_Valentina_2 = "S_Valentina_2";
		/// <summary>
		/// 解兔
		/// 使目标的<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color><sprite name="FeiyapLib_TremorChange"><color=#5BC0EB>振幅转换</color>为<sprite name="FeiyapLib_TremorHeat"><color=#FF6A1A>震颤-灼热</color>。
		/// 那之后，使目标<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>。
		/// </summary>
        public static string Skill_S_Valentina_3 = "S_Valentina_3";
		/// <summary>
		/// 解鹿
		/// 使目标的<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color><sprite name="FeiyapLib_TremorChange"><color=#5BC0EB>振幅转换</color>为<sprite name="FeiyapLib_TremorHeat"><color=#FF6A1A>震颤-灼热</color>。
		/// 暴击时，额外施加 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和 1 层<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>，并使目标<sprite name="FeiyapLib_TremorBurst"><color=#FF9F1C>震颤引爆</color>。
		/// </summary>
        public static string Skill_S_Valentina_4 = "S_Valentina_4";
		/// <summary>
		/// 解象
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，额外施加 2 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和 2 层<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>。
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，额外施加 2 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和 2 层<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>。
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，额外施加 2 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和 2 层<sprite name="FeiyapLib_Tremor"><color=#F5C542>震颤</color>。
		/// </summary>
        public static string Skill_S_Valentina_5 = "S_Valentina_5";
		/// <summary>
		/// 我很乐意用这颗子弹将你洞穿
		/// 每拥有 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，这个技能的费用降低 1 点，最低为 0。
		/// 消耗所有<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>。每消耗 1 发，进行 1 次追加攻击，造成 &a 伤害<color=#FF7A33>(攻击力的33%)</color>。
		/// </summary>
        public static string Skill_S_Valentina_6 = "S_Valentina_6";
		/// <summary>
		/// 狩猎开始
		/// </summary>
        public static string Skill_S_Valentina_7 = "S_Valentina_7";
		/// <summary>
		/// 滚开！
		/// <sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>不足 5 层时补到 5 层。
		/// </summary>
        public static string Skill_S_Valentina_8 = "S_Valentina_8";
		/// <summary>
		/// 预知
		/// 使用时，<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>不足 5 层时补到 5 层。
		/// 倒计时期间，闪避下一次攻击。
		/// 触发闪避时立即结束倒计时，并对攻击者打出一次解兔。
		/// </summary>
        public static string Skill_S_Valentina_9 = "S_Valentina_9";
		/// <summary>
		/// 老伯威士忌
		/// 抽取 2 个技能。
		/// 若瓦伦希娜存活：她获得 2 层<sprite name="FeiyapLib_Breath"><color=#3DDC97>呼吸法</color>，并装填<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>至 5 层。
		/// </summary>
        public static string Skill_S_Valentina_LucyD = "S_Valentina_LucyD";
		/// <summary>
		/// 追加斩击
		/// 追加攻击。
		/// </summary>
        public static string Skill_S_Valentina_Plus100 = "S_Valentina_Plus100";
		/// <summary>
		/// 半血斩击
		/// 追加攻击。
		/// </summary>
        public static string Skill_S_Valentina_Plus200 = "S_Valentina_Plus200";
		/// <summary>
		/// 追加射击
		/// 追加攻击。
		/// </summary>
        public static string Skill_S_Valentina_Plus33 = "S_Valentina_Plus33";
		/// <summary>
		/// 把你们统统解体！
		/// 消耗 1 发<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>，生成 1 张费用为 0 的「把你们统统解体！」。
		/// </summary>
        public static string Skill_S_Valentina_Rare_1 = "S_Valentina_Rare_1";
		/// <summary>
		/// 心-不光彩
		/// 无论该技能存在于何处，当瓦伦希娜第一次受到干扰减益、或是第一次失去所有<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>层数时，自动打出这个技能。
		/// 这个技能可在无法行动时打出。
		/// 打出时，解除自身所有的干扰减益。
		/// 施加<sprite name="Valentina_Shin"><color=#E056A0>心-不光彩</color>。
		/// </summary>
        public static string Skill_S_Valentina_Rare_2 = "S_Valentina_Rare_2";
		/// <summary>
		/// 瓦伦希娜
		/// Passive:
		/// 战斗开始时，获得 30 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// 拥有<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>时：
		/// 回合开始时，获得 5 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// 每次使用技能时，消耗 1 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>，获得 1 层<color=#7FDBFF>加速的未来</color>。
		/// 每次受到非痛苦伤害时，失去 3 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// 1 回合 1 次，受到未被闪避的攻击时，消耗 5 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>，立即闪避本次攻击，<sprite name="Valentina_Bullet"><color=#F1C40F>加速弹</color>不足 5 层时补到 5 层，并对攻击者触发一次解鹿。
		/// 失去全部<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>时，解除自身的干扰减益，获得<sprite name="Valentina_EyeHeat"><color=#FF7A33>预知眼·过热</color>：攻击力 +3，防御力 -10%。回合开始时获得 10 层<sprite name="Valentina_EyeHeat"><color=#FF7A33>预知眼·过热</color>，叠加至 30 层时转化为 30 层<sprite name="Valentina_Eye"><color=#7AA2FF>预知眼</color>。
		/// </summary>
        public static string Character_Valentina = "Valentina";

    }

    public static class ModLocalization
    {

    }
}