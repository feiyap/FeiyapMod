using Dialogical;
using UnityEngine;

public class CampAnvil : BaseEventObject
{
	public DialogueTree CampAnvilDia;

	public DialogueTree CampAnvilEnd;

	public GameObject WindowOB;

	public CampAnvilEvent EventWindow;

	private void Start()
	{
	}

	private void Update()
	{
		GetComponent<Dialogue>().tree = CampAnvilDia;
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<CampAnvilEvent>();
	}
}
