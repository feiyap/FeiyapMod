using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class FriendShipCharacterSelect : MonoBehaviour
{
	public Transform FaceOrigin;

	public TextMeshProUGUI CharName;

	[HideInInspector]
	public FriendShipUI MainUI;

	[HideInInspector]
	public string CharKeyid;

	public GameObject OverLine;

	public GameObject FriendShipLine;

	public List<GameObject> IconList = new List<GameObject>();

	public List<GameObject> UpIconList = new List<GameObject>();

	private int Level;

	public bool CanFriendShip;

	public GameObject FG;

	public void Init()
	{
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(CharKeyid);
		Level = charData.FriendshipLV;
		for (int i = 0; i < IconList.Count; i++)
		{
			if (i < Level)
			{
				IconList[i].SetActive(value: true);
			}
			else
			{
				IconList[i].SetActive(value: false);
			}
			UpIconList[i].SetActive(value: false);
		}
		CanFriendShip = new GDECharacterData(CharKeyid).CanFriendShip;
		if (!Misc.IsOriginPlaybleChar(CharKeyid))
		{
			CanFriendShip = true;
		}
		if (CharKeyid == GDEItemKeys.Character_Leryn && !SaveManager.NowData.storydata.LucyWakeUp)
		{
			FG.SetActive(value: true);
			GetComponent<SimpleTooltip>().ToolTipString_l2 = "";
			GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_FriendShip_FriendShip.Yet;
			GetComponent<SimpleTooltip>().enabled = true;
			CanFriendShip = false;
		}
		if (!CanFriendShip)
		{
			FG.SetActive(value: true);
			GetComponent<SimpleTooltip>().enabled = true;
		}
		FriendShipLine.SetActive(Level < 4 && charData.IsCrimsonDialogue && CanFriendShip);
	}

	public void Click()
	{
		if (CanFriendShip)
		{
			MainUI.NowCharKey = CharKeyid;
			MainUI.CharacterClick();
		}
	}

	public void Over()
	{
		OverLine.SetActive(value: true);
		base.transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
		if (CanFriendShip)
		{
			MainUI.LikeGiftSet(new GDECharacterData(CharKeyid));
		}
		MasterAudio.PlaySound("SE_ClickButton");
		if (Level <= 2)
		{
			_ = CanFriendShip;
		}
	}

	public void Exit()
	{
		OverLine.SetActive(value: false);
		base.transform.localScale = Vector3.one;
		MainUI.LikeGiftDesc.gameObject.SetActive(value: false);
		if (Level <= 2)
		{
			_ = CanFriendShip;
		}
	}
}
