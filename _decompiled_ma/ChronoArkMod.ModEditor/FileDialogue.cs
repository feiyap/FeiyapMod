using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class FileDialogue
{
	public const int OFN_READONLY = 1;

	public const int OFN_OVERWRITEPROMPT = 2;

	public const int OFN_HIDEREADONLY = 4;

	public const int OFN_NOCHANGEDIR = 8;

	public const int OFN_SHOWHELP = 16;

	public const int OFN_ENABLEHOOK = 32;

	public const int OFN_ENABLETEMPLATE = 64;

	public const int OFN_ENABLETEMPLATEHANDLE = 128;

	public const int OFN_NOVALIDATE = 256;

	public const int OFN_ALLOWMULTISELECT = 512;

	public const int OFN_EXTENSIONDIFFERENT = 1024;

	public const int OFN_PATHMUSTEXIST = 2048;

	public const int OFN_FILEMUSTEXIST = 4096;

	public const int OFN_CREATEPROMPT = 8192;

	public const int OFN_SHAREAWARE = 16384;

	public const int OFN_NOREADONLYRETURN = 32768;

	public const int OFN_NOTESTFILECREATE = 65536;

	public const int OFN_NONETWORKBUTTON = 131072;

	public const int OFN_NOLONGNAMES = 262144;

	public const int OFN_EXPLORER = 524288;

	public const int OFN_NODEREFERENCELINKS = 1048576;

	public const int OFN_LONGNAMES = 2097152;

	public const int OFN_ENABLEINCLUDENOTIFY = 4194304;

	public const int OFN_ENABLESIZING = 8388608;

	public const int OFN_DONTADDTORECENT = 33554432;

	public const int OFN_FORCESHOWHIDDEN = 268435456;

	public const int OFN_EX_NOPLACESBAR = 1;

	public const int OFN_SHAREFALLTHROUGH = 2;

	public const int OFN_SHARENOWARN = 1;

	public const int OFN_SHAREWARN = 0;

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool GetOpenFileName([In][Out] OpenFileName ofn);

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool GetSaveFileName([In][Out] OpenFileName ofn);

	[DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern IntPtr SHBrowseForFolder([In][Out] OpenDialogDir ofn);

	[DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool SHGetPathFromIDList([In] IntPtr pidl, [In][Out] char[] fileName);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	public static void TestOpen()
	{
		OpenFileName openFileName = new OpenFileName();
		if (GetOpenFileName(openFileName))
		{
			Debug.Log(openFileName.file);
			Debug.Log(openFileName.fileTitle);
		}
	}

	public static void TestSave()
	{
		OpenFileName openFileName = new OpenFileName();
		if (GetSaveFileName(openFileName))
		{
			Debug.Log(openFileName.file);
			Debug.Log(openFileName.fileTitle);
		}
	}

	public static void Test()
	{
		Application.OpenURL("file:///" + Application.dataPath);
	}
}
