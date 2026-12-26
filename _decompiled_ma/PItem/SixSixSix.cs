using System.Collections;
using GameDataEditor;

namespace PItem;

public class SixSixSix : PassiveItemBase, IP_Draw
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw && (Drawskill.MySkill.User == "LucyCurse" || Drawskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_Main))
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.AP++;
		}
		yield return null;
	}
}
