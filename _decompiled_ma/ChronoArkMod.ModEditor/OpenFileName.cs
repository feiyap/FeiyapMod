using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public class OpenFileName
{
	public int structSize;

	public IntPtr dlgOwner = IntPtr.Zero;

	public IntPtr instance = IntPtr.Zero;

	public string filter;

	public string customFilter;

	public int maxCustFilter;

	public int filterIndex;

	public string file;

	public int maxFile;

	public string fileTitle;

	public int maxFileTitle;

	public string initialDir;

	public string title;

	public int flags;

	public short fileOffset;

	public short fileExtension;

	public string defExt;

	public IntPtr custData = IntPtr.Zero;

	public IntPtr hook = IntPtr.Zero;

	public string templateName;

	public IntPtr reservedPtr = IntPtr.Zero;

	public int reservedInt;

	public int flagsEx;

	public OpenFileName(int FileLenth = 256, int FileTitleLenth = 64)
	{
		structSize = Marshal.SizeOf(this);
		file = new string(new char[FileLenth]);
		maxFile = file.Length;
		fileTitle = new string(new char[FileTitleLenth]);
		maxFileTitle = fileTitle.Length;
		title = string.Empty;
		flags = 530440;
		title = "Title";
		initialDir = Application.streamingAssetsPath.Replace('/', '\\');
	}
}
