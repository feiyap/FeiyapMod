using System.Collections;
using UnityEngine;

public class CampFire : MonoBehaviour
{
	public void Camp()
	{
	}

	public IEnumerator CampStart()
	{
		yield return UIManager.inst.FadeBlack_Out(2f);
		yield return UIManager.inst.FadeBlack_In(2f);
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.HealHP(8, view: true);
		}
	}
}
