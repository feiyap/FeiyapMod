using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using PItem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleChar : MonoBehaviour
{
	public enum GETBUFFTYPE
	{
		ALL,
		BUFF,
		ALLDEBUFF,
		DOT,
		CC,
		DEBUFF
	}

	public struct TickInfo
	{
		public int TickDamage;

		public bool ally;
	}

	public class ChineHeal
	{
		public List<BattleChar> Healed = new List<BattleChar>();

		public float LeftHeal;
	}

	public List<object> BattleValues = new List<object>();

	public Character Info = new Character();

	public UIComponent UI;

	public BattleSystem BattleInfo;

	public BattleTeam MyTeam;

	public int Recovery;

	public int ActionCount;

	public int ActionNum;

	public bool NullCheck;

	protected int _Overload;

	public List<Skill> Skills;

	public bool Dummy;

	public bool IsLucy;

	public bool IsLucyC;

	public bool SkillUseDraw = true;

	public Skill BattleBasicskillRefill;

	public LastBuffRsisCheck BuffCheck = new LastBuffRsisCheck();

	private List<Buff> G_Barriers = new List<Buff>();

	public bool bluring;

	public List<Buff> Buffs = new List<Buff>();

	private Stat _GetStat = new Stat();

	public bool TurnFlag;

	private Image hpui;

	private Image hpimpossiblehealui;

	private Image hpbarriarui;

	private bool ImpossibleHealsetactive;

	public virtual int Overload
	{
		get
		{
			return _Overload;
		}
		set
		{
			_Overload = 0;
		}
	}

	public bool IsLucyNoC
	{
		get
		{
			if (IsLucy && !IsLucyC)
			{
				return true;
			}
			return false;
		}
	}

	public List<Buff> Barriers
	{
		get
		{
			G_Barriers.Clear();
			foreach (Buff buff in Buffs)
			{
				if (buff.BarrierHP >= 1)
				{
					G_Barriers.Add(buff);
				}
			}
			return G_Barriers;
		}
	}

	public int BarrierHP
	{
		get
		{
			int num = 0;
			foreach (Buff barrier in Barriers)
			{
				num += barrier.BarrierHP;
			}
			return num;
		}
	}

	public int HP
	{
		get
		{
			return Info.Hp;
		}
		set
		{
			if ((BattleSystem.instance != null && BattleSystem.instance.BattleEndBool) || Dummy || IsLucyNoC)
			{
				return;
			}
			int hp = Info.Hp;
			int num = value;
			bool flag = false;
			if (Info.Hp <= num)
			{
				flag = true;
			}
			if (Recovery >= GetStat.maxhp)
			{
				Recovery = GetStat.maxhp;
			}
			if (Info.Ally && num >= Recovery)
			{
				int num2 = 0;
				if (GetStat.CantOverHealing)
				{
					num2 = 0;
				}
				else if (SaveManager.NowData.GameOptions.Difficulty == 1)
				{
					num2 = (int)Math.Ceiling(Misc.PerToNum(num - Recovery, 40f));
				}
				else if (BattleInfo.TurnNum < BattleInfo.FogTurn)
				{
					num2 = (int)Math.Ceiling(Misc.PerToNum(num - Recovery, 30f));
				}
				num = Recovery;
				num = (Recovery = num + num2);
				if (Recovery >= GetStat.maxhp)
				{
					Recovery = GetStat.maxhp;
				}
			}
			Info.Hp = num;
			if (Info.Hp >= GetStat.maxhp)
			{
				Info.Hp = GetStat.maxhp;
			}
			if (!Info.Ally && !flag && Info.Hp <= 0)
			{
				Info.Hp = 0;
			}
			int hp2 = Info.Hp;
			foreach (IP_HPChange item in IReturn<IP_HPChange>())
			{
				item?.HPChange(this, flag);
			}
			foreach (IP_HPChange1 item2 in IReturn<IP_HPChange1>())
			{
				item2?.HPChange1(this, flag, hp, hp2);
			}
			if (Info.Ally)
			{
				AllyDeadCheck();
			}
			else if (Info.Hp == 0)
			{
				Dead();
			}
			Info.GetStatUpdate();
		}
	}

	public bool IsDead
	{
		get
		{
			if (Dummy)
			{
				return false;
			}
			return Info.Incapacitated;
		}
		set
		{
			Info.Incapacitated = value;
		}
	}

	public Stat GetStat
	{
		get
		{
			if (IsLucyNoC || Dummy)
			{
				return Info.G_get_stat;
			}
			return Info.get_stat;
		}
	}

	public bool SkillUseEnd
	{
		get
		{
			foreach (SkillParticle particle in BattleInfo.Particles)
			{
				if (particle != null && particle.UseStatus == this)
				{
					return false;
				}
			}
			return true;
		}
	}

	public T GetBattleValue<T>() where T : class
	{
		foreach (object battleValue in BattleValues)
		{
			if (battleValue is T)
			{
				return battleValue as T;
			}
		}
		return null;
	}

	public List<Buff> GetBuffs(GETBUFFTYPE bufftype, bool IsDisable, bool ishide = false)
	{
		List<Buff> list = new List<Buff>();
		foreach (Buff buff in Buffs)
		{
			if (!(!buff.IsHide || ishide))
			{
				continue;
			}
			bool flag = false;
			switch (bufftype)
			{
			case GETBUFFTYPE.ALLDEBUFF:
				if (!buff.BuffData.Debuff)
				{
					flag = true;
				}
				break;
			case GETBUFFTYPE.BUFF:
				if (buff.BuffData.Debuff)
				{
					flag = true;
				}
				break;
			case GETBUFFTYPE.CC:
				if (!buff.BuffData.Debuff || !(buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl))
				{
					flag = true;
				}
				break;
			case GETBUFFTYPE.DEBUFF:
				if (!buff.BuffData.Debuff || !(buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff))
				{
					flag = true;
				}
				break;
			case GETBUFFTYPE.DOT:
				if (!buff.BuffData.Debuff || !(buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT))
				{
					flag = true;
				}
				break;
			}
			if (flag)
			{
				continue;
			}
			if (IsDisable)
			{
				if (!buff.BuffData.Cantdisable)
				{
					list.Add(buff);
				}
			}
			else
			{
				list.Add(buff);
			}
		}
		return list;
	}

	public void AllyDeadCheck()
	{
		bool flag = false;
		if (Info.Passive is P_Phoenix)
		{
			flag = true;
		}
		if (flag)
		{
			if (Info.Hp <= 0)
			{
				if (!BuffFind(GDEItemKeys.Buff_B_Phoenix_P))
				{
					BuffAdd(GDEItemKeys.Buff_B_Phoenix_P, MyTeam.DummyChar);
				}
				if (!BuffFind(GDEItemKeys.Buff_B_Phoenix_P_0))
				{
					BuffAdd(GDEItemKeys.Buff_B_Phoenix_P_0, MyTeam.DummyChar);
				}
			}
			else if (BuffFind(GDEItemKeys.Buff_B_Phoenix_P_0))
			{
				BuffRemove(GDEItemKeys.Buff_B_Phoenix_P_0, ForceRemove: true);
			}
			return;
		}
		if (Recovery <= 0)
		{
			Dead();
			return;
		}
		UI.CharAni.SetBool("Dead", value: false);
		if (Info.Hp <= 0)
		{
			if (!BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				BuffAdd(GDEItemKeys.Buff_B_Neardeath, MyTeam.DummyChar);
				foreach (IP_NearDeath item in BattleSystem.instance.IReturn<IP_NearDeath>())
				{
					item?.NearDeath(this as BattleAlly);
				}
				if (!BuffFind(GDEItemKeys.Buff_B_S3_Pope_P_2))
				{
					if (Info.KeyData == GDEItemKeys.Character_Phoenix)
					{
						BattleInfo.ScriptOut.LowHPAlly();
						BattleInfo.ScriptOut.LowHP(this);
					}
					else if (Misc.RandomPer(100, 40))
					{
						BattleInfo.ScriptOut.LowHP(this);
					}
					else
					{
						BattleInfo.ScriptOut.LowHPAlly();
					}
				}
			}
			UI.CharAni.SetBool("NearDead", value: true);
			TutorialSystem.TutorialFlag(15);
		}
		else
		{
			if (BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				BuffRemove(GDEItemKeys.Buff_B_Neardeath, ForceRemove: true);
			}
			UI.CharAni.SetBool("NearDead", value: false);
		}
	}

	public List<T> IReturn<T>(Skill UseSkill = null) where T : class
	{
		List<T> list = new List<T>();
		if (this is BattleAlly && BattleInfo != null)
		{
			foreach (BattleAlly ally in BattleInfo.AllyList)
			{
				if (ally.Info.Passive != null)
				{
					if (ally.Info.Passive.OnePassive && this == ally)
					{
						list.Add(ally.Info.Passive as T);
					}
					else if (!ally.Info.Passive.OnePassive)
					{
						list.Add(ally.Info.Passive as T);
					}
				}
			}
			foreach (Item_Passive item in PlayData.Passive)
			{
				if (!item.ItemScript.OnePassive)
				{
					list.Add(item.ItemScript as T);
				}
			}
			foreach (ItemBase item2 in Info.Equip)
			{
				if (item2 != null)
				{
					Item_Equip item_Equip = item2 as Item_Equip;
					list.Add(item_Equip.ItemScript as T);
					list.Add(item_Equip.Curse as T);
				}
			}
			if (MyTeam != null)
			{
				foreach (Buff buff in MyTeam.LucyChar.Buffs)
				{
					if (buff is LucyBuff && (buff as LucyBuff).AllBuff && !buff.DestroyBuff)
					{
						list.Add(buff as T);
					}
				}
				foreach (Skill skill in MyTeam.Skills)
				{
					foreach (Skill_Extended allExtended in skill.AllExtendeds)
					{
						if (!allExtended.OnePassive)
						{
							list.Add(allExtended as T);
						}
					}
				}
				foreach (CastingSkill castSkill in BattleInfo.CastSkills)
				{
					foreach (Skill_Extended allExtended2 in castSkill.skill.AllExtendeds)
					{
						if (allExtended2.CountingExtedned && !allExtended2.OnePassive)
						{
							list.Add(allExtended2 as T);
						}
					}
				}
				foreach (CastingSkill item3 in BattleInfo.SaveSkill)
				{
					if (!(item3.skill?.Master?.Info?.Ally ?? false))
					{
						continue;
					}
					foreach (Skill_Extended allExtended3 in item3.skill.AllExtendeds)
					{
						if (allExtended3.CountingExtedned && !allExtended3.OnePassive)
						{
							list.Add(allExtended3 as T);
						}
					}
				}
				foreach (BattleChar aliveChar in MyTeam.AliveChars)
				{
					if (!((aliveChar as BattleAlly).MyBasicSkill != null) || (aliveChar as BattleAlly).MyBasicSkill.buttonData == null)
					{
						continue;
					}
					foreach (Skill_Extended allExtended4 in (aliveChar as BattleAlly).MyBasicSkill.buttonData.AllExtendeds)
					{
						if (!allExtended4.OnePassive)
						{
							list.Add(allExtended4 as T);
						}
					}
				}
			}
		}
		if (this is BattleEnemy)
		{
			foreach (BattleEnemy enemy in BattleInfo.EnemyList)
			{
				list.Add(enemy.Info.Passive as T);
			}
			foreach (CastingSkill item4 in (this as BattleEnemy).SkillQueue)
			{
				foreach (Skill_Extended allExtended5 in item4.skill.AllExtendeds)
				{
					if (allExtended5.CountingExtedned)
					{
						list.Add(allExtended5 as T);
					}
				}
			}
		}
		foreach (Buff buff2 in Buffs)
		{
			if (!buff2.DestroyBuff)
			{
				list.Add(buff2 as T);
			}
		}
		if (UseSkill != null)
		{
			foreach (Skill_Extended allExtended6 in UseSkill.AllExtendeds)
			{
				list.Add(allExtended6 as T);
			}
		}
		foreach (object item5 in ModIReturn_Type(typeof(T)))
		{
			list.Add(item5 as T);
		}
		return list.Distinct().ToList();
	}

	public List<object> ModIReturn_Type(Type t)
	{
		List<object> list = new List<object>();
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			foreach (ModDefinition modDefinition in ModManager.getModInfo(loadedMod).assemblyInfo.ModDefinitions)
			{
				list.AddRange(modDefinition.BattleChar_ModIReturn(t, this));
			}
		}
		list.AddRange(ModIReturn());
		return list;
	}

	public List<object> ModIReturn()
	{
		return new List<object>();
	}

	public void AwakeChar()
	{
		if (IsDead)
		{
			return;
		}
		foreach (IP_Awake item in IReturn<IP_Awake>())
		{
			item?.Awake();
		}
	}

	public virtual Vector3 GetPos()
	{
		return Vector3.zero;
	}

	public virtual Vector3 GetTopPos()
	{
		return Vector3.zero;
	}

	public TickInfo TickDamageReturn()
	{
		TickInfo result = default(TickInfo);
		result.TickDamage = 0;
		if (Info.Ally && !IsLucyNoC && BattleInfo.FogTurn <= BattleInfo.TurnNum)
		{
			int FogDamage = BattleSystem.FogDamageReturn();
			foreach (IP_FogDamageChange item in BattleSystem.instance.IReturn<IP_FogDamageChange>())
			{
				item?.FogDamageChange(this, ref FogDamage);
			}
			result.TickDamage += FogDamage;
		}
		result.ally = false;
		List<Buff> list = new List<Buff>();
		list.AddRange(Buffs);
		for (int i = 0; i < list.Count; i++)
		{
			Buff buff = list[i];
			result.TickDamage += list[i].Tick();
			if (list[i].Usestate_L.Info.Ally)
			{
				result.ally = true;
			}
			if (list.Count == 0)
			{
				break;
			}
			if (i >= list.Count)
			{
				i--;
			}
			else if (buff != list[i])
			{
				i--;
			}
		}
		return result;
	}

	public void TickUpdate(TickInfo tickinfo)
	{
		if (tickinfo.TickDamage > 0)
		{
			if (tickinfo.ally)
			{
				Damage(BattleSystem.instance.DummyChar, tickinfo.TickDamage, Cri: false, Pain: true, NOEFFECT: true);
			}
			else
			{
				Damage(BattleSystem.instance.DummyCharEnemy, tickinfo.TickDamage, Cri: false, Pain: true, NOEFFECT: true);
			}
			MasterAudio.PlaySound("SE_AcidEffect");
		}
		else if (tickinfo.TickDamage < 0)
		{
			Heal(MyTeam.DummyChar, -tickinfo.TickDamage, Cri: false);
		}
	}

	public virtual void BattleUpdate()
	{
		if (!Dummy && !Info.Ally)
		{
			TickInfo tickinfo = TickDamageReturn();
			TickUpdate(tickinfo);
			List<Buff> list = new List<Buff>();
			list.AddRange(Buffs);
			for (int i = 0; i < list.Count; i++)
			{
				Buff buff = list[i];
				list[i].TurnUpdate();
				if (list.Count == 0)
				{
					break;
				}
				if (i >= list.Count)
				{
					i--;
				}
				else if (buff != list[i])
				{
					i--;
				}
			}
		}
		if (Info.Passive != null)
		{
			Info.Passive.TurnUpdate();
		}
		for (int j = 0; j < Info.Equip.Count; j++)
		{
			if (Info.Equip[j] != null)
			{
				(Info.Equip[j] as Item_Equip).ItemScript.TurnUpdate();
			}
		}
		if (SkillUseEnd && !TurnFlag)
		{
			TurnFlag = true;
			TurnEnd();
		}
	}

	public virtual BattleChar MyLeftCharReturn()
	{
		return this;
	}

	public virtual BattleChar MyRightCharReturn()
	{
		return this;
	}

	public virtual void UIUpdate()
	{
		if (hpui == null)
		{
			hpui = UI.HP.GetComponent<Image>();
		}
		if (UI.ImpossibleHeal != null && hpimpossiblehealui == null)
		{
			hpimpossiblehealui = UI.ImpossibleHeal.GetComponent<Image>();
		}
		if (UI.Barrier != null && hpbarriarui == null)
		{
			hpbarriarui = UI.Barrier.GetComponent<Image>();
		}
		hpui.fillAmount = Misc.NumToPer(GetStat.maxhp, Info.Hp) / 100f;
		if (Info.Ally && UI.ImpossibleHeal != null)
		{
			if (Info.get_stat.CantHeal)
			{
				if (ImpossibleHealsetactive)
				{
					UI.ImpossibleHeal.SetActive(value: true);
				}
				ImpossibleHealsetactive = true;
				hpimpossiblehealui.fillAmount = Misc.NumToPer(GetStat.maxhp, Info.Hp) / 100f;
			}
			else
			{
				if (!ImpossibleHealsetactive)
				{
					UI.ImpossibleHeal.SetActive(value: false);
				}
				ImpossibleHealsetactive = false;
			}
		}
		if (UI.Barrier != null)
		{
			hpbarriarui.fillAmount = Misc.NumToPer(GetStat.maxhp, BarrierHP) / 100f;
		}
	}

	public void Update()
	{
		if (BattleInfo != null)
		{
			UIUpdate();
		}
	}

	public virtual void FixedUpdate()
	{
		if (Info.Hp >= GetStat.maxhp)
		{
			Info.Hp = GetStat.maxhp;
		}
		if (Info.Ally)
		{
			for (int i = 0; i < Info.Equip.Count; i++)
			{
				if (Info.Equip[i] != null && Info.Equip[i] is Item_Equip)
				{
					(Info.Equip[i] as Item_Equip).ItemScript.FixedUpdate();
				}
			}
		}
		for (int j = 0; j < Buffs.Count; j++)
		{
			if (!Buffs[j].DestroyBuff)
			{
				Buffs[j].FixedUpdate();
			}
		}
		for (int k = 0; k < Buffs.Count; k++)
		{
			if (Buffs[k].AfterCheck_DeleteDone())
			{
				k--;
			}
		}
	}

	public void BuffDeleteCheck()
	{
		for (int i = 0; i < Buffs.Count; i++)
		{
			if (Buffs[i].AfterCheck())
			{
				i--;
			}
		}
	}

	public virtual int Heal(BattleChar User, float Hel, bool Cri, bool Force = false, ChineHeal heal = null)
	{
		if (Dummy || IsLucyNoC || IsDead)
		{
			return 0;
		}
		if (heal != null && heal.Healed.Find((BattleChar a) => a == this) != null)
		{
			return 0;
		}
		if (heal != null)
		{
			heal.LeftHeal = 0f;
			heal.Healed.Add(this);
			if (Hel + (float)HP > (float)Recovery)
			{
				heal.LeftHeal = Hel + (float)HP - (float)Recovery;
				Hel -= heal.LeftHeal;
			}
		}
		int HealNum = (int)Misc.PerToNum(Hel, (int)GetStat.HEALTaken);
		GameObject gameObject = Misc.UIInst(BattleInfo.EffectViewOb);
		if (Info.Ally)
		{
			gameObject.transform.position = GetPos();
		}
		else
		{
			gameObject.transform.position = GetTopPos();
		}
		if (HealNum != 0)
		{
			if (HealNum < 0)
			{
				HealNum = 0;
			}
			bool flag = false;
			if (this != User && Info.Ally == User.Info.Ally && !Dummy && this is BattleAlly && HP <= 0)
			{
				flag = true;
			}
			foreach (IP_Heal_User item in User.IReturn<IP_Heal_User>())
			{
				if (item != null)
				{
					HealNum += item.Heal_User(this, HealNum);
				}
			}
			if (Cri)
			{
				HealNum = (int)((float)HealNum * (1.5f + User.GetStat.PlusCriHeal * 0.01f));
			}
			if (Info.get_stat.CantHeal)
			{
				HealNum = 0;
			}
			foreach (IP_HealChange item2 in IReturn<IP_HealChange>())
			{
				item2?.HealChange(User, this, ref HealNum, Cri, ref Force);
			}
			gameObject.GetComponent<EffectView>().Heal(HealNum, Cri, Info.Ally);
			if (!GetStat.CantOverHealing && Force)
			{
				Recovery += HealNum;
			}
			int overHeal = HP + HealNum - Recovery;
			HP += HealNum;
			foreach (IP_Healed item3 in IReturn<IP_Healed>())
			{
				item3?.Healed(User, this, HealNum, Cri, overHeal);
			}
			if (HP <= 0)
			{
				flag = false;
			}
			if (flag)
			{
				BattleInfo.ScriptOut.Text_Healed(this);
			}
		}
		else
		{
			gameObject.GetComponent<EffectView>().Heal(HealNum, Cri, Info.Ally);
		}
		if (heal != null && heal.LeftHeal >= 1f)
		{
			int num = 10000;
			BattleChar battleChar = null;
			foreach (BattleChar i in MyTeam.AliveChars)
			{
				if (heal.Healed.Find((BattleChar a) => a == i) == null && num > i.HP)
				{
					battleChar = i;
					num = i.HP;
				}
			}
			if (battleChar != null)
			{
				BattleSystem.instance.StartCoroutine(battleChar.ChineHealing(User, heal.LeftHeal, heal));
			}
		}
		return HealNum;
	}

	public IEnumerator ChineHealing(BattleChar User, float Hel, ChineHeal heal)
	{
		yield return new WaitForSecondsRealtime(0.24f);
		Heal(User, heal.LeftHeal, Cri: false, Force: false, heal);
	}

	public void Heal(BattleChar User, int Per, int Base, int CriPer)
	{
		Heal(User, (int)(Misc.PerToNum(User.GetStat.reg, Misc.NumToPer(100f, Per)) + (float)Base), RandomManager.RandomInt(User.GetRandomClass().HealCri, 0, 100) < CriPer);
	}

	public void Heal(BattleChar User, float REG, int Per, int Base, int CriPer)
	{
		Heal(User, (int)(Misc.PerToNum(REG, Misc.NumToPer(100f, Per)) + (float)Base), RandomManager.RandomInt(User.GetRandomClass().HealCri, 0, 100) < CriPer);
	}

	public virtual int Damage(BattleChar User, int Dmg, bool Cri, bool Pain = false, bool NOEFFECT = false, int PlusPenetration = 0, bool IgnoreHealingPro = false, bool HealingPro = false, bool OnlyUnscaleTime = false)
	{
		if (Dummy || IsDead || IsLucyNoC)
		{
			return 0;
		}
		if (GetStat.invincibility)
		{
			return 0;
		}
		if (Dummy)
		{
			return 0;
		}
		GameObject gameObject = Misc.UIInst(BattleInfo.EffectViewOb);
		Dmg += (int)Misc.PerToNum(Dmg, (int)GetStat.DMGTaken);
		if (Info.Ally)
		{
			gameObject.transform.position = GetPos();
		}
		else
		{
			gameObject.transform.position = GetTopPos();
		}
		foreach (IP_DamageCriCheck item in BattleSystem.instance.IReturn<IP_DamageCriCheck>())
		{
			item?.DamageCriCheck(this, User, Dmg, ref Cri, Pain, NOEFFECT);
		}
		if (Cri)
		{
			Dmg = (int)((float)Dmg * (1.5f + (User.GetStat.PlusCriDmg + (float)GetStat.CRIGetDMG) * 0.01f));
		}
		bool resist = false;
		if (Dmg <= 0)
		{
			Dmg = 1;
		}
		if (!Pain)
		{
			int num = PlusPenetration + (int)User.GetStat.Penetration;
			if (num >= 100)
			{
				num = 100;
			}
			Dmg = ((!(GetStat.def > 0f)) ? ((int)Misc.PerToNum(Dmg, 0f - GetStat.def + 100f)) : ((int)Misc.PerToNum(Dmg, 0f - Misc.PerToNum(GetStat.def, -num + 100) + 100f)));
			if (Dmg <= 0)
			{
				Dmg = 1;
			}
			if (resist || GetStat.invincibility)
			{
				gameObject.GetComponent<EffectView>().InputDamage(0, Cri, Info.Ally, Pain);
				return 0;
			}
			int num2 = 0;
			foreach (IP_DamageTakeChange_sumoperation item2 in IReturn<IP_DamageTakeChange_sumoperation>())
			{
				if (item2 != null)
				{
					int PlusDmg = 0;
					item2.DamageTakeChange_sumoperation(this, User, Dmg, Cri, ref PlusDmg, Pain, NOEFFECT);
					num2 += PlusDmg;
				}
			}
			Dmg += num2;
			foreach (IP_DamageTakeChange item3 in IReturn<IP_DamageTakeChange>())
			{
				if (item3 != null)
				{
					Dmg = item3.DamageTakeChange(this, User, Dmg, Cri, Pain, NOEFFECT);
				}
			}
			foreach (IP_DealDamage item4 in User.IReturn<IP_DealDamage>())
			{
				item4?.DealDamage(this, Dmg, Cri, Pain);
			}
			foreach (IP_DamageTake item5 in IReturn<IP_DamageTake>())
			{
				item5?.DamageTake(User, Dmg, Cri, ref resist, NODEF: false, NOEFFECT: false, this);
			}
			if (resist || GetStat.invincibility)
			{
				gameObject.GetComponent<EffectView>().InputDamage(0, Cri, Info.Ally, Pain);
				return 0;
			}
			if (HealingPro)
			{
				OnlyDamage(Dmg, Weak: true, IgnoreHealingPro, User, Cri);
			}
			else
			{
				OnlyDamage(Dmg, User.GetStat.Weak, IgnoreHealingPro, User, Cri);
			}
		}
		else
		{
			if (resist || GetStat.invincibility)
			{
				gameObject.GetComponent<EffectView>().InputDamage(0, Cri, Info.Ally, Pain);
				return 0;
			}
			int num3 = 0;
			foreach (IP_DamageTakeChange_sumoperation item6 in IReturn<IP_DamageTakeChange_sumoperation>())
			{
				if (item6 != null)
				{
					int PlusDmg2 = 0;
					item6.DamageTakeChange_sumoperation(this, User, Dmg, Cri, ref PlusDmg2, Pain, NOEFFECT);
					num3 += PlusDmg2;
				}
			}
			foreach (IP_DamageTakeChange item7 in IReturn<IP_DamageTakeChange>())
			{
				if (item7 != null)
				{
					Dmg = item7.DamageTakeChange(this, User, Dmg, Cri, Pain, NOEFFECT);
				}
			}
			Dmg += num3;
			foreach (IP_DealDamage item8 in User.IReturn<IP_DealDamage>())
			{
				item8?.DealDamage(this, Dmg, Cri, Pain);
			}
			foreach (IP_DamageTake item9 in IReturn<IP_DamageTake>())
			{
				item9?.DamageTake(User, Dmg, Cri, ref resist, Pain, NOEFFECT, this);
			}
			foreach (IP_LastbossDeathDamage item10 in IReturn<IP_LastbossDeathDamage>())
			{
				if (item10 != null)
				{
					Dmg = item10.LastbossDeathDamage(Dmg, resist);
				}
			}
			bool resist2 = false;
			if (resist || GetStat.invincibility || Dmg <= 0)
			{
				gameObject.GetComponent<EffectView>().InputDamage(0, Cri, Info.Ally, Pain);
				return 0;
			}
			foreach (IP_DamageTakeFinalOnlyHP item11 in IReturn<IP_DamageTakeFinalOnlyHP>())
			{
				item11?.DamakeTakeFinal(User, Dmg, Cri, Pain: true, ref resist2);
			}
			if (resist2)
			{
				Dmg = 0;
			}
			else if (Info.Ally && BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				bool flag = true;
				foreach (IP_PainDeathEscape item12 in IReturn<IP_PainDeathEscape>())
				{
					if (item12 != null && item12.PainDeathEscape(User, Dmg, Cri, this))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					Dead();
				}
			}
			HP -= Dmg;
		}
		if (!Info.Ally && IsDead)
		{
			BattleSystem.instance.ScriptOut.Text_Kill(User);
		}
		gameObject.GetComponent<EffectView>().InputDamage(Dmg, Cri, Info.Ally, Pain);
		return Dmg;
	}

	public int BarriarDamage(int Dmg, BattleChar User = null)
	{
		if (MyTeam != null && MyTeam.partybarrier.Ally && MyTeam.partybarrier.BarrierHP >= 1)
		{
			MyTeam.partybarrier.HowAttackBarrierLastEnemy = User;
			MyTeam.partybarrier.SaveDamage += Dmg;
			MyTeam.partybarrier.Target.Add(this);
			Dmg = 0;
		}
		List<Buff> list = new List<Buff>();
		list.AddRange(Barriers);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			Buff buff = list[num];
			buff.BarrierHP -= Dmg;
			if (buff.BarrierHP > 0)
			{
				Dmg = 0;
			}
			else
			{
				Dmg = -buff.BarrierHP;
				buff.SelfDestroy();
			}
		}
		return Dmg;
	}

	public void OnlyDamage(int Dmg, bool Weak, bool IgnoreHealPro = false, BattleChar User = null, bool Cri = false)
	{
		if (Dummy || IsDead || GetStat.invincibility)
		{
			return;
		}
		Dmg = BarriarDamage(Dmg, User);
		bool resist = false;
		if (Dmg != 0)
		{
			foreach (IP_LastbossDeathDamage item in IReturn<IP_LastbossDeathDamage>())
			{
				if (item != null)
				{
					Dmg = item.LastbossDeathDamage(Dmg, Resist: false);
				}
			}
			foreach (IP_DamageTakeFinalOnlyHP item2 in IReturn<IP_DamageTakeFinalOnlyHP>())
			{
				item2?.DamakeTakeFinal(User, Dmg, Cri, Pain: false, ref resist);
			}
			if (Dmg <= 0 || resist)
			{
				return;
			}
			bool strength = GetStat.Strength;
			if (IgnoreHealPro)
			{
				Recovery = HP;
			}
			else if (strength || Weak)
			{
				if (BuffFind(GDEItemKeys.Buff_B_Neardeath))
				{
					Recovery = HP;
				}
			}
			else if (!strength || !Weak)
			{
				Recovery = HP;
			}
		}
		HP -= Dmg;
	}

	public virtual void UseSkill(Skill skill, BattleChar Target)
	{
		List<BattleChar> list = new List<BattleChar>();
		list.Add(Target);
		UseSkill(skill, list);
	}

	public virtual void UseSkill(Skill skill, List<BattleChar> Target)
	{
		SkillUseEffect(skill, Target);
	}

	public virtual void UseSkill(Skill skill)
	{
		SkillUseEffect(skill, null);
	}

	public virtual void UseSkill(Skill skill, List<Skill> Tar)
	{
		SkillUseEffect(skill, null);
	}

	public void SkillUseEffect(Skill skill, List<BattleChar> Target)
	{
		TurnFlag = false;
		if (Target != null)
		{
			List<BattleChar> list = new List<BattleChar>();
			list.AddRange(Target);
			foreach (BattleChar item in list)
			{
				foreach (IP_Targeted item2 in item.IReturn<IP_Targeted>())
				{
					try
					{
						item2?.Targeted(skill, Target);
					}
					catch
					{
					}
				}
			}
		}
		List<Skill_Extended> list2 = new List<Skill_Extended>();
		list2.AddRange(skill.AllExtendeds);
		foreach (Skill_Extended item3 in list2)
		{
			try
			{
				item3.SkillUseSingle(skill, Target);
			}
			catch
			{
			}
		}
		if (!skill.FreeUse)
		{
			foreach (IP_SkillUse_User item4 in IReturn<IP_SkillUse_User>())
			{
				try
				{
					item4?.SkillUse(skill, Target);
				}
				catch
				{
				}
			}
			if (Info.Ally)
			{
				foreach (BattleAlly ally in BattleSystem.instance.AllyList)
				{
					foreach (IP_SkillUse_Team_Target item5 in ally.IReturn<IP_SkillUse_Team_Target>())
					{
						try
						{
							item5?.SkillUseTeam_Target(skill, Target);
						}
						catch
						{
						}
					}
				}
			}
		}
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			try
			{
				allExtended.SkillUseSingleAfter(skill, Target);
			}
			catch
			{
			}
		}
		if (Info.Ally)
		{
			foreach (IP_SkillUse_PlayerTeam_SkillExOnly item6 in BattleSystem.instance.IReturn<IP_SkillUse_PlayerTeam_SkillExOnly>())
			{
				try
				{
					item6?.SkillUsePlayer_SkillEx(skill, Target);
				}
				catch
				{
				}
			}
			foreach (BattleChar item7 in BattleSystem.instance.GetGlobalChar())
			{
				foreach (IP_SkillUse_PlayerTeam_BuffOnly item8 in item7.IReturn<IP_SkillUse_PlayerTeam_BuffOnly>())
				{
					try
					{
						item8?.SkillUsePlayer_Buff(skill, Target);
					}
					catch
					{
					}
				}
			}
		}
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.LogUpdate(this, skill, Target));
	}

	public static void SkillNameOutOrigin(BattleSystem Info, string Name, bool ally)
	{
		for (int i = 0; i < Info.SkillGroup.transform.childCount; i++)
		{
			Transform child = Info.SkillGroup.transform.GetChild(i);
			child.GetComponent<SmoothMove>().Move(new Vector3(child.localPosition.x, child.localPosition.y + 65f, 0f));
		}
		GameObject gameObject = Misc.UIInst(Info.SkillName);
		gameObject.transform.Find("Text").GetComponent<Text>().text = Name;
		if (ally)
		{
			gameObject.transform.Find("Text").GetComponent<Text>().color = new Color(0.4f, 0.75f, 1f);
		}
	}

	public bool DodgeCheck(SkillParticle SP)
	{
		foreach (Skill_Extended allExtended in SP.SkillData.AllExtendeds)
		{
			if (allExtended.TargetHit(this))
			{
				return false;
			}
		}
		int num = HitPerNum(SP.UseStatus, SP.SkillData, view: false);
		if (SaveManager.NowData.storydata.MainStoryProgress <= 1)
		{
			num = ((!SP.UseStatus.Info.Ally) ? (num - 6) : (num + 6));
		}
		if (num > 100)
		{
			num = 100;
		}
		else if (num < 0)
		{
			num = 0;
		}
		_ = SP.SkillData.MySkill.Effect_Target;
		if ((SP.UseStatus.Info.Ally != Info.Ally || SP.SkillData.TeamAttack) && !SP.SkillData.MySkill.NODOD && SP.SkillData.IsDamage)
		{
			int num2 = RandomManager.RandomInt(this.GetRandomClass().Dodge, 0, 100);
			if (num <= num2)
			{
				return true;
			}
		}
		return false;
	}

	public int HitPerNum(BattleChar User, Skill Skilldata, bool view)
	{
		GDESkillEffectData effect_Target = Skilldata.MySkill.Effect_Target;
		foreach (Buff buff in Buffs)
		{
			if (buff.DontHit)
			{
				return 0;
			}
		}
		if (User != BattleInfo.DummyChar && User != BattleInfo.EnemyTeam.DummyChar)
		{
			if (effect_Target.HIT == 0)
			{
				effect_Target.HIT = 100;
			}
			float num = Misc.PerToNum(User.GetStat.hit, (float)effect_Target.HIT + Skilldata.PlusSkillStat.hit);
			num -= GetStat.dod;
			if (!User.Info.Ally)
			{
				foreach (IP_EnemyHitNumChange item in BattleSystem.instance.IReturn<IP_EnemyHitNumChange>())
				{
					try
					{
						item?.EnemyHitNumChange(User, this, Skilldata, view, ref num);
					}
					catch
					{
					}
				}
			}
			else if (!User.GetStat.HitMaximum)
			{
				if (SaveManager.NowData.GameOptions.Difficulty == 2)
				{
					if (view)
					{
						if (num > 98f)
						{
							num = 98f;
						}
					}
					else if (User.Info.Ally)
					{
						if (num > 100f)
						{
							num = 100f;
						}
					}
					else if (num > 98f)
					{
						num = 98f;
					}
				}
				else if (User.Info.Ally)
				{
					if (num > 100f)
					{
						num = 100f;
					}
				}
				else if (num > 98f)
				{
					num = 98f;
				}
			}
			return (int)num;
		}
		return 100;
	}

	public void Effect(SkillParticle SP, bool Dodge)
	{
		bool flag = false;
		GDESkillEffectData effect_Target = SP.SkillData.MySkill.Effect_Target;
		if (Dodge)
		{
			if (SaveManager.Difficalty == 2 && SP.SkillData.Track)
			{
				flag = true;
				if (SP.LastHit)
				{
					EffectView.TextOutSimple(this, ScriptLocalization.Battle_Keyword.TrackEffect);
				}
				Dodge = false;
			}
			else if (SaveManager.Difficalty != 2 && SP.UseStatus.Info.Ally && !SP.UseStatus.Dummy)
			{
				flag = true;
				if (SP.LastHit)
				{
					EffectView.TextOutSimple(this, ScriptLocalization.Battle_Keyword.TrackEffect);
				}
				Dodge = false;
			}
		}
		if (Dodge && SP.LastHit)
		{
			foreach (IP_SkillMiss_User item in SP.UseStatus.IReturn<IP_SkillMiss_User>())
			{
				item?.MissEffect(this, SP);
			}
			foreach (IP_Dodge item2 in BattleSystem.instance.IReturn<IP_Dodge>())
			{
				item2?.Dodge(this, SP);
			}
			GameObject gameObject = Misc.UIInst(BattleInfo.EffectViewOb);
			if (Info.Ally)
			{
				gameObject.transform.position = GetPos();
			}
			else
			{
				gameObject.transform.position = GetTopPos();
			}
			gameObject.GetComponent<EffectView>().Dodge(Info.Ally);
			if (Info.Ally)
			{
				return;
			}
			List<BuffTag> list = new List<BuffTag>();
			foreach (Skill_Extended allExtended in SP.SkillData.AllExtendeds)
			{
				list.AddRange(allExtended.TargetBuff);
			}
			SkillEffectBuffAdd(effect_Target, list, SP.UseStatus, SP.SkillData);
			return;
		}
		if (SP.UseStatus.Info.Ally != Info.Ally && !Dodge)
		{
			if (!SP.LastHit)
			{
				MasterAudio.PlaySound("SE_Hit");
			}
			CharShake();
			if (SP.NoSlowTimeScale)
			{
				SP.SkillData.NoAttackTimeWait = true;
			}
		}
		if (!SP.LastHit)
		{
			return;
		}
		_ = SP.HitTime.Length;
		float num = SP.SkillData.TargetDamage;
		if (flag)
		{
			num /= 2f;
		}
		if (this is BattleAlly)
		{
			MyTeam.AP += effect_Target.AP;
		}
		bool Cri = RandomManager.RandomPer(this.GetRandomClass().DamageCri, 100, SP.SkillData.GetCriPer(this));
		if (!SP.SkillData.IsDamage && !SP.SkillData.IsHeal)
		{
			Cri = false;
		}
		if (flag)
		{
			Cri = false;
		}
		int num2 = 0;
		foreach (IP_DamageChange_Hit_sumoperation item3 in IReturn<IP_DamageChange_Hit_sumoperation>(SP.SkillData))
		{
			try
			{
				int PlusDamage = 0;
				if (item3 != null)
				{
					item3.DamageChange_Hit_sumoperation(SP.SkillData, (int)num, ref Cri, View: false, ref PlusDamage);
					num2 += PlusDamage;
				}
			}
			catch
			{
			}
		}
		foreach (IP_DamageChange_sumoperation item4 in SP.UseStatus.IReturn<IP_DamageChange_sumoperation>(SP.SkillData))
		{
			try
			{
				int PlusDamage2 = 0;
				if (item4 != null)
				{
					item4.DamageChange_sumoperation(SP.SkillData, this, (int)num, ref Cri, View: false, ref PlusDamage2);
					num2 += PlusDamage2;
				}
			}
			catch
			{
			}
		}
		foreach (IP_DamageChange item5 in SP.UseStatus.IReturn<IP_DamageChange>(SP.SkillData))
		{
			try
			{
				if (item5 != null)
				{
					num = item5.DamageChange(SP.SkillData, this, (int)num, ref Cri, View: false);
				}
			}
			catch
			{
			}
		}
		num += (float)num2;
		if (SP.SkillData.ExtendedFind("Extended_Hein_P") != null)
		{
			for (int i = 0; i < (SP.SkillData.ExtendedFind("Extended_Hein_P") as Extended_Hein_P).PassiveUseNum; i++)
			{
				num /= 2f;
			}
		}
		float num3 = SP.SkillData.TargetHeal;
		if (SP.SkillData.NeverCri)
		{
			Cri = false;
		}
		bool ToHeal = false;
		bool ToPain = false;
		foreach (IP_ChangeDamageState item6 in SP.UseStatus.IReturn<IP_ChangeDamageState>(SP.SkillData))
		{
			item6?.ChangeDamageState(SP, this, (int)num, Cri, ref ToHeal, ref ToPain);
		}
		if (ToHeal)
		{
			num3 += num;
			num = 0f;
		}
		foreach (IP_BeforeHit item7 in IReturn<IP_BeforeHit>())
		{
			try
			{
				item7?.BeforeHit(SP, (int)num, Cri);
			}
			catch
			{
			}
		}
		if (num >= 1f)
		{
			num = Damage(SP.UseStatus, (int)num, Cri, ToPain, NOEFFECT: false, (int)SP.SkillData.PlusSkillStat.Penetration, IgnoreHealingPro: false, SP.SkillData.PlusSkillStat.Weak, SP.SkillData.NoAttackTimeWait);
			if (Cri)
			{
				MasterAudio.PlaySound("SE_CriSound");
				if (SP.UseStatus is BattleAlly && !Dummy)
				{
					BattleInfo.ScriptOut.Text_Cri(SP.UseStatus);
				}
			}
			else
			{
				MasterAudio.PlaySound("SE_Hit");
			}
		}
		foreach (Skill_Extended allExtended2 in SP.SkillData.AllExtendeds)
		{
			try
			{
				allExtended2.BeforeHeal(this, SP, num3, Cri);
			}
			catch
			{
			}
		}
		if (num3 >= 1f)
		{
			num3 = ((!SP.SkillData.TargetChainHeal) ? ((float)Heal(SP.UseStatus, (int)num3, Cri, SP.SkillData.TargetForceHeal)) : ((float)Heal(SP.UseStatus, (int)num3, Cri, Force: false, new ChineHeal())));
		}
		foreach (IP_SkillUse_Target item8 in SP.UseStatus.IReturn<IP_SkillUse_Target>(SP.SkillData))
		{
			try
			{
				item8?.AttackEffect(this, SP, (int)num, Cri);
			}
			catch
			{
			}
		}
		foreach (Skill_Extended allExtended3 in SP.SkillData.AllExtendeds)
		{
			try
			{
				allExtended3.AttackEffectSingle(this, SP, (int)num, (int)num3);
			}
			catch
			{
			}
		}
		foreach (IP_Hit item9 in IReturn<IP_Hit>())
		{
			try
			{
				item9?.Hit(SP, (int)num, Cri);
			}
			catch
			{
			}
		}
		if (Cri)
		{
			foreach (IP_SomeDealCritical item10 in BattleSystem.instance.IReturn<IP_SomeDealCritical>())
			{
				try
				{
					item10?.SomeDealCritical(this, SP, (int)num, (int)num3);
				}
				catch
				{
				}
			}
		}
		List<BuffTag> list2 = new List<BuffTag>();
		foreach (Skill_Extended allExtended4 in SP.SkillData.AllExtendeds)
		{
			list2.AddRange(allExtended4.TargetBuff);
		}
		SkillEffectBuffAdd(effect_Target, list2, SP.UseStatus, SP.SkillData);
	}

	public void SkillEffectBuffAdd(GDESkillEffectData SED, List<BuffTag> PlusBuffs, BattleChar User, Skill UseSkill)
	{
		List<BuffTag> list = Buff.BuffsSort(SED, PlusBuffs);
		BuffCheck.Lastbuff = "";
		foreach (BuffTag item in list)
		{
			if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				item.PlusTagPer += (int)UseSkill.PlusSkillStat.HIT_CC;
			}
			else if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				item.PlusTagPer += (int)UseSkill.PlusSkillStat.HIT_DEBUFF;
			}
			else if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				item.PlusTagPer += (int)UseSkill.PlusSkillStat.HIT_DOT;
			}
			BuffAdd(item.BuffData.Key, User, item.BuffData.Hide, item.PlusTagPer);
		}
	}

	public virtual void CharShake()
	{
	}

	public bool GetCri(int Plus)
	{
		return RandomManager.RandomPer(this.GetRandomClass().DamageCri, 100, (int)GetStat.cri + Plus);
	}

	public bool GetCri()
	{
		return RandomManager.RandomPer(this.GetRandomClass().DamageCri, 100, (int)GetStat.cri);
	}

	public bool GetCri(BattleChar Target)
	{
		return RandomManager.RandomPer(this.GetRandomClass().DamageCri, 100, (int)GetStat.cri + Target.GetStat.crihit);
	}

	public void SelfEffect(Skill skill)
	{
		foreach (IP_SkillUse_User_After item in IReturn<IP_SkillUse_User_After>(skill))
		{
			try
			{
				item?.SkillUseAfter(skill);
			}
			catch
			{
			}
		}
		if (skill == null)
		{
			return;
		}
		List<BuffTag> list = new List<BuffTag>();
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			list.AddRange(allExtended.SelfBuff);
		}
		SkillEffectBuffAdd(skill.MySkill.Effect_Self, list, this, skill);
		if (this is BattleAlly)
		{
			MyTeam.AP += skill.MySkill.Effect_Self.AP;
		}
	}

	public void Blur()
	{
		Vector2 vector = base.transform.position;
		base.transform.SetParent(GameObject.Find("BackGroundCanvas").transform);
		base.transform.position = vector;
		bluring = true;
	}

	public static int CalculationResult(float Stat, int skiilper, int baseStat)
	{
		return (int)((float)(int)Misc.PerToNum(Stat, skiilper) + (float)baseStat);
	}

	public virtual void TurnEnd()
	{
	}

	public virtual void BlurCancel()
	{
	}

	public virtual void Dead(bool notdeadeffect = false, bool NoTimeSlow = false)
	{
		if (Info.KeyData == GDEItemKeys.Enemy_ProgramMaster2 || IsDead)
		{
			return;
		}
		if (!notdeadeffect)
		{
			try
			{
				foreach (IP_Dead item in IReturn<IP_Dead>())
				{
					item?.Dead();
				}
			}
			catch
			{
			}
		}
		for (int i = 0; i < BattleSystem.instance.CastSkills.Count; i++)
		{
			if (BattleSystem.instance.CastSkills[i].Usestate == this)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.CastSkills[i]);
				BattleSystem.instance.CastSkills.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < BattleSystem.instance.SaveSkill.Count; j++)
		{
			if (BattleSystem.instance.SaveSkill[j].Usestate == this)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.SaveSkill[j]);
				BattleSystem.instance.SaveSkill.RemoveAt(j);
				j--;
			}
		}
		BattleSystem.instance.ActWindow.CastingWaste(this);
		if (Info.Ally)
		{
			MasterAudio.PlaySound("DeathAlly");
		}
		Recovery = 0;
		if (Info.Hp >= 0)
		{
			Info.Hp = 0;
		}
		if (Info.KeyData == GDEItemKeys.Character_Phoenix && !BattleSystem.instance.EnemyTeam.AliveChars.Any((BattleChar battleChar) => battleChar.Info.KeyData == GDEItemKeys.Enemy_ProgramMaster2 || battleChar.Info.KeyData == GDEItemKeys.Enemy_ProgramMaster))
		{
			StartCoroutine(BattleText.InstBattleTextAlly_Co(GetTopPos(), Info.GetData.Text_Character[13]));
		}
		IsDead = true;
		if (notdeadeffect)
		{
			return;
		}
		foreach (IP_DeadAfter item2 in IReturn<IP_DeadAfter>())
		{
			item2?.DeadAfter();
		}
		foreach (IP_SomeOneDead item3 in BattleSystem.instance.IReturn<IP_SomeOneDead>())
		{
			item3?.SomeOneDead(this);
		}
	}

	public virtual void DestroyObject()
	{
	}

	public virtual void ParticleOut(Skill skill, List<BattleChar> Target)
	{
		if (skill.MySkill.KeyID == "")
		{
			skill.MySkill.KeyID = skill.MySkill.Key;
		}
	}

	public virtual void ParticleOut(Skill MainSkill, Skill skill, List<BattleChar> Target)
	{
		foreach (IP_PlushitMainskill item in MainSkill.IReturn<IP_PlushitMainskill>())
		{
			item?.PlushitMain(skill, Target[0]);
		}
		ParticleOut(skill, Target);
	}

	public virtual void ParticleOut(Skill skill, BattleChar Target)
	{
		if (!(Target == null) && !Target.IsDead)
		{
			List<BattleChar> list = new List<BattleChar>();
			list.Add(Target);
			ParticleOut(skill, list);
		}
	}

	public virtual void ParticleOut(Skill MainSkill, Skill skill, BattleChar Target)
	{
		if (Target == null || Target.IsDead)
		{
			return;
		}
		foreach (IP_PlushitMainskill item in MainSkill.IReturn<IP_PlushitMainskill>())
		{
			item?.PlushitMain(skill, Target);
		}
		ParticleOut(skill, Target);
	}

	public void ParticleOutEnd(Skill skill, List<BattleChar> Target, Vector3 Allhitpos)
	{
		foreach (IP_ParticleOut_Before item in IReturn<IP_ParticleOut_Before>(skill))
		{
			item?.ParticleOut_Before(skill, Target);
		}
		List<Skill_Extended> list = new List<Skill_Extended>();
		list.AddRange(skill.AllExtendeds);
		string text = null;
		foreach (Skill_Extended item2 in list)
		{
			try
			{
				if (item2.UseSubParticlepath() != null)
				{
					text = item2.UseSubParticlepath();
				}
			}
			catch
			{
			}
		}
		if (text == null)
		{
			text = skill.MySkill.Particle_Path;
			string vFXChangePath = CharacterSkinData.GetVFXChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID);
			if (!vFXChangePath.IsEmpty())
			{
				text = vFXChangePath;
			}
		}
		if (!string.IsNullOrEmpty(skill.UseOtherParticle_Path))
		{
			text = skill.UseOtherParticle_Path;
		}
		int num = 0;
		foreach (BattleChar item3 in Target)
		{
			SkillParticle skillParticle = AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Character)?.GetComponent<SkillParticle>();
			if (skillParticle == null)
			{
				skillParticle = AddressableLoadManager.Instantiate("Particle/impact", AddressableLoadManager.ManageType.Character).GetComponent<SkillParticle>();
			}
			if (num >= 1 && skillParticle.IsSpacialCG)
			{
				foreach (GameObject item4 in skillParticle.SpacialCGMainCharacter)
				{
					UnityEngine.Object.Destroy(item4);
				}
				skillParticle.IsUsingMainCam = false;
				if (skillParticle.UsingMainCamPos != null)
				{
					UnityEngine.Object.Destroy(skillParticle.UsingMainCamPos);
				}
				Camera[] componentsInChildren = skillParticle.transform.GetComponentsInChildren<Camera>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					UnityEngine.Object.Destroy(componentsInChildren[i].gameObject);
				}
				Light[] componentsInChildren2 = skillParticle.transform.GetComponentsInChildren<Light>(includeInactive: true);
				for (int i = 0; i < componentsInChildren2.Length; i++)
				{
					UnityEngine.Object.Destroy(componentsInChildren2[i].gameObject);
				}
			}
			skillParticle.ParticleName = text;
			if (item3 != null)
			{
				if (skillParticle.AllHitForce || (skillParticle.AllHit && Target.Count != 1))
				{
					skillParticle.ALLTARGET = Target;
					skillParticle.init(skill, this, Target);
					if (!skillParticle.SpacialCG_NoChangePosition)
					{
						skillParticle.transform.position = Allhitpos;
					}
					if (skillParticle.GroundOut && !item3.Info.Ally && !skillParticle.SpacialCG_NoChangePosition)
					{
						skillParticle.transform.position = new Vector3(skillParticle.transform.position.x, 0.1f, skillParticle.transform.position.z);
					}
					break;
				}
				skillParticle.ALLTARGET = Target;
				skillParticle.init(skill, this, item3);
				if (item3.Info.Ally)
				{
					if (!skillParticle.SpacialCG_NoChangePosition)
					{
						skillParticle.transform.position = item3.GetPos();
					}
				}
				else if (!skillParticle.SpacialCG_NoChangePosition)
				{
					skillParticle.transform.position = item3.GetTopPos();
				}
				if (skillParticle.GroundOut && !item3.Info.Ally)
				{
					if (!skillParticle.SpacialCG_NoChangePosition)
					{
						skillParticle.transform.position = new Vector3(skillParticle.transform.position.x, 0.1f, skillParticle.transform.position.z);
					}
				}
				else if (skillParticle.HeadOut && item3 is BattleEnemy && !skillParticle.SpacialCG_NoChangePosition)
				{
					skillParticle.transform.position = (item3 as BattleEnemy).MyUIObject.custom.Head.position;
				}
			}
			num++;
		}
		foreach (IP_ParticleOut_After item5 in IReturn<IP_ParticleOut_After>(skill))
		{
			if (item5 != null)
			{
				BattleSystem.DelayInput(item5.ParticleOut_After(skill, Target));
			}
		}
		foreach (IP_ParticleOut_After_Global item6 in BattleSystem.instance.IReturn<IP_ParticleOut_After_Global>())
		{
			if (item6 != null)
			{
				BattleSystem.DelayInput(item6.ParticleOut_After_Global(skill, Target));
			}
		}
	}

	public Buff BuffAdd(string key, BattleChar UseState, bool hide = false, int PlusTagPer = 0, bool debuffnonuser = false, int RemainTime = -1, bool StringHide = false)
	{
		int frameCount = Time.frameCount;
		bool flag = false;
		if (BuffCheck.Lastbuff == key && BuffCheck.TimeSeed == frameCount)
		{
			if (BuffCheck.PlusResist)
			{
				return null;
			}
			if (!BuffCheck.IsAdd)
			{
				if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_ToothBottle) != null)
				{
					(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_ToothBottle).ItemScript as ToothBottle).BuffAddFunc(key, UseState, this, RemainTime);
				}
				return null;
			}
			flag = true;
		}
		else
		{
			BuffCheck.PlusResist = false;
		}
		if (BattleSystem.instance != null && IsDead)
		{
			return null;
		}
		if (key == "null")
		{
			return null;
		}
		GDEBuffData gDEBuffData = new GDEBuffData(key);
		Buff buff = Buff.DataToBuff(gDEBuffData, this, UseState, RemainTime);
		if (hide || gDEBuffData.Hide)
		{
			buff.IsHide = true;
		}
		if (RemainTime != -1)
		{
			buff.LifeTime = RemainTime;
		}
		if (gDEBuffData.BuffTag != null && gDEBuffData.BuffTag.Key != "" && gDEBuffData.BuffTag.Key != "null" && gDEBuffData.Debuff)
		{
			if (!(BattleSystem.instance == null) && BuffFind(GDEItemKeys.Buff_B_Blockdebuff))
			{
				BuffReturn(GDEItemKeys.Buff_B_Blockdebuff).SelfStackDestroy();
				SimpleTextOut(ScriptLocalization.UI_Battle.DebuffGuard);
				return null;
			}
			LastBuffRsisCheck lastBuffRsisCheck = new LastBuffRsisCheck();
			lastBuffRsisCheck.TimeSeed = Time.frameCount;
			lastBuffRsisCheck.Lastbuff = key;
			if (!flag)
			{
				int num = 0;
				if (gDEBuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
				{
					if (RandomManager.RandomPer(Per: debuffnonuser ? (gDEBuffData.TagPer + PlusTagPer - (int)GetStat.RES_CC) : ((int)(UseState.GetStat.HIT_CC + (float)gDEBuffData.TagPer + (float)PlusTagPer) - (int)GetStat.RES_CC), randomClass: UseState.GetRandomClass().DebuffHit, MaxPer: 100))
					{
						lastBuffRsisCheck.IsAdd = true;
					}
					else
					{
						if (BattleSystem.instance != null)
						{
							BattleSystem.DelayInputAfter(BattleSystem.instance.DebuffResist(buff));
						}
						else
						{
							Info.TextOut(buff.BuffData.Name + " " + ScriptLocalization.UI_Battle.DebuffResist);
						}
						lastBuffRsisCheck.IsAdd = false;
					}
				}
				if (gDEBuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
				{
					if (RandomManager.RandomPer(Per: debuffnonuser ? (gDEBuffData.TagPer + PlusTagPer - (int)GetStat.RES_DEBUFF) : ((int)(UseState.GetStat.HIT_DEBUFF + (float)gDEBuffData.TagPer + (float)PlusTagPer) - (int)GetStat.RES_DEBUFF), randomClass: UseState.GetRandomClass().DebuffHit, MaxPer: 100))
					{
						lastBuffRsisCheck.IsAdd = true;
					}
					else
					{
						if (BattleSystem.instance != null)
						{
							BattleSystem.DelayInputAfter(BattleSystem.instance.DebuffResist(buff));
						}
						else
						{
							Info.TextOut(buff.BuffData.Name + " " + ScriptLocalization.UI_Battle.DebuffResist);
						}
						lastBuffRsisCheck.IsAdd = false;
					}
				}
				if (gDEBuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
				{
					if (RandomManager.RandomPer(Per: debuffnonuser ? (gDEBuffData.TagPer + PlusTagPer - (int)GetStat.RES_DOT) : ((int)(UseState.GetStat.HIT_DOT + (float)gDEBuffData.TagPer + (float)PlusTagPer) - (int)GetStat.RES_DOT), randomClass: UseState.GetRandomClass().DebuffHit, MaxPer: 100))
					{
						lastBuffRsisCheck.IsAdd = true;
					}
					else
					{
						if (BattleSystem.instance != null)
						{
							BattleSystem.DelayInputAfter(BattleSystem.instance.DebuffResist(buff));
						}
						else
						{
							Info.TextOut(buff.BuffData.Name + " " + ScriptLocalization.UI_Battle.DebuffResist);
						}
						lastBuffRsisCheck.IsAdd = false;
					}
				}
				BuffCheck = lastBuffRsisCheck;
				if (!(BattleSystem.instance == null))
				{
					if (!lastBuffRsisCheck.IsAdd)
					{
						if (buff is IP_DebuffResist iP_DebuffResist)
						{
							iP_DebuffResist.Resist();
						}
						return null;
					}
					if (Info.Ally && MyTeam.LucyChar.BuffFind(GDEItemKeys.Buff_B_Joey_4_T_1, destroyOn: true))
					{
						BuffCheck.PlusResist = true;
						foreach (BattleChar item in MyTeam.AliveChars_Vanish)
						{
							item.BuffCheck = BuffCheck;
						}
						MyTeam.LucyChar.BuffReturn(GDEItemKeys.Buff_B_Joey_4_T_1).SelfStackDestroy();
						SimpleTextOut(ScriptLocalization.UI_Battle.DebuffGuard);
						return null;
					}
				}
			}
		}
		if (BattleSystem.instance != null)
		{
			Info.ForceGetStat();
			foreach (IP_BuffAdd item2 in BattleSystem.instance.IReturn<IP_BuffAdd>())
			{
				item2?.Buffadded(UseState, this, buff);
			}
		}
		List<Buff> list = new List<Buff>();
		list.AddRange(Buffs);
		list.AddRange(Info.Buffs_Field);
		foreach (Buff item3 in list)
		{
			if (item3.DestroyBuff || !(item3.BuffData.Key == gDEBuffData.Key))
			{
				continue;
			}
			int num2 = gDEBuffData.MaxStack;
			if (gDEBuffData.MaxStack <= 0)
			{
				num2 = 1;
			}
			if (item3.StackNum >= num2)
			{
				bool flag2 = false;
				if (RemainTime != -1)
				{
					for (int num3 = 0; num3 < item3.StackInfo.Count; num3++)
					{
						if (RemainTime > item3.StackInfo[num3].RemainTime)
						{
							item3.StackInfo.RemoveAt(num3);
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					item3.StackInfo.RemoveAt(0);
				}
			}
			StackBuff stackBuff = new StackBuff();
			if (RemainTime != -1)
			{
				stackBuff.RemainTime = RemainTime;
			}
			else
			{
				stackBuff.RemainTime = (int)gDEBuffData.LifeTime;
			}
			stackBuff.UseState = UseState;
			item3.StackInfo.Add(stackBuff);
			item3.FirstTurn = false;
			item3.EffectOut = false;
			item3.Init();
			if (BattleSystem.instance != null)
			{
				if (!item3.IsHide && StringHide)
				{
					BattleSystem.DelayInputAfter(BattleSystem.instance.BuffAddDelay(item3, Text: false));
				}
				else if (!item3.IsHide)
				{
					BattleSystem.DelayInputAfter(BattleSystem.instance.BuffAddDelay(item3, Text: true));
				}
			}
			if (item3 is IP_Awake iP_Awake)
			{
				iP_Awake.Awake();
			}
			if (BattleSystem.instance != null)
			{
				foreach (IP_BuffAddAfter item4 in BattleSystem.instance.IReturn<IP_BuffAddAfter>())
				{
					item4?.BuffaddedAfter(UseState, this, item3, stackBuff);
				}
			}
			return item3;
		}
		BuffAddDelay(buff, StringHide);
		StackBuff stackBuff2 = buff.StackInfo[0];
		if (BattleSystem.instance != null)
		{
			foreach (IP_BuffAddAfter item5 in BattleSystem.instance.IReturn<IP_BuffAddAfter>())
			{
				item5?.BuffaddedAfter(UseState, this, buff, stackBuff2);
			}
		}
		Info.GetStatUpdate();
		return buff;
	}

	public void BuffAddDelay(Buff TempBuff, bool StringHide)
	{
		TempBuff.Set();
		if (!TempBuff.BuffData.IsFieldBuff)
		{
			Buffs.Add(TempBuff);
		}
		else
		{
			if (BattleSystem.instance != null)
			{
				Buffs.Add(TempBuff);
			}
			Info.Buffs_Field.Add(TempBuff);
		}
		if (BattleSystem.instance != null)
		{
			if (!TempBuff.IsHide && StringHide)
			{
				BattleSystem.DelayInputAfter(BattleSystem.instance.BuffAddDelay(TempBuff, Text: false));
			}
			else if (!TempBuff.IsHide)
			{
				BattleSystem.DelayInputAfter(BattleSystem.instance.BuffAddDelay(TempBuff, Text: true));
			}
			if (TempBuff.PartyBarrierHP >= 1)
			{
				BattleSystem.instance.AllyTeam.partybarrier.BarrierTextUpadte();
			}
		}
		TempBuff.BuffOneAwake();
		if (TempBuff is IP_Awake iP_Awake)
		{
			iP_Awake.Awake();
		}
	}

	public void SimpleTextOut(string Text)
	{
		GameObject gameObject = Misc.UIInst(BattleInfo.EffectViewOb);
		if (Info.Ally)
		{
			gameObject.transform.position = GetPos();
		}
		else
		{
			gameObject.transform.position = GetTopPos();
		}
		gameObject.GetComponent<EffectView>().TextOut(Info.Ally, Text);
	}

	public bool BuffFind(string key, bool destroyOn = false)
	{
		if (key == "Taunt")
		{
			foreach (Buff buff in Buffs)
			{
				if ((!buff.DestroyBuff || destroyOn) && buff is B_Taunt)
				{
					return true;
				}
			}
			return false;
		}
		if (key == "null")
		{
			return false;
		}
		GDEBuffData gDEBuffData = new GDEBuffData(key);
		foreach (Buff buff2 in Buffs)
		{
			if (buff2.BuffData.Key == gDEBuffData.Key && (!buff2.DestroyBuff || destroyOn))
			{
				return true;
			}
		}
		return false;
	}

	public bool BuffScriptFind(string key, bool IgnoreDestroyDelay = false)
	{
		if (key == "null")
		{
			return false;
		}
		foreach (Buff buff in Buffs)
		{
			if (buff.BuffData.ClassName == key)
			{
				if (IgnoreDestroyDelay)
				{
					return true;
				}
				if (!buff.DestroyBuff)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Buff BuffScriptReturn(string key)
	{
		if (key == "null")
		{
			return null;
		}
		foreach (Buff buff in Buffs)
		{
			if (buff.BuffData.ClassName == key && !buff.DestroyBuff)
			{
				return buff;
			}
		}
		return null;
	}

	public Buff BuffReturn(string key, bool destroyOn = false)
	{
		if (key == "Taunt")
		{
			foreach (Buff buff in Buffs)
			{
				if ((!buff.DestroyBuff || destroyOn) && buff is B_Taunt)
				{
					return buff;
				}
			}
			return null;
		}
		if (key == "null")
		{
			return null;
		}
		GDEBuffData gDEBuffData = new GDEBuffData(key);
		foreach (Buff buff2 in Buffs)
		{
			if (buff2.BuffData.Key == gDEBuffData.Key && (!buff2.DestroyBuff || destroyOn))
			{
				return buff2;
			}
		}
		return null;
	}

	public void BuffRemove(string key, bool ForceRemove = false)
	{
		if (key == "null")
		{
			return;
		}
		for (int i = 0; i < Buffs.Count; i++)
		{
			if (Buffs[i].BuffData.Key == key && (ForceRemove || !Buffs[i].CantDisable) && !Buffs[i].DestroyBuff)
			{
				Buffs[i].SelfDestroy();
				i--;
			}
		}
		Info.GetStatUpdate();
	}

	public virtual void Click()
	{
		if (BattleInfo.ActWindow.On)
		{
			TargetLook();
		}
		if (!BattleInfo.TargetSelecting)
		{
			return;
		}
		foreach (Skill_Extended allExtended in BattleSystem.instance.SelectedSkill.AllExtendeds)
		{
			if (!allExtended.Special_TargetSelectClick(this))
			{
				return;
			}
		}
		BattleInfo.SkillTargetAdd(this);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyList);
		list.Reverse();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == this && !Info.Ally)
			{
				BattleSystem.instance.PadTargetIndex = i;
				break;
			}
		}
	}

	public void Click_EventData(BaseEventData data = null)
	{
		PointerEventData pointerEventData = null;
		if (data != null)
		{
			pointerEventData = data as PointerEventData;
		}
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			Click();
		}
	}

	public virtual void RightMove()
	{
	}

	public virtual void LeftMove()
	{
	}

	public virtual void PointerEnter()
	{
		if (!(BattleSystem.instance != null) || !BattleSystem.instance.TargetSelecting || !BattleSystem.IsSelect(this, BattleSystem.instance.SelectedSkill))
		{
			return;
		}
		if (TargetSelects.OneSelect != null)
		{
			TargetSelects.OneSelect.NewPos(GetTopPos(), Info.Ally, this);
			TargetLook();
			BattleSystem.instance.EnemyTeam.UpdateEnemyList();
			foreach (Skill_Extended allExtended in BattleSystem.instance.SelectedSkill.AllExtendeds)
			{
				allExtended.Special_PointerEnter(this);
			}
		}
		else
		{
			TargetLook();
			BattleSystem.instance.EnemyTeam.UpdateEnemyList();
			foreach (Skill_Extended allExtended2 in BattleSystem.instance.SelectedSkill.AllExtendeds)
			{
				allExtended2.Special_PointerEnter(this);
			}
		}
		if (!Info.Ally && !BattleSystem.instance.SelectedSkill.Master.Dummy)
		{
			BattleInfo.ActWindow.STT.InputInfo(this, BattleSystem.instance.SelectedSkill);
		}
	}

	public void UseSkillCast(CastingSkill skill, List<BattleChar> Target)
	{
		UseSkill(skill.skill, Target);
	}

	public virtual void TargetLook()
	{
	}

	public virtual void TargetLookTop()
	{
	}

	public virtual void NewTurn()
	{
	}

	public void HPToZero()
	{
		if (!(BattleSystem.instance != null) || HP < 0)
		{
			return;
		}
		foreach (IP_HPZero item in IReturn<IP_HPZero>())
		{
			item?.HPZero();
		}
		HP = 0;
	}
}
