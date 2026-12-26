using Spine.Unity;
using UnityEngine;

public class DialogueMoveCharacter : MonoBehaviour
{
	[HideInInspector]
	public SkeletonAnimation MainSpine;

	private void Start()
	{
		try
		{
			MainSpine = GetComponentInChildren<SkeletonAnimation>();
		}
		catch
		{
			Debug.Log("DialogueMoveCharacter 오류, 스캘래톤 애니메이션 컴포넌트가 없음.");
		}
	}

	private void Update()
	{
	}
}
