using UnityEngine;

public class UI_MiniGame_Dart : UI
{
	public RectTransform Target;

	private bool flag;

	private bool end;

	private float speed;

	public override void Start()
	{
		base.Start();
		flag = true;
		end = true;
		speed = 400f * Time.deltaTime;
	}

	public void Update()
	{
		if (flag && !end)
		{
			Target.Rotate(0f, 0f, speed);
		}
		else if (!flag && !end)
		{
			if (speed <= 0f)
			{
				speed = 0f;
				Start();
			}
			else
			{
				Target.Rotate(0f, 0f, speed);
				speed -= Time.deltaTime * 2.5f;
			}
		}
	}

	public void SetFlag(bool b)
	{
		end = false;
		flag = b;
	}

	public void ShootDart()
	{
		if (flag)
		{
			flag = false;
			GameObject obj = Object.Instantiate((GameObject)Resources.Load("Particle/Johan/TestDart"), base.transform);
			obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(Target.anchoredPosition.x + 100f, Target.anchoredPosition.y + 200f);
			obj.transform.SetParent(Target.transform);
			Reward();
		}
	}

	private void Reward()
	{
		float num = CalculAngle();
		if ((!(0f <= num) || !(num < 12f)) && 290f <= num)
		{
			_ = 360f;
		}
		if (12f <= num)
		{
			_ = 58f;
		}
		if (58f <= num)
		{
			_ = 142f;
		}
		if (142f <= num)
		{
			_ = 194f;
		}
		if (194f <= num)
		{
			_ = 290f;
		}
	}

	private float CalculAngle()
	{
		float num = Target.localEulerAngles.z;
		do
		{
			if (num < 0f)
			{
				num += 360f;
			}
			if (num > 360f)
			{
				num %= 360f;
			}
		}
		while (!(0f <= num) || !(num <= 360f));
		return num;
	}
}
