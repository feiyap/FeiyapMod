using GameDataEditor;

public class SkillEn_AddPainDebuff : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		BuffTag buffTag = new BuffTag();
		buffTag.User = BChar;
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_EnAddPain);
		TargetBuff.Clear();
		TargetBuff.Add(buffTag);
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy)
		{
			return true;
		}
		return false;
	}
}
