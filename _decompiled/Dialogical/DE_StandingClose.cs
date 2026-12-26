using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_StandingClose : DialogueEvent
{
	[SerializeField]
	public int PositionClose;

	[SerializeField]
	public AniList anilist;

	public override string returnName()
	{
		return "3D 스탠딩 클로즈 : " + PositionClose + "," + anilist.ToString();
	}

	public override IEnumerator EventOn()
	{
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(DialogueSceneMain.Inst.Standings[PositionClose].CamPos.position);
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Rotate(DialogueSceneMain.Inst.Standings[PositionClose].CamPos.rotation);
		DialogueSceneMain.Inst.NowCloseStandingObject = DialogueSceneMain.Inst.Standings[PositionClose];
		switch (anilist)
		{
		case AniList.NULL:
			DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Animator>().Play("CameraMove_Null");
			break;
		case AniList.SLIDE:
			DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Animator>().Play("CameraMove0");
			break;
		}
		yield return new WaitForSecondsRealtime(0.15f);
	}
}
