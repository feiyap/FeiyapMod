using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpriteShadersUltimate;

public class DemoAllShaders : MonoBehaviour
{
	[Serializable]
	public class DemoNormalMapping
	{
		public Sprite sourceSprite;

		public Texture targetNormal;
	}

	public static DemoAllShaders c;

	[Header("Normal Mapping:")]
	public List<DemoNormalMapping> normalMappings;

	private Dictionary<Sprite, Texture> normalDictionary;

	private List<SpriteRenderer> groundSprites;

	private Transform shadersParent;

	private List<SpriteRenderer> sprites;

	private Slider fadeSlider;

	private Slider radiusSlider;

	private Graphic[] typeButtons;

	private Transform currentShaderParent;

	private string lastPath;

	private string currentCategory;

	private string currentShader;

	private string currentType;

	private void Awake()
	{
		c = this;
		shadersParent = GameObject.Find("All Shaders").transform;
		fadeSlider = base.transform.Find("Fade/Slider").GetComponent<Slider>();
		radiusSlider = base.transform.Find("Radius/Slider").GetComponent<Slider>();
		typeButtons = new Graphic[2]
		{
			base.transform.Find("Standard").GetComponent<Graphic>(),
			base.transform.Find("Lit").GetComponent<Graphic>()
		};
		normalDictionary = new Dictionary<Sprite, Texture>();
		foreach (DemoNormalMapping normalMapping in normalMappings)
		{
			normalDictionary.Add(normalMapping.sourceSprite, normalMapping.targetNormal);
		}
	}

	private void Start()
	{
		groundSprites = new List<SpriteRenderer>();
		Transform transform = GameObject.Find("Environment/Ground").transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			SpriteRenderer component = transform.GetChild(i).GetComponent<SpriteRenderer>();
			if (component != null)
			{
				groundSprites.Add(component);
			}
		}
		int num = 0;
		GameObject gameObject = base.transform.Find("Categories/Blank").gameObject;
		for (int j = 0; j < shadersParent.childCount; j++)
		{
			Transform child = shadersParent.GetChild(j);
			int childCount = child.childCount;
			if (child.name != "Uber")
			{
				num += childCount;
			}
			string text = child.name;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			gameObject2.name = text;
			gameObject2.GetComponent<Text>().text = text + "<size=18><color=#5555> (" + childCount + ")</color></size>";
			gameObject2.GetComponent<DemoShaderButton>().category = text;
			gameObject2.GetComponent<DemoShaderButton>().Invoke("StartFadeIn", 0.02f);
			gameObject2.transform.SetParent(gameObject.transform.parent, worldPositionStays: true);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.GetComponent<RectTransform>().anchoredPosition = new Vector2(40f, -38f * (float)j);
			gameObject2.SetActive(value: true);
		}
		base.transform.Find("Shader Count").GetComponent<Text>().text = num + " Shaders";
		SelectShader("Color", "Strong Tint");
		SwitchShaders("Standard");
	}

	private void Update()
	{
		UpdateTypeButtons();
	}

	public void UpdateRadius()
	{
		SetRadius(radiusSlider.value);
	}

	public void SetRadius(float amount)
	{
		bool flag = false;
		if (currentShader == "Burn")
		{
			amount = 2.5f + amount * 4.3f;
		}
		else if (currentShader == "Ink Spread")
		{
			amount = 0.5f + amount * 5.5f;
		}
		radiusSlider.transform.parent.Find("Hide").gameObject.SetActive(!flag);
	}

	public void UpdateFade()
	{
		SetFade(fadeSlider.value);
	}

	public void SetFade(float amount)
	{
		bool flag = false;
		if (currentCategory == "Fading")
		{
			if (currentShader.StartsWith("Source"))
			{
				amount *= 5f;
			}
			if (currentShader == "Halftone")
			{
				amount = 5f + amount * 18f;
			}
			if (currentShader.StartsWith("Directional"))
			{
				amount = -2f + amount * 6f;
			}
		}
		fadeSlider.transform.parent.Find("Hide").gameObject.SetActive(!flag);
	}

	private void UpdateTypeButtons()
	{
		Graphic[] array = typeButtons;
		foreach (Graphic graphic in array)
		{
			if (currentType == graphic.name)
			{
				graphic.color = new Color(1f, 1f, 1f, Mathf.Lerp(graphic.color.a, 1f, Time.deltaTime * 5f));
				graphic.transform.localScale = Vector3.Lerp(graphic.transform.localScale, Vector3.one * 1.07f, Time.deltaTime * 5f);
			}
			else
			{
				graphic.color = new Color(1f, 1f, 1f, Mathf.Lerp(graphic.color.a, 0.3f, Time.deltaTime * 5f));
				graphic.transform.localScale = Vector3.Lerp(graphic.transform.localScale, Vector3.one, Time.deltaTime * 5f);
			}
		}
	}

	public string GetCurrentType()
	{
		return currentType;
	}

	public string GetCurrentCategory()
	{
		return currentCategory;
	}

	public string GetCurrentShader()
	{
		return currentShader;
	}

	public void SelectShader(string category, string shader)
	{
		Transform transform = base.transform.Find("Shaders");
		if (category != "" && currentCategory != category)
		{
			float num = 0f;
			float num2 = 0.012f;
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.gameObject.activeSelf)
				{
					child.GetComponent<DemoShaderButton>().Invoke("FadeAway", num);
					num += num2;
				}
			}
			currentCategory = category;
			num = 0.05f;
			Transform transform2 = shadersParent.Find(category);
			GameObject gameObject = transform.Find("Blank").gameObject;
			for (int j = 0; j < transform2.childCount; j++)
			{
				string text = transform2.GetChild(j).name;
				GameObject obj = UnityEngine.Object.Instantiate(gameObject);
				obj.name = text;
				obj.GetComponent<Text>().text = text;
				obj.GetComponent<DemoShaderButton>().shader = text;
				obj.transform.SetParent(gameObject.transform.parent, worldPositionStays: true);
				obj.transform.localScale = Vector3.one;
				obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -27f * (float)j);
				obj.SetActive(value: true);
				obj.GetComponent<DemoShaderButton>().Invoke("StartFadeIn", num);
				num += num2;
			}
		}
		if (shader != "")
		{
			currentShader = shader;
			lastPath = currentCategory + "/" + shader;
		}
		if (!(shader != ""))
		{
			return;
		}
		for (int k = 0; k < shadersParent.childCount; k++)
		{
			Transform child2 = shadersParent.GetChild(k);
			if (child2.name == currentCategory)
			{
				child2.gameObject.SetActive(value: true);
				for (int l = 0; l < child2.childCount; l++)
				{
					Transform child3 = child2.GetChild(l);
					if (child3.name == shader)
					{
						child3.gameObject.SetActive(value: true);
						currentShaderParent = child3;
						string text2 = shader;
						if (text2.StartsWith("Example"))
						{
							text2 = "Uber";
						}
						sprites = new List<SpriteRenderer>();
						SpriteRenderer[] componentsInChildren = child3.GetComponentsInChildren<SpriteRenderer>();
						foreach (SpriteRenderer spriteRenderer in componentsInChildren)
						{
							if (spriteRenderer.material.shader.name.Contains(text2))
							{
								sprites.Add(spriteRenderer);
							}
						}
						foreach (SpriteRenderer sprite in sprites)
						{
							SwitchMaterial(sprite, currentType);
						}
					}
					else
					{
						child3.gameObject.SetActive(value: false);
					}
				}
			}
			else
			{
				child2.gameObject.SetActive(value: false);
			}
		}
		float num3 = 1f;
		if (currentCategory == "Fading")
		{
			num3 = 0.5f;
		}
		SetFade(num3);
		SetRadius(0.5f);
		radiusSlider.value = 0.5f;
		fadeSlider.value = num3;
	}

	public void SwitchShaders(string newType)
	{
		currentType = newType;
		foreach (SpriteRenderer groundSprite in groundSprites)
		{
			SwitchMaterial(groundSprite, newType);
		}
		SpriteRenderer[] componentsInChildren = shadersParent.Find(lastPath).GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer sr in componentsInChildren)
		{
			SwitchMaterial(sr, newType);
		}
		ParticleSystem[] componentsInChildren2 = shadersParent.Find(lastPath).GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren2)
		{
			SwitchMaterial(particleSystem.GetComponent<ParticleSystemRenderer>(), newType);
		}
	}

	public void SwitchMaterial(Renderer sr, string newType)
	{
		if (sr == null)
		{
			return;
		}
		string text = sr.material.shader.name;
		if (!text.StartsWith("Sprite Shaders Ultimate"))
		{
			return;
		}
		string[] array = text.Split('/');
		if (array.Length < 3)
		{
			return;
		}
		string text2 = array[^2] + "/" + array[^1];
		Shader shader = null;
		if (text2.StartsWith("Uber"))
		{
			if (newType == "Standard")
			{
				shader = Shader.Find("Sprite Shaders Ultimate/Uber/Standard Uber");
			}
			else if (newType == "Lit")
			{
				shader = Shader.Find("Sprite Shaders Ultimate/Uber/URP Lit Uber");
			}
		}
		else
		{
			text2 = text2.Replace(" URP", "").Replace(" Lit", "");
			if (newType == "Standard")
			{
				shader = Shader.Find("Sprite Shaders Ultimate/Standard/" + text2);
			}
			else if (newType == "Lit")
			{
				shader = Shader.Find("Sprite Shaders Ultimate/URP Lit/" + text2 + " Lit");
			}
		}
		if (!(shader != null))
		{
			return;
		}
		sr.material.shader = shader;
		if (newType == "Lit")
		{
			sr.material.SetFloat("_NormalIntensity", 0.5f);
			SpriteRenderer component = sr.GetComponent<SpriteRenderer>();
			if (component != null && normalDictionary.ContainsKey(component.sprite))
			{
				sr.material.SetTexture("_NormalMap", normalDictionary[component.sprite]);
			}
		}
	}
}
