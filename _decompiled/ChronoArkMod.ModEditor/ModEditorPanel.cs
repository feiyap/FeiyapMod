using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public abstract class ModEditorPanel : MonoBehaviour
{
	internal Toggle PanelToggle;

	internal ModEditorSubPanel[] SubPanels = new ModEditorSubPanel[0];

	private Type _NowSubPanel;

	public abstract string PanelTitle { get; }

	public ConfirmUI confirmUI => ModEditorV2.instance.confirmUI;

	public ModEditorInfo info
	{
		get
		{
			return ModEditorV2.instance.info;
		}
		set
		{
			ModEditorV2.instance.info = value;
		}
	}

	public Type NowSubPanel
	{
		get
		{
			return _NowSubPanel;
		}
		set
		{
			if (_NowSubPanel != value)
			{
				_NowSubPanel = value;
				ShowSubPanel(GetPanel(value));
				Refresh();
			}
		}
	}

	public virtual bool interactable => true;

	public bool active => GetType() == ModEditorV2.instance.NowPanel;

	public virtual bool NoButton => false;

	public virtual void Init()
	{
		SubPanels = base.transform.GetComponentsInChildren<ModEditorSubPanel>(includeInactive: true);
		SubPanels.ForEach(delegate(ModEditorSubPanel p)
		{
			p.Main = this;
		});
	}

	public virtual void Refresh()
	{
		base.gameObject.SetActive(active);
		if (active)
		{
			if (!interactable)
			{
				base.gameObject.SetActive(value: false);
			}
			ModEditorSubPanel[] subPanels = SubPanels;
			foreach (ModEditorSubPanel modEditorSubPanel in subPanels)
			{
				modEditorSubPanel.gameObject.SetActive(modEditorSubPanel.GetType() == NowSubPanel);
				modEditorSubPanel.Refresh();
				modEditorSubPanel.SubPanelToggle.isOn = modEditorSubPanel.GetType() == NowSubPanel;
			}
			if (!SubPanels.Any((ModEditorSubPanel p) => p.gameObject.activeSelf) && SubPanels.Length != 0)
			{
				NowSubPanel = SubPanels.First().GetType();
			}
		}
		PanelToggle.interactable = interactable;
		PanelToggle.isOn = active;
	}

	public virtual void ShowSubPanel(ModEditorSubPanel subPanel)
	{
		subPanel.SubPanelToggle.isOn = true;
		subPanel.UpdateInfo();
	}

	public ModEditorSubPanel GetPanel(Type type)
	{
		return SubPanels.First((ModEditorSubPanel x) => x.GetType() == type);
	}

	public T GetPanel<T>() where T : ModEditorSubPanel
	{
		return SubPanels.First((ModEditorSubPanel x) => x.GetType() == typeof(T)) as T;
	}

	private void Update()
	{
	}

	public virtual void UpdateInfo()
	{
		Refresh();
		ModEditorSubPanel[] subPanels = SubPanels;
		for (int i = 0; i < subPanels.Length; i++)
		{
			subPanels[i].UpdateInfo();
		}
	}

	public virtual void ClearInfo()
	{
		Refresh();
		ModEditorSubPanel[] subPanels = SubPanels;
		for (int i = 0; i < subPanels.Length; i++)
		{
			subPanels[i].ClearInfo();
		}
	}
}
