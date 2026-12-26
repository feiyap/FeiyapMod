using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainOptionMenu : MonoBehaviour
{
	public List<OptionButton> Buttons;

	private PadLayout layout;

	public GameObject RestartWindow;

	private int index;

	public GamePlayOption gamePlayOption;

	private List<RectTransform> ButtonTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (OptionButton button in Buttons)
			{
				if (button.gameObject.activeSelf && button.GetComponent<CanvasGroup>().interactable)
				{
					list.Add(button.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private void OnDisable()
	{
		index = GamepadManager.GetTargetIndex();
	}

	private void OnEnable()
	{
		GamepadManager.SetTargetIndex(index);
	}

	private void Start()
	{
		if (layout == null)
		{
			layout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(MainOptionMenu),
				TargetType = typeof(OptionButton),
				CanChangeLayout = false,
				UseBox = false
			};
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.Add(layout, change: true);
			}
		}
	}

	public void ChangeToLayout()
	{
		GamepadManager.SetTargetIndex(index);
		GamepadManager.ChangeLayout(layout, IndexChange: true);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			Esc();
		}
		else if ((GamepadManager.IsPad || GamepadManager.IsLayoutMode) && layout != null)
		{
			layout.Targets = ButtonTrs;
			if (GamepadManager.Get() != layout)
			{
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
		}
	}

	public void Esc()
	{
		GamepadManager.Remove(layout);
		SceneManager.UnloadSceneAsync("MainOption");
		UIManager.MainOptionOut = false;
		if (Object.FindObjectOfType<MainSceneScript>() != null)
		{
			Object.FindObjectOfType<MainSceneScript>().isMain = true;
		}
	}

	public void OpenRestartWindow()
	{
		PauseCautionWindow.ApplyDel del = ApplcationQuit;
		PauseCautionWindow component = Misc.UIInst(RestartWindow, base.transform).GetComponent<PauseCautionWindow>();
		component.init(ScriptLocalization.UI_Option.RestartDesc, del);
		component.Desc.color = Color.white;
		component.DeleteDel = delegate
		{
			gamePlayOption.isApply = false;
		};
	}

	public void ApplcationQuit()
	{
		Application.Quit();
	}
}
