using UnityEngine;

public class BarrierIcon : MonoBehaviour
{
	private void Start()
	{
		GetComponent<Animator>().SetTrigger("On");
	}
}
