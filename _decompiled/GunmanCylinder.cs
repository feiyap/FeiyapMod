using DarkTonic.MasterAudio;
using UnityEngine;

public class GunmanCylinder : MonoBehaviour
{
	public ParticleSystem Particle1;

	public ParticleSystem Particle2;

	public GameObject Particle3;

	public Transform Holder;

	public void particle1on()
	{
		Particle1.Emit(15);
		MasterAudio.PlaySound("Gunbullat");
	}

	public void particle2on()
	{
		Particle2.Emit(30);
		MasterAudio.PlaySound("Gunbullat");
	}
}
