using UnityEngine;

public class FinalBossBattleMap : MonoBehaviour
{
	public Vector4 Vec4;

	public Material MainMat;

	private void Start()
	{
		Vec4 = new Vector4(685f, -73f, -4.9f);
	}

	private void Update()
	{
		MainMat.SetVector("_Rotation", Vec4);
		Vec4.x += 0.006f;
	}
}
