using TileTypes;
using UnityEngine;
using UnityEngine.UI;
using UseItem;

public class MiniHex : MonoBehaviour
{
	public MiniMap Master;

	public MapTile MyTile;

	public Image MyImage;

	public Vector2 Pos;

	public bool On;

	public bool FalseView;

	public Animator TeleportAni;

	public GameObject TeleportImage;

	public GameObject Cursed;

	public GameObject BossEffect;

	public GameObject CursorSelect;

	public void SightUpdate(bool Way, bool falseview = false)
	{
		if (!(Master != null) || MyTile == null)
		{
			return;
		}
		if (!FalseView)
		{
			MyImage.sprite = Master.INomal;
		}
		if (MyTile.Info.Type is HiddenWall)
		{
			if ((MyTile.Info.Type as HiddenWall).IsView)
			{
				if (!base.gameObject.activeInHierarchy)
				{
					base.gameObject.SetActive(value: true);
				}
			}
			else
			{
				if ((MyTile.Info.Type as HiddenWall).IsView || !(MyTile.Info.Type as HiddenWall).IsUnlocked)
				{
					if (base.gameObject.activeInHierarchy)
					{
						base.gameObject.SetActive(value: false);
					}
					return;
				}
				if (!base.gameObject.activeInHierarchy)
				{
					base.gameObject.SetActive(value: true);
				}
			}
		}
		bool flag = false;
		if (On)
		{
			Way = true;
		}
		if (Way)
		{
			MyImage.color = new Color(1f, 1f, 1f, 1f);
			switch (MyTile.Info.Type.SpriteType)
			{
			case TILESPRITE.BATTLE:
				MyImage.sprite = Master.IBattle;
				break;
			case TILESPRITE.BOSS:
				MyImage.sprite = Master.IBoss;
				if (!BossEffect.activeInHierarchy)
				{
					BossEffect.SetActive(value: true);
				}
				base.transform.SetAsLastSibling();
				break;
			case TILESPRITE.STORE:
				MyImage.sprite = Master.IStore;
				break;
			case TILESPRITE.TREASURE:
				if (MyTile.Info.Type.Eventend)
				{
					if (!(MyTile.Info.Type is ItemEvent))
					{
						flag = true;
					}
				}
				else
				{
					MyImage.sprite = Master.ITreasure;
				}
				break;
			case TILESPRITE.EVENT:
				if (MyTile.Info.Type.Eventend)
				{
					if (!(MyTile.Info.Type is TileTypes.Event) && !(MyTile.Info.Type is Generator))
					{
						flag = true;
					}
				}
				else
				{
					MyImage.sprite = Master.IEvent;
				}
				break;
			case TILESPRITE.GHOST:
				MyImage.sprite = Master.IGhost;
				break;
			case TILESPRITE.TELEPORT:
				MyImage.sprite = Master.ITeleport;
				break;
			case TILESPRITE.LIGHT:
				if (MyTile.Info.Type.Eventend)
				{
					if (MyTile.Info.Type.Wall)
					{
						flag = true;
					}
				}
				else
				{
					MyImage.sprite = Master.ILight;
					MyImage.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
				}
				break;
			case TILESPRITE.START:
				MyImage.sprite = Master.IStart;
				break;
			default:
				if (!FalseView)
				{
					MyImage.sprite = Master.INomal;
				}
				break;
			}
			if (!falseview)
			{
				FalseView = false;
				On = true;
			}
			if (Cursed != null && !MyTile.Info.Cursed)
			{
				Object.Destroy(Cursed.gameObject);
				Cursed = null;
			}
			if (Cursed != null && MyTile.Info.Cursed && !Cursed.activeInHierarchy && !Cursed.activeInHierarchy)
			{
				Cursed.SetActive(value: true);
			}
		}
		else
		{
			MyImage.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
		}
		if (falseview && !On)
		{
			FalseView = true;
			MyImage.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
		}
		bool flag2 = false;
		if (!flag && (MyTile.HexTileComponent.On || falseview))
		{
			flag2 = true;
		}
		if (MyTile.Info.Type.SpriteType == TILESPRITE.LIGHT)
		{
			flag2 = true;
		}
		if (flag2)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetActive(value: true);
			}
		}
		else if (base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void OnPointerClick()
	{
		if (Master.MapMode && GetComponent<CircleCollider2D>().enabled)
		{
			OnPointerExit();
			new TeleportStone().Use(Pos);
		}
	}

	public void OnPointerEnter()
	{
		if (Master.MapMode && GetComponent<CircleCollider2D>().enabled)
		{
			CursorSelect.SetActive(value: true);
			base.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
		}
	}

	public void OnPointerExit()
	{
		if (Master.MapMode && GetComponent<CircleCollider2D>().enabled)
		{
			CursorSelect.SetActive(value: false);
			base.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}
}
