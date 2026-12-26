using UnityEngine;

public class Shake : MonoBehaviour
{
	private Vector3 shake;

	private int ShakeEnable_i;

	private Vector3 SaveShake;

	private float SaveTime;

	public Vector2 StartAmount;

	public float StartDelay;

	public bool is3D;

	public bool IsToggle;

	private void Start()
	{
		SaveShake = Vector3.zero;
		ShakeEndbled(StartAmount.x, StartAmount.y, StartDelay);
	}

	private void FixedUpdate()
	{
	}

	public void Update()
	{
		ShakeUpdate();
	}

	private void ShakeUpdate()
	{
		if (ShakeEnable_i > 0 || IsToggle)
		{
			base.transform.position -= SaveShake;
			shake.x -= SaveTime;
			shake.y -= SaveTime;
			if (is3D)
			{
				shake.z -= SaveTime;
			}
			if (shake.y < 1f)
			{
				shake.y = 1f;
			}
			if (shake.x < 1f)
			{
				shake.x = 1f;
			}
			if (is3D && shake.z < 1f)
			{
				shake.z = 1f;
			}
			ShakeEnable_i--;
			SaveShake.x = Random.Range((int)(0f - shake.x), (int)shake.x);
			SaveShake.y = Random.Range((int)(0f - shake.y), (int)shake.y);
			if (is3D)
			{
				SaveShake.z = Random.Range((int)(0f - shake.z), (int)shake.z);
			}
			SaveShake /= 30f;
			base.transform.position += SaveShake;
		}
	}

	public void Stop()
	{
		ShakeEnable_i = 0;
		IsToggle = false;
	}

	public void ShakeEndbled(float MaxX, float MaxY, int delay)
	{
		shake.z = 0f;
		ShakeEnable_i = delay;
		shake.x = MaxX;
		if (is3D)
		{
			shake.z = MaxY;
		}
		else
		{
			shake.y = MaxY;
		}
		SaveTime = MaxX / (float)ShakeEnable_i;
	}

	public void ShakeEndbled(float MaxX, float MaxY, float delaytime)
	{
		shake.z = 0f;
		ShakeEnable_i = (int)(delaytime * 60f);
		shake.x = MaxX;
		if (is3D)
		{
			shake.z = MaxY;
		}
		else
		{
			shake.y = MaxY;
		}
		SaveTime = MaxX / (float)ShakeEnable_i;
	}

	public void ShakeEndbled(float MaxX, float MaxY)
	{
		shake.z = 0f;
		IsToggle = true;
		shake.x = MaxX;
		if (is3D)
		{
			shake.z = MaxY;
		}
		else
		{
			shake.y = MaxY;
		}
		SaveTime = 0f;
	}
}
