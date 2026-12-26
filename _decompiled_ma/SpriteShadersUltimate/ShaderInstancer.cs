using UnityEngine;
using UnityEngine.UI;

namespace SpriteShadersUltimate;

public class ShaderInstancer : MonoBehaviour
{
	private void Awake()
	{
		Renderer component = GetComponent<Renderer>();
		if (component != null)
		{
			component.material = component.material;
			return;
		}
		Graphic component2 = GetComponent<Graphic>();
		if (component2.material != null)
		{
			component2.material = Object.Instantiate(component2.material);
		}
	}
}
