using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
 
using VB = Microsoft.VisualBasic;
namespace DS7Cart
{
	static class Util
	{

		const short MFSIIColors_TOTAL = 9;
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		private static extern int BringWindowToTop(int hwnd);
		[DllImport("Kernel32", EntryPoint = "GetVersionExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


		public static extern int GetVersionEx(ref OSVERSIONINFO lpVersionInformation);

		public struct OSVERSIONINFO
		{
			public int dwOSVersionInfoSize;
			public int dwMajorVersion;
			public int dwMinorVersion;
			public int dwBuildNumber;
			public int dwPlatformId;
			
			[VBFixedString(128), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 128)]
			public char[] szCSDVersion;
		}

		const short VER_PLATFORM_WIN32_WINDOWS = 1;
		const short VER_PLATFORM_WIN32_NT = 2;
		[DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		public static extern int GetTickCount();
		[DllImport("user32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		public static extern short GetKeyState(int nVirtKey);


// Reg Key Security Options...
		private const int READ_CONTROL = 0x20000;
		private const short KEY_QUERY_VALUE = 0x1;
		private const short KEY_SET_VALUE = 0x2;
		private const short KEY_CREATE_SUB_KEY = 0x4;
		private const short KEY_ENUMERATE_SUB_KEYS = 0x8;
		private const short KEY_NOTIFY = 0x10;
		private const short KEY_CREATE_LINK = 0x20;
		private const double KEY_ALL_ACCESS = KEY_QUERY_VALUE + KEY_SET_VALUE + KEY_CREATE_SUB_KEY + KEY_ENUMERATE_SUB_KEYS + KEY_NOTIFY + KEY_CREATE_LINK + READ_CONTROL;

// Reg Key ROOT Types...
		private const short ERROR_SUCCESS = 0;
			// Unicode nul terminated string
		private const short REG_SZ = 1;
			// 32-bit number
		private const short REG_DWORD = 4;
		[DllImport("advapi32", EntryPoint = "RegOpenKeyExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int phkResult);
		[DllImport("advapi32", EntryPoint = "RegQueryValueExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegQueryValueEx(int hKey, string lpValueName, int lpReserved, ref int lpType, string lpData, ref int lpcbData);
		[DllImport("advapi32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegCloseKey(int hKey);


#pragma warning disable CS0618 // Type or member is obsolete
		public static string FmtTorque(ref dynamic ItemVal)
		{
            if (ItemVal == null)
            {
                ItemVal = string.Empty;
            }
			string functionReturnValue = null;
			if (ItemVal < 0.9995) {
				
				functionReturnValue = Microsoft.VisualBasic.Compatibility.VB6.Support.Format(ItemVal, ".000");
			} else if (ItemVal < 9.995) {
				
				functionReturnValue = Microsoft.VisualBasic.Compatibility.VB6.Support.Format(ItemVal, "0.00");
			} else if (ItemVal < 99.95) {
				
				functionReturnValue = Microsoft.VisualBasic.Compatibility.VB6.Support.Format(ItemVal, "00.0");
			} else if (ItemVal < 999.5) {
				
				functionReturnValue = Microsoft.VisualBasic.Compatibility.VB6.Support.Format(ItemVal, "000.");
			} else if (ItemVal < 9999.5) {
				
				functionReturnValue = Microsoft.VisualBasic.Compatibility.VB6.Support.Format(ItemVal, "0000");
			} else {
				
				functionReturnValue = Conversion.Str(ItemVal);
				// This was "****" but this was causing problems.
			}
			return functionReturnValue;
		}
        // End TorqueFmt
#pragma warning restore CS0618 // Type or member is obsolete



// This function returns a string of empty characters.
// The string of empty characters is used to create a string of uniform length, intTotalLen, in printing.
//
		public static string AddSpacePadding(ref string strString, ref short intTotalLen)
		{
			string functionReturnValue = null;
			int StringLen = 0;
			short intResult = 0;
			short i = 0;
			StringLen = Strings.Len(strString);
			intResult = Convert.ToInt16(intTotalLen - Convert.ToInt16(StringLen));
			for (i = 1; i <= intResult; i++) {
				functionReturnValue = functionReturnValue + " ";
			}
			return functionReturnValue;
		}


		public static void BringToTop(ref int hwnd)
		{

			int iret = 0;
			iret = BringWindowToTop(hwnd);
		}


		public static void DisplayErrorMessage(ref string Msg)
		{

            Interaction.MsgBox(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);

		}

		public static string TrimFileNameFromPath(ref string s, ref short SLen)
		{
			string functionReturnValue = null;
			short i = 0;

			i = SLen;
			while (i > 0) {
				if (Strings.Mid(s, i, 1) == "\\") {
					functionReturnValue = Strings.Left(s, i);
					return functionReturnValue;
				}
				i = Convert.ToInt16(i - 1);
			}
			// If we get here, no path was contained in the string
			//
			functionReturnValue = "";
			return functionReturnValue;
		}




		public static string TrimPathFromFilename(ref string s)
		{
			string functionReturnValue = null;

			short i = 0;
			short l = 0;

			i = Convert.ToInt16(Strings.Len(s));
			l = i;
			while (i > 0) {
				if (Strings.Mid(s, i, 1) == "\\") {
					functionReturnValue = Strings.Right(s, l - i);
					return functionReturnValue;
				}
				i = Convert.ToInt16(i - 1);
			}

			functionReturnValue = s;
			return functionReturnValue;

		}




		public static string TrimLastExtensionFromFilename(string s)
		{
			short i = Convert.ToInt16(Strings.Len(s));
			while (i > 0) {
				if (Strings.Mid(s, i, 1) == ".") {
					return Strings.Left(s, i - 1);
				}
				i = Convert.ToInt16(i - 1);
			}

			return s;

		}




		public static string TrimExtensionsFromFilename(ref string s)
		{
			string functionReturnValue = null;

			short i = 0;

			i = Convert.ToInt16(Strings.InStr(1, s, "."));
			if (i > 0) {
				functionReturnValue = Strings.Left(s, i - 1);
				return functionReturnValue;
			}

			functionReturnValue = s;
			return functionReturnValue;

		}




		public static string TrimPathAndExtensionsFromFilename(string s)
		{
			string functionReturnValue = null;
			short i = 0;
			short l = 0;
			string sRetStr = null;

			i = Convert.ToInt16(Strings.Len(s));
			l = i;
			while (i > 0) {
				if (Strings.Mid(s, i, 1) == "\\") {
					sRetStr = Strings.Right(s, l - i);
					goto TrimExtensions;
				}
				i = Convert.ToInt16(i - 1);
			}
			sRetStr = s;
			TrimExtensions:

			i = Convert.ToInt16(Strings.InStr(1, sRetStr, "."));
			if (i > 0) {
				functionReturnValue = Strings.Left(sRetStr, i - 1);
			} else {
				functionReturnValue = sRetStr;
			}
			return functionReturnValue;

		}




		public static string DeleteTrailingSpaces(ref object sVar)
		{
			string functionReturnValue = null;

			short i = 0;
			short l = 0;

			l = Convert.ToInt16(Strings.Len(sVar));
			if (l <= 0) {
				functionReturnValue = "";
				return functionReturnValue;
			}

			i = l;
			
            int val = 1;
            while (Strings.Mid((string)sVar, i, val) == " ")
            {
				i = Convert.ToInt16(i - 1);
				if (i <= 0)
					break; // TODO: might not be correct. Was : Exit Do
			}
			if (i == 0) {
				functionReturnValue = "";
			} else {
				
				functionReturnValue = Strings.Left((string)sVar, i);
			}
			return functionReturnValue;

		}




		public static bool CheckboxToBoolean(ref short ChkValue)
		{
			bool functionReturnValue = false;
			if (ChkValue == 1) {
				functionReturnValue = true;
			} else {
				functionReturnValue = false;
			}
			return functionReturnValue;
		}




		public static short BooleanToCheckbox(ref bool YesNoValue)
		{
			short functionReturnValue = 0;
			if (YesNoValue) {
				functionReturnValue = 1;
			} else {
				functionReturnValue = 0;
			}
			return functionReturnValue;
		}




		public static bool CheckForValidBuildName(string s)
		{
			short i = 0;
			short StringLen = 0;
			string BadChars = null;
			string Ch = null;
			bool bAllBlanks = false;

			// String is invalid if:
			//    - It is a null string
			//    - It contains only blanks
			//    - It contains a character that is invalid for a file name,
			//      or is invalid for an ADO connection string.
			//

			bAllBlanks = true;
			StringLen = Convert.ToInt16(Strings.Len(s));
			if (StringLen == 0)
				return false;

			BadChars = "~.\\/:*?\"<>|;";
			i = 1;
			while (i <= StringLen) {
				Ch = Strings.Mid(s, i, 1);
				if (Strings.InStr(1, BadChars, Ch) > 0) {
					return false;
				}
				if (Ch != " ")
					bAllBlanks = false;
				i = Convert.ToInt16(i + 1);
			}

			if (bAllBlanks)
				return false;

			return true;

		}




		public static string GetNthNonwhitespaceSubstring(ref string s, ref string WhiteSpace, ref short SubstringIdx)
		{
			string functionReturnValue = null;

			short SLen = 0;
			short i = 0;
			short FoundCt = 0;
			string Substr = null;
			bool bCurrentlyInSubstr = false;

			bCurrentlyInSubstr = false;
			SLen = Convert.ToInt16(Strings.Len(s));
			FoundCt = 0;
			Substr = "";
			i = 1;
			while (i <= SLen) {
				if (Strings.InStr(1, WhiteSpace, Strings.Mid(s, i, 1)) == 0) {
					if (!bCurrentlyInSubstr) {
						Substr = Strings.Mid(s, i, 1);
						bCurrentlyInSubstr = true;
					} else {
						Substr = Substr + Strings.Mid(s, i, 1);
					}
				} else {
					if (bCurrentlyInSubstr) {
						FoundCt = Convert.ToInt16(FoundCt + 1);
						if (FoundCt >= SubstringIdx) {
							functionReturnValue = Substr;
							return functionReturnValue;
						}
						bCurrentlyInSubstr = false;
					}
				}
				i = Convert.ToInt16(i + 1);
			}

			// If we get here, we reached the end of the string
			// If we were currently parsing the requested substring, return it
			//
			if (bCurrentlyInSubstr) {
				FoundCt = Convert.ToInt16(FoundCt + 1);
				if (FoundCt >= SubstringIdx) {
					functionReturnValue = Substr;
				} else {
					functionReturnValue = "";
				}
			} else {
				functionReturnValue = "";
			}
			return functionReturnValue;

		}




		public static short GetNextNonwhitespacePos(ref string s, ref string WhiteSpace, ref short StartPos)
		{
			short functionReturnValue = 0;

			short SLen = 0;
			short i = 0;

			SLen = Convert.ToInt16(Strings.Len(s));
			i = StartPos;
			while (i <= SLen) {
				if (Strings.InStr(1, WhiteSpace, Strings.Mid(s, i, 1)) == 0) {
					functionReturnValue = i;
					return functionReturnValue;
				}
				i = Convert.ToInt16(i + 1);
			}

			// If we get here, the whole string was "whitespace"
			//
			functionReturnValue = 0;
			return functionReturnValue;

		}




		public static string Convert290ToVsUnits(ref string Units290)
		{
			string functionReturnValue = null;

			switch (Units290) {
				case "Nm":
					functionReturnValue = "Nm";
					break;
				case "Kgm":
					functionReturnValue = "kgm";
					break;
				case "Kgcm":
					functionReturnValue = "kgcm";
					break;
				case "FtLb":
					functionReturnValue = "lb-ft";
					break;
				case "InLb":
					functionReturnValue = "lb-in";
					break;
				default:
					functionReturnValue = "****";
					break;
			}
			return functionReturnValue;

		}



		public static int GetDbFileVersion(ref string sConnect)
		{
			int functionReturnValue = 0;
			//
			// Gets version from an MFSII database file.
			// Returns Version -1 if database error, 0 if it fails to get the version.
			//
			ADODB.Connection DbaseConnection = default(ADODB.Connection);
			ADODB.Recordset Rs = default(ADODB.Recordset);

            // ERROR: Not supported in C#: OnErrorStatement
            DbaseConnection = new ADODB.Connection();
            DbaseConnection.Open(sConnect);
            Rs = new ADODB.Recordset();
            Rs.Open("Select * from VersionInfo Order by DbVersion Asc", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic);
            if (Rs.RecordCount > 0)
            {
                Rs.MoveFirst();
                functionReturnValue = Convert.ToInt32(Rs.Fields[0].Value);
            }
            else
            {
                functionReturnValue = 0;
            }

            try
            {
                if ((Rs != null))
                {
                    if (Rs.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    {
                        Rs.Close();
                    }

                    Rs = null;
                }
            }
            catch (Exception)
            {

            }
            try
            {

            }
            catch (Exception)
            {
                if ((DbaseConnection != null))
                {
                    if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    {
                        DbaseConnection.Close();
                    }

                    DbaseConnection = null;
                }
            }
            return functionReturnValue;

		}




        public static short SecsToTenthSecs(ref float Secs)
		{

			return Convert.ToInt16(Secs * 10);
		}




		public static float TenthSecsToSecs(ref short TenthSecs)
		{
			return Convert.ToSingle(TenthSecs) / 10;
		}


		public static bool FileIsAccessible(dynamic sFname)
		{
            if (string.IsNullOrEmpty(FileSystem.Dir(sFname)))
				goto FileAccessError;
			return true;
			
            FileAccessError:
			    return false;
		}


		public static bool CreateDbFileFromTemplate(ref string sFilename, ref string sTemplate)
		{
			bool functionReturnValue = false;


			functionReturnValue = true;
            try
            {
                
                if (!string.IsNullOrEmpty(FileSystem.Dir(sFilename)))
                    return functionReturnValue;
                // File already exists

                FileSystem.FileCopy(sTemplate, sFilename);

                // Turn off Readonly by setting attributes to "vbNormal"
                //
                // **** Note: We were doing this by simply turning off ReadOnly as follows:
                //
                //      Attr = GetAttr(sFilename) And (Not vbReadOnly)
                //      SetAttr sFilename, Attr
                //
                //      Unfortunately, this method fails on some networks, so we now set to "vbNormal".
                //      This seems to work everywhere.
                //
                FileSystem.SetAttr(sFilename, FileAttribute.Normal);
                return functionReturnValue;
            }
            catch (Exception)
            {
                string text="Error create database file \"" + sFilename + "\"";
			    DisplayErrorMessage(ref text);
			    functionReturnValue = false;
			    return functionReturnValue;
            }
		}




		public static string TrimPathAndExtensionsFromSeqLib(ref string s)
		{
			string functionReturnValue = null;
			short i = 0;
			short l = 0;
			string sRetStr = null;

			i = Convert.ToInt16(Strings.Len(s));
			l = i;
			while (i > 0) {
				if (Strings.Mid(s, i, 1) == "\\") {
					sRetStr = Strings.Right(s, l - i);
					goto TrimExtensions;
				}
				i = Convert.ToInt16(i - 1);
			}
			sRetStr = s;
			TrimExtensions:

			i = Convert.ToInt16(Strings.InStr(1, sRetStr, ".DS7SeqLib.accdb"));
			if (i > 0) {
				functionReturnValue = Strings.Left(sRetStr, i - 1);
			} else {
				functionReturnValue = sRetStr;
			}
			return functionReturnValue;
		}


		public static string TrimPathAndExtensionsFromString(ref string FilenameWithPathAndExtension, ref string Extension)
		{
			string functionReturnValue = null;
			int i = 0;
			int l = 0;
			string sRetStr = null;

			i = Strings.Len(FilenameWithPathAndExtension);
			l = i;
			while (i > 0) {
				if (Strings.Mid(FilenameWithPathAndExtension, i, 1) == "\\") {
					sRetStr = Strings.Right(FilenameWithPathAndExtension, l - i);
					goto TrimExtensions;
				}
				i = i - 1;
			}
			sRetStr = FilenameWithPathAndExtension;
			TrimExtensions:

			Extension = Strings.Trim(Extension);
			Extension = Strings.UCase(Extension);
			if (Strings.Left(Extension, 1) != ".")
				Extension = "." + Extension;
			i = Strings.Len(Extension);
			sRetStr = Strings.Left(sRetStr, l - i) + Extension;
			i = Strings.InStr(1, sRetStr, Extension);
			if (i > 0) {
				functionReturnValue = Strings.Left(sRetStr, i - 1);
			} else {
				functionReturnValue = sRetStr;
			}
			return functionReturnValue;
		}


		public static short FindFirstNum(ref string s)
		{
			short functionReturnValue = 0;

			short i = 0;
			string Nums = null;

			Nums = "0123456789";
			i = 1;
			while (i < Strings.Len(s)) {
				if (Strings.InStr(1, Nums, Strings.Mid(s, i, 1)) > 0) {
					functionReturnValue = i;
					return functionReturnValue;
				}
				i = Convert.ToInt16(i + 1);
			}
			functionReturnValue = 0;
			return functionReturnValue;

		}


		public static short MFSIIColors_GetTotalNumber()
		{
			return MFSIIColors_TOTAL;
		}


		public static int MFSIIColors_GetVBConstant(ref short ColorCode)
		{
			int functionReturnValue = 0;
			switch (ColorCode) {
				case 0:
					functionReturnValue = 190;
					// Grey
					break;
				case 1:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Black);
					break;
				case 2:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
					break;
				case 3:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Lime);
					break;
				case 4:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow);
					break;
				case 5:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Blue);
					break;
				case 6:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Magenta);
					break;
				case 7:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Cyan);
					break;
				default:
					functionReturnValue = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
					break;
			}
			return functionReturnValue;
		}


		public static string MFSIIColors_GetName(ref short ColorCode)
		{
			string functionReturnValue = null;
			switch (ColorCode) {
				case 0:
					functionReturnValue = "Grey";
					break;
				case 1:
					functionReturnValue = "Black";
					break;
				case 2:
					functionReturnValue = "Red";
					break;
				case 3:
					functionReturnValue = "Green";
					break;
				case 4:
					functionReturnValue = "Yellow";
					break;
				case 5:
					functionReturnValue = "Blue";
					break;
				case 6:
					functionReturnValue = "Magenta";
					break;
				case 7:
					functionReturnValue = "Cyan";
					break;
				default:
					functionReturnValue = "White";
					break;
			}
			return functionReturnValue;
		}


		public static void DelayUsingVBTimer(ref float DelayTimeSecs)
		{
			float StartTime = 0;

			StartTime = (float)DateAndTime.Timer;
			while (((DateAndTime.Timer - StartTime) < DelayTimeSecs)) {
			}

		}


		public static void DelayWithEvents(ref int DelayTime)
		{
			int StartTime = 0;
			int Interval = 0;

			System.Windows.Forms.Application.DoEvents();
			StartTime = GetTickCount();
			Interval = GetTickCount() - StartTime;
			while (Interval < DelayTime) {
				if ((Interval % 50) == 0)
					System.Windows.Forms.Application.DoEvents();
				// Service screen events every 50 ms
				Interval = GetTickCount() - StartTime;
			}
		}


		public static bool OS_Is_WinNT()
		{
            
                bool functionReturnValue = false;

                OSVERSIONINFO osi = default(OSVERSIONINFO);
                int ret = 0;
                try
                {
                osi.dwOSVersionInfoSize = 148;
                osi.szCSDVersion = Strings.Space(128).ToCharArray();

                ret = GetVersionEx(ref osi);

                functionReturnValue = ((osi.dwPlatformId == VER_PLATFORM_WIN32_NT) & (osi.dwMajorVersion < 5));
                return functionReturnValue;
            }
            catch (Exception)
            {
                string err=Information.Err().Description;

			    DisplayErrorMessage(ref err);
			    functionReturnValue = false;
			    return functionReturnValue;
            }
			// >= 5 is Win2000 or other
		}

// Function returns TRUE if OS is not a member of NT family.
// Win95, Win98, WinME should all return TRUE.
//
		public static bool OS_Is_Not_WinNT_Family()
		{
			bool functionReturnValue = false;
			OSVERSIONINFO osi = default(OSVERSIONINFO);
			int ret = 0;

            try
            {
                osi.dwOSVersionInfoSize = 148;
                osi.szCSDVersion = Strings.Space(128).ToCharArray();

                ret = GetVersionEx(ref osi);

                functionReturnValue = (osi.dwPlatformId == VER_PLATFORM_WIN32_WINDOWS);
                return functionReturnValue;
            }
            catch (Exception)
            {
                string err = Information.Err().Description;

                DisplayErrorMessage(ref err);
			    functionReturnValue = false;
			    return functionReturnValue;
            }
			
		}

		public static bool IsRuntime()
		{
			bool functionReturnValue = false;

			Debug.Print("0 / 0");
			if (Information.Err().Number==0) {
				functionReturnValue = false;
			} else {
				functionReturnValue = true;
			}
			return functionReturnValue;
		}

// Function for check if the tab key was toggled.
//
		public static bool CheckForTab()
		{
			bool functionReturnValue = false;
			short iRetVal = 0;
            try
            {
                functionReturnValue = false;
                int tab = (int)System.Windows.Forms.Keys.Tab;
                iRetVal = GetKeyState(tab);
                if (iRetVal == -128 | iRetVal == -127)
                    functionReturnValue = true;
                return functionReturnValue;
            }
            catch (Exception)
            {
                if (Information.Err().Number==0)
                {
                    string err=Information.Err().Description;
				    DisplayErrorMessage(ref err);
                }
			return functionReturnValue;
            }
			
		}


// -------------------------------------------------------------------------------------------------------------------
//
//
//  GetRegKeyValue
//
//  Reads a registry key value and returns it as a string.
//
// -------------------------------------------------------------------------------------------------------------------
//
		public static bool GetRegKeyValue(ref int KeyRoot, ref string KeyName, ref string SubKeyRef, ref string KeyVal)
		{
			bool functionReturnValue = false;
			int i = 0;
			// Loop Counter
			int rc = 0;
			// Return Code
			int hKey = 0;
			// Handle To An Open Registry Key
			//
			int KeyValType = 0;
			// Data Type Of A Registry Key
			string tmpVal = null;
			// Tempory Storage For A Registry Key Value
			int KeyValSize = 0;
			// Size Of Registry Key Variable
			//------------------------------------------------------------
			// Open RegKey Under KeyRoot {HKEY_LOCAL_MACHINE...}
			//------------------------------------------------------------
            int keyallaccess = (int)KEY_ALL_ACCESS;
            rc = RegOpenKeyEx(KeyRoot, KeyName, 0, keyallaccess, ref hKey);
			// Open Registry Key

			if ((rc != ERROR_SUCCESS))
				goto GetKeyError;
			// Handle Error...

			tmpVal = new string(Strings.Chr(0), 1024);
			// Allocate Variable Space
			KeyValSize = 1024;
			// Mark Variable Size

			//------------------------------------------------------------
			// Retrieve Registry Key Value...
			//------------------------------------------------------------
			rc = RegQueryValueEx(hKey, SubKeyRef, 0, ref KeyValType, tmpVal, ref KeyValSize);
			// Get/Create Key Value

			if ((rc != ERROR_SUCCESS))
				goto GetKeyError;
			// Handle Errors

			// Win95 Adds Null Terminated String...
			if ((Strings.Asc(Strings.Mid(tmpVal, KeyValSize, 1)) == 0)) {
				tmpVal = Strings.Left(tmpVal, KeyValSize - 1);
				// Null Found, Extract From String
			// WinNT Does NOT Null Terminate String...
			} else {
				tmpVal = Strings.Left(tmpVal, KeyValSize);
				// Null Not Found, Extract String Only
			}
			//------------------------------------------------------------
			// Determine Key Value Type For Conversion...
			//------------------------------------------------------------
			switch (KeyValType) {
				// Search Data Types...
				case REG_SZ:
					// String Registry Key Data Type
					KeyVal = tmpVal;
					// Copy String Value
					break;
				case REG_DWORD:
					// Double Word Registry Key Data Type
					// Convert Each Bit
					for (i = Strings.Len(tmpVal); i >= 1; i += -1) {
						KeyVal = KeyVal + Conversion.Hex(Strings.Asc(Strings.Mid(tmpVal, i, 1)));
						// Build Value Char. By Char.
					}

#pragma warning disable CS0618 // Type or member is obsolete
                    KeyVal = VB.Compatibility.VB6.Support.Format("&h" + KeyVal);
#pragma warning restore CS0618 // Type or member is obsolete
                    // Convert Double Word To String
                    break;
			}

			functionReturnValue = true;
			// Return Success
			rc = RegCloseKey(hKey);
			return functionReturnValue;
			GetKeyError:
			// Close Registry Key
			// Exit

			// Cleanup After An Error Has Occured...
			KeyVal = "";
			// Set Return Val To Empty String
			functionReturnValue = false;
			// Return Failure
			rc = RegCloseKey(hKey);
			return functionReturnValue;
			// Close Registry Key
		}
	}
}
