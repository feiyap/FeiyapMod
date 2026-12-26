using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using ChronoArkMod;
using Curse;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class Character
{
	public Stat OriginStat = new Stat();

	public List<ItemBase> Equip = new List<ItemBase>(2);

	[XmlIgnore]
	private int getstat_BeforeFrameCount;

	[XmlIgnore]
	public Stat G_get_stat = new Stat();

	[XmlIgnore]
	public int BeforeMaxHP;

	[XmlIgnore]
	public string EnemyFace;

	private Stat PlusstatChaing = new Stat();

	private Stat OriginalstatChaing = new Stat();

	private PerStat PlusPerStatChaing;

	[XmlIgnore]
	public List<CharInfoSkillData> SkillDatas = new List<CharInfoSkillData>();

	[XmlIgnore]
	private List<EquipCurse> G_Curse = new List<EquipCurse>();

	[XmlIgnore]
	public CharInfoSkillData BasicSkill;

	public string KeyData;

	[XmlIgnore]
	private GDECharacterData _Data;

	public int Hp;

	[XmlIgnore]
	public bool Ally;

	public Passive_Char _Passive;

	public bool Incapacitated;

	public string Name;

	public int InputSoul;

	public int _LV;

	public bool IsLucy;

	[XmlIgnore]
	public List<int> PlusActCount = new List<int>();

	public static readonly int MAXLV = 6;

	[XmlIgnore]
	private int[] SoulStoneNum = new int[11]
	{
		2, 2, 2, 4, 5, 6, 10, 100, 100, 100,
		100
	};

	public string PassiveName;

	public string PassiveDes;

	[XmlIgnore]
	public string EnemyCate;

	[XmlIgnore]
	private BattleChar _GetBattleChar;

	[XmlIgnore]
	public List<Buff> Buffs_Field = new List<Buff>();

	public SaveCharData SavePassing;

	[XmlIgnore]
	public Stat get_stat
	{
		get
		{
			if (G_get_stat == null || G_get_stat.maxhp == 0 || getstat_BeforeFrameCount + 180 <= Time.frameCount)
			{
				GetStatUpdate();
			}
			return G_get_stat;
		}
	}

	[XmlIgnore]
	public List<EquipCurse> Curses
	{
		get
		{
			G_Curse.Clear();
			foreach (ItemBase item in Equip)
			{
				if (item != null)
				{
					G_Curse.Add((item as Item_Equip).Curse);
				}
			}
			return G_Curse;
		}
	}

	[XmlIgnore]
	public GDECharacterData GetData => _Data;

	[XmlIgnore]
	public Passive_Char Passive
	{
		get
		{
			for (int i = 0; i < Equip.Count; i++)
			{
				if (Equip[i] != null && (Equip[i] as Item_Equip).Curse is Curse_oblivion)
				{
					return null;
				}
			}
			if (GetData != null && GetData.PassiveUnlockLV1)
			{
				return _Passive;
			}
			if (LV >= 2)
			{
				return _Passive;
			}
			return null;
		}
	}

	public int LV
	{
		get
		{
			return _LV;
		}
		set
		{
			_LV = value;
		}
	}

	[XmlIgnore]
	public int UpgradeStoneNum
	{
		get
		{
			float num = 0f;
			if (LV < SoulStoneNum.Length)
			{
				num += (float)SoulStoneNum[LV];
			}
			return (int)num;
		}
	}

	public BattleChar GetBattleChar
	{
		get
		{
			if (Ally)
			{
				if (BattleSystem.instance != null && IsLucy)
				{
					return BattleSystem.instance.AllyTeam.LucyChar;
				}
				if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Chars.Count != 0)
				{
					if (_GetBattleChar == null || _GetBattleChar.NullCheck)
					{
						if (BattleSystem.instance.AllyTeam.LucyAlly != null && BattleSystem.instance.AllyTeam.LucyAlly.Info == this)
						{
							_GetBattleChar = BattleSystem.instance.AllyTeam.LucyAlly;
							return BattleSystem.instance.AllyTeam.LucyAlly;
						}
						foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
						{
							if (@char.Info == this)
							{
								_GetBattleChar = @char;
								return @char;
							}
						}
					}
					return _GetBattleChar;
				}
				if (IsLucy)
				{
					return PlayData.BattleLucy;
				}
				foreach (BattleAlly battleally in PlayData.Battleallys)
				{
					if (battleally.Info == this)
					{
						return battleally;
					}
				}
			}
			else if (BattleSystem.instance != null)
			{
				if (_GetBattleChar == null)
				{
					foreach (BattleChar char2 in BattleSystem.instance.EnemyTeam.Chars)
					{
						if (char2.Info == this)
						{
							_GetBattleChar = char2;
							return char2;
						}
					}
				}
				return _GetBattleChar;
			}
			return null;
		}
	}

	public AllyWindow GetAllyWindow
	{
		get
		{
			AllyWindow[] componentsInChildren = FieldSystem.instance.FieldAllyAlign.GetComponentsInChildren<AllyWindow>();
			foreach (AllyWindow allyWindow in componentsInChildren)
			{
				if (allyWindow.Info == this)
				{
					return allyWindow;
				}
			}
			return null;
		}
	}

	public int LevelStat(Vector2 MinMax, int LV)
	{
		int num = (int)MinMax.y - (int)MinMax.x;
		if (LV >= 8)
		{
			LV = 8;
		}
		return (int)Misc.PerToNum(num, Misc.NumToPer(8f, LV));
	}

	public Stat AllyLevelPlusStat(int PlusLv = 0)
	{
		Stat stat = new Stat();
		if (_Data == null)
		{
			return stat;
		}
		int lV = LV - 1 + PlusLv;
		stat.maxhp = LevelStat(_Data.MAXHP, lV);
		stat.atk = LevelStat(_Data.ATK, lV);
		stat.cri = LevelStat(_Data.CRI, lV);
		stat.dod = LevelStat(_Data.DODGE, lV);
		stat.def = LevelStat(_Data.DEF, lV);
		stat.reg = LevelStat(_Data.REG, lV);
		stat.hit = LevelStat(_Data.HIT, lV);
		stat.RES_CC = LevelStat(_Data.RES_CC, lV);
		stat.RES_DEBUFF = LevelStat(_Data.RES_DEBUFF, lV);
		stat.RES_DOT = LevelStat(_Data.RES_DOT, lV);
		stat.HIT_CC = LevelStat(_Data.HIT_CC, lV);
		stat.HIT_DEBUFF = LevelStat(_Data.HIT_DEBUFF, lV);
		stat.HIT_DOT = LevelStat(_Data.HIT_DOT, lV);
		return stat;
	}

	public void ForceGetStat()
	{
		getstat_BeforeFrameCount = 0;
	}

	public bool IsGetStatActive()
	{
		if (getstat_BeforeFrameCount + 180 <= Time.frameCount)
		{
			return true;
		}
		return false;
	}

	public void GetStatUpdate()
	{
		G_get_stat = (Stat)OriginStat.Clone(OriginalstatChaing);
		Stat stat = PlusstatChaing;
		stat.Init();
		PlusPerStatChaing.Init();
		if (Ally)
		{
			G_get_stat.AddInPlace(AllyLevelPlusStat());
			stat.AddInPlace(PlayData.TSavedata.PartyPlusStat);
			if (PlayData.TSavedata.SpRule != null)
			{
				stat.AddInPlace(PlayData.TSavedata.SpRule.PlusStat);
			}
			foreach (Item_Passive item in PlayData.Passive)
			{
				if (item != null)
				{
					stat.AddInPlace(item.ItemScript.PlusStat);
					PlusPerStatChaing += item.ItemScript.PlusPerStat;
					stat.PlusDiscard = 0;
					stat.PlusDraw = 0;
					stat.MPR = 0;
					stat.spd = 0;
				}
			}
			if (PlayData.TSavedata.HopeModeLevel == 1)
			{
				PlusPerStatChaing.MaxHP += 50;
				stat.hit += 10f;
			}
			else if (PlayData.TSavedata.HopeModeLevel == 2)
			{
				PlusPerStatChaing.MaxHP += 66;
				PlusPerStatChaing.Damage += 25;
				PlusPerStatChaing.Heal += 25;
				stat.hit += 10f;
			}
			else if (PlayData.TSavedata.HopeModeLevel == 3)
			{
				PlusPerStatChaing.MaxHP += 100;
				PlusPerStatChaing.Damage += 33;
				PlusPerStatChaing.Heal += 33;
				stat.hit += 10f;
			}
			for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
			{
				if (PlayData.TSavedata.Party[i] == null || PlayData.TSavedata.Party[i].Equip == null)
				{
					continue;
				}
				for (int j = 0; j < PlayData.TSavedata.Party[i].Equip.Count; j++)
				{
					if (GetData != null && PlayData.TSavedata.Party[i].Equip[j] != null)
					{
						(PlayData.TSavedata.Party[i].Equip[j] as Item_Equip).ItemScript.EquipPlusStat_Team(this, ref stat, ref PlusPerStatChaing);
					}
				}
			}
			if (Passive != null)
			{
				if (Passive.PlusStat != null)
				{
					stat.AddInPlace(Passive.PlusStat);
				}
				PlusPerStatChaing += Passive.PlusPerStat;
			}
			for (int k = 0; k < Equip.Count; k++)
			{
				if (Equip[k] != null && Equip[k] is Item_Equip)
				{
					Item_Equip item_Equip = Equip[k] as Item_Equip;
					if (item_Equip.ItemScript.MyChar == null)
					{
						item_Equip.ItemScript.MyChar = this;
						item_Equip.Curse.MyChar = this;
						item_Equip.Curse.Init();
					}
					item_Equip.ItemScript.MyChar = this;
					if (!item_Equip.InitFlag)
					{
						item_Equip.ItemScript.Init();
						item_Equip.InitFlag = true;
					}
					stat.AddInPlace(item_Equip.ItemScript.PlusStat);
					stat.AddInPlace(item_Equip.Enchant.EnchantData.PlusStat);
					stat.AddInPlace(item_Equip.Curse.PlusStat);
					PlusPerStatChaing += item_Equip.ItemScript.PlusPerStat;
					PlusPerStatChaing += item_Equip.Enchant.EnchantData.PlusPerStat;
					PlusPerStatChaing += item_Equip.Curse.PlusPerStat;
					item_Equip._Isidentify = true;
					if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SixSixSix) != null && item_Equip.IsCurse)
					{
						stat.atk += 2f;
						stat.reg += 2f;
						stat.DeadImmune += 25;
					}
				}
			}
			if (Hp <= 0)
			{
				stat.AggroPer += 20;
			}
		}
		if (BattleSystem.instance != null)
		{
			BattleChar getBattleChar = GetBattleChar;
			if (getBattleChar != null && !getBattleChar.NullCheck)
			{
				foreach (Buff buff in getBattleChar.Buffs)
				{
					stat.AddInPlace(buff.PlusStat);
					stat.AddInPlace(buff.ExtraPlusStat);
					PlusPerStatChaing += buff.PlusPerStat;
					PlusPerStatChaing += buff.ExtraPlusPerStat;
				}
				if (!Ally && getBattleChar.BattleInfo.FogTurn <= getBattleChar.BattleInfo.TurnNum)
				{
					bool flag = false;
					foreach (ItemBase item2 in PlayData.TSavedata.Passive_Itembase)
					{
						if (item2 != null && item2.itemkey == GDEItemKeys.Item_Passive_ShineStone)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						stat.spd = getBattleChar.BattleInfo.TurnNum - getBattleChar.BattleInfo.FogTurn + 1;
					}
				}
			}
		}
		else
		{
			foreach (Buff item3 in Buffs_Field)
			{
				stat.AddInPlace(item3.PlusStat);
				PlusPerStatChaing += item3.PlusPerStat;
			}
		}
		stat.atk += Misc.PerToNum(G_get_stat.atk, PlusPerStatChaing.Damage);
		stat.reg += Misc.PerToNum(G_get_stat.reg, PlusPerStatChaing.Heal);
		stat.maxhp += (int)Misc.PerToNum(G_get_stat.maxhp, PlusPerStatChaing.MaxHP);
		G_get_stat.AddInPlace(stat);
		G_get_stat = StatC(G_get_stat);
		if (BeforeMaxHP != 0 && BeforeMaxHP != G_get_stat.maxhp)
		{
			if (Hp >= 1)
			{
				int num = (int)Math.Round(Misc.PerToNum(Hp, Misc.NumToPer(BeforeMaxHP, G_get_stat.maxhp)));
				Hp = ((num <= 1) ? 1 : num);
			}
			if (BattleSystem.instance != null && GetBattleChar != null)
			{
				int num2 = (int)Misc.PerToNum(GetBattleChar.Recovery, Misc.NumToPer(BeforeMaxHP, G_get_stat.maxhp));
				if (GetBattleChar.Recovery >= 1)
				{
					GetBattleChar.Recovery = ((num2 <= 1) ? 1 : num2);
				}
				else
				{
					GetBattleChar.Recovery = num2;
				}
			}
		}
		BeforeMaxHP = G_get_stat.maxhp;
		getstat_BeforeFrameCount = Time.frameCount;
	}

	public static Stat StatC(Stat inputstat)
	{
		if (inputstat.atk <= 0f)
		{
			inputstat.atk = 0f;
		}
		if (inputstat.def >= 80f)
		{
			inputstat.def = 80f;
		}
		if (inputstat.PerfectShield)
		{
			inputstat.def = 100f;
		}
		if (inputstat.dod >= 80f)
		{
			inputstat.dod = 80f;
		}
		if (inputstat.PerfectDodge)
		{
			inputstat.dod = 500f;
		}
		if (inputstat.Penetration <= 0f)
		{
			inputstat.Penetration = 0f;
		}
		if (inputstat.AggroPer <= -100)
		{
			inputstat.AggroPer = -100;
		}
		if (inputstat.AggroPer >= 100)
		{
			inputstat.AggroPer = 100;
		}
		if (inputstat.maxhp <= 0)
		{
			inputstat.maxhp = 0;
		}
		if (inputstat.reg <= 0f)
		{
			inputstat.reg = 0f;
		}
		if (inputstat.DeadImmune <= 0)
		{
			inputstat.DeadImmune = 0;
		}
		if (inputstat.DeadImmune >= 80)
		{
			inputstat.DeadImmune = 80;
		}
		return inputstat;
	}

	public void BattleInit()
	{
		_GetBattleChar = null;
	}

	public void LucyInit()
	{
		OriginStat.hit = 300f;
		IsLucy = true;
		Ally = true;
	}

	public void SavePassing_Save()
	{
		SavePassing = default(SaveCharData);
		SavePassing.SkillDatas = new List<Data_Skill>();
		if (BasicSkill != null)
		{
			if (BasicSkill.SkillInfo != null)
			{
				if (BasicSkill.SkillInfo.KeyID == "")
				{
					SavePassing.BasicSkillData.SkillKey = BasicSkill.SkillInfo.Key;
				}
				else
				{
					SavePassing.BasicSkillData.SkillKey = BasicSkill.SkillInfo.KeyID;
				}
			}
			if (BasicSkill.SKillExtended != null)
			{
				SavePassing.BasicSkillData.ExtendedKey = BasicSkill.SKillExtended.Data.Key;
			}
			if (BasicSkill.Seed != 0)
			{
				SavePassing.BasicSkillData.Seed = BasicSkill.Seed;
			}
		}
		foreach (CharInfoSkillData skillData in SkillDatas)
		{
			string text = "";
			text = ((!(skillData.SkillInfo.KeyID == "")) ? skillData.SkillInfo.KeyID : skillData.SkillInfo.Key);
			string extendedKey = "";
			if (skillData.SKillExtended != null)
			{
				extendedKey = skillData.SKillExtended.Data.Key;
			}
			Data_Skill item = new Data_Skill
			{
				ExtendedKey = extendedKey,
				SkillKey = text,
				Seed = skillData.Seed
			};
			SavePassing.SkillDatas.Add(item);
		}
		SavePassing.Buffs = new List<Data_Buff>();
		foreach (Buff item2 in Buffs_Field)
		{
			SavePassing.Buffs.Add(Data_Buff.Save(item2));
		}
	}

	public void SavePassing_Load(Character LoadChar)
	{
		SkillDatas.Clear();
		foreach (Data_Skill skillData in LoadChar.SavePassing.SkillDatas)
		{
			CharInfoSkillData item = new CharInfoSkillData(skillData);
			SkillDatas.Add(item);
		}
		BasicSkill = new CharInfoSkillData(LoadChar.SavePassing.BasicSkillData);
		_LV = LoadChar._LV;
		OriginStat = LoadChar.OriginStat;
		Hp = LoadChar.Hp;
		_Passive = LoadChar._Passive;
		_Passive.MyChar = this;
		Incapacitated = LoadChar.Incapacitated;
		for (int i = 0; i < LoadChar.Equip.Count; i++)
		{
			if (Equip.Count <= i)
			{
				Equip.Add(null);
			}
			if (LoadChar.Equip[i] != null)
			{
				Equip[i] = TempSaveData.EquipLoad(LoadChar.Equip[i] as Item_Equip);
			}
		}
	}

	public void Buff_FieldAdd(string buffkey)
	{
		GetBattleChar.BuffAdd(buffkey, GetBattleChar, hide: false, 0, debuffnonuser: true);
	}

	public void Set_Default()
	{
		OriginStat.HEALTaken = 100f;
		OriginStat.PlusCriDmg = 0f;
		OriginStat.PlusCriHeal = 0f;
		OriginStat.CRIGetDMG = 0;
	}

	public static List<GDESkillData> DataToSkill(List<CharInfoSkillData> ListData)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (CharInfoSkillData ListDatum in ListData)
		{
			list.Add(ListDatum.SkillInfo);
		}
		return list;
	}

	public static List<CharInfoSkillData> SkillToData(List<GDESkillData> Listdata)
	{
		List<CharInfoSkillData> list = new List<CharInfoSkillData>();
		foreach (GDESkillData Listdatum in Listdata)
		{
			CharInfoSkillData item = new CharInfoSkillData(Listdatum);
			list.Add(item);
		}
		return list;
	}

	public static CharInfoSkillData SkillToData(GDESkillData Maindata)
	{
		return new CharInfoSkillData(Maindata);
	}

	public void Set_EnemyData(GDEEnemyData Data)
	{
		Set_Default();
		OriginStat.atk = Data.atk;
		OriginStat.cri = Data.cri;
		OriginStat.def = Data.def;
		OriginStat.dod = Data.dodge;
		OriginStat.hit = Data.hit;
		OriginStat.maxhp = Data.maxhp;
		OriginStat.reg = Data.reg;
		OriginStat.spd = Data.spd;
		OriginStat.RES_CC = Data.RES_CC;
		OriginStat.RES_DEBUFF = Data.RES_DEBUFF;
		OriginStat.RES_DOT = Data.RES_DOT;
		PlusActCount.AddRange(Data.PlusActCount);
		SkillDatas.AddRange(SkillToData(Data.Skills));
		if (Data.EnemyCate != null)
		{
			EnemyCate = Data.EnemyCate.Key;
		}
		Name = Data.name;
		KeyData = Data.Key;
		EnemyFace = Data.Face_Path;
		if (Data.Key.Contains("Boss"))
		{
			if (PlayData.TSavedata.StageNum <= 1)
			{
				OriginStat.atk += (int)(Misc.PerToNum(OriginStat.atk, 20f) * (float)PlayData.TSavedata.StageNum);
				OriginStat.maxhp += (int)(Misc.PerToNum(OriginStat.maxhp, 50f) * (float)PlayData.TSavedata.StageNum);
			}
		}
		else
		{
			OriginStat.cri += 1f * (float)PlayData.TSavedata.StageNum;
			OriginStat.hit += 1f * (float)PlayData.TSavedata.StageNum;
			OriginStat.dod += 1f * (float)PlayData.TSavedata.StageNum;
			if (PlayData.TSavedata.StageNum == 0)
			{
				OriginStat.maxhp -= (int)Misc.PerToNum(OriginStat.maxhp, 33f);
			}
			if (PlayData.TSavedata.StageNum == 1)
			{
				OriginStat.spd++;
			}
			if (PlayData.TSavedata.StageNum == 5)
			{
				OriginStat.spd++;
			}
		}
		if (SaveManager.NowData.GameOptions.Difficulty == 1)
		{
			OriginStat.atk -= (int)Misc.PerToNum(OriginStat.atk, 32f);
			OriginStat.maxhp -= (int)Misc.PerToNum(OriginStat.maxhp, 32f);
		}
		if (SaveManager.NowData.GameOptions.Difficulty == 0)
		{
			OriginStat.atk -= (int)Misc.PerToNum(OriginStat.atk, 12f);
			OriginStat.maxhp -= (int)Misc.PerToNum(OriginStat.maxhp, 12f);
		}
		if (PlayData.TSavedata.bMist != null)
		{
			OriginStat += PlayData.TSavedata.bMist.RuleChange.EnemyStat;
			PerStat enemyPerStat = PlayData.TSavedata.bMist.RuleChange.EnemyPerStat;
			OriginStat.atk += Misc.PerToNum(OriginStat.atk, enemyPerStat.Damage);
			OriginStat.reg += Misc.PerToNum(OriginStat.reg, enemyPerStat.Heal);
			OriginStat.maxhp += (int)Misc.PerToNum(OriginStat.maxhp, enemyPerStat.MaxHP);
		}
		Hp = OriginStat.maxhp;
	}

	public void Set_AllyData(GDECharacterData Data)
	{
		Set_Default();
		OriginStat.atk = Data.ATK.x;
		OriginStat.cri = Data.CRI.x;
		OriginStat.def = Data.DEF.x;
		OriginStat.dod = Data.DODGE.x;
		OriginStat.hit = Data.HIT.x;
		OriginStat.maxhp = (int)Data.MAXHP.x;
		OriginStat.reg = Data.REG.x;
		OriginStat.RES_CC = Data.RES_CC.x;
		OriginStat.RES_DEBUFF = Data.RES_DEBUFF.x;
		OriginStat.RES_DOT = Data.RES_DOT.x;
		OriginStat.HIT_CC = Data.HIT_CC.x;
		OriginStat.HIT_DEBUFF = Data.HIT_DEBUFF.x;
		OriginStat.HIT_DOT = Data.HIT_DOT.x;
		if (Data.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			BasicSkill = new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0);
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
		}
		else if (Data.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			BasicSkill = new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1);
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
		}
		else if (Data.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			BasicSkill = new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0);
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
			SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_2));
		}
		if (!Misc.NullCheck(Data.FixedBasicSkill))
		{
			BasicSkill = new CharInfoSkillData(Data.FixedBasicSkill);
		}
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			OriginStat.DeadImmune = 5;
		}
		if (SaveManager.NowData.GameOptions.Difficulty == 0)
		{
			OriginStat.DeadImmune = 15;
		}
		if (PlayData.StoryPart)
		{
			OriginStat.DeadImmune = 0;
		}
		if (SaveManager.Difficalty != 2 && !Misc.NullCheck(Data.FirstSkill))
		{
			SkillDatas.Add(new CharInfoSkillData(Data.FirstSkill.Key));
		}
		if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.Level >= 2)
		{
			if (Data.Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			}
			else if (Data.Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_1));
			}
			else if (Data.Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_DefultSkill_0));
			}
		}
		PassiveName = Data.PassiveName;
		PassiveDes = Data.PassiveDes;
		Hp = OriginStat.maxhp;
		Name = Data.name;
		KeyData = Data.Key;
		_Data = Data;
		Ally = true;
		_LV = 1;
		if (Equip.Count == 0)
		{
			if (PlayData.TSavedata.StageNum != 0)
			{
				if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_Solo)
				{
					for (int i = 0; i < 3; i++)
					{
						Equip.Add(null);
					}
				}
				else
				{
					for (int j = 0; j < 2; j++)
					{
						Equip.Add(null);
					}
				}
			}
			else
			{
				for (int k = 0; k < 2; k++)
				{
					Equip.Add(null);
				}
			}
		}
		Type type = ModManager.GetType(Data.PassiveClassName);
		if (type != null)
		{
			_Passive = (Passive_Char)Activator.CreateInstance(type);
			_Passive.Init();
			_Passive.MyChar = this;
		}
	}

	public void TextOut(string Text)
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.Party[i] == this)
			{
				EffectView.SimpleTextout(FieldSystem.instance.PartyWindow[i].CharFace.transform.position + new Vector3(0.5f, 0f), Text, Localposition: false, 0.6f, UI3d: false, 0.7f);
				break;
			}
		}
	}

	public void HealHP(int Heal, bool view = false)
	{
		if (Incapacitated)
		{
			return;
		}
		Hp += Heal;
		if (get_stat.maxhp < Hp)
		{
			Hp = get_stat.maxhp;
		}
		for (int i = 0; i < Buffs_Field.Count; i++)
		{
			if (Buffs_Field[i].BuffData.Key == GDEItemKeys.Buff_B_KitchenMaid_0_T)
			{
				Buffs_Field[i].SelfDestroy();
				Buffs_Field.RemoveAt(i);
				i--;
			}
		}
		if (!view)
		{
			return;
		}
		GameObject gameObject = Misc.UIInst(FieldSystem.instance.EffectViewOb);
		for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
		{
			if (PlayData.TSavedata.Party[j] == this)
			{
				gameObject.transform.position = FieldSystem.instance.PartyWindow[j].CharFace.transform.position;
			}
			gameObject.GetComponent<EffectView>().Heal(Heal, cri: false, ally: true);
		}
	}

	public void HealHP()
	{
		Hp = get_stat.maxhp;
	}

	public void Damage(int DMG)
	{
		Hp -= DMG;
		if (1 > Hp)
		{
			Hp = 1;
		}
		if (!(BattleSystem.instance == null))
		{
			return;
		}
		GameObject gameObject = Misc.UIInst(FieldSystem.instance.EffectViewOb);
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.Party[i] == this)
			{
				gameObject.transform.position = FieldSystem.instance.PartyWindow[i].CharFace.transform.position;
			}
			gameObject.GetComponent<EffectView>().InputDamage(DMG, Cri: false, ally: true, Pain: false);
			MasterAudio.PlaySound("SE_AcidEffect");
		}
	}

	public void UseSoulStone(Skill Data)
	{
		Skill_Extended skillEn = null;
		foreach (Skill_Extended allExtended in Data.AllExtendeds)
		{
			if (allExtended.Data != null && allExtended.Data.Drop)
			{
				skillEn = allExtended;
			}
		}
		SkillAdd(Data.MySkill, skillEn);
	}

	public void SkillAdd(GDESkillData Data, Skill_Extended SkillEn = null)
	{
		CharInfoSkillData charInfoSkillData = new CharInfoSkillData(Data);
		if (SkillEn != null)
		{
			charInfoSkillData.SKillExtended = SkillEn;
		}
		SkillDatas.Add(charInfoSkillData);
		if (!SaveManager.NowData.GameOptions.DefultSkillDelete)
		{
			SkillAutoRemove_DefultSkill();
		}
	}

	private void SkillAutoRemove_DefultSkill()
	{
		if (SkillDatas.Count > PlayData.TSavedata.SkillMinNum && SkillDatas.Any((CharInfoSkillData s) => s.SkillInfo.KeyID == GDEItemKeys.Skill_S_SacrificeSkill))
		{
			CharInfoSkillData item = SkillDatas.Find((CharInfoSkillData s) => s.SkillInfo.KeyID == GDEItemKeys.Skill_S_SacrificeSkill);
			SkillDatas.Remove(item);
		}
		while (SkillDatas.Count > PlayData.TSavedata.SkillMinNum && SkillDatas.Any((CharInfoSkillData s) => s.SkillInfo.Category.Key == GDEItemKeys.SkillCategory_DefultSkill))
		{
			List<CharInfoSkillData> list = SkillDatas.FindAll((CharInfoSkillData s) => s.SkillInfo.Category.Key == GDEItemKeys.SkillCategory_DefultSkill);
			if (list.Count <= 0)
			{
				continue;
			}
			if (GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				CharInfoSkillData charInfoSkillData = list.Find((CharInfoSkillData s) => s.SkillInfo.KeyID == GDEItemKeys.Skill_S_DefultSkill_1);
				if (charInfoSkillData == null)
				{
					charInfoSkillData = list[0];
				}
				if (charInfoSkillData != null)
				{
					SkillDatas.Remove(charInfoSkillData);
				}
			}
			else if (GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				CharInfoSkillData charInfoSkillData2 = list.Find((CharInfoSkillData s) => s.SkillInfo.KeyID == GDEItemKeys.Skill_S_DefultSkill_0);
				if (charInfoSkillData2 == null)
				{
					charInfoSkillData2 = list[0];
				}
				if (charInfoSkillData2 != null)
				{
					SkillDatas.Remove(charInfoSkillData2);
				}
			}
			else if (GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				CharInfoSkillData charInfoSkillData3 = list.Find((CharInfoSkillData s) => s.SkillInfo.KeyID == GDEItemKeys.Skill_S_DefultSkill_2);
				list.Remove(charInfoSkillData3);
				if (list.Count > 0)
				{
					charInfoSkillData3 = list[0];
				}
				if (charInfoSkillData3 != null)
				{
					SkillDatas.Remove(charInfoSkillData3);
				}
			}
		}
	}

	public void SkillDelete(string SkillKey)
	{
		for (int i = 0; i < SkillDatas.Count; i++)
		{
			if (SkillDatas[i].SkillInfo.KeyID == SkillKey || SkillDatas[i].SkillInfo.Key == SkillKey)
			{
				SkillDatas.RemoveAt(i);
				break;
			}
		}
	}

	public void SoulStoneStatAdd(int StatNum, int AddNum)
	{
	}
}
