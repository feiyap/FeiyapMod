using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoArkMod;

public class ConfirmUI : MonoBehaviour
{
	public TextMeshProUGUI Title;

	public TextMeshProUGUI Content;

	public Button ApplyBtn;

	public Button CancelBtn;

	internal UnityAction UpdateDelegate;

	public void Init(string title, string context, UnityAction applyDelegate, UnityAction updateDelegate = null)
	{
		base.gameObject.SetActive(value: true);
		Title.text = title;
		Content.text = context;
		ApplyBtn.onClick.RemoveAllListeners();
		ApplyBtn.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
		});
		if (applyDelegate != null)
		{
			ApplyBtn.gameObject.SetActive(value: true);
			ApplyBtn.onClick.AddListener(QuitConfirmUI);
			ApplyBtn.onClick.AddListener(applyDelegate);
		}
		else
		{
			ApplyBtn.gameObject.SetActive(value: false);
		}
		CancelBtn.gameObject.SetActive(value: true);
		UpdateDelegate = updateDelegate;
	}

	public void QuitConfirmUI()
	{
		UpdateDelegate = null;
	}

	private void Update()
	{
		UpdateDelegate?.Invoke();
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
			if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				ApplyBtn.onClick?.Invoke();
				GamepadManager.LayoutStop = false;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
			{
				CancelBtn.onClick?.Invoke();
				GamepadManager.LayoutStop = false;
			}
		}
	}
}
