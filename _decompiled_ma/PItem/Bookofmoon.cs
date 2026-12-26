using GameDataEditor;

namespace PItem;

public class Bookofmoon : PassiveBase, IP_BattleStart_Ones, IP_PlayerTurn, IP_BattleEnd
{
	public bool sunmoon;

	public bool flag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Bookofsun) is Item_Passive item_Passive)
		{
			sunmoon = true;
			(item_Passive.ItemScript as Bookofsun).sunmoon = true;
			if (Ins.TurnNum >= 1)
			{
				(item_Passive.ItemScript as Bookofsun).flag = true;
			}
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!flag || !(BattleSystem.instance != null) || BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			return;
		}
		if (sunmoon)
		{
			if (BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Bookofsunmoon_Ex) == null)
			{
				BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Bookofsunmoon_Ex));
			}
		}
		else if (BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Bookofmoon_Ex) == null)
		{
			BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Bookofmoon_Ex));
		}
	}

	public void Turn()
	{
		ItemBase itemBase = PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Bookofsun);
		if (itemBase != null)
		{
			sunmoon = true;
			((itemBase as Item_Passive).ItemScript as Bookofsun).sunmoon = true;
		}
		if (BattleSystem.instance.TurnNum >= 1)
		{
			flag = true;
		}
	}

	public void BattleEnd()
	{
		flag = (sunmoon = false);
	}
}
