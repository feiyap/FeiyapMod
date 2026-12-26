using DG.Tweening;
using UnityEngine;

public class ReaperBattleUI : MonoBehaviour
{
	public GameObject MainObject;

	public float Delay;

	public int FrameDelay;

	private void Start()
	{
	}

	private void Update()
	{
		if (BattleSystem.instance == null)
		{
			return;
		}
		FrameDelay++;
		if (FrameDelay <= 10)
		{
			return;
		}
		bool flag = false;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind("SkillExtended_Reaper_Ex_0") != null)
			{
				Delay = 0f;
				MainObject.transform.DOMove(skill.Master.GetPos(), 0.5f);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Delay += Time.fixedDeltaTime;
		}
		if (Delay >= 0.3f)
		{
			MainObject.transform.DOMove(Vector3.zero, 0.5f);
		}
		FrameDelay = 0;
	}
}
