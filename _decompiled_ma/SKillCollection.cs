using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SKillCollection : CollectionBase
{
	private enum ShowType
	{
		All,
		Deal,
		Heal,
		Tank,
		Etc
	}

	private enum Page
	{
		First,
		Second,
		Third,
		Fourth,
		Fifth
	}

	public enum EPadState
	{
		None,
		Character,
		Skill,
		ShowImage
	}

	private class SkillComparer : IComparer<GameObject>
	{
		public int Compare(GameObject x, GameObject y)
		{
			if (x.GetComponent<SkillPrefab>().ClassNum < y.GetComponent<SkillPrefab>().ClassNum)
			{
				return -1;
			}
			if (x.GetComponent<SkillPrefab>().ClassNum > y.GetComponent<SkillPrefab>().ClassNum)
			{
				return 1;
			}
			return 0;
		}
	}

	public GameObject SkillPrefab;

	public GameObject Skill_CharSelectPrefab;

	public CharacterCollection CC;

	public SkillView SkillViewPrefab;

	[HideInInspector]
	public SkillView SkillViewObj;

	private Dictionary<string, Sprite> FaceSprites = new Dictionary<string, Sprite>();

	private List<GameObject> Align = new List<GameObject>();

	private List<GameObject> Align_Char = new List<GameObject>();

	[HideInInspector]
	public List<GameObject> NowSkills = new List<GameObject>();

	private List<GDESkillData> PlusSkillKey = new List<GDESkillData>();

	public GameObject ButtonAlign;

	public GameObject Align_CharSelect;

	public GameObject AllAlign;

	public GameObject NowAlign;

	private List<GameObject> MySkills = new List<GameObject>();

	private List<string> CharKeys = new List<string>();

	private List<GDECharacterData> CharDatas = new List<GDECharacterData>();

	private List<string> SkillKeys = new List<string>();

	private List<GDESkillData> AllSkill = new List<GDESkillData>();

	[Header("Contain UI")]
	public Sprite DefaultSkillLine;

	public Sprite RareSkillLine;

	public Sprite EnemyTargetBG;

	public Sprite MP_Quick;

	public Sprite MP_Quick_ColorBlindness;

	public List<Image> ShowImages;

	public GameObject ShowEffect;

	public List<GameObject> PageFlipBtn;

	public List<GameObject> Lines;

	private List<bool> LinesOn = new List<bool>();

	private List<PageNum> PageNumList = new List<PageNum>();

	private string NowChar;

	private int NowCharIndex;

	[HideInInspector]
	public int PadIndex_Char;

	private int PadIndex_Skill;

	private int PadIndex_ShowImage;

	private Vector2 _PadSize = Vector2.one;

	private ShowType type;

	private Page page;

	public EPadState PadState = EPadState.Character;

	private int PageCount = 9;

	private int PNum;

	private int PageIndex;

	private int PlusPageIndex;

	public bool CantDestroy
	{
		get
		{
			if (!GamepadManager.IsLayoutMode)
			{
				return false;
			}
			if (Layouts.Count > 0 && GamepadManager.Get() == Layouts["SkillLayout"])
			{
				return true;
			}
			return false;
		}
	}

	private bool IsShowLucySkill(string key)
	{
		if (!(key == GDEItemKeys.Skill_S_Lucy_0) && !(key == GDEItemKeys.Skill_S_Lucy_0_Plus) && !(key == GDEItemKeys.Skill_S_PopcornGirl_Lucy_1) && !(key == GDEItemKeys.Skill_S_PopcornGirl_Lucy_2))
		{
			return key == GDEItemKeys.Skill_S_PopcornGirl_Lucy_3;
		}
		return true;
	}

	private void Start()
	{
		Init();
	}

	private void Update()
	{
		if (SkillViewObj != null && SkillViewObj.gameObject.activeSelf)
		{
			return;
		}
		if (NowPageNum == PlusPageIndex)
		{
			for (int i = 0; i < 2; i++)
			{
				Lines[i].SetActive(LinesOn[i]);
			}
		}
		else
		{
			Lines[0].SetActive(value: false);
			Lines[1].SetActive(value: false);
		}
		if (GamepadManager.IsLayoutMode && Layouts.Count > 0 && GamepadManager.Get() == Layouts["SkillLayout"])
		{
			if (GamepadManager.GetTargetIndex() < PageCount * PNum)
			{
				LeftFlipBtn();
			}
			if (GamepadManager.GetTargetIndex() >= PageCount * (PNum + 1))
			{
				RightFlipBtn();
			}
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.A) || Collections.Scroll > 0f || Input.GetKeyDown(KeyCode.LeftArrow))
			{
				LeftFlipBtn();
			}
			if (Input.GetKeyDown(KeyCode.D) || Collections.Scroll < 0f || Input.GetKeyDown(KeyCode.RightArrow))
			{
				RightFlipBtn();
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Collections.Scroll > 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
			{
				LeftFlipBtn();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Collections.Scroll < 0f || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
			{
				RightFlipBtn();
			}
		}
	}

	private void Init()
	{
		PadState = EPadState.None;
		LinesOn.Add(item: false);
		LinesOn.Add(item: false);
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Skill, out SkillKeys);
		AllSkill.Clear();
		foreach (string skillKey in SkillKeys)
		{
			if (skillKey != "")
			{
				GDESkillData gDESkillData = new GDESkillData(skillKey);
				gDESkillData.KeyID = gDESkillData.Key;
				AllSkill.Add(gDESkillData);
			}
		}
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out CharKeys);
		foreach (string charKey in CharKeys)
		{
			if (!(charKey == GDEItemKeys.Character_AllyDoll))
			{
				GDECharacterData item = new GDECharacterData(charKey);
				CharDatas.Add(item);
			}
		}
		foreach (GDECharacterData charData in CharDatas)
		{
			FaceSprites.Add(charData.Key, AddressableLoadManager.LoadAsyncCompletion<Sprite>(charData.CollectionSprite_SkillFace_Path, AddressableLoadManager.ManageType.Collection));
		}
		FaceSprites.Add("Lucys", AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/Collections/Face/Lucy.png", AddressableLoadManager.ManageType.Collection));
		FaceSprites.Add("Public", AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/Collections/Face/Public.png", AddressableLoadManager.ManageType.Collection));
		FaceSprites.Add("DLC_Swim", AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/Collections/Face/DLC_Swim.png", AddressableLoadManager.ManageType.Collection));
		FaceSprites.Add("DLC_Casino", AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/Collections/Face/DLC_Casino.png", AddressableLoadManager.ManageType.Collection));
		Init_CharSelect();
		PageNumInit();
		ChangeCharacterKey("Hein");
		base.gameObject.SetActive(value: false);
	}

	private void SkillLoad(string Key, bool IsLoad = false)
	{
		PlusSkillKey.Clear();
		if (!IsLoad)
		{
			SkillAdd(Key);
		}
		SkillView(Key, IsLoad);
	}

	private void SkillView(string Key, bool IsLoad)
	{
		bool flag = false;
		int num = 0;
		foreach (GameObject mySkill in MySkills)
		{
			SkillPrefab component = mySkill.GetComponent<SkillPrefab>();
			if (component.CharKey == Key)
			{
				mySkill.SetActive(value: true);
				if (!component.IsPlusSkill)
				{
					num++;
				}
				if (component.IsPlusSkill)
				{
					flag = true;
				}
			}
			else
			{
				mySkill.SetActive(value: false);
			}
		}
		PlusPageIndex = num / 9;
		if (PlusSkillKey.Count > 0 || flag)
		{
			int num2 = num % 9;
			if (num2 >= 1 && num2 < 4)
			{
				LinesOn[0] = true;
				LinesOn[1] = false;
			}
			else if (num2 >= 4 && num2 < 7)
			{
				LinesOn[0] = false;
				LinesOn[1] = true;
			}
			else
			{
				LinesOn[0] = false;
				LinesOn[1] = false;
			}
			if (IsLoad)
			{
				return;
			}
			if (num % 3 == 1)
			{
				for (int i = 0; i < 2; i++)
				{
					GameObject gameObject = Object.Instantiate(SkillPrefab, NowAlign.transform);
					SkillPrefab component2 = gameObject.GetComponent<SkillPrefab>();
					component2.IsEmpty = true;
					component2.CharKey = Key;
					component2.ClassNum = 98;
					MySkills.Add(gameObject);
				}
			}
			else if (num % 3 == 2)
			{
				GameObject gameObject2 = Object.Instantiate(SkillPrefab, NowAlign.transform);
				SkillPrefab component3 = gameObject2.GetComponent<SkillPrefab>();
				component3.IsEmpty = true;
				component3.CharKey = Key;
				component3.ClassNum = 98;
				MySkills.Add(gameObject2);
			}
			{
				foreach (GDESkillData i2 in PlusSkillKey)
				{
					GameObject gameObject3 = Object.Instantiate(SkillPrefab, AllAlign.transform);
					SkillPrefab component4 = gameObject3.GetComponent<SkillPrefab>();
					component4.Main = this;
					component4.CharKey = Key;
					component4.MPNum.text = i2.UseAp.ToString();
					if (i2.UseAp < 0)
					{
						component4.Crystal.gameObject.SetActive(value: false);
						component4.MPNum.gameObject.SetActive(value: false);
						component4.Effect.SetActive(value: false);
					}
					component4.Data = i2;
					component4.IsPlusSkill = true;
					component4.SkillName.text = "";
					string text = i2.Image_0_Path;
					if (Key == "DLC_Swim")
					{
						foreach (GDEVFXSkillData allVFXSkill in CharacterSkinData.GetAllVFXSkills(2780000u))
						{
							if (i2.KeyID == allVFXSkill.MySkill.KeyID && allVFXSkill.SkillImage_Path.Count > 0)
							{
								text = allVFXSkill.SkillImage_Path[0];
								break;
							}
						}
						if (CharacterSkinData.SwimDLCSkillKeyList.Contains(i2.KeyID) || CharacterSkinData.GetAllVFXSkills(2780000u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == i2.KeyID))
						{
							component4.SkillName.text = "<sprite name=SwimDLCIcon>";
						}
					}
					else if (Key == "DLC_Casino")
					{
						foreach (GDEVFXSkillData allVFXSkill2 in CharacterSkinData.GetAllVFXSkills(3193720u))
						{
							if (i2.KeyID == allVFXSkill2.MySkill.KeyID && allVFXSkill2.SkillImage_Path.Count > 0)
							{
								text = allVFXSkill2.SkillImage_Path[0];
								break;
							}
						}
						if (CharacterSkinData.CasinoDLCSkillKeyList.Contains(i2.KeyID) || CharacterSkinData.GetAllVFXSkills(3193720u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == i2.KeyID))
						{
							component4.SkillName.text = "<sprite name=CasinoDLCIcon>";
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Collection, gameObject3.GetComponent<SkillPrefab>().SkillImage);
					}
					component4.SkillName.text += i2.Name;
					component4.SkillTargetText.text = SkillTarget(i2.Target);
					component4.ClassNum = 99;
					if (i2.NotCount)
					{
						component4.Crystal.sprite = MP_Quick;
						if (SaveManager.NowData.GameOptions.ColorBlindness)
						{
							component4.Crystal.sprite = MP_Quick_ColorBlindness;
						}
					}
					if (i2.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
					{
						component4.SkillClassImage.gameObject.SetActive(value: false);
					}
					if (i2.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
					{
						component4.SkillClassImage.gameObject.SetActive(value: true);
						component4.SkillClassImage.sprite = DefaultSkillLine;
					}
					if (i2.Rare || i2.User == "Lucy")
					{
						component4.SkillClassImage.gameObject.SetActive(value: true);
						component4.SkillClassImage.sprite = RareSkillLine;
						component4.ClassNum = 100;
					}
					if (i2.Target.Key == GDEItemKeys.s_targettype_all_enemy || i2.Target.Key == GDEItemKeys.s_targettype_enemy || i2.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || i2.Target.Key == GDEItemKeys.s_targettype_random_enemy)
					{
						component4.SkillTargetImage.sprite = EnemyTargetBG;
						component4.SkillTargetText.color = Color.white;
					}
					if (i2.Target.Key == GDEItemKeys.s_targettype_Misc || i2.Target.Key == GDEItemKeys.s_targettype_choiceskill)
					{
						component4.SkillTargetImage.gameObject.SetActive(value: false);
					}
					MySkills.Add(gameObject3);
				}
				return;
			}
		}
		LinesOn[0] = false;
		LinesOn[1] = false;
	}

	public void SkillViewAdd(string View)
	{
		if (!string.IsNullOrEmpty(View) && PlusSkillKey.Find((GDESkillData a) => a.Key == View) == null)
		{
			PlusSkillKey.Add(new GDESkillData(View));
			GDESkillData tempS = new GDESkillData(View);
			if (!string.IsNullOrEmpty(tempS.PlusSkillView) && PlusSkillKey.Find((GDESkillData a) => a.Key == tempS.PlusSkillView) == null)
			{
				SkillViewAdd(tempS.PlusSkillView);
			}
		}
	}

	public void SkillViewAdd_DLC(string View)
	{
		if (!string.IsNullOrEmpty(View) && PlusSkillKey.Find((GDESkillData a) => a.Key == View) == null)
		{
			PlusSkillKey.Add(new GDESkillData(View));
			GDESkillData tempS = new GDESkillData(View);
			if (!string.IsNullOrEmpty(tempS.PlusSkillView) && PlusSkillKey.Find((GDESkillData a) => a.Key == tempS.PlusSkillView) == null)
			{
				SkillViewAdd_DLC(tempS.PlusSkillView);
			}
		}
	}

	private void SkillAdd(string Key)
	{
		if (Key == "DLC_Swim")
		{
			List<GDEVFXSkillData> list = (from v in CharacterSkinData.GetAllVFXSkills(2780000u)
				where v.SkillImage_Path.Count != 0 && !v.IsPlusSkill
				select v).ToList();
			List<GDESkillData> list2 = new List<GDESkillData>();
			list2 = AllSkill.Where((GDESkillData v) => CharacterSkinData.SwimDLCSkillKeyList.Contains(v.KeyID)).ToList();
			foreach (GDESkillData item in list2)
			{
				AllSkill.Remove(item);
			}
			foreach (GDESkillData item2 in list2)
			{
				GDEVFXSkillData gDEVFXSkillData = new GDEVFXSkillData(item2.KeyID);
				gDEVFXSkillData.MySkill = item2;
				gDEVFXSkillData.Particle_Path = "";
				gDEVFXSkillData.IsPlusSkill = true;
				list.Add(gDEVFXSkillData);
			}
			list = list.OrderBy((GDEVFXSkillData v) => v.MySkill.User).ToList();
			{
				foreach (GDEVFXSkillData item3 in list)
				{
					GDESkillData s = item3.MySkill;
					GameObject gameObject = Object.Instantiate(SkillPrefab, AllAlign.transform);
					SkillPrefab component = gameObject.GetComponent<SkillPrefab>();
					component.Main = this;
					component.CharKey = Key;
					component.MPNum.text = s.UseAp.ToString();
					component.Data = s;
					component.vData = item3;
					component.ClassNum = GetClassNumByCharKey(s.User);
					if (item3.SkillImage_Path != null)
					{
						if (!string.IsNullOrEmpty(item3.SkillImage_Path[0]))
						{
							AddressableLoadManager.LoadAsyncAction(item3.SkillImage_Path[0], AddressableLoadManager.ManageType.Collection, component.SkillImage);
						}
					}
					else if (!string.IsNullOrEmpty(s.Image_0_Path))
					{
						AddressableLoadManager.LoadAsyncAction(s.Image_0_Path, AddressableLoadManager.ManageType.Collection, component.SkillImage);
					}
					SkillViewAdd_DLC(s.PlusSkillView);
					if (CharacterSkinData.SwimDLCSkillKeyList.Contains(s.KeyID) || CharacterSkinData.GetAllVFXSkills(2780000u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == s.KeyID))
					{
						component.SkillName.text = "<sprite name=SwimDLCIcon>";
					}
					component.SkillName.text += s.Name;
					component.SkillTargetText.text = SkillTarget(s.Target);
					if (s.NotCount)
					{
						component.Crystal.sprite = MP_Quick;
						if (SaveManager.NowData.GameOptions.ColorBlindness)
						{
							component.Crystal.sprite = MP_Quick_ColorBlindness;
						}
					}
					if (s.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
					{
						component.SkillClassImage.gameObject.SetActive(value: false);
					}
					if (s.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
					{
						component.SkillClassImage.gameObject.SetActive(value: true);
						component.SkillClassImage.sprite = DefaultSkillLine;
					}
					if (s.Rare || s.User == "Lucy")
					{
						component.SkillClassImage.gameObject.SetActive(value: true);
						component.SkillClassImage.sprite = RareSkillLine;
						if (s.User == "Lucy")
						{
							component.ClassNum = -1;
						}
					}
					if (s.User.Contains("LucyDraw"))
					{
						component.ClassNum = -2;
					}
					if (s.KeyID == GDEItemKeys.Skill_S_LucySwimDLC_0)
					{
						component.ClassNum = -4;
					}
					if (s.KeyID == GDEItemKeys.Skill_S_S_LucySwimDLC_0_Plus)
					{
						component.ClassNum = -3;
					}
					if (s.Target.Key == GDEItemKeys.s_targettype_all_enemy || s.Target.Key == GDEItemKeys.s_targettype_enemy || s.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || s.Target.Key == GDEItemKeys.s_targettype_random_enemy)
					{
						component.SkillTargetImage.sprite = EnemyTargetBG;
						component.SkillTargetText.color = Color.white;
					}
					if (s.Target.Key == GDEItemKeys.s_targettype_Misc || s.Target.Key == GDEItemKeys.s_targettype_choiceskill)
					{
						component.SkillTargetImage.gameObject.SetActive(value: false);
					}
					MySkills.Add(gameObject);
				}
				return;
			}
		}
		if (Key == "DLC_Casino")
		{
			List<GDEVFXSkillData> list3 = (from v in CharacterSkinData.GetAllVFXSkills(3193720u)
				where v.SkillImage_Path.Count != 0 && !v.IsPlusSkill
				select v).ToList();
			List<GDESkillData> list4 = new List<GDESkillData>();
			list4 = AllSkill.Where((GDESkillData v) => CharacterSkinData.CasinoDLCSkillKeyList.Contains(v.KeyID)).ToList();
			foreach (GDESkillData item4 in list4)
			{
				AllSkill.Remove(item4);
			}
			foreach (GDESkillData item5 in list4)
			{
				GDEVFXSkillData gDEVFXSkillData2 = new GDEVFXSkillData(item5.KeyID);
				gDEVFXSkillData2.MySkill = item5;
				gDEVFXSkillData2.Particle_Path = "";
				gDEVFXSkillData2.IsPlusSkill = true;
				list3.Add(gDEVFXSkillData2);
			}
			list3 = list3.OrderBy((GDEVFXSkillData v) => v.MySkill.User).ToList();
			{
				foreach (GDEVFXSkillData item6 in list3)
				{
					GDESkillData s2 = item6.MySkill;
					GameObject gameObject2 = Object.Instantiate(SkillPrefab, AllAlign.transform);
					SkillPrefab component2 = gameObject2.GetComponent<SkillPrefab>();
					component2.Main = this;
					component2.CharKey = Key;
					component2.MPNum.text = s2.UseAp.ToString();
					component2.Data = s2;
					component2.vData = item6;
					component2.ClassNum = GetClassNumByCharKey(s2.User);
					if (item6.SkillImage_Path != null)
					{
						if (!string.IsNullOrEmpty(item6.SkillImage_Path[0]))
						{
							AddressableLoadManager.LoadAsyncAction(item6.SkillImage_Path[0], AddressableLoadManager.ManageType.Collection, component2.SkillImage);
						}
					}
					else if (!string.IsNullOrEmpty(s2.Image_0_Path))
					{
						AddressableLoadManager.LoadAsyncAction(s2.Image_0_Path, AddressableLoadManager.ManageType.Collection, component2.SkillImage);
					}
					SkillViewAdd_DLC(s2.PlusSkillView);
					if (CharacterSkinData.CasinoDLCSkillKeyList.Contains(s2.KeyID) || CharacterSkinData.GetAllVFXSkills(3193720u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == s2.KeyID))
					{
						component2.SkillName.text = "<sprite name=CasinoDLCIcon>";
					}
					component2.SkillName.text += s2.Name;
					component2.SkillTargetText.text = SkillTarget(s2.Target);
					if (s2.NotCount)
					{
						component2.Crystal.sprite = MP_Quick;
						if (SaveManager.NowData.GameOptions.ColorBlindness)
						{
							component2.Crystal.sprite = MP_Quick_ColorBlindness;
						}
					}
					if (s2.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
					{
						component2.SkillClassImage.gameObject.SetActive(value: false);
					}
					if (s2.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
					{
						component2.SkillClassImage.gameObject.SetActive(value: true);
						component2.SkillClassImage.sprite = DefaultSkillLine;
					}
					if (s2.Rare || s2.User == "Lucy")
					{
						component2.SkillClassImage.gameObject.SetActive(value: true);
						component2.SkillClassImage.sprite = RareSkillLine;
						if (s2.User == "Lucy")
						{
							component2.ClassNum = -1;
						}
					}
					if (s2.User.Contains("LucyDraw"))
					{
						component2.ClassNum = -2;
					}
					if (s2.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0)
					{
						component2.ClassNum = -4;
					}
					if (s2.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus)
					{
						component2.ClassNum = -3;
					}
					if (s2.Target.Key == GDEItemKeys.s_targettype_all_enemy || s2.Target.Key == GDEItemKeys.s_targettype_enemy || s2.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || s2.Target.Key == GDEItemKeys.s_targettype_random_enemy)
					{
						component2.SkillTargetImage.sprite = EnemyTargetBG;
						component2.SkillTargetText.color = Color.white;
					}
					if (s2.Target.Key == GDEItemKeys.s_targettype_Misc || s2.Target.Key == GDEItemKeys.s_targettype_choiceskill)
					{
						component2.SkillTargetImage.gameObject.SetActive(value: false);
					}
					MySkills.Add(gameObject2);
				}
				return;
			}
		}
		for (int num = 0; num < AllSkill.Count; num++)
		{
			GDESkillData gDESkillData = AllSkill[num];
			if (gDESkillData.User == Key || gDESkillData.LucyPartyDraw == Key)
			{
				GameObject gameObject3 = Object.Instantiate(SkillPrefab, AllAlign.transform);
				SkillPrefab component3 = gameObject3.GetComponent<SkillPrefab>();
				component3.Main = this;
				component3.CharKey = Key;
				component3.MPNum.text = gDESkillData.UseAp.ToString();
				component3.Data = gDESkillData;
				if (!string.IsNullOrEmpty(gDESkillData.Image_0_Path))
				{
					AddressableLoadManager.LoadAsyncAction(gDESkillData.Image_0_Path, AddressableLoadManager.ManageType.Collection, gameObject3.GetComponent<SkillPrefab>().SkillImage);
				}
				SkillViewAdd(gDESkillData.PlusSkillView);
				component3.SkillName.text = gDESkillData.Name;
				component3.SkillTargetText.text = SkillTarget(gDESkillData.Target);
				component3.ClassNum = 0;
				if (gDESkillData.LucyPartyDraw == Key)
				{
					component3.LucyFace.SetActive(value: true);
					component3.ClassNum = 3;
				}
				if (!SaveManager.savemanager._DebugMode)
				{
					GDECharacterData gDECharacterData = new GDECharacterData(Key);
					if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
					{
						bool flag = false;
						if (gDECharacterData.FirstSkill != null && gDECharacterData.FirstSkill.Key != gDESkillData.Key)
						{
							flag = true;
						}
						else if (gDECharacterData.FirstSkill == null)
						{
							flag = true;
						}
						if (flag)
						{
							component3.SkillImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
							component3.IsUnknown = true;
							component3.Crystal.gameObject.SetActive(value: false);
							component3.MPNum.gameObject.SetActive(value: false);
							component3.Effect.SetActive(value: false);
							component3.SkillName.text = ScriptLocalization.UI_Collections.Unknown;
							component3.SkillTargetText.text = "???";
							component3.SkillTargetText.alignment = TextAlignmentOptions.Center;
						}
					}
				}
				if (gDESkillData.NotCount)
				{
					component3.Crystal.sprite = MP_Quick;
					if (SaveManager.NowData.GameOptions.ColorBlindness)
					{
						component3.Crystal.sprite = MP_Quick_ColorBlindness;
					}
				}
				if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
				{
					component3.SkillClassImage.gameObject.SetActive(value: false);
				}
				if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
				{
					component3.SkillClassImage.gameObject.SetActive(value: true);
					component3.SkillClassImage.sprite = DefaultSkillLine;
					component3.ClassNum = 1;
				}
				if (gDESkillData.Rare || gDESkillData.User == "Lucy")
				{
					component3.SkillClassImage.gameObject.SetActive(value: true);
					component3.SkillClassImage.sprite = RareSkillLine;
					component3.ClassNum = 2;
				}
				if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_all_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || gDESkillData.Target.Key == GDEItemKeys.s_targettype_random_enemy)
				{
					component3.SkillTargetImage.sprite = EnemyTargetBG;
					component3.SkillTargetText.color = Color.white;
				}
				if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_Misc || gDESkillData.Target.Key == GDEItemKeys.s_targettype_choiceskill)
				{
					component3.SkillTargetImage.gameObject.SetActive(value: false);
				}
				MySkills.Add(gameObject3);
			}
			if (Key == "Public" && !gDESkillData.NoDrop && gDESkillData.Category.Key == "PublicSkill")
			{
				GameObject gameObject4 = Object.Instantiate(SkillPrefab, AllAlign.transform);
				SkillPrefab component4 = gameObject4.GetComponent<SkillPrefab>();
				component4.Main = this;
				component4.CharKey = Key;
				component4.MPNum.text = gDESkillData.UseAp.ToString();
				component4.Data = gDESkillData;
				AddressableLoadManager.LoadAsyncAction(gDESkillData.Image_0_Path, AddressableLoadManager.ManageType.Collection, component4.SkillImage);
				component4.SkillName.text = gDESkillData.Name;
				component4.SkillTargetText.text = SkillTarget(gDESkillData.Target);
				if (!SaveManager.savemanager._DebugMode && !SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
				{
					component4.SkillImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					component4.IsUnknown = true;
					component4.Crystal.gameObject.SetActive(value: false);
					component4.MPNum.gameObject.SetActive(value: false);
					component4.Effect.SetActive(value: false);
					component4.SkillName.text = ScriptLocalization.UI_Collections.Unknown;
					component4.SkillTargetText.text = "???";
					component4.SkillTargetText.alignment = TextAlignmentOptions.Center;
				}
				if (gDESkillData.NotCount)
				{
					component4.Crystal.sprite = MP_Quick;
					if (SaveManager.NowData.GameOptions.ColorBlindness)
					{
						component4.Crystal.sprite = MP_Quick_ColorBlindness;
					}
				}
				if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
				{
					component4.SkillClassImage.gameObject.SetActive(value: false);
					component4.ClassNum = 0;
				}
				if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
				{
					component4.SkillClassImage.gameObject.SetActive(value: true);
					component4.SkillClassImage.sprite = DefaultSkillLine;
					component4.ClassNum = 1;
				}
				if (gDESkillData.Rare || gDESkillData.User == "Lucy")
				{
					component4.SkillClassImage.gameObject.SetActive(value: true);
					component4.SkillClassImage.sprite = RareSkillLine;
					component4.ClassNum = 2;
				}
				if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_all_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || gDESkillData.Target.Key == GDEItemKeys.s_targettype_random_enemy)
				{
					component4.SkillTargetImage.sprite = EnemyTargetBG;
					component4.SkillTargetText.color = Color.white;
				}
				if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_Misc || gDESkillData.Target.Key == GDEItemKeys.s_targettype_choiceskill)
				{
					component4.SkillTargetImage.gameObject.SetActive(value: false);
				}
				MySkills.Add(gameObject4);
			}
			if (!(Key == "Lucys") || ((!(gDESkillData.Category.Key == "LucySkill") || !gDESkillData.User.Contains("Lucy") || gDESkillData.NoDrop || !(gDESkillData.LucyPartyDraw == "")) && !IsShowLucySkill(gDESkillData.KeyID)) || CharacterSkinData.SwimDLCSkillKeyList.Contains(gDESkillData.KeyID) || CharacterSkinData.CasinoDLCSkillKeyList.Contains(gDESkillData.KeyID))
			{
				continue;
			}
			GameObject gameObject5 = Object.Instantiate(SkillPrefab, AllAlign.transform);
			SkillPrefab component5 = gameObject5.GetComponent<SkillPrefab>();
			component5.Main = this;
			component5.CharKey = Key;
			component5.MPNum.text = gDESkillData.UseAp.ToString();
			component5.Data = gDESkillData;
			AddressableLoadManager.LoadAsyncAction(gDESkillData.Image_0_Path, AddressableLoadManager.ManageType.Collection, component5.SkillImage);
			component5.SkillName.text = gDESkillData.Name;
			component5.SkillTargetText.text = SkillTarget(gDESkillData.Target);
			if (!SaveManager.savemanager._DebugMode && gDESkillData.Key != "S_Lucy_0" && !SaveManager.NowData.unlockList.SkillPreView.Contains(gDESkillData.Key) && !SaveManager.NowData.unlockList.LucySkillKey.Contains(gDESkillData.Key))
			{
				component5.SkillImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
				component5.IsUnknown = true;
				component5.Crystal.gameObject.SetActive(value: false);
				component5.MPNum.gameObject.SetActive(value: false);
				component5.Effect.SetActive(value: false);
				component5.SkillName.text = ScriptLocalization.UI_Collections.Unknown;
				component5.SkillTargetText.text = "???";
				component5.SkillTargetText.alignment = TextAlignmentOptions.Center;
			}
			if (gDESkillData.User == "LucyCurse")
			{
				component5.IsCurse = true;
			}
			if (gDESkillData.NotCount)
			{
				component5.Crystal.sprite = MP_Quick;
				if (SaveManager.NowData.GameOptions.ColorBlindness)
				{
					component5.Crystal.sprite = MP_Quick_ColorBlindness;
				}
			}
			if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
			{
				component5.SkillClassImage.gameObject.SetActive(value: false);
				component5.ClassNum = 0;
			}
			if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
			{
				component5.SkillClassImage.gameObject.SetActive(value: true);
				component5.SkillClassImage.sprite = DefaultSkillLine;
				component5.ClassNum = 1;
			}
			if (gDESkillData.Rare || gDESkillData.User == "Lucy")
			{
				component5.SkillClassImage.gameObject.SetActive(value: true);
				component5.SkillClassImage.sprite = RareSkillLine;
				component5.ClassNum = 2;
			}
			if (gDESkillData.KeyID == GDEItemKeys.Skill_S_Lucy_0 || gDESkillData.KeyID == GDEItemKeys.Skill_S_Lucy_0_Plus)
			{
				component5.ClassNum = -1;
			}
			if (IsShowLucySkill(gDESkillData.KeyID))
			{
				component5.ClassNum--;
			}
			if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_all_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy || gDESkillData.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || gDESkillData.Target.Key == GDEItemKeys.s_targettype_random_enemy)
			{
				component5.SkillTargetImage.sprite = EnemyTargetBG;
				component5.SkillTargetText.color = Color.white;
			}
			if (gDESkillData.Target.Key == GDEItemKeys.s_targettype_Misc || gDESkillData.Target.Key == GDEItemKeys.s_targettype_choiceskill)
			{
				component5.SkillTargetImage.gameObject.SetActive(value: false);
			}
			MySkills.Add(gameObject5);
		}
	}

	private int GetClassNumByCharKey(string charKey)
	{
		int num = 0;
		if (charKey == GDEItemKeys.Character_Hein)
		{
			num = 0;
		}
		if (charKey == GDEItemKeys.Character_Joey)
		{
			num = 1;
		}
		if (charKey == GDEItemKeys.Character_Sizz)
		{
			num = 2;
		}
		if (charKey == GDEItemKeys.Character_Trisha)
		{
			num = 3;
		}
		if (charKey == GDEItemKeys.Character_MissChain)
		{
			num = 4;
		}
		if (charKey == GDEItemKeys.Character_Azar)
		{
			num = 5;
		}
		if (charKey == GDEItemKeys.Character_Lian)
		{
			num = 6;
		}
		if (charKey == GDEItemKeys.Character_Phoenix)
		{
			num = 7;
		}
		if (charKey == GDEItemKeys.Character_Priest)
		{
			num = 8;
		}
		if (charKey == GDEItemKeys.Character_Prime)
		{
			num = 9;
		}
		if (charKey == GDEItemKeys.Character_ShadowPriest)
		{
			num = 10;
		}
		if (charKey == GDEItemKeys.Character_SilverStein)
		{
			num = 11;
		}
		if (charKey == GDEItemKeys.Character_Queen)
		{
			num = 12;
		}
		if (charKey == GDEItemKeys.Character_TW_Red)
		{
			num = 13;
		}
		if (charKey == GDEItemKeys.Character_TW_Blue)
		{
			num = 14;
		}
		if (charKey == GDEItemKeys.Character_Control)
		{
			num = 15;
		}
		if (charKey == GDEItemKeys.Character_Mement)
		{
			num = 16;
		}
		if (charKey == GDEItemKeys.Character_Ilya)
		{
			num = 17;
		}
		if (charKey == GDEItemKeys.Character_Leryn)
		{
			num = 18;
		}
		if (charKey == GDEItemKeys.Character_Momori)
		{
			num = 19;
		}
		return num + 3;
	}

	private void PageNumInit()
	{
		for (int i = 0; i <= 10; i++)
		{
			GameObject gameObject = Object.Instantiate(PageNumObj.gameObject, ButtonAlign.transform);
			PageNum p = gameObject.GetComponent<PageNum>();
			p.Index = i;
			p.MyButton.onClick.AddListener(delegate
			{
				InitPageNum(p.Index);
			});
			p.Init();
			p.Main = this;
			PageNumList.Add(p);
		}
		RightBtn.transform.SetParent(ButtonAlign.transform);
	}

	private IEnumerator Co_ChangeLayout(PadLayout p)
	{
		yield return null;
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(p, IndexChange: true);
	}

	private void SortAlign(GameObject align, string key)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < align.transform.childCount; i++)
		{
			list.Add(align.transform.GetChild(i).gameObject);
		}
		list.Sort(new SkillComparer());
		int num;
		for (num = 0; num < align.transform.childCount; num++)
		{
			align.transform.GetChild(num).SetParent(null);
			num--;
		}
		foreach (GameObject item in list)
		{
			item.transform.SetParent(align.transform);
		}
		for (int j = 0; j < align.transform.childCount; j++)
		{
			if (align.transform.GetChild(j).GetComponent<SkillPrefab>().LucyFace.activeSelf)
			{
				Transform child = align.transform.GetChild(j);
				child.SetParent(null);
				child.SetParent(align.transform);
			}
		}
		list.Clear();
		if (!(key == "Lucys"))
		{
			return;
		}
		for (int k = 0; k < align.transform.childCount; k++)
		{
			if (!align.transform.GetChild(k).GetComponent<SkillPrefab>().IsCurse)
			{
				list.Add(align.transform.GetChild(k).gameObject);
			}
		}
		foreach (GameObject item2 in list)
		{
			item2.transform.SetParent(null);
			item2.transform.SetParent(align.transform);
		}
	}

	public void ChangeToCharLayout()
	{
		int targetIndex = 0;
		for (int i = 0; i < Align_Char.Count; i++)
		{
			if (Align_Char[i].GetComponent<Skill_CharSelect>().Key == NowChar)
			{
				targetIndex = i;
				break;
			}
		}
		GamepadManager.SetTargetIndex(targetIndex);
		GamepadManager.ChangeLayout(Layouts["CharLayout"], IndexChange: true);
	}

	private void Init_CharSelect()
	{
		GameObject gameObject = null;
		for (int i = 0; i < CharDatas.Count; i++)
		{
			GameObject gameObject2 = Object.Instantiate(Skill_CharSelectPrefab, Align_CharSelect.transform);
			Skill_CharSelect component = gameObject2.GetComponent<Skill_CharSelect>();
			component.Key = CharDatas[i].Key;
			component.Main = this;
			if (FaceSprites.ContainsKey(component.Key))
			{
				component.CharacterImage.sprite = FaceSprites[component.Key];
			}
			component.index = i;
			if (CharDatas[i].Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				component.Category = "Deal";
			}
			else if (CharDatas[i].Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				component.Category = "Tank";
			}
			else if (CharDatas[i].Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				component.Category = "Heal";
			}
			if (!SaveManager.savemanager._DebugMode)
			{
				if (!SaveManager.IsUnlock(component.Key, SaveManager.NowData.unlockList.UnlockCharacter) && CharDatas[i].Lock)
				{
					component.CharacterImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					component.CharacterImage.GetComponent<_2dxFX_GrayScale>().enabled = true;
					component.CharacterImage.color = new Color(1f, 1f, 1f, 0.75f);
					component.LockImage.gameObject.SetActive(value: true);
					component.isLock = true;
				}
				else
				{
					component.CharacterImage.GetComponent<_2dxFX_GrayScale>().enabled = false;
				}
			}
			if (CharDatas[i].Key == GDEItemKeys.Character_LucyC)
			{
				if (SaveManager.NowData.storydata.MainStoryProgress < 6 && !SaveManager.savemanager._DebugMode)
				{
					Skill_CharSelect component2 = gameObject2.GetComponent<Skill_CharSelect>();
					component2.CharacterImage.GetComponent<_2dxFX_GrayScale>()._EffectAmount = 1f;
					component2.CharacterImage.GetComponent<_2dxFX_GrayScale>().enabled = true;
					component2.CharacterImage.color = new Color(1f, 1f, 1f, 0.75f);
					component2.LockImage.gameObject.SetActive(value: true);
					component2.isLock = true;
				}
				gameObject = gameObject2;
			}
			else
			{
				Align_Char.Add(gameObject2);
			}
		}
		gameObject.transform.SetParent(null);
		gameObject.transform.SetParent(Align_CharSelect.transform);
		Align_Char.Add(gameObject);
		GameObject gameObject3 = Object.Instantiate(Skill_CharSelectPrefab, Align_CharSelect.transform);
		Skill_CharSelect component3 = gameObject3.GetComponent<Skill_CharSelect>();
		component3.Category = "Etc";
		component3.Key = "Lucys";
		component3.CharacterImage.sprite = FaceSprites[component3.Key];
		component3.Main = this;
		Align_Char.Add(gameObject3);
		GameObject gameObject4 = Object.Instantiate(Skill_CharSelectPrefab, Align_CharSelect.transform);
		Skill_CharSelect component4 = gameObject4.GetComponent<Skill_CharSelect>();
		component4.Category = "Etc";
		component4.Key = "Public";
		component4.Main = this;
		component4.CharacterImage.sprite = FaceSprites[component4.Key];
		Align_Char.Add(gameObject4);
		GameObject gameObject5 = Object.Instantiate(Skill_CharSelectPrefab, Align_CharSelect.transform);
		Skill_CharSelect component5 = gameObject5.GetComponent<Skill_CharSelect>();
		component5.Category = "Etc";
		component5.Key = "DLC_Swim";
		component5.Main = this;
		component5.CharacterImage.sprite = FaceSprites[component5.Key];
		Align_Char.Add(gameObject5);
		GameObject gameObject6 = Object.Instantiate(Skill_CharSelectPrefab, Align_CharSelect.transform);
		Skill_CharSelect component6 = gameObject6.GetComponent<Skill_CharSelect>();
		component6.Category = "Etc";
		component6.Key = "DLC_Casino";
		component6.Main = this;
		component6.CharacterImage.sprite = FaceSprites[component6.Key];
		Align_Char.Add(gameObject6);
		PadLayout padLayout = new PadLayout();
		padLayout.Index = GamepadManager.LayoutMax;
		padLayout.ColumnNum = 5;
		padLayout.LayoutType = typeof(SKillCollection);
		padLayout.TargetType = typeof(Image);
		padLayout.CanChangeLayoutPrev = false;
		Vector2 size = new Vector2(60f, 60f);
		padLayout.Size = size;
		foreach (Image showImage in ShowImages)
		{
			padLayout.Targets.Add(showImage.GetComponent<RectTransform>());
		}
		GamepadManager.Add(padLayout);
		PadLayout padLayout2 = new PadLayout();
		padLayout2.Index = GamepadManager.LayoutMax;
		padLayout2.ColumnNum = 4;
		padLayout2.LayoutType = typeof(SKillCollection);
		padLayout2.TargetType = typeof(Skill_CharSelect);
		size = new Vector2(Skill_CharSelectPrefab.GetComponent<RectTransform>().sizeDelta.x + 19f, Skill_CharSelectPrefab.GetComponent<RectTransform>().sizeDelta.y + 18f);
		padLayout2.Size = size;
		padLayout2.CanChangeLayoutNext = false;
		foreach (GameObject item in Align_Char)
		{
			padLayout2.Targets.Add(item.GetComponent<RectTransform>());
		}
		GamepadManager.Add(padLayout2);
		Layouts.Add("ShowLayout", padLayout);
		Layouts.Add("CharLayout", padLayout2);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(padLayout2, IndexChange: true);
		size = new Vector2(SkillPrefab.GetComponent<RectTransform>().sizeDelta.x + 27f, SkillPrefab.GetComponent<RectTransform>().sizeDelta.y + 27f);
		PadLayout padLayout3 = new PadLayout();
		padLayout3.ColumnNum = 3;
		padLayout3.Index = GamepadManager.LayoutMax;
		padLayout3.Size = size;
		padLayout3.LayoutType = typeof(SKillCollection);
		padLayout3.TargetType = typeof(SkillPrefab);
		padLayout3.CanChangeLayout = false;
		padLayout3.PageChangeNum = 7;
		GamepadManager.Add(padLayout3);
		Layouts.Add("SkillLayout", padLayout3);
	}

	public string SkillTarget(GDEs_targettypeData TargetType)
	{
		if (TargetType.Key == GDEItemKeys.s_targettype_ally)
		{
			return ScriptLocalization.Battle_Target.Ally;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_all_ally)
		{
			return ScriptLocalization.Battle_Target.All_Ally;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			return ScriptLocalization.Battle_Target.All_Enemy;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_enemy)
		{
			return ScriptLocalization.Battle_Target.Enemy;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_enemy_PlusRandom)
		{
			return ScriptLocalization.Battle_Target.Enemy;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			return ScriptLocalization.Battle_Target.Random_Enemy;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_self)
		{
			return ScriptLocalization.Battle_Target.Self;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_eve)
		{
			return "이브의 대상";
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_otherally)
		{
			return ScriptLocalization.Battle_Target.OtherAlly;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_deathally)
		{
			return "전투 불능 아군";
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_all)
		{
			return ScriptLocalization.Battle_Target.ALL;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_all_onetarget)
		{
			return ScriptLocalization.Battle_Target.OneTarget;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_skill)
		{
			return ScriptLocalization.Battle_Target.Skill;
		}
		if (TargetType.Key == GDEItemKeys.s_targettype_allskill)
		{
			return ScriptLocalization.Battle_Target.AllSkill;
		}
		return "";
	}

	public void ChangeCharacterKey(string Name, bool Click = false)
	{
		foreach (GameObject item in Align_Char)
		{
			Skill_CharSelect component = item.GetComponent<Skill_CharSelect>();
			if (component.Key == Name)
			{
				component.Outline.color = new Color(1f, 1f, 1f, 1f);
				component.MouseClickEffect.gameObject.SetActive(value: true);
				component.isClick = true;
				component.GetComponent<CanvasGroup>().alpha = 1f;
				SkillLoad(Name, component.isLoad);
				component.isLoad = true;
			}
			else
			{
				component.Outline.color = new Color(1f, 1f, 1f, 0.4f);
				component.MouseOverEffect.gameObject.SetActive(value: false);
				component.MouseClickEffect.gameObject.SetActive(value: false);
				component.isClick = false;
				component.GetComponent<CanvasGroup>().alpha = 0.5f;
			}
		}
		int num;
		for (num = 0; num < NowAlign.transform.childCount; num++)
		{
			NowAlign.transform.GetChild(num).SetParent(AllAlign.transform);
			num--;
		}
		NowChar = Name;
		int num2 = 0;
		NowSkills.Clear();
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject mySkill in MySkills)
		{
			if (mySkill.activeSelf)
			{
				if (mySkill.GetComponent<SkillPrefab>().IsCurse)
				{
					list.Add(mySkill);
				}
				else
				{
					NowSkills.Add(mySkill);
				}
			}
		}
		NowSkills.Sort(new SkillComparer());
		foreach (GameObject item2 in list)
		{
			NowSkills.Add(item2);
		}
		Layouts["SkillLayout"].Targets.Clear();
		foreach (GameObject nowSkill in NowSkills)
		{
			nowSkill.transform.SetParent(NowAlign.transform);
			nowSkill.GetComponent<SkillPrefab>().Index = num2;
			num2++;
			Layouts["SkillLayout"].Targets.Add(nowSkill.GetComponent<RectTransform>());
		}
		if (Click)
		{
			Main.StartCoroutine(Co_ChangeLayout(Layouts["SkillLayout"]));
		}
		num2 = NowSkills.Count;
		PageIndex = num2 / PageCount;
		if (num2 % PageCount == 0)
		{
			PageIndex--;
		}
		for (int i = 0; i < PageNumList.Count; i++)
		{
			PageNumList[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j <= PageIndex; j++)
		{
			PageNumList[j].gameObject.SetActive(value: true);
		}
		NowPageNum = -1;
		InitPageNum(0);
	}

	private void NowCharShow(int n)
	{
		switch (n)
		{
		case 0:
			NowChar = "Azar";
			break;
		case 1:
			NowChar = "Joey";
			break;
		case 2:
			NowChar = "MissChain";
			break;
		case 3:
			NowChar = "Hein";
			break;
		case 4:
			NowChar = "Sizz";
			break;
		case 5:
			NowChar = "Trisha";
			break;
		case 6:
			NowChar = "Lian";
			break;
		case 7:
			NowChar = "Priest";
			break;
		case 8:
			NowChar = "Phoenix";
			break;
		case 9:
			NowChar = "Prime";
			break;
		case 10:
			NowChar = "ShadowPriest";
			break;
		case 11:
			NowChar = "SilverStein";
			break;
		case 12:
			NowChar = "TW_Red";
			break;
		case 13:
			NowChar = "TW_Blue";
			break;
		case 14:
			NowChar = "Queen";
			break;
		case 15:
			NowChar = "Control";
			break;
		case 16:
			NowChar = "Mement";
			break;
		case 17:
			NowChar = "Ilya";
			break;
		case 18:
			NowChar = "Leryn";
			break;
		case 19:
			NowChar = "Lucys";
			break;
		case 20:
			NowChar = "Public";
			break;
		case 21:
			NowChar = "DLC_Swim";
			break;
		case 22:
			NowChar = "DLC_Casino";
			break;
		}
	}

	public void ShowImageMouseClick(int n)
	{
		if ((n == 0 && type == ShowType.All) || (n == 1 && type == ShowType.Deal) || (n == 2 && type == ShowType.Heal) || (n == 3 && type == ShowType.Tank) || (n == 4 && type == ShowType.Etc))
		{
			return;
		}
		foreach (Image showImage in ShowImages)
		{
			showImage.GetComponent<CanvasGroup>().alpha = 0.2f;
		}
		ShowImages[n].GetComponent<CanvasGroup>().alpha = 1f;
		ShowEffect.transform.DOMoveX(ShowImages[n].transform.position.x, 0.1f);
		MasterAudio.PlaySound("SE_ClickButton");
		Layouts["CharLayout"].Targets.Clear();
		switch (n)
		{
		case 0:
			type = ShowType.All;
			{
				foreach (GameObject item in Align_Char)
				{
					item.SetActive(value: true);
					Layouts["CharLayout"].Targets.Add(item.GetComponent<RectTransform>());
				}
				break;
			}
		case 1:
			type = ShowType.Deal;
			{
				foreach (GameObject item2 in Align_Char)
				{
					item2.SetActive(value: false);
					if (item2.GetComponent<Skill_CharSelect>().Category == "Deal")
					{
						item2.SetActive(value: true);
						Layouts["CharLayout"].Targets.Add(item2.GetComponent<RectTransform>());
					}
				}
				break;
			}
		case 2:
			type = ShowType.Heal;
			{
				foreach (GameObject item3 in Align_Char)
				{
					item3.SetActive(value: false);
					if (item3.GetComponent<Skill_CharSelect>().Category == "Heal")
					{
						item3.SetActive(value: true);
						Layouts["CharLayout"].Targets.Add(item3.GetComponent<RectTransform>());
					}
				}
				break;
			}
		case 3:
			type = ShowType.Tank;
			{
				foreach (GameObject item4 in Align_Char)
				{
					item4.SetActive(value: false);
					if (item4.GetComponent<Skill_CharSelect>().Category == "Tank")
					{
						item4.SetActive(value: true);
						Layouts["CharLayout"].Targets.Add(item4.GetComponent<RectTransform>());
					}
				}
				break;
			}
		case 4:
			type = ShowType.Etc;
			{
				foreach (GameObject item5 in Align_Char)
				{
					item5.SetActive(value: false);
					if (item5.GetComponent<Skill_CharSelect>().Category == "Etc")
					{
						item5.SetActive(value: true);
						Layouts["CharLayout"].Targets.Add(item5.GetComponent<RectTransform>());
					}
				}
				break;
			}
		}
	}

	public void ShowImageMouseOver(int n)
	{
		if ((n != 0 || type != ShowType.All) && (n != 1 || type != ShowType.Deal) && (n != 2 || type != ShowType.Heal) && (n != 3 || type != ShowType.Tank) && (n != 4 || type != ShowType.Etc))
		{
			ShowImages[n].GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	public void ShowImageMouseExit(int n)
	{
		if ((n != 0 || type != ShowType.All) && (n != 1 || type != ShowType.Deal) && (n != 2 || type != ShowType.Heal) && (n != 3 || type != ShowType.Tank) && (n != 4 || type != ShowType.Etc))
		{
			ShowImages[n].GetComponent<CanvasGroup>().alpha = 0.2f;
		}
	}

	public void InitPageNum(int n)
	{
		if (NowPageNum == n)
		{
			return;
		}
		NowPageNum = n;
		PNum = n;
		MasterAudio.PlaySound("SE_ClickButton");
		foreach (PageNum pageNum in PageNumList)
		{
			pageNum.NonClick();
		}
		PageNumList[n].Click();
		for (int i = 0; i < NowSkills.Count; i++)
		{
			if (PageCount * n <= i && i < PageCount * (n + 1))
			{
				NowSkills[i].SetActive(value: true);
			}
			else
			{
				NowSkills[i].SetActive(value: false);
			}
		}
	}

	public void LeftFlipBtnMouseOver()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LeftFlipBtnMouseExit()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void LeftFlipBtn()
	{
		PNum--;
		if (PNum < 0)
		{
			PNum = 0;
			return;
		}
		ToolTipWindow.ToolTipDestroy();
		InitPageNum(PNum);
	}

	public void RightFlipBtnMouseOver()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void RightFlipBtnMouseExit()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void RightFlipBtn()
	{
		PNum++;
		if (PNum > PageIndex)
		{
			PNum = PageIndex;
			return;
		}
		ToolTipWindow.ToolTipDestroy();
		InitPageNum(PNum);
	}

	public void OnPointerEnter(Transform t, int index, int charIndex)
	{
		BattleAlly battleAlly = PlayData.TempBattleChar(CC.CharacterList[charIndex]);
		Skill skillData = Skill.TempSkill(NowSkills[index].GetComponent<SkillPrefab>().Data.Key, battleAlly, PlayData.TempBattleTeam);
		ToolTipWindow.SkillToolTip(t, skillData, battleAlly, 0, 1, tooltipdestroy: true, ViewSkill: false, ForceManaView: true);
	}

	public void OnPointerEnter(Transform t, int index, SkillPrefab sp)
	{
		string key = sp.Data.User;
		GDECharacterData gDECharacterData = CC.CharacterList.Find((GDECharacterData a) => a.Key == key);
		if (gDECharacterData == null)
		{
			gDECharacterData = CC.CharacterList[0];
		}
		BattleAlly battleAlly = PlayData.TempBattleChar(gDECharacterData);
		Skill skillData = Skill.TempSkill(NowSkills[index].GetComponent<SkillPrefab>().Data.Key, battleAlly, PlayData.TempBattleTeam);
		ToolTipWindow.SkillToolTip_Collection(t, skillData, battleAlly, sp);
	}

	public void OnPointerClick(GDESkillData data, int index, SkillPrefab sp)
	{
		ToolTipWindow.ToolTipDestroy();
		if (SkillViewObj == null)
		{
			SkillViewObj = Object.Instantiate(SkillViewPrefab, Main.transform);
			SkillViewObj.Main = this;
			SkillViewObj.Init(data, index, sp);
		}
		else
		{
			SkillViewObj.gameObject.SetActive(value: true);
			SkillViewObj.Init(data, index, sp);
		}
	}
}
