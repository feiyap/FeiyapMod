using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonSlice : MonoBehaviour
{
	public RectTransform Face;

	public Image FaceBar;

	public Image Window;

	public TextMeshProUGUI SkillName;

	public Image SkillImage;

	public Image MPIcon;

	public TextMeshProUGUI Mp;

	public bool Left;

	private float zAngle;

	public void Init(SkillButton s)
	{
		ChildClear.Clear(Face);
		Object.Instantiate(s.Face.GetChild(0).gameObject, Face);
		FaceBar = s.FaceLine;
		SkillName.text = s.Name.text;
		SkillName.color = s.Name.color;
		SkillName.fontSharedMaterial = s.Name.fontSharedMaterial;
		SkillImage = s.SkillImage;
		MPIcon = s.MPIcon;
		Mp = s.MP;
		zAngle = 90f;
		if (Left)
		{
			zAngle = -90f;
		}
	}

	public void Play()
	{
		base.transform.DORotate(new Vector3(0f, 0f, zAngle), 3f).SetRelative(isRelative: true);
		base.transform.DOLocalMoveY(-300f, 1.3f).SetRelative(isRelative: true);
		GetComponent<CanvasGroup>().DOFade(0f, 1.1f);
	}
}
