using System.Collections;
using UnityEngine;

public class Story_IntroCode_1 : MonoBehaviour
{
	private void Start()
	{
		StartCoroutine(UIManager.inst.FadeBlack_In(0.3f));
	}

	private void Update()
	{
	}

	public void ChangeMap()
	{
		FieldSystem.instance.StartCoroutine(_ChangeMap());
	}

	public IEnumerator _ChangeMap()
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out());
		GameObject obj = AddressableLoadManager.Instantiate("Assets/Map/IntroPrefab/Intro_3_Map.prefab", AddressableLoadManager.ManageType.Stage);
		obj.GetComponent<MapChange>().GoMap();
		FieldSystem.instance.ClearMap();
		obj.transform.SetParent(FieldSystem.instance.FieldMap.transform);
	}
}
