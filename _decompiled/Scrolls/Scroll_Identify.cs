using GameDataEditor;

namespace Scrolls;

public class Scroll_Identify : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		UIManager.InstantiateActiveAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_ItemIdentify).Gameobject_Path, AddressableLoadManager.ManageType.None).GetComponent<UI_Identify>().UseItem = MyItem;
		return false;
	}
}
