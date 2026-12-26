using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectSort : MonoBehaviour
{
	public SpriteRenderer SR;

	private float SaveY;

	public bool NonZeroZ;

	public bool Static;

	public bool Spine;

	public bool Particle;

	public int Order;

	public int PlusOrder;

	private List<ParticleSystemRenderer> PS;

	public MeshRenderer MR;

	private Transform TransformSave;

	private void Start()
	{
		TransformSave = base.transform;
		if (!Particle && SR == null)
		{
			SR = GetComponent<SpriteRenderer>();
		}
		if (Particle)
		{
			PS = GetComponentsInChildren<ParticleSystemRenderer>().ToList();
		}
		if (Spine && MR == null)
		{
			MR = GetComponent<MeshRenderer>();
		}
		if (!NonZeroZ)
		{
			TransformSave.localPosition = new Vector3(TransformSave.localPosition.x, TransformSave.localPosition.y, 0f);
		}
	}

	private void OnBecameInvisible()
	{
		base.enabled = false;
	}

	private void OnBecameVisible()
	{
		base.enabled = true;
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void Update()
	{
		if (SaveY != TransformSave.position.y)
		{
			if (Particle)
			{
				string sortingLayerName = GetComponent<ParticleSystemRenderer>().sortingLayerName;
				foreach (ParticleSystemRenderer p in PS)
				{
					p.sortingOrder = -(int)(TransformSave.position.y * 100f) + PlusOrder;
					p.sortingLayerName = sortingLayerName;
				}
			}
			else if (Spine)
			{
				MR.sortingOrder = -(int)(TransformSave.position.y * 100f) + PlusOrder;
			}
			else
			{
				SR.sortingOrder = -(int)(TransformSave.position.y * 100f) + PlusOrder;
			}
			if (Spine)
			{
				Order = -10000;
			}
			else if (Particle)
			{
				Order = PS[0].sortingOrder;
			}
			else
			{
				Order = SR.sortingOrder;
			}
			SaveY = TransformSave.position.y;
		}
		if (Static)
		{
			base.enabled = false;
		}
	}
}
