using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using ChronoArkMod.ModEditor;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using PItem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class BattleSystem : MonoBehaviour
{
	public delegate void EnemyCreatInput(BattleChar Input);

	public enum BattleEndType
	{
		ClearBattle,
		LoseBattle,
		LoseBattle_NoOver
	}

	public static BattleSystem instance;

	public List<object> BattleValues = new List<object>();

	public HashSet<CharInfoSkillData> BattleInitialSkillsData = new HashSet<CharInfoSkillData>();

	public Canvas MainUICanvas;

	public Animator MainUIAni;

	public Animator Cam3DUIAni;

	public GameObject G_Ally;

	public GameObject G_Enemy;

	public GameObject EffectViewOb;

	public GameObject BuffView;

	public GameObject CardView;

	public Transform Deck;

	public GameObject BackAlpha;

	public GameObject SkillName;

	public GameObject SkillGroup;

	public GameObject BackAfterLayer;

	public GameObject EnemyUI;

	public Transform LucyBuffAlign;

	public GameObject BuffIcon;

	public GameObject AllyAllHit;

	public BattleActWindow ActWindow;

	public GameObject MapObject;

	public Text PartyBarrierText;

	public Animator PartyBarrierAni;

	public string CheatChat;

	public GameObject ManySkillAlign;

	public GameObject LucyFace;

	public GameObject LucyFaceTextPosition;

	public GameObject BattleTextObj;

	public GameObject SoundManageMain;

	public BlackMist MainMist;

	public Animator MistAni;

	public TextMeshProUGUI MistDamage;

	public GameObject BossDeathFirst;

	public GameObject BossDeath;

	public GameObject EnemyOut;

	public GameObject EnemyWaveEffect;

	public WaveData EnemyWaveData = new WaveData();

	public GameObject EnemyCountObject;

	public bool ItemSelect;

	public bool BattleEndBool;

	public bool BossBattle;

	public bool CantTurnEnd;

	public bool NoTutorial;

	public int PhoenixUnlock;

	public int TutorialHealNum;

	public BattleLogs BattleLogs;

	public Transform AllyAlign;

	public List<Transform> EnemyAlignObjects;

	public RectTransform EnemyAlignMain;

	public Transform Enemy3DUIAlianObject;

	public GDEEnemyQueueData MainQueueData;

	public List<PassiveBase> BattleExtended = new List<PassiveBase>();

	public BattleDialogue_Sample Battledialogue;

	public BattleBlackBackground BlackBackground;

	public GameObject AleartUI;

	[HideInInspector]
	public int PadIndex_Skill;

	public GameObject TrialAlign;

	[HideInInspector]
	public int PadIndex_BasicSkill;

	[HideInInspector]
	public int PadIndex_CastingSkill;

	[HideInInspector]
	public int PadIndex_SaveNum;

	private List<PadLayout> FieldLayouts = new List<PadLayout>();

	private BattleChar nowSelectChar;

	public Dictionary<string, PadLayout> BattleLayout = new Dictionary<string, PadLayout>();

	private SkillButton nowSelectSkill;

	public Dictionary<string, PadLayout> StatusLayout = new Dictionary<string, PadLayout>();

	private PadLayout BuffLayout;

	public PadLayout SkillBuffLayout;

	public int skillIndex;

	[HideInInspector]
	public int buffIndex;

	public List<SkillExtedned_IlyaP> IlyaWasteList = new List<SkillExtedned_IlyaP>();

	private List<BattleAlly> _cachedAllyList = new List<BattleAlly>();

	private int _lastAllyTeamChangeCount = -1;

	private int G_AliveCharGetFrame;

	private int G_AliveEnemyCharGetFrame;

	private int _allyTeamHash;

	private List<BattleEnemy> _cachedEnemyList = new List<BattleEnemy>();

	private int _lastEnemyTeamChangeCount = -1;

	private int _lastEnemyTeamHash;

	private List<BattleChar> G_Global = new List<BattleChar>();

	public List<SkillParticle> G_Particle = new List<SkillParticle>();

	private List<SkillParticle> GG_Particle = new List<SkillParticle>();

	public List<string> TurnSpacialCharacterParticleUseList = new List<string>();

	public BattleTeam AllyTeam = new BattleTeam();

	public EnemyTeam EnemyTeam = new EnemyTeam();

	public Transform CameraShakeOnly;

	public BattleCamera battlecamera;

	public Camera ObjectCamera;

	public Animator AllyUIAni;

	public bool ClearEnabled;

	public bool isPause;

	private bool isStarting;

	public bool TargetSelecting;

	public bool WasteMode;

	public int PadTargetIndex;

	public Skill SelectedSkill;

	public BattleAlly ActionAlly;

	public ItemBase UseingItem;

	public GDEEnemyQueueData inputdata;

	private bool testmode;

	private List<GameObject> Back_After = new List<GameObject>();

	public bool PauseManual;

	public List<ItemBase> Reward = new List<ItemBase>();

	public GameObject MonsterPos;

	public Quaternion CamInit;

	public bool ListWait;

	public bool EnemyCheck;

	public int TurnNum;

	[HideInInspector]
	public int FogTurn = 2;

	public TextMeshProUGUI FogTurnText;

	[HideInInspector]
	public BattleMap _BattleMapSc;

	public Animator TurnAni;

	public Animator SkipButtonAni;

	public GameObject SkipButtonEffect;

	public Text TurnText;

	public TimeScale timescale;

	public List<CastingSkill> CastSkills = new List<CastingSkill>();

	public List<CastingSkill> EnemyCastSkills = new List<CastingSkill>();

	public List<CastingSkill> SaveSkill = new List<CastingSkill>();

	public List<IEnumerator> DialogueDelays = new List<IEnumerator>();

	public List<IEnumerator> EffectDelays = new List<IEnumerator>();

	public List<IEnumerator> EffectDelaysAfter = new List<IEnumerator>();

	public LucyM lucyM;

	public int PartySpeed;

	public BattleCharScriptOut ScriptOut;

	public bool CurseBattle;

	public int CurseMobAdded;

	public List<GameObject> BattleWaitList = new List<GameObject>();

	private bool _DelaywaitFlag;

	[HideInInspector]
	private GameObject NowAleart;

	public List<string> CursedBuff = new List<string>
	{
		GDEItemKeys.Buff_B_CursedMob_0,
		GDEItemKeys.Buff_B_CursedMob_1,
		GDEItemKeys.Buff_B_CursedMob_2,
		GDEItemKeys.Buff_B_CursedMob_3,
		GDEItemKeys.Buff_B_CursedMob_4,
		GDEItemKeys.Buff_B_CursedMob_5
	};

	private float _WaitSec;

	public bool NowEndedTurn;

	private int beforefogturn;

	public bool IsStatusLayout
	{
		get
		{
			if (GamepadManager.IsPad)
			{
				if (GamepadManager.Get() != StatusLayout["AllyLayout"])
				{
					return GamepadManager.Get() == StatusLayout["MonsterLayout"];
				}
				return true;
			}
			return false;
		}
	}

	public List<MonoBehaviour> Targets
	{
		get
		{
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			if (SelectedSkill.IsTargetSkill)
			{
				if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_onetarget)
				{
					list.AddRange(EnemyList);
					list.Reverse();
					list.AddRange(AllyList);
				}
				else if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_self)
				{
					list.Add(SelectedSkill.Master);
				}
				else if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy || SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy || SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy_PlusRandom || SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_random_enemy)
				{
					if (!SelectedSkill.IgnoreTaunt)
					{
						bool flag = false;
						foreach (BattleEnemy enemy in EnemyList)
						{
							if (enemy.istaunt)
							{
								flag = true;
							}
							if (enemy.istaunt)
							{
								list.Add(enemy);
							}
						}
						if (!flag)
						{
							list.AddRange(EnemyList);
						}
					}
					else
					{
						list.AddRange(EnemyList);
					}
					list.Reverse();
				}
				else
				{
					list.AddRange(AllyList);
				}
				return list;
			}
			foreach (Skill skill in AllyTeam.Skills)
			{
				list.Add(skill.MyButton);
			}
			return list;
		}
	}

	public List<SkillButton> WasteSkills
	{
		get
		{
			List<SkillButton> list = new List<SkillButton>();
			foreach (Skill skill in AllyTeam.Skills)
			{
				if (skill.MyButton.CanWaste)
				{
					list.Add(skill.MyButton);
				}
			}
			return list;
		}
	}

	public List<RectTransform> WasteSkillsRt
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			if (WasteMode)
			{
				foreach (Skill skill in AllyTeam.Skills)
				{
					if (skill.MyButton.CanWaste)
					{
						list.Add(skill.MyButton.WasteButton.transform.GetChild(1).GetChild(2).GetComponent<RectTransform>());
					}
				}
			}
			return list;
		}
	}

	private List<RectTransform> BasicSkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (BattleChar aliveChar in AllyTeam.AliveChars)
			{
				if ((aliveChar as BattleAlly).MyBasicSkill.gameObject.activeInHierarchy)
				{
					list.Add((aliveChar as BattleAlly).MyBasicSkill.PadTarget);
				}
			}
			return list;
		}
	}

	private List<RectTransform> AllySkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (Skill skill in AllyTeam.Skills)
			{
				list.Add(skill.MyButton.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> CharAllBuffs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			if (nowSelectChar == null)
			{
				return list;
			}
			for (int i = 0; i < nowSelectChar.UI.BuffLayOut.transform.childCount; i++)
			{
				if (!(nowSelectChar.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>() == null) && !nowSelectChar.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>().MyBuff.IsHide && !(nowSelectChar.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>().MyBuff.BuffIcon == null))
				{
					list.Add(nowSelectChar.UI.BuffLayOut.transform.GetChild(i).GetComponent<RectTransform>());
				}
			}
			if (!nowSelectChar.Info.Ally)
			{
				list.Reverse();
			}
			return list;
		}
	}

	private List<RectTransform> SkillAllBuffs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			nowSelectSkill = AllyTeam.Skills[GamepadManager.GetTargetIndex()].MyButton;
			foreach (BuffObject skillBuff in nowSelectSkill.SkillBuffList)
			{
				if (skillBuff != null && skillBuff.SkillEx != null && !skillBuff.SkillEx.isDestroy)
				{
					list.Add(skillBuff.GetComponent<RectTransform>());
				}
			}
			list.Reverse();
			return list;
		}
	}

	private List<RectTransform> AllBuffs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			List<RectTransform> list2 = new List<RectTransform>();
			List<RectTransform> list3 = new List<RectTransform>();
			new List<BattleChar>();
			List<BattleChar> list4 = new List<BattleChar>();
			List<BattleChar> aliveChars = EnemyTeam.GetAliveChars();
			list4 = AllyTeam.GetAliveChars();
			aliveChars.Reverse();
			foreach (BattleChar item in aliveChars)
			{
				for (int num = item.UI.BuffLayOut.transform.childCount - 1; num >= 0; num--)
				{
					if (!(item.UI.BuffLayOut.transform.GetChild(num).GetComponent<BuffObject>() == null) && !item.UI.BuffLayOut.transform.GetChild(num).GetComponent<BuffObject>().MyBuff.IsHide && !(item.UI.BuffLayOut.transform.GetChild(num).GetComponent<BuffObject>().MyBuff.BuffIcon == null))
					{
						list2.Add(item.UI.BuffLayOut.transform.GetChild(num).GetComponent<RectTransform>());
					}
				}
			}
			foreach (BattleChar item2 in list4)
			{
				for (int i = 0; i < item2.UI.BuffLayOut.transform.childCount; i++)
				{
					if (!(item2.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>() == null) && !item2.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>().MyBuff.IsHide && !(item2.UI.BuffLayOut.transform.GetChild(i).GetComponent<BuffObject>().MyBuff.BuffIcon == null))
					{
						list3.Add(item2.UI.BuffLayOut.transform.GetChild(i).GetComponent<RectTransform>());
					}
				}
			}
			list.AddRange(list2);
			list.AddRange(list3);
			return list;
		}
	}

	private List<RectTransform> AllCastSkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			List<CastingSkill> list2 = new List<CastingSkill>();
			list2.AddRange(CastSkills);
			list2.AddRange(EnemyCastSkills);
			list2.AddRange(SaveSkill);
			list2 = list2.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				SkillButton[] componentsInChildren = ActWindow.CastingGroup.GetComponentsInChildren<SkillButton>();
				foreach (SkillButton skillButton in componentsInChildren)
				{
					if (list2[num].CastButton != null && skillButton == list2[num].CastButton)
					{
						list.Add(list2[num].CastButton.GetComponent<RectTransform>());
					}
				}
			}
			return list;
		}
	}

	private List<RectTransform> AllEnemy
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int num = EnemyUI.transform.childCount - 1; num >= 0; num--)
			{
				list.Add(EnemyUI.transform.GetChild(num).GetComponent<RectTransform>());
			}
			return list.OrderBy((RectTransform v) => v.GetChild(0).position.x).ToList();
		}
	}

	private List<RectTransform> AllSkillEx
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (Skill skill in AllyTeam.Skills)
			{
				for (int i = 0; i < skill.MyButton.SkillBuffList.Count; i++)
				{
					if (skill.MyButton.SkillBuffList[i] != null)
					{
						list.Add(skill.MyButton.SkillBuffList[i].GetComponent<RectTransform>());
					}
				}
			}
			return list;
		}
	}

	private List<RectTransform> AllAlly
	{
		get
		{
			List<RectTransform> temp = new List<RectTransform>();
			AllyList.ForEach(delegate(BattleAlly v)
			{
				temp.Add(v.GetComponent<RectTransform>());
			});
			return temp;
		}
	}

	public List<BattleAlly> AllyList
	{
		get
		{
			if (G_AliveCharGetFrame != Time.frameCount)
			{
				G_AliveCharGetFrame = Time.frameCount;
				int num = CalculateHash(AllyTeam.AliveChars);
				if (_lastAllyTeamChangeCount != AllyTeam.AliveChars.Count || _allyTeamHash != num)
				{
					_cachedAllyList.Clear();
					for (int i = 0; i < AllyTeam.AliveChars.Count; i++)
					{
						if (AllyTeam.AliveChars[i] is BattleAlly item)
						{
							_cachedAllyList.Add(item);
						}
					}
					_lastAllyTeamChangeCount = AllyTeam.AliveChars.Count;
					_allyTeamHash = num;
				}
			}
			return _cachedAllyList;
		}
	}

	public List<BattleEnemy> EnemyList
	{
		get
		{
			if (G_AliveEnemyCharGetFrame != Time.frameCount)
			{
				G_AliveEnemyCharGetFrame = Time.frameCount;
				int num = CalculateHash(EnemyTeam.AliveChars);
				if (_lastEnemyTeamChangeCount != EnemyTeam.AliveChars.Count || _lastEnemyTeamHash != num)
				{
					_cachedEnemyList.Clear();
					for (int i = 0; i < EnemyTeam.AliveChars.Count; i++)
					{
						if (EnemyTeam.AliveChars[i] is BattleEnemy item)
						{
							_cachedEnemyList.Add(item);
						}
					}
					_lastEnemyTeamChangeCount = EnemyTeam.AliveChars.Count;
					_lastEnemyTeamHash = num;
				}
			}
			return _cachedEnemyList;
		}
	}

	private List<BattleChar> Global
	{
		get
		{
			G_Global.Clear();
			G_Global.AddRange(AllyTeam.AliveChars);
			G_Global.AddRange(EnemyTeam.AliveChars_Vanish);
			return G_Global;
		}
	}

	public List<SkillParticle> Particles
	{
		get
		{
			GG_Particle.Clear();
			foreach (SkillParticle item in G_Particle)
			{
				if (!item.LastHit || !item.ParticleDelayEnd)
				{
					GG_Particle.Add(item);
				}
			}
			return GG_Particle;
		}
	}

	public bool EnemyClear
	{
		get
		{
			foreach (SkillParticle particle in Particles)
			{
				if (particle.NonEffect)
				{
					return false;
				}
			}
			if (ClearEnabled)
			{
				return false;
			}
			if (!isStarting)
			{
				return false;
			}
			if (EnemyTeam.AliveChars_Vanish.Count == 0 && EnemyWaveData.EnemyWaveObject.Count == 0 && EnemyWaveData.wave2out && EnemyWaveData.wave3out)
			{
				return true;
			}
			return false;
		}
	}

	public BattleChar DummyChar => AllyTeam.DummyCharAlly;

	public BattleChar DummyCharEnemy => EnemyTeam.DummyChar;

	public bool AllyClear
	{
		get
		{
			if (ClearEnabled)
			{
				return false;
			}
			if (!isStarting)
			{
				return false;
			}
			if (AllyList.Count == 0)
			{
				return true;
			}
			bool result = true;
			foreach (BattleAlly ally in AllyList)
			{
				if (!ally.IsDead)
				{
					result = false;
				}
			}
			return result;
		}
	}

	public bool DelayWait
	{
		get
		{
			if (EffectDelays.Count != 0 || DialogueDelays.Count != 0 || _DelaywaitFlag || BattleWaitList.Count != 0 || EffectDelaysAfter.Count != 0 || UIManager.GetIsdialogue)
			{
				return true;
			}
			return false;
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

	public static void GetStatUpdate()
	{
		foreach (BattleChar aliveChar in instance.AllyTeam.AliveChars)
		{
			aliveChar.Info.GetStatUpdate();
		}
		foreach (BattleChar aliveChar2 in instance.EnemyTeam.AliveChars)
		{
			aliveChar2.Info.GetStatUpdate();
		}
	}

	public List<T> IReturn<T>() where T : class
	{
		List<T> list = new List<T>();
		foreach (Item_Passive item in PlayData.Passive)
		{
			if (item.ItemScript.OnePassive)
			{
				list.Add(item.ItemScript as T);
			}
		}
		foreach (BattleChar item2 in Global)
		{
			foreach (T item3 in item2.IReturn<T>())
			{
				list.Add(item3);
			}
		}
		foreach (T item4 in AllyTeam.DummyCharAlly.IReturn<T>())
		{
			list.Add(item4);
		}
		if (string.IsNullOrEmpty(AllyTeam.LucyChar.Info.KeyData))
		{
			foreach (T item5 in AllyTeam.LucyChar.IReturn<T>())
			{
				list.Add(item5);
			}
		}
		foreach (Skill skill2 in AllyTeam.Skills)
		{
			foreach (Skill_Extended allExtended in skill2.AllExtendeds)
			{
				if (allExtended.OnePassive)
				{
					list.Add(allExtended as T);
				}
			}
		}
		Skill[] skills_Basic = AllyTeam.Skills_Basic;
		foreach (Skill skill in skills_Basic)
		{
			if (skill == null)
			{
				continue;
			}
			foreach (Skill_Extended allExtended2 in skill.AllExtendeds)
			{
				if (allExtended2.OnePassive)
				{
					list.Add(allExtended2 as T);
				}
			}
		}
		foreach (CastingSkill castSkill in CastSkills)
		{
			foreach (Skill_Extended allExtended3 in castSkill.skill.AllExtendeds)
			{
				if (allExtended3.CountingExtedned && allExtended3.OnePassive)
				{
					list.Add(allExtended3 as T);
				}
			}
		}
		foreach (CastingSkill item6 in SaveSkill)
		{
			if (!(item6.skill?.Master?.Info?.Ally ?? false))
			{
				continue;
			}
			foreach (Skill_Extended allExtended4 in item6.skill.AllExtendeds)
			{
				if (allExtended4.CountingExtedned && allExtended4.OnePassive)
				{
					list.Add(allExtended4 as T);
				}
			}
		}
		foreach (PassiveBase item7 in BattleExtended)
		{
			list.Add(item7 as T);
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			list.Add(PlayData.TSavedata.SpRule as T);
		}
		if (PlayData.TSavedata.bMist != null)
		{
			list.Add(PlayData.TSavedata.bMist as T);
		}
		foreach (object item8 in ModIReturn_Type(typeof(T)))
		{
			list.Add(item8 as T);
		}
		return list;
	}

	public List<object> ModIReturn_Type(Type t)
	{
		List<object> list = new List<object>();
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			foreach (ModDefinition modDefinition in ModManager.getModInfo(loadedMod).assemblyInfo.ModDefinitions)
			{
				list.AddRange(modDefinition.BattleSystem_ModIReturn(t));
			}
		}
		list.AddRange(ModIReturn());
		return list;
	}

	public List<object> ModIReturn()
	{
		List<object> list = new List<object>();
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			foreach (ModDefinition modDefinition in ModManager.getModInfo(loadedMod).assemblyInfo.ModDefinitions)
			{
				list.AddRange(modDefinition.BattleSystem_ModIReturn());
				list.Add(modDefinition);
			}
		}
		return list;
	}

	private int CalculateHash(List<BattleChar> chars)
	{
		int num = 17;
		foreach (BattleChar @char in chars)
		{
			num = num * 31 + (@char?.GetHashCode() ?? 0);
		}
		return num;
	}

	public List<BattleChar> GetGlobalChar()
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(AllyTeam.AliveChars);
		list.AddRange(EnemyTeam.AliveChars);
		return list;
	}

	public void Aleart(string Text)
	{
		if (NowAleart != null)
		{
			UnityEngine.Object.DestroyObject(NowAleart);
		}
		NowAleart = UnityEngine.Object.Instantiate(AleartUI, UIManager.inst.MainCanvas.transform);
		NowAleart.GetComponentInChildren<TextMeshProUGUI>().text = Text;
	}

	public void EnemyQueue(string QueueData)
	{
		DelayInput(NewEnemy(QueueData));
	}

	public int AutoPosCalculate(int NewEnemyNum)
	{
		instance.EnemyTeam.InitAliveCharFrameCount();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < EnemyList.Count; i++)
		{
			if (!EnemyList[i].UseCustomPos)
			{
				num2++;
			}
		}
		for (int j = 0; j < EnemyWaveData.EnemyWaveObject.Count; j++)
		{
			num2++;
		}
		num += num2 + NewEnemyNum;
		if (num >= 5)
		{
			num = 5;
		}
		if (num == 2)
		{
			EnemyAlignMain.sizeDelta = new Vector2(12f, 0f);
		}
		if (num == 3)
		{
			EnemyAlignMain.sizeDelta = new Vector2(16f, 0f);
		}
		if (num == 4)
		{
			EnemyAlignMain.sizeDelta = new Vector2(18f, 0f);
		}
		if (num >= 5)
		{
			EnemyAlignMain.sizeDelta = new Vector2(21f, 0f);
		}
		foreach (Transform enemyAlignObject in EnemyAlignObjects)
		{
			enemyAlignObject.gameObject.SetActive(value: false);
		}
		for (int k = 0; k < num; k++)
		{
			EnemyAlignObjects[k].gameObject.SetActive(value: true);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(EnemyAlignMain);
		int num3 = 0;
		for (int l = 0; l < EnemyList.Count; l++)
		{
			if (!EnemyList[l].UseCustomPos)
			{
				EnemyList[l].PosObject.GetComponent<SmoothMove>().Move(EnemyAlignObjects[num3].localPosition + new Vector3(0f, 0f, (float)l / 2f));
				EnemyList[l].PosObject.GetComponent<SmoothMove>().enabled = true;
				num3++;
			}
		}
		return num2;
	}

	public IEnumerator CreatWave(List<GDEEnemyData> EnemyList)
	{
		int OriginEnemynum = AutoPosCalculate(EnemyList.Count);
		for (int i = 0; i < EnemyList.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(EnemyWaveEffect, MonsterPos.transform);
			gameObject.transform.localPosition = EnemyAlignObjects[OriginEnemynum + i].localPosition;
			EnemyWaveData.EnemyWaveObject.Add(gameObject);
			yield return new WaitForSeconds(0.25f);
		}
	}

	public BattleEnemy CreatEnemy(string EnemyString, Vector3 Pos, bool CustomPos, bool Curse = false)
	{
		GDEEnemyData gDEEnemyData = new GDEEnemyData(EnemyString);
		GameObject obj = Misc.UIInst(G_Enemy);
		obj.SetActive(value: true);
		BattleEnemy component = obj.GetComponent<BattleEnemy>();
		if (!SaveManager.NowData.unlockList.FoundMonster.Contains(gDEEnemyData.Key))
		{
			SaveManager.NowData.unlockList.FoundMonster.Add(gDEEnemyData.Key);
		}
		component.init(gDEEnemyData, this);
		if (Curse)
		{
			List<string> list = new List<string>();
			list.AddRange(CursedBuff);
			foreach (BattleEnemy enemy in EnemyList)
			{
				foreach (Buff buff in enemy.Buffs)
				{
					list.Remove(buff.BuffData.Key);
				}
			}
			component.BuffAdd(list.Random(BattleRandom.Curse), component);
		}
		if (BossBattle && !component.Boss)
		{
			Pos -= new Vector3(0f, 0f, 0.3f);
		}
		component.PosObject.transform.localPosition = Pos;
		component.PosObject.transform.localScale = new Vector3(1f, 1f, 1f);
		component.CharObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (battlecamera.enabled)
		{
			component.TargetLook();
		}
		component.UseCustomPos = CustomPos;
		UnityEngine.Object.Instantiate(EnemyOut, component.PosObject.transform).transform.localPosition = new Vector3(0f, 0f, 0f);
		foreach (IP_EnemyAwake item in instance.IReturn<IP_EnemyAwake>())
		{
			item?.EnemyAwake(component);
		}
		return component;
	}

	public string CurseEnemySelect(List<GDEEnemyData> Enemydatas)
	{
		bool flag = false;
		for (int i = 0; i < Enemydatas.Count; i++)
		{
			if (CurseMobAdded == 0)
			{
				flag = true;
			}
			CurseMobAdded++;
			if (CurseMobAdded >= 4)
			{
				CurseMobAdded = 0;
			}
		}
		if (!flag || instance.BossBattle || Enemydatas.Find((GDEEnemyData a) => a.Boss) != null)
		{
			return "";
		}
		GDEEnemyData gDEEnemyData = Enemydatas.Random(BattleRandom.Curse);
		if (Enemydatas.Find((GDEEnemyData a) => !a.NotCursed) != null)
		{
			do
			{
				gDEEnemyData = Enemydatas.Random(BattleRandom.Curse);
			}
			while (gDEEnemyData.NotCursed);
			return gDEEnemyData.Key;
		}
		return gDEEnemyData.Key;
	}

	public IEnumerator WavePrestart()
	{
		yield return new WaitForFixedUpdate();
		if (EnemyList.Count != 0 || EnemyWaveData.EnemyWaveObject.Count != 0)
		{
			yield break;
		}
		if (Wave2Check() && MainQueueData.Wave2Turn - 1 <= TurnNum)
		{
			if (EnemyList.Count + MainQueueData.Wave2.Count > 5)
			{
				EnemyWaveData.wave2turn++;
				EnemyWaveData.wave3turn++;
			}
			else
			{
				yield return StartCoroutine(CreatWave(MainQueueData.Wave2));
			}
		}
		if (Wave3Check() && MainQueueData.Wave3Turn - 1 <= TurnNum)
		{
			if (EnemyList.Count + MainQueueData.Wave3.Count > 5)
			{
				EnemyWaveData.wave3turn++;
			}
			else
			{
				yield return StartCoroutine(CreatWave(MainQueueData.Wave3));
			}
		}
	}

	public IEnumerator NewEnemy(List<GDEEnemyData> Enemydatas)
	{
		int OriginEnemynum = AutoPosCalculate(Enemydatas.Count);
		string CurseKey = "";
		if (CurseBattle)
		{
			CurseKey = CurseEnemySelect(Enemydatas);
		}
		for (int i = 0; i < Enemydatas.Count; i++)
		{
			if (CurseKey == Enemydatas[i].Key)
			{
				CreatEnemy(Enemydatas[i].Key, EnemyAlignObjects[OriginEnemynum + i].localPosition, CustomPos: false, Curse: true);
				CurseKey = "";
			}
			else
			{
				CreatEnemy(Enemydatas[i].Key, EnemyAlignObjects[OriginEnemynum + i].localPosition, CustomPos: false);
			}
			yield return new WaitForSeconds(0.25f);
			CurseMobAdded++;
		}
		EnemyTeam.UpdateEnemyList();
		yield return null;
	}

	public IEnumerator NewEnemy(string EnemyQueueData)
	{
		GDEEnemyQueueData Temp = new GDEEnemyQueueData(EnemyQueueData);
		string CurseKey = "";
		if (CurseBattle)
		{
			CurseKey = CurseEnemySelect(Temp.Enemys);
		}
		if (Temp.UseCustomPosition)
		{
			for (int i = 0; i < Temp.Enemys.Count; i++)
			{
				if (CurseKey == Temp.Enemys[i].Key)
				{
					CreatEnemy(Temp.Enemys[i].Key, Temp.Pos[i], CustomPos: true, Curse: true);
					CurseKey = "";
				}
				else
				{
					CreatEnemy(Temp.Enemys[i].Key, Temp.Pos[i], CustomPos: true);
				}
				yield return new WaitForSeconds(0.25f);
			}
		}
		else
		{
			int i = AutoPosCalculate(Temp.Enemys.Count);
			for (int j = 0; j < Temp.Enemys.Count; j++)
			{
				if (CurseKey == Temp.Enemys[j].Key)
				{
					if (i + j < EnemyAlignObjects.Count)
					{
						CreatEnemy(Temp.Enemys[j].Key, EnemyAlignObjects[i + j].localPosition, CustomPos: false, Curse: true);
						CurseKey = "";
					}
				}
				else if (i + j < EnemyAlignObjects.Count)
				{
					CreatEnemy(Temp.Enemys[j].Key, EnemyAlignObjects[i + j].localPosition, CustomPos: false);
				}
				yield return new WaitForSeconds(0.25f);
			}
		}
		EnemyTeam.UpdateEnemyList();
		yield return null;
	}

	public IEnumerator NewEnemyAutoPos(string EnemyKey, EnemyCreatInput input = null)
	{
		int num = AutoPosCalculate(1);
		if (num >= 0 && num < EnemyAlignObjects.Count)
		{
			BattleChar Tempb = CreatEnemy(EnemyKey, EnemyAlignObjects[num].localPosition, CustomPos: false);
			yield return new WaitForSeconds(0.25f);
			EnemyTeam.UpdateEnemyList();
			input?.Invoke(Tempb);
			yield return null;
		}
	}

	public IEnumerator NewEnemy(string EnemyKey, Vector3 Pos)
	{
		CreatEnemy(EnemyKey, Pos, CustomPos: true);
		yield return new WaitForSeconds(0.25f);
		EnemyTeam.UpdateEnemyList();
		yield return new WaitForFixedUpdate();
		yield return null;
	}

	public IEnumerator NewEnemy(string EnemyKey, Vector3 Pos, EnemyCreatInput input = null)
	{
		BattleEnemy Tempb = CreatEnemy(EnemyKey, Pos, CustomPos: true);
		yield return new WaitForSeconds(0.25f);
		EnemyTeam.UpdateEnemyList();
		input?.Invoke(Tempb);
		yield return new WaitForFixedUpdate();
		yield return null;
	}

	private IEnumerator EffectDelaysCo()
	{
		while (true)
		{
			if (EffectDelays.Count != 0 || EffectDelaysAfter.Count != 0 || DialogueDelays.Count != 0)
			{
				while (DialogueDelays.Count != 0 || UIManager.GetIsdialogue)
				{
					while (ListWait || Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || GameObject.FindGameObjectsWithTag("Tutorial").Length != 0)
					{
						yield return new WaitForSeconds(0.1f);
					}
					_DelaywaitFlag = true;
					if (DialogueDelays.Count != 0)
					{
						GetStatUpdate();
						yield return StartCoroutine(DialogueDelays.Dequeue());
					}
					yield return new WaitForSeconds(0.1f);
				}
				_DelaywaitFlag = false;
				while (ListWait || Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || GameObject.FindGameObjectsWithTag("Tutorial").Length != 0)
				{
					yield return new WaitForSeconds(0.1f);
				}
				_DelaywaitFlag = true;
				if (EffectDelays.Count == 0 && EffectDelaysAfter.Count != 0)
				{
					EffectDelays.Add(EffectDelaysAfter.Dequeue());
				}
				if (EffectDelays.Count != 0)
				{
					try
					{
						GetStatUpdate();
						yield return StartCoroutine(EffectDelays.Dequeue());
					}
					finally
					{
						_DelaywaitFlag = false;
					}
				}
				_DelaywaitFlag = false;
				_ = DialogueDelays.Count;
			}
			else
			{
				yield return new WaitForFixedUpdate();
			}
		}
	}

	public IEnumerator BossDeathCo(BattleEnemy enemy)
	{
		ListWait = true;
		enemy.UI.CharAni.Play("EnemyV2_BossDeath");
		enemy.UI.CharShake.ShakeEndbled(35f, 10f, 240);
		Camera.main.GetComponent<Shake>().ShakeEndbled(15f, 15f, 240);
		UnityEngine.Object.Instantiate(BossDeathFirst, enemy.GetTopPos(), Quaternion.identity);
		yield return new WaitForSeconds(3.1f);
		UnityEngine.Object.Instantiate(BossDeath, enemy.GetTopPos(), Quaternion.identity);
		yield return new WaitForSeconds(0.8f);
		Camera.main.GetComponent<Shake>().ShakeEndbled(25f, 25f, 27);
		UnityEngine.Object.Destroy(enemy.gameObject);
		UnityEngine.Object.Destroy(enemy.UI.EnemyUIObject);
		UnityEngine.Object.Destroy(enemy.CharObject);
		yield return null;
		if (instance.EnemyList.Count != 0)
		{
			yield return new WaitForSeconds(2f);
		}
		ListWait = false;
	}

	public IEnumerator SkillDraw(Skill DrawSkill)
	{
		try
		{
			ActWindow.Draw(AllyTeam, itsdraw: true);
		}
		catch
		{
		}
		yield return new WaitForSeconds(0.07f);
	}

	public IEnumerator ExtendedSkillAddDelay(Skill_Extended Ex, Skill skill)
	{
		if (Ex.SpriteImage != null && skill.MyButton != null)
		{
			skill.MyButton.SEImage.gameObject.SetActive(value: true);
			skill.MyButton.SEImage.sprite = Ex.SpriteImage;
			skill.MyButton.SEImage.GetComponent<Animator>().SetBool("On", value: true);
			skill.MyButton.MainAni.Play("SkillButton_SkillExtended");
			yield return new WaitForSeconds(0.8f);
		}
	}

	public IEnumerator ExtendedSkillAddDelay(Skill skill)
	{
		skill.MyButton.MainAni.Play("SkillButton_SkillExtended");
		yield return new WaitForSeconds(0.8f);
	}

	public IEnumerator BuffAddDelay(Buff buffT, bool Text)
	{
		buffT.BuffStatUpdate();
		bool IsEffect = false;
		if (buffT.EffectOut)
		{
			yield break;
		}
		Queue<Buff> queue = new Queue<Buff>();
		foreach (BattleChar item in Global)
		{
			if (item.BuffFind(buffT.BuffData.Key))
			{
				Buff buff = item.BuffReturn(buffT.BuffData.Key);
				if (!buff.EffectOut)
				{
					queue.Enqueue(buff);
					buff.EffectOut = true;
				}
			}
		}
		foreach (Buff item2 in queue)
		{
			GameObject gameObject = null;
			if (Text)
			{
				gameObject = Misc.UIInst(BuffView);
			}
			if (item2.BChar.Info.Ally)
			{
				if (Text)
				{
					gameObject.transform.position = item2.BChar.GetPos();
				}
				if (!string.IsNullOrEmpty(item2.BuffData.AllyBuffEffect_Path) && item2.BE == null)
				{
					IsEffect = true;
					BattleAlly battleAlly = item2.BChar as BattleAlly;
					BuffEffect buffEffect = (item2.BE = Misc.UIInstAddressable(item2.BuffData.AllyBuffEffect_Path, battleAlly.BuffEffectLayer_3, AddressableLoadManager.ManageType.Stage).GetComponent<BuffEffect>());
					switch (buffEffect.Layer)
					{
					case 0:
						buffEffect.transform.SetParent(battleAlly.BuffEffectLayer_1);
						break;
					case 1:
						buffEffect.transform.SetParent(battleAlly.BuffEffectLayer_2);
						break;
					case 2:
						buffEffect.transform.SetParent(battleAlly.BuffEffectLayer_3);
						break;
					}
					buffEffect.OnEvent.Invoke();
				}
			}
			else
			{
				if (Text)
				{
					gameObject.transform.position = item2.BChar.GetTopPos();
				}
				if (!string.IsNullOrEmpty(item2.BuffData.EnemyBuffEffect_Path) && item2.BE == null)
				{
					IsEffect = true;
					BattleEnemy battleEnemy = item2.BChar as BattleEnemy;
					BuffEffect component = AddressableLoadManager.Instantiate(item2.BuffData.EnemyBuffEffect_Path, AddressableLoadManager.ManageType.Stage, battleEnemy.MyUIObject.custom.Center).GetComponent<BuffEffect>();
					component.MainSprite = battleEnemy.UI.CharImage.GetComponent<SpriteRenderer>();
					item2.BE = component;
					if (component.Head)
					{
						component.transform.SetParent(battleEnemy.MyUIObject.custom.Head);
						component.transform.localPosition = Vector3.zero;
					}
					if (component.Center)
					{
						component.transform.SetParent(battleEnemy.MyUIObject.custom.Center);
						component.transform.localPosition = Vector3.zero;
					}
					if (component.Floor)
					{
						component.transform.SetParent(battleEnemy.MyUIObject.custom.Center);
						component.transform.localPosition = Vector3.zero;
						component.transform.position = new Vector3(component.transform.position.x, 1f, component.transform.position.z - 0.5f);
					}
					component.OnEvent.Invoke();
				}
			}
			if (Text)
			{
				gameObject.GetComponent<BuffView>().InputBuff(item2, item2.BChar.Info.Ally, add: true);
				gameObject.SetActive(value: true);
			}
			if (Text || IsEffect)
			{
				if (SaveManager.NowData.GameOptions.FastBattle)
				{
					yield return new WaitForFixedUpdate();
				}
				else
				{
					yield return new WaitForSeconds(0.1f);
				}
			}
		}
		if (buffT.BuffData.Caution && PlayData.CautionBuffs.Find((string b) => b == buffT.BuffData.Key) == null)
		{
			PlayData.CautionBuffs.Add(buffT.BuffData.Key);
			buffT.CautionView = true;
			if (buffT.BuffIcon != null)
			{
				buffT.BuffIconScript.OnPointerEnter();
			}
			Text = true;
		}
		if (Text || IsEffect)
		{
			if (SaveManager.NowData.GameOptions.FastBattle)
			{
				yield return new WaitForSeconds(0.1f);
			}
			else
			{
				yield return new WaitForSeconds(0.35f);
			}
		}
	}

	public IEnumerator BuffDeleteDelay(Buff buff, bool Text)
	{
		if (Text)
		{
			GameObject gameObject = Misc.UIInst(BuffView);
			if (buff.BChar.Info.Ally)
			{
				gameObject.transform.position = buff.BChar.GetPos();
			}
			else
			{
				gameObject.transform.position = buff.BChar.GetTopPos();
			}
			gameObject.GetComponent<BuffView>().InputBuff(buff, buff.BChar.Info.Ally, add: false);
			gameObject.SetActive(value: true);
		}
		if (buff.BE != null)
		{
			buff.BE.OffEvent.Invoke();
			UnityEngine.Object.Destroy(buff.BE.gameObject, 2.5f);
		}
		if (Text || buff.BE != null)
		{
			yield return new WaitForSeconds(0.5f);
		}
	}

	public IEnumerator DebuffResist(Buff buff)
	{
		GameObject gameObject = Misc.UIInst(BuffView);
		if (buff.BChar.Info.Ally)
		{
			gameObject.transform.position = buff.BChar.GetPos();
		}
		else
		{
			gameObject.transform.position = buff.BChar.GetTopPos();
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT && PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_ToothBottle) != null)
			{
				(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_ToothBottle).ItemScript as ToothBottle).TickDamage(buff);
			}
		}
		gameObject.GetComponent<BuffView>().InputBuff(buff, buff.BChar.Info.Ally, add: false, resis: true);
		gameObject.SetActive(value: true);
		yield return new WaitForSeconds(0.5f);
	}

	public static int FogDamageReturn()
	{
		int result = 4 + 4 * (instance.TurnNum - instance.FogTurn);
		if (SaveManager.Difficalty == 2)
		{
			result = 6 + 6 * (instance.TurnNum - instance.FogTurn);
		}
		return result;
	}

	public IEnumerator TurnUpdate()
	{
		TurnNum++;
		BattleRandom.NextTurn();
		TurnAni.gameObject.SetActive(value: true);
		TurnAni.Play("TurnUpdate", 0, 0f);
		yield return new WaitForSeconds(0.2f);
		TurnText.text = TurnNum.ToString();
		MainMist.MistAni.SetInteger("Phase", FogTurn - TurnNum);
		if (FogTurn == TurnNum)
		{
			MistAni.Play("MistOn");
			FogTurnText.gameObject.SetActive(value: false);
			MistDamage.gameObject.SetActive(value: true);
		}
		MistDamage.text = FogDamageReturn().ToString();
		yield return new WaitForSeconds(0.5f);
		if (Wave2Check())
		{
			if (EnemyList.Count == 0 && EnemyWaveData.wave2turn - 2 >= TurnNum)
			{
				EnemyWaveData.wave2turn--;
			}
			if (EnemyWaveData.wave2turn == TurnNum || EnemyList.Count == 0)
			{
				EnemyWaveData.wave2out = true;
				EnemyComeClear();
				yield return StartCoroutine(NewEnemy(MainQueueData.Wave2));
			}
			else if (EnemyWaveData.wave2turn - 1 == TurnNum)
			{
				if (EnemyList.Count + MainQueueData.Wave2.Count > 5)
				{
					EnemyWaveData.wave2turn++;
					EnemyWaveData.wave3turn++;
				}
				else
				{
					yield return StartCoroutine(CreatWave(MainQueueData.Wave2));
				}
			}
		}
		if (!Wave3Check())
		{
			yield break;
		}
		if (EnemyList.Count == 0 && EnemyWaveData.wave2turn <= TurnNum && EnemyWaveData.wave3turn - 2 >= TurnNum)
		{
			EnemyWaveData.wave3turn--;
		}
		if (EnemyWaveData.wave3turn == TurnNum || EnemyList.Count == 0)
		{
			EnemyWaveData.wave3out = true;
			EnemyComeClear();
			yield return StartCoroutine(NewEnemy(MainQueueData.Wave3));
		}
		else if (EnemyWaveData.wave3turn - 1 == TurnNum)
		{
			if (EnemyList.Count + MainQueueData.Wave3.Count > 5)
			{
				EnemyWaveData.wave3turn++;
			}
			else
			{
				yield return StartCoroutine(CreatWave(MainQueueData.Wave3));
			}
		}
	}

	public bool Wave2Check()
	{
		if (EnemyWaveData.wave2out)
		{
			return false;
		}
		if (MainQueueData.Wave2 != null && EnemyWaveData.wave2turn > 1)
		{
			return true;
		}
		return false;
	}

	public bool Wave3Check()
	{
		if (EnemyWaveData.wave3out)
		{
			return false;
		}
		if (MainQueueData.Wave3 != null && EnemyWaveData.wave3turn > 1 && EnemyWaveData.wave3turn != EnemyWaveData.wave2turn)
		{
			return true;
		}
		return false;
	}

	public void EnemyComeClear()
	{
		int num;
		for (num = 0; num < EnemyWaveData.EnemyWaveObject.Count; num++)
		{
			GameObject obj = EnemyWaveData.EnemyWaveObject[num];
			EnemyWaveData.EnemyWaveObject.RemoveAt(num);
			num--;
			UnityEngine.Object.Destroy(obj);
		}
	}

	public IEnumerator CastSkill()
	{
		if (CastSkills.Count == 0)
		{
			yield break;
		}
		CastingSkill Temp = CastSkills[0];
		try
		{
			CastSkills.RemoveAt(0);
			ActWindow.On = false;
			BattleChar.SkillNameOutOrigin(this, Temp.skill.MySkill.Name, ally: true);
		}
		catch
		{
		}
		yield return new WaitForSeconds(0.6f);
		try
		{
			ActWindow.CastingWaste(Temp);
			if (Temp.Target.NullCheck())
			{
				Temp.Target = GetRandomUse(Temp.Usestate, Temp.skill);
			}
			Temp.Use();
		}
		catch
		{
		}
		while (Particles.Count != 0 || ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
	}

	public IEnumerator Wait(float Sec = 0f)
	{
		yield return new WaitForSeconds(Sec);
		while (Particles.Count != 0 || ListWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
	}

	public IEnumerator ForceAction(Skill skill, BattleChar Target, bool UseButton, bool Debuff, bool Quick, Skill skilltarget = null)
	{
		if (UseButton && skill.MyButton == null)
		{
			yield break;
		}
		if (!UseButton)
		{
			skill.FreeUse = true;
		}
		ActWindow.On = false;
		while (GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || GameObject.FindGameObjectsWithTag("Tutorial").Length != 0 || ListWait || Particles.Count != 0)
		{
			yield return new WaitForSeconds(0.1f);
		}
		skill.ForceAction = true;
		if (skill.Master.Info.Ally)
		{
			BattleChar.SkillNameOutOrigin(this, skill.MySkill.Name, ally: true);
			ActWindow.Cast = true;
			if (!Quick)
			{
				GameObject Temptooltip = ToolTipWindow.SkillToolTip(instance.ActWindow.ItemSkillView, skill, skill.Master as BattleAlly, 0, 1, tooltipdestroy: true, ViewSkill: true);
				Temptooltip.transform.SetParent(instance.ActWindow.ItemSkillView);
				yield return StartCoroutine(WaitForSecondSkip(1.5f));
				UnityEngine.Object.Destroy(Temptooltip);
			}
			try
			{
				if (skill.IsTargetSkill)
				{
					bool flag = false;
					try
					{
						if (Target == null || Target.GetStat.Vanish || Target.IsDead)
						{
							flag = true;
						}
					}
					catch
					{
					}
					if (flag)
					{
						int num = 0;
						RandomClass randomClass = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
						while (true)
						{
							num++;
							BattleChar battleChar = instance.GetGlobalChar().Random(randomClass);
							if (IsSelect(battleChar, skill))
							{
								Target = battleChar;
								break;
							}
							if (num >= 100)
							{
								StopCoroutine("ForceAction");
								ActWindow.Cast = false;
								break;
							}
						}
					}
				}
				ActionAlly = skill.Master as BattleAlly;
				SelectedSkill = skill;
				if (!Debuff)
				{
					SelectedSkill.FreeUse = true;
				}
				if (!skill.IsTargetSkill)
				{
					if (skilltarget != null)
					{
						SkillTargetAdd(skilltarget);
					}
					else
					{
						SkillTargetAdd(skill);
					}
				}
				else
				{
					SkillTargetAdd(Target);
				}
			}
			catch
			{
			}
			yield return new WaitForSeconds(0.7f);
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
			ActWindow.Cast = false;
		}
		else
		{
			CastingSkill skill2 = new CastingSkill
			{
				skill = skill,
				Target = Target,
				Usestate = skill.Master,
				CastSpeed = 0,
				IsEnemyForceTarget = true
			};
			yield return StartCoroutine(EnemyActionScene(skill2, IsDelayWait: false));
			EnemyCheck = false;
			StartCoroutine(ActAfter());
		}
	}

	public BattleChar GetRandomUse(BattleChar Bchar, Skill skill)
	{
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
		{
			return null;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
		{
			return null;
		}
		int num = 0;
		RandomClass randomClass = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
		do
		{
			num++;
			BattleChar battleChar = instance.GetGlobalChar().Random(randomClass);
			if (IsSelect(battleChar, skill))
			{
				return battleChar;
			}
		}
		while (num < 100);
		return null;
	}

	public List<Skill> SkillTargetReturn_GetallList(Skill UseSkill)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(AllyTeam.Skills);
		list.Remove(UseSkill);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (SkillTargetReturn(UseSkill, list[num]))
			{
				list.RemoveAt(num);
			}
		}
		return list;
	}

	public bool SkillTargetReturn(Skill UseSkill, Skill targetskill)
	{
		if (UseSkill.OriginalSelectSkill != null && UseSkill.OriginalSelectSkill.CharinfoSkilldata == targetskill.CharinfoSkilldata)
		{
			return true;
		}
		if (UseSkill == targetskill)
		{
			return true;
		}
		foreach (Skill_Extended allExtended in UseSkill.AllExtendeds)
		{
			if (allExtended.SkillTargetSelectExcept(targetskill))
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerator SkillRandomUseIenum(BattleChar BChar, Skill skill, bool Debuff = false, bool Quick = false, bool UseButton = true)
	{
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
		{
			List<Skill> list = new List<Skill>();
			list.AddRange(BChar.MyTeam.Skills);
			list.Remove(skill);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (SkillTargetReturn(skill, list[num]))
				{
					list.RemoveAt(num);
				}
			}
			if (list.Count != 0)
			{
				yield return StartCoroutine(instance.ForceAction(skill, null, UseButton, Debuff, Quick, list.Random(skill.Master.GetRandomClass().Target)));
			}
			yield break;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
		{
			yield return StartCoroutine(instance.ForceAction(skill, null, UseButton, Debuff, Quick, skill));
			yield break;
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_choiceskill)
		{
			if (skill.ChoiceSkillList.Any())
			{
				RandomClass randomClass = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
				Skill skill2 = skill.ChoiceSkillList.Random(randomClass);
				yield return SkillRandomUseIenum(BChar, skill2, Debuff, Quick, UseButton);
			}
			yield break;
		}
		int num2 = 0;
		RandomClass randomClass2 = RandomClass.CreateRandomClass(skill.Master.GetRandomClass().Target);
		do
		{
			num2++;
			BattleChar target = instance.GetGlobalChar().Random(randomClass2);
			if (IsSelect(target, skill))
			{
				yield return StartCoroutine(instance.ForceAction(skill, target, UseButton, Debuff, Quick));
				break;
			}
		}
		while (num2 < 100);
	}

	public static IEnumerator I_OtherSkillSelect(List<Skill> Skills, SkillButton.SkillClickDel Delegate, string Desc, bool back = false, bool ManaView = true, bool HideButtonView = true, bool ShowMySkillBtn = false, bool ShowFace = true)
	{
		bool flag = Skills.Any((Skill skill2) => skill2.IsNowCounting);
		Dictionary<Skill, Skill> skillMapping = new Dictionary<Skill, Skill>();
		List<Skill> list = new List<Skill>();
		if (flag)
		{
			foreach (Skill Skill in Skills)
			{
				if (Skill.IsNowCounting)
				{
					Skill skill = Skill.CloneSkill(Perfect: true);
					skillMapping[skill] = Skill;
					list.Add(skill);
				}
				else
				{
					list.Add(Skill);
					skillMapping[Skill] = Skill;
				}
			}
		}
		else
		{
			list = Skills;
		}
		SkillButton.SkillClickDel effectiveDelegate = Delegate;
		if (flag)
		{
			effectiveDelegate = delegate(SkillButton button)
			{
				Skill myskill = skillMapping[button.Myskill];
				Skill myskill2 = button.Myskill;
				try
				{
					button.Myskill = myskill;
					Delegate(button);
				}
				finally
				{
					button.Myskill = myskill2;
				}
			};
		}
		List<Skill> Tempskills = new List<Skill>();
		Tempskills.AddRange(list);
		if (Tempskills.Count != 0)
		{
			while (!Misc.NullCheck(UIManager.NowActiveUI) && UIManager.NowActiveUI.gameObject != UIManager.inst.CharstatUI)
			{
				yield return new WaitForSeconds(0.2f);
			}
			OhterSkillSelect(Tempskills, effectiveDelegate, Desc, back, ManaView, HideButtonView, ShowMySkillBtn, ShowFace);
			while (!Misc.NullCheck(UIManager.NowActiveUI) && UIManager.NowActiveUI.gameObject != UIManager.inst.CharstatUI)
			{
				yield return new WaitForSeconds(0.2f);
			}
		}
	}

	public IEnumerator WaitForSecondSkip(float Second)
	{
		_WaitSec = Second;
		while ((double)_WaitSec > 0.0)
		{
			_WaitSec -= Time.deltaTime;
			yield return null;
		}
		yield return null;
	}

	private static void OhterSkillSelect(List<Skill> Skills, SkillButton.SkillClickDel Delegate, string Desc, bool back = false, bool ManaView = true, bool HideButtonView = true, bool ShowMySkillBtn = false, bool ShowFace = true)
	{
		SelectSkillList.NewSelectSkillList(back, Desc, Skills, Delegate, ManaView, HideButtonView, ShowMySkillBtn, ShowFace);
	}

	public void TrashEnter()
	{
	}

	public void TrashExit()
	{
	}

	public void Start()
	{
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("Battle"));
		TurnNum = 0;
		instance = this;
		BattleRandom.init();
		if (MasterAudio.Instance == null)
		{
			UnityEngine.Object.Instantiate(SoundManageMain);
		}
		ActWindow.gameObject.SetActive(value: false);
		for (int i = 0; i < EnemyList.Count; i++)
		{
			EnemyList[i].DestroyObject();
		}
		for (int j = 0; j < MapObject.transform.childCount; j++)
		{
			UnityEngine.Object.Destroy(MapObject.transform.GetChild(j).gameObject);
		}
		CamInit = default(Quaternion);
		BackAlpha.SetActive(value: true);
		BackAlpha.GetComponent<Image>().canvasRenderer.SetAlpha(0f);
		BattleLoad();
		if (!string.IsNullOrEmpty(PlayData.BattlePreset))
		{
			BattlePreset(PlayData.BattlePreset);
		}
		if (PlayData.TSavedata.Party.Count == 0 || testmode)
		{
			TestBattle();
		}
		else
		{
			if (LoadManager.Ins == null)
			{
				UnityEngine.Object.Instantiate(Resources.Load("Prefebs/LoadManager"));
			}
			LoadManager.Ins.FadeSimpleOut();
			MapLoad(AddressableLoadManager.Instantiate(new GDEBattleMapsData(PlayData.BattleMap).MapPrefab_Path, AddressableLoadManager.ManageType.Stage, MapObject.transform));
			Reward = InventoryManager.RewardKey(PlayData.BattleReward);
			if (PlayData.NomalBattle && StageSystem.instance.Map.StageData.BattleSoulStoneNum != 0)
			{
				Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, StageSystem.instance.Map.StageData.BattleSoulStoneNum));
			}
			if (string.IsNullOrEmpty(PlayData.BattlePreset))
			{
				foreach (Character item in PlayData.TSavedata.Party)
				{
					CreatAlly(item);
				}
			}
		}
		PlayData.BattlePreset = "";
		Back_After = GameObject.FindGameObjectsWithTag("Back_After").ToList();
		foreach (GameObject item2 in Back_After)
		{
			Vector2 vector = item2.transform.position;
			item2.transform.SetParent(BackAfterLayer.transform);
			item2.transform.position = vector;
		}
		PartyInventory.InvenM.ItemUpdateFromInven();
		BattleInit();
		if (testmode)
		{
			PlayData.TSavedata.StageNum = 2;
			MainQueueData = new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TestQueue);
			if (!string.IsNullOrEmpty(ModEditorV2.TestBattleQueue))
			{
				MainQueueData = new GDEEnemyQueueData(ModEditorV2.TestBattleQueue);
			}
			PlayData.BattleQueue = MainQueueData.Key;
		}
		else
		{
			MainQueueData = new GDEEnemyQueueData(PlayData.BattleQueue);
		}
		CustomBGM();
	}

	public void CustomBGM()
	{
		if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Shiranui_Queue)
		{
			MasterAudio.PlaySound("Shiranui_Battle");
		}
		if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Casino_Queue)
		{
			MasterAudio.PlaySound("CasinoBoss_Loop");
		}
	}

	private IEnumerator ClearBattle()
	{
		yield return new WaitForSeconds(0.2f);
		ActWindow.On = false;
		PauseManual = true;
		BattleEndBool = true;
		ActWindow.On = false;
		yield return new WaitForSeconds(0.25f);
		while (Particles.Count != 0 || ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ActWindow.On = false;
		PauseManual = true;
		BattleEndBool = true;
		ActWindow.On = false;
		foreach (ItemBase item in PlayData.TSavedata.Passive_Itembase)
		{
			if (item != null && item is Item_Passive && (item as Item_Passive).ItemScript != null && (item as Item_Passive).ItemScript is PassiveItemBase)
			{
				((item as Item_Passive).ItemScript as PassiveItemBase).BattleEndarkitem();
			}
		}
		while (Particles.Count != 0 || ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		foreach (BattleAlly ally in AllyList)
		{
			ally.Info.Hp = ally.Recovery;
			ally.MyBasicSkill.MainAni.SetBool("Using", value: false);
			if (ally.Info.Hp <= 0 && ally.Info.GetData.Key != GDEItemKeys.Character_Phoenix)
			{
				ally.IsDead = true;
			}
			if (ally.IsDead)
			{
				ally.Info.Hp = 0;
			}
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			if (!item2.Incapacitated && item2.Hp <= 0)
			{
				item2.Hp = 1;
			}
		}
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.5f);
		foreach (BattleChar item3 in Global)
		{
			item3.enabled = false;
		}
		UIManager.DestroyAllUI();
		if (testmode)
		{
			yield break;
		}
		if (!PlayData.StoryPart)
		{
			if (SaveManager.NowData.unlockList.UnlockRecord == null)
			{
				SaveManager.NowData.unlockList.UnlockRecord = new List<string>();
			}
			if (SaveManager.NowData.unlockList.UnlockRecord.Count >= 5)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_SilverStein, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_SilverStein, igdifficulty: true, character: true);
			}
			if (BossBattle)
			{
				if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_Witch && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_WitchRelic));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_Golem && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_GolemRelic));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_TimeEater && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_TimeRelic));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_MainBoss_Luby && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_TwinsRelic));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_MBoss2_0 && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_TankRelic));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_Joker && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_JokerCard));
				}
				else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_BombClown && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 22))
				{
					Reward.Add(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_BombClown_DropSkill)));
				}
				else if (!(MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_DorchiX))
				{
					if (MainQueueData.Key == GDEItemKeys.EnemyQueue_CrimsonQueue_GunManBoss)
					{
						UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Phoenix, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Phoenix, igdifficulty: true, character: true);
					}
					else if (MainQueueData.Key == GDEItemKeys.EnemyQueue_Shiranui_Queue)
					{
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Passive_Shiranui_Relic));
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
					}
					else if (RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 15))
					{
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
					}
					else if (SaveManager.NowData.GameOptions.Difficulty == 2)
					{
						Reward.Add(ItemBase.GetItem(PlayData.GetEquipRandom(RandomManager.RandomDropToClass(RandomClassKey.BattleClear, new GDERandomDropData(GDEItemKeys.RandomDrop_BossEquipRandomDropEx)))));
					}
					else
					{
						Reward.Add(ItemBase.GetItem(PlayData.GetEquipRandom(RandomManager.RandomDropToClass(RandomClassKey.BattleClear, new GDERandomDropData(GDEItemKeys.RandomDrop_BossEquipRandomDrop)))));
					}
				}
				if (PlayData.TSavedata.StageNum <= 4)
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_FriendShipPouch));
				}
				SaveManager.NowData.statistics.BossKIllAdd(MainQueueData.Key);
			}
			if (PlayData.TSavedata.SpRule == null || !(PlayData.TSavedata.SpRule is SR_Ones))
			{
				if (PlayData.TSavedata.StageNum == 0 && BossBattle)
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare));
					if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_StartPublicSkill))
					{
						Reward.Add(ItemBase.GetItem(new GDESkillData(PlayData.PublicRandomSkill())));
					}
				}
				else if (BossBattle)
				{
					List<int> list = new List<int>();
					list.Add(85);
					list.Add(10);
					list.Add(5);
					switch (RandomManager.RandomListPer(RandomClassKey.BattleClear, list))
					{
					case 0:
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
						break;
					case 1:
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookSuport));
						break;
					default:
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
						break;
					}
				}
			}
			if (BossBattle && RandomManager.RandomPer(RandomClassKey.BattleClear, 100, 25))
			{
				Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
			}
			if (PlayData.TSavedata.StageNum == 1 && BossBattle)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Golem, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_Golem);
			}
			if (PlayData.TSavedata.StageNum == 2 && BossBattle)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Joker, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_S2_Joker);
			}
			if (PlayData.TSavedata.StageNum == 3 && BossBattle)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Trisha, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Trisha, igdifficulty: true, character: true);
			}
			if (PlayData.TSavedata.StageNum == 4 && BossBattle)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Charon, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_ShadowPriest, igdifficulty: true, character: true);
				if (SaveManager.NowData.storydata.MainStoryProgress >= 2)
				{
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_TimeEater, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_S2_TimeEater);
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_TheLight, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_S3_TheLight);
				}
				SaveManager.CharacterItemUnlock();
				if (PlayData.TSavedata.bMist != null)
				{
					if (PlayData.TSavedata.bMist.Level == 3)
					{
						UnlockWindow.UnlockUseKey("BloodyMistLV4", AddressableLoadManager.LoadAsyncCompletion<Sprite>(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_BloodyMist).Sprites_Path[3], AddressableLoadManager.ManageType.Stage), SaveManager.NowData.unlockList.UnlockSpecialRuleKey, ScriptLocalization.System_Mode.BloodyMist, ScriptLocalization.UI_Tooltip.BMist_BMist_Lv4Unlock);
					}
					if (PlayData.TSavedata.bMist.Level == 4 && PlayData.TSavedata.bMist.Level4DoubleBoss)
					{
						if (SaveManager.Difficalty == 2)
						{
							SaveManager.NowData.statistics.BestBloodmistinExpert = 5;
						}
						else
						{
							SaveManager.NowData.statistics.BestBloodmistinNomal = 5;
						}
						UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Morph, codeunlock: false);
						if (SteamManager.Initialized)
						{
							SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[30]);
						}
					}
				}
				if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.EndisStage4)
				{
					PlayData.TSavedata.SpRule.ChellangeClear();
					PlayData.TSavedata.SpRule.ChellangeClearUnlockAndReward();
				}
			}
			if (PlayData.TSavedata.StageNum == 0 && BossBattle)
			{
				SaveManager.NowData.Stage1ClearNum++;
				if (SaveManager.NowData.Stage1ClearNum >= 2)
				{
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_MBoss_0, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_MBoss_0);
				}
			}
		}
		if (BossBattle && PlayData.TSavedata.TheInquisition)
		{
			PlayData.TSavedata.TheInquisition = false;
		}
		if (BossBattle)
		{
			if (StageSystem.instance.StageData != null && StageSystem.instance.StageData.BattleBossSouleStoneNum >= 1)
			{
				Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, StageSystem.instance.StageData.BattleBossSouleStoneNum));
			}
			PlayData.TSavedata.BossClear = true;
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_DorchiX)
			{
				SaveManager.NowData.DorchiKill++;
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_Witch)
			{
				SaveManager.NowData.WitchKill++;
				if (SaveManager.NowData.WitchKill >= 4)
				{
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Sizz, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Sizz, igdifficulty: true, character: true);
				}
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_Golem)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Mement, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Mement, igdifficulty: true, character: true);
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_S4_King)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Ilya, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Ilya, igdifficulty: true, character: true);
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_S2_Joker)
			{
				SaveManager.NowData.JokerKill++;
				if (SaveManager.NowData.JokerKill >= 2)
				{
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Narhan, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Control, igdifficulty: true, character: true);
				}
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_S3_TheLight)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_PharosLeader, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_S3_PharosLeader);
			}
			if (PlayData.BattleQueue == GDEItemKeys.EnemyQueue_Queue_S2_TimeEater)
			{
				UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_BombClown, SaveManager.NowData.unlockList.UnlockBoss, GDEItemKeys.EnemyQueue_Queue_S2_BombClown);
			}
			int[] array = new int[6] { 0, 2, 1, 2, 3, 4 };
			int[] array2 = new int[6] { 2, 3, 2, 3, 5, 6 };
			int[] array3 = new int[6] { 2, 5, 3, 6, 6, 7 };
			if (!PlayData.TSavedata.HopeModeBossCradit)
			{
				if (SaveManager.NowData.GameOptions.Difficulty == 0)
				{
					if (array2[PlayData.TSavedata.StageNum] != 0)
					{
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array2[PlayData.TSavedata.StageNum]));
					}
				}
				else if (SaveManager.NowData.GameOptions.Difficulty == 1)
				{
					if (array[PlayData.TSavedata.StageNum] != 0)
					{
						Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array[PlayData.TSavedata.StageNum]));
					}
				}
				else if (SaveManager.NowData.GameOptions.Difficulty == 2)
				{
					Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array3[PlayData.TSavedata.StageNum]));
				}
				PlayData.TSavedata.HopeModeBossCradit = true;
			}
			Action completionCallback = delegate
			{
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("StoryBGM");
			};
			MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
			MasterAudio.PlaySound("Clear");
		}
		foreach (ItemBase item4 in PlayData.TSavedata.Inventory)
		{
			_ = item4 is Item_SkillBase;
		}
		foreach (IP_BattleEndRewardChange item5 in IReturn<IP_BattleEndRewardChange>())
		{
			item5?.BattleEndRewardChange();
		}
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		if (Reward.Count != 0)
		{
			yield return new WaitForSeconds(0.5f);
			InventoryManager.Reward(Reward);
		}
		yield return new WaitForSeconds(0.5f);
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.5f);
		BattleEnd();
	}

	private IEnumerator LoseBattle()
	{
		PauseManual = true;
		foreach (BattleChar item in Global)
		{
			item.enabled = false;
		}
		foreach (BattleChar aliveChar in EnemyTeam.AliveChars)
		{
			foreach (IP_BossBattleLose item2 in aliveChar.IReturn<IP_BossBattleLose>())
			{
				item2?.BossLose();
			}
		}
		foreach (Character item3 in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item4 in item3.Equip)
			{
				if (item4 != null)
				{
					Item_Equip item_Equip = item4 as Item_Equip;
					if (item_Equip.ItemScript_Snapshot != null && item_Equip.ItemScript != item_Equip.ItemScript_Snapshot)
					{
						item_Equip.ItemScript = item_Equip.ItemScript_Snapshot;
					}
				}
			}
		}
		DataCollectMgr.GameEnd(Win: false);
		instance = null;
		UIManager.inst.UIcamera.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(1f);
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		GamepadManager.LayoutReset();
		UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().Init();
		SceneManager.UnloadSceneAsync("Battle");
		SceneManager.LoadScene("Field");
		if (!testmode)
		{
			Action completionCallback = delegate
			{
				MasterAudio.StopBus("BattleBGM");
				MasterAudio.StopBus("StoryBGM");
			};
			Action completionCallback2 = delegate
			{
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("StoryBGM");
			};
			MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
			MasterAudio.FadeBusToVolume("BGM", 0f, 1f, completionCallback2, willStopAfterFade: true, willResetVolumeAfterFade: true);
			MasterAudio.FadeBusToVolume("Ambi", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
			SaveManager.AudioInit();
		}
	}

	private void PadLayoutSetting()
	{
		if (BattleLayout.Count != 0)
		{
			return;
		}
		FieldLayouts.AddRange(GamepadManager.GetList());
		GamepadManager.GetList().Clear();
		if (instance.MainQueueData.Key != GDEItemKeys.EnemyQueue_Queue_TutorialBattle1)
		{
			if (PartyInventory.Ins.gameObject.activeInHierarchy)
			{
				PartyInventory.Ins.PadLayoutSetting();
			}
			if (PartyInventory.Ins.PassiveLayout != null)
			{
				BattleLayout.Add("PassiveLayout", PartyInventory.Ins.PassiveLayout);
			}
			BattleLayout.Add("InvenLayout", PartyInventory.Ins.InvenLayout);
		}
		int num = 10;
		PadLayout value = new PadLayout
		{
			ColumnNum = 1,
			Index = num++,
			TargetType = typeof(SkillButton),
			LayoutType = typeof(BattleActWindow),
			Size = new Vector2(410f, 70f),
			Pos = new Vector3(-5.68f, 0f, 0f),
			DontDestroy = true,
			OnlyMoveVertical = true
		};
		BattleLayout.Add("SkillLayout", value);
		SkillBuffLayout = new PadLayout
		{
			ColumnNum = 100,
			Index = num++,
			TargetType = typeof(BuffObject),
			LayoutType = typeof(BattleSystem),
			Size = new Vector2(62f, 62f),
			DontDestroy = true,
			CanChangeLayoutNext = false
		};
		PadLayout value2 = new PadLayout
		{
			ColumnNum = 100,
			Index = num++,
			TargetType = typeof(BattleEnemy),
			LayoutType = typeof(BattleSystem),
			UseBox = false,
			DontDestroy = true,
			IgnoreTooltip = true
		};
		StatusLayout.Add("MonsterLayout", value2);
		PadLayout value3 = new PadLayout
		{
			ColumnNum = 4,
			Index = num++,
			TargetType = typeof(BattleAlly),
			LayoutType = typeof(BattleSystem),
			UseBox = true,
			DontDestroy = true,
			Size = new Vector2(425f, 139f),
			Pos = new Vector3(35f, 0f)
		};
		StatusLayout.Add("AllyLayout", value3);
		BuffLayout = new PadLayout
		{
			ColumnNum = 100,
			Index = num++,
			TargetType = typeof(BuffObject),
			LayoutType = typeof(BattleSystem),
			Size = new Vector2(62f, 62f),
			DontDestroy = true,
			CanChangeLayout = false
		};
		PadLayout value4 = new PadLayout
		{
			ColumnNum = 4,
			Index = num++,
			TargetType = typeof(BasicSkill),
			LayoutType = typeof(BattleAlly),
			Size = new Vector2(155f, 155f),
			DontDestroy = true
		};
		BattleLayout.Add("BasicSkillLayout", value4);
		PadLayout value5 = new PadLayout
		{
			ColumnNum = 1,
			Index = num++,
			TargetType = typeof(SkillButton),
			LayoutType = typeof(BattleActWindow),
			Size = new Vector2(410f, 70f),
			Pos = new Vector3(-5.68f, 0f, 0f),
			DontDestroy = true
		};
		BattleLayout.Add("CastSkillLayout", value5);
		PadLayout value6 = new PadLayout
		{
			ColumnNum = 1,
			Index = num++,
			TargetType = typeof(Image),
			LayoutType = typeof(BattleActWindow),
			UseBox = false,
			CanChangeLayout = false,
			DontDestroy = true
		};
		foreach (PadLayout value7 in BattleLayout.Values)
		{
			GamepadManager.Add(value7);
		}
		BattleLayout.Add("WasteLayout", value6);
	}

	private IEnumerator BattleStart()
	{
		BattleLogs = new BattleLogs(instance);
		battlecamera.GetComponent<SmoothMove>().enabled = true;
		battlecamera.GetComponent<Animator>().enabled = true;
		CurseBattle = PlayData.BattleCurse;
		PlayData.BattleCurse = false;
		P_Sizz.stack = 0;
		if (!PlayData.StoryPart && !testmode)
		{
			foreach (Character i in PlayData.TSavedata.Party)
			{
				if (PlayData.TSavedata.CharacterUsedkey.Find((string a) => a == i.KeyData) == null)
				{
					PlayData.TSavedata.CharacterUsedkey.Add(i.KeyData);
					SaveManager.NowData.statistics.GetCharData(i.KeyData).PlayNum++;
				}
			}
		}
		yield return new WaitForSeconds(1f);
		PadTargetIndex = 0;
		PadLayoutSetting();
		FogTurn = 99;
		if (StageSystem.instance != null && StageSystem.instance.StageData != null)
		{
			FogTurn = StageSystem.instance.StageData.DefultFogTurn;
		}
		if (MainQueueData.CustomeFogTurn != 0)
		{
			FogTurn = MainQueueData.CustomeFogTurn;
		}
		if (!string.IsNullOrEmpty(MainQueueData.DialogueObject_Path))
		{
			Battledialogue = AddressableLoadManager.Instantiate(MainQueueData.DialogueObject_Path, AddressableLoadManager.ManageType.Stage).GetComponent<BattleDialogue_Sample>();
		}
		if (!string.IsNullOrEmpty(MainQueueData.BattleExtended))
		{
			new PassiveBase();
			Type type = ModManager.GetType(MainQueueData.BattleExtended);
			if (type != null)
			{
				PassiveBase item = (PassiveBase)Activator.CreateInstance(type);
				BattleExtended.Add(item);
			}
		}
		EnemyWaveData = new WaveData();
		EnemyWaveData.wave2turn = MainQueueData.Wave2Turn;
		EnemyWaveData.wave3turn = MainQueueData.Wave3Turn;
		if (EnemyWaveData.wave2turn >= 1 && MainQueueData.Wave2.Count != 0)
		{
			EnemyWaveData.wave2out = false;
		}
		if (EnemyWaveData.wave3turn >= 1 && MainQueueData.Wave3.Count != 0)
		{
			EnemyWaveData.wave3out = false;
		}
		yield return NewEnemy(MainQueueData.Key);
		StartCoroutine(EffectDelaysCo());
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item3 in item2.Equip)
			{
				if (item3 != null && (item3 as Item_Equip).UseScriptSnapshot)
				{
					(item3 as Item_Equip).ItemScript_Snapshot = (item3 as Item_Equip).ItemScript;
				}
			}
		}
		BossBattle = false;
		foreach (BattleEnemy enemy in EnemyList)
		{
			if (enemy.Boss)
			{
				BossBattle = true;
			}
		}
		if (!testmode && BossBattle)
		{
			if (PlayData.TSavedata.TrialofTimeDifficulty != -1)
			{
				BattleExtended.Add(new EventBattle_TrialofTime());
			}
			PlayDataCV_PopcornGirl customValue = PlayData.TSavedata.GetCustomValue<PlayDataCV_PopcornGirl>();
			if (customValue != null)
			{
				if (customValue.MapKey == PlayData.TSavedata.NowStageMapKey)
				{
					BattleExtended.Add(new EventBattle_PopcornGirl());
				}
				PlayData.TSavedata.CustomValues.Remove(customValue);
			}
		}
		AllyUIAni.SetBool("On", value: true);
		foreach (IP_BattleStart_UIOnBefore item4 in IReturn<IP_BattleStart_UIOnBefore>())
		{
			item4?.BattleStartUIOnBefore(this);
		}
		StartCoroutine(Co_DelaySkillLayout());
		foreach (Character item5 in PlayData.TSavedata.Party)
		{
			if (!item5.Incapacitated && item5.Hp <= 0)
			{
				item5.Hp = 1;
			}
		}
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		MainUIAni.SetBool("On", value: true);
		yield return new WaitForSeconds(0.25f);
		isStarting = true;
		PhoenixUnlock = 0;
		EnemyCheck = true;
		foreach (BattleAlly ally in AllyList)
		{
			if (ally.BasicSkill != null && !Misc.NullCheck(ally.Info.GetData.FixedBasicSkill) && ally.BasicSkill.MySkill != ally.Info.GetData.FixedBasicSkill)
			{
				ally.BasicSkill = Skill.TempSkill(ally.Info.GetData.FixedBasicSkill.Key, ally, ally.MyTeam);
			}
		}
		foreach (IP_BattleStart_Ones item6 in IReturn<IP_BattleStart_Ones>())
		{
			item6?.BattleStart(this);
		}
		List<IP_BattleStart_Ones> list = new List<IP_BattleStart_Ones>();
		foreach (Skill item7 in AllyTeam.Skills_Deck)
		{
			foreach (Skill_Extended allExtended in item7.AllExtendeds)
			{
				list.Add(allExtended as IP_BattleStart_Ones);
			}
		}
		Skill[] skills_Basic = AllyTeam.Skills_Basic;
		foreach (Skill skill in skills_Basic)
		{
			if (skill == null)
			{
				continue;
			}
			foreach (Skill_Extended allExtended2 in skill.AllExtendeds)
			{
				list.Add(allExtended2 as IP_BattleStart_Ones);
			}
		}
		foreach (IP_BattleStart_Ones item8 in list)
		{
			item8?.BattleStart(this);
		}
		if (BattleExtended.Find((PassiveBase passiveBase) => passiveBase is BE_Lucy_CasinoDLC_5) == null)
		{
			BattleExtended.Add(new BE_Lucy_CasinoDLC_5());
		}
		ScriptOut.Text_BattleStart();
		StartCoroutine(MyTurn());
	}

	private IEnumerator MyTurn()
	{
		yield return new WaitForSeconds(0.25f);
		if (BattleEndBool)
		{
			while (true)
			{
				yield return null;
			}
		}
		AllyTeam.HandTurnCheck();
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		AllyTeam.MyTurn();
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		EnemyTeam.MyTurn();
		EnemyCheck = true;
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.15f);
		EffectDelays.Enqueue(TurnUpdate());
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Camera.main.GetComponent<SmoothMove>().Rotate(CamInit);
		AllyTeam.OneUpdate();
		AllyTeam.NewTurn();
		TurnSpacialCharacterParticleUseList.Clear();
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ActWindow.Draw(AllyTeam, itsdraw: true);
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		foreach (IP_PlayerTurn item in IReturn<IP_PlayerTurn>())
		{
			item?.Turn();
		}
		if (GamepadManager.IsPad && GamepadManager.Find(StatusLayout["MonsterLayout"]))
		{
			ChangeToBattleLayout();
		}
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		foreach (IP_PlayerTurn_1 item2 in IReturn<IP_PlayerTurn_1>())
		{
			item2?.Turn1();
		}
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		EnemyTeam.NewTurn();
		while (ListWait || DelayWait)
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return StartCoroutine(EnemyTurn(EndButton: false));
		foreach (IP_PlayerTurn_EnemyAfter item3 in IReturn<IP_PlayerTurn_EnemyAfter>())
		{
			item3?.PlayerTurn_EnemyAfter();
		}
		yield return null;
	}

	public IEnumerator DelayTest()
	{
		_ = new BattleActWindow().STT.BuffCheckKey;
		yield return null;
	}

	private IEnumerator Co_DelaySkillLayout()
	{
		yield return new WaitUntil(() => BattleLayout.ContainsKey("SkillLayout") && BattleLayout["SkillLayout"].Targets.Count > 0 && ActWindow.On);
		if (!GamepadManager.IsLayoutMode)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(BattleLayout["SkillLayout"]);
		}
	}

	public IEnumerator EnemyTurn(bool EndButton)
	{
		bool tutorialCheckenemyact = false;
		EnemyCheck = true;
		try
		{
			SaveSkill.Clear();
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
			for (int i = 0; i < EnemyCastSkills.Count; i++)
			{
				bool flag = false;
				if (EnemyCastSkills[i].Target.NullCheck())
				{
					if ((EnemyCastSkills[i].Usestate as BattleEnemy).Ai.TargetSelect(EnemyCastSkills[i].skill) != null && (EnemyCastSkills[i].Usestate as BattleEnemy).Ai.TargetSelect(EnemyCastSkills[i].skill).Count > 0)
					{
						EnemyCastSkills[i].Target = (EnemyCastSkills[i].Usestate as BattleEnemy).Ai.TargetSelect(EnemyCastSkills[i].skill)[0];
					}
					else
					{
						flag = true;
					}
				}
				if (flag || EnemyCastSkills[i].Usestate.IsDead)
				{
					ActWindow.CastingWaste(EnemyCastSkills[i]);
					EnemyCastSkills.RemoveAt(i);
					i--;
				}
			}
			if (EndButton)
			{
				NowEndedTurn = true;
				foreach (IP_TurnEndButtonEnemy item in IReturn<IP_TurnEndButtonEnemy>())
				{
					item?.TurnEndButtonEnemy();
				}
				AutoPosCalculate(0);
				CastSkills.AddRange(EnemyCastSkills);
				EnemyCastSkills = CastSkills.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
				SaveSkill.AddRange(EnemyCastSkills);
			}
			else
			{
				for (int num = 0; num < CastSkills.Count; num++)
				{
					if (CastSkills[num].CastSpeed <= 0)
					{
						SaveSkill.Add(CastSkills[num]);
					}
				}
				for (int num2 = 0; num2 < EnemyCastSkills.Count; num2++)
				{
					if (EnemyCastSkills[num2].CastSpeed <= 0)
					{
						SaveSkill.Add(EnemyCastSkills[num2]);
					}
				}
			}
			while (DelayWait || Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (EndButton)
			{
				ActWindow.TurnEndFlag = false;
			}
			ChildClear.Clear(instance.ActWindow.ItemSkillView);
			if (SaveSkill.Count != 0)
			{
				ActWindow.On = false;
				EnemyCheck = true;
				while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
				{
					yield return new WaitForSeconds(0.1f);
				}
				yield return new WaitForSeconds(0.25f);
				foreach (BattleAlly ally in AllyList)
				{
					if (ally.ActionCount >= 1)
					{
						ally.GetComponent<Animator>().SetBool("TurnOn", value: false);
					}
				}
			}
			while (SaveSkill.Count != 0)
			{
				ActWindow.CheckTime = 0f;
				EnemyCheck = true;
				CastingSkill Temp = SaveSkill[0];
				SaveSkill.RemoveAt(0);
				if (EndButton)
				{
					AllyTeam.TurnActionNum += Temp.CastSpeed;
					CastSkills.Clear();
				}
				if (Temp.skill.Master.Info.Ally)
				{
					yield return StartCoroutine(AllyCastingSkillUse(Temp));
					CastSkills.Remove(Temp);
				}
				else
				{
					if ((Temp.Usestate as BattleEnemy).Ai.ReturnTargetAI(Temp.skill))
					{
						List<BattleChar> list = (Temp.Usestate as BattleEnemy).Ai.TargetSelect(Temp.skill);
						if (list.Count >= 1)
						{
							Temp.Target = list[0];
						}
						if (Temp.TargetPlus != null && list.Count >= 2)
						{
							Temp.TargetPlus = list[1];
						}
					}
					yield return StartCoroutine(EnemyActionScene(Temp));
					tutorialCheckenemyact = true;
					EnemyCastSkills.Remove(Temp);
				}
				while (DelayWait || Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
				{
					yield return new WaitForSeconds(0.1f);
				}
				if (EndButton && CastSkills.Count != 0)
				{
					SaveSkill.InsertRange(0, CastSkills);
					SaveSkill = SaveSkill.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
				}
			}
			if (!SaveManager.NowData.ViewReti && !PlayData.StoryPart && AllyTeam.AliveChars.Count == 1)
			{
				DelayInput(UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>().NomalString(ScriptLocalization.System_Unknown.Reti));
				SaveManager.NowData.ViewReti = true;
			}
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
			yield return new WaitForSeconds(0.1f);
		}
		finally
		{
			BattleSystem battleSystem = this;
			ChildClear.Clear(instance.ActWindow.ItemSkillView);
			if (EndButton)
			{
				foreach (IP_TurnEnd item2 in battleSystem.IReturn<IP_TurnEnd>())
				{
					item2?.TurnEnd();
				}
				battleSystem.StartCoroutine(battleSystem.MyTurn());
				battleSystem.CastSkills.Clear();
				battleSystem.EnemyCastSkills.Clear();
			}
			else
			{
				battleSystem.EnemyCheck = false;
				battleSystem.StartCoroutine(battleSystem.ActAfter());
				battleSystem.AllyTeam.OneUpdate();
			}
		}
		if (!EndButton && instance != null && BattleLogs.ReturnAllLogs().Count >= 2 && tutorialCheckenemyact)
		{
			while (Particles.Count != 0 || ListWait || DelayWait)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		NowEndedTurn = false;
	}

	public IEnumerator AllyCastingSkillUse(CastingSkill Casting, bool Wait = true)
	{
		ActWindow.On = false;
		if (!Casting.Usestate.Info.Ally)
		{
			if (Wait)
			{
				while (Particles.Count != 0 || ListWait || DelayWait)
				{
					yield return new WaitForSeconds(0.1f);
				}
			}
			yield return new WaitForSeconds(0.3f);
			EnemyCheck = true;
			yield return StartCoroutine(EnemyActionScene(Casting));
			while (DelayWait || Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		else
		{
			BattleChar.SkillNameOutOrigin(this, Casting.skill.MySkill.Name, ally: true);
			if (SaveManager.NowData.GameOptions.FastBattle)
			{
				yield return new WaitForSeconds(0.3f);
			}
			else
			{
				yield return new WaitForSeconds(1f);
			}
			ActWindow.CastingWaste(Casting);
			if (Casting.skill.IsTargetSkill && Casting.Target.NullCheck())
			{
				Casting.Target = GetRandomUse(Casting.Usestate, Casting.skill);
			}
			Casting.Use();
			yield return new WaitForSeconds(0.2f);
			if (Wait)
			{
				while (Particles.Count != 0 || ListWait || DelayWait)
				{
					yield return new WaitForSeconds(0.1f);
				}
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield return null;
	}

	public IEnumerator HandUseLogUpdate(BattleChar User, Skill skill, List<BattleChar> Target)
	{
		BattleLog battleLog = new BattleLog();
		battleLog.UsedSkill = skill;
		if (!skill.BasicSkill)
		{
			battleLog.isUsedinHand = true;
		}
		else
		{
			battleLog.isBasicSkill = true;
		}
		battleLog.Turn = TurnNum;
		battleLog.WhoUse = User;
		battleLog.Targets = Target;
		instance.BattleLogs.AddHandlog(battleLog);
		List<IP_LogHandUpdate> list = IReturn<IP_LogHandUpdate>();
		foreach (Skill item in AllyTeam.Skills_Deck)
		{
			foreach (Skill_Extended allExtended in item.AllExtendeds)
			{
				if (allExtended.OnePassive)
				{
					list.Add(allExtended as IP_LogHandUpdate);
				}
			}
		}
		foreach (Skill item2 in AllyTeam.Skills_UsedDeck)
		{
			foreach (Skill_Extended allExtended2 in item2.AllExtendeds)
			{
				if (allExtended2.OnePassive)
				{
					list.Add(allExtended2 as IP_LogHandUpdate);
				}
			}
		}
		foreach (BattleChar item3 in AllyTeam.AliveChars_Vanish)
		{
			foreach (Skill_Extended allExtended3 in (item3 as BattleAlly).MyBasicSkill.buttonData.AllExtendeds)
			{
				if (allExtended3.OnePassive)
				{
					list.Add(allExtended3 as IP_LogHandUpdate);
				}
			}
		}
		foreach (IP_LogHandUpdate item4 in list)
		{
			item4?.LogHandUpdate(battleLog);
		}
		yield return null;
	}

	public IEnumerator LogUpdate(BattleChar User, Skill skill, List<BattleChar> Target)
	{
		while (ListWait || !battlecamera.enabled)
		{
			yield return new WaitForSeconds(0.01f);
		}
		BattleLog battleLog = new BattleLog();
		battleLog.UsedSkill = skill;
		if (skill.BasicSkill)
		{
			battleLog.isBasicSkill = true;
		}
		battleLog.Turn = TurnNum;
		battleLog.WhoUse = User;
		battleLog.Targets = Target;
		instance.BattleLogs.Addlog(battleLog);
		List<IP_LogUpdate> list = IReturn<IP_LogUpdate>();
		foreach (Skill item in AllyTeam.Skills_Deck)
		{
			foreach (Skill_Extended allExtended in item.AllExtendeds)
			{
				if (allExtended.OnePassive)
				{
					list.Add(allExtended as IP_LogUpdate);
				}
			}
		}
		foreach (Skill item2 in AllyTeam.Skills_UsedDeck)
		{
			foreach (Skill_Extended allExtended2 in item2.AllExtendeds)
			{
				if (allExtended2.OnePassive)
				{
					list.Add(allExtended2 as IP_LogUpdate);
				}
			}
		}
		foreach (BattleChar item3 in AllyTeam.AliveChars_Vanish)
		{
			foreach (Skill_Extended allExtended3 in (item3 as BattleAlly).MyBasicSkill.buttonData.AllExtendeds)
			{
				if (allExtended3.OnePassive)
				{
					list.Add(allExtended3 as IP_LogUpdate);
				}
			}
		}
		foreach (IP_LogUpdate item4 in list)
		{
			item4?.LogUpdate(battleLog);
		}
	}

	public IEnumerator ActAfter()
	{
		try
		{
			while (true)
			{
				bool flag = false;
				if (Particles.Count != 0)
				{
					foreach (SkillParticle particle in Particles)
					{
						if (!particle.NonEffect && !particle.LastHit)
						{
							flag = true;
						}
						if (!particle.ParticleDelayEnd)
						{
							flag = true;
						}
					}
				}
				if (!(ListWait || flag))
				{
					break;
				}
				yield return new WaitForSeconds(0.01f);
			}
			ActWindow.Init(AllyTeam);
			ActWindow.Draw(AllyTeam, itsdraw: true);
			if (PlayData.TSavedata.StageNum == 1 && !SaveManager.NowData.storydata.IsGlitch && !BossBattle)
			{
				SaveManager.NowData.storydata.IsGlitch = true;
				Skill skill = new Skill();
				skill.Init(new GDESkillData(GDEItemKeys.Skill_S_StoryGlitch), AllyTeam.LucyChar, AllyTeam);
				AllyTeam.Add(skill.CloneSkill(), NotDraw: true);
			}
		}
		finally
		{
			ActWindow.On = true;
			ChildClear.Clear(instance.ActWindow.ItemSkillView);
		}
		yield return null;
	}

	public void BattleInit()
	{
		CharacterSkinData.ChangeToBasicSkin();
		AllyTeam.init(null);
		AllyTeam.partybarrier.Ally = true;
		StartCoroutine(BattleStart());
		PartyInventory.InvenM.ItemStatUpdate();
	}

	private PadBox InstantiateBox()
	{
		Vector2 sizeDelta = AllyTeam.Skills[0].MyButton.PadBoxTr.sizeDelta;
		return GamepadManager.InstantiateBox(AllyTeam.Skills[0].MyButton.PadBoxTr, sizeDelta);
	}

	private void Update()
	{
		SkipButtonEffect.SetActive(ActWindow.On);
		SkipButtonAni.SetBool("On", !CantTurnEnd);
		if (beforefogturn != FogTurn)
		{
			FogTurnText.text = FogTurn.ToString();
		}
		beforefogturn = FogTurn;
		if (Input.GetMouseButtonDown(0))
		{
			_WaitSec = 0f;
		}
		if (MainUICanvas.worldCamera == null)
		{
			MainUICanvas.worldCamera = UIManager.inst.UIcamera;
		}
		if (SaveManager.savemanager._DebugMode)
		{
			CheatChack();
		}
		WinCheck();
		if (ActWindow.gameObject.activeInHierarchy)
		{
			ActWindow.Ani.SetBool("Cancel", TargetSelecting);
		}
		if (TargetSelecting && !ItemSelect && ActWindow.On && !DelayWait && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)))
		{
			TargetSelectCancel();
		}
		ItemSelect = false;
		if ((bool)ActionAlly && !ActionAlly.Dummy && !ActionAlly.IsLucyNoC)
		{
			ActionAlly.WindowAni.SetTrigger("Selected");
		}
		if (isStarting)
		{
			foreach (BattleAlly ally in AllyList)
			{
				if (ally.Info.Passive != null)
				{
					ally.Info.Passive.FixedUpdate();
				}
			}
			for (int num = AllyTeam.Skills.Count - 1; num >= 0; num--)
			{
				Skill skill = AllyTeam.Skills[num];
				for (int num2 = skill.AllExtendeds.Count - 1; num2 >= 0; num2--)
				{
					skill.AllExtendeds[num2].FixedUpdate();
				}
			}
			Skill[] skills_Basic = AllyTeam.Skills_Basic;
			foreach (Skill skill2 in skills_Basic)
			{
				if (skill2 == null)
				{
					continue;
				}
				foreach (Skill_Extended allExtended in skill2.AllExtendeds)
				{
					allExtended.FixedUpdate();
				}
			}
			foreach (Item_Passive item in PlayData.Passive)
			{
				item.ItemScript.FixedUpdate();
			}
			if (PlayData.TSavedata.SpRule != null)
			{
				PlayData.TSavedata.SpRule.FixedUpdate();
			}
		}
		AllyTeam.Update();
		foreach (PassiveBase item2 in BattleExtended)
		{
			item2.FixedUpdate();
		}
		int num3 = UIManager.AllUI.Count((UI v) => !(v is RandomEventUI) && !Misc.NullCheck(v) && v.gameObject.activeInHierarchy);
		if (GamepadManager.IsPad && UIManager.NowActiveUI == null && num3 == 0)
		{
			PadInput();
			if (GamepadManager.Get() != SkillBuffLayout && GamepadManager.Find(SkillBuffLayout))
			{
				GamepadManager.Remove(SkillBuffLayout);
			}
			if (BattleEndBool)
			{
				GamepadManager.IsLayoutMode = false;
				ToolTipWindow.ToolTipDestroy();
			}
		}
	}

	public void PadInput()
	{
		if (BattleLayout.Count > 0)
		{
			BattleLayout["SkillLayout"].Targets = AllySkills;
			BattleLayout["BasicSkillLayout"].Targets = BasicSkills;
			BattleLayout["CastSkillLayout"].Targets = AllCastSkills;
			BattleLayout["WasteLayout"].Targets = WasteSkillsRt;
			if (!TargetSelecting && (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT)) && GamepadManager.Get() == BattleLayout["SkillLayout"])
			{
				SkillBuffLayout.Targets = SkillAllBuffs;
				if (SkillBuffLayout.Targets.Count > 0)
				{
					buffIndex = GamepadManager.GetTargetIndex();
					int index = 0;
					for (int i = 0; i < GamepadManager.GetList().Count; i++)
					{
						if (GamepadManager.GetList()[i] == BattleLayout["SkillLayout"])
						{
							index = i;
							break;
						}
					}
					GamepadManager.AddTo(SkillBuffLayout, index);
					GamepadManager.SetTargetIndex(0);
					GamepadManager.ChangeLayout(SkillBuffLayout, IndexChange: true);
				}
			}
		}
		if (StatusLayout.Count > 0)
		{
			StatusLayout["MonsterLayout"].Targets = AllEnemy;
			StatusLayout["AllyLayout"].Targets = AllAlly;
			BuffLayout.Targets = CharAllBuffs;
			if (GamepadManager.Get() == StatusLayout["AllyLayout"] || GamepadManager.Get() == StatusLayout["MonsterLayout"])
			{
				if (GamepadManager.Get() == StatusLayout["AllyLayout"])
				{
					List<BattleChar> aliveChars = AllyTeam.GetAliveChars();
					if (nowSelectChar != aliveChars[GamepadManager.GetTargetIndex()])
					{
						nowSelectChar = aliveChars[GamepadManager.GetTargetIndex()];
					}
				}
				else if (GamepadManager.Get() == StatusLayout["MonsterLayout"])
				{
					List<BattleChar> list = (from v in EnemyTeam.GetAliveChars()
						orderby v.UI.transform.GetChild(0).position.x
						select v).ToList();
					if (nowSelectChar != list[GamepadManager.GetTargetIndex()])
					{
						nowSelectChar = list[GamepadManager.GetTargetIndex()];
					}
				}
				if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) && nowSelectChar != null && nowSelectChar.Buffs.Where((Buff v) => !v.IsHide).Count() > 0)
				{
					buffIndex = GamepadManager.GetTargetIndex();
					GamepadManager.SetTargetIndex(0);
					GamepadManager.ChangeLayout(BuffLayout);
					ActWindow.SetPadChangeKey("B");
				}
			}
		}
		if (!Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			return;
		}
		if (GamepadManager.Get() != null)
		{
			if (GamepadManager.Get() == BuffLayout)
			{
				GamepadManager.SetTargetIndex(buffIndex);
				ActWindow.SetPadChangeKey("A");
				if (nowSelectChar.Info.Ally)
				{
					GamepadManager.ChangeLayout(StatusLayout["AllyLayout"]);
				}
				else
				{
					GamepadManager.ChangeLayout(StatusLayout["MonsterLayout"]);
				}
				return;
			}
			if (GamepadManager.Get() == SkillBuffLayout)
			{
				GamepadManager.SetTargetIndex(buffIndex);
				GamepadManager.ChangeLayout(BattleLayout["SkillLayout"]);
				GamepadManager.Remove(SkillBuffLayout);
				return;
			}
			if ((GamepadManager.Get().TargetType.Equals(typeof(SkillButton)) || GamepadManager.Get().TargetType.Equals(typeof(BasicSkill))) && ToolTipWindow.ToolTip != null)
			{
				ToolTipWindow.ToolTipDestroy();
				return;
			}
		}
		if (!TargetSelecting && !WasteMode)
		{
			if (GamepadManager.Find(BattleLayout["SkillLayout"]))
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(BattleLayout["SkillLayout"], IndexChange: true);
			}
			else
			{
				ChangeToBattleLayout();
			}
		}
	}

	public void ChangeLayout()
	{
		if (GamepadManager.Find(BattleLayout["SkillLayout"]))
		{
			ChangeToStatusLayout();
		}
		else
		{
			ChangeToBattleLayout();
		}
	}

	private void ChangeToStatusLayout()
	{
		if (TargetSelecting)
		{
			return;
		}
		GamepadManager.ListClear();
		foreach (PadLayout value in StatusLayout.Values)
		{
			GamepadManager.Add(value);
		}
		GamepadManager.SetTargetIndex(0);
		if (StatusLayout["MonsterLayout"].Targets.Count == 0)
		{
			GamepadManager.ChangeLayout(StatusLayout["AllyLayout"], IndexChange: true);
		}
		else
		{
			GamepadManager.ChangeLayout(StatusLayout["MonsterLayout"], IndexChange: true);
		}
		ActWindow.SetPadChangeKey("A");
	}

	private void ChangeToBattleLayout()
	{
		if (TargetSelecting)
		{
			return;
		}
		GamepadManager.ListClear();
		foreach (PadLayout value in BattleLayout.Values)
		{
			GamepadManager.Add(value);
		}
		GamepadManager.SetTargetIndex(0);
		if (BattleLayout["SkillLayout"].Targets.Count == 0)
		{
			GamepadManager.ChangeLayout(PartyInventory.Ins.InvenLayout, IndexChange: true);
		}
		else
		{
			GamepadManager.ChangeLayout(BattleLayout["SkillLayout"], IndexChange: true);
		}
		ActWindow.SetPadChangeKey("X");
	}

	private IEnumerator ShowAllBuffs()
	{
		yield return null;
		if (!(nowSelectChar == null))
		{
			List<Buff> list = new List<Buff>();
			list.AddRange(nowSelectChar.Buffs.Where((Buff v) => !v.IsHide).ToList());
			if (list.Count != 0)
			{
				ToolTipWindow.BuffToolTip(list[0].BuffIcon.transform, list);
			}
		}
	}

	private void AllBuffTooltip()
	{
		if (GamepadManager.TypeExistTargetType(typeof(BattleEnemy), typeof(BattleAlly)))
		{
			BattleChar battleChar = null;
			if (GamepadManager.Get() == StatusLayout["MonsterLayout"])
			{
				List<BattleChar> aliveChars = EnemyTeam.GetAliveChars();
				aliveChars.Reverse();
				battleChar = aliveChars[GamepadManager.GetTargetIndex()];
			}
			else
			{
				battleChar = AllyTeam.GetAliveChars()[GamepadManager.GetTargetIndex()];
			}
			List<Buff> list = new List<Buff>();
			list.AddRange(battleChar.Buffs.Where((Buff v) => !v.IsHide).ToList());
			ToolTipWindow.BuffToolTip(battleChar.transform.GetChild(0), list);
		}
		else if (GamepadManager.Get() == BattleLayout["SkillLayout"])
		{
			SkillButton myButton = AllyTeam.Skills[GamepadManager.GetTargetIndex()].MyButton;
			List<Skill_Extended> skillBuffs = new List<Skill_Extended>();
			myButton.SkillBuffList.ForEach(delegate(BuffObject v)
			{
				skillBuffs.Add(v.SkillEx);
			});
			ToolTipWindow.SkillExTooltip(myButton.transform, skillBuffs, 300, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero);
		}
	}

	private void FixedUpdate()
	{
		if (IlyaWasteList.Count == 0)
		{
			return;
		}
		if (IlyaWasteList.Count == 1)
		{
			IlyaExtended(IlyaWasteList[0]);
		}
		else
		{
			List<Skill> list = new List<Skill>();
			foreach (SkillExtedned_IlyaP ilyaWaste in IlyaWasteList)
			{
				list.Add(ilyaWaste.MySkill);
			}
			DelayInput(I_OtherSkillSelect(list, IlyaExtended_Del, ScriptLocalization.System_SkillSelect.IlyaWastePassive));
		}
		IlyaWasteList.Clear();
	}

	public void IlyaExtended_Del(SkillButton MyButton)
	{
		foreach (Skill_Extended allExtended in MyButton.Myskill.AllExtendeds)
		{
			if (allExtended is SkillExtedned_IlyaP)
			{
				IlyaExtended(allExtended as SkillExtedned_IlyaP);
				break;
			}
		}
	}

	public void IlyaExtended(SkillExtedned_IlyaP Ilyaex)
	{
		Ilyaex.IlyaWasteFirst();
		Ilyaex.IlyaWaste();
		DelayInputAfter(Ilya7(Ilyaex));
	}

	public IEnumerator Ilya7(SkillExtedned_IlyaP Ilyaex)
	{
		yield return new WaitForFixedUpdate();
		foreach (BattleChar aliveChar in instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_Ilya_7_T))
			{
				continue;
			}
			Ilyaex.IlyaWasteFirst();
			Ilyaex.IlyaWaste();
			{
				foreach (BattleChar aliveChar2 in instance.AllyTeam.AliveChars)
				{
					if (aliveChar2.BuffFind(GDEItemKeys.Buff_B_Ilya_7_T))
					{
						aliveChar2.BuffRemove(GDEItemKeys.Buff_B_Ilya_7_T);
					}
				}
				break;
			}
		}
	}

	public void TargetSelectCancel()
	{
		bool flag = false;
		if (SelectedSkill != null)
		{
			foreach (Skill_Extended allExtended in SelectedSkill.AllExtendeds)
			{
				allExtended.Special_PointerExit();
			}
			flag = SelectedSkill.BasicSkill;
		}
		if (GamepadManager.IsPad && BattleLayout != null && BattleLayout.Count > 0 && GamepadManager.Get() != BattleLayout["WasteLayout"])
		{
			if (flag)
			{
				GamepadManager.ChangeLayout(BattleLayout["BasicSkillLayout"], IndexChange: true);
			}
			else
			{
				skillIndex = Mathf.Min(skillIndex, AllyTeam.Skills.Count - 1);
				GamepadManager.SetTargetIndex(skillIndex);
				if (!TargetSelecting)
				{
					ChangeToBattleLayout();
				}
				else if (BattleLayout["SkillLayout"].Targets.Count > 0)
				{
					GamepadManager.ChangeLayout(BattleLayout["SkillLayout"], IndexChange: true);
				}
				else
				{
					GamepadManager.ChangeLayout(0);
				}
			}
		}
		ChildClear.Clear(instance.ActWindow.ItemSkillView);
		TargetSelecting = false;
		ActionAlly = null;
		SelectedSkill = null;
		UseingItem = null;
		TargetSelects.Clear();
		ActWindow.CountSkillPointExit();
		ActWindow.TargetSelectText.SetActive(value: false);
		Animator[] crystals = ActWindow.Crystals;
		for (int i = 0; i < crystals.Length; i++)
		{
			crystals[i].SetBool("Using", value: false);
		}
		foreach (BattleChar @char in instance.AllyTeam.Chars)
		{
			(@char as BattleAlly).MyBasicSkill.MainAni.SetBool("Using", value: false);
		}
		foreach (BattleAlly ally in instance.AllyList)
		{
			ally.WindowAni.SetTrigger("Deselected");
		}
		foreach (BattleEnemy enemy in instance.EnemyList)
		{
			enemy.SelectEffectOff();
		}
	}

	public void TurnEnd()
	{
		if (!CantTurnEnd)
		{
			TargetSelectCancel();
			if (!instance.DelayWait && ActWindow.On)
			{
				ActWindow.WasteButton.Quit();
				ActWindow.On = false;
				StartCoroutine(EnemyTurn(EndButton: true));
			}
		}
	}

	public IEnumerator ForceTurnEnd()
	{
		TargetSelectCancel();
		ActWindow.WasteButton.Quit();
		ActWindow.On = false;
		StartCoroutine(_ForceTurnEnd());
		yield return null;
	}

	public IEnumerator _ForceTurnEnd()
	{
		while (!ActWindow.On)
		{
			yield return new WaitForFixedUpdate();
		}
		TargetSelectCancel();
		ActWindow.WasteButton.Quit();
		ActWindow.On = false;
		ActWindow.TurnEndFlag = true;
		StartCoroutine(EnemyTurn(EndButton: true));
		yield return null;
	}

	public void BattleEnd(bool NoSaveAfterEnd = false, bool isDefeat = false)
	{
		UIManager.DestroyAllUI();
		foreach (IP_BattleEndOutBattle item in IReturn<IP_BattleEndOutBattle>())
		{
			item?.BattleEndOutBattle();
		}
		ClearTempItems();
		foreach (GameObject item2 in FieldSystem.instance.OffOnBattle)
		{
			item2.SetActive(value: true);
		}
		GamepadManager.GetList().Clear();
		GamepadManager.IsLayoutMode = false;
		GamepadManager.GetList().AddRange(FieldLayouts);
		foreach (Character item3 in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item4 in item3.Equip)
			{
				if (item4 != null)
				{
					Item_Equip item_Equip = item4 as Item_Equip;
					if (item_Equip.ItemScript_Snapshot != null && item_Equip.ItemScript != item_Equip.ItemScript_Snapshot)
					{
						item_Equip.ItemScript = item_Equip.ItemScript_Snapshot;
					}
				}
			}
		}
		FieldSystem.instance.FieldMap.SetActive(value: true);
		FieldSystem.instance.StartCoroutine(FieldSystem.instance.BattleEnd(NoSaveAfterEnd, isDefeat));
	}

	public void ClearTempItems()
	{
		new List<ItemBase>();
		for (int num = PlayData.TSavedata.Passive_Itembase.Count - 1; num >= 0; num--)
		{
			if (PlayData.TSavedata.Passive_Itembase[num] != null && PlayData.TSavedata.Passive_Itembase[num].IsBattleTempItem)
			{
				PlayData.TSavedata.Passive_Itembase.RemoveAt(num);
			}
		}
		for (int num2 = PartyInventory.InvenM.InventoryItems.Count - 1; num2 >= 0; num2--)
		{
			if (PartyInventory.InvenM.InventoryItems[num2] != null && PartyInventory.InvenM.InventoryItems[num2].IsBattleTempItem)
			{
				PartyInventory.InvenM.DelItem(PartyInventory.InvenM.InventoryItems[num2]);
			}
		}
	}

	public void BattleUpdate()
	{
	}

	public void WinCheck()
	{
		if (!testmode && AllyClear && StageSystem.instance.Map != null && StageSystem.instance.Map.StageData != null && StageSystem.instance.Map.StageData.Key == GDEItemKeys.Stage_StageDemo_Tutorial)
		{
			if (!DelayWait)
			{
				if (TutorialHealNum >= 2)
				{
					UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>().TutorialString();
					ActWindow.gameObject.SetActive(value: false);
					base.gameObject.SetActive(value: false);
				}
				else if (!(instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_TutorialBattle1))
				{
					DelayInput(BattleText.InstBattleTextAlly_Co(AllyTeam.Chars[0].GetTopPos(), ScriptLocalization.CharText_Azar.Tutorial_NotDead, Event: true));
					DelayInput(tutorialheal());
					TutorialHealNum++;
				}
			}
		}
		else if (AllyClear)
		{
			bool flag = false;
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.NoGameOverAfterBattle)
			{
				flag = true;
			}
			else if (PlayData.BattleNoGameover)
			{
				flag = true;
			}
			if (flag)
			{
				ClearEnabled = true;
				StartCoroutine(StepStartEndBattle(BattleEndType.LoseBattle_NoOver));
			}
			else
			{
				StopAllCoroutines();
				ClearEnabled = true;
				StartCoroutine(StepStartEndBattle(BattleEndType.LoseBattle));
			}
			return;
		}
		if (EnemyClear)
		{
			ClearEnabled = true;
			StartCoroutine(StepStartEndBattle(BattleEndType.ClearBattle));
		}
	}

	public IEnumerator StepStartEndBattle(BattleEndType type)
	{
		yield return new WaitForSeconds(0.2f);
		foreach (IP_BattleEnd item in IReturn<IP_BattleEnd>())
		{
			item?.BattleEnd();
		}
		if (SceneManager.GetSceneByName("ModEditorScene").isLoaded)
		{
			PauseWindow.ReturnToMainDel();
		}
		switch (type)
		{
		case BattleEndType.ClearBattle:
			StartCoroutine(ClearBattle());
			break;
		case BattleEndType.LoseBattle:
			StartCoroutine(LoseBattle());
			break;
		case BattleEndType.LoseBattle_NoOver:
			StartCoroutine(Co_CanDefeatBattleEnd());
			break;
		}
	}

	private IEnumerator Co_CanDefeatBattleEnd()
	{
		ActWindow.On = false;
		foreach (IP_OnlyDefeat item in IReturn<IP_OnlyDefeat>())
		{
			if (item != null)
			{
				yield return StartCoroutine(item.OnlyDefeat());
			}
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item3 in item2.Equip)
			{
				if (item3 != null)
				{
					Item_Equip item_Equip = item3 as Item_Equip;
					if (item_Equip.ItemScript_Snapshot != null && item_Equip.ItemScript != item_Equip.ItemScript_Snapshot)
					{
						item_Equip.ItemScript = item_Equip.ItemScript_Snapshot;
					}
				}
			}
		}
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			ActWindow.On = false;
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(2f));
		StopAllCoroutines();
		BattleEnd(NoSaveAfterEnd: true, isDefeat: true);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(2f));
	}

	private IEnumerator tutorialheal()
	{
		foreach (BattleChar @char in AllyTeam.Chars)
		{
			@char.IsDead = false;
			@char.Heal(AllyTeam.Chars[0], @char.GetStat.maxhp, Cri: false, Force: true);
		}
		yield return new WaitForSecondsRealtime(2f);
	}

	public void BattleLoad()
	{
		foreach (BattleChar item in Global)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}

	public void BattlePreset(string key)
	{
		GDEPresetData gDEPresetData = new GDEPresetData(key);
		foreach (GDESkillData item in gDEPresetData.LucySkill)
		{
			PlayData.TSavedata.LucySkills.Add(item.Key);
		}
		for (int i = 0; i < gDEPresetData.Party.Count; i++)
		{
			FieldSystem.PartyAdd(gDEPresetData.Party[i]);
			PlayData.TSavedata.Party[i].SkillDatas.Clear();
			foreach (GDESkillData item2 in gDEPresetData.PartySkills[i])
			{
				PlayData.TSavedata.Party[i].SkillDatas.Add(new CharInfoSkillData(item2));
			}
		}
		for (int j = 0; j < gDEPresetData.PartyBasicSkill.Count; j++)
		{
			if (gDEPresetData.PartyBasicSkill[j] != null && gDEPresetData.PartyBasicSkill[j].Key != "null")
			{
				PlayData.TSavedata.Party[j].BasicSkill = new CharInfoSkillData(gDEPresetData.PartyBasicSkill[j]);
			}
		}
		for (int k = 0; k < gDEPresetData.Passive.Count; k++)
		{
			if (gDEPresetData.Passive[k] != null)
			{
				PlayData.TSavedata.Passive_Itembase[k] = ItemBase.GetItem(gDEPresetData.Passive[k].Key);
			}
		}
		for (int l = 0; l < gDEPresetData.Party.Count; l++)
		{
			PlayData.TSavedata.Party[l].LV = gDEPresetData.Level;
			PlayData.TSavedata.Party[l].HealHP();
			CreatAlly(PlayData.TSavedata.Party[l]);
		}
		PlayData.AP = gDEPresetData.AP;
		PlayData.TSavedata.SoulUpgrade.SkillDraw = gDEPresetData.Draw;
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
		PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse));
		PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace));
		PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible));
		PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_TimeRelic));
		foreach (GDEItem_ConsumeData consumeItem in gDEPresetData.ConsumeItems)
		{
			PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(consumeItem.Key));
		}
		if (gDEPresetData.PartyEquip != null)
		{
			for (int m = 0; m < gDEPresetData.PartyEquip.Count; m++)
			{
				if (gDEPresetData.PartyEquip[m] == null)
				{
					continue;
				}
				for (int n = 0; n < gDEPresetData.PartyEquip[m].Count; n++)
				{
					if (gDEPresetData.PartyEquip[m][n] != null)
					{
						PlayData.TSavedata.Party[m].Equip[n] = ItemBase.GetItem(gDEPresetData.PartyEquip[m][n].Key);
					}
				}
			}
		}
		foreach (BattleAlly ally in AllyList)
		{
			ally.Info.HealHP(99);
		}
	}

	public void TestBattle()
	{
		GDEDataManager.Init();
		PlayData.init();
		MapLoad(AddressableLoadManager.Instantiate(new GDEBattleMapsData(GDEItemKeys.BattleMaps_BattleMap_Snow).MapPrefab_Path, AddressableLoadManager.ManageType.Stage, MapObject.transform));
		BattlePreset(GDEItemKeys.Preset_BattleTestPreset2);
		testmode = true;
	}

	public void MapLoad(GameObject NMapObject)
	{
		_BattleMapSc = NMapObject.GetComponent<BattleMap>();
		MonsterPos = _BattleMapSc.MonsterPos;
		NMapObject.transform.localPosition = Vector3.zero;
	}

	public void CreatAlly(string AllyString, int Level)
	{
		GDECharacterData data = new GDECharacterData(AllyString);
		BattleAlly component = Misc.UIInst(G_Ally).GetComponent<BattleAlly>();
		component.init(data, this);
		component.Info.LV = Level;
		PlayData.TSavedata.Party.Add(component.Info);
	}

	public void CreatAlly(Character CData)
	{
		Misc.UIInst(G_Ally).GetComponent<BattleAlly>().init(CData, this);
	}

	public BattleAlly CreatTempAlly(Character CData)
	{
		BattleAlly component = Misc.UIInst(G_Ally).GetComponent<BattleAlly>();
		component.MyTeam = AllyTeam;
		component.init(CData, this);
		component.Info.Ally = true;
		return component;
	}

	public void CastTargetView(CastingSkill Cast, bool Control = false)
	{
		bool flag = false;
		if (!Cast.Usestate.Info.Ally)
		{
			foreach (Skill_Extended allExtended in Cast.skill.AllExtendeds)
			{
				if (allExtended is IP_TargetAI iP_TargetAI)
				{
					List<BattleChar> list = iP_TargetAI.TargetAI(Cast.Usestate as BattleEnemy);
					if (list != null)
					{
						if (list.Count == 1)
						{
							TargetSelects.OneTarget(list[0]);
						}
						else if (list.Count != 0)
						{
							TargetSelects.MultyTarget(list);
						}
						return;
					}
				}
				if (allExtended.EnemyPreviewNoArrow)
				{
					flag = true;
				}
			}
		}
		if (!Cast.Usestate.Info.Ally && flag && Cast.Usestate.BuffFind(GDEItemKeys.Buff_B_Control_P))
		{
			BattleEnemy battleEnemy = Cast.Usestate as BattleEnemy;
			if (battleEnemy.SkillQueue.Count >= 1 && battleEnemy.SkillQueue[0] == Cast)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
			{
				TargetSelects.MultyTarget(!Cast.Usestate.Info.Ally);
			}
			else if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
			{
				TargetSelects.MultyTarget(Cast.Usestate.Info.Ally);
			}
			else if (Cast.skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all)
			{
				TargetSelects.MultyTarget();
			}
			else if (Cast.TargetPlus != null)
			{
				TargetSelects.MultyTarget(new List<BattleChar> { Cast.Target, Cast.TargetPlus });
			}
			else if (Cast.Target != null)
			{
				TargetSelects.OneTarget(Cast.Target);
			}
		}
	}

	public bool TargetArrowView(Skill sdata)
	{
		if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
		{
			List<Skill> list = new List<Skill>();
			list.AddRange(sdata.MyTeam.Skills);
			list.Remove(sdata);
			int num = list.Count - 1;
			if (sdata?.OriginalSelectSkill?.CharinfoSkilldata != null)
			{
				for (int num2 = num; num2 >= 0; num2--)
				{
					if (list[num2].CharinfoSkilldata != null && list[num2].CharinfoSkilldata.Seed == sdata.OriginalSelectSkill.CharinfoSkilldata.Seed)
					{
						list.RemoveAt(num2);
					}
				}
			}
			if (sdata.MyTeam.Skills.Count != 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					foreach (Skill_Extended allExtended in sdata.AllExtendeds)
					{
						if (!allExtended.SkillTargetSelectExcept(list[i]))
						{
							TargetSelects.OneSkillTarget(list[i].MyButton);
							return true;
						}
					}
				}
				EffectView.SimpleTextout(instance.ActWindow.DeckNum.transform, ScriptLocalization.UI_Battle.CantUseSkill);
				return false;
			}
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
		{
			TargetSelects.OneSkillTarget(sdata.MyButton);
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill)
		{
			TargetSelects.MultySkillTarget();
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			TargetSelects.MultyTarget(ally: false);
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
		{
			TargetSelects.MultyTarget(ally: true);
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_all)
		{
			TargetSelects.MultyTarget();
		}
		else if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_deathally)
		{
			foreach (BattleChar @char in AllyTeam.Chars)
			{
				if (@char.IsDead)
				{
					TargetSelects.OneTarget(@char);
					break;
				}
			}
		}
		else
		{
			if ((sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom) && !sdata.IgnoreTaunt)
			{
				bool flag = false;
				foreach (BattleEnemy enemy in EnemyList)
				{
					if (enemy.TauntNoTarget)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					EffectView.SimpleTextout(TrialAlign.transform, ScriptLocalization.UI_Battle.TauntTargetAlart, 0.5f);
				}
			}
			foreach (BattleChar item in Global)
			{
				if (IsSelect(item, sdata))
				{
					TargetSelects.OneTarget(item);
					if (!GamepadManager.IsPad)
					{
						StartCoroutine(Misc.Co_DelayUpdate(item.PointerEnter));
					}
					break;
				}
			}
		}
		return true;
	}

	public void TargetSelect(Skill sdata, BattleChar Char = null)
	{
		ActWindow.WasteButton.Quit();
		if (sdata.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
		{
			DelayInput(ForceAction(sdata, null, UseButton: false, Debuff: false, Quick: true));
		}
		else
		{
			if (!TargetArrowView(sdata))
			{
				return;
			}
			if (Char != null)
			{
				ActionAlly = Char as BattleAlly;
			}
			else
			{
				ActionAlly = DummyChar as BattleAlly;
			}
			SelectedSkill = sdata;
			TargetSelecting = true;
			ActWindow.TargetSelectText.SetActive(value: true);
			foreach (Skill_Extended allExtended in sdata.AllExtendeds)
			{
				allExtended.Special_TargetSelectEnable();
			}
		}
	}

	public void ForceSkillTargetSelect(Skill skill, BattleAlly UseChar = null)
	{
		if (UseChar == null)
		{
			UseChar = instance.AllyTeam.DummyChar as BattleAlly;
		}
		instance.ActionAlly = UseChar;
		instance.TargetSelect(skill.CloneSkill());
		ChildClear.Clear(instance.ActWindow.ItemSkillView);
		ToolTipWindow.SkillToolTip(instance.ActWindow.ItemSkillView, skill, instance.ActionAlly).transform.SetParent(instance.ActWindow.ItemSkillView);
		ToolTipWindow.ToolTip = null;
	}

	public List<BattleChar> SkillTargetReturn(Skill sk, BattleChar Target, BattleChar PlusTarget = null)
	{
		List<BattleChar> list = new List<BattleChar>();
		if (sk.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			if (sk.Master.Info.Ally)
			{
				foreach (BattleEnemy enemy in EnemyList)
				{
					list.Add(enemy);
				}
			}
			else
			{
				foreach (BattleAlly ally in AllyList)
				{
					list.Add(ally);
				}
			}
		}
		else if (sk.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
		{
			if (!sk.Master.Info.Ally)
			{
				foreach (BattleEnemy enemy2 in EnemyList)
				{
					list.Add(enemy2);
				}
			}
			else
			{
				foreach (BattleAlly ally2 in AllyList)
				{
					list.Add(ally2);
				}
			}
		}
		else if (sk.MySkill.Target.Key == GDEItemKeys.s_targettype_all)
		{
			foreach (BattleAlly ally3 in AllyList)
			{
				list.Add(ally3);
			}
			foreach (BattleEnemy enemy3 in EnemyList)
			{
				list.Add(enemy3);
			}
		}
		else if (sk.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			if (sk.Master.Info.Ally)
			{
				list.Add(EnemyList.Random(sk.Master.GetRandomClass().Target));
			}
			else
			{
				list.Add(AllyList.Random(sk.Master.GetRandomClass().Target));
			}
		}
		else if (!Target.IsDead)
		{
			list.Add(Target);
		}
		if (sk.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom)
		{
			if (PlusTarget != null && !PlusTarget.IsDead)
			{
				list.Add(PlusTarget);
			}
			else
			{
				List<BattleChar> list2 = new List<BattleChar>();
				if (sk.Master.Info.Ally)
				{
					foreach (BattleEnemy enemy4 in EnemyList)
					{
						list2.Add(enemy4);
					}
					list2.Remove(list[0]);
					if (list2.Count != 0)
					{
						list.Add(list2.Random(sk.Master.GetRandomClass().Target));
					}
				}
				else
				{
					foreach (BattleAlly ally4 in AllyList)
					{
						list2.Add(ally4);
					}
					list2.Remove(list[0]);
					if (list2.Count != 0)
					{
						list.Add(list2.Random(sk.Master.GetRandomClass().Target));
					}
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].GetStat.Vanish)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		return list;
	}

	public void SkillTargetAdd(BattleChar Target)
	{
		if (!IsSelect(Target, SelectedSkill))
		{
			return;
		}
		if (SelectedSkill.FreeUse)
		{
			SelectedSkill.UsedApNum = 0;
		}
		else
		{
			SelectedSkill.UsedApNum = SelectedSkill.AP;
		}
		ActWindow.On = false;
		bool Act = false;
		if (ActionAlly != null)
		{
			int num = 0;
			try
			{
				if (!ActionAlly.Dummy)
				{
					num = ActionAlly.ActionCount;
				}
				else
				{
					SelectedSkill.FreeUse = true;
				}
				if (!ActionAlly.Dummy && !SelectedSkill.BasicSkill && !SelectedSkill.FreeUse)
				{
					foreach (Skill_Extended allExtended in SelectedSkill.AllExtendeds)
					{
						if (!(Target != null))
						{
							continue;
						}
						try
						{
							if (allExtended.FakeAct())
							{
								Act = true;
							}
							allExtended.SkillUseHandBefore();
						}
						catch
						{
						}
					}
				}
				if (SelectedSkill.Counting >= 1)
				{
					HandUseIPFunc(null, Target, ref Act);
					SelectedSkill.Delete(ClickWaste: true);
					CastEnqueue(Target);
					return;
				}
				List<BattleChar> list = SkillTargetReturn(SelectedSkill, Target);
				HandUseIPFunc(null, Target, ref Act);
				ActionAlly.UseSkill(SelectedSkill, list);
				if (!list[0].Info.Ally)
				{
					StartCoroutine(AttackScene(list));
				}
				SelectedSkill.Delete(ClickWaste: true);
				return;
			}
			finally
			{
				if (!ActionAlly.Dummy && num != ActionAlly.ActionCount)
				{
					StartCoroutine(EnemyTurn(EndButton: false));
				}
				else if (Act)
				{
					StartCoroutine(EnemyTurn(EndButton: false));
				}
				else
				{
					StartCoroutine(ActAfter());
				}
				SkillTargetAdd();
			}
		}
		SkillTargetAdd();
	}

	public IEnumerator EnemyCounterAttack(CastingSkill Skill)
	{
		BattleEnemy ActingA = Skill.Usestate as BattleEnemy;
		if (ActingA.IsDead || ActingA.GetStat.Stun)
		{
			yield break;
		}
		yield return new WaitForSeconds(0.3f);
		try
		{
			if ((ActingA.SaveTarget = Skill.TargetReturn()).Count != 0)
			{
				ActingA.SelectedSkill = Skill.skill;
				ActingA.UseSkill();
			}
		}
		catch
		{
		}
	}

	public IEnumerator EnemyActionScene(CastingSkill Skill, bool IsDelayWait = true)
	{
		BattleEnemy ActingA = Skill.Usestate as BattleEnemy;
		for (int i = 0; i < Skill.skill.AllExtendeds.Count; i++)
		{
			if (Skill.skill.AllExtendeds[i].isDestroy)
			{
				Skill.skill.AllExtendeds.RemoveAt(i);
				i--;
			}
		}
		if (IsDelayWait)
		{
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait || DelayWait)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		else
		{
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		ActWindow.CastingWaste(Skill);
		if (ActingA.IsDead || ActingA.GetStat.Stun)
		{
			ActingA.ActionCount--;
			_ = ActingA.GetStat.Stun;
			if (ActingA.IsDead)
			{
				yield break;
			}
		}
		if (!Skill.skill.FreeUse)
		{
			if (ActingA.GetStat.Stun)
			{
				ActingA.BattleUpdate();
				{
					foreach (IP_WakeStun item in IReturn<IP_WakeStun>())
					{
						item?.WakeStun();
					}
					yield break;
				}
			}
			ActingA.BattleUpdate();
		}
		if (ActingA.IsDead || ActingA.GetStat.Stun)
		{
			ActingA.ActionCount--;
			_ = ActingA.GetStat.Stun;
			if (ActingA.IsDead)
			{
				yield break;
			}
		}
		EnemyTeam.NowActionList.Remove(ActingA);
		List<BattleChar> SaveTargets = new List<BattleChar>();
		int num = 0;
		bool flag = false;
		while (true)
		{
			try
			{
				ActingA.SkillSelect(Skill.skill);
				if (Skill.IsEnemyForceTarget)
				{
					ActingA.SaveTarget.Clear();
					ActingA.SaveTarget.Add(Skill.Target);
				}
				if (ActingA.SaveTarget.Count == 0 || !(ActingA.SaveTarget[0] != null))
				{
					goto IL_05f8;
				}
				ActingA.TargetLook();
				battlecamera.enabled = false;
				Camera.main.transform.GetComponent<SmoothMove>().Move(Vector3.Lerp(Camera.main.transform.position, ActingA.GetPos(), 0.3f));
				BattleChar.SkillNameOutOrigin(this, ActingA.SelectedSkill.MySkill.Name, ally: false);
				ActingA.CastAni.Play("Cast_On");
				if (!Skill.skill.IsNowCasting && !ActingA.BuffFind(GDEItemKeys.Buff_B_Control_P, destroyOn: true))
				{
					Skill.Target = ActingA.SaveTarget[0];
					if (ActingA.SaveTarget.Count >= 2)
					{
						Skill.TargetPlus = ActingA.SaveTarget[1];
					}
				}
				else if (Skill.Target == null || Skill.Target.IsDead)
				{
					Skill.Target = ActingA.SaveTarget[0];
					if (ActingA.SaveTarget.Count >= 2)
					{
						Skill.TargetPlus = ActingA.SaveTarget[1];
					}
				}
				if (ActingA.BuffFind(GDEItemKeys.Buff_B_Control_P) && B_Control_P.UnknownTarget(Skill.skill.MySkill))
				{
					Skill.Target = ActingA.SaveTarget[0];
					if (ActingA.SaveTarget.Count >= 2)
					{
						Skill.TargetPlus = ActingA.SaveTarget[1];
					}
				}
				SaveTargets = ((Skill.skill.AllExtendeds.Find((Skill_Extended a) => a.EnemyTargetAIOnly) != null) ? ActingA.SaveTarget : Skill.TargetReturn());
				foreach (Skill_Extended allExtended in Skill.skill.AllExtendeds)
				{
					if (allExtended.Special_Target() != null)
					{
						SaveTargets = allExtended.Special_Target();
					}
				}
				if (SaveTargets.Count == 0)
				{
					goto IL_05f8;
				}
				goto end_IL_02e5;
				IL_05f8:
				num++;
				if (num >= 50)
				{
					flag = true;
					break;
				}
				continue;
				end_IL_02e5:;
			}
			catch
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			yield return new WaitForSeconds(0.3f);
			ActingA.CastAni.Play("Cast_Off");
			battlecamera.enabled = true;
			yield return new WaitForSeconds(0.3f);
		}
		else
		{
			try
			{
				MasterAudio.PlaySound("SE_EnemyAct");
				foreach (BattleChar item2 in SaveTargets)
				{
					if (item2 != null && item2.Info != null && item2.Info.Ally && item2.GetComponent<Animator>() != null)
					{
						item2.GetComponent<Animator>().SetBool("TargetSelected", value: true);
					}
				}
			}
			catch
			{
				ActingA.SelectedSkill = null;
				battlecamera.enabled = true;
			}
			if (SaveManager.NowData.GameOptions.FastBattle)
			{
				yield return new WaitForSeconds(0.3f);
			}
			else
			{
				yield return new WaitForSeconds(1.1f);
			}
			if (SaveTargets[0].Info.Ally != ActingA.Info.Ally)
			{
				foreach (BattleAlly ally in AllyList)
				{
					foreach (IP_TargetedAlly item3 in ally.IReturn<IP_TargetedAlly>())
					{
						if (item3 != null)
						{
							yield return item3.Targeted(ActingA, SaveTargets, Skill.skill);
						}
						if (IsDelayWait)
						{
							while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait || DelayWait)
							{
								yield return new WaitForSeconds(0.1f);
							}
						}
						else
						{
							while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait)
							{
								yield return new WaitForSeconds(0.1f);
							}
						}
					}
				}
			}
			if (SaveTargets.Count == 1 && SaveTargets[0].Info.Passive is P_Phoenix)
			{
				bool flag2 = false;
				if (SaveTargets.Count == 1 && SaveTargets[0].Info.Ally != ActingA.Info.Ally)
				{
					flag2 = true;
				}
				if (flag2 && (SaveTargets[0].Info.Passive as P_Phoenix).PhoenixPassiveAgrro())
				{
					yield return (SaveTargets[0].Info.Passive as P_Phoenix).PhoenixTargetMove(SaveTargets);
				}
			}
			if (ActingA.IsDead)
			{
				ActWindow.CastingWaste(Skill);
				ActingA.SelectedSkill = null;
				battlecamera.enabled = true;
			}
			else
			{
				foreach (IP_EnemyAttackScene item4 in ActingA.IReturn<IP_EnemyAttackScene>())
				{
					if (item4 != null)
					{
						yield return item4.EnemyAttackScene(Skill.skill, SaveTargets);
					}
					if (IsDelayWait)
					{
						while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait || DelayWait)
						{
							yield return new WaitForSeconds(0.1f);
						}
					}
					else
					{
						while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0 || ListWait)
						{
							yield return new WaitForSeconds(0.1f);
						}
					}
				}
				try
				{
					ActingA.SaveTarget = SaveTargets;
					ActingA.SelectedSkill = Skill.skill;
					ActingA.UseSkill();
					if (SaveTargets[0].Info.Ally != ActingA.Info.Ally)
					{
						Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.1f;
					}
					else
					{
						Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.2f;
					}
					battlecamera.enabled = true;
				}
				catch
				{
					ActingA.SelectedSkill = null;
					battlecamera.enabled = true;
				}
			}
			while (Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (!ActingA.IsDead)
			{
				ActingA.CastAni.Play("Cast_Off");
			}
			foreach (BattleAlly ally2 in AllyList)
			{
				if (ally2 != null && ally2.Info != null && ally2.Info.Ally)
				{
					ally2.GetComponent<Animator>().SetBool("TargetSelected", value: false);
				}
			}
			while (ListWait)
			{
				yield return new WaitForSeconds(0.1f);
			}
			if (SaveManager.NowData.GameOptions.FastBattle)
			{
				yield return new WaitForSeconds(0.2f);
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
		}
		Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.2f;
		ActingA.SelectedSkill = null;
	}

	public void AllEnemyCam()
	{
	}

	public void BattleCameraLook(BattleChar ActingA)
	{
		ActingA.TargetLookTop();
		battlecamera.enabled = false;
		Camera.main.transform.GetComponent<SmoothMove>().Move(Vector3.Lerp(Camera.main.transform.position, ActingA.GetTopPos(), 0.3f));
	}

	public IEnumerator AttackScene(List<BattleChar> Target)
	{
		if (Target.Count == 1 && Target[0].IsDead)
		{
			yield break;
		}
		Vector3 SavePos = new Vector3(0f, battlecamera.YSave, battlecamera.ZSave);
		try
		{
			ActWindow.On = false;
			battlecamera.enabled = false;
			Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.03f;
			Vector3 a = SavePos;
			List<Vector3> list = new List<Vector3>();
			foreach (BattleChar item in Target)
			{
				list.Add(item.GetTopPos());
			}
			Vector3 b = new Vector3(list.Average((Vector3 x) => x.x), list.Average((Vector3 x) => x.y), list.Average((Vector3 x) => x.z));
			a.y = b.y;
			if (Target.Count == 1)
			{
				Camera.main.transform.GetComponent<SmoothMove>().Move(Vector3.Lerp(a, b, 0.35f));
				if (Target[0] is BattleEnemy)
				{
					Target[0].TargetLook();
				}
			}
			else
			{
				Camera.main.transform.GetComponent<SmoothMove>().Move(Vector3.Lerp(a, b, 0.2f));
			}
			Camera.main.transform.GetComponent<DepthOfField>().aperture = 1f;
			new List<Vector3>();
			foreach (BattleEnemy enemy in EnemyList)
			{
				enemy.MyUIObject.UIAni.Play("EnemyUI_Off");
			}
		}
		catch
		{
		}
		while (Particles.Count != 0)
		{
			bool flag = false;
			foreach (SkillParticle particle in Particles)
			{
				if (!particle.NonEffect && !particle.LastHit)
				{
					flag = true;
				}
				if (!particle.ParticleDelayEnd)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.35f;
				yield return new WaitForSecondsRealtime(0.6f);
				Camera.main.transform.GetComponent<DepthOfField>().aperture = 0.5f;
				Camera.main.transform.GetComponent<SmoothMove>().CV = default(Vector3);
				Camera.main.transform.GetComponent<SmoothMove>().Move(SavePos);
				yield return new WaitForSecondsRealtime(0.5f);
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSecondsRealtime(0.05f);
		Camera.main.transform.GetComponent<DepthOfField>().aperture = 0.5f;
		battlecamera.enabled = true;
		Camera.main.transform.GetComponent<SmoothMove>().smoothtime = 0.2f;
		foreach (BattleEnemy enemy2 in EnemyList)
		{
			enemy2.MyUIObject.UIAni.Play("EnemyUI_On");
		}
		if (!ActWindow.Cast)
		{
			ChildClear.Clear(instance.ActWindow.ItemSkillView);
		}
	}

	public void HandUseIPFunc(Skill SkillTarget, BattleChar CharTarget, ref bool Act)
	{
		Skill skill = SelectedSkill;
		if (SelectedSkill.OriginalSelectSkill != null)
		{
			skill = SelectedSkill.OriginalSelectSkill;
		}
		if (ActionAlly.Dummy)
		{
			return;
		}
		if (!SelectedSkill.BasicSkill)
		{
			if (!skill.FreeUse)
			{
				foreach (Skill_Extended allExtended in skill.AllExtendeds)
				{
					try
					{
						if (allExtended.FakeAct())
						{
							Act = true;
						}
						if (CharTarget != null)
						{
							allExtended.SkillUseHand(CharTarget);
						}
						else if (SkillTarget != null)
						{
							allExtended.SkillUseHand(null);
						}
					}
					catch
					{
					}
				}
				foreach (IP_SkillUseHand_Team item in IReturn<IP_SkillUseHand_Team>())
				{
					item?.SKillUseHand_Team(skill);
				}
			}
			else
			{
				foreach (Skill_Extended allExtended2 in skill.AllExtendeds)
				{
					try
					{
						allExtended2.SkillUseHandIsFreeUseing();
					}
					catch
					{
					}
				}
			}
		}
		else if (!skill.FreeUse)
		{
			foreach (IP_SkillUseHand_Basic_Team item2 in IReturn<IP_SkillUseHand_Basic_Team>())
			{
				item2?.SKillUseHand_Basic_Team(skill);
			}
		}
		List<BattleChar> list = new List<BattleChar>();
		list.Add(CharTarget);
		instance.StartCoroutine(instance.HandUseLogUpdate(ActionAlly, skill, list));
	}

	public void SkillTargetAdd(Skill Target)
	{
		List<Skill> list = new List<Skill>();
		if (SelectedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill)
		{
			foreach (Skill skill in AllyTeam.Skills)
			{
				list.Add(skill);
			}
		}
		else
		{
			list.Add(Target);
		}
		int num = 0;
		bool Act = false;
		if (SelectedSkill.FreeUse)
		{
			SelectedSkill.UsedApNum = 0;
		}
		else
		{
			SelectedSkill.UsedApNum = SelectedSkill.AP;
		}
		if (ActionAlly != null)
		{
			try
			{
				ActWindow.On = false;
				if (!ActionAlly.Dummy)
				{
					num = ActionAlly.ActionCount;
				}
				else
				{
					SelectedSkill.FreeUse = true;
				}
				if (!ActionAlly.Dummy && !SelectedSkill.BasicSkill && !SelectedSkill.FreeUse)
				{
					foreach (Skill_Extended allExtended in SelectedSkill.AllExtendeds)
					{
						if (Target != null)
						{
							try
							{
								if (allExtended.FakeAct())
								{
									Act = true;
								}
								allExtended.SkillUseHandBefore();
							}
							catch
							{
							}
						}
					}
				}
				if (SelectedSkill.Counting >= 1)
				{
					HandUseIPFunc(Target, null, ref Act);
					SelectedSkill.Delete(ClickWaste: true);
					CastEnqueue(null, Target);
				}
				else
				{
					ActionAlly.UseSkill(SelectedSkill, list);
					HandUseIPFunc(Target, null, ref Act);
					SelectedSkill.Delete(ClickWaste: true);
				}
				return;
			}
			finally
			{
				if (!ActionAlly.Dummy && num != ActionAlly.ActionCount)
				{
					StartCoroutine(EnemyTurn(EndButton: false));
				}
				else if (Act)
				{
					StartCoroutine(EnemyTurn(EndButton: false));
				}
				else
				{
					StartCoroutine(ActAfter());
				}
				SkillTargetAdd();
			}
		}
		SkillTargetAdd();
	}

	public void SkillTargetAdd()
	{
		if (SelectedSkill.BasicSkill)
		{
			ActionAlly.MyBasicSkill.SkillInput(ActionAlly.Info.BasicSkill, ActionAlly, ActionAlly.MyTeam);
		}
		if (instance.SelectedSkill != null)
		{
			foreach (Skill_Extended allExtended in instance.SelectedSkill.AllExtendeds)
			{
				allExtended.Special_PointerExit();
			}
		}
		if (UseingItem != null)
		{
			foreach (IP_BattleUseingItem item in instance.IReturn<IP_BattleUseingItem>())
			{
				item?.BattleUseingItem(UseingItem);
			}
			PartyInventory.InvenM.UseItem(UseingItem);
			if (UseingItem is Item_Potions)
			{
				if (!(UseingItem as Item_Potions).NotCount)
				{
					instance.AllyTeam.UsedPotionNum++;
				}
				foreach (IP_PotionUse item2 in instance.IReturn<IP_PotionUse>())
				{
					item2?.PotionUse();
				}
			}
			UseingItem = null;
		}
		SelectedSkill = null;
		TargetSelectCancel();
		ActWindow.Init(AllyTeam);
		AllyTeam.OneUpdate();
		ActionAlly = null;
	}

	public CastingSkill EnemyCastEnqueue(BattleEnemy MyChar, Skill skill, List<BattleChar> Target, int Speed, bool force = false)
	{
		if (Target == null)
		{
			return null;
		}
		CastingSkill castingSkill = new CastingSkill();
		castingSkill.skill = skill;
		if (Target.Count > 0)
		{
			castingSkill.Target = Target[0];
		}
		castingSkill.Usestate = MyChar;
		castingSkill.CastSpeed = Speed;
		if (force)
		{
			castingSkill.IsEnemyForceTarget = true;
		}
		if (NowEndedTurn)
		{
			SaveSkill.Add(castingSkill);
		}
		else
		{
			EnemyCastSkills.Add(castingSkill);
		}
		if (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom && Target.Count >= 2)
		{
			castingSkill.TargetPlus = Target[1];
		}
		foreach (Skill_Extended allExtended in castingSkill.skill.AllExtendeds)
		{
			allExtended.EnemyCastEnqueueInit();
		}
		if (PlayData.EnemyCastView || skill.MySkill.EnemyPreview)
		{
			SkillButton componentInChildren = UnityEngine.Object.Instantiate(ActWindow.Window.SkillButton, ActWindow.CastingGroup.transform).GetComponentInChildren<SkillButton>();
			componentInChildren.InputData(skill, castingSkill);
			castingSkill.CastButton = componentInChildren;
			if (componentInChildren.GetComponent<ScrollEvent>() == null)
			{
				componentInChildren.gameObject.AddComponent<ScrollEvent>();
				componentInChildren.GetComponent<ScrollEvent>().SR = ActWindow.CountSkillSR;
			}
			List<CastingSkill> list = new List<CastingSkill>();
			list.AddRange(CastSkills);
			list.AddRange(EnemyCastSkills);
			list.AddRange(SaveSkill);
			list = list.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				SkillButton[] componentsInChildren = ActWindow.CastingGroup.GetComponentsInChildren<SkillButton>();
				foreach (SkillButton skillButton in componentsInChildren)
				{
					if (list[num].CastButton != null && skillButton == list[num].CastButton)
					{
						skillButton.transform.parent.SetAsLastSibling();
						break;
					}
				}
			}
			ActWindow.CountSkillPSV.MainList = list.Cast<object>().ToList();
			ActWindow.SetCountSkillVL((list.Count >= 13) ? 30 : 45);
			foreach (IP_SkillCastingStart item in castingSkill.skill.IReturn<IP_SkillCastingStart>())
			{
				item?.SkillCasting(castingSkill);
			}
		}
		return castingSkill;
	}

	public void CastEnqueue(BattleChar Target = null, Skill Targetskill = null)
	{
		MasterAudio.PlaySound("WaitButton");
		CastingSkill castingSkill = new CastingSkill();
		castingSkill.skill = SelectedSkill;
		castingSkill.Target = Target;
		castingSkill.Usestate = ActionAlly;
		castingSkill.SkillTarget = Targetskill;
		ActionAlly.UseSkillAfter(SelectedSkill);
		CastSkills.Add(castingSkill);
		SkillButton componentInChildren = UnityEngine.Object.Instantiate(ActWindow.Window.SkillButton, ActWindow.CastingGroup.transform).GetComponentInChildren<SkillButton>();
		componentInChildren.InputData(SelectedSkill, castingSkill);
		SelectedSkill.UseCountSkill();
		castingSkill.CastButton = componentInChildren;
		if (componentInChildren.GetComponent<ScrollEvent>() == null)
		{
			componentInChildren.gameObject.AddComponent<ScrollEvent>();
			componentInChildren.GetComponent<ScrollEvent>().SR = ActWindow.CountSkillSR;
		}
		foreach (IP_SkillCastingStart item in castingSkill.skill.IReturn<IP_SkillCastingStart>())
		{
			item?.SkillCasting(castingSkill);
		}
		if (!SelectedSkill.NotCount)
		{
			castingSkill._CastSpeed++;
		}
		List<CastingSkill> list = new List<CastingSkill>();
		list.AddRange(CastSkills);
		list.AddRange(EnemyCastSkills);
		list.AddRange(SaveSkill);
		list = list.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			SkillButton[] componentsInChildren = ActWindow.CastingGroup.GetComponentsInChildren<SkillButton>();
			foreach (SkillButton skillButton in componentsInChildren)
			{
				if (list[num].CastButton != null && skillButton == list[num].CastButton)
				{
					skillButton.transform.parent.SetAsLastSibling();
					break;
				}
			}
		}
		ActWindow.CountSkillPSV.MainList = list.Cast<object>().ToList();
		ActWindow.SetCountSkillVL((list.Count >= 13) ? 30 : 45);
		ActWindow.CountLine.SetActive(value: false);
		if (!SelectedSkill.NotCount)
		{
			castingSkill._CastSpeed--;
		}
	}

	public static bool TargetNoTauntSelect(BattleEnemy Target)
	{
		if (instance.EnemyList.Find((BattleEnemy a) => a.istaunt) != null)
		{
			if (instance.EnemyList.Find((BattleEnemy a) => !a.istaunt) != null)
			{
				if (!Target.istaunt)
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	public static bool IsSelect(BattleChar Target, Skill skill)
	{
		string targetTypeKey = skill.TargetTypeKey;
		bool ally = skill.Master.Info.Ally;
		if (Target.GetStat.Vanish)
		{
			return false;
		}
		bool flag = false;
		if (targetTypeKey == GDEItemKeys.s_targettype_all_enemy && ally != Target.Info.Ally)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_all_ally && ally == Target.Info.Ally)
		{
			flag = true;
		}
		if ((targetTypeKey == GDEItemKeys.s_targettype_enemy || targetTypeKey == GDEItemKeys.s_targettype_enemy_PlusRandom) && ally != Target.Info.Ally)
		{
			flag = TargetSelectCheck(Target, skill, flag);
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_ally && ally == Target.Info.Ally)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_self && Target.Info == skill.Master.Info)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_random_enemy && ally != Target.Info.Ally)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_otherally && Target != skill.Master && ally == Target.Info.Ally)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_all_onetarget)
		{
			flag = ally == Target.Info.Ally || TargetSelectCheck(Target, skill, flag);
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_all)
		{
			flag = true;
		}
		if (targetTypeKey == GDEItemKeys.s_targettype_deathally && Target != skill.Master && Target.Info.Incapacitated)
		{
			flag = true;
		}
		else if (Target.IsDead)
		{
			flag = false;
		}
		if (flag)
		{
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended.TargetSelectExcept(Target))
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	private static bool TargetSelectCheck(BattleChar Target, Skill skill, bool selected)
	{
		if (skill.ForceAction)
		{
			selected = true;
		}
		else if (Target is BattleEnemy)
		{
			bool flag = false;
			foreach (IP_ForceEnemyTargetSelect item in skill.IReturn<IP_ForceEnemyTargetSelect>())
			{
				if (item != null)
				{
					flag = true;
					if (item.ForceEnemyTargetSelect(skill, Target as BattleEnemy))
					{
						selected = true;
					}
					break;
				}
			}
			if (!flag)
			{
				foreach (IP_SpecialEnemyTargetSelect item2 in skill.Master.IReturn<IP_SpecialEnemyTargetSelect>(skill))
				{
					if (item2 != null && item2.SpecialEnemyTargetSelect(skill, Target as BattleEnemy))
					{
						selected = true;
					}
				}
				if (!selected)
				{
					bool flag2 = false;
					foreach (Skill_Extended allExtended in skill.AllExtendeds)
					{
						if (allExtended.CanIgnoreTauntTarget(Target))
						{
							flag2 = true;
							break;
						}
					}
					if (flag2 || skill.IgnoreTaunt || !(Target as BattleEnemy).TauntNoTarget || Target.GetStat.IgnoreTaunt_EnemySelf)
					{
						selected = true;
					}
				}
			}
		}
		return selected;
	}

	public void CheatChack()
	{
		string inputString = Input.inputString;
		for (int i = 0; i < inputString.Length; i++)
		{
			char c = inputString[i];
			if (c == "\n"[0] || c == "\r"[0])
			{
				CheatChat = "";
			}
			else
			{
				CheatChat += c;
			}
		}
		switch (CheatChat)
		{
		case "test321":
			CheatEnabled();
			{
				foreach (BattleChar aliveChar in instance.AllyTeam.AliveChars)
				{
					aliveChar.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, aliveChar, hide: false, 999);
				}
				break;
			}
		case "redherb":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_RedWing)
			});
			break;
		case "potion":
			CheatEnabled();
			instance.AllyTeam.UsedPotionNum -= 10;
			break;
		case "getpotion":
		{
			CheatEnabled();
			List<string> dataKeys = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys);
			List<ItemBase> list = new List<ItemBase>();
			foreach (string item in dataKeys)
			{
				list.Add(ItemBase.GetItem(item));
			}
			InventoryManager.Reward(list);
			break;
		}
		case "cast":
		{
			CheatEnabled();
			Skill skill = new Skill();
			skill.Init(new GDESkillData(GDEItemKeys.Skill_S_Lian_7), instance.AllyTeam.DummyChar, instance.AllyTeam);
			skill = skill.CloneSkill();
			SelectedSkill = skill;
			ActionAlly = AllyList[0];
			SkillTargetAdd(EnemyList[0]);
			ActionAlly = null;
			SelectedSkill = null;
			break;
		}
		case "cut1":
			CheatEnabled();
			AllyList[0].Damage(EnemyList[0], 100, Cri: false);
			break;
		case "cut2":
			CheatEnabled();
			AllyList[1].Damage(EnemyList[0], 100, Cri: false);
			break;
		case "cut3":
			CheatEnabled();
			AllyList[2].Damage(EnemyList[0], 100, Cri: false);
			break;
		case "cut4":
			CheatEnabled();
			AllyList[3].Damage(EnemyList[0], 100, Cri: false);
			break;
		case "strength":
			CheatEnabled();
			AllyList[0].Info.Passive.PlusStat.Strength = true;
			break;
		case "tttest":
			CheatEnabled();
			AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_StraightFlush_0, AllyList[0], AllyTeam), NotDraw: true);
			break;
		case "hp1":
			CheatEnabled();
			AllyList[0].Info.Hp = 1;
			AllyList[0].Recovery = 1;
			break;
		case "wpwp":
			CheatEnabled();
			AllyList[3].Damage(EnemyList[0], 10, Cri: false);
			break;
		case "ewpwp":
			CheatEnabled();
			{
				foreach (BattleEnemy enemy in EnemyList)
				{
					enemy.Info.Hp = enemy.Info.Hp / 2;
				}
				break;
			}
		case "damage":
			CheatEnabled();
			AllyList[0].Damage(DummyChar, 15, Cri: false);
			AllyList[1].Damage(DummyChar, 15, Cri: false);
			AllyList[2].Damage(DummyChar, 15, Cri: false);
			AllyList[3].Damage(DummyChar, 15, Cri: false);
			break;
		case "money":
			CheatEnabled();
			PlayData.Gold += 3000;
			break;
		case "pain1":
			CheatEnabled();
			AllyList[0].BuffAdd(GDEItemKeys.Buff_B_Maid_T_1, AllyList[0], hide: false, 100);
			break;
		case "pain2":
			CheatEnabled();
			AllyList[1].BuffAdd(GDEItemKeys.Buff_B_Maid_T_1, AllyList[0], hide: false, 100);
			break;
		case "dodtest1":
			CheatEnabled();
			EnemyList[0].BuffAdd(GDEItemKeys.Buff_B_LastResistance, EnemyList[0]);
			break;
		case "dodtest2":
			CheatEnabled();
			AllyTeam.Chars[0].BuffAdd(GDEItemKeys.Buff_B_DeepWound, AllyTeam.Chars[0]);
			break;
		case "clear0":
			CheatEnabled();
			{
				foreach (BattleEnemy enemy2 in EnemyList)
				{
					enemy2.Info.Hp = 1;
				}
				break;
			}
		case "maptest":
			CheatEnabled();
			AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_StoryOnly.prefab", AddressableLoadManager.ManageType.Stage, instance.transform);
			break;
		case "clear1":
			CheatEnabled();
			{
				foreach (BattleEnemy enemy3 in EnemyList)
				{
					enemy3.Info.Hp = 0;
					enemy3.Dead();
				}
				break;
			}
		case "dead":
			CheatEnabled();
			{
				foreach (BattleAlly ally in AllyList)
				{
					ally.Damage(AllyTeam.DummyCharAlly, 999, Cri: false);
				}
				break;
			}
		case "getget":
			CheatEnabled();
			AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_22, AllyTeam.LucyChar, AllyTeam), NotDraw: true);
			break;
		case "debugskill1":
			CheatEnabled();
			AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DebugSkill, AllyList[0], AllyTeam), NotDraw: true);
			break;
		case "debugskill2":
			CheatEnabled();
			AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DebugSkill, AllyList[1], AllyTeam), NotDraw: true);
			break;
		case "debugskill3":
			CheatEnabled();
			AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LucyUpdate_Main, AllyList[1], AllyTeam), NotDraw: true);
			break;
		case "time":
			CheatEnabled();
			PlayData.TSavedata.TrialofTimeDifficulty = 0;
			PlayData.TSavedata.Timer = 600f;
			if (PlayData.TSavedata.TrialofTimetier1reward == null)
			{
				PlayData.TSavedata.TrialofTimetier1reward = PlayData.GetHighTierReward();
			}
			if (PlayData.TSavedata.TrialofTimetier2reward == null)
			{
				PlayData.TSavedata.TrialofTimetier2reward = PlayData.GetHighTierReward();
			}
			if (PlayData.TSavedata.TrialofTimetier3reward == null)
			{
				PlayData.TSavedata.TrialofTimetier3reward = PlayData.GetHighTierReward();
			}
			BattleExtended.Add(new EventBattle_TrialofTime());
			(BattleExtended[0] as EventBattle_TrialofTime).BattleStartUIOnBefore(instance);
			break;
		case "soundtest":
			CheatEnabled();
			MasterAudio.PlaySound("06 Show Time (Boss Front)");
			break;
		case "main":
			CheatEnabled();
			StartCoroutine(LoseBattle());
			break;
		case "draw":
		{
			CheatEnabled();
			int num3;
			for (num3 = 0; num3 < AllyTeam.Skills.Count; num3++)
			{
				AllyTeam.Skills[num3].Delete();
				num3--;
			}
			AllyTeam.Draw(7);
			break;
		}
		case "asd":
		{
			CheatEnabled();
			int num2;
			for (num2 = 0; num2 < AllyTeam.Skills.Count; num2++)
			{
				AllyTeam.Skills[num2].Delete();
				num2--;
			}
			AllyTeam.Draw(7);
			break;
		}
		case "heal":
			CheatEnabled();
			{
				foreach (BattleAlly ally2 in AllyList)
				{
					ally2.Recovery = ally2.GetStat.maxhp;
					ally2.Heal(ally2, 99f, false, true);
				}
				break;
			}
		case "enemyheal":
			CheatEnabled();
			{
				foreach (BattleEnemy enemy4 in EnemyList)
				{
					enemy4.Heal(enemy4, 99f, Cri: false, Force: true);
				}
				break;
			}
		case "discard":
			CheatEnabled();
			if (AllyTeam.Skills.Count >= 1)
			{
				AllyTeam.Skills[0].MyButton.Waste();
			}
			break;
		case "targetview":
			CheatEnabled();
			PlayData.EnemyCastView = true;
			break;
		case "lian":
		{
			CheatEnabled();
			int num;
			for (num = 0; num < AllyTeam.Skills.Count; num++)
			{
				AllyTeam.Skills[num].Delete();
				num--;
			}
			AllyTeam.Draw();
			break;
		}
		case "deal":
			CheatEnabled();
			EnemyList[0].Damage(AllyList[0], 100, Cri: false);
			break;
		case "turn":
			CheatEnabled();
			foreach (BattleAlly ally3 in AllyList)
			{
				ally3.ActionCount = 1;
				ally3.Overload = 0;
			}
			AllyTeam.AP = AllyTeam.MAXAP;
			ActWindow.Window.GetSkillData(AllyTeam);
			AllyTeam.DiscardCount = 1;
			break;
		case "zxc":
			CheatEnabled();
			foreach (BattleAlly ally4 in AllyList)
			{
				ally4.ActionCount = 1;
				ally4.Overload = 0;
			}
			AllyTeam.AP = AllyTeam.MAXAP;
			ActWindow.Window.GetSkillData(AllyTeam);
			AllyTeam.DiscardCount = 1;
			break;
		case "test":
			CheatEnabled();
			AllyList[0].Damage(EnemyList[0], 10, Cri: false);
			break;
		case "alldeal":
			CheatEnabled();
			{
				foreach (BattleEnemy enemy5 in EnemyList)
				{
					enemy5.Damage(AllyList[0], 100, Cri: false);
				}
				break;
			}
		case "on":
			CheatEnabled();
			ActWindow.On = true;
			Debug.Log("ON");
			break;
		case "enemydebuff":
			CheatEnabled();
			EnemyList[0].BuffAdd(GDEItemKeys.Buff_B_Hein_T_2, AllyList[0], hide: false, 100);
			break;
		case "count":
		{
			CheatEnabled();
			for (int j = 0; j < 14; j++)
			{
				CastEnqueue(EnemyTeam.AliveChars.Random(), AllyTeam.AliveChars[0].Skills[0]);
			}
			break;
		}
		}
	}

	public static void DelayDialogueInput(IEnumerator corutin)
	{
		instance.DialogueDelays.Enqueue(corutin);
	}

	public static void DelayInput(IEnumerator corutin)
	{
		instance.EffectDelays.Enqueue(corutin);
	}

	public static void DelayInputAfter(IEnumerator corutin)
	{
		instance.EffectDelaysAfter.Enqueue(corutin);
	}

	public void CheatEnabled()
	{
		CheatChat = "";
	}
}
