using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BuffEffect : MonoBehaviour
{
	public UnityEvent OnEvent;

	public UnityEvent OffEvent;

	public int Layer;

	public bool Head;

	public bool Center;

	public bool Floor;

	public SpriteRenderer MainSprite;

	private MonoBehaviour fx;

	public List<ParticleSystem> MainParticles;

	public void PlayAudio(AudioClip Clip)
	{
		GetComponent<AudioSource>().clip = Clip;
		GetComponent<AudioSource>().Play();
	}

	public void FXFrozen()
	{
		EnemyShader component = MainSprite.gameObject.GetComponent<EnemyShader>();
		if (component != null)
		{
			component.OtherEffect = true;
		}
		fx = MainSprite.gameObject.AddComponent<_2dxFX_Frozen>();
		(fx as _2dxFX_Frozen)._Value1 = 1f;
	}

	public void FXEnd()
	{
		Object.Destroy(fx);
		MainSprite.GetComponent<EnemyShader>().init();
	}
}
