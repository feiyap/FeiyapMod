using GameDataEditor;

public class Extended_Hein_2 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Hein_T_2, BChar);
	}
}
