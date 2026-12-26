using System.Collections.Generic;
using GameDataEditor;

public class S_S4_King_P2_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P2_P))
		{
			return;
		}
		BChar.BuffAdd(GDEItemKeys.Buff_B_S4_King_P2_P, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BChar);
		(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_King).Phase_2);
		if (BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Control) != null)
		{
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Control), new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_NarhanBattle1).Name));
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Control), new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_NarhanBattle2).Name));
		}
	}
}
