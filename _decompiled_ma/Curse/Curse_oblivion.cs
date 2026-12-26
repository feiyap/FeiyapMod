using GameDataEditor;

namespace Curse;

public class Curse_oblivion : EquipCurse
{
	public override void Init()
	{
		if (MyChar != null && MyChar.KeyData == GDEItemKeys.Character_Phoenix)
		{
			BattleText.InstFieldText(MyChar.GetAllyWindow, MyChar.GetData.Text_Character[12]);
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().Delete();
		}
	}
}
