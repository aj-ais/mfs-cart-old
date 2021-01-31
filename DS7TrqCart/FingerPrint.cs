using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace DS7Cart
{
	internal class FingerPrint
	{

		private string boardID()
		{
			// Code to read card serial number



			//'Look for serial number
			//Dim d As NationalInstruments.DAQmx.Device
			//'Dim lngSerialNumber As Long = serialNumber.SerialNumber

			//Dim testx As String
			//For Each testx In DaqSystem.Local.Devices
			//    d = DaqSystem.Local.LoadDevice(testx)
			//    'Debug.Print("DeviceName: " & testx & " Serial: " & Hex(d.SerialNumber))
			//Next
			return "136159C";
		}

		private string macId()
		{
			//Return identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled")
			//macId = GetIP2()
			return GetMacAddress();
		}

//  Function GetIP2() As String
//        ' Return IP Address
//        ' CODE NOT USED but it is good code
//        Dim myMacAddress As String
//        Dim MaxMacAddress As String
//        Dim theNetworkInterfaces() As System.Net.NetworkInformation.NetworkInterface = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
//
//        For Each currentInterface As System.Net.NetworkInformation.NetworkInterface In theNetworkInterfaces
//            'MessageBox.Show(currentInterface.GetPhysicalAddress().ToString())
//            myMacAddress = currentInterface.GetPhysicalAddress().ToString()
//            If myMacAddress.Length = 12 Then
//                'Debug.Print(myMacAddress)
//                If Val("&h" & myMacAddress) > Val("&h" & MaxMacAddress) Then
//                    MaxMacAddress = myMacAddress
//                End If
//            End If
//        Next
//        GetIP2 = MaxMacAddress
//        'Dim hostName As String = Dns.GetHostName()
//        'Dim host As IPHostEntry = Dns.GetHostEntry(hostName)
//        'GetIP2 = ""
//        'For Each hostIP As System.Net.IPAddress In host.AddressList
//        '    GetIP2 = hostIP.ToString
//        '    If GetIP2 <> "" Then Exit For
//        'Next
//
//    End Function

		public string GetMacAddress()
		{
			string functionReturnValue = null;

			string sOutput = null;
            MFSIISecurity.PROCESS_INFORMATION proc = default(MFSIISecurity.PROCESS_INFORMATION);
			int ret = 0;
            MFSIISecurity.STARTUPINFO Start = default(MFSIISecurity.STARTUPINFO);
            MFSIISecurity.SECURITY_ATTRIBUTES sa = default(MFSIISecurity.SECURITY_ATTRIBUTES);
			int hReadPipe = 0;
			//The handle used to read from the pipe.
			int hWritePipe = 0;
			//The pipe where StdOutput and StdErr will be sent.
			int lngBytesRead = 0;
			Microsoft.VisualBasic.Compatibility.VB6.FixedLengthString sBuffer = new Microsoft.VisualBasic.Compatibility.VB6.FixedLengthString(256);
			int Lc1 = 0;
			int Lc2 = 0;
			string Chk = null;
			string ExeLine = null;
			string MacAdd = null;
			string NewMacAdd = null;
			short fl7 = 0;
			object lc = null;
			short Lp = 0;


			ExeLine = "IpConfig /ALL";
			sa.nLength = Strings.Len(sa);
			//sa.bInheritHandle = true;
            sa.bInheritHandle = 1;

			
            int val = 0;
            dynamic val1 = Convert.ToInt32(sa);
            ret = MFSIISecurity.CreatePipe(ref hReadPipe, ref hWritePipe, ref val1, val);
			if (ret == 0) {
				return functionReturnValue;
				//MsgBox "CreatePipe failed. Error: " & Err.LastDllError
			}

			Start.cb = Strings.Len(Start);
			Start.dwFlags = MFSIISecurity.STARTF_USESTDHANDLES | MFSIISecurity.STARTF_USESHOWWINDOW;

			// Redirect the standard output and standard error to the same pipe
			Start.hStdOutput = hWritePipe;
			Start.hStdError = hWritePipe;
			Start.wShowWindow = MFSIISecurity.SW_HIDE;

			// Start the shelled application
			int val_0 = 0;
            int val_true = Convert.ToInt32(true);
            dynamic dyn_sa = sa;
            dynamic dyn_start = Start;
            dynamic dyn_proc = proc;
            ret = MFSIISecurity.CreateProcessA(val_0, ExeLine, ref dyn_sa, ref dyn_sa, val_true, MFSIISecurity.NORMAL_PRIORITY_CLASS, val_0, val_0, ref dyn_start, ref dyn_proc);
			if (ret == 0) {
				return functionReturnValue;
				//MsgBox "CreateProcess failed. Error: " & Err.LastDllError
			}

			// The handle wWritePipe has been inherited by the shelled application
			// so we can close it now
			MFSIISecurity.CloseHandle(hWritePipe);

			sOutput = "";

			// Read the characters that the shelled application
			// has outputted 256 characters at a time
			do {
				ret = MFSIISecurity.ReadFile(hReadPipe, sBuffer.Value, 256, ref lngBytesRead, 0);
				sOutput = sOutput + Strings.Left(sBuffer.Value, lngBytesRead);
			} while (ret != 0);
			//if ret = 0 then there is no more characters to read

			fl7 = (short)FileSystem.FreeFile();
			FileSystem.FileOpen(fl7, DS7Cart.MyProject.Application.Info.DirectoryPath + "\\MacAddress.Dat", OpenMode.Output);
			FileSystem.PrintLine(fl7, sOutput);
			FileSystem.FileClose(fl7);

			// Put in this line so that it would find the 1st network adapter in the output and not the first one in the list.
			// switching between PS2 keyboard and USB would cause the two network adapters to change position in the output from Ipconfig /all
			
			lc = Strings.InStr(sOutput, "Connection:");
			// If it didn't find "Connection:" then just start from the beginning.
			
			if (lc == (object)0)
				lc = 1;
			
			string text="Physical Address";
            Lc1 = Strings.InStr((int)lc, sOutput, text);

			if (Lc1 > 0) {

				Lc2 = Strings.InStr(Lc1, sOutput, ":");

				MacAdd = Strings.Mid(sOutput, Lc2 + 2, 17);

				for (Lp = 1; Lp <= Strings.Len(MacAdd); Lp++) {
					Chk = Strings.Mid(MacAdd, Lp, 1);
					if (Chk != "-") {
						NewMacAdd = NewMacAdd + Chk;
					}
				}

				functionReturnValue = NewMacAdd;

			} else {

				functionReturnValue = "";
				Interaction.MsgBox("Was not able to read Mac Address");

			}
			return functionReturnValue;

			//   lc = InStr(UCase$(sOutput), "IP ADDRESS")
			//   If lc > 0 Then
			//      Lc2 = InStr(lc, sOutput, ":")
			//      IpAddress$ = Trim$(Mid$(sOutput, Lc2 + 2, 19))
			//   End If

			//   CloseHandle proc.hProcess
			//   CloseHandle proc.hThread
			//   CloseHandle hReadPipe

		}

		public string Value()
		{
			string output = null;
			//Dim SHA As New SHA1Managed
			string tmpOutput = null;
			short i = 0;
			string output2 = null;
			short lc = 0;
			//output = output & cpuId()
			//output = output & biosId()
			//output = output & diskId()
			//output = output & baseId()
			//output = output & videoId()
			output = macId();
			output2 = boardID();
			lc = (short)Strings.Len(output);
			if (lc > Strings.Len(output2))
                lc = (short)Strings.Len(output2);
			for (i = 1; i <= lc; i++) {
				tmpOutput = tmpOutput + Strings.Mid(output, i, 1) + Strings.Mid(output2, i, 1);
			}
			//tmpOutput = BaseToDecimal(output, 26)
			//tmpOutput = Convert.ToBase64String(SHA.ComputeHash(ASCIIEncoding.ASCII.GetBytes(output)))
			//tmpOutput = HttpUtility.UrlEncode(tmpOutput).Replace("%", "").ToUpper.Substring(0, 12)
			//tmpOutput = ""
			//tmpOutput = URLencshort(output)

			//Debug.Print("cpuID:" & cpuId())
			//Debug.Print("biosID:" & biosId())
			//Debug.Print("diskID:" & diskId())
			//Debug.Print("baseId:" & baseId())
			//Debug.Print("videoID:" & videoId())
			//Debug.Print("macID:" & macId())
			//Debug.Print("boardID:" & boardID())
			//Debug.Print("Combined:" & output)
			//Debug.Print("Hashed:" & tmpOutput)
			//Return HttpUtility.UrlEncode(tmpOutput).Replace("%", "")
			return tmpOutput;

			// EXAMPLE:
			//cpuID:BFE9FBFF000006EC
			//biosID:Dell Inc.A064BTHCB120070712000000.000000+000DELL   - 27d7070c
			//diskID:ST910021AS(Standard disk drives)4000001524255
			//baseId:Dell Inc.Base Board.4BTHCB1.              .
			//videoID:6.14.10.6783ATI MOBILITY RADEON X1800
			//macID:00:15:C5:3C:65:F5
			//boardID:0x136159C
			//Combined:BFE9FBFF000006ECDell Inc.A064BTHCB120070712000000.000000+000DELL   - 27d7070cST910021AS(Standard disk drives)4000001524255Dell Inc.Base Board.4BTHCB1.              .6.14.10.6783ATI MOBILITY RADEON X180000:15:C5:3C:65:F5
			//Hashed: tdMSaw4eLPuY2S1SnIXRG9JJYGo3d

		}
	}
}
