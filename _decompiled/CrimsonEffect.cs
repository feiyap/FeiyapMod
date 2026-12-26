using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class CrimsonEffect : FieldEffect
{
	public List<Sprite> GroundDeco_Leaf;

	public override void EffectSet()
	{
		base.EffectSet();
		_ = StageSystem.instance.Map;
		IsoMap map_Iso = StageSystem.instance.Map_Iso;
		for (int i = 0; (float)i < map_Iso.Size.x; i++)
		{
			for (int j = 0; (float)j < map_Iso.Size.y; j++)
			{
				if (map_Iso.MapObject[i, j].Edge && Misc.RandomPer(100, 8))
				{
					GameObject obj = Object.Instantiate(DecoObject, StageSystem.instance.StageMapObject.transform);
					SpriteRenderer component = obj.GetComponent<SpriteRenderer>();
					obj.transform.position = map_Iso.MapObject[i, j].TileObject.transform.position;
					component.sprite = GroundDeco_Leaf.Random();
					if (Misc.RandomPer(100, 50))
					{
						component.flipX = true;
					}
				}
			}
		}
	}
}
