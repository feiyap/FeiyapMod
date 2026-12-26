using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_GreaterConcentratePotion : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item in hit.MyTeam.Skills_Deck)
		{
			if (item.Master == hit)
			{
				list.Add(item);
			}
		}
		foreach (Skill item2 in hit.MyTeam.Skills_UsedDeck)
		{
			if (item2.Master == hit)
			{
				list.Add(item2);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDraw(Mybutton.Myskill);
	}
}
