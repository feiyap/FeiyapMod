using UnityEngine;

public class Story4LucyParty : MonoBehaviour
{
	public Dialogue MainDial;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void DialogueOn()
	{
		MainDial.Activate();
	}

	public void LucyPartyOn()
	{
		UIManager.FieldUIOn();
		Object.Destroy(base.gameObject, 3f);
	}
}
