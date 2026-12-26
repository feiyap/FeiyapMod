using System.Collections.Generic;
using GameDataEditor;

public class Extended_JokerCard : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(BChar.GetRandomClass().Main, Skill.TempSkill(GDEItemKeys.Skill_S_JokerCard, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
		BattleSystem.instance.AllyTeam.Draw();
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		foreach (BattleChar item in list)
		{
			bool flag = false;
			if (item.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
			{
				flag = true;
			}
			if (item.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0)
			{
				flag = true;
			}
			if (item.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false).Count != 0)
			{
				flag = true;
			}
			if (flag)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_JokerCard_Effect, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
				skill.PlusHit = true;
				skill.FreeUse = true;
				BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(skill, item);
			}
		}
	}
}
