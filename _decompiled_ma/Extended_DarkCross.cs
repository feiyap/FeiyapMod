using GameDataEditor;

public class Extended_DarkCross : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit.Info.Ally == BChar.Info.Ally)
		{
			hit.BuffAdd(GDEItemKeys.Buff_B_DarkCross, BChar);
		}
	}

	public override void Init()
	{
		base.Init();
		NoClone = true;
	}
}
