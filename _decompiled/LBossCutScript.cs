using UnityEngine;

public class LBossCutScript : MonoBehaviour
{
	public Canvas Main;

	private void Start()
	{
		Main = BattleSystem.instance.ActWindow.Skillwin.gameObject.AddComponent<Canvas>();
		Main.overrideSorting = true;
		Main.sortingLayerName = "Fade";
		Main.sortingOrder = 2;
	}

	public void OnEnable()
	{
	}

	private void Update()
	{
	}

	public void OnDestroy()
	{
		Object.Destroy(Main);
	}
}
