using UnityEngine;
using UnityEngine.PostProcessing;
using UnityStandardAssets.ImageEffects;

public class CameraOptionSetting : MonoBehaviour
{
	public DepthOfField DOF;

	public Antialiasing Anti;

	public BloomAndFlares MainBloom;

	public PostProcessingBehaviour postprocessing;

	public bool SetPostProcessing
	{
		set
		{
			postprocessing.enabled = value;
		}
	}

	public void Start()
	{
		if (SaveManager.NowData.GameOptions.Antialiasing)
		{
			if (Anti != null)
			{
				Anti.enabled = false;
			}
		}
		else if (Anti != null)
		{
			Anti.enabled = true;
		}
		if (SaveManager.NowData.GameOptions.DepthofField)
		{
			if (DOF != null)
			{
				DOF.enabled = false;
			}
		}
		else if (DOF != null)
		{
			DOF.enabled = true;
		}
	}

	private void Update()
	{
	}

	public void PostProcessingInput(PostProcessingProfile Profile)
	{
		postprocessing.profile = Profile;
		SetPostProcessing = true;
	}
}
