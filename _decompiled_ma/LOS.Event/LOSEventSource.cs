using System.Collections.Generic;
using UnityEngine;

namespace LOS.Event;

public class LOSEventSource : MonoBehaviour
{
	public delegate void HandleTriggersDelegate(List<LOSEventTrigger> triggers);

	private Transform _trans;

	[Tooltip("Related light. Can be null if the event source is not a light.")]
	public LOSLightBase lightSource;

	public LayerMask triggerLayers;

	public LayerMask obstacleLayers;

	[Tooltip("Event source detect range.")]
	public float distance;

	private List<LOSEventTrigger> _triggeredTriggers;

	public event HandleTriggersDelegate OnNewTriggersDetected;

	public event HandleTriggersDelegate OnTriggersExitDetected;

	private void Awake()
	{
		_trans = base.transform;
		_triggeredTriggers = new List<LOSEventTrigger>();
	}

	private void OnEnable()
	{
		LOSEventManager.instance.AddEventSource(this);
	}

	private void OnDisable()
	{
		if (LOSEventManager.TryGetInstance() != null)
		{
			LOSEventManager.instance.RemoveEventSource(this);
		}
	}

	public void Clear()
	{
		if (this.OnTriggersExitDetected != null)
		{
			this.OnTriggersExitDetected(_triggeredTriggers);
		}
		_triggeredTriggers.Clear();
	}

	public void Process(List<LOSEventTrigger> triggers)
	{
		List<LOSEventTrigger> list = new List<LOSEventTrigger>();
		List<LOSEventTrigger> list2 = new List<LOSEventTrigger>();
		foreach (LOSEventTrigger trigger in triggers)
		{
			if (!SHelper.CheckGameObjectInLayer(trigger.gameObject, triggerLayers))
			{
				continue;
			}
			bool flag = false;
			Vector3 vector = trigger.position - _trans.position;
			float degree = SMath.VectorToDegree(vector);
			if (lightSource != null && !lightSource.CheckDegreeWithinCone(degree))
			{
				list2.Add(trigger);
				continue;
			}
			if (vector.sqrMagnitude <= distance * distance)
			{
				if (list.Contains(trigger))
				{
					continue;
				}
				LayerMask layerMask = (1 << trigger.gameObject.layer) | (int)obstacleLayers;
				RaycastHit2D raycastHit2D;
				if ((bool)(raycastHit2D = Physics2D.Raycast(_trans.position, vector, distance, layerMask)))
				{
					GameObject gameObject = raycastHit2D.collider.gameObject;
					if (gameObject == trigger.gameObject)
					{
						flag = true;
					}
					else if (gameObject.layer == trigger.gameObject.layer)
					{
						LOSEventTrigger lOSEventTrigger = gameObject.GetComponentInChildren<LOSEventTrigger>();
						if (lOSEventTrigger == null)
						{
							lOSEventTrigger = gameObject.GetComponentInParent<LOSEventTrigger>();
						}
						list.Add(lOSEventTrigger);
					}
				}
			}
			if (flag)
			{
				list.Add(trigger);
			}
			else
			{
				list2.Add(trigger);
			}
		}
		List<LOSEventTrigger> list3 = new List<LOSEventTrigger>();
		foreach (LOSEventTrigger item in list)
		{
			item.TriggeredBySource(this);
			if (!_triggeredTriggers.Contains(item))
			{
				list3.Add(item);
			}
		}
		if (this.OnNewTriggersDetected != null && list3.Count > 0)
		{
			this.OnNewTriggersDetected(list3);
		}
		List<LOSEventTrigger> list4 = new List<LOSEventTrigger>();
		foreach (LOSEventTrigger triggeredTrigger in _triggeredTriggers)
		{
			if (!list.Contains(triggeredTrigger))
			{
				list4.Add(triggeredTrigger);
			}
		}
		if (this.OnTriggersExitDetected != null && list4.Count > 0)
		{
			this.OnTriggersExitDetected(list4);
		}
		foreach (LOSEventTrigger item2 in list2)
		{
			item2.NotTriggeredBySource(this);
		}
		_triggeredTriggers = list;
	}
}
