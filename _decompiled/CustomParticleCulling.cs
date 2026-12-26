using System;
using UnityEngine;

public class CustomParticleCulling : MonoBehaviour
{
	public float cullingRadius = 10f;

	public ParticleSystem target;

	private CullingGroup m_CullingGroup;

	private void Start()
	{
		m_CullingGroup = new CullingGroup();
		m_CullingGroup.targetCamera = Camera.main;
		m_CullingGroup.SetBoundingSpheres(new BoundingSphere[1]
		{
			new BoundingSphere(base.transform.position, cullingRadius)
		});
		m_CullingGroup.SetBoundingSphereCount(1);
		CullingGroup cullingGroup = m_CullingGroup;
		cullingGroup.onStateChanged = (CullingGroup.StateChanged)Delegate.Combine(cullingGroup.onStateChanged, new CullingGroup.StateChanged(OnStateChanged));
	}

	private void OnStateChanged(CullingGroupEvent sphere)
	{
		if (sphere.isVisible)
		{
			target.Play(withChildren: true);
		}
		else
		{
			target.Pause();
		}
	}

	private void OnDestroy()
	{
		if (m_CullingGroup != null)
		{
			m_CullingGroup.Dispose();
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, cullingRadius);
	}
}
