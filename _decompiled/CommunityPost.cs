using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommunityPost : MonoBehaviour
{
	private struct TempData
	{
		public string Title;

		public string Writer;

		public string Desc;
	}

	public TextMeshProUGUI Title;

	public TextMeshProUGUI Writer;

	public TextMeshProUGUI Desc;

	public bool IsTW;

	public List<TextMeshProUGUI> Reple_Writers;

	public List<TextMeshProUGUI> Reple_Comments;

	private void Init()
	{
		CommunityInfo[] array = Resources.LoadAll<CommunityInfo>("CommunityPosts");
		foreach (CommunityInfo communityInfo in array)
		{
			TempData tempData = default(TempData);
			if (base.name.Contains(communityInfo.name))
			{
				if (!IsTW)
				{
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", communityInfo.name + "_Title"), ref tempData.Title);
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", communityInfo.name + "_Writer"), ref tempData.Writer);
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", communityInfo.name + "_Desc"), ref tempData.Desc);
					Title.text = tempData.Title;
					Writer.text = tempData.Writer;
					Desc.text = tempData.Desc;
				}
				for (int j = 0; j < communityInfo.Comment.Count; j++)
				{
					string LocalizeText = "";
					string LocalizeText2 = "";
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", communityInfo.name + "_CommentWriter" + j), ref LocalizeText);
					LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", communityInfo.name + "_CommentDesc" + j), ref LocalizeText2);
					Reple_Writers[j].text = LocalizeText;
					Reple_Comments[j].text = LocalizeText2;
				}
			}
		}
	}

	private void Start()
	{
		Init();
	}
}
