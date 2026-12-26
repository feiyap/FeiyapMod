using System.Collections.Generic;
using UnityEngine;

public class EnemyCustom : MonoBehaviour
{
	public Transform Head;

	public Transform Center;

	public Transform UI;

	public AnimationClip Animation;

	[HideInInspector]
	public Sprite MainSprite;

	public Sprite MotionSprite1;

	public List<Sprite> MotionSpriteChange;

	public List<Transform> miscPosition;

	public List<GameObject> SkeletonSprite;

	public List<GameObject> miscObject;

	public List<GameObject> SetParantObject;

	public Sprite CollectionSprite;

	public void Start()
	{
		MainSprite = GetComponent<SpriteRenderer>().sprite;
		base.transform.localRotation = Quaternion.identity;
		foreach (GameObject item in SetParantObject)
		{
			item.transform.SetParent(base.transform.parent);
		}
	}
}
