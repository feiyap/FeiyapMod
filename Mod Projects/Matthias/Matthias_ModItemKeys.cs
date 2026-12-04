using ChronoArkMod;
namespace Matthias
{
    public static class ModItemKeys
    {
		/// <summary>
		/// <color=#27AE60>为了家人</color>
		/// 受到攻击时，触发马蒂亚斯的复仇账簿。
		/// </summary>
        public static string Buff_B_Matthias_Family = "B_Matthias_Family";
		/// <summary>
		/// <color=#9B59B6>易损</color>
		/// </summary>
        public static string Buff_B_Matthias_Fragile = "B_Matthias_Fragile";
		/// <summary>
		/// <color=#5DADE2>援护防御</color>
		/// 下一次受到伤害时，由施加者代为承受。触发时解除。
		/// </summary>
        public static string Buff_B_Matthias_Guard = "B_Matthias_Guard";
		/// <summary>
		/// <sprite name="Matthias_Guts"><color=#F4D03F>过人的毅力</color>
		/// 受到的伤害降低为 1 点。
		/// </summary>
        public static string Buff_B_Matthias_Guts = "B_Matthias_Guts";
		/// <summary>
		/// <sprite name="Matthias_Laevateinn"><color=#F1C40F>莱瓦汀</color>
		/// 根据剑的状态可以使用特定技能。
		/// 回合开始时，对自己和所有敌方单位施加 3 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>。
		/// </summary>
        public static string Buff_B_Matthias_Laevateinn = "B_Matthias_Laevateinn";
		/// <summary>
		/// <sprite name="Matthias_Ledger"><color=#C0392B>复仇账簿</color>
		/// 受到的<color=purple>痛苦伤害</color>降低 30%。
		/// 受到攻击时，若该攻击者尚未被记录，则记录该攻击者。若已被记录，则对其释放当前阶段的犯规，并移除记录。
		/// </summary>
        public static string Buff_B_Matthias_Ledger = "B_Matthias_Ledger";
		/// <summary>
		/// <sprite name="Matthias_Seal"><color=#95A5A6>封印之剑</color>
		/// 回合开始时，若手中没有「我要打开包装咯！」，则生成一个。
		/// </summary>
        public static string Buff_B_Matthias_Seal = "B_Matthias_Seal";
		/// <summary>
		/// <sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>
		/// 根据剑的状态可以使用特定技能。
		/// 回合开始时，若手中没有「连第二层包装纸也得拆开吗。」，则生成一个。
		/// </summary>
        public static string Buff_B_Matthias_Stage1 = "B_Matthias_Stage1";
		/// <summary>
		/// <sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>
		/// 根据剑的状态可以使用特定技能。
		/// 回合开始时，若手中没有「好久没让它解放到这个程度了！」，则生成一个。
		/// </summary>
        public static string Buff_B_Matthias_Stage2 = "B_Matthias_Stage2";
		/// <summary>
		/// <sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>
		/// </summary>
        public static string Buff_B_Matthias_Tattoo = "B_Matthias_Tattoo";
		/// <summary>
		/// <sprite name="Matthias_Watch"><color=#F39C12>仔细看好，闺女！</color>
		/// 造成伤害时提升 1 层，受到伤害时降低 1 层。
		/// </summary>
        public static string Buff_B_Matthias_Watch = "B_Matthias_Watch";
		/// <summary>
		/// 马蒂亚斯
		/// Passive:
		/// 战斗开始时，获得<sprite name="Matthias_Ledger"><color=#C0392B>复仇账簿</color>与<sprite name="Matthias_Seal"><color=#95A5A6>封印之剑</color>。
		/// <sprite name="Matthias_Ledger"><color=#C0392B>复仇账簿</color>：受到的<color=purple>痛苦伤害</color>降低 30%。受到攻击时，若目标在“复仇账簿”中没有名字，则在“复仇账簿”中记录目标的名字。若目标在“复仇账簿”中有名字，则对其释放“犯规”，并移除目标在“复仇账簿”中的名字。
		/// <sprite name="Matthias_Seal"><color=#95A5A6>封印之剑</color>：回合开始时，若手中没有「我要打开包装咯！」，则生成一个。
		/// </summary>
        public static string Character_Matthias = "Matthias";
        public static string SkillEffect_SE_S_S_Matthias_2 = "SE_S_S_Matthias_2";
        public static string SkillEffect_SE_S_S_Matthias_2_1 = "SE_S_S_Matthias_2_1";
        public static string SkillEffect_SE_S_S_Matthias_2_2 = "SE_S_S_Matthias_2_2";
        public static string SkillEffect_SE_S_S_Matthias_4 = "SE_S_S_Matthias_4";
        public static string SkillEffect_SE_S_S_Matthias_5 = "SE_S_S_Matthias_5";
        public static string SkillEffect_SE_S_S_Matthias_6 = "SE_S_S_Matthias_6";
        public static string SkillEffect_SE_S_S_Matthias_7 = "SE_S_S_Matthias_7";
        public static string SkillEffect_SE_S_S_Matthias_Rare_0 = "SE_S_S_Matthias_Rare_0";
        public static string SkillEffect_SE_S_S_Matthias_Rare_1 = "SE_S_S_Matthias_Rare_1";
        public static string SkillEffect_SE_S_S_Matthias_Unwrap1 = "SE_S_S_Matthias_Unwrap1";
        public static string SkillEffect_SE_S_S_Matthias_Unwrap2 = "SE_S_S_Matthias_Unwrap2";
        public static string SkillEffect_SE_S_S_Matthias_Unwrap3 = "SE_S_S_Matthias_Unwrap3";
        public static string SkillEffect_SE_T_S_Matthias_0 = "SE_T_S_Matthias_0";
        public static string SkillEffect_SE_T_S_Matthias_0_1 = "SE_T_S_Matthias_0_1";
        public static string SkillEffect_SE_T_S_Matthias_0_2 = "SE_T_S_Matthias_0_2";
        public static string SkillEffect_SE_T_S_Matthias_1 = "SE_T_S_Matthias_1";
        public static string SkillEffect_SE_T_S_Matthias_1_1 = "SE_T_S_Matthias_1_1";
        public static string SkillEffect_SE_T_S_Matthias_1_2 = "SE_T_S_Matthias_1_2";
        public static string SkillEffect_SE_T_S_Matthias_2 = "SE_T_S_Matthias_2";
        public static string SkillEffect_SE_T_S_Matthias_2_1 = "SE_T_S_Matthias_2_1";
        public static string SkillEffect_SE_T_S_Matthias_2_2 = "SE_T_S_Matthias_2_2";
        public static string SkillEffect_SE_T_S_Matthias_3 = "SE_T_S_Matthias_3";
        public static string SkillEffect_SE_T_S_Matthias_3_1 = "SE_T_S_Matthias_3_1";
        public static string SkillEffect_SE_T_S_Matthias_3_2 = "SE_T_S_Matthias_3_2";
        public static string SkillEffect_SE_T_S_Matthias_3_3 = "SE_T_S_Matthias_3_3";
        public static string SkillEffect_SE_T_S_Matthias_4 = "SE_T_S_Matthias_4";
        public static string SkillEffect_SE_T_S_Matthias_6 = "SE_T_S_Matthias_6";
        public static string SkillEffect_SE_T_S_Matthias_7 = "SE_T_S_Matthias_7";
        public static string SkillEffect_SE_T_S_Matthias_Echo = "SE_T_S_Matthias_Echo";
        public static string SkillEffect_SE_T_S_Matthias_Rare_0 = "SE_T_S_Matthias_Rare_0";
        public static string SkillEffect_SE_T_S_Matthias_Unwrap1 = "SE_T_S_Matthias_Unwrap1";
        public static string SkillEffect_SE_T_S_Matthias_Unwrap2 = "SE_T_S_Matthias_Unwrap2";
        public static string SkillEffect_SE_T_S_Matthias_Unwrap3 = "SE_T_S_Matthias_Unwrap3";
		/// <summary>
		/// 踏碎
		/// 在<sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>状态，进化为「仇怨重踏」。
		/// </summary>
        public static string Skill_S_Matthias_0 = "S_Matthias_0";
		/// <summary>
		/// 仇怨重踏
		/// 在<sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>状态，进化为「即刻处刑重踏！」。
		/// </summary>
        public static string Skill_S_Matthias_0_1 = "S_Matthias_0_1";
		/// <summary>
		/// 即刻处刑重踏！
		/// </summary>
        public static string Skill_S_Matthias_0_2 = "S_Matthias_0_2";
		/// <summary>
		/// 踢飞
		/// 在<sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>状态，进化为「不觉得很热乎吗？！」。
		/// </summary>
        public static string Skill_S_Matthias_1 = "S_Matthias_1";
		/// <summary>
		/// 不觉得很热乎吗？！
		/// 在<sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>状态，进化为「该到融化而死的时间了」。
		/// </summary>
        public static string Skill_S_Matthias_1_1 = "S_Matthias_1_1";
		/// <summary>
		/// 该到融化而死的时间了
		/// </summary>
        public static string Skill_S_Matthias_1_2 = "S_Matthias_1_2";
		/// <summary>
		/// 犯规
		/// 在<sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>状态，进化为「犯规！」。
		/// </summary>
        public static string Skill_S_Matthias_2 = "S_Matthias_2";
		/// <summary>
		/// 犯规！
		/// 在<sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>状态，进化为「犯规！！」。
		/// </summary>
        public static string Skill_S_Matthias_2_1 = "S_Matthias_2_1";
		/// <summary>
		/// 犯规！！
		/// </summary>
        public static string Skill_S_Matthias_2_2 = "S_Matthias_2_2";
		/// <summary>
		/// 别这样就被玩坏了！
		/// 在<sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>状态，进化为「剖开你的肚子！」。
		/// </summary>
        public static string Skill_S_Matthias_3 = "S_Matthias_3";
		/// <summary>
		/// 剖开你的肚子！
		/// 目标每持有 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>，额外造成 &a 伤害<color=#FF7A33>(攻击力的10%)</color>。
		/// 在<sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>状态，进化为「穿腹[莱瓦汀]」。
		/// </summary>
        public static string Skill_S_Matthias_3_1 = "S_Matthias_3_1";
		/// <summary>
		/// 穿腹[莱瓦汀]
		/// 目标每持有 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>，额外造成 &a 伤害<color=#FF7A33>(攻击力的10%)</color>。
		/// 自身每持有 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>，额外造成 &b 伤害<color=#FF7A33>(攻击力的25%)</color>。
		/// 在<sprite name="Matthias_Laevateinn"><color=#F1C40F>莱瓦汀</color>状态，进化为「…即刻处刑[莱瓦汀]」。
		/// </summary>
        public static string Skill_S_Matthias_3_2 = "S_Matthias_3_2";
		/// <summary>
		/// …即刻处刑[莱瓦汀]
		/// 目标每持有 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>和<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>，额外造成 &a 伤害<color=#FF7A33>(攻击力的10%)</color>。
		/// 自身每持有 1 层<sprite name="FeiyapLib_Burn"><color=#FF5A3C>烧伤</color>，重复释放这个技能 1 次。
		/// 自身若处于濒死状态，则这个技能的费用降低 3 点，但是打出时同时指定体力值最高的其他友军为目标。
		/// 若这个技能击杀了友军，则使自身获得 4 层<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>。
		/// </summary>
        public static string Skill_S_Matthias_3_3 = "S_Matthias_3_3";
		/// <summary>
		/// 闺女的教育
		/// </summary>
        public static string Skill_S_Matthias_4 = "S_Matthias_4";
		/// <summary>
		/// 一点利他的牺牲不算什么
		/// 抽取 2 个技能。
		/// </summary>
        public static string Skill_S_Matthias_5 = "S_Matthias_5";
		/// <summary>
		/// 看来都不用打开账簿了
		/// </summary>
        public static string Skill_S_Matthias_6 = "S_Matthias_6";
		/// <summary>
		/// 这都是为了家人！
		/// </summary>
        public static string Skill_S_Matthias_7 = "S_Matthias_7";
		/// <summary>
		/// 处刑追击
		/// </summary>
        public static string Skill_S_Matthias_Echo = "S_Matthias_Echo";
		/// <summary>
		/// 给你一朵小红花
		/// 抽取 2 个技能。
		/// 若马蒂亚斯存活：拆开一层包装纸！
		/// </summary>
        public static string Skill_S_Matthias_LucyD = "S_Matthias_LucyD";
		/// <summary>
		/// 仇怨纹身最大输出…莱瓦汀封印解除！
		/// 每拥有 1 层<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>，这个技能的费用降低 1 点。
		/// 打出时消耗自身拥有的所有<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>。
		/// 生成 1 个「…即刻处刑[莱瓦汀]」。
		/// </summary>
        public static string Skill_S_Matthias_Rare_0 = "S_Matthias_Rare_0";
		/// <summary>
		/// 过人的毅力
		/// </summary>
        public static string Skill_S_Matthias_Rare_1 = "S_Matthias_Rare_1";
		/// <summary>
		/// 我要打开包装咯！
		/// 每拥有 1 层<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>，这个技能的费用降低 1 点。
		/// 打出时消耗自身拥有的所有<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>以及<sprite name="Matthias_Seal"><color=#95A5A6>封印之剑</color>。
		/// 生成 1 个「连第二层包装纸也得拆开吗。」
		/// </summary>
        public static string Skill_S_Matthias_Unwrap1 = "S_Matthias_Unwrap1";
		/// <summary>
		/// 连第二层包装纸也得拆开吗。
		/// 每拥有 1 层<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>，这个技能的费用降低 1 点。
		/// 打出时消耗自身拥有的所有<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>以及<sprite name="Matthias_Stage1"><color=#E67E22>1阶段 封印解除</color>。
		/// 生成 1 个「好久没让它解放到这个程度了！」
		/// </summary>
        public static string Skill_S_Matthias_Unwrap2 = "S_Matthias_Unwrap2";
		/// <summary>
		/// 好久没让它解放到这个程度了！
		/// 每拥有 1 层<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>，这个技能的费用降低 1 点。
		/// 打出时消耗自身拥有的所有<sprite name="Matthias_Tattoo"><color=#E74C3C>中指-仇怨纹身</color>以及<sprite name="Matthias_Stage2"><color=#E74C3C>2阶段 封印解除</color>。
		/// 生成 1 个「…即刻处刑[莱瓦汀]」。
		/// </summary>
        public static string Skill_S_Matthias_Unwrap3 = "S_Matthias_Unwrap3";

    }

    public static class ModLocalization
    {

    }
}