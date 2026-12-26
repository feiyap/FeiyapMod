using System.Collections;
using GameDataEditor;
using UnityEngine;

public class TutorialEvents : MonoBehaviour
{
	public EventObject MyEventObj;

	public void Camp_Heal()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.HealHP();
		}
	}

	public void PartyAdd()
	{
		FieldSystem.PartyAdd(GDEItemKeys.Character_Trisha);
		Object.Destroy(base.gameObject);
	}

	public void EndWarp()
	{
		FieldSystem.DelayInput(_EndWarp());
	}

	public IEnumerator _EndWarp()
	{
		Dialogue TempDial = GetComponent<Dialogue>();
		FieldSystem.instance.MiniMap.MapMode = false;
		FieldSystem.instance.TopWindow.SetActive(value: false);
		Object.Instantiate(StageSystem.instance.TeleportEffect).transform.position = FieldSystem.instance.Player.transform.position;
		yield return new WaitForSeconds(0.1f);
		yield return new WaitForSeconds(0.4f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.StopRun = false;
		PlayData.TSavedata.Party.Clear();
		SaveManager.NowData.TutorialEnd = true;
		SaveManager.NowData.Try1Ark = true;
		SaveManager.savemanager.Save();
		yield return new WaitForSeconds(1.5f);
		TempDial.Activate();
		PlayData.StoryPart = false;
	}
}
