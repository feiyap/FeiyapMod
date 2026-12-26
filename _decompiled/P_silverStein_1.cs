using System.Collections;
using GameDataEditor;

public class P_silverStein_1 : Buff, IP_Draw
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (Drawskill.IsCreatedInBattle && Drawskill.IsDamage && Drawskill.ExtendedFind("Extended_SilverStein_Ex_0") == null && Drawskill.Master.Info.KeyData != GDEItemKeys.Character_SilverStein && Drawskill.MySkill.KeyID != GDEItemKeys.Skill_S_SilverStein_10_0 && Drawskill.MySkill.KeyID != GDEItemKeys.Skill_S_SilverStein_10)
		{
			Drawskill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SilverStein_Ex_0));
		}
		yield return null;
	}
}
