using UnityEngine;

public class Dialogue_LucyStory3 : MonoBehaviour
{
	public Dialogue Story2_5_1;

	public Dialogue Story2_5_2;

	public Dialogue Story3Start;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Dialogue2_5_1Play()
	{
		Story2_5_1.DialogueEnd.AddListener(delegate
		{
			if (PlayData.IsSkip)
			{
				Dialogue2_5_2Play();
			}
			else
			{
				if (PlayData.TSavedata.IsReplay)
				{
					FieldSystem.instance.ReturnToReplayUI();
				}
				Object.Destroy(base.gameObject);
			}
		});
		Story2_5_1.Activate();
	}

	public void Dialogue2_5_2Play()
	{
		Story2_5_2.DialogueEnd.AddListener(delegate
		{
			if (PlayData.IsSkip)
			{
				Dialogue3Start();
			}
			else
			{
				if (PlayData.TSavedata.IsReplay)
				{
					FieldSystem.instance.ReturnToReplayUI();
				}
				Object.Destroy(base.gameObject);
			}
		});
		Story2_5_2.Activate();
	}

	public void Dialogue3Start()
	{
		Story3Start.Activate();
	}

	public void MainStory()
	{
		Dialogue2_5_1Play();
		Story3Start.DialogueEnd.RemoveAllListeners();
		Story3Start.DialogueEnd.AddListener(delegate
		{
			if (PlayData.TSavedata.IsReplay)
			{
				FieldSystem.instance.ReturnToReplayUI();
				Object.Destroy(base.gameObject);
			}
			else
			{
				SaveManager.NowData.storydata.MainStoryProgress = 5;
				FieldSystem.GoLucyStartRoom();
			}
		});
		UIManager.inst.CallSkipNotice(3.5f);
	}
}
