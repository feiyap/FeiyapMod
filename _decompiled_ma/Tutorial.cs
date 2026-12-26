using System;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "New Tutorial", menuName = "ChronoArk/Tutorial")]
public class Tutorial : ScriptableObject
{
	[Serializable]
	public class TutorialContents
	{
		[TextArea]
		public string Text;

		public LocalizedString Text_I2;

		public VideoClip UseVideo;

		public Texture UseSprite;

		[Tooltip("상(W)[0] 하(S)[1] 좌(A)[2] 우(D)[3] 점프(SPACE)[4] 상호작용(E)[5] 달리기(L_SHIFT)[6] 맵(M)[7] 캐릭터정보창(TAB)[8]턴 종료(Q)[9] 고정능력 1~4(F1-F4)[10~13] 스킬 1~10(1~0)[14~23]")]
		public List<int> ControlTextIndexList;

		public List<string> PadKeyText;
	}

	public List<TutorialContents> Contents;

	public bool ClickSkip;

	public TUTORIALCLEARTYPE ClearType;
}
