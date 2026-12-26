namespace EItem;

public class RabbitMask : EquipBase
{
	public override void Init()
	{
		base.Init();
		if (MyItem != null)
		{
			MyItem._SpecificStatHide = true;
			MyItem.Curse = new EquipCurse();
			ItemEnchant.RandomEnchant(MyItem, "", GoodEnchaents: true);
			PlusStat += MyItem.Enchant.EnchantData.PlusStat;
			PlusPerStat += MyItem.Enchant.EnchantData.PlusPerStat;
			ItemEnchant.RandomCurseEnchant(MyItem);
			MyItem._Isidentify = true;
		}
	}
}
