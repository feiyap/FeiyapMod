using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod;

public class ModCollectionUI : MonoBehaviour
{
	public ModUI Main;

	public TMP_Dropdown CollectionDropdown;

	internal int CurrentIndex;

	public TMP_InputField NameInputfield;

	public Transform ModScrollAlign;

	public GameObject ModCollection_Prefab;

	public ModCollection CurrentCollection
	{
		get
		{
			if (ModCollection.Collections.Count == 0)
			{
				CurrentIndex = 0;
				return CreateNewCollection();
			}
			CurrentIndex = Mathf.Clamp(CurrentIndex, 0, ModCollection.Collections.Count - 1);
			return ModCollection.Collections[CurrentIndex];
		}
	}

	public void OnEnable()
	{
		ModCollection.Init();
		CollectionDropdownChange();
		UpdateUI(CurrentCollection);
	}

	public void CollectionDropdownChange()
	{
		CollectionDropdown.options.Clear();
		ModCollection.Collections.ForEach(delegate(ModCollection c)
		{
			CollectionDropdown.options.Add(new TMP_Dropdown.OptionData(c.Name));
		});
		CollectionDropdown.SetValueWithoutNotify(CurrentIndex);
		CollectionDropdown.RefreshShownValue();
	}

	public void OnModCollectionChange()
	{
		ModCollection.Save();
		CollectionDropdownChange();
	}

	public void CollectionIndexChange(int index)
	{
		CurrentIndex = index;
		UpdateUI(CurrentCollection);
	}

	public ModCollection CreateNewCollection()
	{
		ModCollection coll = new ModCollection();
		coll.Name = "Collection " + (ModCollection.Collections.Count + 1);
		while (ModCollection.Collections.Any((ModCollection c) => c.Name == coll.Name))
		{
			coll.Name += "@";
		}
		coll.ModIDs.AddRange(ModManager.EnabledMods);
		ModCollection.Collections.Add(coll);
		CurrentIndex = ModCollection.Collections.Count - 1;
		OnModCollectionChange();
		UpdateUI(CurrentCollection);
		return coll;
	}

	public void DeleteCollection()
	{
		ModCollection.Collections.RemoveAt(CurrentIndex);
		CurrentIndex = 0;
		OnModCollectionChange();
		UpdateUI(CurrentCollection);
	}

	public void OverrideCollection()
	{
		CurrentCollection.ModIDs.Clear();
		CurrentCollection.ModIDs.AddRange(ModManager.EnabledMods);
		OnModCollectionChange();
		UpdateUI(CurrentCollection);
	}

	public void UseCurrentCollection()
	{
		foreach (KeyValuePair<string, ModScrollElementScript> modscrolLElement in Main.ModscrolLElements)
		{
			bool isOn = CurrentCollection.ModIDs.Contains(modscrolLElement.Key);
			modscrolLElement.Value.isEnabledTog.isOn = isOn;
		}
		ModManager.EnabledMods.Clear();
		foreach (string modID in CurrentCollection.ModIDs)
		{
			if (ModManager.AllModIDs.Contains(modID))
			{
				ModManager.EnabledMods.Add(modID);
			}
		}
		Main.AlignSort();
	}

	public void UpdateUI(ModCollection modCollection)
	{
		NameInputfield.text = modCollection.Name;
		for (int i = 0; i < modCollection.ModIDs.Count; i++)
		{
			Transform transform = ((i >= ModScrollAlign.childCount) ? Object.Instantiate(ModCollection_Prefab, ModScrollAlign).transform : ModScrollAlign.GetChild(i));
			if (transform != null)
			{
				ModCollectionScrollElement component = transform.GetComponent<ModCollectionScrollElement>();
				component.Main = this;
				component.Set(modCollection.ModIDs[i]);
			}
		}
		List<Transform> list = new List<Transform>();
		for (int j = modCollection.ModIDs.Count; j < ModScrollAlign.childCount; j++)
		{
			list.Add(ModScrollAlign.GetChild(j));
		}
		foreach (Transform item in list)
		{
			Object.Destroy(item.gameObject);
		}
	}

	public void OnNameChange(string name)
	{
		CurrentCollection.Name = name;
		CollectionDropdownChange();
		OnModCollectionChange();
	}

	public void OnCreateBtnClick()
	{
		Main.confirmUI.Init("Create a new Mod collection?", "The currently enabled Mods will be added to this collection by default.", delegate
		{
			CreateNewCollection();
		});
	}

	public void OnDeleteBtnClick()
	{
		Main.confirmUI.Init("Delete [" + CurrentCollection.Name + "]", "", DeleteCollection);
	}

	public void OnOverrideBtnClick()
	{
		Main.confirmUI.Init("Override [" + CurrentCollection.Name + "]?", "Use the currently enabled mod to override [" + CurrentCollection.Name + "]", OverrideCollection);
	}

	public void OnUseBtnClick()
	{
		Main.confirmUI.Init("Use [" + CurrentCollection.Name + "] as enabled mods?", "", UseCurrentCollection);
	}
}
