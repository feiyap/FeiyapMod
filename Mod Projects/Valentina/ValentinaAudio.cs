using DarkTonic.MasterAudio;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 瓦伦希娜战斗语音和音效。名字对应模组 Audio 目录里的音效。
    /// </summary>
    public static class ValentinaAudio
    {
        public const string Reload = "Valentina_Reload";
        public const string Spend = "Valentina_Spend";
        public const string Dodge = "Valentina_Dodge";
        public const string Overheat = "Valentina_Overheat";
        public const string Dispose = "Valentina_Dispose";
        public const string HuntEnd = "Valentina_HuntEnd";

        private static readonly string[] Hurt =
        {
            "Valentina_Hurt_1",
            "Valentina_Hurt_2",
            "Valentina_Hurt_3",
            "Valentina_Hurt_4"
        };

        private static readonly string[] Bark = new string[5];

        static ValentinaAudio()
        {
            for (int i = 0; i < Bark.Length; i++)
            {
                Bark[i] = "Valentina_Bark_" + (i + 1).ToString("00");
            }
        }

        public static void Play(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            MasterAudio.PlaySound(name, 1f, null, 0f, null, null, false, false);
        }

        public static void PlayHurt()
        {
            Play(Hurt[Random.Range(0, Hurt.Length)]);
        }

        public static void PlayBark()
        {
            Play(Bark[Random.Range(0, Bark.Length)]);
        }

        public static void PlayAttack(Skill skill)
        {
            if (skill == null || skill.PlusHit || skill.FreeUse)
            {
                return;
            }
            PlayBark();
        }
    }
}
