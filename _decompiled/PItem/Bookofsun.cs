using GameDataEditor;

namespace PItem;

public class Bookofsun : PassiveBase, IP_BattleStart_Ones, IP_PlayerTurn, IP_BattleEnd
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
		if (PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Bookofmoon) is Item_Passive item_Passive)
		{
			sunmoon = true;
			(item_Passive.ItemScript as Bookofmoon).sunmoon = true;
			if (Ins.TurnNum >= 1)
			{
				(item_Passive.ItemScript as Bookofmoon).flag = true;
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
			if (BattleSystem.instance.AllyTeam.Skills[0].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Bookofsunmoon_Ex) == null)
			{
				BattleSystem.instance.AllyTeam.Skills[0].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Bookofsunmoon_Ex));
			}
		}
		else if (BattleSystem.instance.AllyTeam.Skills[0].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Bookofsun_Ex) == null)
		{
			BattleSystem.instance.AllyTeam.Skills[0].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Bookofsun_Ex));
		}
	}

	public void Turn()
	{
		ItemBase itemBase = PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Bookofmoon);
		if (itemBase != null)
		{
			sunmoon = true;
			((itemBase as Item_Passive).ItemScript as Bookofmoon).sunmoon = true;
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
