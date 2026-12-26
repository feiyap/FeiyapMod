using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public abstract class ModEditorSubPanel : MonoBehaviour
{
	internal Toggle SubPanelToggle;

	internal ModEditorPanel Main;

	public abstract string SubPanelTitle { get; }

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

	public virtual bool interactable => true;

	public bool active
	{
		get
		{
			if (GetType() == ModEditorV2.instance.NowPanel)
			{
				return Main.active;
			}
			return false;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public virtual void Refresh()
	{
		if (Main.active)
		{
			if (!interactable)
			{
				base.gameObject.SetActive(value: false);
			}
			SubPanelToggle.interactable = interactable;
		}
	}

	public virtual void UpdateInfo()
	{
		Refresh();
	}

	public virtual void ClearInfo()
	{
		Refresh();
	}
}
