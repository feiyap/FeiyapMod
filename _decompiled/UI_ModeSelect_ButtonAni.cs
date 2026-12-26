using UnityEngine;

public class UI_ModeSelect_ButtonAni : MonoBehaviour
{
	public Animator MainAni;

	public void OnPointerClick()
	{
		MainAni.SetBool("Click", value: true);
	}

	public void OnPointerEnter()
	{
		MainAni.SetBool("Enter", value: true);
	}

	public void OnPointerExit()
	{
		MainAni.SetBool("Enter", value: false);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
