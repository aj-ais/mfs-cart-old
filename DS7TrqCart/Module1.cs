using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
//using CartSecurity;
using System.Threading;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace DS7Cart
{
	static class Module1
	{
// **********************************************************************
// *
// *  Copyright 2000  AAG, Inc
// *  All rights reserved
// *
// *  File:       Module1.bas
// *  Project:    MFS II
// *  Coded by:   Bill Welch
// *
// *  Overview:
// *  Startup code for MFS II.  Creates forms, initializes data,
// *  connects with VsMain & OPC as necessary, etc.
// *
// *  Modification History:
// *     July, 2000 WTW     Created
// *
// **********************************************************************

		public static frmRunSeq fRunSeqForm;
		public static frmShowRundowns fShowRundownsForm;

		public static clsLanguage Language;
		//public static CartSecurity.CartSecurity Security;


// Path from which program was loaded: Used to access database files
//
		public static string ModulePath;

// Initial selections for frmEditSeq
//
		public static int CurrEdit_SeqId;
		public static short CurrEdit_Step;

// Minimum SeqLib & ToolLib db versions req'd
//
		public const short MIN_DBVER_SEQLIB = 2;

// Minimum Build Data db version req'd
//       Ver 1: Original
//       Ver 2: Mod'd for SeqLib changes during Builds
//       Ver 3: Mod'd for handling multiple SeqLib files
//
		public const short MIN_DBVER_BUILD = 3;
		public const short MIN_DBVER_BUILD_WITH_STEPID = 2;


// Dcls for checking DCM firmware version
//
		const string MIN_DCM_VER = "6.02";
		const short MIN_DCM_MAJOR_VER = 6;
			// 02
		const short MIN_DCM_MINOR_VER = 2;
		const string MIN_DCM_BETA_VER = "";
		[DllImport("user32", EntryPoint = "CharUpperA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern string CharUpper(string lpsz);


		public const short SWP_NOMOVE = 2;
		public const short SWP_NOSIZE = 1;
        public const int Flags = 2; //Convert.ToInt32(SWP_NOMOVE);// | SWP_NOSIZE);
		public const short HWND_TOPMOST = -1;
		public const short HWND_NOTOPMOST = -2;
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern int SetWindowPos(int hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, int wFlags);
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		private static extern int GetSystemMenu(int hWnd, int bRevert);
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);
		private const int MF_BYPOSITION = 0x400;
		[DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

//The GetVersion function returns the operating system in use.
		public static extern int GetVersion();

		[DllImport("user32", EntryPoint = "FindWindowA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

// Start Button and Task Bar related Windows APIs
//-----------------------------------------------
		public static extern int FindWindow(string lpClassName, string lpWindowName);
		[DllImport("user32", EntryPoint = "FindWindowExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern int FindWindowEx(int hWnd1, int hWnd2, string lpsz1, string lpsz2);
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern int EnableWindow(int hWnd, int fEnable);

		public static int hwndShellTrayWnd;
		public static int hwndStartButton;

// Task Bar related Constants
		public const short TOGGLE_HIDEWINDOW = 0x80;
		public const short TOGGLE_UNHIDEWINDOW = 0x40;
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern int ShowWindow(int hWnd, int nCmdShow);
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		public static extern int SetParent(int hWndChild, int hWndNewParent);
//Public Declare Function GetDesktopWindow Lib "user32" () As Long

// Registry related constant
		public const short REG_DWORD = 4;

		public static string GraphFileName;
		public static string PagesToPrint;

		public const string Spaces50 = "                                                  ";
		public static bool bWinNT4;
		public static bool gsyncserver;
		public static string gmachid;
		public static string gallmachid;
		public static string gsigma6port;
		public static string gsyncdrive;

//JDS 9-5-12 Make A constant for the time out delay that was hard coded
		public static short pintTimeoutDelay;


        [STAThread]
        public static void SetCurrentSequence(string currSeq, int currSeqId)
        {
            Module1.fRunSeqForm.CurrSeq = currSeq;
            Module1.fRunSeqForm.CurrSeqId = currSeqId;
        }


        [STAThread]
		public static void Main()
		{
			bool bSuccess = false;

            bWinNT4 = true;

            pintTimeoutDelay = 30000;

            Mutex mutex;

            try
            {
                mutex = Mutex.OpenExisting("DS7Cart");
                if (mutex != null)
                {
                    Interaction.AppActivate("DS7Cart");
                    System.Windows.Forms.SendKeys.Send("% R");
                    return;
                }
            }
            catch (WaitHandleCannotBeOpenedException)
            {
                mutex = new Mutex(true, "DS7Cart");
            }

            // Get path from which the program was loaded
            //
            ModulePath = DS7Cart.MyProject.Application.Info.DirectoryPath + "\\";


            try
            {
                Language = new clsLanguage();

                // Bring up splash screen and create all other screens
                //
                MyProject.Forms.frmSplash.Show();
                MyProject.Forms.frmSplash.Refresh();

                MyProject.Forms.frmSplash.lblLog.Text = "Activating frmShowRundowns"; System.Windows.Forms.Application.DoEvents();
                fShowRundownsForm = new frmShowRundowns();
                MyProject.Forms.frmSplash.lblLog.Text = "Activating frmRunSeq"; Application.DoEvents();
                fRunSeqForm = new frmRunSeq();

                MyProject.Forms.frmSplash.lblLog.Text = "Reading Config"; System.Windows.Forms.Application.DoEvents();

                CartConfig.CartConfigInit(Module1.fRunSeqForm.SeqExInit);
				
                MFSIISecurity.Initialize();


                ToolLib.ToolLib_Init();
                bSuccess = true; 


                CartConfig.SetCurrentBuildAndSeq(ref fRunSeqForm.CurrSeq, ref fRunSeqForm.CurrSeqId, ref fRunSeqForm.CurrBuild);


                CartConfig.CurrCfg.OperatorLastName = "a";
                CartConfig.CurrCfg.OperatorFirstName = "a";


                Module1.fRunSeqForm.SetupGeneralParams();
                MyProject.Forms.frmSplash.lblLog.Text = "Activating Database"; System.Windows.Forms.Application.DoEvents();
                Module1.fRunSeqForm.ReopenCurrBuildAndSeq();
                Module1.fRunSeqForm.ShowDialog();

                MyProject.Forms.frmSplash.Close();

                Module1.fRunSeqForm.Close();
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                Exception inner = ex.InnerException; 
                while(inner != null)
                {
                    if (inner.Message != null)
                    {
                        err += "\r\n" + inner.Message;
                    }
                    inner = inner.InnerException; 
                }
                Util.DisplayErrorMessage(ref err);
            }
            Process.GetCurrentProcess().Kill();
            return;
        }




        public static void RemoveCloseMenu(ref System.Windows.Forms.Form frm)
		{
			int hSysMenu = 0;
			// Get the system menu for the form
			hSysMenu = GetSystemMenu(frm.Handle.ToInt32(), 0);
			// Remove the close item
			RemoveMenu(hSysMenu, 6, MF_BYPOSITION);
			// and the seperator
			RemoveMenu(hSysMenu, 5, MF_BYPOSITION);
		}

		public static int SetTopmostWindow(ref int hWnd, ref bool topmost)
		{
			int functionReturnValue = 0;
            int flag = 3;
			if (topmost == true) {                
				functionReturnValue = SetWindowPos(hWnd, HWND_TOPMOST, 0,0,0,0, flag);
			} else {
                functionReturnValue = SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, flag);
				functionReturnValue = 0;
			}
			return functionReturnValue;
		}

		public static short GetItemIdx(ref short ItemTypeIdx, ref short ItemType, ref dynamic Data)
		{
			short functionReturnValue = 0;
			short ItemIdx = 0;
			short nElements = 0;
			short CountOfItems = 0;

			functionReturnValue = 0;

			nElements = Information.UBound(Data) - Information.LBound(Data) + 1;
			CountOfItems = 0;

			ItemIdx = 1;
			while ((ItemIdx < nElements)) {
				
				if (ItemType == Data(ItemIdx)) {
					if (CountOfItems == ItemTypeIdx) {
						functionReturnValue = ItemIdx;
						break; // TODO: might not be correct. Was : Exit Do
					}
					CountOfItems =Convert.ToInt16(CountOfItems + 1);
				}
				
				ItemIdx = ItemIdx + Data(ItemIdx + 1) + 2;
			}
			return functionReturnValue;
		}

	}
}
