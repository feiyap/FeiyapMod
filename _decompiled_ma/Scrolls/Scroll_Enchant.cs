using GameDataEditor;

namespace Scrolls;

public class Scroll_Enchant : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		UIManager.InstantiateActiveAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_ItemEnchant).Gameobject_Path, AddressableLoadManager.ManageType.None).GetComponent<UI_Enchant>().UseItem = MyItem;
		return false;
	}
}
