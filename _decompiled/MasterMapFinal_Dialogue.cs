using DarkTonic.MasterAudio;
using UnityEngine;

public class MasterMapFinal_Dialogue : MonoBehaviour
{
	public int StoryNum;

	public Dialogue Lucy_6_4;

	public Dialogue Lucy_6_5;

	public Dialogue Lucy_6_6;

	public MasterMapFinal_6_4Cam CameraMove;

	private void Start()
	{
		MasterAudio.PlaySound("WhiteSpaceAmbi");
		MasterAudio.PlaySound("WindLoopSmall");
		UIManager.FieldUIOff();
		UIManager.inst.CallSkipNotice(10f);
	}

	private void Update()
	{
	}

	public void Lucy6_5Active()
	{
		UIManager.FieldUIOff();
		UIManager.inst.CallSkipNotice(2f);
		Lucy_6_5.Activate();
	}

	public void Lucy6_6Active()
	{
		UIManager.FieldUIOff();
		UIManager.inst.CallSkipNotice(2f);
		Lucy_6_6.Activate();
	}

	public void GoSDMap()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.ReturnToReplayUI();
		}
		else
		{
			FieldSystem.instance.GoMasterSDMap2();
		}
	}
}
