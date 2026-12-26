using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualCursor : MonoBehaviour
{
	private PointerEventData _ped;

	private GameObject selectObj;

	private bool selectUpdate;

	private List<GraphicRaycaster> _grList = new List<GraphicRaycaster>();

	private void Start()
	{
		_grList.Clear();
		_grList.AddRange(Object.FindObjectsOfType<GraphicRaycaster>().ToList());
		_ped = new PointerEventData(null);
	}

	private void Update()
	{
		if (UIManager.inst != null)
		{
			_ped.position = UIManager.inst.UIcamera.WorldToScreenPoint(base.transform.position);
		}
		else
		{
			_ped.position = Camera.main.WorldToScreenPoint(base.transform.position);
		}
		List<RaycastResult> results = new List<RaycastResult>();
		_grList.ForEach(delegate(GraphicRaycaster v)
		{
			v.Raycast(_ped, results);
		});
		if (results.Count > 0)
		{
			string text = "";
			for (int num = 0; num < results.Count; num++)
			{
				text += $"{num} : {results[num].gameObject.name}, ";
			}
			Debug.Log(text);
			if (results.Where((RaycastResult v) => v.gameObject.GetComponent<EventTrigger>() != null || v.gameObject.GetComponent<SimpleTooltip>() != null || v.gameObject.GetComponent<Selectable>() != null).ToList().Count == 0)
			{
				return;
			}
			List<RaycastResult> list = results.Where((RaycastResult v) => (v.gameObject.GetComponent<EventTrigger>() != null || v.gameObject.GetComponent<SimpleTooltip>() != null || v.gameObject.GetComponent<Selectable>() != null) && v.gameObject.GetComponent<ItemObject>() == null).ToList();
			if (selectObj != list[0].gameObject)
			{
				if (selectObj != null)
				{
					ExecuteEvents.Execute(selectObj, _ped, ExecuteEvents.pointerExitHandler);
					selectObj = null;
				}
				selectObj = list.FirstOrDefault().gameObject;
				selectUpdate = true;
			}
			if (selectObj != null)
			{
				if (selectUpdate)
				{
					selectUpdate = false;
					ExecuteEvents.Execute(selectObj, _ped, ExecuteEvents.pointerEnterHandler);
				}
				if (Input.GetKeyDown(GamepadManager.XBOX_RSTICK_KEY))
				{
					ExecuteEvents.Execute(selectObj, _ped, ExecuteEvents.pointerClickHandler);
				}
			}
		}
		else if (selectObj != null)
		{
			ExecuteEvents.Execute(selectObj, _ped, ExecuteEvents.pointerExitHandler);
			selectObj = null;
		}
	}
}
