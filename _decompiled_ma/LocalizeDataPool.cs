using UnityEngine;

[CreateAssetMenu(fileName = "LocalizeDataPool", menuName = "ChronoArk/로컬라이징풀")]
public class LocalizeDataPool : ScriptableObject
{
	[SerializeField]
	public MultiString[] Schemas;
}
