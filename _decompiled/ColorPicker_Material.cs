using UnityEngine;

public class ColorPicker_Material : MonoBehaviour
{
	public Material targetSharedMaterial;

	public Texture2D colorPickerTexture;

	public int guiTextureX;

	public int guiTextureY;

	public int guiTextureWidth = 256;

	public int guiTextureHeight = 256;

	public void OnGUI()
	{
		GUIStyle label = GUI.skin.label;
		if (GUI.RepeatButton(new Rect(guiTextureX, guiTextureY, guiTextureWidth, guiTextureHeight), colorPickerTexture, label))
		{
			Vector2 mousePosition = Event.current.mousePosition;
			int x = (int)(mousePosition.x - (float)guiTextureX + 8f);
			int num = (int)(mousePosition.y - (float)guiTextureY + 8f);
			Color pixel = colorPickerTexture.GetPixel(x, colorPickerTexture.height - num);
			targetSharedMaterial.SetColor("_Tint", pixel);
		}
	}
}
