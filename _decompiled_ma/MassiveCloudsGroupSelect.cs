using System;
using System.Collections.Generic;
using System.Linq;
using Mewlist;
using UnityEngine;
using UnityEngine.UI;

public class MassiveCloudsGroupSelect : MonoBehaviour
{
	[Serializable]
	public class Group
	{
		public string Name;

		public List<MassiveCloudsProfile> Profiles = new List<MassiveCloudsProfile>();
	}

	public GameObject ItemTemplate;

	public Transform OptionsRoot;

	public List<Group> Groups = new List<Group>();

	public int initialGroup;

	public bool build;

	private void Start()
	{
		Select(initialGroup);
		GetComponent<Dropdown>().value = initialGroup;
	}

	private void OnValidate()
	{
	}

	public void Select(int groupIndex)
	{
		foreach (Transform item in OptionsRoot)
		{
			if (ItemTemplate != item.gameObject)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		string groupName = GetComponent<Dropdown>().options[groupIndex].text;
		foreach (Group item2 in Groups.Where((Group group) => group.Name == groupName))
		{
			foreach (MassiveCloudsProfile profile in item2.Profiles)
			{
				GameObject obj = UnityEngine.Object.Instantiate(ItemTemplate);
				Toggle component = obj.GetComponent<Toggle>();
				MassiveCloudsProfileChanger component2 = obj.GetComponent<MassiveCloudsProfileChanger>();
				component.isOn = false;
				component2.SetProfile(profile);
				obj.SetActive(value: true);
				obj.transform.SetParent(OptionsRoot, worldPositionStays: false);
			}
		}
	}
}
