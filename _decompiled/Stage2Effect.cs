using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Stage2Effect : FieldEffect
{
	public Transform LeafsEffect;

	private void Start()
	{
	}

	private void Update()
	{
		LeafsEffect.transform.position = FieldSystem.instance.Player.transform.position;
		if (SceneManager.GetActiveScene().name == "Battle")
		{
			LeafsEffect.gameObject.SetActive(value: false);
		}
		else
		{
			LeafsEffect.gameObject.SetActive(value: true);
		}
	}

	public override void EffectSet()
	{
		base.EffectSet();
		LeafsEffect.SetParent(StageSystem.instance.StageMapObject.transform);
	}

	public override void teleport()
	{
		base.teleport();
		StartCoroutine(Tele());
	}

	public IEnumerator Tele()
	{
		yield return new WaitForFixedUpdate();
		LeafsEffect.GetComponent<ParticleSystem>().Stop();
		yield return new WaitForFixedUpdate();
		LeafsEffect.GetComponent<ParticleSystem>().Play();
	}
}
