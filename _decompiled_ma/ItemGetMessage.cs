using UnityEngine;
using UnityEngine.UI;

public class ItemGetMessage : MonoBehaviour
{
	public static GameObject ShowPassiveMessage;

	public Text ItemNameText;

	public Text ItemSubText;

	public Image ItemIcon;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(ItemBase Item)
	{
		ItemNameText.text = Item.GetName;
		ItemSubText.text = Item.GetDescription;
		ItemIcon.sprite = Item.GetSprite;
		Object.Destroy(base.gameObject, 5f);
	}
}
