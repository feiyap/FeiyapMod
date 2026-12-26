using System.Collections.Generic;
using UnityEngine;

namespace LOS.Event;

public class LOSEventManager : MonoBehaviour
{
	public int updateFrequency = 30;

	private float _timeSinceLastUpdate;

	private List<LOSEventSource> _sources;

	private List<LOSEventTrigger> _triggers;

	private static LOSEventManager _instance;

	public static LOSEventManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType<LOSEventManager>();
				if (_instance == null)
				{
					_instance = new GameObject
					{
						name = "LOSEventManager"
					}.AddComponent<LOSEventManager>();
				}
			}
			return _instance;
		}
	}

	public static LOSEventManager TryGetInstance()
	{
		return _instance;
	}

	private void Awake()
	{
		_instance = this;
		_sources = new List<LOSEventSource>();
		_triggers = new List<LOSEventTrigger>();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		foreach (LOSEventTrigger trigger in _triggers)
		{
			trigger.NotTriggered();
		}
		foreach (LOSEventSource source in _sources)
		{
			source.Clear();
		}
	}

	private void Update()
	{
	}

	private void Process()
	{
		List<LOSEventTrigger> list = new List<LOSEventTrigger>();
		foreach (LOSEventTrigger trigger in _triggers)
		{
			if (trigger.CheckWithinScreen())
			{
				list.Add(trigger);
			}
			else
			{
				trigger.NotTriggered();
			}
		}
		foreach (LOSEventSource source in _sources)
		{
			source.Process(list);
		}
	}

	private void ResetSettings()
	{
	}

	public void AddEventSource(LOSEventSource source)
	{
		if (!_sources.Contains(source))
		{
			_sources.Add(source);
		}
	}

	public void RemoveEventSource(LOSEventSource source)
	{
		foreach (LOSEventTrigger trigger in _triggers)
		{
			trigger.NotTriggeredBySource(source);
		}
		_sources.Remove(source);
	}

	public void AddEventTrigger(LOSEventTrigger trigger)
	{
		if (!_triggers.Contains(trigger))
		{
			_triggers.Add(trigger);
		}
	}

	public void RemoveEventTrigger(LOSEventTrigger trigger)
	{
		_triggers.Remove(trigger);
	}
}
