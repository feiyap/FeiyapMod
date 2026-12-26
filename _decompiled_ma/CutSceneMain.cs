using System.Collections;
using DarkTonic.MasterAudio;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;

public class CutSceneMain : MonoBehaviour
{
	public Transform CameraPos;

	public Dialogue MyDial;

	public Animator MainAni;

	public SkeletonAnimation[] CharSkeletons;

	[HideInInspector]
	public SkeletonAnimation Player;

	public Transform PlayerPos;

	private bool isActivate;

	public BubbleEmoji[] bubbleEmojis;

	public UnityEvent EndEvent;

	public UnityEvent[] EventTemp;

	private CutsceneAni[] CharAnis;

	private AnimationClip myClip;

	private AnimatorStateInfo mystate;

	private float fulltime;

	private bool[] eventfire;

	public bool Pause;

	public Transform LastPos;

	public PlayerStop Pstop;

	private void Awake()
	{
		if (GetComponent<PlayerStop>() == null)
		{
			Pstop = base.gameObject.AddComponent<PlayerStop>();
		}
		else
		{
			Pstop = GetComponent<PlayerStop>();
		}
		Pstop.enabled = false;
	}

	private void Start()
	{
		new AnimationClip();
	}

	private void OnEnable()
	{
		if (CameraPos != null)
		{
			FieldSystem.instance.CamStop = true;
		}
		Player = FieldSystem.instance.Playercontrol.Spinedata;
		UIManager.inst.LetterBoxOn = true;
		if (MyDial == null)
		{
			MyDial = Dialogue.Instance;
		}
		if (MainAni != null)
		{
			MainAni.enabled = true;
			mystate = MainAni.GetCurrentAnimatorStateInfo(0);
		}
		CharAnis = new CutsceneAni[CharSkeletons.Length];
		for (int i = 0; i < CharAnis.Length; i++)
		{
			CharAnis[i] = new CutsceneAni();
			CharAnis[i].skeletonani = CharSkeletons[i];
		}
		if (Pstop != null)
		{
			Pstop.enabled = true;
		}
	}

	private void Update()
	{
		if (CameraPos != null)
		{
			FieldSystem.instance.MainCamSmooth.Move(CameraPos.position);
			FieldSystem.instance.MainCamSmooth.Rotate(CameraPos.rotation);
		}
		if (PlayerPos != null)
		{
			FieldSystem.instance.Player.transform.position = PlayerPos.position;
			if (PlayerPos.transform.localScale.x == 1f)
			{
				FieldSystem.instance.Playercontrol.Right = true;
			}
			else
			{
				FieldSystem.instance.Playercontrol.Right = false;
			}
		}
	}

	public void PlayerPosNull()
	{
		PlayerPos = null;
	}

	private void FixedUpdate()
	{
	}

	public void PlayerAniChange(AnimationEvent MyEvent)
	{
		bool loop = false;
		if (MyEvent.floatParameter == 1f)
		{
			loop = true;
		}
		Player.loop = loop;
		Player.AnimationName = MyEvent.stringParameter;
	}

	public void PlayerAniChageafStand(AnimationEvent MyEvent)
	{
		Player.AnimationState.SetAnimation(0, MyEvent.stringParameter, loop: false);
		Player.AnimationState.AddAnimation(0, "standing", loop: true, 0f);
	}

	public void PlayertimescaleChange(float timescale)
	{
		Player.timeScale = timescale;
	}

	public void OnDisable()
	{
		UIManager.inst.LetterBoxOn = false;
		if (Pstop != null)
		{
			Pstop.enabled = false;
		}
	}

	public void EventOut(int num)
	{
		EventTemp[num].Invoke();
	}

	public void BubbleOn(int Num)
	{
		bubbleEmojis[Num].On();
	}

	public void BubbleOff(int Num)
	{
		bubbleEmojis[Num].Off();
	}

	public void AniChange(AnimationEvent MyEvent)
	{
		bool loop = false;
		if (MyEvent.floatParameter == 1f)
		{
			loop = true;
		}
		CharSkeletons[MyEvent.intParameter].loop = loop;
		if (MyEvent.objectReferenceParameter != null)
		{
			CharSkeletons[MyEvent.intParameter].AnimationName = (MyEvent.objectReferenceParameter as AnimationReferenceAsset).Animation.Name;
		}
		else
		{
			CharSkeletons[MyEvent.intParameter].AnimationName = MyEvent.stringParameter;
		}
	}

	public void AniChangeafStand(AnimationEvent MyEvent)
	{
		CharSkeletons[MyEvent.intParameter].AnimationState.SetAnimation(0, MyEvent.stringParameter, loop: false);
		CharSkeletons[MyEvent.intParameter].AnimationState.AddAnimation(0, "standing", loop: true, 0f);
	}

	public void OrthoSize(float SizeNum)
	{
		FieldSystem.instance.NowMap.OrthographicSize = SizeNum;
		FieldSystem.instance.MainCamera.orthographicSize = SizeNum;
	}

	public void PlayDialogue()
	{
		if (!isActivate)
		{
			MyDial.Activate();
			UIManager.inst.TextDialogue.FieldState = true;
			UIManager.inst.TextDialogue.NoSkip = true;
			isActivate = true;
		}
		else
		{
			UIManager.inst.TextDialogue.Play();
		}
		MainAni.speed = 0f;
	}

	public void Play()
	{
		MainAni.speed = 1f;
		MainAni.SetTrigger("Play");
		UIManager.inst.TextDialogue.Pause();
		if (Pstop != null)
		{
			Pstop.enabled = true;
		}
	}

	public void PauseDialogue()
	{
		UIManager.inst.TextDialogue.Pause();
	}

	public void SimplePause()
	{
		MainAni.speed = 0f;
	}

	public void SimplePlay()
	{
		MainAni.speed = 1f;
	}

	public void CutSceneEnd()
	{
		MainAni.enabled = false;
		UIManager.inst.LetterBoxOn = false;
		FieldSystem.instance.Player.transform.localScale = new Vector3(1f, 1f, 1f);
		EndEvent.Invoke();
		if (CameraPos != null)
		{
			FieldSystem.instance.CamStop = false;
		}
		if (Pstop != null)
		{
			Pstop.enabled = false;
		}
		if (LastPos != null)
		{
			FieldSystem.instance.Player.transform.position = LastPos.position;
		}
		Object.Destroy(base.gameObject);
		MasterAudio.FadeBusToVolume("StoryBGM", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
	}

	public void BGMEnd()
	{
		MasterAudio.FadeBusToVolume("StoryBGM", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
	}

	public void CutSceneEndFade()
	{
		FieldSystem.instance.StartCoroutine(_CutSceneEndFade());
	}

	public IEnumerator _CutSceneEndFade()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(2f));
		MainAni.enabled = false;
		UIManager.inst.LetterBoxOn = false;
		FieldSystem.instance.Player.transform.localScale = new Vector3(1f, 1f, 1f);
		EndEvent.Invoke();
		if (CameraPos != null)
		{
			FieldSystem.instance.CamStop = false;
		}
		if (LastPos != null)
		{
			FieldSystem.instance.Player.transform.position = LastPos.position;
		}
		Object.Destroy(base.gameObject);
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(2f));
	}

	public void CutSceneEndSort()
	{
		FieldSystem.instance.Player.transform.localScale = new Vector3(1f, 1f, 1f);
		MainAni.enabled = false;
		UIManager.inst.LetterBoxOn = false;
		EndEvent.Invoke();
		if (CameraPos != null)
		{
			FieldSystem.instance.CamStop = false;
		}
		base.enabled = false;
		if (LastPos != null)
		{
			FieldSystem.instance.Player.transform.position = LastPos.position;
		}
	}

	public void CutSceneEndAniplay()
	{
		FieldSystem.instance.Player.transform.localScale = new Vector3(1f, 1f, 1f);
		UIManager.inst.LetterBoxOn = false;
		EndEvent.Invoke();
		if (CameraPos != null)
		{
			FieldSystem.instance.CamStop = false;
		}
		base.enabled = false;
		if (LastPos != null)
		{
			FieldSystem.instance.Player.transform.position = LastPos.position;
		}
		Object.Destroy(this);
	}

	public void FadeBlack(float Speed)
	{
		FieldSystem.instance.StartCoroutine(MapFadeBlack(Speed));
	}

	public void FadeIn(float Speed)
	{
		FieldSystem.instance.StartCoroutine(_FadeIn(Speed));
	}

	public void QuickFadeIn()
	{
		UIManager.inst.ForceFadeIn();
	}

	public void QuickFadeOut()
	{
		UIManager.inst.ForceFadeOut();
	}

	public IEnumerator _FadeIn(float Speed)
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(Speed));
	}

	public IEnumerator MapFadeBlack(float Speed)
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(Speed));
	}
}
