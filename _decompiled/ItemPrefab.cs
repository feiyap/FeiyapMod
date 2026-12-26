using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPrefab : MonoBehaviour
{
	public TextMeshProUGUI ItemName;

	public Text ItemName2;

	public Image ClassImage;

	public Image ItemImage;

	public Image BarImage;

	public int index;

	public string itemkey;

	public GameObject Lock;

	public void OnPointerEnter()
	{
		base.transform.localScale = new Vector3(1.07f, 1.07f, 1.07f);
	}

	public void OnPointerExit()
	{
		base.transform.localScale = Vector3.one;
	}
}
