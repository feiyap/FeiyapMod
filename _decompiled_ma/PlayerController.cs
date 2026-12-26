using System.Collections;
using DarkTonic.MasterAudio;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
	public Vector2 Movevec = Vector2.zero;

	public static bool ObjectSelected;

	public bool StopRun;

	public int SpeedPer = 125;

	public DLight Light;

	public SkeletonAnimation Spinedata;

	public BubbleEmoji Emoji;

	public bool Delay;

	public bool DonUpdate;

	public Collider2D Coll;

	public Transform TargetLighttr;

	public Animator CAni;

	public Animator TargetLight;

	public Sprite Interactsprite;

	public Sprite Key;

	public Rigidbody2D rigiedbody;

	public ObjectSort Sortsc;

	private int RunSpeed = 80;

	public bool RunToggle;

	public bool MouseMove;

	public Transform LucyCharMiantr;

	public int Per1i;

	public int Per2i;

	[HideInInspector]
	public GameObject collObject;

	public PlayerJump Jumpval;

	private bool inited;

	private bool PadInput;

	public Material NomalLucy;

	public Material GrayLucy;

	public int Speed
	{
		get
		{
			int num = 240;
			bool flag = false;
			foreach (Buff item in PlayData.TSavedata.LucyInfo.Buffs_Field)
			{
				if (item.BuffData.Key == "Scroll_Quick_Buff")
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				num += 60;
			}
			return num;
		}
	}

	public bool Right
	{
		set
		{
			if (value)
			{
				Spinedata.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				Spinedata.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
	}

	private void Start()
	{
		RoguelikePartSpine();
	}

	public void ToGray()
	{
		Spinedata.CustomMaterialOverride[NomalLucy] = GrayLucy;
	}

	public void Event(TrackEntry trackentry, Spine.Event e)
	{
		if (Jumpval.JumpSpeed <= 0f && LucyCharMiantr.localPosition.y <= 0.07f && e.Data.Name == "FootStep")
		{
			MasterAudio.PlaySound("Walk");
		}
	}

	public void ChangeSpine(SkeletonDataAsset data, string SkinName)
	{
		Spinedata.skeletonDataAsset = data;
		Spinedata.initialSkinName = SkinName;
		Spinedata.Initialize(overwrite: true);
		Spinedata.state.Event += Event;
	}

	public void AzarPartSpine(bool Rogue)
	{
		StartCoroutine(AzarPartSpineCo(Rogue));
	}

	public IEnumerator AzarPartSpineCo(bool Rogue)
	{
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		Spinedata.skeletonDataAsset = FieldSystem.instance.AzarSpineData;
		if (!Rogue)
		{
			Spinedata.initialSkinName = "skin2";
		}
		else
		{
			Spinedata.initialSkinName = "Normal";
		}
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		Spinedata.Initialize(overwrite: true);
		Spinedata.state.Event += Event;
	}

	public void RoguelikePartSpine()
	{
		if (!CharacterSkinData._lucySkinKeys.Contains(SaveManager.NowData.LucySkin))
		{
			SaveManager.NowData.LucySkin = "skin_1";
		}
		Spinedata.skeletonDataAsset = FieldSystem.instance.LucySpineData;
		if (string.IsNullOrEmpty(SaveManager.NowData.LucySkin) || SaveManager.NowData.LucySkin == "Skin_1")
		{
			Spinedata.initialSkinName = "skin_1";
		}
		else
		{
			Spinedata.initialSkinName = SaveManager.NowData.LucySkin;
		}
		Spinedata.Initialize(overwrite: true);
		Spinedata.state.Event += Event;
	}

	private void Update()
	{
		if (DonUpdate)
		{
			return;
		}
		int speed = Speed;
		Movevec = Vector2.zero;
		MouseMove = false;
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKey(KeyCode.LeftShift) && !StopRun)
			{
				RunToggle = true;
			}
		}
		else if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]) && !StopRun)
		{
			RunToggle = true;
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY) && !StopRun)
		{
			RunToggle = true;
		}
		if (SaveManager.NowData.GameOptions.FastMode && !StopRun)
		{
			RunToggle = true;
		}
		speed = (int)Misc.PerToNum(speed, SpeedPer);
		Spinedata.timeScale = Misc.PerToNum(1f, SpeedPer);
		if (Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject())
		{
			bool flag = false;
			if (ItemObject.itemBeingDragged == null)
			{
				flag = true;
			}
			if (ItemObject.itemBeingDragged != null && ItemObject.itemBeingDragged.DragItemData == null)
			{
				flag = true;
			}
			if (flag)
			{
				MouseMove = true;
				Vector2 vector = (Vector2)Input.mousePosition - (Vector2)FieldSystem.instance.MainCamera.WorldToScreenPoint(base.transform.position);
				float num = Vector2.Distance(Input.mousePosition, FieldSystem.instance.MainCamera.WorldToScreenPoint(base.transform.position));
				if (num >= Misc.PerToNum(25f, Misc.NumToPer(1920f, Screen.currentResolution.width)) && vector.magnitude > 1f)
				{
					if (num >= Misc.PerToNum(200f, Misc.NumToPer(1920f, Screen.currentResolution.width)))
					{
						RunToggle = true;
						if (RunToggle && !StopRun)
						{
							speed += RunSpeed;
							Spinedata.timeScale = 1.3f;
						}
						else
						{
							Spinedata.timeScale = 1f;
						}
					}
					Movevec = vector.normalized * speed;
				}
			}
		}
		if (!MouseMove)
		{
			if (RunToggle)
			{
				speed += RunSpeed;
				Spinedata.timeScale = 1.3f;
			}
			else
			{
				Spinedata.timeScale = 1f;
			}
			if (GamepadManager.PadOn && !GamepadManager.IsLayoutMode && !GamepadManager.IsCursorMode && GamepadManager.IsPad)
			{
				if (GamepadManager.XBOX_Y_ARROW == -1f)
				{
					Movevec.y += GamepadManager.XBOX_Y_ARROW * (float)speed;
				}
				if (GamepadManager.XBOX_Y_ARROW == 1f)
				{
					Movevec.y += GamepadManager.XBOX_Y_ARROW * (float)speed;
				}
				if (GamepadManager.XBOX_X_ARROW == 1f)
				{
					Movevec.x += GamepadManager.XBOX_X_ARROW * (float)speed;
				}
				if (GamepadManager.XBOX_X_ARROW == -1f)
				{
					Movevec.x += GamepadManager.XBOX_X_ARROW * (float)speed;
				}
				if (Movevec == Vector2.zero)
				{
					float x = ((Mathf.Abs(GamepadManager.XBOX_X_AXIS_LSTICK) > 0.4f) ? GamepadManager.XBOX_X_AXIS_LSTICK : 0f);
					float y = ((Mathf.Abs(GamepadManager.XBOX_Y_AXIS_LSTICK) > 0.4f) ? GamepadManager.XBOX_Y_AXIS_LSTICK : 0f);
					Movevec += new Vector2(x, y) * speed;
				}
			}
			if (!GamepadManager.IsPad)
			{
				if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
				{
					if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
					{
						Movevec += Vector2.down * speed;
					}
					if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
					{
						Movevec += Vector2.up * speed;
					}
					if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
					{
						Movevec += Vector2.right * speed;
					}
					if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
					{
						Movevec += Vector2.left * speed;
					}
				}
				else
				{
					if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
					{
						Movevec += Vector2.down * speed;
					}
					if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
					{
						Movevec += Vector2.up * speed;
					}
					if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
					{
						Movevec += Vector2.right * speed;
					}
					if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
					{
						Movevec += Vector2.left * speed;
					}
				}
			}
		}
		if (Movevec.x != 0f)
		{
			if (Movevec.x > 0f)
			{
				Right = true;
			}
			else if (Movevec.x < 0f)
			{
				Right = false;
			}
		}
		if (Movevec == Vector2.zero || StopRun)
		{
			RunToggle = false;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.M))
			{
				FieldSystem.instance.MiniMap.MapMode = !FieldSystem.instance.MiniMap.MapMode;
			}
			if (BattleSystem.instance == null && Input.GetKeyDown(KeyCode.Tab))
			{
				if (PlayData.GameStarted)
				{
					UIManager.CharstatOpen();
				}
				else if (PlayData.NowStoryPart == NowSkipStoryPart.NONE)
				{
					UIManager.CollectionsUIOpen();
				}
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[7]))
			{
				FieldSystem.instance.MiniMap.MapMode = !FieldSystem.instance.MiniMap.MapMode;
			}
			if (BattleSystem.instance == null && Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]))
			{
				if (PlayData.GameStarted)
				{
					UIManager.CharstatOpen();
				}
				else if (PlayData.NowStoryPart == NowSkipStoryPart.NONE)
				{
					UIManager.CollectionsUIOpen();
				}
			}
		}
		if (GamepadManager.PadOn && !GamepadManager.IsLayoutMode)
		{
			if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
			{
				FieldSystem.instance.MiniMap.MapMode = !FieldSystem.instance.MiniMap.MapMode;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
			{
				if (PlayData.GameStarted)
				{
					UIManager.CharstatOpen();
				}
				else if (PlayData.NowStoryPart == NowSkipStoryPart.NONE)
				{
					UIManager.CollectionsUIOpen();
				}
			}
		}
		if (!Delay)
		{
			if (Movevec.x != 0f || Movevec.y != 0f)
			{
				Spinedata.AnimationName = "walking";
				Spinedata.loop = true;
			}
			else
			{
				Spinedata.AnimationName = "standing";
			}
		}
		if (ObjectSelected && Coll != null && Coll.gameObject.tag == "EventObject")
		{
			if (Coll.gameObject.GetComponent<TouchEvent>() != null)
			{
				Coll.gameObject.GetComponent<TouchEvent>().TargetEvent.Invoke();
				Object.Destroy(Coll.gameObject);
			}
			else if (Coll.gameObject.GetComponent<EventObject>() != null && !Coll.gameObject.GetComponent<EventObject>().BUseless && !Coll.gameObject.GetComponent<EventObject>().Stop)
			{
				if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
				{
					if (Input.GetMouseButtonDown(1))
					{
						if (!EventSystem.current.IsPointerOverGameObject())
						{
							if (Coll.gameObject.GetComponent<EventObject>().Monster)
							{
								Coll.gameObject.GetComponent<EventObject>().MonsterEvent.Activate();
							}
							else if (Coll.gameObject.GetComponent<EventObject>().Lock)
							{
								Coll.gameObject.GetComponent<EventObject>().unlockEvent.Unlock();
							}
							else
							{
								Coll.gameObject.GetComponent<EventObject>().EventTrigger();
							}
						}
					}
					else if (Input.GetKeyDown(KeyCode.E) || Coll.gameObject.GetComponent<EventObject>().Collision)
					{
						if (Coll.gameObject.GetComponent<EventObject>().Monster)
						{
							Coll.gameObject.GetComponent<EventObject>().MonsterEvent.Activate();
						}
						else if (Coll.gameObject.GetComponent<EventObject>().Lock)
						{
							Coll.gameObject.GetComponent<EventObject>().unlockEvent.Unlock();
						}
						else
						{
							Coll.gameObject.GetComponent<EventObject>().EventTrigger();
						}
					}
				}
				else if (Input.GetMouseButtonDown(1))
				{
					if (!EventSystem.current.IsPointerOverGameObject())
					{
						if (Coll.gameObject.GetComponent<EventObject>().Monster)
						{
							Coll.gameObject.GetComponent<EventObject>().MonsterEvent.Activate();
						}
						else if (Coll.gameObject.GetComponent<EventObject>().Lock)
						{
							Coll.gameObject.GetComponent<EventObject>().unlockEvent.Unlock();
						}
						else
						{
							Coll.gameObject.GetComponent<EventObject>().EventTrigger();
						}
					}
				}
				else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]) || Coll.gameObject.GetComponent<EventObject>().Collision)
				{
					if (Coll.gameObject.GetComponent<EventObject>().Monster)
					{
						Coll.gameObject.GetComponent<EventObject>().MonsterEvent.Activate();
					}
					else if (Coll.gameObject.GetComponent<EventObject>().Lock)
					{
						Coll.gameObject.GetComponent<EventObject>().unlockEvent.Unlock();
					}
					else
					{
						Coll.gameObject.GetComponent<EventObject>().EventTrigger();
					}
				}
				if (!GamepadManager.IsLayoutMode && GamepadManager.PadOn && Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
				{
					if (Coll.gameObject.GetComponent<EventObject>().Monster)
					{
						Coll.gameObject.GetComponent<EventObject>().MonsterEvent.Activate();
					}
					else if (Coll.gameObject.GetComponent<EventObject>().Lock)
					{
						Coll.gameObject.GetComponent<EventObject>().unlockEvent.Unlock();
					}
					else
					{
						Coll.gameObject.GetComponent<EventObject>().EventTrigger();
					}
				}
			}
		}
		if (Movevec != Vector2.zero)
		{
			StageSystem.instance.LightStop();
		}
	}

	public void LateUpdate()
	{
	}

	public void JumpEnd()
	{
		CAni.SetBool("Jump", value: false);
	}

	public void Stop()
	{
		if (Spinedata.AnimationName == "walking")
		{
			Spinedata.AnimationName = "standing";
		}
		Movevec = Vector2.zero;
		ObjectSelected = false;
		Emoji.Off();
		Spinedata.timeScale = 1f;
		CAni.SetBool("Jump", value: false);
	}

	private void FixedUpdate()
	{
		if (!MouseMove)
		{
			if (Movevec.x != 0f && Movevec.y != 0f)
			{
				Movevec.y *= 0.5f;
			}
			else if (Movevec.y != 0f)
			{
				Movevec.y *= 0.85f;
			}
		}
		rigiedbody.AddForce(Movevec);
	}

	public void FastRun()
	{
		PlayData.FieldBuffAdd("Scroll_Quick_Buff");
	}

	public void Fly()
	{
		GetComponent<Collider2D>().isTrigger = !GetComponent<Collider2D>().isTrigger;
	}

	public void InteractExit()
	{
		if (Coll != null)
		{
			Emoji.Off();
		}
		ObjectSelected = false;
		Coll = null;
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.tag == "EventObject")
		{
			InteractExit();
		}
	}

	private void OnTriggerStay2D(Collider2D coll)
	{
		if (!base.enabled || !(coll.gameObject.tag == "EventObject"))
		{
			return;
		}
		Coll = coll;
		collObject = coll.gameObject;
		if (Coll.gameObject.GetComponent<TouchEvent>() != null)
		{
			Coll.gameObject.GetComponent<TouchEvent>().TargetEvent.Invoke();
		}
		else
		{
			if (!(coll.gameObject.GetComponent<EventObject>() != null) || coll.gameObject.GetComponent<EventObject>().BUseless || ObjectSelected)
			{
				return;
			}
			coll.gameObject.GetComponent<EventObject>().OnPlayer();
			ObjectSelected = true;
			if (!coll.gameObject.GetComponent<EventObject>().Collision)
			{
				if (coll.gameObject.GetComponent<EventObject>().Key || coll.gameObject.GetComponent<EventObject>().Lock)
				{
					Emoji.On(Key);
				}
				else
				{
					Emoji.On(Interactsprite);
				}
			}
		}
	}
}
