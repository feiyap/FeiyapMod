using I2.Loc;
using UnityEngine;

public class StoryLucy5Leryn : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		GetComponent<Dialogue>().Activate();
		GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.SecretReunion_Key);
			base.gameObject.SetActive(value: false);
		});
	}
}
