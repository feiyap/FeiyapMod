using System;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class HomingParticles : MonoBehaviour
{
	public Transform target;

	public float force = 10f;

	private ParticleSystem particleSystem;

	private ParticleSystem.Particle[] particles;

	private ParticleSystem.MainModule particleSystemMainModule;

	private void Start()
	{
		particleSystem = GetComponent<ParticleSystem>();
		particleSystemMainModule = particleSystem.main;
	}

	private void LateUpdate()
	{
		int maxParticles = particleSystemMainModule.maxParticles;
		if (particles == null || particles.Length < maxParticles)
		{
			particles = new ParticleSystem.Particle[maxParticles];
		}
		particleSystem.GetParticles(particles);
		float num = force * Time.deltaTime;
		Vector3 vector = particleSystemMainModule.simulationSpace switch
		{
			ParticleSystemSimulationSpace.Local => base.transform.InverseTransformPoint(target.position), 
			ParticleSystemSimulationSpace.Custom => particleSystemMainModule.customSimulationSpace.InverseTransformPoint(target.position), 
			ParticleSystemSimulationSpace.World => target.position, 
			_ => throw new NotSupportedException($"Unsupported simulation space '{Enum.GetName(typeof(ParticleSystemSimulationSpace), particleSystemMainModule.simulationSpace)}'."), 
		};
		int particleCount = particleSystem.particleCount;
		for (int i = 0; i < particleCount; i++)
		{
			Vector3 vector2 = Vector3.Normalize(vector - particles[i].position) * num;
			particles[i].velocity += vector2;
		}
		particleSystem.SetParticles(particles, particleCount);
	}
}
