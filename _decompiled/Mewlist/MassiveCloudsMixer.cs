using UnityEngine;

namespace Mewlist;

public class MassiveCloudsMixer
{
	private MassiveCloudsMaterial material = new MassiveCloudsMaterial();

	private MassiveCloudsProfile from;

	private MassiveCloudsProfile target;

	private bool lerp;

	private float mix = 1f;

	private float duration = 1f;

	public MassiveCloudsMaterial Material => material;

	public MassiveCloudsProfile CurrentProfile
	{
		get
		{
			if (lerp)
			{
				return target;
			}
			if (!(mix < 0.5f))
			{
				return target;
			}
			return from;
		}
	}

	public MassiveCloudsParameter CurrentParameter
	{
		get
		{
			if (lerp)
			{
				return target.Lerp(from, mix);
			}
			return CurrentProfile.Parameter;
		}
	}

	private float Density
	{
		get
		{
			if (lerp)
			{
				return 1f;
			}
			return Mathf.Pow(2f * Mathf.Abs(mix - 0.5f), 0.3f);
		}
	}

	public void ChangeTo(MassiveCloudsProfile profile, bool lerp)
	{
		bool flag = from == null && target == null;
		if (target != profile)
		{
			from = target;
			target = profile;
			mix = 0f;
			this.lerp = lerp;
			if (!Application.isPlaying || flag)
			{
				mix = 1f;
			}
			material.SetProfile(CurrentProfile);
			material.SetFade(Density);
		}
	}

	public void SetParameter(MassiveCloudsParameter parameter)
	{
		material.SetParameter(parameter);
	}

	public void SetDuration(float t)
	{
		duration = t;
	}

	public void Update()
	{
		if (!(mix >= 1f))
		{
			mix = Mathf.Min(1f, mix + Time.deltaTime / duration);
			material.SetProfile(CurrentProfile);
			if (CurrentProfile != null)
			{
				material.SetParameter(CurrentParameter);
			}
			material.SetFade(Density);
		}
	}
}
