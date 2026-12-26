using System.Collections.Generic;
using UnityEngine;

public class PartyUpgradeWindow : MonoBehaviour
{
	public GameObject Align;

	public GameObject UpgradeItem;

	public List<PartyUpgradeItem> Items = new List<PartyUpgradeItem>();

	public void Init()
	{
		if (Items.Count == 0)
		{
			for (int i = 0; i < 4; i++)
			{
				Items.Add(Misc.UIInst(UpgradeItem, Align.transform).GetComponent<PartyUpgradeItem>());
			}
		}
		for (int j = 0; j < 4; j++)
		{
			Items[j].Init(j);
		}
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
