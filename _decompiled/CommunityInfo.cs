using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Posts", menuName = "ChronoArk/Posts")]
public class CommunityInfo : ScriptableObject
{
	[Serializable]
	public class Comments
	{
		public string CommentWriter;

		[TextArea]
		public string CommentDesc;
	}

	[SerializeField]
	public string Year;

	[SerializeField]
	public Record_TimelinePos TimelinePos;

	[SerializeField]
	public int TimelinePercent;

	[SerializeField]
	public Record_Character[] Characters;

	public string RecordTitle;

	public string RecordDesc;

	public string Title;

	public string Writer;

	[TextArea]
	public string Desc;

	public List<Comments> Comment;
}
