using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
 
namespace DS7Cart
{
	internal class CRegistry
	{
		[DllImport("kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Class Name:  CRegistry
//
// Description: The CRegistry class provides access to the Windows
//              Registry data. It encapsulates all the requisite API
//              calls to make it easier for programmers to get what they
//              need and not worry about how it happens.
//
// Modification history
//
//               8-28-2001. Added WriteValueExA function. (TH)
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// API Declarations
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

		private static extern int FileTimeToSystemTime(ref FILETIME lpFileTime, ref SYSTEMTIME lpSystemTime);
		[DllImport("kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int FileTimeToLocalFileTime(ref FILETIME lpFileTime, ref FILETIME lpLocalFileTime);
		[DllImport("advapi32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegCloseKey(int hKey);
		[DllImport("advapi32.dll", EntryPoint = "RegCreateKeyExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegCreateKeyEx(int hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, int samDesired, ref dynamic lpSecurityAttributes, ref int hKeyHandle, ref int lpdwDisposition);
		[DllImport("advapi32.dll", EntryPoint = "RegDeleteKeyA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegDeleteKey(int hKey, string lpSubKey);
		[DllImport("advapi32.dll", EntryPoint = "RegDeleteValueA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegDeleteValue(int hKey, string lpValueName);

        //[DllImport("advapi32.dll", EntryPoint = "RegOpenKeyExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        //private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int hKeyHandle);

        [DllImport("advapi32.dll", EntryPoint = "RegOpenKeyExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int hKeyHandle);
        //private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int phkResult);
       
        
        [DllImport("advapi32.dll", EntryPoint = "RegQueryInfoKeyA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

		private static extern int RegQueryInfoKey(int hKey, string lpClass, ref int lpcbClass, int lpReserved, ref int lpcSubKeys, ref int lpcbMaxSubKeyLen, ref int lpcbMaxClassLen, ref int lpcValues, ref int lpcbMaxValueNameLen, ref int lpcbMaxValueLen,
		ref int lpcbSecurityDescriptor, ref FILETIME lpftLastWriteTime);
		[DllImport("advapi32.dll", EntryPoint = "RegQueryValueExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
		private static extern int RegQueryValueExString(int hKey, string lpValueName, int lpReserved, ref int lpType, string lpData, ref int lpcbData);

       // [DllImport("advapi32.dll", EntryPoint = "RegSetValueExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
       //// private static extern int RegSetValueEx(int hKey, string lpValueName, int Reserved, int dwType, ref dynamic lpData, int cbData);
       // private static extern int RegSetValueEx(int hKey,
       //    [MarshalAs(UnmanagedType.LPStr)] string lpValueName,
       //     int Reserved,
       //     RegistryValueKind dwType,
       //    ref dynamic lpData,
       //     int cbData);

        [DllImport("advapi32.dll", SetLastError = true)]
        static extern int RegSetValueEx(
             int hKey,
             [MarshalAs(UnmanagedType.LPStr)]
     string lpValueName,
             int Reserved,
             RegistryValueKind dwType,
             IntPtr lpData,
             int cbData);

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Constant Declarations
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		private const short ERROR_SUCCESS = 0;

        private const int HKEY_CLASSES_ROOT = unchecked((int)0x80000000);
        private const int HKEY_CURRENT_CONFIG = unchecked((int)0x80000005);
        private const int HKEY_CURRENT_USER = unchecked((int)0x80000001);
        private const int HKEY_DYN_DATA = unchecked((int)0x80000006);
        private const int HKEY_LOCAL_MACHINE = unchecked((int)0x80000002);
        private const int HKEY_PERFORMANCE_DATA = unchecked((int)0x80000004);
        private const int HKEY_USERS = unchecked((int)0x80000003);

		private const short KEY_CREATE_SUB_KEY = 0x4;
		private const short KEY_ENUMERATE_SUB_KEYS = 0x8;
		private const short KEY_QUERY_VALUE = 0x1;
		private const short KEY_SET_VALUE = 0x2;
		private const short KEY_NOTIFY = 0x10;
		private const short KEY_CREATE_LINK = 0x20;
		private const short REG_OPTION_NON_VOLATILE = 0;
		private const short REG_SZ = 1;
		private const int STANDARD_RIGHTS_ALL = 0x1f0000;
		private const int SYNCHRONIZE = 0x100000;
		private const short REG_CREATED_NEW_KEY = 0x1;
		private const short REG_OPENED_EXISTING_KEY = 0x2;

		private const int KEY_ALL_ACCESS = ((STANDARD_RIGHTS_ALL | KEY_QUERY_VALUE | KEY_SET_VALUE | KEY_CREATE_SUB_KEY | KEY_ENUMERATE_SUB_KEYS | KEY_NOTIFY | KEY_CREATE_LINK));//);// & (!SYNCHRONIZE));


		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Type Declarations
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		private struct FILETIME
		{
			public int dwLowDateTime;
			public int dwHighDateTime;
		}

		private struct SYSTEMTIME
		{
			public short wYear;
			public short wMonth;
			public short wDayOfWeek;
			public short wDay;
			public short wHour;
			public short wMinute;
			public short wSecond;
			public short wMilliseconds;
		}

		private bool m_blnSelected;
		private int m_hCurrentKey;
		private RegistrySection m_lngCurrentSection;
		private string m_strCurrentKey;

		private string m_strKeyClass;
		private int m_lngSubKeyCount;
		private int m_lngMaxSubKeyLen;
		private int m_lngMaxClassLen;
		private int m_lngNumOfValues;
		private int m_lngMaxValueNameLen;
		private int m_lngMaxValueLen;
		private int m_lngSecurityDescriptor;
		private FILETIME m_typLastWriteTime;

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// This public enum allows calling code to pick one of these values
// using the IntelliSense technology. It also saves a ton of code since
// we don't have to match up a constant/boolean flag with the predefined
// constants.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public enum RegistrySection
		{
			ClassesRoot = CRegistry.HKEY_CLASSES_ROOT,
			CurrentConfig = CRegistry.HKEY_CURRENT_CONFIG,
			CurrentUser = CRegistry.HKEY_CURRENT_USER,
			DynamicData = CRegistry.HKEY_DYN_DATA,
			LocalMachine = CRegistry.HKEY_LOCAL_MACHINE,
			PerformaceData = CRegistry.HKEY_PERFORMANCE_DATA,
			Users = CRegistry.HKEY_USERS
		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Sub OpenKey
//
// This subroutine allows the caller to select a key in a
// particular hive. This key then stays open until 1) CloseKey
// is called, 2) OpenKey is called again, or 3) the object is
// terminated.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

		public void OpenKey(ref RegistrySection Section, ref string strKey, bool blnCreateNew = false)
		{
			int lngReturn = 0;
			int lngAction = 0;

			if (m_blnSelected == true) {
				CloseKey();
			}

			//
			// Remove any leading backslashes, since they cause the function to fail
			//
			if (Strings.Left(strKey, 1) == "\\") {
				strKey = Strings.Mid(strKey, 2);
			}

			//
			// Allow forward slashes, as they are a logical way to separate the keys
			//
			strKey = Strings.Replace(strKey, "/", "\\");
            int section = Convert.ToInt32(Section);
             
            lngReturn = RegOpenKeyEx(section, strKey, 0, KEY_QUERY_VALUE, ref m_hCurrentKey);

			if (lngReturn == ERROR_SUCCESS) {
				m_blnSelected = true;
				m_strCurrentKey = strKey;
				m_lngCurrentSection = Section;
			} else {
				if (blnCreateNew) {
                    int regOption = Convert.ToInt32(REG_OPTION_NON_VOLATILE);
                    int keyAccess = Convert.ToInt32(KEY_ALL_ACCESS);
                    dynamic dy = 0;
                    int currKey = m_hCurrentKey;
					lngReturn = RegCreateKeyEx((int)Section, strKey, 0, "", regOption, keyAccess, ref dy, ref m_hCurrentKey, ref lngAction);
					if (lngReturn == ERROR_SUCCESS) {
						m_blnSelected = true;
						m_strCurrentKey = strKey;
						m_lngCurrentSection = Section;
					} else {
						Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:OpenKey", "Failed to create key " + strKey + ".");
					}
				} else {
					Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:OpenKey", "Failed to open key " + strKey + ".");
					return;
				}
			}

		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Sub DeleteKey
//
// This subroutine deletes the current key, if it has no subkeys.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public void DeleteKey()
		{
			int lngReturn = 0;
			string strKey = null;

			strKey = m_strCurrentKey;
			// Mid(m_strCurrentKey, InStrRev(m_strCurrentKey, "\") + 1)
			CloseKey();
			lngReturn = RegDeleteKey(Convert.ToInt32(m_lngCurrentSection), strKey);
			if (lngReturn != ERROR_SUCCESS) {
				//Err.Raise vbObjectError + 2, "CRegistry:DeleteKey", "Failed to delete key " & strKey & "."
				return;
			}

		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Sub CloseKey
//
// This subroutine closes the current key, if necessary.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public void CloseKey()
		{
			if (m_hCurrentKey != 0) {
				RegCloseKey(m_hCurrentKey);
				m_blnSelected = false;
				m_strCurrentKey = "";
			}
		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Function ReadValue
//
// This function returns a value from the selected key and
// value specified. If no value is specified, the routine/API
// call will return the default value in the selected key.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public string ReadValue(string strValueName = "", string strDefault = "")
		{
			string functionReturnValue = null;

			string strBuffer = null;
			int lngLength = 0;
			int lngReturn = 0;

			if (!m_blnSelected) {
				Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:ReadValue", "No key is currently open.");
				return functionReturnValue;
			}

			strBuffer = Strings.Space(255);
			lngLength = 255;
            int val_1 = 0;
			lngReturn = RegQueryValueExString(m_hCurrentKey, strValueName, val_1, ref val_1, strBuffer, ref lngLength);
			if (lngReturn == ERROR_SUCCESS) {
				if (lngLength > 0) {
					functionReturnValue = Strings.Left(strBuffer, lngLength - 1);
				} else {
					functionReturnValue = "";
				}
			} else {
				//Err.Raise vbObjectError + 2, "CRegistry:ReadValue", "Failed to read value " & strValueName & " from Registry."
				functionReturnValue = strDefault;
				return functionReturnValue;
			}
			return functionReturnValue;

		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Sub WriteValueExA
//
// This function saves a value to the selected key and
// value specified.
//
// 8-28-2001 (TH)
// Modified function from WriteValue in CRegistry class. WriteValue has a limitation
// in that it will only write REG_SZ values. This function allows passing in a
// parameter specifying the value type for writing.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public void WriteValueExA(ref string strValueName, ref string strNewValue, ref string ValueType)
		{

			int lngReturn = 0;

			if (!m_blnSelected) {
                Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:WriteValue", "No key is currently open.");
				return;
			}
            dynamic strDyNewValue = strNewValue;
		//	lngReturn = RegSetValueEx(m_hCurrentKey, strValueName, 0, Convert.ToInt32(ValueType), ref strDyNewValue, Strings.Len(strNewValue));
			if (lngReturn != ERROR_SUCCESS) {
                Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:WriteValue", "Failed to write new value to " + strValueName + " from Registry.");
				return;
			}

		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Sub DeleteValue
//
// This function deletes a value from the selected key.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public void DeleteValue(ref string strValueName)
		{

			int lngReturn = 0;

			if (!m_blnSelected) {
				Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:DeleteValue", "No key is currently open.");
				return;
			}

			lngReturn = RegDeleteValue(m_hCurrentKey, strValueName);
			if (lngReturn != ERROR_SUCCESS) {
                Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:DeleteValue", "Failed to delete value " + strValueName + " from Registry.");
				return;
			}

		}

//UPGRADE_NOTE: Class_Terminate was upgraded to Class_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		private void Class_Terminate_Renamed()
		{
			CloseKey();
		}
        ~CRegistry()
        {
            Class_Terminate_Renamed();
        }
        //protected override void Finalize()
        //{
        //    Class_Terminate_Renamed();
        //    //base.Finalize();
        //}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Private Sub RefreshKeyInfo
//
// This subroutine calls the RegQueryInfoKey to retrieve information about
// the current key. This information is then read through this object's
// properties. This routine is called whenever a property is accessed.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		private void RefreshKeyInfo()
		{

			int lngReturn = 0;
			int lngKeyClassSize = 0;
			string strLongBinary = null;

			lngKeyClassSize = 255;
			m_strKeyClass = Strings.Space(lngKeyClassSize);

			lngReturn = RegQueryInfoKey(m_hCurrentKey, m_strKeyClass, ref lngKeyClassSize, 0, ref m_lngSubKeyCount, ref m_lngMaxSubKeyLen, ref m_lngMaxClassLen, ref m_lngNumOfValues, ref m_lngMaxValueNameLen, ref m_lngMaxValueLen,
			ref m_lngSecurityDescriptor, ref m_typLastWriteTime);

			if (lngReturn != ERROR_SUCCESS) {
				Information.Err().Raise(Constants.vbObjectError + 2, "CRegistry:RefreshKeyInfo", "Failed to retrieve key information.");
				return;
			}

			if (lngKeyClassSize > 0) {
				m_strKeyClass = Strings.Left(m_strKeyClass, lngKeyClassSize - 1);
			}



		}

		public string CurrentKey {
			get { return m_strCurrentKey; }
		}

		public string KeyClass {
			get {
				RefreshKeyInfo();
				return m_strKeyClass;
			}
		}

		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
//
// Public Property LastWriteTime
//
// This property returns the last time that data was written to this
// key. It has to do some conversions to change the number provided
// by the API into a normal time value that is legible.
//
		///'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
		public System.DateTime LastWriteTime {
			get {
				System.DateTime functionReturnValue = default(System.DateTime);
				SYSTEMTIME typSystemTime = default(SYSTEMTIME);
				FILETIME typLocalTime = default(FILETIME);
				int lngReturn = 0;

				 

				// This is in case something bad
				// is passed to the CDate function

				RefreshKeyInfo();

				//
				// Convert number to GMT time format
				//
				lngReturn = FileTimeToLocalFileTime(ref m_typLastWriteTime, ref typLocalTime);

				//
				// Convert GMT time to local time
				//
				lngReturn = FileTimeToSystemTime(ref typLocalTime, ref typSystemTime);

				//
				// Convert time structure to VB date format
				//
				var _with1 = typSystemTime;
				functionReturnValue = Convert.ToDateTime(_with1.wMonth + "/" + _with1.wDay + "/" + _with1.wYear + " " + _with1.wHour + ":" + _with1.wMinute + ":" + _with1.wSecond);
				return functionReturnValue;
			}
		}

		public int NumOfSubKeys {
			get {
				RefreshKeyInfo();
				return m_lngSubKeyCount;
			}
		}

		public int MaxSubkeyNameLength {
			get {
				RefreshKeyInfo();
				return m_lngMaxSubKeyLen;
			}
		}

		public int MaxClassNameLength {
			get {
				RefreshKeyInfo();
				return m_lngMaxClassLen;
			}
		}

		public int NumOfValues {
			get {
				RefreshKeyInfo();
				return m_lngNumOfValues;
			}
		}

		public int MaxValueNameLength {
			get {
				RefreshKeyInfo();
				return m_lngMaxValueNameLen;
			}
		}

		public int MaxValueLength {
			get {
				RefreshKeyInfo();
				return m_lngMaxValueLen;
			}
		}

		public int SecurityDescriptor {
			get {
				RefreshKeyInfo();
				return m_lngSecurityDescriptor;
			}
		}

		public int KeyHandle {
			get { return m_hCurrentKey; }
		}
	}
}
