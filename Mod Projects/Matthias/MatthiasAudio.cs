using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Matthias
{
    /// <summary>
    /// 马蒂亚斯战斗语音。名字对应模组 Audio 目录里的音效。
    /// </summary>
    public static class MatthiasAudio
    {
        public const string Unwrap1 = "Matthias_Unwrap_1";
        public const string Unwrap2 = "Matthias_Unwrap_2";
        public const string Unwrap3 = "Matthias_Unwrap_3";
        public const string Execute1 = "Matthias_Execute_1";
        public const string Execute2 = "Matthias_Execute_2";
        public const string FoulCounter = "Matthias_Foul_Counter";

        private static readonly string[] CrushA =
        {
            "Matthias_Crush_A1",
            "Matthias_Crush_A2",
            "Matthias_Crush_A3"
        };

        private static readonly string[] CrushB =
        {
            "Matthias_Crush_B1",
            "Matthias_Crush_B2",
            "Matthias_Crush_B3"
        };

        private static readonly string[] Belly =
        {
            "Matthias_Belly_1",
            "Matthias_Belly_2"
        };

        private static readonly string[] FoulActive =
        {
            "Matthias_Foul_Active_1",
            "Matthias_Foul_Active_2",
            "Matthias_Foul_Active_3"
        };

        // 前一句的时长，多留一点空隙再接下一句。
        private static readonly float[] CrushAWait = { 0.77f, 1.48f };
        private static readonly float[] CrushBWait = { 0.78f, 1.41f };
        private static readonly float[] BellyWait = { 1.24f };

        private static readonly string[] All =
        {
            Unwrap1, Unwrap2, Unwrap3,
            CrushA[0], CrushA[1], CrushA[2],
            CrushB[0], CrushB[1], CrushB[2],
            Belly[0], Belly[1],
            Execute1, Execute2,
            FoulCounter, FoulActive[0], FoulActive[1], FoulActive[2]
        };

        private static int _token;

        public static void Play(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            Begin();
            Emit(name);
        }

        /// <summary>
        /// 仇怨重踏：两个三句序列里随机选一个，再按顺序播放。
        /// </summary>
        public static void PlayCrush()
        {
            if (Random.Range(0, 2) == 0)
            {
                PlaySequence(CrushA, CrushAWait);
            }
            else
            {
                PlaySequence(CrushB, CrushBWait);
            }
        }

        /// <summary>
        /// 剖开你的肚子、穿腹：两句按顺序播放。
        /// </summary>
        public static void PlayBelly()
        {
            PlaySequence(Belly, BellyWait);
        }

        /// <summary>
        /// 即刻处刑：两句里随机一句。
        /// </summary>
        public static void PlayExecute()
        {
            Play(Random.Range(0, 2) == 0 ? Execute1 : Execute2);
        }

        /// <summary>
        /// 反击打出犯规时用反击台词，主动打出时在三句里随机。
        /// </summary>
        public static void PlayFoul(Skill skill)
        {
            if (skill != null && (skill.PlusHit || skill.FreeUse))
            {
                Play(FoulCounter);
                return;
            }
            Play(FoulActive[Random.Range(0, FoulActive.Length)]);
        }

        private static void PlaySequence(string[] names, float[] waits)
        {
            if (names == null || names.Length == 0)
            {
                return;
            }
            int token = Begin();
            Emit(names[0]);
            if (names.Length == 1 || BattleSystem.instance == null)
            {
                return;
            }
            BattleSystem.instance.StartCoroutine(Follow(token, names, waits));
        }

        private static IEnumerator Follow(int token, string[] names, float[] waits)
        {
            for (int i = 1; i < names.Length; i++)
            {
                float wait = waits != null && i - 1 < waits.Length ? waits[i - 1] : 1f;
                yield return new WaitForSecondsRealtime(wait);
                if (token != _token)
                {
                    yield break;
                }
                Emit(names[i]);
            }
        }

        private static int Begin()
        {
            _token++;
            for (int i = 0; i < All.Length; i++)
            {
                MasterAudio.StopAllOfSound(All[i]);
            }
            return _token;
        }

        private static void Emit(string name)
        {
            MasterAudio.PlaySound(name, 1f, null, 0f, null, null, false, false);
        }
    }
}
