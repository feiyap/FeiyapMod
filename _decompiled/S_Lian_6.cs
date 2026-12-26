public class S_Lian_6 : Skill_Extended, IP_DamageTake
{
	public override void TurnUpdate()
	{
		APChange = 0;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (NODEF)
		{
			APChange = -1;
		}
	}

	public override void Init()
	{
		APChange = 0;
		base.Init();
	}
}
