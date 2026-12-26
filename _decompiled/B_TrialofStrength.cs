public class B_TrialofStrength : Buff, IP_DamageTake
{
	private EventBattle_TrialofStrength Main;

	public override void Init()
	{
		base.Init();
		PlusStat.HideHP = true;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Main == null)
		{
			foreach (PassiveBase item in BattleSystem.instance.BattleExtended)
			{
				if (item is EventBattle_TrialofStrength)
				{
					Main = item as EventBattle_TrialofStrength;
				}
			}
		}
		if (Main != null)
		{
			Main.TotalDamage += Dmg;
		}
		BChar.Info.Hp = BChar.GetStat.maxhp - 5;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}
