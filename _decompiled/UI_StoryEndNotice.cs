using TMPro;
using UnityEngine.UI;

public class UI_StoryEndNotice : UI
{
	public TextMeshProUGUI MyText;

	public Image MyButtonImage;

	public void Init(string s, bool DestroyGlitch = false)
	{
		MyText.text = s;
		if (DestroyGlitch)
		{
			MyButtonImage.material = null;
		}
	}
}
