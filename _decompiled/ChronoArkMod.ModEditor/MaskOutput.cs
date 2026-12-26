using System;
using System.IO;
using System.Linq;
using ChronoArkMod.ModData;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class MaskOutput : MonoBehaviour
{
	public Image Mask;

	private int Width;

	private int Height;

	public Image Source;

	private bool[] CantDraw;

	public Texture2D MaskTexture;

	private void Start()
	{
		if (MaskTexture != null)
		{
			Color[] pixels = MaskTexture.GetPixels();
			CantDraw = pixels.Select((Color c) => (double)c.a < 0.1).ToArray();
			Width = MaskTexture.width;
			Height = MaskTexture.height;
		}
		else
		{
			Width = (int)Mask.rectTransform.rect.width;
			Height = (int)Mask.rectTransform.rect.height;
			CantDraw = new bool[Width * Height];
		}
	}

	public void LoadTexture()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			Source.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			Source.SetNativeSize();
		}
	}

	public void SaveTexture()
	{
		string text = ModEditorUtil.SaveImage("");
		if (!text.IsNullOrEmpty() && Source.sprite != null)
		{
			byte[] bytes = CreateMaskedImage().EncodeToPNG();
			File.WriteAllBytes(text, bytes);
		}
		GC.Collect();
	}

	public Texture2D CreateMaskedImage()
	{
		Texture2D texture2D = new Texture2D(Width, Height);
		Color[] array = new Color[Width * Height];
		Vector2 textureSize = new Vector2(Source.sprite.texture.width, Source.sprite.texture.height);
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				if (CantDraw[i + j * Width])
				{
					array[i + j * Width] = default(Color);
					continue;
				}
				Vector2 maskPixelPos = GetMaskPixelPos(new Vector2(i, j), new Vector2(Width, Height));
				Vector2 sourcePos = MaskPosToSourcePos(maskPixelPos);
				Vector2 sourcePixelPosInTexture = GetSourcePixelPosInTexture(sourcePos, textureSize);
				if (sourcePixelPosInTexture.x >= 0f && sourcePixelPosInTexture.x < textureSize.x && sourcePixelPosInTexture.y >= 0f && sourcePixelPosInTexture.y < textureSize.y)
				{
					array[i + j * Width] = Source.sprite.texture.GetPixelBilinear(sourcePixelPosInTexture.x / textureSize.x, sourcePixelPosInTexture.y / textureSize.y);
				}
				else
				{
					array[i + j * Width] = default(Color);
				}
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	public Vector2 GetMaskPixelPos(Vector2 PosInTexture, Vector2 TextureSize)
	{
		Rect pixelAdjustedRect = Mask.GetPixelAdjustedRect();
		return pixelAdjustedRect.position + PosInTexture / TextureSize * pixelAdjustedRect.size;
	}

	public Vector2 MaskPosToSourcePos(Vector2 MaskPos)
	{
		Vector2 vector = Mask.transform.TransformPoint(MaskPos);
		return Source.transform.InverseTransformPoint(vector);
	}

	public Vector2 GetSourcePixelPosInTexture(Vector2 SourcePos, Vector2 TextureSize)
	{
		Rect pixelAdjustedRect = Source.GetPixelAdjustedRect();
		return (SourcePos - pixelAdjustedRect.position) / pixelAdjustedRect.size * TextureSize;
	}
}
