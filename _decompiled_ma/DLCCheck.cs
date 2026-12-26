using UnityEngine;

public class DLCCheck : MonoBehaviour
{
	public CharacterSkinData.ESkinType skinType;

	private void Awake()
	{
		uint dlcKey = 0u;
		switch (skinType)
		{
		case CharacterSkinData.ESkinType.Swim:
			dlcKey = 2780000u;
			break;
		case CharacterSkinData.ESkinType.Casino:
			dlcKey = 3193720u;
			break;
		}
		if (CharacterSkinData.SteamDLCCheck(dlcKey))
		{
			return;
		}
		foreach (Transform item in base.transform)
		{
			if (!(item.name == base.transform.name))
			{
				item.gameObject.SetActive(value: false);
			}
		}
		EffectView.SimpleTextout(Vector2.zero, "Can not be load DLC Content.", Localposition: true, 1f, UI3d: false, 0.5f);
	}
}
