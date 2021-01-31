using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using Microsoft.VisualBasic.Compatibility.VB6;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
 
namespace DS7Cart
{
    public class clsLanguage
    {
        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int GetUserDefaultLCID();
        private const string LANG_ENU = "Enu";
        private const string LCID_ENU = "409";

        private string StartupLangId;
        private bool bSatellite;
        //private VsLang.Lang cSatellite;

        private string[] arrayLanguage = new string[101];
        private string[] arrayLangId = new string[101];
        private string[] arrayLCID = new string[101];
        private int nLanguages;
        private int nCurrentLangIdx;

        // Valid after each GetString
        public bool bNotInTranslation;
        // Valid after each GetString
        public bool bNotInResource;
        private const bool bDebug = false;

        private string sLocale;



        private void Class_Initialize_Renamed()
        {

            CRegistry reg = null;


            nLanguages = 0;

            // Read Startup locale id from registry
            reg = new CRegistry();
            string text = "Software\\Advanced Assembly Group\\Visual Supervisor";
            bool value = true;
            CRegistry.RegistrySection regSection = CRegistry.RegistrySection.CurrentUser;
            reg.OpenKey(ref regSection, ref text, value);

            string nulvalue = "";
            StartupLangId = reg.ReadValue(sLocale, nulvalue);

            if (string.IsNullOrEmpty(StartupLangId))
            {
                StartupLangId = Conversion.Hex(GetUserDefaultLCID());

                StartupLangId = Convert.ToString(GetLangIdFromLCID(ref StartupLangId));
            }

            reg.CloseKey();

            reg = null;


        }
        public clsLanguage() : base()
        {
            Class_Initialize_Renamed();
        }



        private void Class_Terminate_Renamed()
        {

        }

        ~clsLanguage()
        {
            Class_Terminate_Renamed();
        }


        public int NumberOfLanguages()
        {
            string str_Renamed = null;

            nLanguages = 0;
            arrayLanguage[nLanguages] = "English";
            arrayLangId[nLanguages] = LANG_ENU;
            arrayLCID[nLanguages] = LCID_ENU;
            nCurrentLangIdx = nLanguages;
            nLanguages += 1;
            while (!string.IsNullOrEmpty(str_Renamed))
            {
                if (!string.IsNullOrEmpty(str_Renamed))
                {
                    if (StartupLangId == arrayLangId[nLanguages])
                    {
                        nCurrentLangIdx = nLanguages;
                    }

                    if (Strings.UCase(arrayLangId[nLanguages]) != Strings.UCase(LANG_ENU))
                    {
                        nLanguages += 1;
                    }
                }

                str_Renamed = FileSystem.Dir();
            }
            return nLanguages;
        }

        private object GetLangIdFromLCID(ref string strLCID)
        {
            object functionReturnValue = null;
            int nLang = 0;
            int Idx = 0;


            functionReturnValue = LANG_ENU;
            nLang = NumberOfLanguages();
            for (Idx = 0; Idx <= nLang - 1; Idx++)
            {
                if (arrayLCID[Idx] == strLCID)
                {
                    functionReturnValue = arrayLangId[Idx];
                }
            }
            return functionReturnValue;
        }

        public string GetLanguageName(ref int LangIndex)
        {
            string functionReturnValue = null;
            if (LangIndex < nLanguages)
            {
                functionReturnValue = arrayLanguage[LangIndex];
            }
            else
            {
                functionReturnValue = "";
            }
            return functionReturnValue;
        }

        private void SaveLocale(ref string strLangId)
        {
            CRegistry reg = null;

            // Read Startup locale id from registry
            reg = new CRegistry();
            string text = "Software\\Advanced Assembly Group\\Visual Supervisor";
            bool value = true;
            CRegistry.RegistrySection cUser = CRegistry.RegistrySection.CurrentUser;
            reg.OpenKey(ref cUser, ref text, value);
            StartupLangId = strLangId;
            reg.WriteValue(ref sLocale, ref StartupLangId);
            reg.CloseKey();

            reg = null;
        }

        public int GetCurrentLangIdx()
        {
            return nCurrentLangIdx;
        }

        public string GetCurrentLanguageName()
        {
            return arrayLanguage[nCurrentLangIdx];
        }

        public string GetCurrentLangId()
        {
            return arrayLangId[nCurrentLangIdx];
        }

        public string GetCurrentLCID()
        {
            return arrayLCID[nCurrentLangIdx];
        }

}
