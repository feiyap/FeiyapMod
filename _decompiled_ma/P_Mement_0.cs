using System.Collections;
using GameDataEditor;

public class P_Mement_0 : Buff, IP_Draw
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (Drawskill.IsCreatedInBattle && Drawskill.AP >= 1 && Drawskill.ExtendedFind("Mement_Ex_0") == null && Drawskill.Master.Info.KeyData != GDEItemKeys.Character_Mement)
		{
			Drawskill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Mement_Ex_0));
		}
		yield return null;
	}
}
