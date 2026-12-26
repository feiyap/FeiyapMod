using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using TileTypes;
using UnityEngine;
using UnityEngine.UI;

public class Map_Teleport : MonoBehaviour
{
	public GameObject _HexTilePrefab;

	public GameObject _PlayerTilePrefab;

	public GameObject _PlayerTile;

	public GameObject Align;

	public GameObject _MiniMap;

	public GameObject _GuideObject;

	public MiniMap _HexViewer;

	public MiniHex[,] MapImages;

	public Vector2 Add = new Vector2(9.5f, 18f);

	public List<ContentSizeFitter> InputKeySizeFitters;

	public Image StageIcon;

	public TextMeshProUGUI StageName;

	public List<Sprite> StageIcons;

	public ScrollRect Sc;

	public int MaxX;

	public int MaxY;

	public bool _IsInit;

	private HexMap MapTemp;

	private bool KeyMove;

	public GameObject KeyCursor;

	public ContentSizeFitter KeyAlign;

	public float _Speed = 2f;

	public void Init(HexMap hexmap)
	{
		ChildClear.Clear(Align.transform);
		MapTemp = hexmap;
		MapImages = new MiniHex[(int)hexmap.Size.x, (int)hexmap.Size.y];
		MaxX = (int)hexmap.Size.x;
		MaxY = (int)hexmap.Size.y;
		for (int i = 0; (float)i < hexmap.Size.x; i++)
		{
			for (int j = 0; (float)j < hexmap.Size.y; j++)
			{
				if (!(hexmap.MapObject[i, j].Info.Type is Border) && !(hexmap.MapObject[i, j].Info.Type is Block))
				{
					GameObject gameObject = Object.Instantiate(_HexTilePrefab, Vector2.zero, Quaternion.identity, Align.transform);
					gameObject.transform.localPosition = WorldToMinimap(hexmap.MapObject[i, j].TileObject.transform.position);
					MapImages[i, j] = gameObject.GetComponent<MiniHex>();
					gameObject.GetComponent<MiniHex>().MyTile = hexmap.MapObject[i, j];
					gameObject.GetComponent<MiniHex>().Pos = new Vector2(i, j);
					gameObject.GetComponent<MiniHex>().Master = _HexViewer;
					gameObject.SetActive(value: false);
					gameObject.GetComponent<MiniHex>().transform.localRotation = Quaternion.identity;
					gameObject.GetComponent<MiniHex>().On = hexmap.MapObject[i, j].Info.MiniMap_On;
					gameObject.GetComponent<MiniHex>().FalseView = hexmap.MapObject[i, j].Info.MiniMap_FalseView;
				}
			}
		}
		GameObject gameObject2 = Object.Instantiate(_PlayerTilePrefab, Vector2.zero, Quaternion.identity, Align.transform);
		gameObject2.transform.localPosition = WorldToMinimap(StageSystem.instance.Player.transform.position);
		gameObject2.transform.localRotation = Quaternion.identity;
		_PlayerTile = gameObject2;
		switch (PlayData.TSavedata.StageNum)
		{
		case 0:
			StageIcon.sprite = StageIcons[0];
			StageName.text = ScriptLocalization.UI_Field_StageName._1 + " 1";
			break;
		case 1:
			StageIcon.sprite = StageIcons[0];
			StageName.text = ScriptLocalization.UI_Field_StageName._1 + " 2";
			break;
		case 2:
			StageIcon.sprite = StageIcons[1];
			StageName.text = ScriptLocalization.UI_Field_StageName._2 + " 1";
			break;
		case 3:
			StageIcon.sprite = StageIcons[1];
			StageName.text = ScriptLocalization.UI_Field_StageName._2 + " 2";
			break;
		case 4:
			StageIcon.sprite = StageIcons[2];
			StageName.text = ScriptLocalization.UI_Field_StageName._3;
			break;
		case 5:
			StageIcon.sprite = StageIcons[3];
			StageName.text = ScriptLocalization.UI_Collections_MonsterInfo.Stage4;
			break;
		}
		if (StageSystem.instance.StageData.Key == "Stage_Crimson")
		{
			StageIcon.sprite = StageIcons[4];
			StageName.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson;
		}
		_IsInit = true;
		base.gameObject.SetActive(value: false);
	}

	public Vector2 WorldToMinimap(Vector2 WorldPos)
	{
		return new Vector2(WorldPos.x * Add.x, WorldPos.y * Add.y);
	}

	public void MoveCenter()
	{
		Align.transform.localPosition = -_PlayerTile.transform.localPosition;
		KeyCursor.transform.position = _PlayerTile.transform.position;
	}

	private void SetInputSizeFitter(bool b)
	{
		UIManager.inst.StartCoroutine(Co_SetInputSizeFitter(b));
	}

	private IEnumerator Co_SetInputSizeFitter(bool b)
	{
		foreach (ContentSizeFitter i in InputKeySizeFitters)
		{
			i.enabled = !b;
			yield return new WaitForSeconds(0.01f);
			i.enabled = b;
			yield return new WaitForSeconds(0.01f);
			i.enabled = !b;
			yield return new WaitForSeconds(0.01f);
			i.enabled = b;
		}
	}

	private void OnEnable()
	{
		if (_IsInit)
		{
			SetInputSizeFitter(b: true);
			MapUpdate();
			_MiniMap.GetComponent<CanvasGroup>().alpha = 0f;
			FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
			FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
			UIManager.inst.PartyInven.gameObject.SetActive(value: false);
			_GuideObject.SetActive(value: false);
		}
	}

	private void MapUpdate()
	{
		Sc.enabled = true;
		_PlayerTile.transform.localPosition = WorldToMinimap(StageSystem.instance.Player.transform.position);
		MoveCenter();
		for (int i = 0; i < MaxX; i++)
		{
			for (int j = 0; j < MaxY; j++)
			{
				if (!(MapImages[i, j] != null) || !(_HexViewer.MapImages[i, j] != null))
				{
					continue;
				}
				MapImages[i, j].SightUpdate(MapImages[i, j].On);
				MapImages[i, j].OnPointerExit();
				MapImages[i, j].gameObject.SetActive(_HexViewer.MapImages[i, j].gameObject.activeSelf);
				if (MapImages[i, j].On && !MapImages[i, j].FalseView)
				{
					if (SaveManager.NowData.GameOptions.FastMode)
					{
						if (MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.NULL && MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.LIGHT)
						{
							MapImages[i, j].GetComponent<Image>().raycastTarget = true;
							MapImages[i, j].TeleportImage.SetActive(value: true);
							MapImages[i, j].GetComponent<Collider2D>().enabled = true;
							MapImages[i, j].TeleportAni.enabled = true;
							MapImages[i, j].TeleportAni.Rebind();
						}
					}
					else if (MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.NULL && MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.LIGHT && MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.BATTLE && MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.BOSS)
					{
						MapImages[i, j].GetComponent<Image>().raycastTarget = true;
						MapImages[i, j].TeleportImage.SetActive(value: true);
						MapImages[i, j].GetComponent<Collider2D>().enabled = true;
						MapImages[i, j].TeleportAni.enabled = true;
						MapImages[i, j].TeleportAni.Rebind();
					}
				}
				if (!MapImages[i, j].On)
				{
					MapImages[i, j].MyImage.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
					if (MapImages[i, j].FalseView)
					{
						MapImages[i, j].gameObject.SetActive(value: true);
					}
				}
				if (MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.NULL && MapImages[i, j].MyTile.Info.Type.SpriteType != TILESPRITE.LIGHT)
				{
					MapImages[i, j].transform.SetAsLastSibling();
				}
			}
		}
		_PlayerTile.transform.SetAsLastSibling();
	}

	private void OnDisable()
	{
		string key = StageSystem.instance.StageData.Key;
		if (key != GDEItemKeys.Stage_StageDemo_Tutorial && key != GDEItemKeys.Stage_StageDemo_1 && key != GDEItemKeys.Stage_StageDemo_2 && key != GDEItemKeys.Stage_StageDemo_3 && key != GDEItemKeys.Stage_Stage_Intro_0 && key != GDEItemKeys.Stage_Stage_Intro_1 && key != GDEItemKeys.Stage_Stage_LucyStory1 && key != GDEItemKeys.Stage_Stage_LucyStory1_2)
		{
			SetInputSizeFitter(b: false);
			Sc.enabled = false;
			_MiniMap.GetComponent<CanvasGroup>().alpha = 1f;
			UIManager.inst.PartyInven.gameObject.SetActive(value: true);
			FieldSystem.instance.FieldAllyAlign.SetActive(value: true);
			FieldSystem.instance.LucyM.gameObject.SetActive(value: true);
			_GuideObject.SetActive(value: true);
		}
		GamepadManager.LayoutStop = false;
		GamepadManager.CursorStop = false;
	}

	private IEnumerator Co_Delay()
	{
		PartyInventory.Ins.ActiveInven.gameObject.SetActive(value: false);
		yield return new WaitForSeconds(0.1f);
		PartyInventory.Ins.ActiveInven.gameObject.SetActive(value: true);
	}

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.RightArrow))
			{
				KeyMove = true;
				if (!KeyCursor.activeSelf)
				{
					KeyCursor.SetActive(KeyMove);
				}
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
		{
			KeyMove = true;
			if (!KeyCursor.activeSelf)
			{
				KeyCursor.SetActive(KeyMove);
			}
		}
		if (GamepadManager.XBOX_X_AXIS_LSTICK == 1f || GamepadManager.XBOX_X_AXIS_LSTICK == -1f || GamepadManager.XBOX_Y_AXIS_LSTICK == 1f || GamepadManager.XBOX_Y_AXIS_LSTICK == -1f || GamepadManager.XBOX_X_AXIS_RSTICK == 1f || GamepadManager.XBOX_X_AXIS_RSTICK == -1f || GamepadManager.XBOX_Y_AXIS_RSTICK == -1f || GamepadManager.XBOX_Y_AXIS_RSTICK == 1f || GamepadManager.XBOX_X_ARROW == 1f || GamepadManager.XBOX_X_ARROW == -1f || GamepadManager.XBOX_Y_ARROW == 1f || GamepadManager.XBOX_Y_ARROW == -1f)
		{
			KeyMove = true;
			if (!KeyCursor.activeSelf)
			{
				KeyCursor.SetActive(KeyMove);
			}
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
			GamepadManager.CursorStop = true;
		}
		if (Input.GetMouseButton(0))
		{
			KeyMove = false;
			if (KeyCursor.activeSelf)
			{
				KeyCursor.SetActive(KeyMove);
			}
		}
		if (KeyMove)
		{
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
				{
					Align.transform.Translate(Vector3.down * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
				{
					Align.transform.Translate(Vector3.up * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
				{
					Align.transform.Translate(Vector3.right * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
				{
					Align.transform.Translate(Vector3.left * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKeyDown(KeyCode.Space))
				{
					MoveCenter();
				}
			}
			else
			{
				if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
				{
					Align.transform.Translate(Vector3.up * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
				{
					Align.transform.Translate(Vector3.down * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
				{
					Align.transform.Translate(Vector3.left * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
				{
					Align.transform.Translate(Vector3.right * _Speed * Time.deltaTime, Space.Self);
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]))
				{
					MoveCenter();
				}
			}
			bool num = GamepadManager.XBOX_Y_AXIS_LSTICK < -0.5f || GamepadManager.XBOX_Y_AXIS_LSTICK > 0.5f || GamepadManager.XBOX_X_AXIS_LSTICK > 0.5f || GamepadManager.XBOX_X_AXIS_LSTICK < -0.5f;
			if (GamepadManager.XBOX_Y_ARROW < -0.5f)
			{
				Align.transform.Translate(Vector3.up * _Speed * Time.deltaTime, Space.Self);
			}
			if (GamepadManager.XBOX_Y_ARROW > 0.5f)
			{
				Align.transform.Translate(Vector3.down * _Speed * Time.deltaTime, Space.Self);
			}
			if (GamepadManager.XBOX_X_ARROW > 0.5f)
			{
				Align.transform.Translate(Vector3.left * _Speed * Time.deltaTime, Space.Self);
			}
			if (GamepadManager.XBOX_X_ARROW < -0.5f)
			{
				Align.transform.Translate(Vector3.right * _Speed * Time.deltaTime, Space.Self);
			}
			if (num)
			{
				float num2 = ((Mathf.Abs(GamepadManager.XBOX_X_AXIS_LSTICK) > 0.5f) ? GamepadManager.XBOX_X_AXIS_LSTICK : 0f);
				float num3 = ((Mathf.Abs(GamepadManager.XBOX_Y_AXIS_LSTICK) > 0.5f) ? GamepadManager.XBOX_Y_AXIS_LSTICK : 0f);
				Align.transform.Translate(new Vector2(0f - num2, 0f - num3) * _Speed * Time.deltaTime, Space.Self);
			}
			else
			{
				float num4 = ((Mathf.Abs(GamepadManager.XBOX_X_AXIS_RSTICK) > 0.5f) ? GamepadManager.XBOX_X_AXIS_RSTICK : 0f);
				float num5 = ((Mathf.Abs(GamepadManager.XBOX_Y_AXIS_RSTICK) > 0.5f) ? GamepadManager.XBOX_Y_AXIS_RSTICK : 0f);
				Align.transform.Translate(new Vector2(0f - num4, 0f - num5) * _Speed * Time.deltaTime, Space.Self);
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
			{
				MoveCenter();
			}
		}
		KeyAlign.enabled = !KeyAlign.enabled;
	}

	public void HexPointerReset()
	{
		for (int i = 0; i < MaxX; i++)
		{
			for (int j = 0; j < MaxY; j++)
			{
				if (MapImages[i, j] != null)
				{
					MapImages[i, j].OnPointerExit();
				}
			}
		}
	}
}
