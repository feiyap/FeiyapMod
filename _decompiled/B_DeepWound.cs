using System.Collections;
using GameDataEditor;

public class B_DeepWound : Buff, IP_Draw
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (Drawskill.Master == BChar)
		{
			Drawskill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_DeepWound_Ex));
		}
		yield return null;
	}
}
