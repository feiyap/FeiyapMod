using System.Collections.Generic;
using ChronoArkMod;
using I2.Loc;

namespace WisdomTrial
{
    /// <summary>
    /// 运行时系统文案本地化（优先读取 LangSystemDB.csv，缺失时按当前游戏语言走内置多语言回退）。
    /// </summary>
    public static class WisdomTrialLoc
    {
        public const string KeyPigIntro = "WisdomTrial/PigIntro";

        public const string KeyPigOutro = "WisdomTrial/PigOutro";

        public const string KeyPigOutroZeroKill = "WisdomTrial/PigOutroZeroKill";

        public const string KeyChooseDraw = "WisdomTrial/ChooseDraw";

        public const string KeyTurnLeft = "WisdomTrial/TurnLeft";

        public const string KeyTurnEnd = "WisdomTrial/TurnEnd";

        // 列顺序与 LangSystemDB.csv 一致：韩 / 英 / 日 / 简中 / 繁中
        private static readonly Dictionary<string, string[]> FallbackTable = new Dictionary<string, string[]>
        {
            {
                KeyPigIntro,
                new[]
                {
                    "내가 대신 싸워줄게!",
                    "Let me fight for you!",
                    "代わりに戦わせてよ！",
                    "请让我帮你战斗吧！",
                    "請讓我幫你戰鬥吧！"
                }
            },
            {
                KeyPigOutro,
                new[]
                {
                    "또 필요하면 언제든 불러줘!",
                    "Call me whenever you need me again!",
                    "また用があったら呼んでね！",
                    "还有需要就呼唤我吧！",
                    "還有需要就呼喚我吧！"
                }
            },
            {
                KeyPigOutroZeroKill,
                new[]
                {
                    "어이쿠! 저 녀석들의 분노는 나 대신 좀 받아줘! 난 먼저 실례할게!",
                    "Oops! Please take their wrath for me! I'll be taking my leave now!",
                    "おっと！あいつらの怒りは代わりに受けてね！じゃあお先に失礼するよ！",
                    "哎呀！麻烦你代替我承受它们的怒火！我要先告辞了！",
                    "哎呀！麻煩你代替我承受牠們的怒火！我要先告辭了！"
                }
            },
            {
                KeyChooseDraw,
                new[]
                {
                    "덱에서 공개된 스킬 중 1개를 선택해 패로 가져온다.",
                    "Choose 1 of the revealed skills from your deck to draw.",
                    "山札から公開されたスキルの中から1枚選んで手札に加える。",
                    "从牌库展示的技能中选择 1 个抽到手中。",
                    "從牌庫展示的技能中選擇 1 個抽到手中。"
                }
            },
            {
                KeyTurnLeft,
                new[]
                {
                    "지혜의 시련 · 남은 턴: {0}",
                    "Trial of Wisdom · Turns Left: {0}",
                    "知恵の試練・残りターン：{0}",
                    "智慧试炼 · 剩余回合：{0}",
                    "智慧試煉 · 剩餘回合：{0}"
                }
            },
            {
                KeyTurnEnd,
                new[]
                {
                    "지혜의 시련 · 시련 종료",
                    "Trial of Wisdom · Trial Ended",
                    "知恵の試練・試練終了",
                    "智慧试炼 · 试炼结束",
                    "智慧試煉 · 試煉結束"
                }
            }
        };

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            try
            {
                var info = ModManager.getModInfo("WisdomTrial");
                if (info != null && info.localizationInfo != null)
                {
                    string localized = info.localizationInfo.SystemLocalizationUpdate(key);
                    if (!string.IsNullOrEmpty(localized) && localized != key)
                    {
                        return localized;
                    }
                }
            }
            catch
            {
            }

            return Fallback(key);
        }

        public static string Format(string key, params object[] args)
        {
            string template = Get(key);
            if (args == null || args.Length == 0)
            {
                return template;
            }

            try
            {
                return string.Format(template, args);
            }
            catch
            {
                return template;
            }
        }

        private static string Fallback(string key)
        {
            if (!FallbackTable.TryGetValue(key, out string[] row) || row == null || row.Length < 5)
            {
                return key;
            }

            int idx = GetLanguageIndex();
            if (idx < 0 || idx >= row.Length || string.IsNullOrEmpty(row[idx]))
            {
                return row[3];
            }

            return row[idx];
        }

        private static int GetLanguageIndex()
        {
            string lang = string.Empty;
            try
            {
                lang = LocalizationManager.CurrentLanguage ?? string.Empty;
            }
            catch
            {
            }

            lang = lang.ToLowerInvariant();
            if (lang.IndexOf("korea") >= 0 || lang == "ko")
            {
                return 0;
            }

            if (lang.IndexOf("japan") >= 0 || lang == "ja")
            {
                return 2;
            }

            if (lang.IndexOf("tw") >= 0 || lang.IndexOf("trad") >= 0 || lang.IndexOf("hk") >= 0)
            {
                return 4;
            }

            if (lang.IndexOf("chinese") >= 0 || lang.IndexOf("zh") >= 0 || lang.IndexOf("cn") >= 0)
            {
                return 3;
            }

            if (lang.IndexOf("english") >= 0 || lang == "en")
            {
                return 1;
            }

            return 3;
        }
    }
}
