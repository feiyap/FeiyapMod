using I2.Loc;

public class Goal
{
	public static string GoalText;

	private static int Index = 0;

	private static int BeforeIndex = -1;

	public static void Update()
	{
		if (PlayData.GameStarted)
		{
			if (FieldSystem.instance.GoalObj.activeInHierarchy)
			{
				FieldSystem.instance.GoalObj.SetActive(value: false);
			}
		}
		else if (!string.IsNullOrEmpty(GoalText) && SaveManager.NowData.IntrolEnd && !PlayData.StoryPart && UIManager.NowActiveUI == null && !PlayData.IsSkip && BattleSystem.instance == null && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			if (!FieldSystem.instance.GoalObj.activeInHierarchy)
			{
				FieldSystem.instance.GoalObj.SetActive(value: true);
			}
		}
		else if (FieldSystem.instance.GoalObj.activeInHierarchy)
		{
			FieldSystem.instance.GoalObj.SetActive(value: false);
		}
		Index = SaveManager.NowData.storydata.MainStoryProgress;
		if (BeforeIndex == Index)
		{
			return;
		}
		BeforeIndex = Index;
		if (Index <= 5)
		{
			GoalText = ScriptLocalization.System_Goal.Goal1;
		}
		else if (Index == 6)
		{
			GoalText = ScriptLocalization.System_Goal.Goal2;
		}
		else if (Index == 7)
		{
			GoalText = ScriptLocalization.System_Goal.Goal1;
		}
		else if (SaveManager.NowData.storydata.GetStory8orBook)
		{
			GoalText = ScriptLocalization.System_Goal.Goal3;
			if (SaveManager.NowData.statistics.NormalEndingClear && !SaveManager.NowData.statistics.TrueEndingClear)
			{
				GoalText = GoalText + "\n*" + ScriptLocalization.System_Goal.Goal4;
			}
		}
		else
		{
			GoalText = "";
		}
		FieldSystem.instance.GoalDesc.text = GoalText;
	}

	public static void Start()
	{
		BeforeIndex = -1;
	}
}
