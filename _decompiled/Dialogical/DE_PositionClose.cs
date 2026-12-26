using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_PositionClose : DialogueEvent
{
	[SerializeField]
	public int PositionClose;

	[SerializeField]
	public AniList anilist;

	public override string returnName()
	{
		return "3D 포지션 클로즈 : " + PositionClose + "," + anilist.ToString();
	}

	public override IEnumerator EventOn()
	{
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(DialogueSceneMain.Inst.MainMap.CloseUpPositions[PositionClose].position);
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Rotate(DialogueSceneMain.Inst.MainMap.CloseUpPositions[PositionClose].rotation);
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
