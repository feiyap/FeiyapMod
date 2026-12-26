using GameDataEditor;

namespace UseItem;

public class RedHammer : UseitemBase
{
	public override bool Use()
	{
		UIManager.InstantiateActiveAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_RedHammer).Gameobject_Path, AddressableLoadManager.ManageType.None).GetComponent<UI_RedHammer>().UseItem = MyItem;
		return false;
	}
}
