using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class GrayGardenEffect : FieldEffect
{
	public List<Sprite> Fogs;

	public GameObject FogObject;

	private void Start()
	{
	}

	public override void EffectSet()
	{
		HexMap map = StageSystem.instance.Map;
		_ = StageSystem.instance.Map_Iso;
		if (FogObject != null)
		{
			for (int i = 0; (float)i < map.Size.x; i++)
			{
				for (int j = 0; (float)j < map.Size.y; j++)
				{
					if (!Misc.RandomPer(100, 37))
					{
						continue;
					}
					GameObject obj = Object.Instantiate(FogObject, StageSystem.instance.StageMapObject.transform);
					SpriteRenderer component = obj.transform.GetChild(0).GetComponent<SpriteRenderer>();
					Animation component2 = obj.transform.GetChild(0).GetComponent<Animation>();
					component.sprite = Fogs.Random();
					obj.transform.position = StageSystem.instance.Map_Iso.HexPosToIso(new Vector2(i, j)).TileObject.transform.position;
					obj.transform.position += new Vector3(4f, 0f, 0f);
					obj.transform.position += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 0f));
					obj.transform.localScale = new Vector3(Random.Range(0.75f, 1.1f), Random.Range(0.75f, 1.1f), 0f);
					if (Misc.RandomPer(100, 50))
					{
						component.flipX = true;
					}
					if (Misc.RandomPer(100, 50))
					{
						foreach (AnimationState item in component2)
						{
							item.speed = Random.Range(0.2f, 1f);
						}
						continue;
					}
					foreach (AnimationState item2 in component2)
					{
						item2.speed = Random.Range(-1f, -0.2f);
					}
				}
			}
		}
		base.EffectSet();
	}
}
