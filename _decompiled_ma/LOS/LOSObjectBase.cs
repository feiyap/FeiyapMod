using UnityEngine;

namespace LOS;

[ExecuteInEditMode]
public abstract class LOSObjectBase : MonoBehaviour
{
	[Tooltip("Will not be considered in the LOS system.")]
	public bool isStatic;

	protected Transform _trans;

	protected Vector3 _previousPosition;

	protected Quaternion _previousRotation;

	public Vector3 position => _trans.position;

	public Quaternion rotation => _trans.rotation;

	protected virtual void Awake()
	{
		_trans = base.transform;
	}

	public virtual bool CheckDirty()
	{
		if (!(_previousPosition != _trans.position))
		{
			return _previousRotation != _trans.rotation;
		}
		return true;
	}

	public virtual void UpdatePreviousInfo()
	{
		_previousPosition = position;
		_previousRotation = rotation;
	}
}
