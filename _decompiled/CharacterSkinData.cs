using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using GameDataEditor;
using Steamworks;

public class CharacterSkinData
{
	public enum ESkinType
	{
		Swim,
		Casino
	}

	public const uint SWIM_DLC_KEY = 2780000u;

	public const uint CASINO_DLC_KEY = 3193720u;

	public static bool StoveSwimDLCCheck = false;

	public static bool StoveCasinoDLCCheck = false;

	public static Dictionary<string, string> EquipForCharacterDic = new Dictionary<string, string>
	{
		{
			GDEItemKeys.Character_ShadowPriest,
			GDEItemKeys.Item_Equip_Parasol_SwimDLC
		},
		{
			GDEItemKeys.Character_Queen,
			GDEItemKeys.Item_Equip_WaterHose_SwimDLC
		},
		{
			GDEItemKeys.Character_Azar,
			GDEItemKeys.Item_Equip_Swimsuit_SwimDLC
		},
		{
			GDEItemKeys.Character_Priest,
			GDEItemKeys.Item_Equip_WaterMelon_SwimDLC
		},
		{
			GDEItemKeys.Character_Trisha,
			GDEItemKeys.Item_Equip_BeachShawl_SwimDLC
		},
		{
			GDEItemKeys.Character_Sizz,
			GDEItemKeys.Item_Equip_Scissor_SwimDLC
		},
		{
			"Lucy_Swim",
			GDEItemKeys.Item_Equip_IceSnack_SwimDLC
		},
		{
			GDEItemKeys.Character_Momori,
			GDEItemKeys.Item_Equip_BunnyHeadband_CasinoDLC
		},
		{
			GDEItemKeys.Character_TW_Red,
			GDEItemKeys.Item_Equip_RedChip_CasinoDLC
		},
		{
			GDEItemKeys.Character_TW_Blue,
			GDEItemKeys.Item_Equip_BlueChip_CasinoDLC
		},
		{
			GDEItemKeys.Character_MissChain,
			GDEItemKeys.Item_Equip_BurningAceHearts_CasinoDLC
		},
		{
			GDEItemKeys.Character_SilverStein,
			GDEItemKeys.Item_Equip_DoubleBarrel_CasinoDLC
		},
		{
			GDEItemKeys.Character_Control,
			GDEItemKeys.Item_Equip_SpadesAce_CasinoDLC
		},
		{
			"Lucy_Casino_0",
			GDEItemKeys.Item_Equip_LucysClosk_CasinoDLC
		},
		{
			"Lucy_Casino_1",
			GDEItemKeys.Item_Equip_LucysHat_CasinoDLC
		}
	};

	public static List<string> SwimDLCItemKeyList = new List<string>
	{
		GDEItemKeys.Item_Passive_Suitecase_SwimDLC,
		GDEItemKeys.Item_Passive_IceBox_SwimDLC,
		GDEItemKeys.Item_Passive_PhotoCamera_SwimDLC,
		GDEItemKeys.Item_Passive_SandCastle_SwimDLC,
		GDEItemKeys.Item_Passive_WaterplayTube_SwimDLC,
		GDEItemKeys.Item_Equip_Parasol_SwimDLC,
		GDEItemKeys.Item_Equip_WaterHose_SwimDLC,
		GDEItemKeys.Item_Equip_Swimsuit_SwimDLC,
		GDEItemKeys.Item_Equip_WaterMelon_SwimDLC,
		GDEItemKeys.Item_Equip_BeachShawl_SwimDLC,
		GDEItemKeys.Item_Equip_IceSnack_SwimDLC,
		GDEItemKeys.Item_Equip_Scissor_SwimDLC
	};

	public static List<string> SwimDLCSkillKeyList = new List<string>
	{
		GDEItemKeys.Skill_S_LucySwimDLC_0,
		GDEItemKeys.Skill_S_S_LucySwimDLC_0_Plus,
		GDEItemKeys.Skill_S_LucyD_17_SwimDLC,
		GDEItemKeys.Skill_S_LucyD_18_SwimDLC,
		GDEItemKeys.Skill_S_LucyD_19_SwimDLC,
		GDEItemKeys.Skill_S_LucyD_20_SwimDLC,
		GDEItemKeys.Skill_S_LucyD_21_SwimDLC,
		GDEItemKeys.Skill_S_Lucy_30_SwimDLC,
		GDEItemKeys.Skill_S_Lucy_31_SwimDLC,
		GDEItemKeys.Skill_S_Lucy_32_SwimDLC,
		GDEItemKeys.Skill_S_Lucy_33_SwimDLC
	};

	public static List<string> CasinoDLCItemKeyList = new List<string>
	{
		GDEItemKeys.Item_Equip_BunnyHeadband_CasinoDLC,
		GDEItemKeys.Item_Equip_RedChip_CasinoDLC,
		GDEItemKeys.Item_Equip_BlueChip_CasinoDLC,
		GDEItemKeys.Item_Equip_BurningAceHearts_CasinoDLC,
		GDEItemKeys.Item_Equip_DoubleBarrel_CasinoDLC,
		GDEItemKeys.Item_Equip_SpadesAce_CasinoDLC,
		GDEItemKeys.Item_Equip_LucysClosk_CasinoDLC,
		GDEItemKeys.Item_Equip_LucysHat_CasinoDLC,
		GDEItemKeys.Item_Passive_SixSideDice_CasinoDLC,
		GDEItemKeys.Item_Passive_CherryDice_CasinoDLC,
		GDEItemKeys.Item_Passive_LuckySeven_CasinoDLC,
		GDEItemKeys.Item_Passive_WineGlass_CasinoDLC,
		GDEItemKeys.Item_Passive_BlackJack_CasinoDLC,
		GDEItemKeys.Item_Passive_PokerDeck_CasinoDLC,
		GDEItemKeys.Item_Passive_MoneyBag_CasinoDLC
	};

	public static List<string> CasinoDLCSkillKeyList = new List<string>
	{
		GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0,
		GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_1,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_2,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_3,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_4,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_5,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_6,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_7,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_8,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_9,
		GDEItemKeys.Skill_S_Lucy_CasinoDLC_10
	};

	public static List<string> _lucySkinKeys = new List<string> { "skin_1", "skin_3", "Swim_Skin", "skin_5", "Casino_Skin" };

	public static List<string> _swimSuitSkinKeys = new List<string>
	{
		GDEItemKeys.Character_Skin_Azar_Swimsuit,
		GDEItemKeys.Character_Skin_Charon_Swimsuit,
		GDEItemKeys.Character_Skin_Pressel_Swimsuit,
		GDEItemKeys.Character_Skin_Huz_Swimsuit,
		GDEItemKeys.Character_Skin_Trisha_Swimsuit,
		GDEItemKeys.Character_Skin_Sizz_Swimsuit
	};

	public static List<string> _casinoSkinKeys = new List<string>
	{
		GDEItemKeys.Character_Skin_Momori_Casino,
		GDEItemKeys.Character_Skin_TW_Red_Casino,
		GDEItemKeys.Character_Skin_TW_Blue_Casino,
		GDEItemKeys.Character_Skin_MissChain_Casino,
		GDEItemKeys.Character_Skin_SilverStein_Casino,
		GDEItemKeys.Character_Skin_Narhan_Casino
	};

	public static List<string> _allSkinKeys
	{
		get
		{
			List<string> list = new List<string>();
			list.AddRange(_swimSuitSkinKeys);
			return list.Union(_casinoSkinKeys).ToList();
		}
	}

	public static List<GDEVFXSkillData> GetAllVFXSkills()
	{
		List<string> dataKeys = new List<string>();
		List<GDEVFXSkillData> list = new List<GDEVFXSkillData>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.VFXSkill, out dataKeys);
		foreach (string item in dataKeys)
		{
			GDEVFXSkillData gDEVFXSkillData = new GDEVFXSkillData(item);
			if (!gDEVFXSkillData.IsPlusSkill)
			{
				list.Add(gDEVFXSkillData);
			}
		}
		return list;
	}

	public static List<GDEVFXSkillData> GetAllVFXSkills(uint skinKey)
	{
		List<GDECharacter_SkinData> skinList = new List<GDECharacter_SkinData>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out dataKeys);
		dataKeys.ForEach(delegate(string v)
		{
			skinList.Add(new GDECharacter_SkinData(v));
		});
		List<GDEVFXSkillData> list = new List<GDEVFXSkillData>();
		string text = "";
		switch (skinKey)
		{
		case 2780000u:
			text = GDEItemKeys.Character_SkinType_Swim;
			break;
		case 3193720u:
			text = GDEItemKeys.Character_SkinType_Casino;
			break;
		}
		foreach (GDECharacter_SkinData item in skinList)
		{
			if (item.SkinType.Key == text)
			{
				list.AddRange(item.VFXChangeSkill);
			}
		}
		return list;
	}

	public static GDECharacter_SkinData GetLucySkinData()
	{
		if (PlayData.StoryPart || PlayData.IsSkip)
		{
			return new GDECharacter_SkinData(GDEItemKeys.Character_Skin_Lucy);
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out dataKeys);
		GDECharacter_SkinData gDECharacter_SkinData = null;
		foreach (string item in dataKeys)
		{
			GDECharacter_SkinData gDECharacter_SkinData2 = new GDECharacter_SkinData(item);
			if (Misc.NullCheck(gDECharacter_SkinData2.Character) && gDECharacter_SkinData2.LucySkinKey == SaveManager.NowData.LucySkin)
			{
				gDECharacter_SkinData = gDECharacter_SkinData2;
				break;
			}
		}
		if (gDECharacter_SkinData == null)
		{
			gDECharacter_SkinData = new GDECharacter_SkinData(GDEItemKeys.Character_Skin_Lucy);
		}
		return gDECharacter_SkinData;
	}

	public static void ChangeSkin(GDECharacterData charData, GDECharacter_SkinData skinData)
	{
		if (skinData == null)
		{
			if (SaveManager.NowData.EnableSkins.Any((SkinData v) => v.charKey == charData.Key))
			{
				SaveManager.NowData.EnableSkins.Remove(SaveManager.NowData.EnableSkins.First((SkinData v) => v.charKey == charData.Key));
			}
		}
		else
		{
			ChangeSkin(charData.Key, skinData.Key);
		}
	}

	public static void ChangeSkin(string charKey, string skinKey)
	{
		if (SaveManager.NowData.EnableSkins.Any((SkinData v) => v.charKey == charKey))
		{
			SaveManager.NowData.EnableSkins.Remove(SaveManager.NowData.EnableSkins.First((SkinData v) => v.charKey == charKey));
		}
		if (!string.IsNullOrEmpty(skinKey))
		{
			SaveManager.NowData.EnableSkins.Add(new SkinData(charKey, skinKey));
		}
	}

	public static void ChangeSkin(string skinKey)
	{
		SaveManager.NowData.LucySkin = skinKey;
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.Playercontrol.Spinedata.initialSkinName = skinKey;
			SaveManager.NowData.LucySkin = skinKey;
			FieldSystem.instance.Playercontrol.Spinedata.Initialize(overwrite: true);
			FieldSystem.instance.LucyM.Skin.SkinUpdate();
		}
	}

	public static GDECharacter_SkinData GetSkinData(string charKey)
	{
		RemoveNonExistentSkins();
		SkinData skinData = SaveManager.NowData.EnableSkins.Where((SkinData v) => v.charKey == charKey).FirstOrDefault();
		if (skinData.skinKey.IsEmpty())
		{
			return null;
		}
		return new GDECharacter_SkinData(skinData.skinKey);
	}

	public static GDECharacter_SkinData GetSkinData(GDECharacterData cData)
	{
		return GetSkinData(cData.Key);
	}

	public static SkinData GetEnableSkinData(string charKey)
	{
		RemoveNonExistentSkins();
		return SaveManager.NowData.EnableSkins.Where((SkinData v) => v.charKey == charKey).ToList().FirstOrDefault();
	}

	public static bool SkinCheck(string charKey, bool checkOriginSkin = false)
	{
		RemoveNonExistentSkins();
		if (checkOriginSkin)
		{
			GDECharacter_SkinData skinData = GetSkinData(charKey);
			if (skinData == null)
			{
				return false;
			}
			if (_swimSuitSkinKeys.Contains(skinData.Key) || _casinoSkinKeys.Contains(skinData.Key))
			{
				return SaveManager.NowData.EnableSkins.Where((SkinData v) => v.charKey == charKey).Count() > 0;
			}
			return false;
		}
		return SaveManager.NowData.EnableSkins.Where((SkinData v) => v.charKey == charKey).Count() > 0;
	}

	public static bool SkinCheck(GDECharacterData cData)
	{
		return SkinCheck(cData.Key);
	}

	public static void RemoveNonExistentSkins()
	{
		List<SkinData> list = new List<SkinData>();
		list.AddRange(SaveManager.NowData.EnableSkins);
		if (!GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out var dataKeys))
		{
			return;
		}
		foreach (SkinData item in list)
		{
			if (!dataKeys.Contains(item.skinKey))
			{
				SaveManager.NowData.EnableSkins.Remove(item);
			}
		}
	}

	public static string GetFaceChar(GDECharacterData charData, out bool isFaceSmallEmpty)
	{
		GDECharacter_SkinData skinData = GetSkinData(charData.Key);
		string result = (skinData.FaceSmallChar_Path.IsEmpty() ? skinData.FaceOriginChar_Path : skinData.FaceSmallChar_Path);
		isFaceSmallEmpty = skinData.FaceSmallChar_Path.IsEmpty();
		return result;
	}

	public static string GetFaceChar(GDECharacterData charData)
	{
		if (!SkinCheck(charData))
		{
			return "";
		}
		return GetSkinData(charData.Key).FaceOriginChar_Path;
	}

	public static string GetFace_SmallButton(GDECharacterData cData)
	{
		if (!SkinCheck(cData))
		{
			return "";
		}
		return GetSkinData(cData.Key).Face_SmallButton_Path;
	}

	public static string GetFace_BigButton(GDECharacterData cData)
	{
		if (!SkinCheck(cData))
		{
			return "";
		}
		return GetSkinData(cData.Key).Face_BigButton_Path;
	}

	public static string GetFace_CharSelect(GDECharacterData cData)
	{
		if (!SkinCheck(cData))
		{
			return "";
		}
		return GetSkinData(cData.Key).Face_CharSelect_Path;
	}

	public static string GetBattleChar(GDECharacterData charData)
	{
		return GetSkinData(charData.Key).BattleChar_Path;
	}

	public static string GetBattleChar(string charKey)
	{
		return GetSkinData(charKey).BattleChar_Path;
	}

	public static string GetVFXChangePath(string charKey, string skillKey)
	{
		if (!SkinCheck(charKey))
		{
			return "";
		}
		if (PlayData.StoryPart || PlayData.IsSkip)
		{
			return "";
		}
		string result = "";
		GDECharacter_SkinData skinData = GetSkinData(charKey);
		for (int i = 0; i < skinData.VFXChangeSkill.Count; i++)
		{
			if (skinData.VFXChangeSkill[i].MySkill.Key == skillKey)
			{
				result = skinData.VFXChangeSkill[i].Particle_Path;
				break;
			}
		}
		return result;
	}

	public static GDEVFXSkillData GetVFXSkillData(string charKey, string skillKey, out GDECharacter_SkinData skinData)
	{
		skinData = null;
		if (charKey.IsEmpty() || skillKey.IsEmpty())
		{
			return null;
		}
		if (!UIManager.FindUIType(typeof(Collections)))
		{
			if (!SkinCheck(charKey))
			{
				return null;
			}
			if (PlayData.StoryPart || PlayData.IsSkip)
			{
				return null;
			}
		}
		skinData = GetSkinData(charKey);
		if (skinData != null && skinData.VFXChangeSkill != null)
		{
			for (int i = 0; i < skinData.VFXChangeSkill.Count; i++)
			{
				if (skinData.VFXChangeSkill[i].MySkill.KeyID == skillKey)
				{
					return skinData.VFXChangeSkill[i];
				}
			}
		}
		return null;
	}

	public static string GetIllustChangePath(string charKey, string skillKey, int imageIndex)
	{
		if (charKey.IsEmpty() || skillKey.IsEmpty())
		{
			return "";
		}
		if (!UIManager.FindUIType(typeof(Collections)))
		{
			if (!SkinCheck(charKey))
			{
				return "";
			}
			if (PlayData.StoryPart || PlayData.IsSkip)
			{
				return "";
			}
		}
		string result = "";
		GDECharacter_SkinData skinData = GetSkinData(charKey);
		if (skinData != null && skinData.VFXChangeSkill != null)
		{
			for (int i = 0; i < skinData.VFXChangeSkill.Count; i++)
			{
				if (skinData.VFXChangeSkill[i].MySkill.KeyID == skillKey || skinData.VFXChangeSkill[i].MySkill.Key == skillKey)
				{
					if (skinData.VFXChangeSkill[i].SkillImage_Path.Count > 0)
					{
						result = skinData.VFXChangeSkill[i].SkillImage_Path[imageIndex];
						break;
					}
					return result;
				}
			}
		}
		return result;
	}

	public static bool SteamDLCCheck(uint dlcKey)
	{
		if (SteamManager.Initialized)
		{
			return SteamApps.BIsDlcInstalled(new AppId_t(dlcKey));
		}
		return dlcKey switch
		{
			2780000u => StoveSwimDLCCheck, 
			3193720u => StoveCasinoDLCCheck, 
			_ => false, 
		};
	}

	public static void ChangeToBasicSkin()
	{
		if (SaveManager.NowData.LucySkin == "skin_5" && !SaveManager.NowData.statistics.NormalEndingClear)
		{
			ChangeSkin("skin_1");
		}
		bool flag = SteamDLCCheck(2780000u);
		bool flag2 = SteamDLCCheck(3193720u);
		if (flag && flag2)
		{
			return;
		}
		uint dlcKey = 0u;
		List<SkinData> list = new List<SkinData>();
		list.AddRange(SaveManager.NowData.EnableSkins);
		if (!flag)
		{
			if (SaveManager.NowData.LucySkin == "Swim_Skin")
			{
				ChangeSkin("skin_1");
			}
			dlcKey = 2780000u;
			foreach (SkinData item in list)
			{
				GDECharacter_SkinData gDECharacter_SkinData = new GDECharacter_SkinData(item.skinKey);
				if (gDECharacter_SkinData.SkinType != null && !(gDECharacter_SkinData.SkinType.Key != GDEItemKeys.Character_SkinType_Swim) && (!ModManager.IsModAddedGDE(item.skinKey) || !ModManager.IsModAddedGDE(item.charKey)))
				{
					SaveManager.NowData.EnableSkins.Remove(item);
				}
			}
		}
		if (!flag2)
		{
			if (SaveManager.NowData.LucySkin == "Casino_Skin")
			{
				ChangeSkin("skin_1");
			}
			dlcKey = 3193720u;
			foreach (SkinData item2 in list)
			{
				GDECharacter_SkinData gDECharacter_SkinData2 = new GDECharacter_SkinData(item2.skinKey);
				if (gDECharacter_SkinData2.SkinType != null && !(gDECharacter_SkinData2.SkinType.Key != GDEItemKeys.Character_SkinType_Casino) && (!ModManager.IsModAddedGDE(item2.skinKey) || !ModManager.IsModAddedGDE(item2.charKey)))
				{
					SaveManager.NowData.EnableSkins.Remove(item2);
				}
			}
		}
		if (!PlayData.GameStarted)
		{
			return;
		}
		if (!flag && !flag2)
		{
			if (AbnormalAccess(2780000u) || AbnormalAccess(3193720u))
			{
				UIManager.InstantiateActiveAddressable("Assets/UI/SmallUI/UI_DLCNotice.prefab", AddressableLoadManager.ManageType.Stage);
			}
		}
		else if (AbnormalAccess(dlcKey))
		{
			UIManager.InstantiateActiveAddressable("Assets/UI/SmallUI/UI_DLCNotice.prefab", AddressableLoadManager.ManageType.Stage);
		}
	}

	public static bool AbnormalAccess(uint dlcKey)
	{
		if (dlcKey == 0)
		{
			return false;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		switch (dlcKey)
		{
		case 2780000u:
			list = SwimDLCItemKeyList;
			list2 = SwimDLCSkillKeyList;
			break;
		case 3193720u:
			list = CasinoDLCItemKeyList;
			list2 = CasinoDLCSkillKeyList;
			break;
		}
		foreach (ItemBase item in PlayData.TSavedata.Inventory)
		{
			if (item != null && list.Contains(item.itemkey))
			{
				return true;
			}
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item3 in item2.Equip)
			{
				if (item3 != null && list.Contains(item3.itemkey))
				{
					return true;
				}
			}
		}
		foreach (ItemBase item4 in PlayData.TSavedata.Passive_Itembase)
		{
			if (item4 != null && list.Contains(item4.itemkey))
			{
				return true;
			}
		}
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			if (list2.Contains(lucySkill))
			{
				return true;
			}
		}
		foreach (BattleAlly battleally in PlayData.Battleallys)
		{
			foreach (Skill skill in battleally.Skills)
			{
				if (list2.Contains(skill.MySkill.KeyID))
				{
					return true;
				}
			}
		}
		return false;
	}
}
