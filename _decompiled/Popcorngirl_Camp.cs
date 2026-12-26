using Dialogical;
using GameDataEditor;
using UnityEngine;

public class Popcorngirl_Camp : MonoBehaviour
{
	public Dialogue MyDial;

	private void Start()
	{
		if ((PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_PopcornGirl) || PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_PopcornGirl)) && PlayData.TSavedata.PopcornRewardInt != 0)
		{
			if (PlayData.TSavedata.PopcornRewardInt == -1)
			{
				MyDial.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Popcorngirl_CampAfter.asset", AddressableLoadManager.ManageType.EachStage);
			}
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void Reward()
	{
		switch (PlayData.TSavedata.PopcornRewardInt)
		{
		case 1:
			InventoryManager.Reward(ItemBase.GetItem(new GDESkillData("S_PopcornGirl_Lucy_1")));
			break;
		case 2:
			InventoryManager.Reward(ItemBase.GetItem(new GDESkillData("S_PopcornGirl_Lucy_2")));
			break;
		case 3:
			InventoryManager.Reward(ItemBase.GetItem(new GDESkillData("S_PopcornGirl_Lucy_3")));
			break;
		}
		MyDial.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Popcorngirl_CampAfter.asset", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.PopcornRewardInt = -1;
	}
}
