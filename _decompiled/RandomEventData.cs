using UnityEngine;

[CreateAssetMenu(fileName = "RandomEventdata", menuName = "ChronoArk/랜덤 이벤트")]
public class RandomEventData : ScriptableObject
{
	[SerializeField]
	public string Name;

	[SerializeField]
	public string Desc;

	[SerializeField]
	public bool DisableBack;

	[SerializeField]
	[Range(0f, 4f)]
	public int ButtonNum;

	[SerializeField]
	public int UseInventorySlot;
}
