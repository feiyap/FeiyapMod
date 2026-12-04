using DarkTonic.MasterAudio;
using UnityEngine;

namespace Callisto
{
    /// <summary>
    /// 战斗语音。名字对应 Audio 目录里的音效。
    /// </summary>
    public static class CallistoAudio
    {
        static readonly string[] Rib =
        {
            "Callisto_Rib_1",
            "Callisto_Rib_2"
        };

        static readonly string[] Melody =
        {
            "Callisto_Melody_1"
        };

        static readonly string[] Close =
        {
            "Callisto_Close_1",
            "Callisto_Close_2"
        };

        public static void Play(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            MasterAudio.PlaySound(name, 1f, null, 0f, null, null, false, false);
        }

        /// <summary>
        /// 追加攻击和免费打出不播语音，避免同一段台词连响。
        /// </summary>
        public static void PlaySkill(Skill skill, string[] clips)
        {
            if (skill == null || skill.PlusHit || skill.FreeUse || clips == null || clips.Length == 0)
            {
                return;
            }
            Play(clips[Random.Range(0, clips.Length)]);
        }

        public static void PlayRib(Skill skill)
        {
            PlaySkill(skill, Rib);
        }

        public static void PlayMelody(Skill skill)
        {
            PlaySkill(skill, Melody);
        }

        public static void PlayClose(Skill skill)
        {
            PlaySkill(skill, Close);
        }
    }
}
