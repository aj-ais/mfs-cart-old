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
	static class VBHASP1
	{
//
//  Visual Basic demonstration program for:
//
//     HASP-3, HASP36, MemoHASP, MemoHASP36,
//     TimeHASP, TimeHASP-4
//     NetHASP, NetHASP36
//     HASP-4
//
//  Implemented for Visual Basic under Win32.
//


// A list of HASP and MemoHASP Services.
		public const short IS_HASP = 1;
		public const short GET_HASP_CODE = 2;
		public const short READ_MEMO = 3;
		public const short WRITE_MEMO = 4;
		public const short GET_HASP_STATUS = 5;
		public const short GET_ID_NUM = 6;
		public const short READ_MEMO_BLOCK = 50;
		public const short WRITE_MEMO_BLOCK = 51;
		public const short ENCODE_DATA = 60;
		public const short DECODE_DATA = 61;

// A list of TimeHASP Services.
		public const short TIMEHASP_SET_TIME = 70;
		public const short TIMEHASP_GET_TIME = 71;
		public const short TIMEHASP_SET_DATE = 72;
		public const short TIMEHASP_GET_DATE = 73;
		public const short TIMEHASP_WRITE_MEMORY = 74;
		public const short TIMEHASP_READ_MEMORY = 75;
		public const short TIMEHASP_WRITE_BLOCK = 76;
		public const short TIMEHASP_READ_BLOCK = 77;
		public const short TIMEHASP_GET_ID_NUM = 78;

// A list of NetHASP Services.
		public const short NET_LAST_STATUS = 40;
		public const short NET_GET_HASP_CODE = 41;
		public const short NET_LOGIN = 42;
		public const short NET_LOGOUT = 43;
		public const short NET_READ_WORD = 44;
		public const short NET_WRITE_WORD = 45;
		public const short NET_GET_ID_NUMBER = 46;
		public const short NET_SET_IDLE_TIME = 48;
		public const short NET_READ_MEMO_BLOCK = 52;
		public const short NET_WRITE_MEMO_BLOCK = 53;
		public const short NET_SET_SERVER_BY_NAME = 96;
		public const short NET_ENCODE_DATA = 88;
		public const short NET_DECODE_DATA = 89;

// NetHASP error codes
		public const short NET_READ_ERROR = 131;
		public const short NET_WRITE_ERROR = 132;

// Error Codes
		public const short OK = 0;
		public const short DATA_TOO_SHORT = -7;
		public const short HARDWARE_NOT_SUPPORTED = -8;
		public const short INVALID_POINTER = -9;

// Error Strings
		public const string STR_DATA_TOO_SHORT = "Data to Encode/Decode is too short.";
		public const string STR_HARDWARE_NOT_SUPPORTED = "Not a Marvin plug.";
		public const string STR_INVALID_POINTER = "Buffer pointer is invalid.";
		public const string STR_ENCODE_SUCCEEDED = "Encode Data OK.";
		public const string STR_DECODE_SUCCEEDED = "Decode Data OK.";

		public const string NO_HASP = "HASP plug not found !";

// A list of LptNum codes for the different types of keys
		public const short LPT_IBM_ALL_HASP25 = 0;
		public const short LPT_IBM_ALL_HASP36 = 50;
		public const short LPT_NEC_ALL_HASP36 = 60;

//MemoHASP maximum block size
		public const short MEMO_BUFFER_SIZE = 20;

//TimeHASP maximum block size
		public const short TIME_BUFFER_SIZE = 16;

// Show parameters

		public static Microsoft.VisualBasic.Compatibility.VB6.FormShowConstants MODAL = Microsoft.VisualBasic.Compatibility.VB6.FormShowConstants.Modal;

		public static Microsoft.VisualBasic.Compatibility.VB6.FormShowConstants MODELESS = Microsoft.VisualBasic.Compatibility.VB6.FormShowConstants.Modeless;

		public const short max_int = 32767;

// hasp() function parameters
		public static short ProgramNum;
		public static short Service;
		public static short SeedCode;
		public static short LptNum;
		public static short Passw1;
		public static short Passw2;
		public static int p3;
		public static int p1;
		public static int p2;
		public static int p4;

//
// The HASP memory buffer type.
//
		public struct HBuff
		{
			
			[VBFixedString(500), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 500)]
			public char[] txt;
		}

//
// The TimeHASP memory buffer type.
//
		public struct HTimeBuff
		{
			
			[VBFixedString(20), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 20)]
			public char[] txt;
		}

//
// The HASP Enc/Dec Buffer type.
//
		public struct HEncDecBuffer
		{
			
			[VBFixedString(4096), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 4096)]
			public char[] txt;
		}

// The Encode\Decode buffer.
		public static HEncDecBuffer EncodeDecodeBuffer;

// The MemoHasp buffer.
		public static HBuff MemoHaspBuffer;

// The TimeHasp buffer.
		public static HTimeBuff TimeHaspBuffer;
		[DllImport("haspvb32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

//
// Use this declaration to call the hasp() routine directly.
//

// The main hasp API function

		public static extern void hasp(int Service, int seed, int lpt, int pass1, int pass2, ref int retcode1, ref int retcode2, ref int retcode3, ref dynamic retcode4);
		[DllImport("haspvb32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

// WriteHaspBlock function prepares memory for the WriteBlock service

		public static extern void WriteHaspBlock(int Service, ref dynamic Buff, int Length);
		[DllImport("haspvb32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

// ReadHaspBlock function prepares memory for the WriteBlock service

        public static extern void ReadHaspBlock(int Service, ref dynamic Buff, int Length);
		[DllImport("haspvb32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

// SetEncDecBlock function prepares memory for the Encode and Decode services

        public static extern void SetEncDecBlock(ref dynamic Buff, int Length);
		[DllImport("haspvb32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

// GetEncDecBlock function retrieves Encoded/Decoded block from memory

        public static extern void GetEncDecBlock(ref dynamic Buff, int Length);

		public static short LongToInteger(ref int X)
		{

			int i = 0;

			i = X & Convert.ToInt32(65535);
			if (i > 32767)
				i = i - 65536;
			return (short)i;
		}
	}
}
