using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using Mewlist;
using Spine.Unity;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class ClockTowerMap : MonoBehaviour
{
	public Animator ClockAni;

	public MassiveClouds Cloud;

	public float MaxTimeFloat;

	public float NowTimeFloat;

	public float NowVelocity;

	public float NowSpeedVelocity;

	public float NowParticleemission;

	public float NowChromatic;

	public float ChromaticRandomValue;

	public float ShakeX;

	public float ShakeY;

	public List<ParticleSystem> HandParticle;

	public List<MassiveCloudsParameter> parameters;

	public VignetteAndChromaticAberration vignette;

	public Shake camerashake;

	public Animator BlackHoleAni;

	public bool TimeEnd;

	public GameObject LoopObject;

	public Animator MainClockTower;

	private bool lastflag;

	private bool clocktowerenable;

	public GameObject PhoenixHidden;

	public GameObject PhoenixHidden2;

	public GameObject CharacterObj;

	public Transform MainTr;

	public _2dxFX_CircleFade circle1;

	public _2dxFX_CircleFade circle2;

	public GameObject LastParticle;

	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public DialogueTree[] PartyTrees;

	public SkeletonDataAsset[] PartySpines;

	public Dialogue Azar_Dial;

	public DialogueTree AzarDial_Stroy2End;

	public DialogueTree AzarDial_Stroy3End;

	private void Start()
	{
		ClockAni.speed = 0f;
		Cloud = FieldSystem.instance.MainCamera.GetComponent<MassiveClouds>();
		parameters = Cloud.Parameters;
		vignette = FieldSystem.instance.MainCamera.GetComponent<VignetteAndChromaticAberration>();
		camerashake = FieldSystem.instance.MainCamera.GetComponent<Shake>();
		FieldSystem.instance.FieldAllyAlignAni.SetBool("On", value: false);
		if (!SaveManager.NowData.TutorialEnd)
		{
			PhoenixHidden.SetActive(value: true);
			PhoenixHidden2.SetActive(value: false);
		}
		else
		{
			PhoenixHidden.SetActive(value: false);
			PhoenixHidden2.SetActive(value: true);
			Transform[] partyMember = PartyMember;
			for (int i = 0; i < partyMember.Length; i++)
			{
				partyMember[i].gameObject.SetActive(value: false);
			}
			for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
			{
				PartySpine(j, PlayData.TSavedata.Party[j].KeyData);
			}
		}
		CharacterObj.SetActive(PhoenixHidden2.activeInHierarchy);
		if (SaveManager.NowData.storydata.MainStoryProgress >= 7)
		{
			Azar_Dial.gameObject.SetActive(value: false);
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress >= 5)
		{
			Azar_Dial.tree = AzarDial_Stroy3End;
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress >= 3)
		{
			Azar_Dial.tree = AzarDial_Stroy2End;
		}
	}

	public void PartySpine(int Num, string KeyData)
	{
		SkeletonDataAsset skeletonDataAsset = null;
		DialogueTree tree = null;
		if (KeyData == GDEItemKeys.Character_Azar)
		{
			skeletonDataAsset = null;
		}
		else if (KeyData == GDEItemKeys.Character_ShadowPriest)
		{
			skeletonDataAsset = PartySpines[0];
			tree = PartyTrees[0];
		}
		else if (KeyData == GDEItemKeys.Character_Hein)
		{
			skeletonDataAsset = PartySpines[1];
			tree = PartyTrees[1];
		}
		else if (KeyData == GDEItemKeys.Character_Queen)
		{
			skeletonDataAsset = PartySpines[2];
			tree = PartyTrees[2];
		}
		else if (KeyData == GDEItemKeys.Character_Prime)
		{
			skeletonDataAsset = PartySpines[3];
			tree = PartyTrees[3];
		}
		else if (KeyData == GDEItemKeys.Character_Joey)
		{
			skeletonDataAsset = PartySpines[4];
			tree = PartyTrees[4];
		}
		else if (KeyData == GDEItemKeys.Character_Mement)
		{
			skeletonDataAsset = PartySpines[5];
			tree = PartyTrees[5];
		}
		else if (KeyData == GDEItemKeys.Character_Lian)
		{
			skeletonDataAsset = PartySpines[6];
			tree = PartyTrees[6];
		}
		else if (KeyData == GDEItemKeys.Character_MissChain)
		{
			skeletonDataAsset = PartySpines[7];
			tree = PartyTrees[7];
		}
		else if (KeyData == GDEItemKeys.Character_Control)
		{
			skeletonDataAsset = PartySpines[8];
			tree = PartyTrees[8];
		}
		else if (KeyData == GDEItemKeys.Character_Phoenix)
		{
			skeletonDataAsset = PartySpines[9];
			tree = PartyTrees[9];
		}
		else if (KeyData == GDEItemKeys.Character_Priest)
		{
			skeletonDataAsset = PartySpines[10];
			tree = PartyTrees[10];
		}
		else if (KeyData == GDEItemKeys.Character_SilverStein)
		{
			skeletonDataAsset = PartySpines[11];
			tree = PartyTrees[11];
		}
		else if (KeyData == GDEItemKeys.Character_Sizz)
		{
			skeletonDataAsset = PartySpines[12];
			tree = PartyTrees[12];
		}
		else if (KeyData == GDEItemKeys.Character_Trisha)
		{
			skeletonDataAsset = PartySpines[13];
			tree = PartyTrees[13];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Red)
		{
			skeletonDataAsset = PartySpines[14];
			tree = PartyTrees[14];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Blue)
		{
			skeletonDataAsset = PartySpines[15];
			tree = PartyTrees[15];
		}
		else if (KeyData == GDEItemKeys.Character_Ilya)
		{
			skeletonDataAsset = PartySpines[16];
			tree = PartyTrees[16];
		}
		else if (KeyData == GDEItemKeys.Character_Leryn)
		{
			skeletonDataAsset = PartySpines[17];
			tree = PartyTrees[17];
		}
		else if (KeyData == GDEItemKeys.Character_Momori)
		{
			skeletonDataAsset = PartySpines[18];
			tree = PartyTrees[18];
		}
		if (skeletonDataAsset == null)
		{
			PartyMember[Num].gameObject.SetActive(value: false);
			return;
		}
		PartyMember_SK[Num].skeletonDataAsset = skeletonDataAsset;
		PartyMember_SK[Num].Initialize(overwrite: true);
		PartyMember_SK[Num].loop = true;
		PartyMember_Dial[Num].tree = tree;
		PartyMember[Num].gameObject.SetActive(value: true);
	}

	private void Update()
	{
	}

	public void ClockTowerStart()
	{
		MasterAudio.PlaySound("GetTimeS");
		MainClockTower.Play("ClockTowerAni");
		StartCoroutine(delay());
	}

	public IEnumerator delay()
	{
		yield return new WaitForSecondsRealtime(3.5f);
		FieldSystem.instance.MainCamera.GetComponent<Animator>().Play("ClockTowerSetting");
		yield return new WaitForSecondsRealtime(4f);
		clocktowerenable = true;
		MasterAudio.PlaySound("ClockTowerTicking");
	}

	public void FixedUpdate()
	{
		bool flag = false;
		flag = ((clocktowerenable && UIManager.NowActiveUI == null && Input.anyKey) ? true : false);
		circle1._Offset = Mathf.Abs(1f - Misc.PerToNum(1f, Misc.NumToPer(800f, NowSpeedVelocity)));
		circle2._Offset = circle1._Offset;
		MasterAudio.ChangeVariationPitch("ClockTowerTicking", changeAllVariations: true, "ClockTowerTicking", 0f - Misc.PerToNum(2.2f, Misc.NumToPer(800f, NowSpeedVelocity)));
		MasterAudio.SetGroupVolume("ClockTower", circle2._Offset);
		ClockAni.speed = NowTimeFloat;
		NowVelocity += NowSpeedVelocity;
		if (NowChromatic >= 70f)
		{
			ChromaticRandomValue = Random.Range(-10, 10);
			vignette.chromaticAberration = NowChromatic + ChromaticRandomValue;
		}
		else
		{
			vignette.chromaticAberration = NowChromatic;
		}
		foreach (ParticleSystem item in HandParticle)
		{
			ParticleSystem.EmissionModule emission = item.emission;
			emission.rateOverTime = NowParticleemission;
		}
		Cloud.SetOffset(new Vector3(0f, 0f, 0f - NowVelocity));
		if (flag || TimeEnd)
		{
			NowTimeFloat += 0.02f;
			NowSpeedVelocity += 3f;
			NowParticleemission += 0.5f;
			NowChromatic += 0.5f;
			ShakeX += 0.015f;
			ShakeY += 0.007f;
			camerashake.ShakeEndbled(ShakeX, ShakeY, 100);
		}
		else
		{
			if (NowTimeFloat >= 0.001f)
			{
				NowTimeFloat *= 0.97f;
			}
			if (NowSpeedVelocity >= 1f)
			{
				NowSpeedVelocity *= 0.97f;
			}
			if (NowParticleemission >= 1f)
			{
				NowParticleemission *= 0.97f;
			}
			if (NowParticleemission <= 1f)
			{
				NowParticleemission = 0f;
			}
			if (NowChromatic >= 1f)
			{
				NowChromatic *= 0.97f;
			}
			ShakeX *= 0.97f;
			ShakeY *= 0.97f;
		}
		if (NowTimeFloat >= MaxTimeFloat)
		{
			NowTimeFloat = MaxTimeFloat;
		}
		if (NowSpeedVelocity > 800f)
		{
			NowSpeedVelocity = 800f;
			LastParticle.SetActive(value: true);
			TimeEnd = true;
		}
		if (NowParticleemission >= 100f)
		{
			NowParticleemission = 100f;
		}
		if (NowChromatic >= 100f)
		{
			NowChromatic = 100f;
		}
		if (ShakeX >= 8f)
		{
			ShakeX = 8f;
		}
		if (ShakeY >= 4f)
		{
			ShakeY = 4f;
		}
		if (TimeEnd && !lastflag)
		{
			lastflag = true;
			MasterAudio.PlaySound("ClockTowerActive");
			StartCoroutine(Loopinstantiate());
		}
	}

	public IEnumerator Loopinstantiate()
	{
		yield return new WaitForSecondsRealtime(1.2f);
		MasterAudio.StopEverything();
		MasterAudio.PlaySound("ClockTowerBassDrop");
		MasterAudio.PlaySound("LongWhoosh");
		BlackHoleAni.Play("BlackHoleEnable");
		FieldSystem.instance.MainCamera.GetComponent<Animator>().Play("ClockTowerEnable");
		UIManager.FieldUIOff();
		yield return new WaitForSecondsRealtime(4f);
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ResultUI, AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsResult = false;
		GetComponent<CutSceneMain>().enabled = false;
		yield return new WaitUntil(() => PlayData.TSavedata.IsResult);
		GetComponent<CutSceneMain>().enabled = true;
		UIManager.inst.UIcameraAni.Rebind();
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		base.gameObject.SetActive(value: false);
		SaveManager.DeleteOneSave();
		PlayData.TSavedata = new TempSaveData();
		SaveManager.savemanager.TempSave = new TempSaveData();
		if (SaveManager.NowData.storydata.MainStoryProgress == 3 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			UIManager.DestroyAllUI();
			UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().EndingRestart_FirstKingDown();
			PlayData.GameEndInit();
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress >= 2)
		{
			UIManager.DestroyAllUI();
			UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().EndingRestart_Nomal();
			PlayData.GameEndInit();
		}
		else
		{
			Object.Instantiate(LoopObject);
		}
	}
}
