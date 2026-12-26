using GameDataEditor;

public class B_Blade_1 : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master.BuffFind(GDEItemKeys.Buff_B_Blade_1) && skill.IsDamage)
			{
				skill.NotAvailable = true;
			}
		}
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsDamage)
			{
				skill.NotAvailable = false;
			}
		}
	}
}
