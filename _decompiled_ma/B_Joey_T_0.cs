using GameDataEditor;

public class B_Joey_T_0 : Buff, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (hit.HP >= 1 && base.StackNum >= 1 && SP.SkillData.IsDamage && hit.BuffAdd(GDEItemKeys.Buff_B_Joey_T_2, base.Usestate_F) != null)
		{
			StackDestroy();
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (base.Usestate_F.GetStat.HIT_DOT + 100f).ToString());
	}

	public override void Init()
	{
		PlusStat.cri = 5f;
		isStackDestroy = true;
	}
}
