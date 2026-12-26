using GameDataEditor;

public class Azar_11_Ex : Skill_Extended
{
	private bool Use;

	public override void Init()
	{
		base.Init();
		PlusSkillStat.cri = 100f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!Use && !MySkill.IsNowCasting && (MySkill.AP != 0 || BChar.MyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_Azar_11_T)) == null))
		{
			SelfDestroy();
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		Use = true;
	}
}
