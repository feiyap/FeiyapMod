using System.Collections;
using GameDataEditor;

public class Extended_Public_37 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc);
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		BattleSystem.DelayInputAfter(PlusHit(hit, DMG));
		BattleSystem.DelayInputAfter(PlusHit(hit, DMG));
	}

	public IEnumerator PlusHit(BattleChar TempChar, int DMG)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Public_37_0, BChar, BChar.MyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.IsDamage = true;
		skill_Extended.PlusSkillStat.Penetration = 100f;
		skill.MySkill.Effect_Target.DMG_Base = DMG;
		skill.ExtendedAdd(skill_Extended);
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
		{
			skill.MySkill.Target = MySkill.MySkill.Target;
		}
		if (TempChar != null || TempChar.IsDead)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, TempChar, UseButton: false, Debuff: false, Quick: false));
		}
		else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: false));
		}
	}
}
