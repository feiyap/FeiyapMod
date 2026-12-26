using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClosetButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public GDEStartingPartyData MyData;

	public ClosetUI MainUI;

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void Init(ClosetUI Main, GDEStartingPartyData Data)
	{
		MainUI = Main;
		MyData = Data;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
