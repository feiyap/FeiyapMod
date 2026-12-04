using ChronoArkMod;
namespace Callisto
{
    public static class ModItemKeys
    {
		/// <summary>
		/// <sprite name="Callisto_Artwork"><color=#C0392B>作品名：提比娅</color>
		/// 攻击技能对目标施加<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>时，额外施加 2 层。
		/// </summary>
        public static string Buff_B_Callisto_Artwork = "B_Callisto_Artwork";
		/// <summary>
		/// <sprite name="Callisto_Critique"><color=#5D6D7E>大师的批评</color>
		/// 施加减益效果时，恢复 4 点体力，抽取 1 个技能（最多触发 4 次）。
		/// </summary>
        public static string Buff_B_Callisto_Critique = "B_Callisto_Critique";
		/// <summary>
		/// <sprite name="Callisto_Flesh"><color=#E74C3C>活体材料（骨）</color>
		/// 受到伤害时，&user对攻击者施加 1 层<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>。
		/// </summary>
        public static string Buff_B_Callisto_Flesh = "B_Callisto_Flesh";
		/// <summary>
		/// 受伤观察
		/// </summary>
        public static string Buff_B_Callisto_HurtWatch = "B_Callisto_HurtWatch";
		/// <summary>
		/// <sprite name="Callisto_Material"><color=#C0392B>活体材料</color>
		/// 卡利斯托的素材。部分技能会消耗它。
		/// </summary>
        public static string Buff_B_Callisto_Material = "B_Callisto_Material";
		/// <summary>
		/// <sprite name="Callisto_Melody"><color=#C9A227>以人体奏响的旋律</color>
		/// 任意单位被施加<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>时，超额治疗这个增益的持有者 &a 体力值<color=#FF7A33>(&user治疗力的20%)</color>。
		/// </summary>
        public static string Buff_B_Callisto_Melody = "B_Callisto_Melody";
		/// <summary>
		/// 痛苦观察
		/// </summary>
        public static string Buff_B_Callisto_PainWatch = "B_Callisto_PainWatch";
		/// <summary>
		/// <sprite name="Callisto_Theater"><color=#8E44AD>人体观剧</color>
		/// 自身每持有 1 层<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>，该减益获得“-10%防御力”。每次受到攻击时减少 1 层。
		/// </summary>
        public static string Buff_B_Callisto_Theater = "B_Callisto_Theater";
		/// <summary>
		/// <sprite name="Callisto_Transcend"><color=#1ABC9C>超越人体</color>
		/// 所有治疗量固定增加 &a 点<color=#FF7A33>(自身最大体力值的10%)</color>。回合治疗增益不增加。受到的<color=purple>痛苦伤害</color> -50%。回合结束时，解除自身的干扰减益。
		/// </summary>
        public static string Buff_B_Callisto_Transcend = "B_Callisto_Transcend";
		/// <summary>
		/// <sprite name="Callisto_Wound"><color=#A93226>材料脱落的伤口</color>
		/// 任意调查员受到伤害时，消耗 1 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>，治疗目标 &a 体力值<color=#FF7A33>(治疗力的40%)</color>。
		/// </summary>
        public static string Buff_B_Callisto_Wound = "B_Callisto_Wound";
		/// <summary>
		/// 卡利斯托
		/// Passive:
		/// 敌人受到<color=purple>痛苦伤害</color>时，获得 1 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// 战斗开始时，生成「闭馆-装置艺术第1号“各位四散的肉与骨将化作观众席”」。
		/// </summary>
        public static string Character_Callisto = "Callisto";
        public static string SkillEffect_SE_S_S_Callisto_6 = "SE_S_S_Callisto_6";
        public static string SkillEffect_SE_S_S_Callisto_Rare_2 = "SE_S_S_Callisto_Rare_2";
        public static string SkillEffect_SE_T_S_Callisto_0 = "SE_T_S_Callisto_0";
        public static string SkillEffect_SE_T_S_Callisto_1 = "SE_T_S_Callisto_1";
        public static string SkillEffect_SE_T_S_Callisto_2 = "SE_T_S_Callisto_2";
        public static string SkillEffect_SE_T_S_Callisto_3 = "SE_T_S_Callisto_3";
        public static string SkillEffect_SE_T_S_Callisto_4 = "SE_T_S_Callisto_4";
        public static string SkillEffect_SE_T_S_Callisto_5 = "SE_T_S_Callisto_5";
        public static string SkillEffect_SE_T_S_Callisto_6 = "SE_T_S_Callisto_6";
        public static string SkillEffect_SE_T_S_Callisto_7 = "SE_T_S_Callisto_7";
        public static string SkillEffect_SE_T_S_Callisto_8 = "SE_T_S_Callisto_8";
        public static string SkillEffect_SE_T_S_Callisto_9 = "SE_T_S_Callisto_9";
        public static string SkillEffect_SE_T_S_Callisto_Close = "SE_T_S_Callisto_Close";
        public static string SkillEffect_SE_T_S_Callisto_LucyD = "SE_T_S_Callisto_LucyD";
        public static string SkillEffect_SE_T_S_Callisto_Rare_1 = "SE_T_S_Callisto_Rare_1";
		/// <summary>
		/// 解剖
		/// 这个技能造成<color=purple>痛苦伤害</color>。
		/// </summary>
        public static string Skill_S_Callisto_0 = "S_Callisto_0";
		/// <summary>
		/// 我们深爱着血与肉
		/// </summary>
        public static string Skill_S_Callisto_1 = "S_Callisto_1";
		/// <summary>
		/// 材料获取-浴血之物
		/// 这个技能造成<color=purple>痛苦伤害</color>。
		/// 获得 2 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// </summary>
        public static string Skill_S_Callisto_2 = "S_Callisto_2";
		/// <summary>
		/// 装置艺术第3号“简易肋骨”
		/// 这个技能造成<color=purple>痛苦伤害</color>。
		/// 获得 2 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// </summary>
        public static string Skill_S_Callisto_3 = "S_Callisto_3";
		/// <summary>
		/// 在现场获取并加工材料的美学
		/// 这个技能造成<color=purple>痛苦伤害</color>。
		/// 获得 3 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// 获得 1 点法力值，抽取 1 个技能。
		/// </summary>
        public static string Skill_S_Callisto_4 = "S_Callisto_4";
		/// <summary>
		/// 令人满意的艺术
		/// 若目标持有痛苦减益，超额治疗 &a 体力值<color=#FF7A33>(治疗力的20%)</color>。
		/// </summary>
        public static string Skill_S_Callisto_5 = "S_Callisto_5";
		/// <summary>
		/// 优良的素材来自于优良的肉体
		/// 这个技能的费用降低自身持有的所有痛苦减益层数之和。
		/// </summary>
        public static string Skill_S_Callisto_6 = "S_Callisto_6";
		/// <summary>
		/// 展览的主办方
		/// 若自身持有痛苦减益，额外治疗 &a 体力值<color=#FF7A33>(治疗力的25%)</color>。
		/// 若目标持有痛苦减益，额外治疗 &a 体力值<color=#FF7A33>(治疗力的25%)</color>。
		/// </summary>
        public static string Skill_S_Callisto_7 = "S_Callisto_7";
		/// <summary>
		/// 请勿破坏展品
		/// </summary>
        public static string Skill_S_Callisto_8 = "S_Callisto_8";
		/// <summary>
		/// 以人体为中心的艺术
		/// </summary>
        public static string Skill_S_Callisto_9 = "S_Callisto_9";
		/// <summary>
		/// 闭馆-装置艺术第1号“各位四散的肉与骨将化作观众席”
		/// 回合开始时，这个技能的费用降低 2 点。
		/// 任意调查员施加痛苦减益时，这个技能的费用降低 1 点。
		/// 消耗所有<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// 每消耗 1 层<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>，这个技能的伤害增加 5%。
		/// 使所有队友获得<sprite name="Callisto_Melody"><color=#C9A227>以人体奏响的旋律</color>。
		/// </summary>
        public static string Skill_S_Callisto_Close = "S_Callisto_Close";
		/// <summary>
		/// 让我来欣赏一下徒弟的作品吧
		/// </summary>
        public static string Skill_S_Callisto_LucyD = "S_Callisto_LucyD";
		/// <summary>
		/// 提比娅的旋律-以被解剖之物解剖未被解剖之物
		/// 消耗所有<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>。
		/// 每消耗 1 个<sprite name="Callisto_Material"><color=#C0392B>活体材料</color>，对所有敌人施加 1 层<sprite name="FeiyapLib_Bleed"><color=#E23B3B>流血</color>，治疗所有队友 &a 体力值<color=#FF7A33>(治疗力的10%)</color>。
		/// </summary>
        public static string Skill_S_Callisto_Rare_1 = "S_Callisto_Rare_1";
		/// <summary>
		/// 我全部的身体要素已给予提比娅
		/// </summary>
        public static string Skill_S_Callisto_Rare_2 = "S_Callisto_Rare_2";

    }

    public static class ModLocalization
    {

    }
}