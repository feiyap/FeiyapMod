using System;
using System.Runtime.InteropServices;

namespace ChronoArkMod.ModEditor;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public class OpenDialogDir
{
	public IntPtr hwndOwner = IntPtr.Zero;

	public IntPtr pidlRoot = IntPtr.Zero;

	public string pszDisplayName;

	public string lpszTitle;

	public uint ulFlags = 112u;

	public IntPtr lpfn = IntPtr.Zero;

	public IntPtr lParam = IntPtr.Zero;

	public int iImage;
}
