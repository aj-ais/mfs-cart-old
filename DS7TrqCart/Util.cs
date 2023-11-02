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



		public static void DisplayErrorMessage(ref string Msg)
		{

            Interaction.MsgBox(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);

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






		public static string TrimPathAndExtensionsFromFilename(string s)
		{
			string functionReturnValue = null;
            short i = Convert.ToInt16(Strings.Len(s));
            short l = i;
            string sRetStr;
            while (i > 0)
            {
                if (Strings.Mid(s, i, 1) == "\\")
                {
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
			} 
			else
            {
				functionReturnValue = sRetStr; 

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
			// String is invalid if:
			//    - It is a null string
			//    - It contains only blanks
			//    - It contains a character that is invalid for a file name,
			//      or is invalid for an ADO connection string.
			//

			bool bAllBlanks = true;
			int StringLen = Convert.ToInt16(Strings.Len(s));
			if (StringLen == 0)
				return false;

			string BadChars = "~.\\/:*?\"<>|;";
			int i = 1;
			while (i <= StringLen) {
				string Ch = Strings.Mid(s, i, 1);
				if (Strings.InStr(1, BadChars, Ch) > 0) {
					return false;
				}
				if (Ch != " ") {
					bAllBlanks = false;
				}
				i = Convert.ToInt16(i + 1);
			}

			if (bAllBlanks)
				return false;

			return true;

		}









		public static string Convert290ToVsUnits(ref string Units290)
		{
			string functionReturnValue = null;

			switch (Units290.ToLower()) {
				case "nm":
					functionReturnValue = "Nm";
					break;
				case "kgm":
					functionReturnValue = "kgm";
					break;
				case "kgcm":
					functionReturnValue = "kgcm";
					break;
				case "ftlb":
					functionReturnValue = "lb-ft";
					break;
				case "inlb":
					functionReturnValue = "lb-in";
					break;
				default:
					functionReturnValue = "****";
					break;
			}
			return functionReturnValue;

		}






		public static bool CheckCreateDbFileFromTemplate(string sFilename, string sTemplate)
		{
			bool rc = true; 
            try {
                
                if (string.IsNullOrEmpty(FileSystem.Dir(sFilename))) {
					FileSystem.FileCopy(sTemplate, sFilename);

					FileSystem.SetAttr(sFilename, FileAttribute.Normal);
				}
            }
            catch (Exception ex) {
                string text="Error create database file \"" + sFilename + "\"" + "\r\n" + ex.Message;
			    DisplayErrorMessage(ref text);
			    rc = false;
            }
			return rc;
		}





	}
}
