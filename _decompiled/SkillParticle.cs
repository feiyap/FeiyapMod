using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using UnityEngine;

public class SkillParticle : MonoBehaviour
{
	[HideInInspector]
	public string ParticleName;

	public bool BlackBackGround;

	public float Deadtime = 3f;

	public ParticleSystem MainP;

	public float[] HitTime;

	private bool[] Hit;

	private float MyTime;

	[HideInInspector]
	public List<BattleChar> TargetChar;

	[HideInInspector]
	public List<BattleChar> ALLTARGET;

	[HideInInspector]
	public BattleChar UseStatus;

	[HideInInspector]
	public Skill SkillData;

	[HideInInspector]
	public string SkillKey;

	private bool Ones;

	[HideInInspector]
	public bool LastHit;

	[HideInInspector]
	public bool ParticleDelayEnd;

	public bool AllHit;

	[Header("전체공격 반드시 중앙에 이펙트 출력")]
	public bool AllHitForce;

	public bool GroundOut;

	public bool HeadOut;

	public bool SelfEffect;

	public List<bool> Dodge = new List<bool>();

	public bool NonEffect;

	public bool NoSlowTimeScale;

	[Header("아무 키 클릭으로 파티클 스킵 가능")]
	public bool CanSkip;

	[Header("파티클 후반 n초는 스킵 불가능")]
	public float SkipDelayTimeFromEnd;

	private bool isSkipped;

	private int skipPressCount;

	private float skipPressTimer;

	public float BackBlackTime;

	public Color BackBlackAlpha;

	public bool IsSpacialCG;

	[Header("배틀 카메라를 사용하는 컷인 애니메이션일 경우 체크")]
	public bool IsUsingMainCam;

	[Header("배틀 카메라 원위치 트리거")]
	public bool IsUsingMainCam_ForceEndCam;

	[Header("배틀 카메라 사용할경우 위치를 잡는 오브젝트")]
	public GameObject UsingMainCamPos;

	[Header("메인 캐릭터")]
	public List<GameObject> SpacialCGMainCharacter;

	[Header("캐릭터가 다를때, 아예 애니메이션이 안되도록")]
	public bool SpacialCG_CantOnlyCharacterHide;

	[Header("캐릭터가 다를때, 캐릭터만 숨기기")]
	public bool SpacialCG_CanOnlyCharacterHide;

	[Header("적 전용")]
	public bool SpacialCG_EnemyOnlyOrNotAttackCG;

	public GameObject EnemyCGMainObject;

	[Header("시간동안 강제로 다음액션 안나오게 하기")]
	public float ForceDelayWaitTime;

	[Header("시간동안 액션 안나오기인데 스페셜 CG가 아닐때도 하고싶다면 체크")]
	public bool ForceDelayWaitTimealsoNoCG;

	[Header("UI강제 제거 사용하기")]
	public bool UseCustomUIRemove;

	[Header("UI강제 제거")]
	public bool CustomUIRemove;

	public Camera SpacialCGCam;

	public bool SpacialCGEnd;

	[Header("컷인 애니메이션이 재생되는동안 대상 숨기기")]
	public bool SpacialCG_HideEnemy;

	public float SpacialCG_HideEnemyTiming;

	private bool SpacialCG_HideEnemyTiming_On;

	private bool SpacialCG_HideEnemyTiming_On_Off;

	public bool SpacialCG_NoChangePosition;

	public GameObject HitPosObject;

	private bool CantSpacialCG;

	[Header("아군 스킬 컷인 애니메이션, 한턴에 한번만 나오게 하고싶으면 체크")]
	public bool WeakSpacialCGSkill;

	[Header("X : 흔들기 타이밍 | Y : 파워 | Z : 지속시간")]
	public List<Vector3> SpacialCG_ShakeCam = new List<Vector3>();

	private List<bool> SpacialCG_ShakeCamBool = new List<bool>();

	[HideInInspector]
	public SmoothMove CamMainSM;

	private void Start()
	{
		base.gameObject.tag = "Particle";
		if (MainP == null)
		{
			MainP = GetComponent<ParticleSystem>();
		}
		if (HitTime == null)
		{
			HitTime = new float[0];
		}
		Hit = new bool[HitTime.Length];
		for (int i = 0; i < SpacialCG_ShakeCam.Count; i++)
		{
			SpacialCG_ShakeCamBool.Add(item: false);
		}
		Ones = false;
		base.enabled = true;
	}

	public void init(Skill skill, BattleChar User, List<BattleChar> Target)
	{
		base.enabled = true;
		base.gameObject.SetActive(value: true);
		if (User != null)
		{
			UseStatus = User;
		}
		else
		{
			UseStatus = BattleSystem.instance.DummyChar;
		}
		TargetChar = new List<BattleChar>();
		TargetChar.AddRange(Target);
		if (skill != null)
		{
			SkillData = skill;
			SkillKey = skill.MySkill.KeyID;
		}
		if (IsUsingMainCam)
		{
			Object.Destroy(SpacialCGCam);
			SpacialCGCam = null;
		}
		for (int i = 0; i < Target.Count; i++)
		{
			if (Target[i] == null || Target[i].IsDead)
			{
				Target.RemoveAt(i);
				i--;
			}
		}
		if (BackBlackTime != 0f)
		{
			BattleSystem.instance.BlackBackground.SetBackground(BackBlackAlpha.a, BackBlackTime, User);
		}
		if (IsSpacialCG)
		{
			if (SpacialCG_EnemyOnlyOrNotAttackCG)
			{
				if (!User.Info.Ally && EnemyCGMainObject != null)
				{
					EnemyCGMainObject.transform.position = User.GetPos();
					if (GroundOut)
					{
						EnemyCGMainObject.transform.position = new Vector3(EnemyCGMainObject.transform.position.x, 0.1f, EnemyCGMainObject.transform.position.z);
					}
				}
			}
			else if (Target.Count >= 1 && Target[0].Info.Ally)
			{
				CantSpacialCG = true;
			}
			if (!AllHit && Target.Count != 1)
			{
				CantSpacialCG = true;
			}
			if (SkillData != null && SkillData.MySkill.Category.Key != GDEItemKeys.SkillCategory_LucySkill && SkillData.MySkill.Category.Key != GDEItemKeys.SkillCategory_PublicSkill && SkillData.MySkill.User != User.Info.KeyData)
			{
				if (SpacialCG_CantOnlyCharacterHide)
				{
					CantSpacialCG = true;
				}
				else if (SpacialCG_CanOnlyCharacterHide)
				{
					foreach (GameObject item in SpacialCGMainCharacter)
					{
						Object.Destroy(item);
					}
				}
			}
			if (WeakSpacialCGSkill && BattleSystem.instance.TurnSpacialCharacterParticleUseList.Find((string a) => a == ParticleName) != null)
			{
				CantSpacialCG = true;
			}
			if (CantSpacialCG)
			{
				if (!ForceDelayWaitTimealsoNoCG)
				{
					ForceDelayWaitTime = 0f;
				}
				if (SpacialCGCam != null)
				{
					Object.Destroy(SpacialCGCam);
					Camera[] componentsInChildren = SpacialCGCam.GetComponentsInChildren<Camera>();
					for (int num = 0; num < componentsInChildren.Length; num++)
					{
						componentsInChildren[num].enabled = false;
					}
				}
				foreach (GameObject item2 in SpacialCGMainCharacter)
				{
					Object.Destroy(item2);
				}
				if (IsUsingMainCam)
				{
					IsUsingMainCam = false;
				}
			}
			else if (!SpacialCG_EnemyOnlyOrNotAttackCG)
			{
				if (WeakSpacialCGSkill)
				{
					BattleSystem.instance.TurnSpacialCharacterParticleUseList.Add(ParticleName);
				}
				UIManager.inst.UIcamera.gameObject.SetActive(value: false);
			}
		}
		if (!GroundOut || !(HitPosObject != null))
		{
			return;
		}
		if (!TargetChar[0].Info.Ally)
		{
			if (HeadOut)
			{
				HitPosObject.transform.position = new Vector3(0f, (TargetChar[0] as BattleEnemy).MyUIObject.custom.Head.position.y, 0f);
			}
			else
			{
				HitPosObject.transform.localPosition = new Vector3(0f, TargetChar[0].GetTopPos().y, 0f);
			}
		}
		else
		{
			HitPosObject.transform.position = Vector3.zero;
		}
	}

	public void Awake()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.G_Particle.Add(this);
		}
	}

	public bool IsAlreadyUIFalse()
	{
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.Particles.Count; i++)
		{
			if (BattleSystem.instance.Particles[i] != this && BattleSystem.instance.Particles[i].IsSpacialCG && !BattleSystem.instance.Particles[i].SpacialCGEnd)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		return false;
	}

	public void OnDestroy()
	{
		if (IsSpacialCG)
		{
			if (IsAlreadyUIFalse())
			{
				BattleSystem.instance.Enemy3DUIAlianObject.gameObject.SetActive(value: true);
				UIManager.inst.UIcamera.gameObject.SetActive(value: true);
			}
			MainCameraCGend();
		}
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.G_Particle.Remove(this);
		}
	}

	public void init(Skill skill, BattleChar User, BattleChar Target)
	{
		List<BattleChar> list = new List<BattleChar>();
		list.Add(Target);
		init(skill, User, list);
	}

	private void End()
	{
		SelfEffect = true;
		if (UseStatus != null)
		{
			UseStatus.SelfEffect(SkillData);
		}
		BarrierCheck(TargetChar);
		foreach (SkillParticle particle in BattleSystem.instance.Particles)
		{
			if (particle.SkillData == SkillData)
			{
				particle.SelfEffect = true;
			}
		}
	}

	private void Update()
	{
		if (CanSkip && !isSkipped && Deadtime > SkipDelayTimeFromEnd && PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode && (Input.anyKeyDown || GamepadManager.IsPadKeyDown))
		{
			skipPressCount++;
			if (skipPressCount >= 2)
			{
				Skip();
			}
		}
		if (skipPressCount > 0)
		{
			skipPressTimer += Time.unscaledDeltaTime;
			if (skipPressTimer > 1f)
			{
				skipPressCount = 0;
				skipPressTimer = 0f;
			}
		}
	}

	public void Skip()
	{
		if (isSkipped)
		{
			return;
		}
		isSkipped = true;
		if (SkillData != null)
		{
			foreach (Skill_Extended allExtended in SkillData.AllExtendeds)
			{
				if (allExtended is S_LBossFirst_Down s_LBossFirst_Down)
				{
					s_LBossFirst_Down.SkipEffect();
				}
			}
		}
		bool flag = SkillData != null && SkillData.MySkill.SubParticle_Path != null && SkillData.MySkill.SubParticle_Path.Count > 0 && !string.IsNullOrEmpty(SkillData.MySkill.SubParticle_Path[0]);
		if (!NonEffect && !flag)
		{
			if (HitTime.Length == 0 && !Ones)
			{
				Ones = true;
				LastHit = true;
				for (int i = 0; i < TargetChar.Count; i++)
				{
					if (!TargetChar[i].IsDead)
					{
						TargetChar[i].Effect(this, Dodge[i]);
						if (LastHit)
						{
							DeadEvent(TargetChar[i]);
						}
					}
				}
				if (!SelfEffect)
				{
					End();
				}
			}
			else if (!Ones)
			{
				for (int j = 0; j < HitTime.Length; j++)
				{
					if (Hit[j])
					{
						continue;
					}
					Hit[j] = true;
					if (j == HitTime.Length - 1)
					{
						LastHit = true;
					}
					for (int k = 0; k < TargetChar.Count; k++)
					{
						if (!TargetChar[k].IsDead)
						{
							TargetChar[k].Effect(this, Dodge[k]);
							if (LastHit)
							{
								DeadEvent(TargetChar[k]);
							}
						}
					}
					if (LastHit && !SelfEffect)
					{
						End();
					}
				}
			}
		}
		if (SkillData != null && SkillData.MySkill.SubParticle_Path != null && SkillData.MySkill.SubParticle_Path.Count > 0)
		{
			string text = SkillData.MySkill.SubParticle_Path[0];
			if (!string.IsNullOrEmpty(text))
			{
				SkillParticle skillParticle = AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Character)?.GetComponent<SkillParticle>();
				if (skillParticle != null)
				{
					skillParticle.transform.position = base.transform.position;
					skillParticle.CanSkip = false;
					skillParticle.init(SkillData, UseStatus, TargetChar);
					foreach (Skill_Extended allExtended2 in SkillData.AllExtendeds)
					{
						if (allExtended2 is IP_ParticleOut_Before iP_ParticleOut_Before)
						{
							iP_ParticleOut_Before.ParticleOut_Before(SkillData, TargetChar);
						}
					}
				}
			}
		}
		Object.Destroy(base.gameObject);
	}

	public void FixedUpdate()
	{
		if (IsUsingMainCam && !SpacialCGEnd && !IsUsingMainCam_ForceEndCam && (UsingMainCamPos == null || UsingMainCamPos.activeInHierarchy))
		{
			if (CamMainSM == null)
			{
				CamMainSM = BattleSystem.instance.battlecamera.GetComponent<SmoothMove>();
			}
			if (CamMainSM != null)
			{
				BattleSystem.instance.battlecamera.enabled = false;
				CamMainSM.CamSmooth = 25f;
				CamMainSM.smoothtime = 0.03f;
				CamMainSM.Move(UsingMainCamPos.transform.position);
				CamMainSM.Rotate(UsingMainCamPos.transform.rotation);
			}
		}
		if (IsSpacialCG)
		{
			if (BattleSystem.instance != null && BattleSystem.instance.BattleEndBool && BattleSystem.instance.AllyClear)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			if (UseCustomUIRemove)
			{
				if (CustomUIRemove)
				{
					if (UIManager.inst.UIcamera.gameObject.activeInHierarchy)
					{
						UIManager.inst.UIcamera.gameObject.SetActive(value: false);
						if (SpacialCG_EnemyOnlyOrNotAttackCG && UseStatus != null && UseStatus.Info.Ally)
						{
							BattleSystem.instance.Enemy3DUIAlianObject.gameObject.SetActive(value: false);
						}
					}
				}
				else if (!UIManager.inst.UIcamera.gameObject.activeInHierarchy && IsAlreadyUIFalse())
				{
					UIManager.inst.UIcamera.gameObject.SetActive(value: true);
					BattleSystem.instance.Enemy3DUIAlianObject.gameObject.SetActive(value: true);
				}
			}
		}
		if (IsUsingMainCam_ForceEndCam && !SpacialCG_HideEnemyTiming_On_Off)
		{
			MainCameraCGend();
		}
		if (IsSpacialCG && SpacialCGEnd && !SpacialCG_HideEnemyTiming_On_Off)
		{
			MainCameraCGend();
		}
		MyTime += Time.fixedDeltaTime;
		if (SpacialCG_HideEnemy && !SpacialCG_HideEnemyTiming_On && SpacialCG_HideEnemyTiming <= MyTime)
		{
			SpacialCG_HideEnemyTiming_On = true;
			foreach (BattleChar item in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
			{
				(item as BattleEnemy).Monsmap.gameObject.SetActive(value: false);
			}
		}
		if (TargetChar.Count == 1 && TargetChar[0] == null)
		{
			Object.Destroy(base.gameObject);
		}
		if (MyTime >= ForceDelayWaitTime)
		{
			ParticleDelayEnd = true;
		}
		if ((!NonEffect || SkillData != null) && Dodge.Count == 0)
		{
			foreach (BattleChar item2 in TargetChar)
			{
				if (!item2.IsDead)
				{
					Dodge.Add(item2.DodgeCheck(this));
				}
			}
		}
		for (int i = 0; i < SpacialCG_ShakeCam.Count; i++)
		{
			if (SpacialCG_ShakeCamBool[i] || !(MyTime >= SpacialCG_ShakeCam[i].x))
			{
				continue;
			}
			SpacialCG_ShakeCamBool[i] = true;
			if ((bool)SpacialCGCam)
			{
				if (IsUsingMainCam)
				{
					BattleSystem.instance.CameraShakeOnly.DOShakePosition(SpacialCG_ShakeCam[i].z, SpacialCG_ShakeCam[i].y, 45);
				}
				else
				{
					SpacialCGCam.transform.DOShakePosition(SpacialCG_ShakeCam[i].z, SpacialCG_ShakeCam[i].y, 45);
				}
			}
			else
			{
				BattleSystem.instance.CameraShakeOnly.DOShakePosition(SpacialCG_ShakeCam[i].z, SpacialCG_ShakeCam[i].y, 45);
			}
		}
		if (HitTime.Length == 0 && !Ones)
		{
			Ones = true;
			LastHit = true;
			if (!NonEffect)
			{
				for (int j = 0; j < TargetChar.Count; j++)
				{
					if (!TargetChar[j].IsDead)
					{
						TargetChar[j].Effect(this, Dodge[j]);
						if (LastHit)
						{
							DeadEvent(TargetChar[j]);
						}
					}
				}
				if (LastHit && !SelfEffect)
				{
					End();
				}
			}
		}
		else if (!Ones)
		{
			for (int k = 0; k < HitTime.Length; k++)
			{
				if (!(MyTime >= HitTime[k] - 0.02f) || Hit[k])
				{
					continue;
				}
				Hit[k] = true;
				if (k == HitTime.Length - 1)
				{
					LastHit = true;
				}
				if (NonEffect)
				{
					continue;
				}
				for (int l = 0; l < TargetChar.Count; l++)
				{
					if (!TargetChar[l].IsDead)
					{
						TargetChar[l].Effect(this, Dodge[l]);
						if (LastHit)
						{
							DeadEvent(TargetChar[l]);
						}
					}
				}
				if (LastHit && !SelfEffect)
				{
					End();
				}
			}
		}
		Deadtime -= Time.fixedDeltaTime;
		if (Deadtime <= 0f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void MainCameraCGend()
	{
		if (IsAlreadyUIFalse())
		{
			UIManager.inst.UIcamera.gameObject.SetActive(value: true);
			BattleSystem.instance.Enemy3DUIAlianObject.gameObject.SetActive(value: true);
		}
		SpacialCG_HideEnemyTiming_On_Off = true;
		BattleSystem.instance.battlecamera.enabled = true;
		if ((bool)EnemyCGMainObject && UsingMainCamPos != null)
		{
			Object.Destroy(UsingMainCamPos.gameObject);
		}
		if (UseStatus != null && !UseStatus.Info.Ally)
		{
			UseStatus.TargetLook();
		}
		else if (TargetChar.Count == 0)
		{
			if (BattleSystem.instance.EnemyList.Count > 0)
			{
				BattleSystem.instance.EnemyList[0].TargetLook();
			}
		}
		else
		{
			TargetChar[0].TargetLook();
		}
		BattleSystem.instance.battlecamera.GetComponent<SmoothMove>().smoothtime = 0.2f;
		BattleSystem.instance.battlecamera.GetComponent<SmoothMove>().CamSmooth = 3f;
		if (!SpacialCG_HideEnemy)
		{
			return;
		}
		foreach (BattleChar item in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
		{
			(item as BattleEnemy).Monsmap.gameObject.SetActive(value: true);
		}
	}

	public static void BarrierCheck()
	{
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.partybarrier.SaveDamage >= 1)
		{
			BattleSystem.instance.AllyTeam.partybarrier.TakeDamage(BattleSystem.instance.AllyTeam.partybarrier.SaveDamage);
		}
	}

	public static void BarrierCheck(List<BattleChar> TargetChar)
	{
		for (int i = 0; i < TargetChar.Count; i++)
		{
			if (!TargetChar[i].IsDead && TargetChar[i].MyTeam.partybarrier.Ally && TargetChar[i].MyTeam.partybarrier.SaveDamage >= 1)
			{
				TargetChar[i].MyTeam.partybarrier.TakeDamage(TargetChar[i].MyTeam.partybarrier.SaveDamage);
			}
		}
	}

	public IEnumerator BarrierDelay()
	{
		yield return new WaitForSecondsRealtime(1f);
	}

	public void DeadEvent(BattleChar bc)
	{
		if (UseStatus != UseStatus.BattleInfo.DummyChar && bc.IsDead)
		{
			foreach (IP_Kill item in BattleSystem.instance.IReturn<IP_Kill>())
			{
				item?.KillEffect(this);
			}
			foreach (Skill_Extended allExtended in SkillData.AllExtendeds)
			{
				allExtended.SkillKill(this);
			}
		}
		if (!bc.IsDead)
		{
			return;
		}
		foreach (Skill_Extended allExtended2 in SkillData.AllExtendeds)
		{
			allExtended2.SkillKillDummy(this);
		}
	}

	public void Pause()
	{
		if (MainP == null)
		{
			MainP = GetComponent<ParticleSystem>();
		}
		MainP.Pause(withChildren: true);
		Animator[] componentsInChildren = GetComponentsInChildren<Animator>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].speed = 0f;
		}
	}

	public void Play()
	{
		if (MainP == null)
		{
			MainP = GetComponent<ParticleSystem>();
		}
		MainP.Play(withChildren: true);
		Animator[] componentsInChildren = GetComponentsInChildren<Animator>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].speed = 1f;
		}
	}
}
