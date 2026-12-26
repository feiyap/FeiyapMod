using System;
using System.Collections.Generic;

[Serializable]
public class GameRuleChange
{
	public bool PartyManaUnlock;

	public int CharacterSkillMin;

	public int SkillBookPlusNum;

	public int PlusMana;

	public int PlusFirstTurnDraw;

	public int PlusTurnDraw;

	public int PlusEquipSlot;

	public bool CantNewPartymember;

	public List<string> BanBoss = new List<string>();

	public List<string> BanEvent = new List<string>();

	public bool EndisStage4;

	public bool CharacterRareSkillInfinityGet;

	public bool NoSpring;

	public int OverlapSkillLimit;

	public List<string> PlusItem = new List<string>();

	public int PlusSoul;

	public List<string> DeleteStartItem = new List<string>();

	public int PlusGold;

	public int StorePricePer;

	public bool NoUnChangeablePassive;

	public bool UseShuffleLimit;

	public bool Shuffle;

	public bool NoGameOverAfterBattle;

	public Stat EnemyStat = new Stat();

	public PerStat EnemyPerStat;
}
