using UnityEngine;

public class ArchAngel : BaseEventObject
{
	public GameObject WindowOB;

	public ArchAngelEvent EventWindow;

	public bool First
	{
		get
		{
			return Save.First;
		}
		set
		{
			Save.First = value;
		}
	}

	public ArchAngelSave Save
	{
		get
		{
			return MainSaveData as ArchAngelSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<ArchAngelEvent>();
		EventWindow.Init(MyEventObj, this);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public override void Init()
	{
		Save = new ArchAngelSave();
		base.Init();
	}
}
