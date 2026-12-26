using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonCapture : MonoBehaviour
{
	public GameObject RectObject;

	public Vector2 OffsetPos;

	public GameObject LeftParticleObj;

	public GameObject RightParticleObj;

	public Image left;

	public Image right;

	public IEnumerator Capture(Image left, Image right)
	{
		yield return new WaitForEndOfFrame();
		RectTransform component = RectObject.transform.GetComponent<RectTransform>();
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(GameObject.FindGameObjectWithTag("MainUICanvas").GetComponent<Canvas>().worldCamera, component.position);
		float x = vector.x;
		float y = vector.y;
		int num = (int)component.sizeDelta.x;
		int num2 = (int)component.sizeDelta.y;
		Rect source = new Rect(x - (float)(num / 2), y - (float)(num2 / 2), num / 2, num2);
		Texture2D texture2D = new Texture2D((int)source.width, (int)source.height);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		Material material = Object.Instantiate(left.material);
		Material material2 = Object.Instantiate(right.material);
		left.sprite = Misc.CreatSprite(texture2D);
		material.mainTexture = texture2D;
		left.GetComponent<ParticleSystemRenderer>().material = material;
		Rect source2 = new Rect(x, y - (float)(num2 / 2), num / 2, num2);
		Texture2D texture2D2 = new Texture2D((int)source2.width, (int)source2.height);
		texture2D2.ReadPixels(source2, 0, 0);
		texture2D2.Apply();
		right.sprite = Misc.CreatSprite(texture2D2);
		material2.mainTexture = texture2D2;
		right.GetComponent<ParticleSystemRenderer>().material = material2;
	}

	public void CutActive(Image left, Image right)
	{
		StartCoroutine(Co_Delay(left, right));
	}

	private IEnumerator Co_Delay(Image left, Image right)
	{
		left.gameObject.SetActive(value: true);
		right.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(2.5f);
		Object.DestroyImmediate(base.gameObject);
	}
}
