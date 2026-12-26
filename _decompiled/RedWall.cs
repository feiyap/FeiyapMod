using System.Collections;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class RedWall : MonoBehaviour
{
	public GameObject KeyObject;

	public Transform KeyHold;

	public GameObject MainCol;

	public SpriteRenderer Keyholdsprite;

	public SpriteRenderer KeyObjectsp;

	public SpriteRenderer MainWall;

	public GameObject mParticle;

	public Camp MainCamp;

	public bool on;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ColOne()
	{
		bool flag = false;
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_RWEnterItem) >= 1)
		{
			flag = true;
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_RWEnterItem, 1);
		}
		if (PlayData.TSavedata.Crimson_Open)
		{
			flag = true;
		}
		if (flag)
		{
			if (!PlayData.TSavedata.Crimson_Open)
			{
				PlayData.TSavedata.Crimson_Open = true;
			}
			GetComponent<BoxCollider2D>().enabled = false;
			StartCoroutine(CrimsonWallOff());
		}
	}

	public void Off()
	{
		MainCamp.CrimsonOpen = true;
		on = true;
		StartCoroutine(CrimsonWallOff());
	}

	public IEnumerator CrimsonWallOff()
	{
		KeyObject.SetActive(value: true);
		mParticle.SetActive(value: true);
		yield return new WaitForSecondsRealtime(0.5f);
		MainWall.DOColor(new Color(1f, 1f, 1f, 0f), 1f);
		Keyholdsprite.DOColor(new Color(0f, 0f, 0f, 0f), 1f);
		KeyObjectsp.DOColor(new Color(1f, 1f, 1f, 0f), 1f);
		yield return new WaitForSecondsRealtime(0.5f);
		MainCol.SetActive(value: false);
		yield return null;
	}

	public void Enter()
	{
		if (SaveManager.NowData.storydata.GetStory8orBook && PlayData.TSavedata.StageNum <= 4)
		{
			FieldSystem.instance.StartCoroutine(Camp._MasterMemory(PlayData.TSavedata.StageNum, IsCrimson: true, this));
		}
		else
		{
			FieldSystem.instance.StartCoroutine(redwilderenter());
		}
	}

	public IEnumerator redwilderenter()
	{
		yield return StartCoroutine(UIManager.inst.FadeSquare_Out());
		MasterAudio.FadeOutAllOfSound("Campfire", 1f);
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		yield return new WaitForSecondsRealtime(1f);
		SaveManager.NowData.CrimsonEnter = true;
		PlayData.TSavedata.GoRedWild = true;
		FieldSystem.instance.StageStart(GDEItemKeys.Stage_Stage_Crimson);
	}
}
