using System.Collections;
using TileTypes;
using UnityEngine;

namespace UseItem;

public class TeleportStone : UseitemBase
{
	public bool Random;

	public IEnumerator UseEffect(Vector2 MapPos)
	{
		FieldSystem.instance.MiniMap.MapMode = false;
		FieldSystem.instance.TopWindow.SetActive(value: false);
		Object.Instantiate(StageSystem.instance.TeleportEffect).transform.position = FieldSystem.instance.Player.transform.position;
		FieldSystem.instance.MiniMap.MapImages[(int)StageSystem.instance.PlayerPos.x, (int)StageSystem.instance.PlayerPos.y].SightUpdate(Way: true);
		yield return new WaitForSeconds(0.05f);
		yield return new WaitForSeconds(0.1f);
		MoveTeleportPos(MapPos);
		StageSystem.instance.UpdateMove();
		Object.Instantiate(StageSystem.instance.TeleportEffect).transform.position = FieldSystem.instance.Player.transform.position;
		if (StageSystem.instance.StageEffect != null && StageSystem.instance.StageEffect.GetComponent<FieldEffect>() != null)
		{
			StageSystem.instance.StageEffect.GetComponent<FieldEffect>().teleport();
		}
		FieldSystem.instance.NowMap.Pos = StageSystem.StageNomalPos;
		FieldSystem.instance.NowMap.Angle = StageSystem.StageNomalAngle;
		FieldSystem.instance.MapViewUpdate();
		FieldSystem.instance.MapCamUpdateStop = true;
		if (Random)
		{
			StageSystem.instance.FindHiddenWall();
		}
		yield return null;
	}

	public static void MoveTeleportPos(Vector2 MapPos)
	{
		if (StageSystem.instance.Map.MapObject[(int)MapPos.x, (int)MapPos.y].Info.Type is ItemEvent || StageSystem.instance.Map.MapObject[(int)MapPos.x, (int)MapPos.y].Info.Type is BlockEvent || StageSystem.instance.Map.MapObject[(int)MapPos.x, (int)MapPos.y].Info.Type is Store)
		{
			MapPos.y -= 1f;
		}
		if (StageSystem.instance.Map.MapObject[(int)MapPos.x, (int)MapPos.y].Info.Type is Boss)
		{
			MapPos.x -= 2f;
		}
		FieldSystem.instance.Player.transform.position = StageSystem.instance.Map.MapObject[(int)MapPos.x, (int)MapPos.y].TileObject.transform.position;
		StageSystem.instance.PlayerPos = MapPos;
	}

	public override void Use(Vector2 MapPos)
	{
		FieldSystem.instance.StartCoroutine(UseEffect(MapPos));
	}
}
