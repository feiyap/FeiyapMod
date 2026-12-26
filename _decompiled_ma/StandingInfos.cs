using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "StandingInfos", menuName = "ChronoArk/스탠딩 정보")]
public class StandingInfos : ScriptableObject
{
	[SerializeField]
	public List<StandingInfo> Infos = new List<StandingInfo>();
}
