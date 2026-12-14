using ChronoArkMod;
namespace WisdomTrial
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 智慧试炼
		/// 战斗仅持续5个回合，5个回合结束后强制停止战斗。
		/// 本场战斗结束后，我方生命恢复至战斗开始时的状态。
		/// </summary>
        public static string Buff_B_WisdomTrial = "B_WisdomTrial";
		/// <summary>
		/// 证明你不是！
		/// 抽牌改为从牌库展示4个技能，选择其中1个抽到手中。
		/// <color=red>猪！将接管你的出牌阶段！</color>
		/// </summary>
        public static string Buff_B_WisdomTrial_Round = "B_WisdomTrial_Round";
        public static string Character_Skin_Lucy_Zhu = "Lucy_Zhu";
        public static string EnemyQueue_Queue_WisdomTrial = "Queue_WisdomTrial";
		/// <summary>
		/// 智慧试炼
		/// 象征智慧的杖之徽章散发着充盈的光芒。
		/// 面对试炼，证明自己的智慧吧。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_RE_WisdomTrial = "RE_WisdomTrial";
        public static string SkillEffect_SE_T_S_WisdomTrial_Charge = "SE_T_S_WisdomTrial_Charge";
		/// <summary>
		/// 哼唧！
		/// 抽到时立即释放。
		/// 抽取 3 个技能。
		/// 猪！将在本回合接管你的出牌阶段！
		/// </summary>
        public static string Skill_S_Lucy_Zhu = "S_Lucy_Zhu";
		/// <summary>
		/// 哼唧！+
		/// 抽到时立即释放。
		/// 抽取 3 个技能，恢复 3 点法力值。
		/// 猪！将在本回合接管你的出牌阶段！
		/// </summary>
        public static string Skill_S_Lucy_Zhu_Plus = "S_Lucy_Zhu_Plus";
		/// <summary>
		/// 幻影冲撞
		/// </summary>
        public static string Skill_S_WisdomTrial_Charge = "S_WisdomTrial_Charge";
		/// <summary>
		/// 猪
		/// </summary>
        public static string Enemy_WisdomTrial_Pig = "WisdomTrial_Pig";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// 내가 대신 싸워줄게!
		/// English:
		/// Let me fight for you!
		/// Japanese:
		/// 代わりに戦わせてよ！
		/// Chinese:
		/// 请让我帮你战斗吧！
		/// Chinese-TW:
		/// 請讓我幫你戰鬥吧！
		/// </summary>
        public static string WisdomTrialPigIntro => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/PigIntro");
		/// <summary>
		/// Korean:
		/// 또 필요하면 언제든 불러줘!
		/// English:
		/// Call me whenever you need me again!
		/// Japanese:
		/// また用があったら呼んでね！
		/// Chinese:
		/// 还有需要就呼唤我吧！
		/// Chinese-TW:
		/// 還有需要就呼喚我吧！
		/// </summary>
        public static string WisdomTrialPigOutro => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/PigOutro");
		/// <summary>
		/// Korean:
		/// 어이쿠! 저 녀석들의 분노는 나 대신 좀 받아줘! 난 먼저 실례할게!
		/// English:
		/// Oops! Please take their wrath for me! I'll be taking my leave now!
		/// Japanese:
		/// おっと！あいつらの怒りは代わりに受けてね！じゃあお先に失礼するよ！
		/// Chinese:
		/// 哎呀！麻烦你代替我承受它们的怒火！我要先告辞了！
		/// Chinese-TW:
		/// 哎呀！麻煩你代替我承受牠們的怒火！我要先告辭了！
		/// </summary>
        public static string WisdomTrialPigOutroZeroKill => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/PigOutroZeroKill");
		/// <summary>
		/// Korean:
		/// 덱에서 공개된 스킬 중 1개를 선택해 패로 가져온다.
		/// English:
		/// Choose 1 of the revealed skills from your deck to draw.
		/// Japanese:
		/// 山札から公開されたスキルの中から1枚選んで手札に加える。
		/// Chinese:
		/// 从牌库展示的技能中选择 1 个抽到手中。
		/// Chinese-TW:
		/// 從牌庫展示的技能中選擇 1 個抽到手中。
		/// </summary>
        public static string WisdomTrialChooseDraw => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/ChooseDraw");
		/// <summary>
		/// Korean:
		/// 지혜의 시련 · 남은 턴: {0}
		/// English:
		/// Trial of Wisdom · Turns Left: {0}
		/// Japanese:
		/// 知恵の試練・残りターン：{0}
		/// Chinese:
		/// 智慧试炼 · 剩余回合：{0}
		/// Chinese-TW:
		/// 智慧試煉 · 剩餘回合：{0}
		/// </summary>
        public static string WisdomTrialTurnLeft => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/TurnLeft");
		/// <summary>
		/// Korean:
		/// 지혜의 시련 · 시련 종료
		/// English:
		/// Trial of Wisdom · Trial Ended
		/// Japanese:
		/// 知恵の試練・試練終了
		/// Chinese:
		/// 智慧试炼 · 试炼结束
		/// Chinese-TW:
		/// 智慧試煉 · 試煉結束
		/// </summary>
        public static string WisdomTrialTurnEnd => ModManager.getModInfo("WisdomTrial").localizationInfo.SystemLocalizationUpdate("WisdomTrial/TurnEnd");

    }
}