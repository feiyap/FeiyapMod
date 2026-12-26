using UnityEngine;
using UnityEngine.UI;

public class ItemADView : MonoBehaviour
{
	public Image Icon;

	public Text Add;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void Input(Sprite sprite, int Num)
	{
		Icon.sprite = sprite;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		base.transform.localRotation = Quaternion.identity;
		if (Num >= 1)
		{
			Add.text = "+ " + Num;
		}
		else
		{
			Add.text = Num.ToString();
		}
		base.gameObject.SetActive(value: false);
	}
}
