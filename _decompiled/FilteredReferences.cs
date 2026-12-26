using UnityEngine;
using UnityEngine.AddressableAssets;

[SerializeField]
public class FilteredReferences : MonoBehaviour
{
	public class AssetReferenceMySprite : AssetReferenceT<Sprite>
	{
		public AssetReferenceMySprite(string guid)
			: base(guid)
		{
		}
	}

	public AssetReferenceMySprite spriteRef;

	private void Start()
	{
	}
}
