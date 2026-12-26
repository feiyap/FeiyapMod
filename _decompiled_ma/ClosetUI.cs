using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class ClosetUI : MonoBehaviour
{
	public Transform ClosetList;

	public List<GDEStartingPartyData> Partys = new List<GDEStartingPartyData>();

	public GameObject PartyButton;

	public GameObject StartingItemM;

	public GameObject StartingPartyMember;

	public GameObject[] MemberView;

	public Text InfoName;

	public Text InfoDes;

	public GDEStartingPartyData NowSelected;

	public List<ItemBase> SelectedItems = new List<ItemBase>();

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init()
	{
		Partys.Add(new GDEStartingPartyData(GDEItemKeys.StartingParty_Party_Defult));
		Partys.Add(new GDEStartingPartyData(GDEItemKeys.StartingParty_Party_Adventurer));
		for (int i = 0; i < Partys.Count; i++)
		{
			GameObject obj = Object.Instantiate(PartyButton);
			obj.transform.SetParent(ClosetList);
			obj.transform.localScale = new Vector3(1f, 1f, 1f);
			obj.transform.localPosition = new Vector3(0f, 0f, 0f);
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.Find("Text").GetComponent<Text>().text = Partys[i].Name;
			obj.GetComponent<ClosetButton>().Init(this, Partys[i]);
		}
	}
}
