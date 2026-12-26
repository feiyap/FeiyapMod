using UnityEngine;
using UnityEngine.UI;

public class MentalAD : MonoBehaviour
{
	public Animator MyAni;

	public Text MText;

	public void Init(int Num)
	{
		if (Num == 0)
		{
			SelfDestroy();
		}
		if (Num < 0)
		{
			MyAni.Play("MentalHeal");
			MText.text = Num.ToString();
		}
		if (Num > 0)
		{
			MyAni.Play("Mental");
			MText.text = Num.ToString();
		}
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}
}
