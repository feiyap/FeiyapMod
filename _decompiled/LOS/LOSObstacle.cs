using System.Collections.Generic;
using UnityEngine;

namespace LOS;

public class LOSObstacle : LOSObjectBase
{
	[Tooltip("If the obstacle's center is offscreen, how much distance from the screen edge should be enough for the systemto consider it is fully offscreen?")]
	public float offScreenDistance = 3f;

	private LayerMask _previousLayerMask;

	public virtual List<Vector2> vertices { get; set; }

	protected override void Awake()
	{
		base.Awake();
		_previousLayerMask = base.gameObject.layer;
	}

	protected virtual void OnEnable()
	{
		LOSManager.instance.AddObstacle(this);
	}

	protected virtual void OnDisable()
	{
		if (LOSManager.TryGetInstance() != null)
		{
			LOSManager.instance.RemoveObstacle(this);
		}
	}

	public override bool CheckDirty()
	{
		if (SHelper.CheckWithinScreen(base.position, LOSManager.instance.losCamera.unityCamera, offScreenDistance) || !Application.isPlaying)
		{
			if (!base.CheckDirty())
			{
				return base.gameObject.layer != (int)_previousLayerMask;
			}
			return true;
		}
		return false;
	}

	public override void UpdatePreviousInfo()
	{
		base.UpdatePreviousInfo();
		_previousLayerMask = base.gameObject.layer;
	}
}
