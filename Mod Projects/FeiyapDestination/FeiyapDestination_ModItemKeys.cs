using ChronoArkMod;
namespace FeiyapDestination
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 百巧手
		/// 每层：攻击力+1，治疗力+1。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Baiqiao = "B_FeiyapDestination_Baiqiao";
		/// <summary>
		/// 防护墙
		/// 保护罩。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Barrier = "B_FeiyapDestination_Barrier";
		/// <summary>
		/// 体内灼烧
		/// 每回合受到<color=purple>痛苦伤害</color>。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Burn = "B_FeiyapDestination_Burn";
		/// <summary>
		/// 大死一番
		/// 每获得 1 层“<color=#FF69B4>莲心</color>”，抽 1 张牌。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Daishi = "B_FeiyapDestination_Daishi";
		/// <summary>
		/// 月华
		/// 本回合每层使造成的伤害提高5%。
		/// </summary>
        public static string Buff_B_FeiyapDestination_EquipAtk = "B_FeiyapDestination_EquipAtk";
		/// <summary>
		/// 你的血如泪水般涓涓流下
		/// 拥有保护体力极限时，攻击伤害的25%转化为治疗。回合开始时获得保护罩<color=#00E5EE>(最大体力值的20%)</color>。痛苦抵抗率+80%。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Inherit_Feiyap = "B_FeiyapDestination_Inherit_Feiyap";
		/// <summary>
		/// 你的法术如过时玩具般无聊透顶
		/// 交替使用攻击与治疗技能时获得百巧手。每场战斗一次濒死抵消伤害。弱化抵抗率+80%。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Inherit_Mage = "B_FeiyapDestination_Inherit_Mage";
		/// <summary>
		/// 你的刀如樱花般凋零消散
		/// 受到伤害时若有自己的技能处于倒计时，本回合攻击力提升该伤害值。每回合一次，丢弃技能时抽 1。干扰抵抗率+80%。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Inherit_Tank = "B_FeiyapDestination_Inherit_Tank";
		/// <summary>
		/// <color=#F1C40F>剑圣心</color>
		/// </summary>
        public static string Buff_B_FeiyapDestination_Kenshin = "B_FeiyapDestination_Kenshin";
		/// <summary>
		/// <color=#FF69B4>莲心</color>
		/// 莲如雪，莲映月，莲生花，莲照雪月花。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Lianxin = "B_FeiyapDestination_Lianxin";
		/// <summary>
		/// 黄金瞳标记
		/// 被标记的敌人受到任意绯夜氏攻击时，消耗标记，其他绯夜氏发起追击。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Mark = "B_FeiyapDestination_Mark";
		/// <summary>
		/// 無我夢中
		/// 依据自身职业的不同，获得不同的效果：
		/// 免许皆传：“<color=#FF69B4>莲心</color>”和“<color=#F1C40F>剑圣心</color>”的持续时间变为永久，施加“<color=#E74C3C>剑痕</color>”成功时额外施加 1 层；
		/// 流风遗韵：每回合一次，拦截攻击后，立即对伤害来源免费释放 1 次“胧夜舟”；若持有“残心斩”，则改为消耗“残心斩”，释放“枯山水”。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Muga = "B_FeiyapDestination_Muga";
		/// <summary>
		/// <color=#E74C3C>剑痕</color>
		/// 叠加至7层后，每层额外使受到伤害量+10%，回合结束时重置至 1 层。
		/// 部分技能会撕裂伤口，此时每层<color=#E74C3C>剑痕</color>会造成 <color=purple>&a 点痛苦伤害</color><color=#FF7A33>(&user攻击力的10%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Pozhan = "B_FeiyapDestination_Pozhan";
		/// <summary>
		/// 终点护盾
		/// 保护罩。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Shield = "B_FeiyapDestination_Shield";
		/// <summary>
		/// 银碗盛雪
		/// 每个回合开始时，将 1 点法力值变为<color=#00BFFF>真</color>法力值。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Silver = "B_FeiyapDestination_Silver";
		/// <summary>
		/// 雪将至
		/// 持续时间结束时，受到 <color=purple>&a 痛苦伤害</color><color=#00E5EE>(自身最大体力值的50%)</color>。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Snow = "B_FeiyapDestination_Snow";
		/// <summary>
		/// 缘起
		/// 每层提供 1% 暴击率提升。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Yuanqi = "B_FeiyapDestination_Yuanqi";
		/// <summary>
		/// 残心斩
		/// 下个回合开始时，生成“枯山水”，移除这个增益。
		/// 持有增益期间，每次受到攻击或闪避攻击都会获得 1 层<color=#F1C40F>剑圣心</color>，且不会因为受到伤害导致无法战斗，但自身无法打出攻击技能。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Zanxin = "B_FeiyapDestination_Zanxin";
		/// <summary>
		/// 诸我自在
		/// 每层使回合开始时过载减少 2 点（可为负）。
		/// </summary>
        public static string Buff_B_FeiyapDestination_Zhuzi = "B_FeiyapDestination_Zhuzi";
		/// <summary>
		/// 月下美人
		/// 攻击力+3
		/// 闪避率+5%
		/// 每个回合开始时，将 1 点法力值变为真法力值。
		/// 自身每次获得或失去增益效果的层数时，在本回合获得+5%攻击力，最多叠加6层。
		/// <color=#919191>月下见刀影，刀影即美人。</color>
		/// </summary>
        public static string Item_Equip_E_FeiyapDestination_0 = "E_FeiyapDestination_0";
		/// <summary>
		/// 终点·绯夜氏
		/// Passive:
		/// <<Any>>
		/// <b>莲心守月</b>
		/// 每个回合开始时，将 1 点法力值变为<color=#00BFFF>真</color>法力值。<color=#00BFFF>真</color>法力值在回合结束时保留，且于普通法力值之后被使用、消耗。每当有 1 点<color=#00BFFF>真</color>法力值被消耗时，绯夜氏获得 1 层<color=#FF69B4>莲心</color>，持续 2 回合。
		/// <</Any>>
		/// <<Offense>>
		/// <b>免许皆传</b>
		/// 每层<color=#FF69B4>莲心</color>还会提供 10% 暴击伤害提升。
		/// <</Offense>>
		/// <<Defense>>
		/// <b>流风遗韵</b>
		/// 当其他角色受到攻击时，消耗 1 层<color=#FF69B4>莲心</color>，绯夜氏拦截此次攻击、使该伤害降低（5x自身等级）点。
		/// <</Defense>>
		/// <<PAGE>>
		/// <<Any>>
		/// <b>立処皆真</b>
		/// 绯夜氏在命中、暴击、闪避上始终持有优势。
		/// <</Any>>
		/// <<Any>>
		/// <b>活殺自在</b>
		/// 在角色界面新增转职按钮：在{OffenseJob}和{DefenseJob}中来回切换。切换时，会生效对应职业的被动能力、而另一个会失效。
		/// <</Any>>
		/// <<Any>>
		/// <b>东方侍缘起</b>
		/// 绯夜氏每与一名角色并肩作战、并完成过循环，战斗开始时获得 1 层“缘起”。每层“缘起”提供 1% 暴击率提升。
		/// <</Any>>
		/// <<PAGE>>
		/// <<Any>>
		/// <b>诸我回响的黄金瞳</b>
		/// 队伍中每有 1 名除自己以外的“绯夜氏”，回合开始时，标记 1 个敌人。所有“绯夜氏”对被标记的敌人发起攻击时，消耗标记，其他“绯夜氏”会对该敌人发起追击。
		/// <</Any>>
		/// <<EighthLocked>>
		/// <b>秘而不宣的第八个文字</b>
		/// 绯夜氏的身上似乎隐藏着更多秘密……（获得金信物时解锁详情。）
		/// <</EighthLocked>>
		/// <<EighthUnlocked>>
		/// <b>第八个绯生之文字</b>
		/// 使用法力进行“等待”时，若手牌最上方的技能持有者为除自己外的“绯夜氏”，立即杀死她。
		/// 杀死其他“绯夜氏”时，或是战斗开始时每有 1 名已死亡的“绯夜氏”，都将获得 1 层“诸我自在”，并且所有持有者为那个“绯夜氏”的技能转移给自己。每有 1 层“诸我自在”，回合开始时过载减少 2 点（可以为负）。
		/// 绯夜氏 / 剑圣·绯夜氏 / 魔女·绯夜氏：分别继承对应的诸我回响效果。
		/// <</EighthUnlocked>>
		/// </summary>
        public static string Character_FeiyapDestination = "FeiyapDestination";
        public static string SkillEffect_SE_S_S_FeiyapDestination_0 = "SE_S_S_FeiyapDestination_0";
        public static string SkillEffect_SE_S_S_FeiyapDestination_4 = "SE_S_S_FeiyapDestination_4";
        public static string SkillEffect_SE_S_S_FeiyapDestination_5 = "SE_S_S_FeiyapDestination_5";
        public static string SkillEffect_SE_S_S_FeiyapDestination_Rare_1 = "SE_S_S_FeiyapDestination_Rare_1";
        public static string SkillEffect_SE_S_S_FeiyapDestination_Rare_3 = "SE_S_S_FeiyapDestination_Rare_3";
        public static string SkillEffect_SE_Tick_B_FeiyapDestination_Burn = "SE_Tick_B_FeiyapDestination_Burn";
        public static string SkillEffect_SE_T_S_FeiyapDestination_0 = "SE_T_S_FeiyapDestination_0";
        public static string SkillEffect_SE_T_S_FeiyapDestination_1 = "SE_T_S_FeiyapDestination_1";
        public static string SkillEffect_SE_T_S_FeiyapDestination_2 = "SE_T_S_FeiyapDestination_2";
        public static string SkillEffect_SE_T_S_FeiyapDestination_3 = "SE_T_S_FeiyapDestination_3";
        public static string SkillEffect_SE_T_S_FeiyapDestination_6 = "SE_T_S_FeiyapDestination_6";
        public static string SkillEffect_SE_T_S_FeiyapDestination_Chase_Feiyap = "SE_T_S_FeiyapDestination_Chase_Feiyap";
        public static string SkillEffect_SE_T_S_FeiyapDestination_Chase_Mage = "SE_T_S_FeiyapDestination_Chase_Mage";
        public static string SkillEffect_SE_T_S_FeiyapDestination_Chase_Tank = "SE_T_S_FeiyapDestination_Chase_Tank";
        public static string SkillEffect_SE_T_S_FeiyapDestination_P = "SE_T_S_FeiyapDestination_P";
        public static string SkillEffect_SE_T_S_FeiyapDestination_Rare_2 = "SE_T_S_FeiyapDestination_Rare_2";
		/// <summary>
		/// 胧夜舟
		/// 命中时，将 1 点法力值变为<color=#00BFFF>真</color>法力值。
		/// 暴击时，将 1 点法力值变为<color=#00BFFF>真</color>法力值。
		/// </summary>
        public static string Skill_S_FeiyapDestination_0 = "S_FeiyapDestination_0";
		/// <summary>
		/// 乱江山
		/// 优先消耗<color=#00BFFF>真</color>法力值。
		/// 暴击时，额外进行一次 &a 伤害的斩击<color=#FF7A33>(攻击力的80%)</color>。
		/// 若完全使用<color=#00BFFF>真</color>法力值打出，额外进行一次 &a 伤害的斩击<color=#FF7A33>(攻击力的80%)</color>。
		/// 每次额外斩击同样施加<color=#E74C3C>剑痕</color>。
		/// </summary>
        public static string Skill_S_FeiyapDestination_1 = "S_FeiyapDestination_1";
		/// <summary>
		/// 花鸟风月
		/// 优先消耗<color=#00BFFF>真</color>法力值。
		/// 进行合计四次攻击。
		/// 治疗自身伤害量25%的体力。
		/// 每次攻击都会触发撕裂伤口。
		/// 若完全使用<color=#00BFFF>真</color>法力值打出，每次攻击都会移除自身 1 个减益效果。
		/// 每次暴击都会将 1 点法力值变为<color=#00BFFF>真</color>法力值。
		/// </summary>
        public static string Skill_S_FeiyapDestination_2 = "S_FeiyapDestination_2";
		/// <summary>
		/// 幾星霜
		/// 每经过 1 个回合，这个技能的伤害提升1.1倍，额外施加 1 层【<color=#E74C3C>剑痕</color>】。
		/// 当前伤害：&a
		/// </summary>
        public static string Skill_S_FeiyapDestination_3 = "S_FeiyapDestination_3";
		/// <summary>
		/// 居合的极意
		/// </summary>
        public static string Skill_S_FeiyapDestination_4 = "S_FeiyapDestination_4";
		/// <summary>
		/// 雪将至
		/// </summary>
        public static string Skill_S_FeiyapDestination_5 = "S_FeiyapDestination_5";
		/// <summary>
		/// 月将盈
		/// 优先消耗<color=#00BFFF>真</color>法力值。
		/// 若完全使用<color=#00BFFF>真</color>法力值打出，根据命中的敌人数量，获得等量层数的【<color=#F1C40F>剑圣心</color>】。
		/// </summary>
        public static string Skill_S_FeiyapDestination_6 = "S_FeiyapDestination_6";
		/// <summary>
		/// 花将散
		/// 放逐目标技能。
		/// 那之后，抽取 2 个类型相同的技能（攻击技能、治疗技能、其他技能），优先抽取相同持有者的技能。
		/// 根据被放逐的技能的费用，获得等量层数的【<color=#F1C40F>剑圣心</color>】。
		/// </summary>
        public static string Skill_S_FeiyapDestination_7 = "S_FeiyapDestination_7";
		/// <summary>
		/// 叶隐
		/// 将至多3点法力值转换为<color=#00BFFF>真</color>法力值。
		/// 每少转化1点法力值，获得1层【<color=#FF69B4>莲心</color>】。
		/// </summary>
        public static string Skill_S_FeiyapDestination_8 = "S_FeiyapDestination_8";
		/// <summary>
		/// 绯夜氏追击
		/// 诸我回响：35%倍率。施加1层体内灼烧。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Chase_Feiyap = "S_FeiyapDestination_Chase_Feiyap";
		/// <summary>
		/// 魔女·绯夜氏追击
		/// 诸我回响：35%倍率。连锁治疗自己伤害量100%的体力。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Chase_Mage = "S_FeiyapDestination_Chase_Mage";
		/// <summary>
		/// 剑圣·绯夜氏追击
		/// 诸我回响：35%倍率，攻击两次。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Chase_Tank = "S_FeiyapDestination_Chase_Tank";
		/// <summary>
		/// 三碗半
		/// 抽取 2 个技能，恢复 2 点法力值。
		/// 每次使用后，在本场战斗中费用提升 1 点。
		/// </summary>
        public static string Skill_S_FeiyapDestination_LucyD = "S_FeiyapDestination_LucyD";
		/// <summary>
		/// 枯山水
		/// 15%倍率。
		/// 消耗所有<color=#00BFFF>真</color>法力值和<color=#F1C40F>剑圣心</color>层数。
		/// 每消耗 1 点，额外追加 1 次攻击，造成 &a 伤害<color=#FF7A33>(攻击力的15%)</color>。
		/// 每有 1 层<color=#FF69B4>莲心</color>，使每段攻击造成伤害提升 &b 点<color=#FF7A33>(攻击力的10%)</color>。
		/// 每次攻击都会触发撕裂伤口。
		/// 当前总伤害为：&c x &d次 = &e
		/// </summary>
        public static string Skill_S_FeiyapDestination_P = "S_FeiyapDestination_P";
		/// <summary>
		/// 银碗盛雪
		/// 将当前剩余普通法力值全部转化为<color=#00BFFF>真</color>法力值。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Rare_1 = "S_FeiyapDestination_Rare_1";
		/// <summary>
		/// 斋时雨
		/// 获得 &a 点防护墙<color=#FF7A33>(攻击力的500%)</color>。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Rare_2 = "S_FeiyapDestination_Rare_2";
		/// <summary>
		/// 無我夢中
		/// 战斗开始时，放在牌堆最上方。
		/// </summary>
        public static string Skill_S_FeiyapDestination_Rare_3 = "S_FeiyapDestination_Rare_3";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// 전직
		/// English:
		/// Switch Job
		/// Japanese:
		/// 転職
		/// Chinese:
		/// 转职
		/// Chinese-TW:
		/// 轉職
		/// </summary>
        public static string UIJobSwitch_Button => ModManager.getModInfo("FeiyapDestination").localizationInfo.SystemLocalizationUpdate("UI/JobSwitch_Button");
		/// <summary>
		/// Korean:
		/// 유풍유운·종점
		/// English:
		/// Ryufu Defense
		/// Japanese:
		/// 流風遺韻・終点
		/// Chinese:
		/// 流风遗韵·终点·绯夜氏
		/// Chinese-TW:
		/// 流風遺韻·終點·緋夜氏
		/// </summary>
        public static string UIJobSwitch_Defense => ModManager.getModInfo("FeiyapDestination").localizationInfo.SystemLocalizationUpdate("UI/JobSwitch_Defense");
		/// <summary>
		/// Korean:
		/// 면역개전·종점
		/// English:
		/// Menkyo Offense
		/// Japanese:
		/// 免許皆伝・終点
		/// Chinese:
		/// 免许皆传·终点·绯夜氏
		/// Chinese-TW:
		/// 免許皆傳·終點·緋夜氏
		/// </summary>
        public static string UIJobSwitch_Offense => ModManager.getModInfo("FeiyapDestination").localizationInfo.SystemLocalizationUpdate("UI/JobSwitch_Offense");
		/// <summary>
		/// Korean:
		/// 다음
		/// English:
		/// Next
		/// Japanese:
		/// 次へ
		/// Chinese:
		/// 下一页
		/// Chinese-TW:
		/// 下一頁
		/// </summary>
        public static string UIPassivePage_Next => ModManager.getModInfo("FeiyapDestination").localizationInfo.SystemLocalizationUpdate("UI/PassivePage_Next");
		/// <summary>
		/// Korean:
		/// 이전
		/// English:
		/// Prev
		/// Japanese:
		/// 前へ
		/// Chinese:
		/// 上一页
		/// Chinese-TW:
		/// 上一頁
		/// </summary>
        public static string UIPassivePage_Prev => ModManager.getModInfo("FeiyapDestination").localizationInfo.SystemLocalizationUpdate("UI/PassivePage_Prev");

    }
}