using UnityEngine;

namespace Dialogical;

public static class CustomGUIStyles
{
	private static GUIStyle _line;

	public static GUIStyle EditorLine => _line;

	static CustomGUIStyles()
	{
		_line = new GUIStyle("box");
		RectOffset border = _line.border;
		int top = (_line.border.bottom = 1);
		border.top = top;
		RectOffset margin = _line.margin;
		top = (_line.margin.bottom = 1);
		margin.top = top;
		RectOffset padding = _line.padding;
		top = (_line.padding.bottom = 1);
		padding.top = top;
	}
}
