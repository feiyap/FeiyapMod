using UnityEngine;

public class FightingChanceUI : UI
{
	public GameObject StarObj;

	public GameObject MainStarObj;

	public Transform Align;

	public void Init(int num)
	{
		int num2 = Mathf.Abs(num - 2);
		bool flag = false;
		for (int i = 0; i < 2; i++)
		{
			if (num2 == i)
			{
				flag = true;
				MainStarObj.transform.SetAsLastSibling();
				MainStarObj.SetActive(value: true);
			}
			GameObject gameObject = Object.Instantiate(StarObj, Align);
			gameObject.SetActive(value: true);
			if (num2 <= i)
			{
				gameObject.transform.SetAsLastSibling();
				gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
			}
		}
		if (!flag)
		{
			MainStarObj.transform.SetAsLastSibling();
			MainStarObj.SetActive(value: true);
		}
	}
}
