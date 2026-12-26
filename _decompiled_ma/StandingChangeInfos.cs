using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "StandingChangeInfos", menuName = "ChronoArk/스탠딩 변경 정보")]
public class StandingChangeInfos : ScriptableObject
{
	[SerializeField]
	public List<StandingChangeInfo> Infos = new List<StandingChangeInfo>();
}
