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
    public partial class frmAbout : Form
    {
        public frmAbout()
        {
            InitializeComponent();
        }


        // Reg Key Security Options...
        const int KEY_ALL_ACCESS = 0x2003f;


        // Reg Key ROOT Types...
        const int HKEY_LOCAL_MACHINE = unchecked((int)0x80000002);
        const short ERROR_SUCCESS = 0;
        // Unicode nul terminated string
        const short REG_SZ = 1;
        // 32-bit number
        const short REG_DWORD = 4;


        const string gREGKEYSYSINFOLOC = "SOFTWARE\\Microsoft\\Shared Tools Location";
        const string gREGVALSYSINFOLOC = "MSINFO";
        const string gREGKEYSYSINFO = "SOFTWARE\\Microsoft\\Shared Tools\\MSINFO";
        const string gREGVALSYSINFO = "PATH";
        [DllImport("advapi32", EntryPoint = "RegOpenKeyExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int phkResult);
        //private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int hKeyHandle);

        [DllImport("advapi32", EntryPoint = "RegQueryValueExA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int RegQueryValueEx(int hKey, string lpValueName, int lpReserved, ref int lpType, string lpData, ref int lpcbData);
        [DllImport("advapi32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int RegCloseKey(int hKey);

        private void frmAbout_Load(System.Object eventSender, System.EventArgs eventArgs)
        {
            System.Windows.Forms.Form form = this;
            Module1.Language.LoadResStrings(ref form);
            lblVersion.Text = "Version " + DS7Cart.MyProject.Application.Info.Version.Major + "." + DS7Cart.MyProject.Application.Info.Version.Minor;
            if (DS7Cart.MyProject.Application.Info.Version.Revision != 0)
                lblVersion.Text = lblVersion.Text + "." + DS7Cart.MyProject.Application.Info.Version.Revision;
            this.Text = "TA CART";
            //App.Title
            lblTitle.Text = "TA CART";
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdSysInfo_Click(object sender, EventArgs e)
        {
            StartSysInfo();
        }


        public void StartSysInfo()
        {

            try
            {
                //int rc = 0;
                string SysInfoPath = null;


                // Try To Get System Info Program Path\Name From Registry...
                int hkey = HKEY_LOCAL_MACHINE;
                string val1 = gREGKEYSYSINFO;
                string val2 = gREGVALSYSINFO;
                string val3 = gREGKEYSYSINFOLOC;
                string val4 = gREGVALSYSINFOLOC;
                if (GetKeyValue(ref hkey, ref val1, ref val2, ref SysInfoPath))
                {
                    // Try To Get System Info Program Path Only From Registry...
                }
                else if (GetKeyValue(ref hkey, ref val3, ref val4, ref SysInfoPath))
                {
                    // Validate Existance Of Known 32 Bit File Version

                    if ((!string.IsNullOrEmpty(FileSystem.Dir(SysInfoPath + "\\MSINFO32.EXE"))))
                    {
                        SysInfoPath = SysInfoPath + "\\MSINFO32.EXE";


                        // Error - File Can Not Be Found...
                    }
                    //else
                    //{
                    //    goto SysInfoErr;
                    //}
                    // Error - Registry Entry Can Not Be Found...
                }
                //else
                //{
                //    goto SysInfoErr;
                //}


                Interaction.Shell(SysInfoPath, AppWinStyle.NormalFocus);


                return;
            }
            catch (Exception)
            {
                //SysInfoErr;
                Interaction.MsgBox("System Information Is Unavailable At This Time", MsgBoxStyle.OkOnly);
            }

            //

        }


        public bool GetKeyValue(ref int KeyRoot, ref string KeyName, ref string SubKeyRef, ref string KeyVal)
        {
            bool functionReturnValue = false;
            int i = 0;
            // Loop Counter
            int rc = 0;
            // Return Code
            int hKey=0;
            // Handle To An Open Registry Key
            //int hDepth = 0;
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
            
            rc = RegOpenKeyEx(KeyRoot, KeyName, 0, KEY_ALL_ACCESS, ref hKey);
            //private static extern int RegOpenKeyEx(int hKey, string lpSubKey, int ulOptions, int samDesired, ref int phkResult);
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
            string val = Strings.Chr(0).ToString();
            int length = Strings.InStr(tmpVal, val) - 1;
            tmpVal = Strings.Left(tmpVal, length);
            //------------------------------------------------------------
            // Determine Key Value Type For Conversion...
            //------------------------------------------------------------
            switch (KeyValType)
            {
                // Search Data Types...
                case REG_SZ:
                    // String Registry Key Data Type
                    KeyVal = tmpVal;
                    // Copy String Value
                    break;
                case REG_DWORD:
                    // Double Word Registry Key Data Type
                    // Convert Each Bit
                    for (i = Strings.Len(tmpVal); i >= 1; i += -1)
                    {
                        KeyVal = KeyVal + Conversion.Hex(Strings.Asc(Strings.Mid(tmpVal, i, 1)));
                        // Build Value Char. By Char.
                    }

                    KeyVal = Microsoft.VisualBasic.Compatibility.VB6.Support.Format("&h" + KeyVal);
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

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }


    }
}
