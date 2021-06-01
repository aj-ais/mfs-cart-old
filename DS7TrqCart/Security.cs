using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
 
namespace DS7Cart
{
	static class MFSIISecurity
	{

        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int CreatePipe(ref int phReadPipe, ref int phWritePipe, ref dynamic lpPipeAttributes, int nSize);

		[DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int CreateProcessA(int lpApplicationName, string lpCommandLine, ref dynamic lpProcessAttributes, ref dynamic lpThreadAttributes, int bInheritHandles, int dwCreationFlags, int lpEnvironment, int lpCurrentDirectory, ref dynamic lpStartupInfo, ref dynamic lpProcessInformation);

		[DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		public static extern int CloseHandle(int hAny);

		[DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		public static extern int ReadFile(int hFile, string lpBuffer, int nNumberOfBytesToRead, ref int lpNumberOfBytesRead, object lpOverlapped);

	}
}
