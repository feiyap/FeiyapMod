using System;
using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using Steamworks;

namespace ChronoArkMod;

public static class SteamWorkShop
{
	public static AppId_t _appId = (AppId_t)1188930u;

	public static void CreateItem(string path, ModInfo modInfo, EWorkshopFileType fileType, ERemoteStoragePublishedFileVisibility visibility, string changeNote, ConfirmUI show)
	{
		SteamAPICall_t hAPICall = SteamUGC.CreateItem(_appId, fileType);
		CallResult<CreateItemResult_t>.Create().Set(hAPICall, delegate(CreateItemResult_t result, bool failed)
		{
			if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
			{
				string text = "You need to accept the Steam Workshop legal agreement for this game before you can upload items!";
				show.Init("Fail to Upload", modInfo.Title + "\n" + text, null);
			}
			else if (result.m_eResult == EResult.k_EResultOK)
			{
				modInfo.WorkShopId = result.m_nPublishedFileId.m_PublishedFileId.ToString();
				modInfo.SaveWorkShopId();
				UploadItemUpdate(path, modInfo, fileType, visibility, changeNote, show, AfterCreate: true);
			}
		});
	}

	public static void UploadItemUpdate(string path, ModInfo modInfo, EWorkshopFileType fileType, ERemoteStoragePublishedFileVisibility visibility, string changeNote, ConfirmUI show, bool AfterCreate = false)
	{
		PublishedFileId_t publishedFileId_t = new PublishedFileId_t(Convert.ToUInt64(modInfo.WorkShopId));
		UGCUpdateHandle_t uGCUpdateHandle_t = SteamUGC.StartItemUpdate(_appId, publishedFileId_t);
		if (modInfo.OnlyUploadFiles && !AfterCreate)
		{
			if (!SteamUGC.SetItemContent(uGCUpdateHandle_t, path))
			{
				show.Init("Fail to Upload " + modInfo.Title, "Fail to set content at " + path, null);
			}
			else
			{
				SubmitUpdate(uGCUpdateHandle_t, modInfo, changeNote, show);
			}
			return;
		}
		if (!SteamUGC.SetItemTitle(uGCUpdateHandle_t, modInfo.Title))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set title " + modInfo.Title, null);
			return;
		}
		if (!SteamUGC.SetItemDescription(uGCUpdateHandle_t, modInfo.Description))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set description " + modInfo.Description, null);
			return;
		}
		if (!SteamUGC.SetItemContent(uGCUpdateHandle_t, path))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set content at " + path, null);
			return;
		}
		if (!SteamUGC.SetItemTags(uGCUpdateHandle_t, modInfo.TagList))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set tags of count " + modInfo.TagList.Count, null);
			return;
		}
		if (!SteamUGC.SetItemVisibility(uGCUpdateHandle_t, visibility))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set visibility " + visibility, null);
			return;
		}
		if (string.IsNullOrEmpty(modInfo.Cover))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Empty cover path", null);
			return;
		}
		string text = Path.Combine(path, modInfo.Cover);
		if (!File.Exists(text))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Cover at [" + text + "] does not exsits", null);
			return;
		}
		if (!SteamUGC.SetItemPreview(uGCUpdateHandle_t, text))
		{
			show.Init("Fail to Upload " + modInfo.Title, "Fail to set cover at [" + text + "]", null);
			return;
		}
		foreach (string dependency in modInfo.Dependencies)
		{
			if (ModManager.AllModIDs.Contains(dependency))
			{
				string workShopId = ModManager.getModInfo(dependency).WorkShopId;
				if (!workShopId.IsNullOrEmpty())
				{
					SteamUGC.AddDependency(publishedFileId_t, new PublishedFileId_t(Convert.ToUInt64(workShopId)));
				}
			}
		}
		SubmitUpdate(uGCUpdateHandle_t, modInfo, changeNote, show);
	}

	private static bool IsItemStateActive(EItemState currItemState, EItemState checkingState)
	{
		return checkingState == (currItemState & checkingState);
	}

	public static void CheckModNeedUpdate(ConfirmUI show)
	{
		List<string> list = new List<string>();
		if (SteamManager.Initialized)
		{
			uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
			PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
			SteamUGC.GetSubscribedItems(array, numSubscribedItems);
			for (uint num = 0u; num < array.Length; num++)
			{
				PublishedFileId_t nPublishedFileID = array[num];
				EItemState itemState = (EItemState)SteamUGC.GetItemState(nPublishedFileID);
				string text = "";
				string text2 = "";
				foreach (ModInfo allMod in ModManager.AllMods)
				{
					if (allMod.WorkShopId == nPublishedFileID.ToString())
					{
						text = allMod.id;
						break;
					}
				}
				if (IsItemStateActive(itemState, EItemState.k_EItemStateNeedsUpdate))
				{
					list.Add(text2 + "(" + text + ")");
				}
			}
		}
		if (list.Count > 0)
		{
			show.Init("New versions of these Mods!", string.Join("\n", list), null);
		}
	}

	public static void SubmitUpdate(UGCUpdateHandle_t ugcupdateHandle_t, ModInfo modInfo, string changeNote, ConfirmUI show)
	{
		CallResult<SubmitItemUpdateResult_t>.Create().Set(SteamUGC.SubmitItemUpdate(ugcupdateHandle_t, changeNote), delegate(SubmitItemUpdateResult_t pCallback, bool bIOFailure)
		{
			if (pCallback.m_eResult == EResult.k_EResultOK)
			{
				show.UpdateDelegate = null;
				show.Init("Upload Sucessfully", modInfo.Title, null);
			}
			else
			{
				show.UpdateDelegate = null;
				show.Init("Fail to Upload", modInfo.Title, null);
			}
		});
		show.Init("Uploading " + modInfo.Title, "", null, delegate
		{
			SteamUGC.GetItemUpdateProgress(ugcupdateHandle_t, out var punBytesProcessed, out var punBytesTotal);
			if (punBytesProcessed < punBytesTotal)
			{
				if (punBytesTotal != 0)
				{
					show.Content.text = $"Upload progress: {punBytesProcessed}/{punBytesTotal}";
				}
				show.CancelBtn.gameObject.SetActive(value: false);
			}
		});
	}
}
