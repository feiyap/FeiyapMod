using System.Collections;
using I2.Loc;
using UnityEngine;

public class LucyRoomNewAlarm : MonoBehaviour
{
	public Transform ImageTr;

	private void Start()
	{
		StartCoroutine(TooltipDelayCo());
	}

	private IEnumerator TooltipDelayCo()
	{
		yield return new WaitForSeconds(1.5f);
		GameObject g = ToolTipWindow.NewToolTip(ImageTr, ScriptLocalization.UI_StoryReplay.NewAlarm, 300, new Vector2(0f, 0.08f), Vector2.zero, Vector2.zero);
		yield return new WaitForSeconds(3f);
		Object.Destroy(g);
		yield return new WaitForSeconds(3f);
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
	}
}
