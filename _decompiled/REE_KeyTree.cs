using GameDataEditor;
using UnityEngine;

public class REE_KeyTree : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ApplyBtn()
	{
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 1));
		if (Random.Range(0, 100) < 30)
		{
			PlayData.TSavedata._Gold -= 333;
			if (PlayData.TSavedata._Gold <= 0)
			{
				PlayData.TSavedata._Gold = 0;
			}
		}
		GetComponent<UI>().SelfDestroy();
	}
}
