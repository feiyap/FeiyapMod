using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using TileTypes;
using UnityEngine;

public class HexTile : MonoBehaviour
{
	public MapTile Tile;

	public List<SpriteRenderer> Sprites;

	public List<DLight> Lights;

	public float duration;

	private float startTime;

	public Collider2D PosEnter;

	public List<float> AlphaColorSave = new List<float>();

	public bool Opened;

	public bool On;

	public PosEnter enter;

	public Animator Ani;

	public List<GameObject> HiddenWall;

	public GameObject EventObject;

	public List<GameObject> TileBlocks
	{
		get
		{
			List<GameObject> list = new List<GameObject>();
			foreach (MapTile_Iso myTile in Tile.MyTiles)
			{
				if (myTile.DecoObject != null)
				{
					list.Add(myTile.DecoObject);
				}
			}
			return list;
		}
	}

	private void Start()
	{
	}

	public IEnumerator COn()
	{
		if (Sprites != null)
		{
			while (!Opened)
			{
				float t = (Time.time - startTime) / duration;
				for (int i = 0; i < Sprites.Count; i++)
				{
					Sprites[i].color = new Color(Sprites[i].color.r, Sprites[i].color.b, Sprites[i].color.g, Mathf.SmoothStep(0f, AlphaColorSave[i], t));
					if (Sprites[i].color.a == 1f)
					{
						Opened = true;
					}
				}
				yield return null;
			}
		}
		yield return null;
	}

	public IEnumerator COff()
	{
		if (Sprites != null)
		{
			while (Opened)
			{
				float t = (Time.time - startTime) / duration;
				for (int i = 0; i < Sprites.Count; i++)
				{
					Sprites[i].color = new Color(Sprites[i].color.r, Sprites[i].color.b, Sprites[i].color.g, Mathf.SmoothStep(AlphaColorSave[i], 0f, t));
					if (Sprites[i].color.a == 0f)
					{
						Opened = false;
					}
					yield return null;
				}
			}
		}
		yield return null;
	}

	public void Init()
	{
		Sprites = GetComponentsInChildren<SpriteRenderer>().ToList();
		Sprites.Remove(GetComponent<SpriteRenderer>());
		Lights = GetComponentsInChildren<DLight>().ToList();
		base.gameObject.layer = LayerMask.NameToLayer("Tile");
		foreach (SpriteRenderer sprite in Sprites)
		{
			AlphaColorSave.Add(sprite.color.a);
			sprite.color = new Color(sprite.color.r, sprite.color.b, sprite.color.g, 0f);
		}
		foreach (DLight light in Lights)
		{
			light.LightOn = false;
		}
		enter.Hex = this;
		if (!(Tile.Info.Type is HiddenWall))
		{
			return;
		}
		HiddenWall = new List<GameObject>();
		foreach (GameObject tileBlock in TileBlocks)
		{
			GameObject gameObject = Object.Instantiate(tileBlock, tileBlock.transform.parent);
			gameObject.AddComponent<Animator>().runtimeAnimatorController = StageSystem.instance.BlockTileAnimation;
			gameObject.AddComponent<_2dxFX_BurnFX>().Destroyed = 0f;
			gameObject.SetActive(value: false);
			HiddenWall.Add(gameObject);
		}
	}

	public void HiddenWallOpen()
	{
		if (HiddenWall == null || (Tile.Info.Type as HiddenWall).IsUnlocked)
		{
			return;
		}
		foreach (MapTile_Iso myTile in Tile.MyTiles)
		{
			myTile.TileComponent.GetComponent<PolygonCollider2D>().enabled = false;
		}
		foreach (GameObject tileBlock in TileBlocks)
		{
			tileBlock.SetActive(value: false);
		}
		foreach (GameObject item in HiddenWall)
		{
			item.SetActive(value: true);
			item.GetComponent<SpriteRenderer>().color = Color.white;
			item.GetComponent<Animator>().SetBool("Burn", value: true);
		}
		GameObject gameObject = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Object_HiddenChest).Gameobject_Path, AddressableLoadManager.ManageType.Stage, base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.GetComponent<ShareEvents>().HiddenChestInfo = Tile.Info.Type as HiddenWall;
		if ((Tile.Info.Type as HiddenWall).Used)
		{
			gameObject.GetComponent<EventObject>().Useless();
		}
		else
		{
			MasterAudio.PlaySound("SE_FireEffect");
		}
		(Tile.Info.Type as HiddenWall).IsUnlocked = true;
	}

	public void SightOn()
	{
		if (Sprites == null || On)
		{
			return;
		}
		if (!Tile.Info.Type.FogWall)
		{
			base.gameObject.layer = LayerMask.NameToLayer("DefaultTile");
		}
		else
		{
			base.gameObject.layer = LayerMask.NameToLayer("BlockTile");
		}
		startTime = Time.time;
		On = true;
		StartCoroutine(COn());
		foreach (DLight light in Lights)
		{
			light.LightOn = true;
		}
	}

	public void SightOff()
	{
		if (Sprites == null || !On)
		{
			return;
		}
		base.gameObject.layer = LayerMask.NameToLayer("Tile");
		startTime = Time.time;
		On = false;
		StartCoroutine(COff());
		foreach (DLight light in Lights)
		{
			light.LightOn = false;
		}
	}
}
