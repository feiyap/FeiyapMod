using UnityEngine;

public class DemoEnd : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void DemoEndSc()
	{
		UIManager.inst.StartCoroutine(PauseWindow.ReturnArk());
	}
}
