using UnityEngine;

namespace ChronoArkMod.ModEditor;

public abstract class ListEditorElement : MonoBehaviour
{
	internal ListEditorV2 Main;

	public abstract void RefreshUI();

	public virtual void Delete()
	{
		Object.Destroy(base.gameObject);
		Main.elements.Remove(this);
		Main.onValueChange?.Invoke();
	}
}
public abstract class ListEditorElement<T> : ListEditorElement
{
	internal T Value;

	public void Set(T value)
	{
		Value = value;
		RefreshUI();
		Main.onValueChange?.Invoke();
	}
}
