using GameDataEditor;

public class S_LucyCasinoDLC_V2_H : Skill_Extended
{
	public Skill MainSkill;

	public override void Init()
	{
		base.Init();
		if (MySkill != null && (MySkill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0 || MySkill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus))
		{
			NoClone = false;
		}
		else
		{
			NoClone = true;
		}
	}

	public override void TickUpdate()
	{
		base.TickUpdate();
		if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == MainSkill) == null)
		{
			SelfDestroy();
		}
	}
}
