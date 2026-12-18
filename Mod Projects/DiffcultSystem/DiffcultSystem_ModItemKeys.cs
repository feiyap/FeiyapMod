using ChronoArkMod;
namespace DiffcultSystem
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 食髓知味
		/// </summary>
        public static string Buff_B_Endorphin_Addicted = "B_Endorphin_Addicted";
		/// <summary>
		/// 坚韧不拔
		/// </summary>
        public static string Buff_B_Endorphin_PersistentResist = "B_Endorphin_PersistentResist";
		/// <summary>
		/// 同舟共济
		/// </summary>
        public static string Buff_B_UnifiedDebuff = "B_UnifiedDebuff";
		/// <summary>
		/// 食髓知味
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 速度+2。
		/// + 每回合抽取6个技能，回合结束时丢弃所有技能。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 速度小于3时，回合结束所有队员获得「食髓知味」（持续2回合，受到伤害+33%）。
		/// </summary>
        public static string Item_Passive_Endorphin_Addicted = "Endorphin_Addicted";
		/// <summary>
		/// 平心定气
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 过载值不会影响技能法力值变动。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 迅速技能将同时影响倒计时。
		/// </summary>
        public static string Item_Passive_Endorphin_Composed = "Endorphin_Composed";
		/// <summary>
		/// 循循善诱
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 每经过一个区域，战斗开始时获得1点法力值。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 除去BOSS战斗外，所有战斗改为发生在事件格。
		/// </summary>
        public static string Item_Passive_Endorphin_Guiding = "Endorphin_Guiding";
		/// <summary>
		/// 内陆帝国
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 战斗时结束获得4个额外的战利品。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 背包格子数-3。
		/// </summary>
        public static string Item_Passive_Endorphin_InlandEmpire = "Endorphin_InlandEmpire";
		/// <summary>
		/// 标新立异
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 队员升级时，额外选择一次技能。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 战斗开始时，只会抽取1名队员的技能。
		/// </summary>
        public static string Item_Passive_Endorphin_Innovative = "Endorphin_Innovative";
		/// <summary>
		/// 天人感应
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 可选事件数+1。
		/// + 可选选项数+1。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// </summary>
        public static string Item_Passive_Endorphin_Mystical = "Endorphin_Mystical";
		/// <summary>
		/// 疑神疑鬼
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 战斗开始时，在抽牌堆中随机加入一张露西技能。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 战斗部分的数字信息均不可视。
		/// </summary>
        public static string Item_Passive_Endorphin_Paranoid = "Endorphin_Paranoid";
		/// <summary>
		/// 坚韧不拔
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 队伍受到伤害-10%
		/// + 场上有3个及以上敌人时获得保护体力极限。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 敌人拥有30%濒死抵抗。
		/// </summary>
        public static string Item_Passive_Endorphin_Persistent = "Endorphin_Persistent";
		/// <summary>
		/// 鬼祟玲珑
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 露西技能法力值固定为0。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 法力值上限为3。
		/// - 攻击时，随机获得法力值。
		/// </summary>
        public static string Item_Passive_Endorphin_Sly = "Endorphin_Sly";
		/// <summary>
		/// 同舟共济
		/// <color=#98F5FF><b>+ 协调</b></color>
		/// + 队员最大体力值+5。
		/// + 濒死状态队员每受到攻击时抽取1个技能。
		/// <color=#FFDEAD><b>- 拮抗</b></color>
		/// - 回合开始时，敌人极大概率以体力值最低的队员作为技能对象。
		/// </summary>
        public static string Item_Passive_Endorphin_Unified = "Endorphin_Unified";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean: 엔도르핀
		/// English: Endorphin
		/// Japanese: エンドルフィン
		/// Chinese: 脑啡肽
		/// Chinese-TW: 腦啡肽
		/// </summary>
        public static string EndorphinTitle => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/Title");
		/// <summary>
		/// Korean: 해당 엔도르핀을 활성화하면 이번 조사 동안 다음과 같은 효과를 얻습니다.
		/// English: Enabling an Endorphin grants the following effects for the rest of this run.
		/// Japanese: 対応するエンドルフィンを有効にすると、今回の調査中、以下の効果を得ます。
		/// Chinese: 启用对应脑啡肽后，本次调查期间获得如下效果。
		/// Chinese-TW: 啟用對應腦啡肽後，本次調查期間獲得如下效果。
		/// </summary>
        public static string EndorphinDesc => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/Desc");
		/// <summary>
		/// Korean: 적용
		/// English: Apply
		/// Japanese: 適用
		/// Chinese: 应用
		/// Chinese-TW: 應用
		/// </summary>
        public static string EndorphinBtnApply => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/BtnApply");
		/// <summary>
		/// Korean: 활성화됨
		/// English: Enabled
		/// Japanese: 有効済み
		/// Chinese: 已启用
		/// Chinese-TW: 已啟用
		/// </summary>
        public static string EndorphinBtnActive => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/BtnActive");
		/// <summary>
		/// Korean: 나가기
		/// English: Leave
		/// Japanese: 離れる
		/// Chinese: 离开
		/// Chinese-TW: 離開
		/// </summary>
        public static string EndorphinBtnLeave => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/BtnLeave");
		/// <summary>
		/// Korean: 클릭하여 엔도르핀 효과를 활성화하거나 확인합니다.\n현재 활성화된 엔도르핀이 없습니다.
		/// English: Click to enable or view Endorphin effects.\nNo Endorphin is currently enabled.
		/// Japanese: クリックしてエンドルフィン効果の有効化・確認ができます。\n現在有効なエンドルフィンはありません。
		/// Chinese: 点击开启或查看脑啡肽效果。\n当前未启用任何脑啡肽。
		/// Chinese-TW: 點擊開啟或查看腦啡肽效果。\n目前未啟用任何腦啡肽。
		/// </summary>
        public static string EndorphinCampTooltipEmpty => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/CampTooltipEmpty");
		/// <summary>
		/// Korean: 활성화된 엔도르핀:
		/// English: Active Endorphins:
		/// Japanese: 有効中のエンドルフィン：
		/// Chinese: 已启用的脑啡肽：
		/// Chinese-TW: 已啟用的腦啡肽：
		/// </summary>
        public static string EndorphinCampTooltipActiveHeader => ModManager.getModInfo("DiffcultSystem").localizationInfo.SystemLocalizationUpdate("Endorphin/CampTooltipActiveHeader");
    }
}