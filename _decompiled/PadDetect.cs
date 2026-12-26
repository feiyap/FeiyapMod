using System.Collections;
using DG.Tweening;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PadDetect : MonoBehaviour
{
	public Vector3 shake;

	public int vib;

	private void OnEnable()
	{
		base.transform.DOShakePosition(1f, shake, vib).OnComplete(delegate
		{
			StartCoroutine(Co_DelayOff());
		});
		MasterAudio.PlaySound("SE_Friendshipitemget");
	}

	private IEnumerator Co_DelayOff()
	{
		yield return new WaitForSeconds(2f);
		base.gameObject.SetActive(value: false);
	}
}
