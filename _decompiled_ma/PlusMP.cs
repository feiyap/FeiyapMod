using System;

[Serializable]
public class PlusMP
{
	public int PlusMP_OnlyHand;

	public int PlusMP_Fixed;

	public int PlusMP_Deck;

	public int PlusMP_UsedDeck;

	public int PlusMP_Skills;

	public static PlusMP operator +(PlusMP A, PlusMP B)
	{
		return new PlusMP
		{
			PlusMP_OnlyHand = A.PlusMP_OnlyHand + B.PlusMP_OnlyHand,
			PlusMP_Fixed = A.PlusMP_Fixed + B.PlusMP_Fixed,
			PlusMP_Deck = A.PlusMP_Deck + B.PlusMP_Deck,
			PlusMP_UsedDeck = A.PlusMP_UsedDeck + B.PlusMP_UsedDeck,
			PlusMP_Skills = A.PlusMP_Skills + B.PlusMP_Skills
		};
	}

	public static PlusMP operator -(PlusMP A, PlusMP B)
	{
		return new PlusMP
		{
			PlusMP_OnlyHand = A.PlusMP_OnlyHand - B.PlusMP_OnlyHand,
			PlusMP_Fixed = A.PlusMP_Fixed - B.PlusMP_Fixed,
			PlusMP_Deck = A.PlusMP_Deck - B.PlusMP_Deck,
			PlusMP_UsedDeck = A.PlusMP_UsedDeck - B.PlusMP_UsedDeck,
			PlusMP_Skills = A.PlusMP_Skills - B.PlusMP_Skills
		};
	}

	public static PlusMP Statmultiplication(PlusMP A, float Num)
	{
		return new PlusMP
		{
			PlusMP_OnlyHand = (int)((float)A.PlusMP_OnlyHand * Num),
			PlusMP_Fixed = (int)((float)A.PlusMP_Fixed * Num),
			PlusMP_Deck = (int)((float)A.PlusMP_Deck * Num),
			PlusMP_UsedDeck = (int)((float)A.PlusMP_UsedDeck * Num),
			PlusMP_Skills = (int)((float)A.PlusMP_Skills * Num)
		};
	}

	public PlusMP Clone()
	{
		return new PlusMP
		{
			PlusMP_OnlyHand = PlusMP_OnlyHand,
			PlusMP_Fixed = PlusMP_Fixed,
			PlusMP_Deck = PlusMP_Deck,
			PlusMP_UsedDeck = PlusMP_UsedDeck,
			PlusMP_Skills = PlusMP_Skills
		};
	}
}
