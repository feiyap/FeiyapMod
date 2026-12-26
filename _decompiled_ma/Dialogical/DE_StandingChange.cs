using System;
using System.Collections;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_StandingChange : DialogueEvent
{
	[SerializeField]
	public int StandingPosition;

	[SerializeField]
	public Sprite ChangeSprite;

	[SerializeField]
	public bool NotClose;

	public override IEnumerator EventOn()
	{
		if (DialogueSceneMain.Inst != null)
		{
			DialogueSceneMain.Inst.Standings[StandingPosition].ChangeSprite(ChangeSprite);
			if (!NotClose)
			{
				DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(DialogueSceneMain.Inst.Standings[StandingPosition].CamPos.position);
				DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Rotate(DialogueSceneMain.Inst.Standings[StandingPosition].CamPos.rotation);
				DialogueSceneMain.Inst.NowCloseStandingObject = DialogueSceneMain.Inst.Standings[StandingPosition];
				DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Animator>().Play("CameraMove_Null");
				yield return new WaitForSecondsRealtime(0.15f);
			}
		}
		else if (Standing3D.Inst != null)
		{
			Standing3D.Inst.Standings[StandingPosition].ChangeSprite(ChangeSprite);
			if (!NotClose)
			{
				Standing3D.Inst.MainCameraPerantObject_SMove.Move(Standing3D.Inst.Standings[StandingPosition].CamPos.position);
				Standing3D.Inst.MainCameraPerantObject_SMove.Rotate(Standing3D.Inst.Standings[StandingPosition].CamPos.rotation);
				Standing3D.Inst.NowCloseStandingObject = Standing3D.Inst.Standings[StandingPosition];
				Standing3D.Inst.MainCameraPerantObject.GetComponent<Animator>().Play("CameraMove_Null");
				yield return new WaitForSecondsRealtime(0.15f);
			}
		}
	}
}
