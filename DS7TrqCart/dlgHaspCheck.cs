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
	internal partial class DlgHaspCheck : System.Windows.Forms.Form
	{
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


		private static extern int SetWindowPos(int hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, int wFlags);


		public void SetTopmostWindow(int hWnd, bool topmost_Renamed)
		{
			const short HWND_NOTOPMOST = -2;
			const short HWND_TOPMOST = -1;
			const short SWP_NOMOVE = 0x2;
			const short SWP_NOSIZE = 0x1;
			SetWindowPos(hWnd, (topmost_Renamed ? HWND_TOPMOST : HWND_NOTOPMOST), 0, 0, 0, 0, SWP_NOMOVE + SWP_NOSIZE);
		}

		private void CheckTimer1_Tick(System.Object eventSender, System.EventArgs eventArgs)
		{
		}

		private void DlgHaspCheck_Load(System.Object eventSender, System.EventArgs eventArgs)
		{

			SetTopmostWindow(this.Handle.ToInt32(),true);

		}
	}
}
