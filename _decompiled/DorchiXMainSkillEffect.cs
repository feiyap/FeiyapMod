using UnityEngine;

public class DorchiXMainSkillEffect : MonoBehaviour
{
	public ParticleSystem Leaves;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void LeavesStop()
	{
		Leaves.Pause(withChildren: true);
	}

	public void LeavesDelete()
	{
		Leaves.gameObject.SetActive(value: false);
	}
}
