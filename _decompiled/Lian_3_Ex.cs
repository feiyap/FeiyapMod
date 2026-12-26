using System.Collections;
using GameDataEditor;
using UnityEngine;

public class Lian_3_Ex : Skill_Extended, IP_Hit, IP_Dodge
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -50;
		flag = false;
	}

	public IEnumerator Counter(BattleChar Enemy)
	{
		if (!Enemy.Info.Ally && !flag)
		{
			flag = true;
			yield return new WaitForSecondsRealtime(0.4f);
			MySkill.PlusHit = true;
			MySkill.FreeUse = true;
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(MySkill, Enemy, UseButton: true, Debuff: false, Quick: true));
		}
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (!(Char == BChar))
		{
			return;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Lian_3_Ex) != null && skill != MySkill)
			{
				break;
			}
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Lian_3_Ex) != null && skill == MySkill)
			{
				BattleSystem.DelayInput(Counter(SP.UseStatus));
				break;
			}
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Lian_3_Ex) != null && skill != MySkill)
			{
				break;
			}
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Lian_3_Ex) != null && skill == MySkill)
			{
				BattleSystem.DelayInput(Counter(SP.UseStatus));
				break;
			}
		}
	}
}
