using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using GameDataEditor;
using TMPro;
using UnityEngine;

public class BattleEnemy : BattleChar
{
	public Skill SelectedSkill;

	public float SkillDelay = 4f;

	public float CurrentSkillDelay;

	public List<BattleChar> SaveTarget = new List<BattleChar>();

	public AI Ai = new AI();

	public float ActMax;

	public float BeforeAct;

	public bool _Istaunt;

	public GameObject CharObject;

	public GameObject PosObject;

	public GameObject ActAlign;

	public Bounds EnemyBounds;

	public BoxCollider2D SpriteCollider;

	public EnemyUI MyUIObject;

	public EnemyLookCam LookCam;

	public bool Boss;

	public bool UseCustomPos;

	public EnemyComponent MyComponent;

	public MonsterMap Monsmap;

	public Animator CastAni;

	public Animator TauntAni;

	public Animator EnemyAttackMotionAni;

	public GDESkillData LastHitSkill;

	public List<Animator> EnemyTurnCheck;

	public string FastCastSpeed;

	public GameObject SelectOutlineObject;

	public GameObject CastingOutlineObject;

	public Material DiffuseMat;

	public Material OutlineMat;

	private List<SpriteRenderer> ChildSprites = new List<SpriteRenderer>();

	private List<SpriteRenderer> ChildShadowSprites = new List<SpriteRenderer>();

	public Transform CastingLineTr;

	public EnemyCastingLine CastingLine;

	public EnemyCastingLineV2 CastingLine2;

	public List<EnemyCastingLineV2> CastingLineList;

	public GameObject PadOverEffectObj;

	public BarTail MasterBossSmallHPBar;

	private List<CastingSkill> _skillqueue = new List<CastingSkill>();

	private static List<int> SpeedPer;

	public bool TauntNoTarget
	{
		get
		{
			if (BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Buffs.Any((Buff b) => b.BuffData.TauntStat)) != null)
			{
				if (Buffs.Any((Buff b) => b.BuffData.TauntStat))
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool istaunt
	{
		get
		{
			if (base.IsDead)
			{
				return _Istaunt;
			}
			if (Buffs.Any((Buff b) => b.BuffData.TauntStat))
			{
				_Istaunt = true;
				return true;
			}
			_Istaunt = false;
			return false;
		}
	}

	public List<CastingSkill> SkillQueue
	{
		get
		{
			_skillqueue.Clear();
			foreach (CastingSkill enemyCastSkill in BattleSystem.instance.EnemyCastSkills)
			{
				if (enemyCastSkill.Usestate == this)
				{
					_skillqueue.Add(enemyCastSkill);
				}
			}
			return _skillqueue;
		}
	}

	public override BattleChar MyLeftCharReturn()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			return base.MyLeftCharReturn();
		}
		int Mynum = 0;
		List<BattleEnemy> list = EnemyPosNum(out Mynum);
		if (Mynum != 0)
		{
			return list[Mynum - 1];
		}
		return list[BattleSystem.instance.EnemyTeam.AliveChars.Count - 1];
	}

	public override BattleChar MyRightCharReturn()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			return base.MyRightCharReturn();
		}
		int Mynum = 0;
		List<BattleEnemy> list = EnemyPosNum(out Mynum);
		if (list.Count > Mynum + 1)
		{
			return list[Mynum + 1];
		}
		return list[0];
	}

	public override void NewTurn()
	{
		int num = 0;
		for (int i = 0; i < ActionCount; i++)
		{
			int originSpeed = GetCastSpeed();
			if (SkillQueue.Count != 0 && i - 1 >= 0 && i - 1 < SkillQueue.Count && i - 1 < Info.PlusActCount.Count)
			{
				originSpeed = SkillQueue[i - 1].CastSpeed + Info.PlusActCount[i - 1];
			}
			Skill skill = Ai.SkillSelect(i);
			if (skill == null)
			{
				continue;
			}
			originSpeed = Ai.SpeedChange(skill, i, originSpeed);
			originSpeed += skill.MySkill.EnemySkillSpeed;
			if (originSpeed <= 0)
			{
				originSpeed = 0;
			}
			int num2 = 0;
			if (MyTeam != null && MyTeam.Chars != null)
			{
				for (int j = 0; j < MyTeam.Chars.Count; j++)
				{
					if (!(MyTeam.Chars[j] != this))
					{
						continue;
					}
					List<CastingSkill> skillQueue = (MyTeam.Chars[j] as BattleEnemy).SkillQueue;
					if (skillQueue.Count == 0)
					{
						continue;
					}
					foreach (CastingSkill item in skillQueue)
					{
						if (item._CastSpeed == originSpeed)
						{
							num2++;
						}
					}
				}
			}
			if (num2 >= 2 && num <= 10)
			{
				num++;
				i--;
			}
			else
			{
				BattleSystem.instance.EnemyCastEnqueue(this, skill, Ai.TargetSelect(skill), originSpeed);
			}
		}
	}

	public int GetCastSpeed()
	{
		if (SpeedPer == null)
		{
			SpeedPer = new List<int>();
			SpeedPer.Add(40);
			SpeedPer.Add(40);
			SpeedPer.Add(20);
		}
		int num = -(base.GetStat.spd + RandomManager.RandomListPer(this.GetRandomClass().Speed, SpeedPer) - 1 - (4 + PlayData.PartySpeed));
		if (num <= 0)
		{
			num = 0;
		}
		return num;
	}

	public void ChangeSprite(Sprite Sp)
	{
		UI.CharImage.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Sp;
		UI.CharImage.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = Sp;
		UI.CharImage.transform.GetChild(2).GetComponent<SpriteRenderer>().sprite = Sp;
		Monsmap.MainSprite.sprite = Sp;
		Monsmap.ShadowSprite.sprite = Sp;
		Monsmap.CopySprite.sprite = Sp;
		foreach (SpriteRenderer childShadowSprite in ChildShadowSprites)
		{
			childShadowSprite.sprite = Sp;
		}
		Monsmap._Shader.init();
	}

	public void ChangeSprite(GameObject ob)
	{
		ChangeSprite(ob.GetComponent<SpriteRenderer>().sprite);
		if (UI.CharImage.GetComponent<Animation>() != null)
		{
			UI.CharImage.GetComponent<SpriteRenderer>().color = ob.GetComponent<SpriteRenderer>().color;
			if (MyUIObject.custom != null && MyUIObject.custom.Animation != null)
			{
				UI.CharImage.GetComponent<Animation>().AddClip(MyUIObject.custom.Animation, "Idle");
				UI.CharImage.GetComponent<Animation>().Play("Idle");
			}
			else
			{
				UI.CharImage.GetComponent<Animation>().AddClip(ob.GetComponent<Animation>().clip, "Idle");
				UI.CharImage.GetComponent<Animation>().Play("Idle");
			}
		}
		PosObject.transform.SetParent(BattleInfo.MonsterPos.transform);
		UI.Charshader.init();
		UI.CharShake.is3D = true;
		EnemyBounds = UI.CharImage.GetComponent<SpriteRenderer>().sprite.bounds;
		Vector2 size = EnemyBounds.size;
		if (size.x >= 7.5f)
		{
			size.x = 7.5f;
		}
		SpriteCollider.size = size;
		SpriteCollider.offset = EnemyBounds.center;
		GameObject gameObject = UnityEngine.Object.Instantiate(ob);
		MyUIObject.custom = gameObject.GetComponent<EnemyCustom>();
		UnityEngine.Object.Destroy(gameObject.GetComponent<SpriteRenderer>());
		if (gameObject.GetComponent<Animation>() != null)
		{
			UnityEngine.Object.Destroy(gameObject.GetComponent<Animation>());
		}
		gameObject.transform.SetParent(UI.CharImage.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void init(GDEEnemyData Data, BattleSystem system)
	{
		BattleRandom.CreateRandomClass(this);
		Info.SkillDatas.Clear();
		foreach (Buff buff in Buffs)
		{
			buff.SelfDestroy();
		}
		Buffs.Clear();
		Info.Set_EnemyData(Data);
		Boss = Data.Boss;
		Skills = Skill.CharToSkills(this, system.EnemyTeam);
		for (int i = 0; i < SkillQueue.Count; i++)
		{
			SkillQueue[i].skill = Ai.SkillSelect(i);
			Ai.BeforeSkillKey = SkillQueue[i].skill.MySkill.KeyID;
			List<BattleChar> list = Ai.TargetSelect(SkillQueue[i].skill);
			if (list.Count > 0)
			{
				SkillQueue[i].Target = list[0];
			}
			if (SkillQueue[i].skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom && list.Count >= 2)
			{
				SkillQueue[i].TargetPlus = list[1];
			}
		}
		BattleInfo = system;
		BattleInfo.EnemyTeam.Chars.Remove(this);
		BattleInfo.EnemyTeam.Chars.Add(this);
		CurrentSkillDelay = UnityEngine.Random.Range(1.1f, 2.5f);
		GameObject gameObject = AddressableLoadManager.LoadAsyncCompletion<GameObject>(Data.BattleObject_Path, AddressableLoadManager.ManageType.Stage);
		ChangeSprite(gameObject.GetComponent<SpriteRenderer>().sprite);
		UI.CharImage.GetComponent<SpriteRenderer>().color = gameObject.GetComponent<SpriteRenderer>().color;
		PosObject.transform.SetParent(BattleInfo.MonsterPos.transform);
		UI.Charshader.init();
		UI.CharShake.is3D = true;
		EnemyBounds = UI.CharImage.GetComponent<SpriteRenderer>().sprite.bounds;
		Vector2 size = EnemyBounds.size;
		if (size.x >= 7.5f)
		{
			size.x = 7.5f;
		}
		SpriteCollider.size = size;
		SpriteCollider.offset = EnemyBounds.center;
		GameObject gameObject2 = AddressableLoadManager.Instantiate(Data.BattleObject_Path, AddressableLoadManager.ManageType.Stage);
		EnemyCustom component = gameObject2.GetComponent<EnemyCustom>();
		MyUIObject.custom = component;
		Animation component2 = UI.CharImage.GetComponent<Animation>();
		if (MyUIObject.custom.Animation != null)
		{
			if (MyUIObject.custom != null && MyUIObject.custom.Animation != null)
			{
				component2.clip = MyUIObject.custom.Animation;
				component2.AddClip(MyUIObject.custom.Animation, "Idle");
				component2.Play("Idle");
			}
		}
		else
		{
			component2.AddClip(gameObject.GetComponent<Animation>().clip, "Idle");
			if (component2.GetClip("Idle") != null)
			{
				component2.Play("Idle");
			}
		}
		UnityEngine.Object.Destroy(gameObject2.GetComponent<SpriteRenderer>());
		if (MyUIObject.custom.Animation != null)
		{
			UnityEngine.Object.Destroy(gameObject2.GetComponent<Animation>());
		}
		gameObject2.transform.SetParent(UI.CharImage.transform);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject2.transform.localRotation = Quaternion.identity;
		foreach (GameObject item in component.SkeletonSprite)
		{
			item.transform.SetParent(UI.CharImage.transform);
		}
		MyUIObject.Init(this);
		MyComponent = MyUIObject.custom.GetComponent<EnemyComponent>();
		if (Data.AI != "")
		{
			Type type = ModManager.GetType(Data.AI);
			if (type != null)
			{
				Ai = (AI)Activator.CreateInstance(type);
				Ai.Set(this);
			}
		}
		else
		{
			Ai.Set(this);
		}
		SpriteRenderer[] componentsInChildren = Monsmap.transform.GetComponentsInChildren<SpriteRenderer>();
		List<SpriteRenderer> list2 = new List<SpriteRenderer>();
		List<SpriteRenderer> list3 = new List<SpriteRenderer>();
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			if ((spriteRenderer.material.name.Contains(DiffuseMat.name) || spriteRenderer.material.name.Contains("00")) && spriteRenderer.gameObject.GetComponent<EnemyCustom>() == null)
			{
				list2.Add(spriteRenderer);
			}
		}
		array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer2 in array)
		{
			if (spriteRenderer2.gameObject.GetComponent<EnemyCustom>() == null && spriteRenderer2.gameObject.layer != 16 && !spriteRenderer2.material.name.Contains("00"))
			{
				list3.Add(spriteRenderer2);
			}
		}
		foreach (SpriteRenderer item2 in list2)
		{
			GameObject gameObject3 = UnityEngine.Object.Instantiate(item2.gameObject);
			gameObject3.transform.SetParent(item2.transform);
			gameObject3.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
			gameObject3.transform.localPosition = Vector3.zero;
			gameObject3.transform.localScale = Vector3.one;
			gameObject3.GetComponent<SpriteRenderer>().sortingOrder = item2.sortingOrder - 3;
			gameObject3.GetComponent<SpriteRenderer>().sharedMaterial = OutlineMat;
			gameObject3.SetActive(value: false);
			ChildSprites.Add(gameObject3.GetComponent<SpriteRenderer>());
		}
		Monsmap.ShadowSprite.sprite = UI.CharImage.GetComponent<SpriteRenderer>().sprite;
		foreach (SpriteRenderer item3 in list3)
		{
			GameObject gameObject4 = UnityEngine.Object.Instantiate(Monsmap.Shadow);
			gameObject4.transform.SetParent(item3.transform);
			gameObject4.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
			gameObject4.transform.localPosition = Vector3.zero;
			gameObject4.transform.localScale = Vector3.one;
			gameObject4.GetComponent<SpriteRenderer>().sprite = item3.sprite;
			ChildShadowSprites.Add(gameObject4.GetComponent<SpriteRenderer>());
		}
		Monsmap.SelectOutlineObj.SetActive(value: false);
		Monsmap.CastingOutlineObj.SetActive(value: false);
		AddressableLoadManager.BattleEnemyAssetLoad(this, AddressableLoadManager.ManageType.Battle);
		foreach (GDEBuffData passife in Data.Passives)
		{
			if (passife.TauntStat)
			{
				BuffAdd(passife.Key, system.DummyCharEnemy, hide: false, 0, debuffnonuser: false, -1, StringHide: true);
			}
			else
			{
				BuffAdd(passife.Key, this, hide: false, 0, debuffnonuser: false, -1, StringHide: true);
			}
		}
		AwakeChar();
	}

	public override void BattleUpdate()
	{
		base.BattleUpdate();
		if (ActionCount >= 1 && Ai != null)
		{
			Ai.Update();
		}
		if (Skills != null)
		{
			_ = Skills.Count;
		}
	}

	public void SelectEffectOn()
	{
		SelectOutlineObject.SetActive(value: true);
		foreach (SpriteRenderer childSprite in ChildSprites)
		{
			childSprite.gameObject.SetActive(value: true);
		}
	}

	public void CastingSkillMasterEffectOn()
	{
		CastingOutlineObject.SetActive(value: true);
		foreach (SpriteRenderer childSprite in ChildSprites)
		{
			childSprite.gameObject.SetActive(value: true);
		}
		CastingArrowEnable(b: true, onlyLine: true);
	}

	public void CastingSkillMasterEffectOff()
	{
		foreach (SpriteRenderer childSprite in ChildSprites)
		{
			childSprite.gameObject.SetActive(value: false);
		}
		CastingOutlineObject.SetActive(value: false);
		CastingArrowEnable(b: false);
	}

	public void SelectEffectOff()
	{
		foreach (SpriteRenderer childSprite in ChildSprites)
		{
			childSprite.gameObject.SetActive(value: false);
		}
		SelectOutlineObject.SetActive(value: false);
	}

	public override void UIUpdate()
	{
		base.UIUpdate();
		if (BattleSystem.instance.TargetSelecting)
		{
			if (BattleSystem.IsSelect(this, BattleSystem.instance.SelectedSkill))
			{
				SelectEffectOn();
			}
			else
			{
				SelectEffectOff();
			}
		}
		if (base.GetStat.HideHP)
		{
			UI.HPText.text = "???";
		}
		else
		{
			UI.HPText.text = Info.Hp.ToString();
		}
		if (base.IsDead)
		{
			return;
		}
		foreach (Animator item in EnemyTurnCheck)
		{
			item.SetBool("On", value: false);
		}
		for (int i = 0; i < SkillQueue.Count; i++)
		{
			int num = 1000000;
			if (!(SkillQueue[i].Usestate == this) || SkillQueue[i].CastSpeed >= num)
			{
				continue;
			}
			num = SkillQueue[i].CastSpeed;
			if (num >= 900000)
			{
				EnemyTurnCheck[i].SetBool("On", value: false);
				continue;
			}
			if (num <= 0)
			{
				num = 0;
			}
			TextMeshProUGUI componentInChildren = EnemyTurnCheck[i].GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren.text.ToString() != FastCastSpeed.ToString() && i == 0)
			{
				EnemyTurnCheck[i].Play("EnemyTurnUpdate");
			}
			if (num >= 10)
			{
				componentInChildren.text = "9+";
				if (i == 0)
				{
					FastCastSpeed = "9+";
				}
			}
			else
			{
				componentInChildren.text = num.ToString();
				if (i == 0)
				{
					FastCastSpeed = num.ToString();
				}
			}
			EnemyTurnCheck[i].SetBool("On", value: true);
			if (num <= 1)
			{
				EnemyTurnCheck[i].SetBool("OneTurn", value: true);
			}
			else
			{
				EnemyTurnCheck[i].SetBool("OneTurn", value: false);
			}
		}
		TauntAni.SetBool("On", istaunt);
	}

	public void SkillSelect(Skill Select_Skill)
	{
		if (Ai != null && Select_Skill.MySkill.KeyID == "")
		{
			Select_Skill.MySkill.KeyID = Select_Skill.MySkill.Key;
		}
		SelectedSkill = Select_Skill;
		TargetSelect();
	}

	public void TargetSelect()
	{
		if (SaveTarget == null)
		{
			SaveTarget = new List<BattleChar>();
		}
		SaveTarget.Clear();
		SaveTarget = Ai.TargetSelect(SelectedSkill);
	}

	public void UseSkill()
	{
		base.UseSkill(SelectedSkill, SaveTarget);
		if ((bool)MyUIObject.custom.MotionSprite1)
		{
			Monsmap.MotionSprite.sprite = MyUIObject.custom.MotionSprite1;
			Monsmap.CopySprite.sprite = MyUIObject.custom.MotionSprite1;
			Monsmap.ShadowSprite.sprite = MyUIObject.custom.MotionSprite1;
		}
		if (SaveTarget[0].Info.Ally != Info.Ally)
		{
			if ((bool)MyUIObject.custom.MotionSprite1)
			{
				UI.CharAni.Rebind();
				EnemyAttackMotionAni.Rebind();
				EnemyAttackMotionAni.Play("EnemyV2Motion_Attack");
				UI.CharAni.Play("EnemyV2_AttackMotion");
			}
			else
			{
				UI.CharAni.Rebind();
				EnemyAttackMotionAni.Rebind();
				UI.CharAni.Play("EnemyV2_Attack");
			}
		}
		else
		{
			UI.CharAni.Play("EnemyV2_Buff");
		}
		ParticleOut(SelectedSkill, SaveTarget);
		ActionCount--;
		if ((bool)MyUIObject.custom.MotionSprite1)
		{
			StartCoroutine(SpriteNomal());
		}
	}

	public void MotionChange(int Num)
	{
		Monsmap.MainSprite.sprite = MyUIObject.custom.MotionSpriteChange[Num];
		Monsmap.CopySprite.sprite = MyUIObject.custom.MotionSpriteChange[Num];
		Monsmap.ShadowSprite.sprite = MyUIObject.custom.MotionSpriteChange[Num];
	}

	public void MotionChangeMain()
	{
		Monsmap.MainSprite.sprite = MyUIObject.custom.MainSprite;
		Monsmap.CopySprite.sprite = MyUIObject.custom.MainSprite;
		Monsmap.ShadowSprite.sprite = MyUIObject.custom.MainSprite;
	}

	public IEnumerator SpriteNomal()
	{
		yield return new WaitForSeconds(0.7f);
		Monsmap.CopySprite.sprite = MyUIObject.custom.MainSprite;
		Monsmap.ShadowSprite.sprite = MyUIObject.custom.MainSprite;
	}

	public override void ParticleOut(Skill skill, List<BattleChar> Target)
	{
		base.ParticleOut(skill, Target);
		if (Target.Count == 0)
		{
			return;
		}
		Vector3 allhitpos = Vector2.zero;
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
		{
			allhitpos = Target[0].transform.parent.position;
			Target.Clear();
			foreach (BattleEnemy enemy in BattleInfo.EnemyList)
			{
				Target.Add(enemy);
			}
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all)
		{
			allhitpos = Target[0].transform.parent.position;
			Target.Clear();
			foreach (BattleChar item in BattleInfo.GetGlobalChar())
			{
				Target.Add(item);
			}
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			allhitpos = BattleSystem.instance.AllyAllHit.transform.position;
		}
		ParticleOutEnd(skill, Target, allhitpos);
	}

	public override Vector3 GetPos()
	{
		return PosObject.transform.position + new Vector3(0f, EnemyBounds.center.y, -1.5f);
	}

	public override Vector3 GetTopPos()
	{
		if (MyUIObject.custom != null)
		{
			return MyUIObject.custom.Center.transform.position;
		}
		if (EnemyBounds.max.y >= 8f)
		{
			return PosObject.transform.position + new Vector3(0f, EnemyBounds.center.y + EnemyBounds.extents.y / 2f, -1.5f);
		}
		return PosObject.transform.position + new Vector3(0f, EnemyBounds.max.y, -1.5f);
	}

	public override int Damage(BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, int PlusPenetration = 0, bool ignoreHealPro = false, bool HealingPro = false, bool OnlyUnscaleTime = false)
	{
		int num = 0;
		if (Cri)
		{
			num = 10;
		}
		if (!Dummy && !base.IsDead && !base.IsLucyNoC && !NOEFFECT)
		{
			Camera.main.GetComponent<Shake>().ShakeEndbled(5 + num, 5 + num, 10);
			UI.CharShake.ShakeEndbled(20 + num, 20 + num, 15);
			if (UI.CharAni != null)
			{
				UI.CharAni.Play("EnemyV2_Hit");
			}
			if (!OnlyUnscaleTime)
			{
				if (Cri)
				{
					BattleInfo.timescale.HitAlly();
				}
				else
				{
					BattleInfo.timescale.NomalHit();
				}
			}
		}
		return base.Damage(User, Dmg, Cri, NODEF, NOEFFECT, PlusPenetration, ignoreHealPro, HealingPro, OnlyUnscaleTime);
	}

	public List<BattleEnemy> EnemyPosNum(out int Mynum)
	{
		List<BattleEnemy> list = new List<BattleEnemy>();
		list.AddRange(BattleInfo.EnemyList);
		list.Sort(delegate(BattleEnemy A, BattleEnemy B)
		{
			if (A.UI.EnemyUIObject.transform.position.x > B.UI.EnemyUIObject.transform.position.x)
			{
				return 1;
			}
			return (A.UI.EnemyUIObject.transform.position.x < B.UI.EnemyUIObject.transform.position.x) ? (-1) : 0;
		});
		Mynum = 0;
		for (int num = 0; num < list.Count; num++)
		{
			if (list[num] == this)
			{
				Mynum = num;
				break;
			}
		}
		return list;
	}

	public override void RightMove()
	{
		int Mynum = 0;
		List<BattleEnemy> list = EnemyPosNum(out Mynum);
		int num = 0;
		do
		{
			num++;
			Mynum++;
			if (Mynum >= list.Count)
			{
				Mynum = 0;
			}
			if (BattleSystem.IsSelect(list[Mynum], BattleSystem.instance.SelectedSkill))
			{
				list[Mynum].PointerEnter();
				break;
			}
		}
		while (num < 10);
	}

	public override void LeftMove()
	{
		int Mynum = 0;
		List<BattleEnemy> list = EnemyPosNum(out Mynum);
		int num = 0;
		do
		{
			num++;
			Mynum--;
			if (Mynum < 0)
			{
				Mynum = list.Count - 1;
			}
			if (BattleSystem.IsSelect(list[Mynum], BattleSystem.instance.SelectedSkill))
			{
				list[Mynum].PointerEnter();
				break;
			}
		}
		while (num < 10);
	}

	public void DownMove()
	{
		List<BattleAlly> list = new List<BattleAlly>();
		list.AddRange(BattleInfo.AllyList);
		if (list.Count != 0 && BattleSystem.IsSelect(list[0], BattleSystem.instance.SelectedSkill))
		{
			list[0].PointerEnter();
		}
	}

	public override void PointerEnter()
	{
		base.PointerEnter();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		if (BuffFind(GDEItemKeys.Buff_B_Control_P))
		{
			if (SkillQueue.Count != 0 && !B_Control_P.UnknownTarget(SkillQueue[0].skill.MySkill))
			{
				ControlTargetView(SkillQueue[0]);
			}
		}
		else if (!BattleSystem.instance.TargetSelecting && SkillQueue.Count != 0 && SkillQueue[0].skill.MySkill.EnemyPreview && !B_Control_P.UnknownTarget(SkillQueue[0].skill.MySkill))
		{
			BattleSystem.instance.CastTargetView(SkillQueue[0]);
		}
		if (SkillQueue != null && SkillQueue.Count > 0)
		{
			CastingArrowEnable(b: true);
		}
		BattleInfo.ActWindow.Enemystatv.ViewUpdate(this);
	}

	public void PadEnter()
	{
		if (GamepadManager.IsPad)
		{
			CastingSkillMasterEffectOn();
			PadOverEffectObj.SetActive(value: true);
			PointerEnter();
			TargetLook();
		}
	}

	public void PadExit()
	{
		if (GamepadManager.IsPad)
		{
			CastingSkillMasterEffectOff();
			PadOverEffectObj.SetActive(value: false);
			PointerExit();
		}
	}

	private void CastingArrowEnable(bool b, bool onlyLine = false)
	{
		int num = 0;
		foreach (CastingSkill item in SkillQueue)
		{
			if (item.skill.MyButton != null)
			{
				if (!onlyLine)
				{
					item.skill.MyButton.CastingArrowObj.SetActive(b);
				}
				if (b)
				{
					item.skill.MyButton.CastingLineSet(On: true);
				}
				if (!b)
				{
					item.skill.MyButton.CastingLineSet(On: false);
				}
				num++;
			}
		}
	}

	public void ControlTargetView(CastingSkill Cast)
	{
		if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			foreach (BattleChar aliveChar in BattleInfo.AllyTeam.AliveChars)
			{
				TargetSelects.ControlOneTarget(aliveChar);
			}
			return;
		}
		if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
		{
			foreach (BattleChar aliveChar2 in BattleInfo.EnemyTeam.AliveChars)
			{
				TargetSelects.ControlOneTarget(aliveChar2);
			}
			return;
		}
		if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all)
		{
			foreach (BattleChar aliveChar3 in BattleInfo.EnemyTeam.AliveChars)
			{
				TargetSelects.ControlOneTarget(aliveChar3);
			}
			{
				foreach (BattleChar aliveChar4 in BattleInfo.AllyTeam.AliveChars)
				{
					TargetSelects.ControlOneTarget(aliveChar4);
				}
				return;
			}
		}
		if (Cast.TargetPlus != null)
		{
			foreach (BattleChar item in new List<BattleChar> { Cast.Target, Cast.TargetPlus })
			{
				TargetSelects.ControlOneTarget(item);
			}
			return;
		}
		if (Cast.Target != null)
		{
			TargetSelects.ControlOneTarget(Cast.Target);
		}
	}

	public void PointerExit()
	{
		if (BattleSystem.instance != null)
		{
			BattleInfo.ActWindow.Enemystatv.deleteView();
			BattleInfo.ActWindow.STT.deleteView();
			CastingArrowEnable(b: false);
			TargetSelects.ControlTargetClear();
			if (!BattleSystem.instance.TargetSelecting)
			{
				TargetSelects.Clear();
			}
		}
	}

	public override void BlurCancel()
	{
		if (bluring)
		{
			base.BlurCancel();
			Vector2 vector = base.transform.position;
			base.transform.SetParent(GameObject.Find("AlignEnemy").transform);
			base.transform.position = vector;
		}
	}

	public override void Dead(bool notdeadeffect = false, bool NoTimeSlow = false)
	{
		if (Info.KeyData == GDEItemKeys.Enemy_ProgramMaster2)
		{
			return;
		}
		if (RandomManager.RandomPer(this.GetRandomClass().DeadImmune, 100, base.GetStat.DeadImmune))
		{
			Recovery = 1;
			base.HP = 1;
			GameObject obj = Misc.UIInst(BattleInfo.EffectViewOb);
			obj.transform.position = GetPos();
			obj.GetComponent<EffectView>().HeldOut(ally: true);
		}
		else
		{
			if (base.IsDead)
			{
				return;
			}
			base.Dead(notdeadeffect);
			if (MyTeam != null)
			{
				(MyTeam as EnemyTeam).UpdateEnemyList();
			}
			if (BattleSystem.instance != null)
			{
				BattleInfo.ActWindow.Enemystatv.deleteView();
			}
			List<Buff> list = new List<Buff>();
			list.AddRange(Buffs);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].SelfDestroy();
			}
			UIUpdate();
			if (!Boss)
			{
				if (!notdeadeffect)
				{
					UI.CharAni.Play("EnemyV2_Dead");
					UnityEngine.Object.Instantiate(Resources.Load("EnemyDead"), GetPos(), Quaternion.identity);
				}
				UI.CharShake.ShakeEndbled(20f, 10f, 120);
				Camera.main.GetComponent<Shake>().ShakeEndbled(15f, 15f, 16);
				UnityEngine.Object.Destroy(base.gameObject, 1.5f);
				UnityEngine.Object.Destroy(UI.EnemyUIObject, 1.5f);
				UnityEngine.Object.Destroy(CharObject, 1.5f);
			}
			else
			{
				BattleSystem.instance.StartCoroutine(BattleSystem.instance.BossDeathCo(this));
			}
			base.enabled = false;
			BattleSystem.DelayInput(BattleSystem.instance.WavePrestart());
		}
	}

	public override void DestroyObject()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(UI.EnemyUIObject);
		UnityEngine.Object.Destroy(CharObject);
	}

	public override void CharShake()
	{
		UI.CharAni.Rebind();
		UI.CharAni.Play("EnemyV2_Hit");
		UI.CharShake.ShakeEndbled(15f, 15f, 15);
	}

	public override void TargetLookTop()
	{
		Vector3 topPos = GetTopPos();
		topPos.x /= 4f;
		if (topPos.y <= 3.5f)
		{
			topPos.y = 3.5f;
		}
		if (topPos.y >= 6f)
		{
			topPos.y = 6f;
		}
		Camera.main.GetComponent<SmoothMove>().Rotate(Quaternion.LookRotation(topPos - BattleSystem.instance.battlecamera.PosSave));
	}

	public override void TargetLook()
	{
		Vector3 pos = GetPos();
		pos.x /= 4f;
		if (pos.y <= 3.5f)
		{
			pos.y = 3.5f;
		}
		if (pos.y >= 6f)
		{
			pos.y = 6f;
		}
		Camera.main.GetComponent<SmoothMove>().Rotate(Quaternion.LookRotation(pos - BattleSystem.instance.battlecamera.PosSave));
	}
}
