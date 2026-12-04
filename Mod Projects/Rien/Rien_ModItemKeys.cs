using ChronoArkMod;
namespace Rien
{
    public static class ModItemKeys
    {
		/// <summary>
		/// <sprite name="Rien_Addiction"><color=#AF7AC5>指令成瘾</color>
		/// 每当释放单体攻击技能时，对目标进行一次追加攻击，造成 &a 伤害<color=#FF7A33>(攻击力的30%)</color>，并施加(<sprite=1>90%)<sprite name="FeiyapLib_Sinking"><color=#2EC4FF>沉沦</color>。
		/// 触发时减少1层。
		/// </summary>
        public static string Buff_B_Rien_Addiction = "B_Rien_Addiction";
		/// <summary>
		/// <color=#5DADE2>保护罩</color>
		/// </summary>
        public static string Buff_B_Rien_Barrier = "B_Rien_Barrier";
		/// <summary>
		/// <sprite name="Rien_Fatigue"><color=#E6C36A>指令疲劳</color>
		/// 「不足之处填补三次」的费用+1。
		/// </summary>
        public static string Buff_B_Rien_Fatigue = "B_Rien_Fatigue";
		/// <summary>
		/// <sprite name="Rien_Fortuna"><color=#C0392B>业【福尔图娜】</color>
		/// 每带有1层本效果，防御力-10%；
		/// 每带有2层本效果，受到伤害量+10%；
		/// 每带有4层本效果，命中率-10%。
		/// </summary>
        public static string Buff_B_Rien_Fortuna = "B_Rien_Fortuna";
		/// <summary>
		/// <sprite name="Rien_Grace"><color=#E6C36A>指令加护</color>
		/// 每有3层，对食指的指令对象造成的伤害提高5%。
		/// 层数为9层时，<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>的最大层数+1，且不再会获得<sprite name="Rien_Fortuna"><color=#C0392B>业【福尔图娜】</color>。
		/// </summary>
        public static string Buff_B_Rien_Grace = "B_Rien_Grace";
		/// <summary>
		/// <sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>
		/// </summary>
        public static string Buff_B_Rien_Hermes = "B_Rien_Hermes";
		/// <summary>
		/// <color=#C0392B>模仿那激愤之心</color>
		/// 自身每带有1层<sprite name="Rien_Grace"><color=#E6C36A>指令加护</color>，使带有<sprite name="Rien_Mark"><color=#42DBFF>指令的印记</color>的技能造成的伤害提升2.5%。
		/// 使用攻击技能后，根据技能消耗的法力值，获得等量层数的<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>。
		/// 回合结束时，若<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>为9层，生成1个Furioso-Replica，附带放逐、2回合后弃牌。
		/// </summary>
        public static string Buff_B_Rien_Imitate = "B_Rien_Imitate";
		/// <summary>
		/// <color=#85929E>预测是没有意义的</color>
		/// 受到攻击时，抽取1个技能，并若可能的话、将此减益转移至其他敌方单位身上。触发4次后解除此减益。
		/// </summary>
        public static string Buff_B_Rien_Prediction = "B_Rien_Prediction";
		/// <summary>
		/// <sprite name="Rien_Target"><color=#C0392B>食指的指令对象</color>
		/// 受到施加者的伤害提高10%。
		/// </summary>
        public static string Buff_B_Rien_Target = "B_Rien_Target";
		/// <summary>
		/// <sprite name="Rien_Mark"><color=#42DBFF>指令的印记</color>
		/// 本回合的指令目标。打出这张技能即视为执行指令。
		/// </summary>
        public static string SkillKeyword_Keyword_Rien_Mark = "Keyword_Rien_Mark";
		/// <summary>
		/// 里恩
		/// Passive:
		/// 固定能力锁定为【不足之处填补三次】。
		/// 使用里恩专属技能时，可以获得1层<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>；每个技能仅可获得1次。
		/// 回合开始时，若手中没有自己的攻击技能，使用固定能力【不足之处填补三次】。
		/// 回合开始时，用<sprite name="Rien_Mark"><color=#42DBFF>指令的印记</color>标记1个敌人和1个手中的自己的攻击技能。
		/// 回合结束时，若使用了被标记的技能，获得1层<sprite name="Rien_Grace"><color=#E6C36A>指令加护</color>；若该技能攻击了被标记的敌人，改为获得3层。
		/// 若未执行指令，获得1层<sprite name="Rien_Fortuna"><color=#C0392B>业【福尔图娜】</color>。回合开始时因手中没有自己的攻击技能而无法标记时，本回合不会获得<sprite name="Rien_Fortuna"><color=#C0392B>业【福尔图娜】</color>。
		/// </summary>
        public static string Character_Rien = "Rien";
		/// <summary>
		/// <color=#42DBFF>指令的印记</color>
		/// 本回合的指令目标。打出这张技能即视为执行指令。
		/// </summary>
        public static string SkillExtended_SE_Rien_Mark = "SE_Rien_Mark";
        public static string SkillEffect_SE_S_S_Rien_0 = "SE_S_S_Rien_0";
        public static string SkillEffect_SE_S_S_Rien_1 = "SE_S_S_Rien_1";
        public static string SkillEffect_SE_S_S_Rien_2 = "SE_S_S_Rien_2";
        public static string SkillEffect_SE_S_S_Rien_3 = "SE_S_S_Rien_3";
        public static string SkillEffect_SE_S_S_Rien_6 = "SE_S_S_Rien_6";
        public static string SkillEffect_SE_S_S_Rien_7 = "SE_S_S_Rien_7";
        public static string SkillEffect_SE_S_S_Rien_8 = "SE_S_S_Rien_8";
        public static string SkillEffect_SE_S_S_Rien_9 = "SE_S_S_Rien_9";
        public static string SkillEffect_SE_T_S_Rien_1 = "SE_T_S_Rien_1";
        public static string SkillEffect_SE_T_S_Rien_2 = "SE_T_S_Rien_2";
        public static string SkillEffect_SE_T_S_Rien_3 = "SE_T_S_Rien_3";
        public static string SkillEffect_SE_T_S_Rien_4 = "SE_T_S_Rien_4";
        public static string SkillEffect_SE_T_S_Rien_5 = "SE_T_S_Rien_5";
        public static string SkillEffect_SE_T_S_Rien_5_Applause = "SE_T_S_Rien_5_Applause";
        public static string SkillEffect_SE_T_S_Rien_5_Frozen = "SE_T_S_Rien_5_Frozen";
        public static string SkillEffect_SE_T_S_Rien_7 = "SE_T_S_Rien_7";
        public static string SkillEffect_SE_T_S_Rien_8 = "SE_T_S_Rien_8";
        public static string SkillEffect_SE_T_S_Rien_9 = "SE_T_S_Rien_9";
        public static string SkillEffect_SE_T_S_Rien_LucyD = "SE_T_S_Rien_LucyD";
        public static string SkillEffect_SE_T_S_Rien_Rare_1 = "SE_T_S_Rien_Rare_1";
        public static string SkillEffect_SE_T_S_Rien_Rare_2 = "SE_T_S_Rien_Rare_2";
		/// <summary>
		/// 不足之处填补三次
		/// 随机展示1张专属普通技能，选择其中一张生成，附带放逐、2回合后弃牌。
		/// 优先展示还未使用的技能。
		/// </summary>
        public static string Skill_S_Rien_0 = "S_Rien_0";
		/// <summary>
		/// 施加重量下压，破坏身体
		/// 释放时，使手中的随机1个攻击技能附带迅速。
		/// </summary>
        public static string Skill_S_Rien_1 = "S_Rien_1";
		/// <summary>
		/// 立起刃端，刺入至核心
		/// 释放时，获得 &a 保护罩<color=#FF7A33>(攻击力的50%)</color>。
		/// </summary>
        public static string Skill_S_Rien_2 = "S_Rien_2";
		/// <summary>
		/// 横置刀刃，如绝息般斩切
		/// 击杀敌人时，返还消耗的法力值。
		/// </summary>
        public static string Skill_S_Rien_3 = "S_Rien_3";
		/// <summary>
		/// 挥舞下压，令其倒伏于地
		/// 改变所有敌人的嘲讽状态。
		/// 优先抽取1个自己的技能。
		/// </summary>
        public static string Skill_S_Rien_4 = "S_Rien_4";
		/// <summary>
		/// 瞄准一点，使其内部震荡
		/// 释放时，生成一张「将冻结之血缠绕三百三十次」，附带放逐、2回合后弃牌。
		/// </summary>
        public static string Skill_S_Rien_5 = "S_Rien_5";
		/// <summary>
		/// 于无声之掌声中沉醉，无言而悲怆地贯穿
		/// 无视目标的防御力。
		/// </summary>
        public static string Skill_S_Rien_5_Applause = "S_Rien_5_Applause";
		/// <summary>
		/// 将冻结之血缠绕三百三十次
		/// 释放时，生成一张「于无声之掌声中沉醉，无言而悲怆地贯穿」，附带放逐、2回合后弃牌。
		/// </summary>
        public static string Skill_S_Rien_5_Frozen = "S_Rien_5_Frozen";
		/// <summary>
		/// 压低刃轨，剥离残留
		/// </summary>
        public static string Skill_S_Rien_6 = "S_Rien_6";
		/// <summary>
		/// 粉碎声音，踏平思维
		/// 施加(90%)<sprite=2>眩晕。
		/// 以倒计时为1或9+的敌人为目标时，眩晕成功率提升至155%。
		/// </summary>
        public static string Skill_S_Rien_7 = "S_Rien_7";
		/// <summary>
		/// 刺入静寂的心，贯穿记忆
		/// </summary>
        public static string Skill_S_Rien_8 = "S_Rien_8";
		/// <summary>
		/// 以淬炼锋利的秘技，斩落其形
		/// 击杀敌人时，或仅攻击一个敌人时，以一半的伤害再次释放。
		/// </summary>
        public static string Skill_S_Rien_9 = "S_Rien_9";
		/// <summary>
		/// 谨遵指令之意
		/// </summary>
        public static string Skill_S_Rien_LucyD = "S_Rien_LucyD";
		/// <summary>
		/// 仿造的一生
		/// 战斗开始时，将这个技能放在牌堆顶。
		/// </summary>
        public static string Skill_S_Rien_Rare_1 = "S_Rien_Rare_1";
		/// <summary>
		/// Furioso-Replica
		/// 若本技能被<sprite name="Rien_Mark"><color=#42DBFF>指令的印记</color>标记，则使本技能造成的伤害+20%。
		/// 释放后，根据<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>的层数，重复释放该技能。
		/// 那之后，清空<sprite name="Rien_Hermes"><color=#5DADE2>代行【赫尔墨斯】</color>的层数。
		/// </summary>
        public static string Skill_S_Rien_Rare_2 = "S_Rien_Rare_2";

    }

    public static class ModLocalization
    {

    }
}