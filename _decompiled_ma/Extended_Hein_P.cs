public class Extended_Hein_P : Skill_Extended, IP_PlushitMainskill
{
	public int PassiveUseNum;

	public void PlushitMain(Skill Plushit, BattleChar Targets)
	{
		Extended_Hein_P extended_Hein_P = new Extended_Hein_P();
		extended_Hein_P.PassiveUseNum = PassiveUseNum;
		if (Plushit.ExtendedFind("Extended_Hein_P") != null)
		{
			(Plushit.ExtendedFind("Extended_Hein_P") as Extended_Hein_P).PassiveUseNum = extended_Hein_P.PassiveUseNum;
		}
		if (Plushit.ExtendedFind("Extended_Hein_P") == null)
		{
			Plushit.ExtendedAdd(extended_Hein_P);
		}
	}
}
