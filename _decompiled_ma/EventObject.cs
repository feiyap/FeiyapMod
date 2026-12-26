using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EventObject : MonoBehaviour
{
	public GameObject MainObject;

	private static Color DefultColor = new Color(0f, 0f, 0f);

	private static Color HighlightColor = new Color(0.2f, 0.2f, 0.2f);

	private Material MyMat;

	public GDEFieldObjectData ObjectData;

	public MapTile Tile;

	public bool _Useless;

	public bool UselessLight;

	public bool IsPlayerStop;

	public bool In;

	public bool Collision;

	public UnityEvent TargetEvent;

	public UnityEvent TargetInit;

	public UnityEvent TargetOnesEnable;

	private bool OnesEnable;

	public UnityEvent TargetEvent_FastMode;

	public bool FastModeObject;

	public bool Monster;

	public bool Lock;

	public MonsterGuardEvent MonsterEvent;

	public UnlockEvent unlockEvent;

	public Sprite SpriteEvent;

	public Sprite SpriteBlur;

	private PlayerStop InstPlayerstop;

	public bool Stop;

	public bool Key;

	public ChainObject MainChain;

	public List<SpriteRenderer> DontModifymaterial = new List<SpriteRenderer>();

	private List<Vector3> SpriteColors = new List<Vector3>();

	public BaseEventObject MainBaseEventObject;

	public bool BUseless
	{
		get
		{
			return _Useless;
		}
		set
		{
			if (!value)
			{
				return;
			}
			_Useless = value;
			OutPlayer();
			if (!UselessLight)
			{
				if (MainObject == null)
				{
					return;
				}
				SpriteRenderer[] componentsInChildren = MainObject.GetComponentsInChildren<SpriteRenderer>();
				if (componentsInChildren != null)
				{
					SpriteRenderer[] array = componentsInChildren;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].GetComponent<SpriteRenderer>().color = Color.gray;
					}
				}
			}
			FieldSystem.instance.Playercontrol.InteractExit();
			if (StageSystem.instance != null && StageSystem.instance.enabled)
			{
				if (Tile != null)
				{
					Tile.Info.Type.Eventend = _Useless;
				}
				if (StageSystem.instance.Map != null && !PlayData.TSavedata.IsLoaded)
				{
					StageSystem.instance.SightView(StageSystem.instance.PlayerPos);
					FieldSystem.instance.MiniMap.MapImages[(int)StageSystem.instance.PlayerPos.x, (int)StageSystem.instance.PlayerPos.y].SightUpdate(Way: false);
				}
			}
		}
	}

	public void Start()
	{
		MyMat = new Material(Resources.Load<Shader>("Materials/TextShader"));
		if (MainObject == null)
		{
			MainObject = base.gameObject;
		}
		if (MainObject != null)
		{
			SpriteRenderer[] componentsInChildren = MainObject.GetComponentsInChildren<SpriteRenderer>();
			foreach (SpriteRenderer i2 in componentsInChildren)
			{
				if (DontModifymaterial.Find((SpriteRenderer a) => a == i2) == null && !i2.transform.CompareTag("ObjectLight"))
				{
					if (i2.GetComponent<_2dxFX_ColorRGB>() == null)
					{
						i2.material = MyMat;
						continue;
					}
					_2dxFX_ColorRGB component = i2.GetComponent<_2dxFX_ColorRGB>();
					SpriteColors.Add(new Vector3(component._ColorR, component._ColorG, component._ColorB));
				}
			}
		}
		if (base.gameObject.GetComponent<PlayerStop>() == null)
		{
			InstPlayerstop = base.gameObject.AddComponent<PlayerStop>();
		}
		else
		{
			InstPlayerstop = base.gameObject.GetComponent<PlayerStop>();
		}
		InstPlayerstop.enabled = false;
	}

	private void Update()
	{
	}

	public void ChainUse()
	{
		Debug.Log("체인");
		if (MainChain != null)
		{
			MainChain.UseObject(this);
			MasterAudio.PlaySound("Chain");
		}
	}

	private void OnEnable()
	{
		if (!OnesEnable)
		{
			OnesEnable = true;
			TargetOnesEnable.Invoke();
		}
		Stop = false;
	}

	public void Init(GDEFieldObjectData Data, MapTile tile)
	{
		ObjectData = Data;
		Tile = tile;
		TargetInit.Invoke();
	}

	public void MonsterInit()
	{
		Monster = true;
		MonsterEvent = AddressableLoadManager.Instantiate(new GDEFieldObjectData(GDEItemKeys.FieldObject_MonsterGuard).Object_Path, AddressableLoadManager.ManageType.Stage, base.transform).GetComponent<MonsterGuardEvent>();
		MonsterEvent.transform.localPosition = Vector3.zero;
		MonsterEvent.MyEventObject = this;
	}

	private void OnTriggerStay2D(Collider2D coll)
	{
	}

	private void OnTriggerExit2D(Collider2D coll)
	{
		if (coll.gameObject.tag == "Player")
		{
			OutPlayer();
		}
	}

	public void EventStop()
	{
		Stop = true;
		StartCoroutine(_EventStop());
	}

	private IEnumerator _EventStop()
	{
		yield return new WaitForSeconds(0.8f);
		Stop = false;
		yield return null;
	}

	public void EventTrigger()
	{
		EventStop();
		OutPlayer();
		if (IsPlayerStop)
		{
			InstPlayerstop.enabled = true;
		}
		if (SaveManager.NowData.GameOptions.FastMode && FastModeObject)
		{
			if (SpriteEvent != null)
			{
				FieldSystem.instance.EventBackground.gameObject.SetActive(value: true);
				FieldSystem.instance.EventBackground.sprite = SpriteEvent;
			}
			TargetEvent_FastMode.Invoke();
		}
		else
		{
			FieldSystem.DelayInput(EventCo());
		}
	}

	private IEnumerator EventCo()
	{
		if (IsPlayerStop || In || (bool)SpriteEvent)
		{
			if (In)
			{
				FieldSystem.instance.CamChange(Mode: true);
				FieldSystem.instance.CameraPos += new Vector3(0f, -2f, -1.5f);
				MasterAudio.PlaySound("MapMove");
				yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(1.5f));
			}
			if (SpriteEvent != null)
			{
				FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
				FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
				FieldSystem.instance.EventBackground.gameObject.SetActive(value: true);
				FieldSystem.instance.EventBackground.sprite = SpriteEvent;
			}
			TargetEvent.Invoke();
			yield return new WaitForSecondsRealtime(0.1f);
			if (In)
			{
				yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(2f));
			}
		}
		else
		{
			TargetEvent.Invoke();
		}
		yield return null;
	}

	public void OnPlayer()
	{
		if (!(MainObject != null) || Collision)
		{
			return;
		}
		SpriteRenderer[] componentsInChildren = MainObject.GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			if (spriteRenderer.GetComponent<_2dxFX_ColorRGB>() != null)
			{
				_2dxFX_ColorRGB component = spriteRenderer.GetComponent<_2dxFX_ColorRGB>();
				component._ColorR += 0.2f;
				component._ColorG += 0.2f;
				component._ColorB += 0.2f;
			}
			else
			{
				spriteRenderer.material.SetColor("_tintColor", HighlightColor);
			}
		}
	}

	public void OutPlayer()
	{
		if (InstPlayerstop != null)
		{
			InstPlayerstop.enabled = false;
		}
		if (!(MainObject != null) || Collision)
		{
			return;
		}
		int num = 0;
		SpriteRenderer[] componentsInChildren = MainObject.GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			if (spriteRenderer.GetComponent<_2dxFX_ColorRGB>() != null)
			{
				_2dxFX_ColorRGB component = spriteRenderer.GetComponent<_2dxFX_ColorRGB>();
				if (SpriteColors.Count == 0)
				{
					component._ColorR = 0f;
					component._ColorG = 0f;
					component._ColorB = 0f;
					continue;
				}
				if (SpriteColors.Count >= num)
				{
					component._ColorR = SpriteColors[num].x;
				}
				component._ColorG = SpriteColors[num].y;
				component._ColorB = SpriteColors[num].z;
			}
			else
			{
				spriteRenderer.material.SetColor("_tintColor", DefultColor);
			}
		}
	}

	public void Useless()
	{
		BUseless = true;
	}

	public void ReturnMap(UI DeleteUI = null)
	{
		if (DeleteUI != null)
		{
			Button[] components = DeleteUI.GetComponents<Button>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = false;
			}
			components = DeleteUI.GetComponentsInChildren<Button>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = false;
			}
			DeleteUI.enabled = false;
		}
		FieldSystem.DelayInput(_ReturnMap(DeleteUI));
	}

	private IEnumerator _ReturnMap(UI DeleteUI = null)
	{
		if ((bool)SpriteEvent || In)
		{
			yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(2.5f));
			FieldSystem.instance.EventBackground.gameObject.SetActive(value: false);
			FieldSystem.instance.CamChange(Mode: false);
			if (DeleteUI != null)
			{
				DeleteUI.DeleteOnly();
			}
			FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: true);
			FieldSystem.instance.LucyM.gameObject.SetActive(value: true);
			yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(2.5f));
			if (InstPlayerstop != null)
			{
				InstPlayerstop.enabled = false;
			}
		}
		yield return null;
	}
}
