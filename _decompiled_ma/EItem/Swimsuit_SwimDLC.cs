using System.Collections;
using GameDataEditor;

namespace EItem;

public class Swimsuit_SwimDLC : EquipBase, IP_Draw
{
	public override void Init()
	{
		base.Init();
		PlusStat.hit = 5f;
		PlusStat.PlusCriDmg = 30f;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (Drawskill.IsCreatedInBattle)
		{
			Buff buff = BChar.BuffReturn(GDEItemKeys.Buff_B_Swimsuit_SwimDLC);
			if (buff == null || buff.StackNum < buff.BuffData.MaxStack)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_Swimsuit_SwimDLC, BChar);
			}
		}
		yield break;
	}
}
