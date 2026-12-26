using System;
using UnityEngine;

[Serializable]
public class SaveSlotData
{
	public int SaveSlotNum;

	public int SaveLanguage;

	public int ScreenMode;

	public int Resolution;

	public bool VSync;

	public bool DepthofField;

	public bool Antialiasing;

	public int TextureQuality;

	public bool Shadow;

	public bool LowSpecMode;

	public bool ColorBlindness;

	public int SoundMainVolume = 90;

	public int SoundEffectVolume = 70;

	public int SoundBGMVolume = 100;

	public bool ChangeLastBossBGM;

	public bool GamepadOn;

	public void SaveOptionData()
	{
		SaveGamePlayData();
		SaveGraphicData();
		SaveSoundData();
	}

	public void LoadOptionData()
	{
		LoadGamePlayData();
		LoadGraphicData();
		LoadSoundData();
	}

	public void SaveGamePlayData()
	{
		SaveManager.NowData.GameOptions.GamepadOn = GamepadOn;
	}

	public void LoadGamePlayData()
	{
		GamepadOn = SaveManager.NowData.GameOptions.GamepadOn;
	}

	public void SaveGraphicData()
	{
		SaveManager.NowData.GameOptions.ScreenMode = ScreenMode;
		SaveManager.NowData.GameOptions.resolution = Resolution;
		SaveManager.NowData.GameOptions.VSync = VSync;
		SaveManager.NowData.GameOptions.DepthofField = DepthofField;
		SaveManager.NowData.GameOptions.Antialiasing = Antialiasing;
		SaveManager.NowData.GameOptions.TextureQuality = TextureQuality;
		SaveManager.NowData.GameOptions.Shadow = Shadow;
		SaveManager.NowData.GameOptions.LowSpecMode = LowSpecMode;
		SaveManager.NowData.GameOptions.ColorBlindness = ColorBlindness;
	}

	public void LoadGraphicData()
	{
		ScreenMode = SaveManager.NowData.GameOptions.ScreenMode;
		Resolution = SaveManager.NowData.GameOptions.resolution;
		VSync = SaveManager.NowData.GameOptions.VSync;
		DepthofField = SaveManager.NowData.GameOptions.DepthofField;
		Antialiasing = SaveManager.NowData.GameOptions.Antialiasing;
		TextureQuality = SaveManager.NowData.GameOptions.TextureQuality;
		Shadow = SaveManager.NowData.GameOptions.Shadow;
		LowSpecMode = SaveManager.NowData.GameOptions.LowSpecMode;
		ColorBlindness = SaveManager.NowData.GameOptions.ColorBlindness;
	}

	public void SaveSoundData()
	{
		SaveManager.NowData.GameOptions.SoundMainVolume = SoundMainVolume;
		SaveManager.NowData.GameOptions.SoundEffectVolume = SoundEffectVolume;
		SaveManager.NowData.GameOptions.SoundBGMVolume = SoundBGMVolume;
		SaveManager.NowData.GameOptions.ChangeLastBossBGM = ChangeLastBossBGM;
	}

	public void LoadSoundData()
	{
		SoundMainVolume = SaveManager.NowData.GameOptions.SoundMainVolume;
		SoundEffectVolume = SaveManager.NowData.GameOptions.SoundEffectVolume;
		SoundBGMVolume = SaveManager.NowData.GameOptions.SoundBGMVolume;
		ChangeLastBossBGM = SaveManager.NowData.GameOptions.ChangeLastBossBGM;
	}

	public void SaveInit()
	{
		if (Application.systemLanguage == SystemLanguage.Korean)
		{
			SaveLanguage = 0;
		}
		else if (Application.systemLanguage == SystemLanguage.Japanese)
		{
			SaveLanguage = 2;
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.Chinese)
		{
			SaveLanguage = 3;
		}
		else if (Application.systemLanguage == SystemLanguage.ChineseTraditional)
		{
			SaveLanguage = 4;
		}
		else
		{
			SaveLanguage = 1;
		}
	}
}
