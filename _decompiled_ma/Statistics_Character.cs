using System;
using System.Collections.Generic;

[Serializable]
public class Statistics_Character
{
	public string CharKey;

	public int CasualClear;

	public int NomalClear;

	public int ExpertClear;

	public int PlayNum;

	public int HopeNomalClear;

	public int HopeExpertClear;

	public int HopePlayNum;

	public int FriendshipLV;

	public int FriendshipAmount;

	public bool IsCrimsonDialogue;

	public bool IsPlusSkill;

	public List<string> GetGiftItems = new List<string>();
}
