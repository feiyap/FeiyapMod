using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class S_Phoenix_Draw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_Draw_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_Draw_1, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam)
		}, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_Draw_0)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
			MasterAudio.PlaySound("Food Eat 02");
			BattleSystem.instance.AllyTeam.Draw(2);
		}
	}
}
