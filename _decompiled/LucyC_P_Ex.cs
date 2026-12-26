using System.Collections;
using GameDataEditor;
using UnityEngine;

public class LucyC_P_Ex : Skill_Extended
{
	public BattleChar User;

	public bool Inited;

	public override void HandInit()
	{
		if (User.IsDead)
		{
			return;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				skill.ExtendedDelete("LucyC_P_Ex");
			}
		}
		if (!Inited)
		{
			Inited = true;
			foreach (BattleChar item in BattleSystem.instance.GetGlobalChar())
			{
				if (item.BuffFind(GDEItemKeys.Buff_B_LucyC_7_T))
				{
					AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_LucyC_7Effect).Gameobject_Path, AddressableLoadManager.ManageType.Character).transform.position = item.GetTopPos();
					item.Damage(User, (int)(User.GetStat.atk * 0.4f), Cri: false, Pain: true);
				}
			}
		}
		base.HandInit();
	}

	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.instance.AllyTeam.WaitCount++;
		if (User != null && User.BuffFind(GDEItemKeys.Buff_B_LucyC_4_S))
		{
			BattleSystem.instance.AllyTeam.Draw();
			BattleSystem.DelayInputAfter(Ienum());
		}
	}

	public void Drawinput(Skill skill)
	{
		if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex) == null)
		{
			LucyC_P_Ex lucyC_P_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_LucyC_P_Ex) as LucyC_P_Ex;
			lucyC_P_Ex.User = BChar;
			skill.ExtendedAdd(lucyC_P_Ex);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (User.IsDead)
		{
			SelfDestroy();
		}
	}

	public IEnumerator Ienum()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LucyC_4_0, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		yield return new WaitForSecondsRealtime(0.2f);
	}
}
