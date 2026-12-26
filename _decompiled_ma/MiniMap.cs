using DarkTonic.MasterAudio;
using TileTypes;
using UnityEngine;
using UnityEngine.UI;

public class MiniMap : MonoBehaviour
{
	public GameObject HexTilePrefab;

	public GameObject MiniLPrefab;

	public GameObject MiniLocation;

	public Map_Teleport TeleportMap;

	public Transform BackButton;

	private bool _MapMode;

	private bool _MapModeBefore;

	public Sprite IBattle;

	public Sprite IBoss;

	public Sprite IStart;

	public Sprite IEvent;

	public Sprite IPosition;

	public Sprite IGhost;

	public Sprite ITeleport;

	public Sprite ILight;

	public Sprite INomal;

	public Sprite IStore;

	public Sprite ITreasure;

	public GameObject Cursed;

	public SmoothMove Move;

	public PlayerStop Stop;

	public Animator Ani;

	public ScrollRect Sc;

	public MiniHex[,] MapImages;

	public int MaxX;

	public int MaxY;

	public Vector2 Add = new Vector2(6.7f, 12f);

	public HexMap NowMap;

	public bool MapMode
	{
		get
		{
			return _MapModeBefore;
		}
		set
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			_MapMode = value;
			if (_MapMode)
			{
				Stop.enabled = true;
				Sc.enabled = true;
				for (int i = 0; i < MaxX; i++)
				{
					for (int j = 0; j < MaxY; j++)
					{
						if (TeleportMap.MapImages[i, j] != null)
						{
							TeleportMap.MapImages[i, j].On = MapImages[i, j].On;
							TeleportMap.MapImages[i, j].gameObject.SetActive(MapImages[i, j].gameObject.activeSelf);
						}
					}
				}
				BackButton.SetAsFirstSibling();
			}
			else
			{
				Stop.enabled = false;
				Sc.enabled = false;
				FieldSystem.instance.FieldTarget = false;
				FieldSystem.instance.TopWindow.SetActive(value: false);
				for (int k = 0; k < MaxX; k++)
				{
					for (int l = 0; l < MaxY; l++)
					{
						if (MapImages[k, l] != null && MapImages[k, l].On)
						{
							MapImages[k, l].GetComponent<Image>().raycastTarget = false;
							MapImages[k, l].TeleportImage.SetActive(value: false);
							MapImages[k, l].TeleportAni.enabled = false;
						}
					}
				}
				BackButton.SetAsLastSibling();
			}
			TeleportMap.gameObject.SetActive(_MapMode);
			MoveCenter();
		}
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
		_MapModeBefore = _MapMode;
	}

	public void MoveCenter()
	{
		Move.Move(-MiniLocation.GetComponent<SmoothMove>().SavePos);
	}

	public void RaycastMini()
	{
	}

	public Vector2 WorldToMinimap(Vector2 WorldPos)
	{
		return new Vector2(WorldPos.x * Add.x, WorldPos.y * Add.y);
	}

	public void Update()
	{
		if (NowMap != null && !FieldSystem.instance.MiniMap.MapMode)
		{
			MiniLocation.GetComponent<SmoothMove>().Move(WorldToMinimap(StageSystem.instance.Player.transform.position));
			MoveCenter();
		}
	}

	public void MapModeChange()
	{
		if (FieldSystem.instance.FieldTarget)
		{
			FieldSystem.instance.TopWindow.SetActive(value: false);
			FieldSystem.instance.FieldTarget = false;
		}
		if (MapMode || !PlayerStop.IsUsing)
		{
			MapMode = !MapMode;
			MasterAudio.PlaySound("SE_ClickButton");
		}
	}

	public void init(HexMap hexmap)
	{
		ChildClear.Clear(base.transform);
		MaxX = (int)hexmap.Size.x;
		MaxY = (int)hexmap.Size.y;
		MapImages = new MiniHex[(int)hexmap.Size.x, (int)hexmap.Size.y];
		for (int i = 0; (float)i < hexmap.Size.x; i++)
		{
			for (int j = 0; (float)j < hexmap.Size.y; j++)
			{
				if (!(hexmap.MapObject[i, j].Info.Type is Border) && !(hexmap.MapObject[i, j].Info.Type is Block))
				{
					GameObject gameObject = Object.Instantiate(HexTilePrefab, Vector2.zero, Quaternion.identity, base.transform);
					gameObject.transform.localPosition = WorldToMinimap(hexmap.MapObject[i, j].TileObject.transform.position);
					MapImages[i, j] = gameObject.GetComponent<MiniHex>();
					gameObject.GetComponent<MiniHex>().MyTile = hexmap.MapObject[i, j];
					gameObject.GetComponent<MiniHex>().Pos = new Vector2(i, j);
					gameObject.GetComponent<MiniHex>().Master = this;
					gameObject.SetActive(value: false);
					gameObject.GetComponent<MiniHex>().transform.localRotation = Quaternion.identity;
					gameObject.GetComponent<MiniHex>().On = hexmap.MapObject[i, j].Info.MiniMap_On;
					gameObject.GetComponent<MiniHex>().FalseView = hexmap.MapObject[i, j].Info.MiniMap_FalseView;
				}
			}
		}
		GameObject gameObject2 = Object.Instantiate(MiniLPrefab, Vector2.zero, Quaternion.identity, base.transform);
		gameObject2.transform.localPosition = WorldToMinimap(StageSystem.instance.Player.transform.position);
		gameObject2.transform.localRotation = Quaternion.identity;
		MiniLocation = gameObject2;
		TeleportMap._IsInit = false;
		TeleportMap.gameObject.SetActive(value: true);
		TeleportMap.Init(hexmap);
		if (NowMap == null)
		{
			MoveCenter();
		}
		NowMap = hexmap;
	}
}
