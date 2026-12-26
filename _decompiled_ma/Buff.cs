using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using ChronoArkMod;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class Buff : Passive_Char
{
	public List<StackBuff> StackInfo = new List<StackBuff>();

	public int LifeTime;

	private int _PartyBarrrierHP;

	public int BarrierHP;

	public bool TimeUseless;

	public GameObject BuffIcon;

	public BuffObject BuffIconScript;

	public Image Timer;

	public Image Sprite;

	public bool FirstTurn;

	public bool CantDisable;

	public bool IsHide;

	public GDEBuffData BuffData;

	public bool DontHit;

	public bool DestroyBuff;

	public List<ItemBase> Itemviews = new List<ItemBase>();

	public bool View;

	public BuffEffect BE;

	public bool EffectOut;

	public new BattleChar BChar;

	public bool isStackDestroy;

	public bool CautionView;

	public bool SkillCautionView;

	public bool LucyAllAlly;

	public bool NoShowTimeNum_Tooltip;

	public BuffSkillExHand LucySkillExBuff;

	public List<Buff_Ex> BuffExtended = new List<Buff_Ex>();

	private bool ThornStemFlag;

	private BattleChar _SaveUseState_F;

	private BattleChar _SaveUseState_L;

	public int PlusTagPer;

	public bool isDestroyDone;

	private static readonly StringBuilder _descBuilder = new StringBuilder(256);

	private static readonly Stat _descTempStat = new Stat();

	private int _PlusHealTick;

	private int _PlusDamageTick;

	public int StackNum => StackInfo.Count;

	public int PartyBarrierHP
	{
		get
		{
			return _PartyBarrrierHP;
		}
		set
		{
			_PartyBarrrierHP = value;
		}
	}

	public Stat ExtraPlusStat
	{
		get
		{
			Stat result = new Stat();
			if (BattleSystem.instance != null)
			{
				foreach (Buff_Ex item in BuffExtended)
				{
					result += item.PlusStat;
				}
			}
			return result;
		}
	}

	public PerStat ExtraPlusPerStat
	{
		get
		{
			PerStat result = default(PerStat);
			if (BattleSystem.instance != null)
			{
				foreach (Buff_Ex item in BuffExtended)
				{
					result += item.PlusPerStat;
				}
			}
			return result;
		}
	}

	public BattleChar Usestate_F
	{
		get
		{
			if (StackInfo.Count == 0)
			{
				return _SaveUseState_F;
			}
			return StackInfo[0].UseState;
		}
	}

	public BattleChar Usestate_L
	{
		get
		{
			if (StackInfo.Count - 1 == -1)
			{
				return _SaveUseState_L;
			}
			return StackInfo[StackInfo.Count - 1].UseState;
		}
	}

	public int PlusHealTick
	{
		get
		{
			int num = _PlusHealTick;
			foreach (Buff_Ex item in BuffExtended)
			{
				num += item._PlusHealTick;
			}
			return num;
		}
		set
		{
			_PlusHealTick = value;
		}
	}

	public int PlusDamageTick
	{
		get
		{
			int num = _PlusDamageTick;
			foreach (Buff_Ex item in BuffExtended)
			{
				num += item._PlusDamageTick;
			}
			return num;
		}
		set
		{
			_PlusDamageTick = value;
		}
	}

	public void SetDestroyBuffTrue(bool Fast = false)
	{
		if (DestroyBuff)
		{
			return;
		}
		DestroyBuff = true;
		if (BattleSystem.instance != null)
		{
			if (!Fast)
			{
				BattleSystem.DelayInput(_SelfDestroy_Delete());
			}
			else
			{
				UIManager.inst.StartCoroutine(_SelfDestroy_Delete());
			}
			if (PartyBarrierHP >= 1)
			{
				BattleSystem.instance.AllyTeam.partybarrier.BarrierTextUpadte();
			}
		}
		else if (!Fast)
		{
			UIManager.inst.StartCoroutine(_SelfDestroy_Delete());
		}
		else
		{
			UIManager.inst.StartCoroutine(_SelfDestroy_Delete());
		}
		if (BuffIcon != null)
		{
			UnityEngine.Object.Destroy(BuffIcon);
		}
		GamepadManager.RefreshTarget();
	}

	public virtual void BuffStat()
	{
	}

	public virtual void BuffOneAwake()
	{
	}

	public virtual bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		return true;
	}

	public void AddBuffEx(Buff_Ex Bex)
	{
		Bex.BuffExInit(this);
		Bex.BuffExKey = Bex.GetType().Name;
		BuffExtended.Add(Bex);
	}

	public static void TauntSkill(BattleChar Char, BattleChar AgrroChangeChar, bool AggroDown = false)
	{
		for (int i = 0; i < BattleSystem.instance.EnemyCastSkills.Count; i++)
		{
			if (!(BattleSystem.instance.EnemyCastSkills[i].Usestate == Char))
			{
				continue;
			}
			List<BattleChar> list = (BattleSystem.instance.EnemyCastSkills[i].Usestate as BattleEnemy).Ai.TargetSelect(BattleSystem.instance.EnemyCastSkills[i].skill);
			if (AggroDown)
			{
				bool flag = false;
				foreach (BattleChar item in list)
				{
					if (AgrroChangeChar == item)
					{
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			else
			{
				bool flag2 = false;
				foreach (BattleChar item2 in list)
				{
					if (AgrroChangeChar == item2)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					break;
				}
			}
			BattleSystem.instance.EnemyCastSkills[i].Target = list[0];
			if (BattleSystem.instance.EnemyCastSkills[i].skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom && list.Count >= 2)
			{
				BattleSystem.instance.EnemyCastSkills[i].TargetPlus = list[1];
			}
			if (Char.BuffFind(GDEItemKeys.Buff_B_Control_P))
			{
				EffectView.TextOutSimple(Char, ScriptLocalization.UI_Battle.TargetChanged);
			}
		}
	}

	public static List<BuffTag> BuffsSort(GDESkillEffectData SED, List<BuffTag> PlusBuffs)
	{
		List<BuffTag> list = new List<BuffTag>();
		if (SED != null && SED.Buffs != null)
		{
			int num = 0;
			foreach (GDEBuffData buff in SED.Buffs)
			{
				int plusTagPer = 0;
				if (SED.BuffPlusTagPer != null && SED.BuffPlusTagPer.Count > num)
				{
					plusTagPer = SED.BuffPlusTagPer[num];
				}
				BuffTag buffTag = new BuffTag();
				buffTag.BuffData = buff;
				buffTag.PlusTagPer = plusTagPer;
				list.Add(buffTag);
				num++;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < PlusBuffs.Count; j++)
			{
				if (list[i].BuffData.Key == PlusBuffs[j].BuffData.Key)
				{
					list.Insert(i, PlusBuffs[j]);
					PlusBuffs.Remove(PlusBuffs[j]);
					j--;
				}
			}
		}
		list.AddRange(PlusBuffs);
		return list;
	}

	private void StackRemove(int Num)
	{
		for (int i = 0; i < Num; i++)
		{
			if (StackInfo.Count >= 1 && StackInfo[0] != null)
			{
				StackInfo.RemoveAt(0);
			}
		}
		BuffStatUpdate();
	}

	public void SelfStackDestroy()
	{
		StackRemove(1);
		if (StackNum <= 0)
		{
			SelfDestroy();
		}
	}

	public virtual bool UseSkillBuff(Skill MySkill)
	{
		return true;
	}

	public virtual void SelfdestroyPlus()
	{
	}

	public IEnumerator _SelfDestroy_Delete()
	{
		SelfdestroyPlus();
		if (BattleSystem.instance != null)
		{
			if (!BChar.IsDead)
			{
				foreach (IP_BuffRemove item in BattleSystem.instance.IReturn<IP_BuffRemove>())
				{
					item?.BuffRemove(BChar, this);
				}
			}
			if (LucySkillExBuff != null)
			{
				foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
				{
					for (int i = 0; i < skill.AllExtendeds.Count; i++)
					{
						if (skill.AllExtendeds[i].Name == LucySkillExBuff.Name)
						{
							skill.AllExtendeds[i].SelfDestroy();
						}
					}
				}
			}
		}
		isDestroyDone = true;
		yield return null;
	}

	public void SelfDestroy(bool Fast = false)
	{
		if (StackDestroy() && !DestroyBuff)
		{
			if (BE != null)
			{
				BChar.BattleInfo.EffectDelays.Enqueue(BattleSystem.instance.BuffDeleteDelay(this, Text: false));
			}
			SetDestroyBuffTrue(Fast);
		}
	}

	public bool StackDestroy()
	{
		if (isStackDestroy)
		{
			StackRemove(1);
			if (StackNum == 0)
			{
				SetDestroyBuffTrue();
				return true;
			}
			return false;
		}
		return true;
	}

	public static Buff DataToBuff(GDEBuffData _BuffData, BattleChar Char, BattleChar Use, int LifeTime = -1, bool view = false, int barrierhp = 0)
	{
		Buff buff = new Buff();
		Type type = ModManager.GetType(_BuffData.ClassName);
		if (type != null)
		{
			buff = (Buff)Activator.CreateInstance(type);
		}
		buff.BuffData = _BuffData;
		buff.BChar = Char;
		StackBuff stackBuff = new StackBuff();
		if (Char != null)
		{
			buff.MyChar = Char.Info;
		}
		else
		{
			buff.BChar = Use;
			buff.MyChar = Use.Info;
		}
		if (buff.BuffData.LifeTime != 0f)
		{
			if (LifeTime != -1)
			{
				stackBuff.RemainTime = LifeTime;
				buff.LifeTime = (int)buff.BuffData.LifeTime;
			}
			else
			{
				stackBuff.RemainTime = (int)buff.BuffData.LifeTime;
				buff.LifeTime = (int)buff.BuffData.LifeTime;
			}
		}
		else
		{
			buff.TimeUseless = true;
		}
		buff.SkillCautionView = _BuffData.UseSkillDebuff;
		if (_BuffData.Barrier >= 1)
		{
			buff.BarrierHP = _BuffData.Barrier;
		}
		stackBuff.UseState = Use;
		buff.StackInfo.Add(stackBuff);
		buff.CantDisable = buff.BuffData.Cantdisable;
		buff.View = view;
		buff.Init();
		if (Mod_StatChangeMod.Main.UseMod)
		{
			Mod_StatChange_Script_Item mod_StatChange_Script_Item = Mod_StatChangeMod.Main.Main.Find((Mod_StatChange_Script_Item a) => a.UseKey == _BuffData.Key);
			if (mod_StatChange_Script_Item != null)
			{
				buff.PlusPerStat = mod_StatChange_Script_Item.PlusPerStat;
				buff.PlusStat = mod_StatChange_Script_Item.PlusStat;
			}
		}
		return buff;
	}

	public Buff Set(Transform Parent = null)
	{
		GameObject gameObject = (BuffIcon = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_BuffIcon).Gameobject_Path, AddressableLoadManager.ManageType.None));
		BuffIconScript = BuffIcon.GetComponent<BuffObject>();
		if (!string.IsNullOrEmpty(BuffData.Icon_Path))
		{
			BuffIconScript.Icon.sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(BuffData.Icon_Path, AddressableLoadManager.ManageType.Stage);
		}
		if (Parent == null)
		{
			if (BattleSystem.instance != null)
			{
				BuffIcon.transform.SetParent(BChar.UI.BuffLayOut.transform);
			}
			else
			{
				try
				{
					if (BChar.IsLucyNoC)
					{
						BuffIcon.transform.SetParent(FieldSystem.instance.LucyM.Align.transform);
					}
					else
					{
						BuffIcon.transform.SetParent(BChar.Info.GetAllyWindow.BuffAlign.transform);
					}
					BuffIconScript.fieldobject = true;
				}
				catch
				{
				}
			}
		}
		else
		{
			BuffIcon.transform.SetParent(Parent);
		}
		Sprite = BuffIconScript.Icon;
		Timer = BuffIconScript.IconTimer;
		if (BuffData.Debuff)
		{
			if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				BuffIconScript.Border.sprite = BuffIconScript.BorderCC;
			}
			else if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				BuffIconScript.Border.sprite = BuffIconScript.BorderDot;
			}
			else if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				BuffIconScript.Border.sprite = BuffIconScript.BorderRed;
			}
			else
			{
				BuffIconScript.Border.sprite = BuffIconScript.BorderWhite;
			}
		}
		else
		{
			BuffIcon.transform.SetAsFirstSibling();
		}
		Timer.sprite = Sprite.sprite;
		if (TimeUseless)
		{
			Timer.gameObject.SetActive(value: false);
		}
		Misc.UIInit(BuffIcon);
		if (IsHide)
		{
			BuffIcon.SetActive(value: false);
		}
		gameObject.GetComponent<BuffObject>().MyBuff = this;
		return this;
	}

	public virtual string DescExtended()
	{
		string text = BuffData.Description;
		if (SaveManager.Difficalty != 2 && text.Contains("<Hard>"))
		{
			if (text.Contains("</Hard>"))
			{
				string oldValue = text.Substring(text.IndexOf("<Hard>"), text.IndexOf("</Hard>") - text.IndexOf("<Hard>") + 7);
				text = text.Replace(oldValue, "");
			}
			else
			{
				text = text.Substring(0, text.IndexOf("<Hard>"));
			}
		}
		else if (SaveManager.Difficalty == 2 && text.Contains("<Hard>"))
		{
			text = text.Replace("<Hard>", "<color=#FF0000><sprite=4>");
			text = text.Replace("</Hard>", "</color>");
		}
		return text;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc);
	}

	public static string BuffDes(Buff buff, int viewtarget = 0)
	{
		string text = "";
		string text2 = "";
		_ = 1;
		if (viewtarget == 2)
		{
			text2 = text2 + ScriptLocalization.UI_Battle_Buff.Target_Self + " : ";
		}
		if (!buff.View && buff.BuffData.BuffTag != null)
		{
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				text2 += "<sprite name=\"CC\">";
			}
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				text2 += "<sprite name=\"Debuff\">";
			}
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				text2 += "<sprite name=\"DOT\">";
			}
		}
		text2 = ((buff.BuffData.MaxStack < 2) ? (text2 + buff.BuffData.Name) : (text2 + buff.BuffData.Name + Misc.InputColor(" (" + buff.StackNum + "/" + buff.BuffData.MaxStack.ToString() + ")", "FF7C34")));
		text2 = buff.NameExtended(text2);
		text += SkillToolTip.ColorChange("FFF4BF", text2);
		return text + buff.DescInit();
	}

	public virtual string NameExtended(string Name)
	{
		return Name;
	}

	public override string DescInit()
	{
		string text = "";
		if (View && BuffData.BuffTag != null && BuffData.BuffTag.Key != "" && BuffData.BuffTag.Key != "null" && BuffData.Debuff)
		{
			int num = PlusTagPer;
			if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				text += "\n<sprite name=\"CC\">";
				num += (int)Usestate_F.GetStat.HIT_CC;
			}
			if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				text += "\n<sprite name=\"Debuff\">";
				num += (int)Usestate_F.GetStat.HIT_DEBUFF;
			}
			if (BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				text += "\n<sprite name=\"DOT\">";
				num += (int)Usestate_F.GetStat.HIT_DOT;
			}
			text = text + ScriptLocalization.UI_Battle_Buff.DebuffSR + " : " + Misc.InputColor(BuffData.TagPer + num + "%", "FFC045");
		}
		if (CantDisable)
		{
			text += SkillToolTip.ColorChange("FFC045", Misc.InputLine(30) + ScriptLocalization.UI_Battle_Buff.CantDisable);
		}
		if (BuffData.IsFieldBuff)
		{
			text = text + "\n" + ScriptLocalization.UI_Battle_Buff.FieldBuff;
		}
		PlusStat.Clone(_descTempStat);
		text += Misc.StatString(_descTempStat + ExtraPlusStat, PlusPerStat + ExtraPlusPerStat);
		int num2 = 0;
		if (BattleSystem.instance != null)
		{
			foreach (StackBuff item in StackInfo)
			{
				num2 += BattleChar.CalculationResult(item.UseState.GetStat.atk, BuffData.Tick.DMG_Per, BuffData.Tick.DMG_Base + PlusDamageTick);
			}
		}
		else
		{
			num2 = BattleChar.CalculationResult(Usestate_F.GetStat.atk, BuffData.Tick.DMG_Per, BuffData.Tick.DMG_Base + PlusDamageTick) * StackNum;
		}
		if (num2 >= 1)
		{
			text = text + "\n" + string.Format(ScriptLocalization.UI_Battle_Buff.TickDamage, num2);
		}
		int num3 = 0;
		if (BattleSystem.instance != null)
		{
			foreach (StackBuff item2 in StackInfo)
			{
				num3 += BattleChar.CalculationResult(item2.UseState.GetStat.reg, BuffData.Tick.HEAL_Per, BuffData.Tick.HEAL_Base + PlusHealTick);
			}
		}
		else
		{
			num3 = BattleChar.CalculationResult(Usestate_F.GetStat.reg, BuffData.Tick.HEAL_Per, BuffData.Tick.HEAL_Base + PlusHealTick) * StackNum;
		}
		if (num3 >= 1)
		{
			text = text + "\n" + string.Format(ScriptLocalization.UI_Battle_Buff.TickHeal, num3);
		}
		if (BuffData.Tick.HEAL_MaxHpPer >= 1)
		{
			text = text + "\n" + string.Format(ScriptLocalization.UI_Battle_Buff.TickPerHeal, BuffData.Tick.HEAL_MaxHpPer * StackNum);
		}
		if (PartyBarrierHP >= 1)
		{
			text = text + "\n" + PartyBarrierHP + ScriptLocalization.UI_Battle_Buff.Barrier;
		}
		if (BarrierHP >= 1)
		{
			text = text + "\n" + BarrierHP + ScriptLocalization.UI_Battle_Buff.Barrier;
		}
		string text2 = DescExtended();
		if (text2 != "")
		{
			text += Misc.InputLine(30);
		}
		return text + SkillToolTip.ColorChange("BAB6EC", text2);
	}

	public override void Init()
	{
		BuffStatUpdate();
		base.Init();
		if (StackInfo.Count != 0)
		{
			_SaveUseState_F = StackInfo[0].UseState;
			_SaveUseState_L = StackInfo[StackInfo.Count - 1].UseState;
		}
	}

	public override void FixedUpdate()
	{
		if (DestroyBuff)
		{
			return;
		}
		if (BattleSystem.instance != null)
		{
			if (LucySkillExBuff != null)
			{
				for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
				{
					if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind(LucySkillExBuff.Name) == null && CanSkillBuffAdd(BattleSystem.instance.AllyTeam.Skills[i], i))
					{
						(BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(Skill_Extended.ExtendedClone(BChar, LucySkillExBuff, BattleSystem.instance.AllyTeam.Skills[i])) as BuffSkillExHand).MainBuff = this;
					}
				}
			}
			foreach (Buff_Ex item in BuffExtended)
			{
				if (item.UseFixedUpdate)
				{
					item.FixedUpdate();
				}
			}
		}
		base.FixedUpdate();
	}

	public override void TurnUpdate()
	{
		if (BuffIcon == null || !BuffIcon.activeInHierarchy)
		{
			return;
		}
		if (BChar == null)
		{
			SelfDestroy();
		}
		for (int i = 0; i < StackInfo.Count; i++)
		{
			StackInfo[i].RemainTime--;
			if (StackInfo[i].RemainTime == 0)
			{
				DestroyByTurn();
				StackInfo.RemoveAt(i);
				i--;
			}
		}
		if (StackNum == 0)
		{
			SelfDestroy();
			return;
		}
		int num = 0;
		foreach (StackBuff item in StackInfo)
		{
			if (num <= item.RemainTime)
			{
				num = item.RemainTime;
			}
		}
		Timer.fillAmount = 0f - Misc.NumToPer(LifeTime, num) / 100f + 1f;
		BuffStatUpdate();
	}

	public void BuffStatUpdate()
	{
		BuffStat();
		if (BattleSystem.instance != null)
		{
			foreach (IP_BuffUpdate item in BattleSystem.instance.IReturn<IP_BuffUpdate>())
			{
				item?.BuffUpdate(this);
			}
		}
		foreach (Buff_Ex item2 in BuffExtended)
		{
			item2.BuffStat();
		}
	}

	public virtual void DestroyByTurn()
	{
	}

	public void RemoveBuffList()
	{
		if (BuffData.IsFieldBuff)
		{
			BChar.Info.Buffs_Field.Remove(this);
			BChar.Buffs.Remove(this);
			BChar.Info.GetStatUpdate();
		}
		else
		{
			BChar.Buffs.Remove(this);
			BChar.Info.GetStatUpdate();
		}
	}

	public bool AfterCheck()
	{
		if (DestroyBuff)
		{
			RemoveBuffList();
			UnityEngine.Object.Destroy(BuffIcon);
			return true;
		}
		return false;
	}

	public bool AfterCheck_DeleteDone()
	{
		if (isDestroyDone)
		{
			RemoveBuffList();
			UnityEngine.Object.Destroy(BuffIcon);
			return true;
		}
		return false;
	}

	public int Tick()
	{
		int num = 0;
		try
		{
			foreach (StackBuff item in StackInfo)
			{
				num += BattleChar.CalculationResult(item.UseState.GetStat.atk, BuffData.Tick.DMG_Per, BuffData.Tick.DMG_Base + PlusDamageTick);
				num -= BattleChar.CalculationResult(item.UseState.GetStat.reg, BuffData.Tick.HEAL_Per, BuffData.Tick.HEAL_Base + PlusHealTick);
				num -= (int)Misc.PerToNum(BChar.GetStat.maxhp, BuffData.Tick.HEAL_MaxHpPer);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("An error occurred at Buff.Tick(): " + ex);
		}
		return num;
	}

	public int DotDMGView()
	{
		int num = 0;
		foreach (StackBuff item in StackInfo)
		{
			num += BattleChar.CalculationResult(item.UseState.GetStat.atk, BuffData.Tick.DMG_Per, BuffData.Tick.DMG_Base + PlusDamageTick);
		}
		return num;
	}

	public int DotHealView()
	{
		int num = 0;
		foreach (StackBuff item in StackInfo)
		{
			num += BattleChar.CalculationResult(item.UseState.GetStat.reg, BuffData.Tick.HEAL_Per, BuffData.Tick.HEAL_Base + PlusHealTick);
		}
		return num + (int)Misc.PerToNum(BChar.GetStat.maxhp, BuffData.Tick.HEAL_MaxHpPer);
	}
}
