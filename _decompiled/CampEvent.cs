using GameDataEditor;
using UnityEngine;

public class CampEvent : MonoBehaviour
{
	public EventObject MyEventObj;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Heal1()
	{
		PlayData.TSavedata.Party[0].Incapacitated = false;
		PlayData.TSavedata.Party[0].HealHP();
	}

	public void Heal2()
	{
		PlayData.TSavedata.Party[1].Incapacitated = false;
		PlayData.TSavedata.Party[1].HealHP();
	}

	public void Heal3()
	{
		PlayData.TSavedata.Party[2].Incapacitated = false;
		PlayData.TSavedata.Party[2].HealHP();
	}

	public void PartyHeal()
	{
		PlayData.FieldBuffAdd(new CampHPBuff());
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 5);
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.Incapacitated = false;
			item.HealHP();
		}
	}

	public void NeedFood()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) < 5)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void APBuff()
	{
		PlayData.FieldBuffAdd(new CampAPBuff());
	}
}
