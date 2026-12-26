namespace EItem;

public class EndlessScroll : EquipBase, EquipItem_Enchent
{
	public string EnchantNames;

	public void Enchent()
	{
		PlusStat += MyItem.Enchant.EnchantData.PlusStat;
		PlusPerStat += MyItem.Enchant.EnchantData.PlusPerStat;
		EnchantNames += MyItem.Enchant.Name;
		MyItem.Enchant.EnchantData.PlusStat = new Stat();
		MyItem.Enchant.EnchantData.PlusPerStat = default(PerStat);
		MyItem.Enchant.Name = EnchantNames;
		MyItem.Enchant.CurseEnchant = false;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.reg = 1f;
		PlusStat.cri = 1f;
		PlusStat.dod = 1f;
		if (MyItem != null)
		{
			MyItem.Curse = new EquipCurse();
			MyItem._Isidentify = true;
		}
	}
}
