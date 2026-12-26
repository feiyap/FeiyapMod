using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class S_FanaticBoss_4 : Skill_Extended, IP_TargetAI, IP_DamageChange
{
	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_FanaticBoss_0) != null)
			{
				list.Add(skill.Master);
				return list;
			}
		}
		list.Add((BChar as BattleEnemy).Ai.AgrroReturn());
		return list;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		BattleChar battleChar = new BattleChar();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_FanaticBoss_1) != null)
			{
				battleChar = skill.Master;
			}
		}
		if (battleChar.NullCheck() && BChar is BattleEnemy && (BChar as BattleEnemy).Ai != null)
		{
			battleChar = (BChar as BattleEnemy).Ai.AgrroReturn();
		}
		BChar.ParticleOut(MySkill.CloneSkill(), battleChar);
		yield break;
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (!Target.NullCheck() && Target.Info.Ally && Target.Info.Equip != null && Target.Info.Equip.Any((ItemBase q) => q != null && q.itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss))
		{
			Cri = true;
		}
		return Damage;
	}
}
