using System;
using UnityEngine;

public class WaveEffect : MonoBehaviour
{
	public float waveSpeed = 1f;

	public float waveHeight = 0.5f;

	public float zMovementSpeed = 0.1f;

	public float zMovementRange = 2f;

	public float randomZFactor = 0.3f;

	private Vector3[] baseVertices;

	private Mesh mesh;

	private float initialZ;

	private void Start()
	{
		mesh = GetComponent<MeshFilter>().mesh;
		baseVertices = mesh.vertices;
		initialZ = base.transform.position.z;
	}

	private void Update()
	{
		float num = Mathf.Sin(Time.time * zMovementSpeed) * zMovementRange;
		base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, initialZ + num);
		Vector3[] array = new Vector3[baseVertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = baseVertices[i];
			float num2 = Mathf.Sin((Time.time * waveSpeed + baseVertices[i].x) * (float)Math.PI) * waveHeight;
			vector.y = baseVertices[i].y + num2;
			array[i] = vector;
		}
		mesh.vertices = array;
		mesh.RecalculateNormals();
	}
}
