namespace PItem;

public class Revolvercylinder : PassiveItemBase, IP_DamageChange_sumoperation
{
	public override void Init()
	{
		base.Init();
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (!Target.Info.Ally && (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null))
		{
			PlusDamage = 3;
		}
	}
}
