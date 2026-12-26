using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class SandCastle_SwimDLC : PassiveItemBase, IP_SkillUseHand_Team, IP_BattleStart_Ones, IP_Draw
{
	private bool flag;

	public void BattleStart(BattleSystem Ins)
	{
		flag = true;
		base.Deactiveitem = false;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (flag && Drawskill.Disposable && !Drawskill.isExcept && Drawskill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_SandCastle) == null)
		{
			Drawskill.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_SandCastle);
		}
		yield break;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (flag && skill.Disposable && !skill.isExcept)
		{
			flag = false;
			ShinyEffect();
			base.Deactiveitem = true;
			Skill skill2 = skill.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
			BattleSystem.instance.AllyTeam.Add(skill2, NotDraw: true);
			BattleSystem.DelayInputAfter(Del());
		}
	}

	public IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_Ex_SandCastle);
		}
	}
}
