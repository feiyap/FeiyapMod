using UnityEngine;

public class BattleCamera : MonoBehaviour
{
	public Camera ObjectCam;

	public Camera ParticleAlpha2D;

	public Camera ParticleCam;

	public Camera ParticleCam3D;

	public Camera mainCam;

	public Camera UI3DCam;

	public float ZSave;

	public float YSave;

	public Vector3 PosSave;

	private SmoothMove MainSmm;

	private void Start()
	{
		ZSave = 2.2f;
		YSave = 5.22f;
		PosSave = new Vector3(0f, YSave, ZSave);
		base.transform.position = new Vector3(0f, base.transform.position.y, 30f);
		MainSmm = GetComponent<SmoothMove>();
	}

	private void Update()
	{
		MainSmm.Move(PosSave);
	}
}
