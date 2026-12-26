using UnityEngine;

public class TextDialog : MonoBehaviour
{
	public GameObject ObjectText;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(string Text)
	{
		ObjectText.GetComponent<PrintText>().TextInput(Text);
		GetComponent<Animator>().Rebind();
		GetComponent<Animator>().Play("ODialog_Close");
		GetComponent<Animator>().CrossFade("ODialog_Open", 0.1f);
		Invoke("Close", 1.5f);
	}

	public void Close()
	{
		GetComponent<Animator>().CrossFade("ODialog_Close", 0.1f);
		Object.Destroy(base.gameObject, 0.2f);
	}
}
