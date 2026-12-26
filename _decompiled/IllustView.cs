using System;
using DG.Tweening;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IllustView : UI, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	public RectTransform FaceAlign;

	public Action DeleteFunc;

	private bool LayoutFlag;

	private bool IsHUDHide;

	private float wheel;

	private Vector2 MoveVec;

	public float Speed = 5f;

	public float ZoomSpeed = 0.025f;

	public float MouseSpeed = 0.1f;

	private Vector2 OriginPos;

	private Vector3 FirstPos;

	private Vector3 LastPos;

	private Vector3 LastMove;

	private Vector3 MousePos;

	private float MinSize = 0.5f;

	private float MaxSize = 3.2f;

	public CanvasGroup KeyAlpha;

	public Image LucyImage;

	public Sprite LucySkin;

	private Vector3 Offset;

	public void Init(GDECharacterData data)
	{
		LayoutFlag = GamepadManager.IsLayoutMode;
		ChildClear.Clear(FaceAlign);
		string text = "";
		text = (UIManager.FindUIType(typeof(Collections)) ? data.BattleChar_Path : ((!CharacterSkinData.SkinCheck(data.Key)) ? data.BattleChar_Path : CharacterSkinData.GetBattleChar(data)));
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
	}

	public void Init(string facePath)
	{
		LayoutFlag = GamepadManager.IsLayoutMode;
		ChildClear.Clear(FaceAlign);
		AddressableLoadManager.Instantiate(facePath, AddressableLoadManager.ManageType.Stage, FaceAlign);
	}

	public void Init()
	{
		LayoutFlag = GamepadManager.IsLayoutMode;
		ChildClear.Clear(FaceAlign);
		if (SaveManager.NowData.LucySkin == "skin_3")
		{
			LucyImage.sprite = LucySkin;
		}
		LucyImage.SetNativeSize();
		LucyImage.transform.SetParent(FaceAlign);
		LucyImage.gameObject.SetActive(value: true);
	}

	public override void Start()
	{
		base.Start();
		OriginPos = FaceAlign.anchoredPosition;
		ToolTipWindow.ToolTipDestroy();
		GetComponent<CanvasGroup>().DOFade(1f, 0.5f);
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Space)))
		{
			HideHUD();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			ResetPos();
		}
		if (Input.GetKey(UIManager.GetKeyValue(KeyCode.W)))
		{
			Move(Vector2.down);
		}
		if (Input.GetKey(UIManager.GetKeyValue(KeyCode.S)))
		{
			Move(Vector2.up);
		}
		if (Input.GetKey(UIManager.GetKeyValue(KeyCode.A)))
		{
			Move(Vector2.right);
		}
		if (Input.GetKey(UIManager.GetKeyValue(KeyCode.D)))
		{
			Move(Vector2.left);
		}
		if (Input.GetKey(GamepadManager.XBOX_LB_KEY))
		{
			ZoomOut();
		}
		else if (Input.GetKey(GamepadManager.XBOX_RB_KEY))
		{
			ZoomIn();
		}
		if (GamepadManager.XBOX_Y_ARROW == 1f)
		{
			Move(Vector2.down);
		}
		if (GamepadManager.XBOX_Y_ARROW == -1f)
		{
			Move(Vector2.up);
		}
		if (GamepadManager.XBOX_X_ARROW == -1f)
		{
			Move(Vector2.right);
		}
		if (GamepadManager.XBOX_X_ARROW == 1f)
		{
			Move(Vector2.left);
		}
		float num = ((Mathf.Abs(GamepadManager.XBOX_X_AXIS_LSTICK) > 0.4f) ? GamepadManager.XBOX_X_AXIS_LSTICK : 0f);
		float num2 = ((Mathf.Abs(GamepadManager.XBOX_Y_AXIS_LSTICK) > 0.4f) ? GamepadManager.XBOX_Y_AXIS_LSTICK : 0f);
		if (num != 0f || num2 != 0f)
		{
			Move(new Vector2(0f - num, 0f - num2));
		}
		if (MoveVec != Vector2.zero)
		{
			FaceAlign.anchoredPosition += MoveVec;
			MoveVec = Vector2.zero;
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			HideHUD();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			ResetPos();
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(UIManager.GetKeyValue(GamepadManager.XBOX_B_KEY)))
		{
			Delete();
		}
	}

	private void Update()
	{
		GamepadManager.IsLayoutMode = false;
		GamepadManager.LayoutStop = true;
		wheel = Input.GetAxis("Mouse ScrollWheel");
		if (wheel < 0f)
		{
			ZoomSpeed *= 4f;
			ZoomOut();
		}
		else if (wheel > 0f)
		{
			ZoomSpeed *= 4f;
			ZoomIn();
		}
	}

	private void Move(Vector2 dir, float s = 0f)
	{
		s = Mathf.Max(Speed, s);
		MoveVec += dir * s * Time.deltaTime;
	}

	private void ZoomIn()
	{
		Vector3 localScale = FaceAlign.localScale + Vector3.one * ZoomSpeed;
		if (localScale.x >= MaxSize)
		{
			localScale = new Vector3(MaxSize, MaxSize, MaxSize);
		}
		FaceAlign.localScale = localScale;
		ZoomSpeed = 0.025f;
	}

	private void ZoomOut()
	{
		Vector3 localScale = FaceAlign.localScale - Vector3.one * ZoomSpeed;
		if (localScale.x <= MinSize)
		{
			localScale = new Vector3(MinSize, MinSize, MinSize);
		}
		FaceAlign.localScale = localScale;
		ZoomSpeed = 0.025f;
	}

	public void HideHUD()
	{
		IsHUDHide = !IsHUDHide;
		if (IsHUDHide)
		{
			KeyAlpha.DOFade(0f, 0.25f);
		}
		else
		{
			KeyAlpha.DOFade(1f, 0.25f);
		}
	}

	public void ResetPos()
	{
		FaceAlign.localScale = Vector3.one;
		FaceAlign.localPosition = OriginPos;
	}

	public override void Delete()
	{
		DeleteFunc?.Invoke();
		GamepadManager.IsLayoutMode = LayoutFlag;
		GamepadManager.LayoutStop = false;
		SelfDestroy();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Offset = FaceAlign.position - UIManager.inst.UIcamera.ScreenToWorldPoint(Input.mousePosition);
	}

	public void OnDrag(PointerEventData eventData)
	{
		Vector3 position = UIManager.inst.UIcamera.ScreenToWorldPoint(Input.mousePosition) + Offset;
		FaceAlign.position = position;
	}
}
