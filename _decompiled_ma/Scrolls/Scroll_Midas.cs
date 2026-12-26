using GameDataEditor;

namespace Scrolls;

public class Scroll_Midas : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		UIManager.InstantiateActiveAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_ItemMidas).Gameobject_Path, AddressableLoadManager.ManageType.None).GetComponent<UI_Midas>().UseItem = MyItem;
		return false;
	}
}
