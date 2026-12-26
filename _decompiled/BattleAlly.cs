using System.Collections.Generic;
using Curse;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class BattleAlly : BattleChar
{
	public Transform TopPos;

	public Animator WindowAni;

	public Skill BasicSkill;

	public Transform BuffEffectLayer_1;

	public Transform BuffEffectLayer_2;

	public Transform BuffEffectLayer_3;

	public Animator AniStrangth;

	public Image HPMin;

	public GameObject HPBarTooltip;

	public BasicSkill MyBasicSkill;

	public Animator[] OverloadAni;

	public GameObject OverBack;

	public GameObject BarrierBack;

	public GameObject TargetSelectEffect;

	public int BeforeAggro;

	public int lateupdate;

	public bool DeadCheck;

	private int lastHP = -1;

	private int lastMaxHP = -1;

	public override int Overload
	{
		get
		{
			if (BattleSystem.instance == null)
			{
				return 0;
			}
			return base.Overload;
		}
		set
		{
			if (Dummy)
			{
				_Overload = 0;
				return;
			}
			_Overload = value;
			if (_Overload >= 3)
			{
				_Overload = 3;
			}
			if (!base.IsLucyNoC)
			{
				for (int i = 0; i < 3; i++)
				{
					OverloadAni[i].SetBool("On", value: false);
				}
				for (int j = 0; j < _Overload; j++)
				{
					OverloadAni[j].SetBool("On", value: true);
				}
			}
		}
	}

	public override BattleChar MyLeftCharReturn()
	{
		if (BattleSystem.instance.AllyList.Count == 1)
		{
			return base.MyRightCharReturn();
		}
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i] == this)
			{
				num = i;
			}
		}
		List<BattleAlly> allyList = BattleSystem.instance.AllyList;
		if (num != 0)
		{
			return allyList[num - 1];
		}
		return allyList[BattleSystem.instance.AllyTeam.AliveChars.Count - 1];
	}

	public override BattleChar MyRightCharReturn()
	{
		if (BattleSystem.instance.AllyList.Count == 1)
		{
			return base.MyRightCharReturn();
		}
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i] == this)
			{
				num = i;
			}
		}
		List<BattleAlly> allyList = BattleSystem.instance.AllyList;
		if (allyList.Count > num + 1)
		{
			return allyList[num + 1];
		}
		return allyList[0];
	}

	public void init(GDECharacterData Data, BattleSystem system)
	{
		Info.Set_AllyData(Data);
		Init2(Data, system);
	}

	public void init(Character Data, BattleSystem system)
	{
		Info = Data;
		GDECharacterData data = new GDECharacterData(Data.KeyData);
		Init2(data, system);
	}

	private void Init2(GDECharacterData Data, BattleSystem system)
	{
		BattleRandom.CreateRandomClass(this);
		Skills = Skill.CharToSkills(this, system.AllyTeam);
		BasicSkill = Info.BasicSkill.CreateSkill(this, system.AllyTeam);
		BattleInfo = system;
		string text = "";
		text = ((CharacterSkinData.SkinCheck(Data.Key) && !PlayData.StoryPart && !PlayData.IsSkip) ? CharacterSkinData.GetSkinData(Data.Key).FaceSprite_Path : ((string.IsNullOrEmpty(Data.Face_NoGlass_Path) || !SaveManager.NowData.GameOptions.DeleteGlasses) ? Data.face_Path : Data.Face_NoGlass_Path));
		AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, UI.CharImage.GetComponent<Image>());
		AddressableLoadManager.BattleAllyAssetLoad(this, AddressableLoadManager.ManageType.Character);
		UI.Charshader.init();
		Recovery = Info.Hp;
		AwakeChar();
		BeforeAggro = base.GetStat.AggroPer;
		UIUpdate();
		BattleInfo.AllyTeam.Chars.Add(this);
	}

	public override Vector3 GetPos()
	{
		return base.transform.position;
	}

	public override void BattleUpdate()
	{
		base.BattleUpdate();
	}

	public override Vector3 GetTopPos()
	{
		return TopPos.position;
	}

	public override void UIUpdate()
	{
		base.UIUpdate();
		int hp = Info.Hp;
		int maxhp = base.GetStat.maxhp;
		if (hp != lastHP || maxhp != lastMaxHP)
		{
			UI.HPText.text = hp + "/" + maxhp;
			lastHP = hp;
			lastMaxHP = maxhp;
		}
		if (Overload > 0)
		{
			if (!OverBack.activeInHierarchy)
			{
				OverBack.SetActive(value: true);
			}
			if (UI.BarrierTextObj.activeSelf)
			{
				UI.BarrierTextObj.GetComponent<Animator>().Play("BarrierUp");
			}
		}
		else
		{
			if (OverBack.activeInHierarchy)
			{
				OverBack.SetActive(value: false);
			}
			if (UI.BarrierTextObj.activeSelf)
			{
				UI.BarrierTextObj.GetComponent<Animator>().Play("BarrierDown");
			}
		}
		bool flag = base.BarrierHP > 0 && UI.BarrierTextObj != null;
		if (flag != UI.BarrierTextObj.activeSelf)
		{
			UI.BarrierTextObj.SetActive(flag);
			BarrierBack.SetActive(flag);
		}
		if (flag)
		{
			UI.BarrierText.text = base.BarrierHP.ToString();
		}
		int num = base.GetStat.maxhp;
		if (num < base.HP)
		{
			num = base.HP;
			UI.HP_Image.fillAmount = Misc.NumToPer(num, Info.Hp) / 100f;
		}
		HPMin.fillAmount = Misc.NumToPer(num, Recovery) / 100f;
		if (base.IsDead)
		{
			UI.CharImage_Image.color = Color.gray;
			AniStrangth.SetBool("On", value: false);
		}
		else if (base.GetStat.Strength)
		{
			AniStrangth.SetBool("On", value: true);
		}
		else
		{
			AniStrangth.SetBool("On", value: false);
		}
		UI.CharAni.SetBool("Dead", base.IsDead);
		lateupdate++;
		if (lateupdate >= 10)
		{
			lateupdate = 0;
			if (BattleInfo.TargetSelecting)
			{
				HPBarTooltip.SetActive(value: false);
			}
			else
			{
				HPBarTooltip.SetActive(value: true);
			}
			BuffUIUpdate();
		}
		bool flag2 = BattleSystem.instance != null && BattleSystem.instance.TargetSelecting && BattleSystem.IsSelect(this, BattleSystem.instance.SelectedSkill);
		if (flag2 != TargetSelectEffect.activeSelf)
		{
			TargetSelectEffect.SetActive(flag2);
		}
		bool flag3 = !GamepadManager.IsPad || GamepadManager.IsCursorMode;
		if (flag3 != HPBarTooltip.activeSelf)
		{
			HPBarTooltip.SetActive(flag3);
		}
	}

	public void BuffUIUpdate()
	{
		if (BattleSystem.instance != null && BeforeAggro != base.GetStat.AggroPer)
		{
			if (BeforeAggro + 21 < base.GetStat.AggroPer || BeforeAggro - 21 > base.GetStat.AggroPer)
			{
				bool aggroDown = false;
				if (BeforeAggro > base.GetStat.AggroPer)
				{
					aggroDown = true;
				}
				foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
				{
					Buff.TauntSkill(enemy, this, aggroDown);
				}
			}
			BeforeAggro = base.GetStat.AggroPer;
		}
		List<BuffObject> list = new List<BuffObject>();
		BuffObject[] componentsInChildren = UI.BuffLayOut.GetComponentsInChildren<BuffObject>();
		foreach (BuffObject buffObject in componentsInChildren)
		{
			if (buffObject.MyBuff.DestroyBuff)
			{
				list.Add(buffObject);
			}
		}
		foreach (BuffObject item in list)
		{
			Object.Destroy(item);
		}
		foreach (Buff item2 in Info.Buffs_Field)
		{
			bool flag = false;
			foreach (Buff buff in Buffs)
			{
				if (buff == item2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				item2.BChar = this;
				item2.Set();
				Buffs.Add(item2);
			}
		}
	}

	public override int Damage(BattleChar User, int Dmg, bool Cri, bool Pain = false, bool NOEFFECT = false, int PlusPenetration = 0, bool IgnorehealPro = false, bool HealingPro = false, bool OnlyUnscaleTime = false)
	{
		if (Dummy || base.IsLucyNoC)
		{
			return 0;
		}
		Dmg = base.Damage(User, Dmg, Cri, Pain, NOEFFECT, PlusPenetration, IgnorehealPro, HealingPro, OnlyUnscaleTime);
		int num = 0;
		if (Cri)
		{
			num = 10;
		}
		if (!NOEFFECT)
		{
			UI.CharShake.ShakeEndbled(10 + num, 10 + num, 15);
			Camera.main.GetComponent<Shake>().ShakeEndbled(15 + num, 10 + num, 10);
			UI.CharAni.Play("HitFlash");
			if (Dmg >= 1)
			{
				if (Recovery <= 0)
				{
					BattleInfo.timescale.DeadelyHit();
					UI.CharShake.ShakeEndbled(30f, 30f, 36);
					Camera.main.GetComponent<Shake>().ShakeEndbled(40f, 20f, 40);
				}
				else if (!OnlyUnscaleTime)
				{
					if (Cri || Info.Hp <= 0)
					{
						BattleInfo.timescale.DeadelyHit();
					}
					else
					{
						BattleInfo.timescale.HitAlly();
					}
				}
			}
		}
		return Dmg;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		DeadCheck = false;
	}

	public override int Heal(BattleChar User, float Hel, bool Cri, bool force = false, ChineHeal chineHeal = null)
	{
		return base.Heal(User, Hel, Cri, force, chineHeal);
	}

	public override void CharShake()
	{
		UI.CharShake.ShakeEndbled(10f, 10f, 15);
	}

	public void SkillTurnOnes()
	{
		TurnFlag = true;
	}

	public override void UseSkill(Skill skill, List<BattleChar> Target)
	{
		if (Info.Curses.Find((EquipCurse a) => a is Curse_confusion) != null && RandomManager.RandomPer(this.GetRandomClass().Main, 100, 66))
		{
			int num = 0;
			do
			{
				num++;
				BattleChar target = BattleSystem.instance.GetGlobalChar().Random(this.GetRandomClass().Target);
				if (BattleSystem.IsSelect(target, skill))
				{
					Target = BattleInfo.SkillTargetReturn(skill, target);
					break;
				}
			}
			while (num < 100);
			GameObject gameObject = Misc.UIInst(BattleInfo.EffectViewOb);
			if (Info.Ally)
			{
				gameObject.transform.position = GetPos();
			}
			else
			{
				gameObject.transform.position = GetTopPos();
			}
			gameObject.GetComponent<EffectView>().TextOut(Info.Ally, " " + ScriptLocalization.System_Curse.Confu_Text);
		}
		UseSkillAfter(skill);
		if (Info.Passive is P_Phoenix && (Info.Passive as P_Phoenix).PhoenixPassiveDontAct(skill))
		{
			BattleSystem.DelayInput((Info.Passive as P_Phoenix).PhoenixDontAct());
			return;
		}
		base.UseSkill(skill, Target);
		ParticleOut(skill, Target);
	}

	public override void UseSkill(Skill skill, List<Skill> Target)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (Target != null)
			{
				try
				{
					allExtended.SkillTargetSingle(Target);
				}
				catch
				{
				}
			}
		}
		UseSkillAfter(skill);
		base.UseSkill(skill);
		SelfEffect(skill);
	}

	public void UseSkillAfter(Skill skill)
	{
		if (skill.UsedApNum < 0)
		{
			skill.UsedApNum = 0;
		}
		int usedApNum = skill.UsedApNum;
		if (!skill.FreeUse)
		{
			if (!skill.IsNowCasting)
			{
				MyTeam.AP -= usedApNum;
			}
			if (SaveManager.NowData.GameOptions.Difficulty == 1 && IsLucy && !skill.IsNowCasting)
			{
				Overload++;
			}
			if (!skill.NotCount && !skill.IsNowCasting)
			{
				ActionCount--;
				MyTeam.TurnActionNum++;
				if (SaveManager.NowData.GameOptions.Difficulty != 1)
				{
					Overload++;
				}
			}
			if (skill.BasicSkill && !skill.IsNowCasting)
			{
				MyBasicSkill.ThisSkillUse = true;
				foreach (Skill_Extended allExtended in MyBasicSkill.buttonData.AllExtendeds)
				{
					if (allExtended.SkillParticleLive != null)
					{
						Object.Destroy(allExtended.SkillParticleLive);
					}
				}
				if (SaveManager.Difficalty == 2)
				{
					MyBasicSkill.CoolDownNum = 2;
					if (MyBasicSkill.buttonData.BasicOption)
					{
						MyBasicSkill.CoolDownNum--;
					}
				}
				if (MyBasicSkill.buttonData.BasicOption)
				{
					MyBasicSkill.InActive = true;
				}
				else
				{
					for (int i = 0; i < MyTeam.Chars.Count; i++)
					{
						BattleAlly battleAlly = MyTeam.Chars[i] as BattleAlly;
						if (!battleAlly.IsDead && battleAlly.MyBasicSkill != null && !battleAlly.MyBasicSkill.buttonData.BasicOption)
						{
							battleAlly.MyBasicSkill.InActive = true;
						}
					}
				}
				foreach (IP_SkillUse_BasicSkill item in BattleSystem.instance.IReturn<IP_SkillUse_BasicSkill>())
				{
					item?.SkillUseBasicSkill(skill);
				}
			}
			if (!skill.IsNowCasting)
			{
				foreach (IP_SkillUse_Team item2 in IReturn<IP_SkillUse_Team>())
				{
					item2?.SkillUseTeam(skill);
				}
			}
		}
		else if (skill.OriginalSelectSkill != null)
		{
			if (skill.BasicOption)
			{
				skill.OriginalSelectSkill.BasicOption = true;
			}
			UseSkillAfter(skill.OriginalSelectSkill);
		}
		if (!Dummy && !base.IsLucyNoC)
		{
			WindowAni.SetTrigger("Deselected");
		}
	}

	public override void ParticleOut(Skill skill, List<BattleChar> Target)
	{
		base.ParticleOut(skill, Target);
		Vector3 zero = Vector3.zero;
		if (!Target[0].Info.Ally)
		{
			zero = BattleInfo.MonsterPos.transform.position;
			float num = 0f;
			float z = BattleInfo.MonsterPos.transform.position.z;
			foreach (BattleChar item in BattleInfo.EnemyTeam.AliveChar_GetInstance())
			{
				num += item.GetPos().y;
				if (z > item.GetPos().z)
				{
					z = item.GetPos().z;
				}
			}
			num /= (float)BattleInfo.EnemyList.Count;
			zero = new Vector3(zero.x, num, z);
		}
		else
		{
			zero = BattleSystem.instance.AllyAllHit.transform.position;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			Target.Clear();
			foreach (BattleEnemy enemy in BattleInfo.EnemyList)
			{
				Target.Add(enemy);
			}
		}
		ParticleOutEnd(skill, Target, zero);
	}

	public override void BlurCancel()
	{
		if (bluring)
		{
			base.BlurCancel();
			Vector2 vector = base.transform.localPosition;
			base.transform.SetParent(GameObject.Find("AlignAlly").transform);
			base.transform.localPosition = vector;
		}
	}

	public override void Dead(bool notdeadeffect = false, bool NoTimeSlow = false)
	{
		try
		{
			foreach (IP_DeadResist item in IReturn<IP_DeadResist>())
			{
				if (item != null && item.DeadResist())
				{
					return;
				}
			}
		}
		catch
		{
		}
		if (DeadCheck)
		{
			return;
		}
		DeadCheck = true;
		if (!BuffFind(GDEItemKeys.Buff_B_ProgramMaster_LucyMain_Ally) && !BuffFind(GDEItemKeys.Buff_B_BloodyMist_ShareDamage_Ally) && RandomManager.RandomPer(this.GetRandomClass().DeadImmune, 100, base.GetStat.DeadImmune))
		{
			Recovery = 1;
			GameObject obj2 = Misc.UIInst(BattleInfo.EffectViewOb);
			obj2.transform.position = GetPos();
			obj2.GetComponent<EffectView>().HeldOut(ally: true);
			return;
		}
		UI.CharAni.SetBool("NearDead", value: false);
		base.Dead();
		Info.Hp = Misc.AntiMinus(Info.Hp);
		UI.CharShake.ShakeEndbled(20f, 10f, 30);
		Camera.main.GetComponent<Shake>().ShakeEndbled(30f, 30f, 20);
		if (!NoTimeSlow)
		{
			BattleInfo.timescale.DeadelyHit();
		}
		for (int i = 0; i < Buffs.Count; i++)
		{
			Buffs[i].SelfDestroy();
		}
		BattleSystem.instance.ActWindow.Window.GetSkillData(MyTeam);
		for (int j = 0; j < MyTeam.Skills_Deck.Count; j++)
		{
			if (MyTeam.Skills_Deck[j].Master == this)
			{
				MyTeam.Skills_Deck.RemoveAt(j);
				j--;
			}
		}
		for (int k = 0; k < MyTeam.Skills_UsedDeck.Count; k++)
		{
			if (MyTeam.Skills_UsedDeck[k].Master == this)
			{
				MyTeam.Skills_UsedDeck.RemoveAt(k);
				k--;
			}
		}
	}

	public void ForceDead()
	{
		base.Dead();
		for (int i = 0; i < Buffs.Count; i++)
		{
			Buffs[i].SelfDestroy();
		}
		BattleSystem.instance.ActWindow.Window.GetSkillData(MyTeam);
		for (int j = 0; j < MyTeam.Skills_Deck.Count; j++)
		{
			if (MyTeam.Skills_Deck[j].Master == this)
			{
				MyTeam.Skills_Deck.RemoveAt(j);
				j--;
			}
		}
		for (int k = 0; k < MyTeam.Skills_UsedDeck.Count; k++)
		{
			if (MyTeam.Skills_UsedDeck[k].Master == this)
			{
				MyTeam.Skills_UsedDeck.RemoveAt(k);
				k--;
			}
		}
	}

	public override void TargetLook()
	{
		Camera.main.GetComponent<SmoothMove>().Rotate(BattleInfo.CamInit);
	}

	public override void RightMove()
	{
		int num = 0;
		for (int i = 0; i < BattleInfo.AllyList.Count; i++)
		{
			if (BattleInfo.AllyList[i] == this)
			{
				num = i;
				break;
			}
		}
		int num2 = 0;
		do
		{
			num2++;
			num++;
			if (num >= BattleInfo.AllyList.Count)
			{
				num = 0;
			}
			if (BattleSystem.IsSelect(BattleInfo.AllyList[num], BattleSystem.instance.SelectedSkill))
			{
				BattleInfo.AllyList[num].PointerEnter();
				break;
			}
		}
		while (num2 < 10);
	}

	public override void LeftMove()
	{
		int num = 0;
		for (int i = 0; i < BattleInfo.AllyList.Count; i++)
		{
			if (BattleInfo.AllyList[i] == this)
			{
				num = i;
				break;
			}
		}
		int num2 = 0;
		do
		{
			num2++;
			num--;
			if (num < 0)
			{
				num = BattleInfo.AllyList.Count - 1;
			}
			if (BattleSystem.IsSelect(BattleInfo.AllyList[num], BattleSystem.instance.SelectedSkill))
			{
				BattleInfo.AllyList[num].PointerEnter();
				break;
			}
		}
		while (num2 < 10);
	}

	public void UpMove()
	{
		List<BattleEnemy> list = new List<BattleEnemy>();
		list.AddRange(BattleInfo.EnemyList);
		if (list.Count == 0)
		{
			return;
		}
		list.Sort(delegate(BattleEnemy A, BattleEnemy B)
		{
			if (A.UI.EnemyUIObject.transform.position.x > B.UI.EnemyUIObject.transform.position.x)
			{
				return 1;
			}
			return (A.UI.EnemyUIObject.transform.position.x < B.UI.EnemyUIObject.transform.position.x) ? (-1) : 0;
		});
		list.Sort(delegate(BattleEnemy A, BattleEnemy B)
		{
			if (!A.istaunt && B.istaunt)
			{
				return 1;
			}
			return (A.istaunt && !B.istaunt) ? (-1) : 0;
		});
		if (BattleSystem.IsSelect(list[0], BattleSystem.instance.SelectedSkill))
		{
			list[0].PointerEnter();
		}
	}
}
