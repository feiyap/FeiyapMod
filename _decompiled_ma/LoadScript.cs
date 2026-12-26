using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadScript : MonoBehaviour
{
	public Text LoadText;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log("리소스 로드 완료");
		yield return new WaitForSeconds(1f);
		yield return StartCoroutine(LoadManager.Ins.LoadFade("Field"));
	}

	private void fixedUpdate()
	{
	}
}
