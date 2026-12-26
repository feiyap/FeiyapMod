using UnityEngine;

public class Event_Book : BaseEventObject
{
	public GameObject WindowOB;

	public Event_BookEvent EventWindow;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<Event_BookEvent>();
		EventWindow.Init(MyEventObj, this);
	}
}
