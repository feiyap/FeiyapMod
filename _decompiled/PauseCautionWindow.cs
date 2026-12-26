using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PauseCautionWindow : MonoBehaviour
{
	public delegate void ApplyDel();

	public ApplyDel ApplyDelegate;

	public Action DeleteDel;

	public TextMeshProUGUI Desc;

	public List<RectTransform> Buttons = new List<RectTransform>();

	private PadLayout layout;

	private void Start()
	{
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(PauseCautionWindow),
				TargetType = typeof(OptionButton),
				UseBox = false,
				CanChangeLayout = false
			};
			layout.Targets.AddRange(Buttons);
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
				GamepadManager.SetTargetIndex(0);
				GamepadManager.Add(layout, change: true);
			}
		}
	}

	private void Update()
	{
		if ((GamepadManager.IsPad || GamepadManager.IsLayoutMode) && layout != null && GamepadManager.Get() != layout)
		{
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
	}

	private void OnDisable()
	{
		Cancel();
	}

	public void init(string Descs, ApplyDel del)
	{
		Desc.text = "<color=red>" + Descs;
		ApplyDelegate = del;
	}

	public void Cancel()
	{
		DeleteDel?.Invoke();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Apply()
	{
		ApplyDelegate();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
		GamepadManager.SetTargetIndex(0);
		GamepadManager.Remove(layout);
	}
}
