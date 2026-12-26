using System.Collections.Generic;
using UnityEngine;

namespace LOS.Event;

public class LOSEventTrigger : MonoBehaviour
{
	public delegate void HandleSourceDelegate(LOSEventSource source);

	public delegate void HandleNoSourceDelegate();

	private Transform _trans;

	private List<LOSEventSource> _triggerSources;

	public Vector3 position => _trans.position;

	public bool triggered => _triggerSources.Count > 0;

	public event HandleSourceDelegate OnTriggeredBySource;

	public event HandleSourceDelegate OnNotTriggeredBySource;

	public event HandleNoSourceDelegate OnTriggered;

	public event HandleNoSourceDelegate OnNotTriggered;

	private void Awake()
	{
		_trans = base.transform;
		_triggerSources = new List<LOSEventSource>();
	}

	private void Start()
	{
		NotTriggered();
	}

	private void OnEnable()
	{
		LOSEventManager.instance.AddEventTrigger(this);
	}

	private void OnDisable()
	{
		if (LOSEventManager.TryGetInstance() != null)
		{
			LOSEventManager.instance.RemoveEventTrigger(this);
		}
	}

	public bool CheckWithinScreen()
	{
		return SHelper.CheckWithinScreen(_trans.position, LOSManager.instance.losCamera.unityCamera, 5f);
	}

	public void TriggeredBySource(LOSEventSource source)
	{
		if (!_triggerSources.Contains(source))
		{
			_triggerSources.Add(source);
			if (this.OnTriggeredBySource != null)
			{
				this.OnTriggeredBySource(source);
			}
			if (_triggerSources.Count == 1 && this.OnTriggered != null)
			{
				this.OnTriggered();
			}
		}
	}

	public void NotTriggeredBySource(LOSEventSource source)
	{
		if (_triggerSources.Contains(source))
		{
			_triggerSources.Remove(source);
			if (this.OnNotTriggeredBySource != null)
			{
				this.OnNotTriggeredBySource(source);
			}
			if (_triggerSources.Count == 0 && this.OnNotTriggered != null)
			{
				this.OnNotTriggered();
			}
		}
	}

	public void NotTriggered()
	{
		_triggerSources.Clear();
		if (this.OnNotTriggered != null)
		{
			this.OnNotTriggered();
		}
	}
}
