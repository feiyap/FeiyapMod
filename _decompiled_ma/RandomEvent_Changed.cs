public class RandomEvent_Changed : BaseEventObject
{
	public RandomEvent_Changed_Save Save
	{
		get
		{
			return MainSaveData as RandomEvent_Changed_Save;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public override void Init()
	{
		base.Init();
		Save = new RandomEvent_Changed_Save();
	}

	public void Active()
	{
		RandomEventUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_RandomEventMainUI, AddressableLoadManager.ManageType.None).GetComponent<RandomEventUI>();
		component.EventInit(Save.EventString, Save.MainScript, MyEventObj);
		MyEventObj.GetComponent<PlayerStop>().CanStatOpen = true;
		Save.MainScript = component.MainScript;
	}
}
