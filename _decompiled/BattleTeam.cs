using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class BattleTeam
{
	public delegate void DrawInput(Skill skill);

	public List<Skill> ALLSKILLLIST = new List<Skill>();

	public List<Skill> Skills = new List<Skill>();

	public List<BattleChar> Chars = new List<BattleChar>();

	private List<BattleChar> G_AliveChars = new List<BattleChar>();

	private List<BattleChar> G_AliveCharsVanish = new List<BattleChar>();

	private int G_AliveCharGetFrame;

	private int G_AliveCharVanishGetFrame;

	public int UsedDeckToDeckNum;

	public int UsedPotionNum;

	public int MaxPotionNum = 3;

	public BattleAlly DummyCharAlly;

	public BattleAlly LucyAlly;

	private int _AP;

	public int WaitCount;

	public int DiscardCount;

	public List<Skill> Skills_Deck = new List<Skill>();

	public List<Skill> Skills_UsedDeck = new List<Skill>();

	public Skill[] Skills_Basic = new Skill[4];

	public PartyBarrier partybarrier = new PartyBarrier();

	public Skill LastDraw;

	public int TurnUseWaitNum;

	public int TurnActionNum;

	public int PlusAttackThisTurn;

	public bool NeedCantDrawCheck;

	private List<Skill_Extended> G_allextendedTemp = new List<Skill_Extended>();

	public List<BattleChar> AliveChars
	{
		get
		{
			if (G_AliveCharGetFrame != Time.frameCount)
			{
				G_AliveChars.Clear();
				foreach (BattleChar @char in Chars)
				{
					if (!@char.IsDead && !@char.GetStat.Vanish)
					{
						G_AliveChars.Add(@char);
					}
				}
				G_AliveCharGetFrame = Time.frameCount;
				return G_AliveChars;
			}
			return G_AliveChars;
		}
	}

	public List<BattleChar> AliveChars_Vanish
	{
		get
		{
			if (G_AliveCharVanishGetFrame != Time.frameCount)
			{
				G_AliveCharsVanish.Clear();
				foreach (BattleChar @char in Chars)
				{
					if (!@char.IsDead)
					{
						G_AliveCharsVanish.Add(@char);
					}
				}
				G_AliveCharVanishGetFrame = Time.frameCount;
				return G_AliveCharsVanish;
			}
			return G_AliveCharsVanish;
		}
	}

	public virtual BattleChar DummyChar => DummyCharAlly;

	public virtual BattleChar LucyChar => LucyAlly;

	public int MAXAP
	{
		get
		{
			int num = PlayData.AP;
			foreach (BattleChar aliveChar in AliveChars)
			{
				num += aliveChar.GetStat.MPR;
			}
			return num;
		}
	}

	public int AP
	{
		get
		{
			return _AP;
		}
		set
		{
			SetAP(value);
		}
	}

	public int GetDiscardCount
	{
		get
		{
			int num = 0;
			foreach (Item_Passive item in PlayData.Passive)
			{
				num += item.ItemScript.PlusStat.PlusDiscard;
			}
			foreach (BattleChar aliveChar in AliveChars)
			{
				num += aliveChar.GetStat.PlusDiscard;
			}
			num += LucyChar.GetStat.PlusDiscard;
			if (1 + num <= 0)
			{
				return 0;
			}
			return 1 + num;
		}
	}

	public bool CantDraw
	{
		get
		{
			if (Skills_Deck.Count == 0 && PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.RuleChange.UseShuffleLimit && PlayData.TSavedata.bMist.RuleChange.Shuffle)
			{
				return true;
			}
			if (NeedCantDrawCheck)
			{
				bool CantDraw = false;
				{
					foreach (IP_ChangeCantDraw item in BattleSystem.instance.IReturn<IP_ChangeCantDraw>())
					{
						item?.ChangeCantDraw(ref CantDraw);
					}
					return CantDraw;
				}
			}
			return false;
		}
	}

	public List<BattleChar> AliveChar_GetInstance()
	{
		G_AliveCharGetFrame = 0;
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(AliveChars);
		return list;
	}

	public void InitAliveCharFrameCount()
	{
		G_AliveCharVanishGetFrame = 0;
	}

	public List<BattleChar> GetAliveChars()
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleChar @char in Chars)
		{
			if (!@char.IsDead)
			{
				list.Add(@char);
			}
		}
		return list;
	}

	public void SetAP(int value, bool NewTurnRecover = false)
	{
		foreach (IP_APChanged item in BattleSystem.instance.IReturn<IP_APChanged>())
		{
			item?.APChanged(_AP, value, NewTurnRecover);
		}
		_AP = value;
		if (_AP >= 10)
		{
			_AP = 10;
		}
		if (_AP < 0)
		{
			_AP = 0;
		}
		if (!(this is EnemyTeam))
		{
			BattleSystem.instance.ActWindow.Init(this);
		}
	}

	public virtual void init(List<BattleChar> InputChars, bool Field = false)
	{
		if (InputChars != null)
		{
			Chars = InputChars;
		}
		if (PlayData.BattleLucyObject == null)
		{
			PlayData.BattleLucyObject = new GameObject("BattleDummyObject");
			PlayData.BattleLucyObject.AddComponent<BattleAlly>();
		}
		LucyAlly = PlayData.BattleLucyObject.GetComponent<BattleAlly>();
		if (BattleSystem.instance == null)
		{
			LucyAlly.enabled = false;
			LucyAlly.Info = PlayData.TSavedata.LucyInfo;
			LucyAlly.Info.Ally = true;
			LucyAlly.MyTeam = this;
			LucyAlly.IsLucy = true;
			if (LucyAlly.UI == null)
			{
				LucyAlly.UI = LucyAlly.gameObject.AddComponent<UIComponent>();
			}
		}
		if (Field)
		{
			if (PlayData.BattleDummyObject == null)
			{
				PlayData.BattleDummyObject = new GameObject("BattleDummyObject");
				PlayData.BattleDummyObject.AddComponent<BattleAlly>();
			}
			DummyCharAlly = PlayData.BattleDummyObject.GetComponent<BattleAlly>();
			DummyCharAlly.enabled = false;
			DummyCharAlly.Info.Ally = true;
			DummyCharAlly.MyTeam = this;
			DummyCharAlly.Dummy = true;
			DummyCharAlly.Info.OriginStat.hit = 100f;
			if (BattleSystem.instance == null && FieldSystem.instance != null)
			{
				LucyAlly.UI.BuffLayOut = FieldSystem.instance.LucyM.Align.gameObject;
			}
			return;
		}
		if (BattleSystem.instance != null)
		{
			LucyAlly.Buffs.Clear();
			LucyAlly.enabled = false;
			LucyAlly.Info = PlayData.TSavedata.LucyInfo;
			LucyAlly.Info.Ally = true;
			LucyAlly.MyTeam = this;
			LucyAlly.IsLucy = true;
			LucyAlly.BattleInfo = BattleSystem.instance;
			LucyAlly.UI = new UIComponent();
			BattleRandom.CreateRandomClass(LucyAlly);
			DummyCharAlly = BattleSystem.instance.gameObject.AddComponent<BattleAlly>();
			DummyCharAlly.enabled = false;
			DummyCharAlly.Info.Ally = true;
			DummyCharAlly.MyTeam = this;
			DummyCharAlly.BattleInfo = BattleSystem.instance;
			DummyCharAlly.Dummy = true;
			DummyCharAlly.Info.OriginStat.hit = 100f;
			BattleRandom.CreateRandomClass(DummyCharAlly);
			UsedPotionNum = 0;
			LucyAlly.UI.BuffLayOut = BattleSystem.instance.LucyBuffAlign.gameObject;
			foreach (BattleChar @char in Chars)
			{
				BattleAlly lucyAlly = @char as BattleAlly;
				@char.MyTeam = this;
				@char.Info.BattleInit();
				if (@char.Info.KeyData == GDEItemKeys.Character_LucyC)
				{
					LucyAlly = lucyAlly;
					LucyAlly.IsLucy = true;
					LucyAlly.IsLucyC = true;
				}
				if (@char.IsDead)
				{
					continue;
				}
				for (int i = 0; i < @char.Skills.Count; i++)
				{
					Skill skill = @char.Skills[i].CloneSkill(Perfect: false, null, @char.Skills[i].AllExtendeds);
					skill.CharinfoSkilldata.CopyData(@char.Skills[i]);
					ALLSKILLLIST.Add(skill);
				}
				foreach (ItemBase item in @char.Info.Equip)
				{
					if (item == null || (item as Item_Equip).MyData.EquipSkill == null)
					{
						continue;
					}
					foreach (GDESkillData item2 in (item as Item_Equip).MyData.EquipSkill)
					{
						ALLSKILLLIST.Add(Skill.TempSkill(item2.Key, @char, this));
					}
				}
			}
			BattleSystem.instance.BattleInitialSkillsData.Clear();
			for (int j = 0; j < Chars.Count; j++)
			{
				Skill skill2 = (Chars[j] as BattleAlly).BasicSkill.CloneSkill();
				(Chars[j] as BattleAlly).BasicSkill = skill2;
				Skills_Basic[j] = skill2;
				Chars[j].BattleBasicskillRefill = skill2;
				BattleSystem.instance.BattleInitialSkillsData.Add(skill2.CharinfoSkilldata);
			}
			foreach (string lucySkill in PlayData.TSavedata.LucySkills)
			{
				ALLSKILLLIST.Add(Skill.TempSkill(lucySkill, LucyAlly, this));
			}
			foreach (Skill item3 in ALLSKILLLIST)
			{
				BattleSystem.instance.BattleInitialSkillsData.Add(item3.CharinfoSkilldata);
			}
			Skills_Deck.AddRange(ALLSKILLLIST);
		}
		Skills_Deck = Shuffle(Skills_Deck);
		new List<Skill>().AddRange(Skills_Deck);
	}

	public void ShuffleDeck()
	{
		Skills_Deck = Shuffle(Skills_Deck);
	}

	public void HandTurnCheck()
	{
		for (int i = 0; i < Skills.Count; i++)
		{
			if (Skills[i].DeleteCheck())
			{
				i--;
				continue;
			}
			foreach (Skill_Extended allExtended in Skills[i].AllExtendeds)
			{
				allExtended.TurnUpdate();
			}
		}
	}

	public virtual void MyTurn()
	{
		DummyCharAlly.Dummy = true;
		foreach (BattleChar aliveChar in AliveChars)
		{
			aliveChar.ActionCount = 1;
			aliveChar.Overload = 0;
			aliveChar.ActionNum = 0;
			aliveChar.SkillUseDraw = false;
		}
		LucyAlly.ActionCount = 1;
		LucyAlly.Overload = 0;
		LucyAlly.ActionNum = 0;
		UsedDeckToDeckNum = 0;
		DiscardCount = GetDiscardCount;
		WaitCount = 1 + PlayData.PartySpeed;
		if (WaitCount >= 3)
		{
			WaitCount = 3;
		}
		if (WaitCount <= 1)
		{
			WaitCount = 1;
		}
		if (AliveChars.Find((BattleChar a) => a.Info.KeyData == GDEItemKeys.Character_LucyC) != null)
		{
			WaitCount = 1;
		}
		if (BattleSystem.instance != null && BattleSystem.instance.CastSkills != null && BattleSystem.instance.CastSkills.Count > 0)
		{
			int turnActionNum = TurnActionNum;
			foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
			{
				castSkill._CastSpeed = castSkill.CastSpeed;
				if (castSkill.skill != null && castSkill.skill.Counting >= 1 && castSkill.skill.MyButton != null)
				{
					castSkill.skill.MyButton.CountingLeft = castSkill.skill.MyButton.CountingLeft - turnActionNum;
					if (castSkill.skill.MyButton.CountingLeft < 0)
					{
						castSkill.skill.MyButton.CountingLeft = 0;
					}
				}
			}
		}
		SetAP(MAXAP, NewTurnRecover: true);
		TurnActionNum = 0;
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(G_AliveChars);
		List<BattleChar.TickInfo> list2 = new List<BattleChar.TickInfo>();
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list[num].TickDamageReturn());
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			List<Buff> list3 = new List<Buff>();
			list3.AddRange(list[num2].Buffs);
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				Buff buff = list3[num3];
				list3[num3].TurnUpdate();
				if (list3.Count == 0)
				{
					break;
				}
				if (num3 >= list3.Count)
				{
					num3--;
				}
				else if (buff != list3[num3])
				{
					num3--;
				}
			}
		}
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			list[num4].TickUpdate(list2[num4]);
		}
		foreach (BattleChar item in list)
		{
			item.BattleUpdate();
		}
		if (LucyChar.IsLucyNoC)
		{
			LucyChar.TickUpdate(LucyChar.TickDamageReturn());
			LucyChar.BattleUpdate();
			List<Buff> list4 = new List<Buff>();
			list4.AddRange(LucyChar.Buffs);
			for (int num5 = 0; num5 < list4.Count; num5++)
			{
				Buff buff2 = list4[num5];
				list4[num5].TurnUpdate();
				if (list4.Count == 0)
				{
					break;
				}
				if (num5 >= list4.Count)
				{
					num5--;
				}
				else if (buff2 != list4[num5])
				{
					num5--;
				}
			}
		}
		G_AliveCharGetFrame = 0;
		int OutNum = PlayData.GetDraw;
		BattleSystem.instance.ActWindow.gameObject.SetActive(value: true);
		if (BattleSystem.instance.TurnNum == 0)
		{
			OutNum = PlayData.GetDraw + AliveChars.Count;
			if (PlayData.TSavedata.SpRule != null)
			{
				OutNum += PlayData.TSavedata.SpRule.RuleChange.PlusFirstTurnDraw;
			}
			List<Skill> list5 = new List<Skill>();
			list5.AddRange(Skills_Deck);
			foreach (Skill item2 in list5)
			{
				foreach (Skill_Extended allExtended in item2.AllExtendeds)
				{
					allExtended.BattleStartDeck(Skills_Deck);
				}
			}
			foreach (IP_FirstDrawBefore item3 in BattleSystem.instance.IReturn<IP_FirstDrawBefore>())
			{
				item3?.FirstDrawBefore(Skills_Deck);
			}
		}
		foreach (IP_DrawNumChange item4 in BattleSystem.instance.IReturn<IP_DrawNumChange>())
		{
			item4?.DrawNumChange(OutNum, out OutNum);
		}
		Draw(OutNum);
		for (int num6 = 0; num6 < Chars.Count; num6++)
		{
			BasicSkillRefill(Chars[num6], Skills_Basic[num6]);
		}
	}

	public void BasicSkillRefill(BattleChar bchar, Skill basicskill)
	{
		if (bchar.IsDead || !(bchar is BattleAlly))
		{
			return;
		}
		if ((bchar as BattleAlly).MyBasicSkill.CoolDownNum >= 1)
		{
			(bchar as BattleAlly).MyBasicSkill.CoolDownNum--;
		}
		if ((bchar as BattleAlly).MyBasicSkill.CoolDownNum == 0 && ((!(bchar as BattleAlly).BasicSkill.Disposable && !(bchar as BattleAlly).BasicSkill.isExcept) || BattleSystem.instance.TurnNum == 0 || !(bchar as BattleAlly).MyBasicSkill.ThisSkillUse) && basicskill != null)
		{
			if ((bchar as BattleAlly).MyBasicSkill.buttonData == null || (bchar as BattleAlly).MyBasicSkill.ThisSkillUse)
			{
				(bchar as BattleAlly).MyBasicSkill.SkillInput(basicskill.CloneSkill());
			}
			if ((bchar as BattleAlly).MyBasicSkill.ThisSkillUse)
			{
				(bchar as BattleAlly).MyBasicSkill.InActive = false;
				(bchar as BattleAlly).MyBasicSkill.ThisSkillUse = false;
			}
			if ((bchar as BattleAlly).MyBasicSkill.InActive)
			{
				(bchar as BattleAlly).MyBasicSkill.InActive = false;
			}
		}
	}

	public BattleChar FindChar_HighHP()
	{
		int num = -999;
		BattleChar result = null;
		foreach (BattleChar aliveChar in AliveChars)
		{
			if (num < aliveChar.HP)
			{
				result = aliveChar;
				num = aliveChar.HP;
			}
		}
		return result;
	}

	public BattleChar FindChar_LowHP()
	{
		int num = 10000;
		BattleChar result = null;
		foreach (BattleChar aliveChar in AliveChars)
		{
			if (num > aliveChar.HP)
			{
				result = aliveChar;
				num = aliveChar.HP;
			}
		}
		return result;
	}

	public static List<T> Shuffle<T>(List<T> shuffle)
	{
		List<T> list = new List<T>();
		while (shuffle.Count > 0)
		{
			T item = shuffle.Random(BattleRandom.DeckShuffle);
			list.Add(item);
			shuffle.Remove(item);
		}
		return list;
	}

	public virtual void NewTurn()
	{
		TurnUseWaitNum = 0;
		BattleSystem.instance.ActWindow.Init(this);
		BattleSystem.instance.ScriptOut._OneWaitOut = false;
	}

	public void Draw()
	{
		Draw(1);
	}

	public void Draw(int Num)
	{
		BattleSystem.DelayInput(_Draw(Num));
	}

	public void Draw(DrawInput input)
	{
		BattleSystem.DelayInput(_Draw(1, input));
	}

	public void Draw(int num, DrawInput input)
	{
		BattleSystem.DelayInput(_Draw(num, input));
	}

	public void Draw(Skill skill, DrawInput input = null)
	{
		BattleSystem.DelayInput(_Draw(skill, input));
	}

	public void ForceDraw(Skill skill, List<DrawInput> input)
	{
		BattleSystem.instance.StartCoroutine(_ForceDrawList(skill, input));
	}

	public void ForceDrawF(Skill skill, List<DrawInput> input)
	{
		BattleSystem.instance.StartCoroutine(_ForceDrawList(skill, input, Force: true));
	}

	public void ForceDraw(Skill skill, DrawInput input = null)
	{
		List<DrawInput> list = new List<DrawInput>();
		list.Add(input);
		ForceDrawF(skill, list);
	}

	public void ForceDrawF(Skill skill, DrawInput input = null)
	{
		List<DrawInput> list = new List<DrawInput>();
		list.Add(input);
		ForceDraw(skill, list);
	}

	public void ForceDraw(CharInfoSkillData skill, DrawInput input = null)
	{
		List<DrawInput> list = new List<DrawInput>();
		list.Add(input);
		BattleSystem.instance.StartCoroutine(_ForceDrawList(skill, list));
	}

	public void ForceDrawF(CharInfoSkillData skill, DrawInput input = null)
	{
		List<DrawInput> list = new List<DrawInput>();
		list.Add(input);
		BattleSystem.instance.StartCoroutine(_ForceDrawList(skill, list, Force: true));
	}

	public IEnumerator _ForceDraw(Skill skill, DrawInput input = null)
	{
		List<DrawInput> list = new List<DrawInput>();
		list.Add(input);
		yield return BattleSystem.instance.StartCoroutine(_ForceDrawList(skill, list));
	}

	public IEnumerator _ForceDrawList(CharInfoSkillData skill, List<DrawInput> input = null, bool Force = false)
	{
		if (!Force && CantDraw)
		{
			foreach (IP_CantDrawAfter item in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item.AfterCantDraw(EmptyDraw: false));
				}
			}
			yield break;
		}
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		bool flag = false;
		for (int i = 0; i < Skills_Deck.Count; i++)
		{
			if (!(Skills_Deck[i].CharinfoSkilldata == skill))
			{
				continue;
			}
			Skill Temps = Skills_Deck[i];
			yield return _Add(Temps, NotDraw: false);
			Skills_Deck.Remove(Temps);
			DeckDrawAni();
			if (input != null)
			{
				foreach (DrawInput item2 in input)
				{
					item2?.Invoke(Temps);
				}
			}
			flag = true;
		}
		if (!flag)
		{
			for (int i = 0; i < Skills_UsedDeck.Count; i++)
			{
				if (!(Skills_UsedDeck[i].CharinfoSkilldata == skill))
				{
					continue;
				}
				Skill Temps = Skills_UsedDeck[i];
				yield return _Add(Temps, NotDraw: false);
				Skills_UsedDeck.Remove(Temps);
				if (input == null)
				{
					continue;
				}
				foreach (DrawInput item3 in input)
				{
					item3?.Invoke(Temps);
				}
			}
		}
		if (Skills_Deck.Count == 0 && Skills_UsedDeck.Count != 0)
		{
			yield return BattleSystem.instance.StartCoroutine(UsedDeckToDeck());
		}
		yield return new WaitForSecondsRealtime(0.05f);
	}

	public IEnumerator _ForceDrawList(Skill skill, List<DrawInput> input = null, bool Force = false)
	{
		if (!Force && CantDraw)
		{
			foreach (IP_CantDrawAfter item in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item.AfterCantDraw(EmptyDraw: false));
				}
			}
			yield break;
		}
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		bool flag = false;
		int i = 0;
		while (true)
		{
			if (i < Skills_Deck.Count)
			{
				if (Skills_Deck[i] == skill)
				{
					Skills_Deck.Remove(skill);
					if (Skills.Any((Skill j) => j.CharinfoSkilldata == skill.CharinfoSkilldata))
					{
						break;
					}
					yield return _Add(skill, NotDraw: false);
					DeckDrawAni();
					if (input != null)
					{
						foreach (DrawInput item2 in input)
						{
							item2?.Invoke(skill);
						}
					}
					flag = true;
				}
				i++;
				continue;
			}
			if (!flag)
			{
				for (i = 0; i < Skills_UsedDeck.Count; i++)
				{
					if (Skills_UsedDeck[i] != skill)
					{
						continue;
					}
					yield return _Add(skill, NotDraw: false);
					Skills_UsedDeck.Remove(skill);
					if (input == null)
					{
						continue;
					}
					foreach (DrawInput item3 in input)
					{
						item3?.Invoke(skill);
					}
				}
			}
			if (Skills_Deck.Count == 0 && Skills_UsedDeck.Count != 0)
			{
				yield return BattleSystem.instance.StartCoroutine(UsedDeckToDeck());
			}
			yield return new WaitForSecondsRealtime(0.05f);
			break;
		}
	}

	public void CheckFullHand()
	{
		while (Skills.Count > 10)
		{
			Skills[0].MyButton.HandFullWaste();
			try
			{
				foreach (IP_HandFullWaste_Message item in BattleSystem.instance.IReturn<IP_HandFullWaste_Message>())
				{
					if (item != null)
					{
						BattleSystem.DelayInput(item.HandFullWasteAfter(Skills[0]));
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("An error occur on hand HandFullWaste: " + ex);
			}
		}
		for (int i = 0; i < Skills.Count; i++)
		{
			if (Skills[i].Master.IsDead)
			{
				Skills[i].isExcept = true;
				Skills[i].Delete(ClickWaste: true);
				i--;
			}
		}
	}

	public IEnumerator _Draw(Skill skill, DrawInput input = null)
	{
		if (CantDraw)
		{
			foreach (IP_CantDrawAfter item2 in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item2 != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item2.AfterCantDraw(EmptyDraw: false));
				}
			}
			yield break;
		}
		for (int i = 0; i < Skills_Deck.Count; i++)
		{
			if (Skills_Deck[i] == skill)
			{
				Skill item = Skills_Deck[i];
				Skills_Deck.RemoveAt(i);
				Skills_Deck.Insert(0, item);
				break;
			}
		}
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		yield return BattleSystem.instance.StartCoroutine(_DrawAction(input));
		yield return new WaitForSecondsRealtime(0.05f);
	}

	public IEnumerator _Draw(int Num = 1, DrawInput input = null)
	{
		if (CantDraw)
		{
			foreach (IP_CantDrawAfter item in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item.AfterCantDraw(EmptyDraw: false));
				}
			}
		}
		else
		{
			for (int i = 0; i < Num; i++)
			{
				yield return BattleSystem.instance.StartCoroutine(DrawCheck());
				yield return BattleSystem.instance.StartCoroutine(_DrawAction(input));
				yield return new WaitForSecondsRealtime(0.05f);
			}
		}
	}

	public void CharacterDraw(BattleChar Char, DrawInput input = null)
	{
		BattleSystem.DelayInputAfter(_CharacterDraw(Char, input));
	}

	public IEnumerator _CharacterDraw(BattleChar Char, DrawInput input = null)
	{
		if (CantDraw)
		{
			foreach (IP_CantDrawAfter item in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item.AfterCantDraw(EmptyDraw: false));
				}
			}
			yield break;
		}
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		Skill skill = Skills_Deck.Find((Skill skill2) => skill2.Master == Char);
		if (skill == null)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._DrawAction(input));
		}
		else
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._ForceDraw(skill, input));
		}
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		yield return new WaitForSecondsRealtime(0.1f);
	}

	public IEnumerator DrawCheck()
	{
		bool flag = false;
		foreach (BattleChar i in AliveChars)
		{
			if (Skills_UsedDeck.Find((Skill skill) => skill.Master == i) != null)
			{
				flag = true;
			}
		}
		if (!flag && Skills_UsedDeck.Find((Skill skill) => skill.Master.IsLucyNoC) != null)
		{
			flag = true;
		}
		if (Skills_Deck.Count == 0 && Skills_UsedDeck.Count != 0 && flag)
		{
			yield return BattleSystem.instance.StartCoroutine(UsedDeckToDeck());
		}
		yield return null;
	}

	private IEnumerator _DrawAction(DrawInput input = null)
	{
		yield return BattleSystem.instance.StartCoroutine(DrawCheck());
		if (Skills_Deck.Count != 0)
		{
			Skill skill = Skills_Deck[0];
			Skill Temp2 = skill.CloneSkill();
			Temp2.CharinfoSkilldata.CopyData(skill);
			foreach (Skill_Extended i in skill.AllExtendeds)
			{
				if (i.BattleExtended)
				{
					if (i.Data != null && i.Data.Drop)
					{
						Temp2.ExtendedAdd_Battle(i);
					}
					else if (i.CanMultyStack)
					{
						Temp2.ExtendedAdd_Battle(i);
					}
					else if (Temp2.AllExtendeds.Find((Skill_Extended a) => a.Name == i.Name) == null)
					{
						Temp2.ExtendedAdd_Battle(i);
					}
				}
			}
			LastDraw = Temp2;
			Skills_Deck.Remove(skill);
			yield return BattleSystem.instance.StartCoroutine(_Add(Temp2, NotDraw: false));
			DeckDrawAni();
			input?.Invoke(Temp2);
		}
		else
		{
			foreach (IP_CantDrawAfter item in BattleSystem.instance.IReturn<IP_CantDrawAfter>())
			{
				if (item != null)
				{
					yield return BattleSystem.instance.StartCoroutine(item.AfterCantDraw(EmptyDraw: true));
				}
			}
		}
		if (Skills_Deck.Count == 0 && Skills_UsedDeck.Count != 0)
		{
			yield return BattleSystem.instance.StartCoroutine(UsedDeckToDeck());
		}
	}

	public void DeckDrawAni()
	{
		UnityEngine.Object.Instantiate(BattleSystem.instance.CardView, BattleSystem.instance.Deck).GetComponent<CardAniView>().Draw();
	}

	public void DeckInputAni(Skill sk)
	{
		UnityEngine.Object.Instantiate(BattleSystem.instance.CardView, BattleSystem.instance.Deck).GetComponent<CardAniView>().Input();
		BattleSystem.instance.ActWindow.Skillwin.DeckShuffle(sk);
	}

	public void Add(Skill skill, bool NotDraw, int Position = -1)
	{
		BattleSystem.DelayInput(_Add(skill, NotDraw, Position));
	}

	public void Add(Skill skill, bool NotDraw)
	{
		BattleSystem.DelayInput(_Add(skill, NotDraw));
	}

	public IEnumerator _Add(Skill Skill, bool NotDraw, int Position = -1)
	{
		if (Position == -1)
		{
			Skills.Add(Skill);
		}
		else
		{
			Skills.Insert(Position, Skill);
		}
		BattleSystem.instance.ActWindow.Draw(this, !NotDraw);
		if (!NotDraw)
		{
			G_allextendedTemp.Clear();
			G_allextendedTemp.AddRange(Skill.AllExtendeds);
			for (int i = 0; i < G_allextendedTemp.Count; i++)
			{
				if (G_allextendedTemp[i] != null)
				{
					yield return BattleSystem.instance.StartCoroutine(G_allextendedTemp[i].DrawAction());
				}
			}
		}
		foreach (IP_Draw item in BattleSystem.instance.IReturn<IP_Draw>())
		{
			if (item != null)
			{
				yield return BattleSystem.instance.StartCoroutine(item.Draw(Skill, NotDraw));
			}
		}
		foreach (Skill_Extended allExtended in Skill.AllExtendeds)
		{
			allExtended.HandInit();
		}
		yield return DrawCheck();
		yield return null;
	}

	public IEnumerator UsedDeckToDeck()
	{
		bool isBlock = false;
		foreach (IP_BlockShuffleDeck item in BattleSystem.instance.IReturn<IP_BlockShuffleDeck>())
		{
			item?.BlockShuffle(ref isBlock);
		}
		if (isBlock)
		{
			yield break;
		}
		yield return new WaitForSeconds(0.15f);
		BattleSystem.instance.GetComponent<EventSounds>().ReceiveEvent("CodePlay", Vector3.zero);
		int i;
		for (i = 0; i < Skills_UsedDeck.Count; i++)
		{
			yield return BattleSystem.instance.StartCoroutine(_UsedDeckToDeck(Skills_UsedDeck[i]));
			i--;
		}
		UsedDeckToDeckNum++;
		foreach (IP_UsedDeckToDeck item2 in BattleSystem.instance.IReturn<IP_UsedDeckToDeck>())
		{
			if (item2 != null)
			{
				yield return BattleSystem.instance.StartCoroutine(item2.UsedDeckToDeck());
			}
		}
		Skills_Deck = Shuffle(Skills_Deck);
		yield return new WaitForSeconds(0.3f);
	}

	public IEnumerator _UsedDeckToDeck(Skill ToSkill)
	{
		Skills_Deck.Add(ToSkill);
		Skills_UsedDeck.Remove(ToSkill);
		DeckInputAni(ToSkill);
		yield return new WaitForSeconds(0.04f);
	}

	public void Update()
	{
		SkillParticle.BarrierCheck();
		CheckFullHand();
		foreach (Skill skill in Skills)
		{
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				allExtended.TickUpdate();
			}
		}
		for (int i = 0; i < LucyChar.Buffs.Count; i++)
		{
			LucyChar.Buffs[i].FixedUpdate();
		}
		for (int j = 0; j < LucyChar.Buffs.Count; j++)
		{
			if (LucyChar.Buffs[j].AfterCheck())
			{
				j--;
			}
		}
		if (LucyChar != null)
		{
			(LucyChar as BattleAlly).BuffUIUpdate();
		}
	}

	public virtual void OneUpdate()
	{
		foreach (BattleChar aliveChar in AliveChars)
		{
			if (aliveChar.ActionCount >= 1)
			{
				aliveChar.GetComponent<Animator>().SetBool("TurnOn", value: true);
			}
			else
			{
				aliveChar.GetComponent<Animator>().SetBool("TurnOn", value: false);
			}
		}
	}

	public static IEnumerator SkillShow(Skill skill)
	{
		GameObject Temptooltip = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill, skill.Master as BattleAlly, 0, 1, tooltipdestroy: true, ViewSkill: true);
		Temptooltip.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.WaitForSecondSkip(1.5f));
		UnityEngine.Object.Destroy(Temptooltip);
	}

	public static void SkillRandomUse(BattleChar BChar, Skill skill, bool Debuff = false, bool Quick = false, bool UseButton = true)
	{
		skill.FreeUse = true;
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (!allExtended.Terms())
			{
				BattleSystem.DelayInput(SkillShow(skill));
				skill.FreeUse = false;
				return;
			}
		}
		skill.FreeUse = false;
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
		{
			List<Skill> list = BattleSystem.instance.SkillTargetReturn_GetallList(skill);
			if (list.Count != 0)
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, null, UseButton, Debuff, Quick, list.Random(skill.Master.GetRandomClass().Target)));
			}
			return;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
		{
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, null, UseButton, Debuff, Quick, skill));
			return;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_choiceskill)
		{
			if (skill.ChoiceSkillListCheck.Count != 0)
			{
				BattleSystem.DelayInput(RandomSkillUseChoiceSkill(BChar, skill.ChoiceSkillList.Random(skill.Master.GetRandomClass().Target)));
			}
			return;
		}
		int num = 0;
		RandomClass randomClass = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
		do
		{
			num++;
			BattleChar target = BattleSystem.instance.GetGlobalChar().Random(randomClass);
			if (BattleSystem.IsSelect(target, skill))
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, target, UseButton, Debuff, Quick));
				break;
			}
		}
		while (num < 100);
	}

	public static IEnumerator RandomSkillUseChoiceSkill(BattleChar BChar, Skill skill)
	{
		yield return new WaitForFixedUpdate();
		SkillRandomUse(BChar, skill, Debuff: false, Quick: false, UseButton: false);
	}
}
