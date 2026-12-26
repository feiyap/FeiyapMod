using System.Collections.Generic;
using GameDataEditor;

public class CastingSkill
{
	public int _CastSpeed;

	public Skill skill;

	public BattleChar Usestate;

	public BattleChar Target;

	public BattleChar TargetPlus;

	public Skill SkillTarget;

	public SkillButton CastButton;

	public bool IsEnemyForceTarget;

	public int CastSpeed
	{
		get
		{
			if (Usestate == null)
			{
				return _CastSpeed;
			}
			if (BattleSystem.instance == null)
			{
				return _CastSpeed;
			}
			if (skill.Counting >= 1 && skill.MyButton != null)
			{
				int num = skill.MyButton.CountingLeft - BattleSystem.instance.AllyTeam.TurnActionNum;
				if (num < 0)
				{
					return 0;
				}
				return num;
			}
			int num2 = _CastSpeed - BattleSystem.instance.AllyTeam.TurnActionNum;
			if (num2 < 0)
			{
				return 0;
			}
			return num2;
		}
		set
		{
			_CastSpeed = value;
		}
	}

	public void Use()
	{
		try
		{
			if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
			{
				Usestate.UseSkill(skill);
				Usestate.SelfEffect(skill);
				return;
			}
			if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
			{
				List<Skill> list = new List<Skill>();
				list.Add(SkillTarget);
				Usestate.UseSkill(skill, list);
				return;
			}
			List<BattleChar> list2 = TargetReturn();
			if (list2.Count != 0)
			{
				Usestate.UseSkillCast(this, list2);
				if (!Target.Info.Ally)
				{
					BattleSystem.instance.StartCoroutine(BattleSystem.instance.AttackScene(list2));
				}
			}
		}
		catch
		{
		}
	}

	public List<BattleChar> TargetReturn()
	{
		return BattleSystem.instance.SkillTargetReturn(skill, Target, TargetPlus);
	}
}
