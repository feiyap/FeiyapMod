using System.Collections;
using UnityEngine;

public class UseNecklace : BaseEventObject
{
	public Camp Main;

	public _2dxFX_Shiny_Reflect reflect;

	public GameObject TalkMarkObj;

	public IEnumerator Start()
	{
		reflect = GetComponentInChildren<_2dxFX_Shiny_Reflect>();
		if (reflect != null)
		{
			reflect.enabled = false;
			yield return new WaitForFixedUpdate();
			reflect.enabled = true;
		}
	}

	public void EventOn()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_UsenecklessUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UseNecklaceUI>().Main = this;
	}
}
