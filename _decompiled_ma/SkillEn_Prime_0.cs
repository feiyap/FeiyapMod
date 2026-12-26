using GameDataEditor;

public class SkillEn_Prime_0 : Skill_Extended
{
	private int Barrierhp;

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 2 && MainSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		SkillBaseFinal.Target_BaseDMG = 0;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		Barrierhp = 0;
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			Barrierhp += ally.BarrierHP;
		}
		if (Barrierhp >= 1)
		{
			SkillBaseFinal.Target_BaseDMG = (int)((float)Barrierhp * 0.66f);
		}
		else
		{
			SkillBaseFinal.Target_BaseDMG = 0;
		}
	}
}
