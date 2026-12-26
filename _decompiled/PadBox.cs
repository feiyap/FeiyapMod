using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PadBox : MonoBehaviour
{
	private RectTransform rt;

	public Image image;

	public Image ItemImage;

	public ItemObject ItemData;

	private void Start()
	{
		rt = GetComponent<RectTransform>();
		image = GetComponent<Image>();
	}

	private void FixedUpdate()
	{
		rt.localScale = Vector3.one;
		rt.rotation = Quaternion.Euler(0f, 0f, 0f);
		ItemImage.gameObject.SetActive(GamepadManager.ItemMoveOn);
		if (!GamepadManager.ItemMoveOn)
		{
			ItemImage.sprite = null;
			ItemData = null;
		}
		if (GamepadManager.Get() != null)
		{
			image.color = new Color(1f, 1f, 1f, GamepadManager.Get().UseBox ? 1 : 0);
		}
	}

	public void Move(Vector2 pos, Vector2 size)
	{
		if (rt == null)
		{
			rt = GetComponent<RectTransform>();
		}
		rt.DOAnchorPos(pos, 0.1f);
		rt.DOSizeDelta(size, 0.1f);
	}

	public void Move(Transform Parent, bool size = false, Vector3 pos = default(Vector3))
	{
		if (!(Parent == null))
		{
			if (rt == null)
			{
				rt = GetComponent<RectTransform>();
			}
			rt.SetParent(Parent);
			rt.DOAnchorPos3D(pos, 0.1f).OnComplete(delegate
			{
				image.color = new Color(1f, 1f, 1f, 1f);
			});
			if (size)
			{
				rt.DOSizeDelta(Parent.GetComponent<RectTransform>().sizeDelta, 0.1f);
			}
		}
	}

	public void Move(Transform Parent, Vector2 size, Vector3 pos = default(Vector3))
	{
		if (!(Parent == null))
		{
			if (rt == null)
			{
				rt = GetComponent<RectTransform>();
			}
			rt.SetParent(Parent);
			rt.DOAnchorPos3D(pos, 0.1f).OnComplete(delegate
			{
				image.color = new Color(1f, 1f, 1f, 1f);
			});
			rt.DOSizeDelta(size, 0.1f);
		}
	}

	public void MoveForce(Transform Parent, bool size = false, Vector3 pos = default(Vector3))
	{
		if (!(Parent == null))
		{
			if (rt == null)
			{
				rt = GetComponent<RectTransform>();
			}
			rt.SetParent(Parent);
			rt.anchoredPosition = pos;
			if (size)
			{
				rt.DOSizeDelta(Parent.GetComponent<RectTransform>().sizeDelta, 0.1f);
			}
		}
	}

	public void MoveForce(Transform Parent, Vector2 size, Vector3 pos = default(Vector3))
	{
		if (!(Parent == null))
		{
			if (rt == null)
			{
				rt = GetComponent<RectTransform>();
			}
			rt.SetParent(Parent);
			rt.anchoredPosition = pos;
			rt.DOSizeDelta(size, 0.1f);
		}
	}

	private void OnDestroy()
	{
		if (GamepadManager.ItemMoveOn)
		{
			GamepadManager.inst.ItemActReset();
		}
	}
}
