using DarkTonic.MasterAudio;
using GameDataEditor;

public class B_CursedMob : Buff, IP_Dead, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		if (PlayData.TSavedata.IdentifyItems.Find((string a) => a == GDEItemKeys.Item_Scroll_Scroll_Uncurse) != null && PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse) >= 1)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_UnCurse, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
	}

	public virtual void Uncurse()
	{
		if (BChar.Info.PlusActCount.Count >= 1)
		{
			BChar.Info.PlusActCount.RemoveAt(BChar.Info.PlusActCount.Count - 1);
		}
		for (int num = BattleSystem.instance.EnemyCastSkills.Count - 1; num >= 0; num--)
		{
			if (BattleSystem.instance.EnemyCastSkills[num].Usestate == BChar)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.EnemyCastSkills[num]);
				BattleSystem.instance.EnemyCastSkills.RemoveAt(num);
				break;
			}
		}
		BE.OffEvent.Invoke();
		EffectView.TextOutSimple(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_Uncurse).Name);
		MasterAudio.PlaySound("SE_Buff_Nomal");
	}

	public virtual void Dead()
	{
		BattleSystem.instance.Reward.AddRange(Itemviews);
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP += 60;
		PlusStat.RES_CC += 15f;
		PlusStat.RES_DEBUFF += 15f;
		PlusStat.RES_DOT += 15f;
		BChar.Info.PlusActCount.Add(1);
		BChar.Info.ForceGetStat();
		BChar.Info.Hp += 999;
		bool flag = false;
		if ((BChar.Info.KeyData == GDEItemKeys.Enemy_S2_Horse || BChar.Info.KeyData == GDEItemKeys.Enemy_S2_Pharos_Mage || BChar.Info.KeyData == GDEItemKeys.Enemy_S3_Fugitive || BChar.Info.KeyData == GDEItemKeys.Enemy_S3_Pharos_Assassin || BChar.Info.KeyData == GDEItemKeys.Enemy_S3_Deathbringer || BChar.Info.KeyData == GDEItemKeys.Enemy_S3_Pharos_Tanker) && (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 4))
		{
			flag = true;
		}
		if (flag)
		{
			ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(1));
			(item as Item_Equip).Curse = EquipCurse.RandomCurse(item as Item_Equip);
			Itemviews.Add(item);
		}
		else if (PlayData.TSavedata.StageNum == 1)
		{
			Itemviews.Add(ItemBase.GetItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse));
		}
		else
		{
			Itemviews.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 200));
		}
	}
}
