public class B_Hein_8 : Buff, IP_HPChange, IP_Hit
{
	public Skill MainSkill;

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.SkillData == MainSkill)
		{
			SelfDestroy();
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}
}
