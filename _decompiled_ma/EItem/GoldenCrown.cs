using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

namespace EItem;

public class GoldenCrown : EquipBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		List<Skill> list = new List<Skill>();
		foreach (GDESkillData i in PlayData.ALLRARESKILLLIST)
		{
			if (!Ins.AllyTeam.Skills_Deck.Any((Skill v) => v.MySkill.KeyID == i.KeyID))
			{
				Skill item = Skill.TempSkill(i.KeyID, BChar, BChar.MyTeam);
				if (!i.NoDrop && !i.Lock && i.User == MyChar.KeyData)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			Ins.AllyTeam.Skills_Deck.Add(list.Random());
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusPerStat.Heal = 15;
		PlusStat.cri = -40f;
		PlusStat.dod = -5f;
		PlusStat.def = 10f;
		PlusPerStat.MaxHP = 15;
	}
}
