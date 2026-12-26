using System.Collections.Generic;

namespace UseItem;

public class ArtifactPouch : UseitemBase
{
	public override bool Use()
	{
		GetRelics();
		return true;
	}

	private void GetRelics()
	{
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
		{
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom()
		});
	}
}
