using GameDataEditor;

namespace Scrolls;

public class Scroll_Vitality : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		PlayData.BattleLucy.BuffAdd(GDEItemKeys.Buff_B_Scroll_Vitality, PlayData.BattleLucy);
		return base.ScrollUse();
	}
}
