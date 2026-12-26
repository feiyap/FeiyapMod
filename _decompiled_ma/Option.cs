using System;
using System.Collections.Generic;

[Serializable]
public struct Option
{
	public bool Description_Details;

	public bool BattleAllyMute;

	public bool DeleteGlasses;

	public bool DefultSkillDelete;

	public bool ViewSkillNum;

	public bool NoGameOverAfterBattle;

	public bool FastMode;

	public bool FastBattle;

	public bool ColorBlindness;

	public bool DLCBossIllustChange;

	public bool GamepadOn;

	public bool AutoBloodMistUIOn;

	public int Language;

	public int ScreenMode;

	public int resolution;

	public bool VSync;

	public int SoundMainVolume;

	public int SoundEffectVolume;

	public int SoundBGMVolume;

	public bool ChangeLastBossBGM;

	public int Difficulty;

	public bool CasualMode;

	public bool DepthofField;

	public bool Antialiasing;

	public int TextureQuality;

	public bool Shadow;

	public bool LowSpecMode;

	public List<int> PlayerMainKey;

	public List<int> PlayerSubKey;
}
