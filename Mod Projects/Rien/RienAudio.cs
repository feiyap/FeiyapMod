using DarkTonic.MasterAudio;

namespace Rien
{
    /// <summary>
    /// 战斗语音。名字对应 Audio 目录里的音效。没有文件时不要调用 Play。
    /// </summary>
    public static class RienAudio
    {
        private static readonly float[] CountLength =
        {
            0f, 0.70f, 0.60f, 0.71f, 0.66f, 0.69f, 0.85f, 1.72f, 1.77f, 1.77f
        };

        private static readonly float[] LiberateLength = { 0f, 1.56f, 1.38f, 1.38f };

        public static void Play(string name)
        {
            Play(name, 0f);
        }

        public static void Play(string name, float delay)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            MasterAudio.PlaySound(name, 1f, null, delay, null, null, false, false);
        }

        /// <summary>
        /// 回合结束获得指令加护后，只播放最后到达层数的解放计数。这一跳若经过 3、6、9 层，再在计数之后追加解放语音。
        /// </summary>
        public static void PlayGrace(int before, int after)
        {
            if (before < 0)
            {
                before = 0;
            }
            if (after > 9)
            {
                after = 9;
            }
            if (after <= before)
            {
                return;
            }
            Play("Rien_Count_" + after.ToString(), 0f);
            float delay = CountLength[after] + 0.12f;
            for (int phase = 1; phase <= 3; phase++)
            {
                int milestone = phase * 3;
                if (milestone <= before || milestone > after)
                {
                    continue;
                }
                Play("Rien_Liberate_" + phase.ToString(), delay);
                delay += LiberateLength[phase] + 0.12f;
            }
        }

        public static void PlayAttack(Skill skill)
        {
            if (skill == null || skill.PlusHit || skill.FreeUse)
            {
                return;
            }
        }
    }
}