using System.Collections.Generic;
using UnityEngine;

public class SameColor : MonoBehaviour
{
	public EnemyShader Mycolor;

	public List<SpriteRenderer> Samecolor;

	private void Start()
	{
		Mycolor = base.transform.parent.GetComponent<EnemyShader>();
	}

	private void Update()
	{
		foreach (SpriteRenderer item in Samecolor)
		{
			item.color = new Color(item.color.r, item.color.g, item.color.b, Mycolor.Tint.a);
		}
	}
}
