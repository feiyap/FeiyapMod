using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public class ListEditorV2 : MonoBehaviour
{
	public Transform Align;

	public GameObject Prefab;

	public UnityEvent onValueChange;

	internal List<ListEditorElement> elements = new List<ListEditorElement>();

	public int Count => elements.Count;

	public void Reset()
	{
		Align.DestroyAllChildren();
		elements.Clear();
	}

	public void AddData<T>(T data)
	{
		ListEditorElement<T> component = Object.Instantiate(Prefab, Align).GetComponent<ListEditorElement<T>>();
		if (component != null)
		{
			component.Value = data;
			component.Main = this;
			component.RefreshUI();
			elements.Add(component);
		}
	}

	public List<T> Get<T>()
	{
		List<T> list = new List<T>();
		for (int i = 0; i < elements.Count; i++)
		{
			ListEditorElement<T> listEditorElement = elements[i] as ListEditorElement<T>;
			if (listEditorElement != null)
			{
				list.Add(listEditorElement.Value);
			}
		}
		return list;
	}

	public void SetDatas<T>(List<T> datas)
	{
		if (datas == null)
		{
			return;
		}
		for (int i = 0; i < datas.Count; i++)
		{
			if (i < elements.Count)
			{
				ListEditorElement<T> listEditorElement = elements[i] as ListEditorElement<T>;
				if (listEditorElement != null)
				{
					listEditorElement.Value = datas[i];
					listEditorElement.RefreshUI();
				}
			}
		}
		for (int j = datas.Count; j < elements.Count; j++)
		{
			ListEditorElement<T> listEditorElement2 = elements[j] as ListEditorElement<T>;
			if (listEditorElement2 != null)
			{
				elements.Remove(listEditorElement2);
				j--;
				Object.Destroy(listEditorElement2.gameObject);
			}
		}
		for (int k = elements.Count; k < datas.Count; k++)
		{
			AddData(datas[k]);
		}
	}
}
