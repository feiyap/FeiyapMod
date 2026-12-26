using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UseItem;

public class FieldEventSelectButton : MonoBehaviour
{
	public FieldEventSelect Main;

	public InventoryManager MainInven;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI Desc;

	public string EventKey;

	private GDERandomEventData EventData;

	public GameObject ObjectMask;

	public GameObject MonsterMask;

	public Image ObjectImage;

	public Image MonsterImage;

	public Image EventTypeEffect;

	public Sprite Event_ObjectSprite;

	public Sprite Event_EliteMonsterSprite;

	public Sprite Event_MonsterSprite;

	public Sprite Building_Normal;

	public Sprite Building_MouseOver;

	public Sprite Monster_Normal;

	public Sprite Monster_Elite;

	public GameObject MainObject;

	public EventObject MainEVObject;

	public GameObject EarlyObj;

	public Sprite EarlySprite;

	public void OnPointerClick()
	{
		if (EventData.RareEvent)
		{
			PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(EventKey);
		}
		Main.Delete();
		Main.MainTile.TileEventObject = RDEventChange(MainObject, EventData).GetComponent<EventObject>();
		Main.MainTile.TileEventObject.Tile = Main.MainTile;
		GamepadManager.IsLayoutMode = false;
		UIManager.inst.StartCoroutine(Co_Delay());
	}

	private IEnumerator Co_Delay()
	{
		yield return null;
		GamepadManager.LayoutStop = false;
	}

	public static GameObject RDEventChange(GameObject MainObject, GDERandomEventData EventData, bool Trigger = true)
	{
		if (MainObject != null)
		{
			Transform parent = MainObject.transform.parent;
			MainObject.gameObject.GetComponent<RandomEventObject>()?.TurnToSmoke();
			GameObject gameObject = Object.Instantiate(StageSystem.instance.RandomEventChangedMainObject, Vector3.zero, Quaternion.identity, parent);
			GameObject gameObject2 = null;
			if (PlayData.TSavedata.StageNum == 0 || PlayData.TSavedata.StageNum == 1)
			{
				if (string.IsNullOrEmpty(EventData.EventFieldObject_Path))
				{
					gameObject2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
					AddressableLoadManager.LoadAsyncAction(EventData.MainImage_Path, AddressableLoadManager.ManageType.Stage, gameObject2.GetComponentInChildren<SpriteRenderer>());
				}
				else
				{
					gameObject2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
				}
			}
			if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
			{
				if (string.IsNullOrEmpty(EventData.EventFieldObject_2Stage_Path))
				{
					gameObject2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
					AddressableLoadManager.LoadAsyncAction(EventData.MainImage_2Stage_Path, AddressableLoadManager.ManageType.Stage, gameObject2.GetComponentInChildren<SpriteRenderer>());
				}
				else
				{
					gameObject2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_2Stage_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
				}
			}
			if (PlayData.TSavedata.StageNum == 4)
			{
				if (string.IsNullOrEmpty(EventData.EventFieldObject_3Stage_Path))
				{
					gameObject2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
					AddressableLoadManager.LoadAsyncAction(EventData.MainImage_3Stage_Path, AddressableLoadManager.ManageType.Stage, gameObject2.GetComponentInChildren<SpriteRenderer>());
				}
				else
				{
					gameObject2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_3Stage_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, gameObject.transform);
				}
			}
			TeleportStone.MoveTeleportPos(StageSystem.instance.PlayerPos);
			MainObject = gameObject2;
			RandomEvent_Changed component = gameObject.GetComponent<RandomEvent_Changed>();
			component.Init();
			component.Save.EventString = EventData.Key;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject2.transform.localPosition = Vector3.zero;
			component.MyEventObj.Start();
			if (Trigger)
			{
				component.MyEventObj.EventTrigger();
			}
			component.MyEventObj.MainBaseEventObject.MainSaveData = component.MainSaveData;
			return gameObject;
		}
		return null;
	}

	private void Start()
	{
		ObjectImage.color = new Color(1f, 1f, 1f, 0.5f);
		EventTypeEffect.color = new Color(1f, 1f, 1f, 1f);
	}

	private void Update()
	{
	}

	public void Init(string EventItem, EventObject EVObject = null, GameObject MainObjectt = null)
	{
		EventData = new GDERandomEventData(EventItem);
		Name.text = EventData.Name;
		Desc.text = EventData.Desc;
		if (PlayData.TSavedata.StageNum == 0 || PlayData.TSavedata.StageNum == 1)
		{
			if (string.IsNullOrEmpty(EventData.MainImage_Path))
			{
				ObjectImage.sprite = EarlySprite;
			}
			else
			{
				AddressableLoadManager.LoadAsyncAction(EventData.MainImage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
		}
		if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
		{
			if (!string.IsNullOrEmpty(EventData.Desc_2Stage))
			{
				Desc.text = EventData.Desc_2Stage;
			}
			if (string.IsNullOrEmpty(EventData.MainImage_2Stage_Path))
			{
				ObjectImage.sprite = EarlySprite;
			}
			else
			{
				AddressableLoadManager.LoadAsyncAction(EventData.MainImage_2Stage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
		}
		if (PlayData.TSavedata.StageNum == 4)
		{
			if (!string.IsNullOrEmpty(EventData.Desc_3Stage))
			{
				Desc.text = EventData.Desc_3Stage;
			}
			if (string.IsNullOrEmpty(EventData.MainImage_3Stage_Path))
			{
				ObjectImage.sprite = EarlySprite;
			}
			else
			{
				AddressableLoadManager.LoadAsyncAction(EventData.MainImage_3Stage_Path, AddressableLoadManager.ManageType.Stage, ObjectImage);
			}
		}
		EventKey = EventItem;
		MainObject = MainObjectt;
		MainEVObject = EVObject;
		ObjectMask.SetActive(value: true);
		MonsterMask.SetActive(value: false);
		MonsterImage.sprite = Monster_Normal;
		PlayData.TSavedata.RandomEvent_ChooseEvents.Add(EventKey);
	}

	public void OnPointerEnter()
	{
		ObjectImage.color = new Color(1f, 1f, 1f, 1f);
		EventTypeEffect.gameObject.SetActive(value: true);
		MasterAudio.PlaySound("SE_ClickButton");
	}

	public void OnPointerExit()
	{
		ObjectImage.color = new Color(1f, 1f, 1f, 0.5f);
		EventTypeEffect.gameObject.SetActive(value: false);
	}
}
