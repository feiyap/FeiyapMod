using System.Xml.Serialization;
using DarkTonic.MasterAudio;

public class PassiveItemBase : PassiveBase
{
	[XmlIgnore]
	public Item_Passive MyItem;

	[XmlIgnore]
	public ArkItemView MyArkitemview;

	public bool NoBattleRelic;

	public bool NoActiveBattleend;

	public bool BattleEndStackInit;

	public int Stack
	{
		get
		{
			return MyItem.UseStackNum;
		}
		set
		{
			MyItem.IsUseStack = true;
			MyItem.UseStackNum = value;
		}
	}

	public bool Deactiveitem
	{
		get
		{
			return MyItem.Deactivateinbattle;
		}
		set
		{
			MyItem.Deactivateinbattle = value;
		}
	}

	public void ShinyEffect()
	{
		MasterAudio.PlaySound("ArkPartEffect");
		if (MyArkitemview != null && MyArkitemview.ShinyEffectAni != null)
		{
			MyArkitemview.ShinyEffectAni.Play("ArkItemViewAniShiny");
		}
	}

	public void IncreaseArkPassiveNum(int num = 1)
	{
		for (int i = PlayData.TSavedata.ArkPassivePlus; i < PlayData.TSavedata.ArkPassivePlus + num; i++)
		{
			PlayData.TSavedata.Passive_Itembase.Add(null);
		}
		PlayData.TSavedata.ArkPassivePlus += num;
		if (UIManager.NowActiveUI is ArkPartsUI)
		{
			UIManager.NowActiveUI.Delete();
		}
	}

	public void BattleEndarkitem()
	{
		if (!NoActiveBattleend)
		{
			MyItem.Deactivateinbattle = false;
		}
		if (BattleEndStackInit)
		{
			MyItem.UseStackNum = 0;
		}
	}
}
