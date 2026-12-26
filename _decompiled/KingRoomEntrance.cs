using DarkTonic.MasterAudio;
using UnityEngine;

public class KingRoomEntrance : MonoBehaviour
{
	public float MaxDistance;

	public Vector3 Angle;

	public Vector3 Pos;

	public bool fog;

	public Transform EP5_TargetPos1;

	public Transform EP5_TargetPos2;

	private void Start()
	{
	}

	private void Update()
	{
		float num = Vector3.Distance(FieldSystem.instance.Player.transform.position, base.transform.position);
		if (num <= MaxDistance)
		{
			FieldSystem.instance.MapCamUpdateStop = false;
			FieldSystem.instance.NowMap.Pos = Vector3.Lerp(Pos, StageSystem.StageNomalPos, num / MaxDistance);
			FieldSystem.instance.NowMap.Angle = Vector3.Lerp(Angle, StageSystem.StageNomalAngle, num / MaxDistance);
			if (!fog)
			{
				StageSystem.instance.FogoutSanc();
				fog = true;
			}
		}
	}

	public void StopSound()
	{
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
	}
}
