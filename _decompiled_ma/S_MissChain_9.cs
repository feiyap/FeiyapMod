using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_MissChain_9 : Skill_Extended
{
	private BattleChar TargetC;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		TargetC = Targets[0];
		List<Skill> list = new List<Skill>();
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.Master != BChar && item.IsDamage && item.MySkill.KeyID != GDEItemKeys.Skill_S_DefultSkill_0)
			{
				list.Add(item);
			}
		}
		if (list.Count != 0)
		{
			BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(new List<Skill> { list.Random(BChar.GetRandomClass().Main) }, Del, ScriptLocalization.System_SkillSelect.MissChain_9));
		}
		else
		{
			BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BChar, BChar.MyTeam), TargetC, UseButton: false, Debuff: false, Quick: false));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(Mybutton.Myskill.CloneSkill(Perfect: true, Mybutton.Myskill.Master), TargetC, UseButton: false, Debuff: false, Quick: false));
	}
}
