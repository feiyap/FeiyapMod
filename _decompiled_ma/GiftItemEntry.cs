using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftItemEntry : MonoBehaviour
{
	public Image ItemIcon;

	public Image ItemIconEffect;

	public TextMeshProUGUI ItemName;

	private GDEItem_FriendshipData Data;

	public void Init(GDEItem_FriendshipData data)
	{
		Data = data;
		AddressableLoadManager.LoadAsyncAction(Data.Icon_Path, AddressableLoadManager.ManageType.Stage, ItemIcon);
		ItemName.text = Data.name;
	}

	private void Update()
	{
		if (ItemIconEffect != null && ItemIcon != null)
		{
			ItemIconEffect.sprite = ItemIcon.sprite;
		}
	}
}
