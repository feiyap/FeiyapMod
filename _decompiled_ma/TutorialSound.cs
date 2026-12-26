using DarkTonic.MasterAudio;
using UnityEngine;

public class TutorialSound : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void GrassDochiSound()
	{
		MasterAudio.PlaySound("GrassDochi_0");
	}

	public void Dochi3Sound()
	{
		MasterAudio.PlaySound("Dochi3");
	}

	public void Lian()
	{
		MasterAudio.PlaySound("LianPassive");
	}
}
