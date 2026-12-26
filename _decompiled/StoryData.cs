using System;

[Serializable]
public class StoryData
{
	public int MainStoryProgress;

	public StoryProgress NowPart;

	public bool IsGlitch;

	public bool IsNotice;

	public bool IsStoryNotice;

	public bool IsNormalEndingAfterNotice;

	public bool IsStoryModeobjNotice;

	public bool LucyWakeUp;

	public bool IsStory5Init;

	public bool MasterMapIn;

	public bool WinAzarBattle;

	public bool WinMasterBattle;

	public int Gunman;

	public bool DochichiTalk;

	public bool MonkQuestClear;

	public bool MonkQuestOn;

	public bool CasinoDLCQuestClear;

	public bool CasinoDLCQuestOn;

	public int JohanQuestProgress;

	public bool JohanQuestClear;

	public bool IsEnterTrueEndPoint;

	public bool IsMonkQuestPlaying
	{
		get
		{
			if (SaveManager.NowData.storydata.MonkQuestOn)
			{
				return !SaveManager.NowData.storydata.MonkQuestClear;
			}
			return false;
		}
	}

	public bool IsCasinoQuestPlaying
	{
		get
		{
			if (SaveManager.NowData.storydata.CasinoDLCQuestOn)
			{
				return !SaveManager.NowData.storydata.CasinoDLCQuestClear;
			}
			return false;
		}
	}

	public bool IsJohanQuestPlaying
	{
		get
		{
			if (SaveManager.NowData.storydata.JohanQuestProgress > 0)
			{
				return !SaveManager.NowData.storydata.JohanQuestClear;
			}
			return false;
		}
	}

	public bool IsQuestOn
	{
		get
		{
			if (!IsMonkQuestPlaying && !IsCasinoQuestPlaying)
			{
				return IsJohanQuestPlaying;
			}
			return true;
		}
	}

	public bool GetStory8orBook
	{
		get
		{
			if (SaveManager.NowData.storydata.MainStoryProgress == 8 || (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode))
			{
				return true;
			}
			return false;
		}
	}
}
