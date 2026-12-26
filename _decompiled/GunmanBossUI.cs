using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using UnityEngine;

public class GunmanBossUI : MonoBehaviour
{
	public GameObject MainObject;

	public float Delay;

	public int FrameDelay;

	private void Start()
	{
	}

	private void Update()
	{
		FrameDelay++;
		if (FrameDelay <= 10)
		{
			return;
		}
		bool flag = false;
		new List<BattleChar>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Gunmanboss_Ex) != null)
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
