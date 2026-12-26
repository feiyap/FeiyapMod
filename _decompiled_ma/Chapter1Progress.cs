using DarkTonic.MasterAudio;
using UnityEngine;

public class Chapter1Progress : StoryPartProgress
{
	public bool TalkHain;

	public bool TalkLian;

	public bool TalkRaryn;

	public bool TalkSizz;

	public bool TalkJoey;

	public bool TalkSilver;

	public bool TalkPrist;

	public bool Talkilya;

	public bool TalkNarhan;

	public bool TalkTrisha;

	public bool LastFlag;

	public bool GardenStoryElevatorbool;

	public GameObject GardenStory1;

	public GameObject GardenStory2;

	public GameObject GardenStory3;

	public GameObject GardenStory4;

	public GameObject GardenStory5;

	public GameObject GardenStoryElevator;

	public GameObject GardenStoryElevatorEnd;

	public GameObject GardenStoryElevatorEnd2;

	public GameObject GardenStoryElevatorBeforeHein;

	public Dialogue Floor5End;

	public GameObject GardenStory2NPCs;

	public GameObject EalyEnding;

	private void Start()
	{
		FieldSystem.instance.Playercontrol.AzarPartSpine(Rogue: false);
		GardenStory1.SetActive(value: true);
	}

	public void Disc0End()
	{
		UIManager.DestroyAllUI();
		MasterAudio.StopEverything();
		UIManager.inst.ForceFadeOut();
		PauseWindow.ReturnToMainDel();
	}

	private void Update()
	{
		if (!LastFlag && TalkHain && TalkLian && TalkRaryn && TalkSizz && TalkJoey && TalkSilver && TalkPrist && Talkilya && TalkNarhan && TalkTrisha && FieldSystem.instance.NowMap != null && FieldSystem.instance.NowMap.MapName == "Floor5")
		{
			GardenStory5.SetActive(value: true);
			Floor5End.Activate();
			LastFlag = true;
		}
		if (GardenStoryElevatorbool)
		{
			GardenStoryElevatorEnd.SetActive(value: true);
			GardenStoryElevator.SetActive(value: false);
			GardenStoryElevatorEnd2.SetActive(value: true);
			GardenStoryElevatorBeforeHein.SetActive(value: false);
		}
		else
		{
			GardenStoryElevatorEnd.SetActive(value: false);
			GardenStoryElevator.SetActive(value: true);
			GardenStoryElevatorEnd2.SetActive(value: false);
			GardenStoryElevatorBeforeHein.SetActive(value: true);
		}
	}

	public void ElevatorBoolChange()
	{
		GardenStoryElevatorbool = true;
	}

	public void GardenStory1to2()
	{
		GardenStory1.SetActive(value: false);
		GardenStory2.SetActive(value: true);
	}

	public void GardenStory2End()
	{
		GardenStory1.SetActive(value: false);
		GardenStory2.SetActive(value: false);
		GardenStory3.SetActive(value: true);
	}

	public void GardenStory4End()
	{
		GardenStory4.SetActive(value: false);
	}

	public void GardenStoryNPCsOff()
	{
		GardenStory2NPCs.SetActive(value: false);
	}

	public void TalkHainFunc()
	{
		TalkHain = true;
	}

	public void TalkLianFunc()
	{
		TalkLian = true;
	}

	public void TalkRarynFunc()
	{
		TalkRaryn = true;
	}

	public void TalkSizzFunc()
	{
		TalkSizz = true;
	}

	public void TalkJoeyFunc()
	{
		TalkJoey = true;
	}

	public void TalkSilverFunc()
	{
		TalkSilver = true;
	}

	public void TalkPristFunc()
	{
		TalkPrist = true;
	}

	public void TalkilyaFunc()
	{
		Talkilya = true;
	}

	public void TalkNarhanFunc()
	{
		TalkNarhan = true;
	}

	public void TalkTrishaFunc()
	{
		TalkTrisha = true;
	}
}
