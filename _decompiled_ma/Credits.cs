using DG.Tweening;
using UnityEngine;

public class Credits : MonoBehaviour
{
	public Transform Main;

	public MainSceneScript MainScript;

	public float speed = 0.15f;

	private void Start()
	{
		if (MainScript == null)
		{
			GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	private void Update()
	{
		Main.Translate(0f, speed, 0f);
		if (Input.GetMouseButton(0) || Input.GetKey(GamepadManager.XBOX_A_KEY))
		{
			Main.Translate(0f, speed * 4f, 0f);
		}
		if (!(Main.localPosition.y >= 13800f) && !Input.GetKeyDown(KeyCode.Escape) && !Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			return;
		}
		if (MainScript != null)
		{
			MainScript.CraditBack();
			return;
		}
		GetComponent<CanvasGroup>().DOFade(0f, 1f).SetEase(Ease.Linear).OnComplete(delegate
		{
			Object.Destroy(base.gameObject);
		});
	}

	public void OnEnable()
	{
		Main.localPosition = new Vector3(0f, -600f);
	}
}
