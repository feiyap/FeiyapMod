using GameDataEditor;

public class B_SizzDLCEquip : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.StackNum >= 6)
		{
			SelfDestroy();
		}
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		Skill skill = new Skill();
		skill.Init(new GDESkillData(GDEItemKeys.Skill_S_Public_13), BChar, BChar.MyTeam);
		skill.NotCount = true;
		skill.isExcept = true;
		skill.AutoDelete = 1;
		skill.MySkill.Effect_Target.HEAL_Per = 44;
		BChar.MyTeam.Add(skill, NotDraw: true);
	}
}
