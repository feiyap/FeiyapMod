using System.Collections.Generic;
using GameDataEditor;

public class StoryNR_MonoLucy : PassiveBase, IP_BattleStart_UIOnBefore, IP_PlayerTurn
{
	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Ins.AllyTeam.Chars.Clear();
		CreatLucy(Ins);
	}

	public void CreatLucy(BattleSystem Ins)
	{
		ChildClear.Clear(BattleSystem.instance.AllyAlign);
		GDECharacterData data = new GDECharacterData(GDEItemKeys.Character_LucyC);
		BattleAlly component = Misc.UIInst(Ins.G_Ally).GetComponent<BattleAlly>();
		component.init(data, Ins);
		component.Info.LV = 5;
		List<BattleChar> list = new List<BattleChar>();
		list.Add(component);
		BattleSystem.instance.AllyTeam.ALLSKILLLIST.Clear();
		BattleSystem.instance.AllyTeam.Skills.Clear();
		BattleSystem.instance.AllyTeam.Skills_Deck.Clear();
		BattleSystem.instance.AllyTeam.Skills_UsedDeck.Clear();
		BattleSystem.instance.AllyTeam.init(list);
		BattleSystem.instance.AllyTeam.Skills.Clear();
		BattleSystem.instance.AllyTeam.Skills_Deck.Clear();
		BattleSystem.instance.AllyTeam.Skills_UsedDeck.Clear();
	}

	public void Turn()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_MonoLucy_LucyAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
	}
}
