using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Dream1Triggers : MonoBehaviour
{
	private string prevSkin = "";

	public GameObject DreamParticle;

	private string _nowLucySkinKey;

	private void Start()
	{
		prevSkin = SaveManager.NowData.LucySkin;
		SaveManager.NowData.LucySkin = "skin_1";
		FieldSystem.instance.Playercontrol.RoguelikePartSpine();
		Object.Instantiate(DreamParticle, FieldSystem.instance.MainCamera.transform);
		UIManager.inst.CallSkipNotice(1f);
		_nowLucySkinKey = SaveManager.NowData.LucySkin;
		CharacterSkinData.ChangeSkin("skin_1");
	}

	private void Update()
	{
	}

	public void ShakeCam()
	{
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(3f, 3f, 35);
	}

	public void HaningSound()
	{
		MasterAudio.PlaySound("Hanging");
	}

	public void BodyFallSound()
	{
		MasterAudio.PlaySound("Body Fall");
		MasterAudio.PlaySound("DreamAmbi2");
		MasterAudio.PlaySound("Heart Beat", 1f, null, 0.5f);
	}

	public void BodyViewSound()
	{
		MasterAudio.PlaySound("BodyView");
	}

	public void CreppySound()
	{
		MasterAudio.PlaySound("CreppySound");
	}

	public void Hanging()
	{
		MasterAudio.PlaySound("Hanging");
		MasterAudio.PlaySound("Insidious Reverse");
	}

	public void EndScene()
	{
		UIManager.inst.StartCoroutine(_EndScene());
	}

	public IEnumerator _EndScene()
	{
		SaveManager.NowData.ViewDream1 = true;
		PlayData.DreamWakeScene = true;
		MasterAudio.StopEverything();
		PlayData.IsSkip = false;
		FieldSystem.instance.Playercontrol.Spinedata.loop = true;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		SaveManager.NowData.LucySkin = prevSkin;
		FieldSystem.instance.Playercontrol.RoguelikePartSpine();
		if (PlayData.TSavedata.IsReplay)
		{
			if (GameObject.Find("DreamSmoke(Clone)") != null)
			{
				Object.Destroy(GameObject.Find("DreamSmoke(Clone)"));
			}
			FieldSystem.instance.Playercontrol.SpeedPer = 100;
			FieldSystem.instance.ReturnToReplayUI();
		}
		else
		{
			SceneManager.LoadScene("Field");
			UIManager.inst.ForceFadeIn();
		}
		yield return null;
	}
}
