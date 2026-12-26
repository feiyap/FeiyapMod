public class B_Dochi : Buff, IP_Hit
{
	public int Stack2 = 2;

	public override void Init()
	{
		PlusStat.def = 50f;
		base.Init();
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally)
		{
			BattleEnemy battleEnemy = BChar as BattleEnemy;
			C_Dochi c_Dochi = battleEnemy.MyComponent as C_Dochi;
			Stack2--;
			if (Stack2 == 1)
			{
				battleEnemy.ChangeSprite(c_Dochi.Dochi2);
			}
			if (Stack2 == 0)
			{
				battleEnemy.ChangeSprite(c_Dochi.Dochi1);
				SelfDestroy();
			}
		}
	}
}
