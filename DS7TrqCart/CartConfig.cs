using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic;
using System.Linq;

namespace DS7Cart
{
    public class SecurityStatus
    {
        public bool isSecured; 
    }

    public static class CartConfig
    {
        public static bool pbolDisplayData2Grid;


        [DllImport("DS7Singleton.dll", EntryPoint = "EncriptString", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern void DS7EncriptString([MarshalAs(UnmanagedType.LPStr)]string str, [MarshalAs(UnmanagedType.LPStr)]StringBuilder encripted);

        [DllImport("DS7Singleton.dll", EntryPoint = "DecriptString", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern void DS7DecriptString([MarshalAs(UnmanagedType.LPStr)]string str, [MarshalAs(UnmanagedType.LPStr)]StringBuilder decripted);


        [DllImport("Kernel32", EntryPoint = "GetComputerNameA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int GetComputerName(string lpBuffer, ref int nSize);

        // Network name for this computer
        public static string sComputerName;
        public static string strPathFromBrowseForFolder;

        public class OPTool
        {
            public string ToolSerial { get; set; }
            public double MaxTorque { get; set; }
            public int index { get; set; }
        }

        public class ControllerAddressBase
        {
            public string IPAddress { get; set; }
            public int index { get; set; }
        }

        public class OPAddress : ControllerAddressBase
        {
            public int Port{ get; set; }
            public string Options { get; set; }
        }

        public static List<OPTool> listDSTR_Tools = new List<OPTool>();
        public static List<ControllerAddressBase> listDSTR_IPAddresses = new List<ControllerAddressBase>();
        public static List<ControllerAddressBase> listOPIPAddresses = new List<ControllerAddressBase>();

        public static List<ControllerAddressBase> listAddresses = new List<ControllerAddressBase>();

        public static ControllerAddressBase FindAddressByIndex(int index)
        {
            var rv = (from addr in listAddresses where index == addr.index select addr).SingleOrDefault();
            return rv; 

        } 

        //
        // ---- Currently active configuration settings
        //
        public struct CurrCfgType
        {
            public string SeqLibSQLfile;
            public string SeqLibRemoteSQLfile;

            public bool DoLogTraces;
        }
        public static CurrCfgType CurrCfg;


        //
        // ---- General Configuration Settings. These are saved in Registry
        //
        public enum ComFuncs
        {
            COMFUNC_290 = 0,
            COMFUNC_DATA_COLLECTION = 1,
            COMFUNC_BARCODE = 2,
            COMFUNC_TOTAL = 3
        }
        public struct ComFuncInfoType
        {
            public bool Enabled;
            public short PortNum;
            public string BAUD;
        }

        public struct GenCfgType
        {
            // Application type: "General", "Special#1", "Special#2", etc.
            public string AppType;
            // Name of this cart
            public string CartName;
            // Rundown cycle start mode.
            public short CycleStartMode;
            // TRUE if push-to-start disabled on screwdriver
            public bool bDisablePushToStart;
            // TRUE if Cart should beep on rejects
            public bool bBeepOnReject;
            // TRUE if only good rundowns are displayed in Reports.
            public bool bReportOnlyGoodRundowns;
            // 1 if auxiliary button enabled for scrolling through steps,
            public short intScrollWAuxButton;
            // 0 if aux button not enabled for scrolling.
            // 1 if auxiliary button is used to buy-off non-fastening steps
            public short intNonFasteningWAuxButton;
            // 0 if trigger button is used to buy-off non-fastening steps
            // Limit for high torque warning, 0 disables
            public object HighTorqueWarnLimit;
            // If TRUE, "Need Calibration soon" warning will display when
            public bool bCalNeededWarning;
            // connected tool's cycle count is close to Preventive Maintenance
            // Interval (PM Interval)
            // "Cal needed" warning is displayed when connected tool is
            public int CalWarningLimit;
            // within CalWarningLimit cycles of PM interval.
            // If TRUE, connected tool will be disabled and a msg box
            public bool bCalNeededShutdn;
            // displayed if tool has gone past PM Interval
            // % to use for torque range for GM Low/Nominal/High Strategies.
            public object GMStrategyPct;
            // **Note: Not user editable.  Can be changed in Registry only.
            // True if a build may be re-started after permanent changes
            public bool bAllowChangesDuringBuild;
            // main folder where other folders are located.
            public String DataFolderPath; 
            // to Sequence and Fastening Library parameters which it uses
            // Current path for Sequence Library files   Added 3-12-2003 TH.
            public string SeqLibPath;

            public string SeqLibSQLfile;
            public string SeqLibconnectString;

            public string SeqLibRemoteSQLfile;
            public string SeqLibRemoteconnectString;

            // Current path for BuildData files
            public string BuildDataPath;

            public string CircleImageDataPath;
            public string StarImageDataPath;
            public string DefaultImageDataPath;

            // Current path for Barcode files
            public string BarcodeDataPath;

            // Current path for Image files
            public string ImageDataPath;

            public string ConfigDataPath;
            // Current path for Tool Library files   Added 3-11-2003 TH.
            public string ToolsNetDataPath;
            // Current path for Server Library files - central distribution.  Added 3-13-2013  GDS
            public string SerLibPath;
            // if true then we automatically update the sequence library files
            public bool AutoUpdateLib;
            //  copying file from SerLibPath to SeqLibPath
            //
            public short DaysOfLibBackup;
            // Current Sequence library file
            public string CurrSeqLib;
            // Info on Com Port functions
            public ComFuncInfoType[] ComFuncInfo;

            public string PasswordsEncoded;
            public static List<string> Passw = new List<string>(); 

            public string DoLogTraces;


            public void Initialize()
            {
                ComFuncInfo = new ComFuncInfoType[Convert.ToInt32(ComFuncs.COMFUNC_TOTAL + 1)];
                //BarcodeCfg.Initialize();
            }
        }

        public static GenCfgType GenCfg;

        public const string APPTYPE_GM = "Special#2";

        public enum CycleModeEnums
        {
            CYCLE_MODE_TRIGGER = 0,
            // Cycle starts with trigger only
            Cycle_Mode_Trigger_Thresh = 1
            // Cycle starts with trigger & threshold torque
        }

        public enum ScrollStepOptions
        {
            ScrollNotUsingAuxButton = 0,
            ScrollUsingAuxButton = 1
        }

        // Info for optional "categorizing" fields
        //
        public enum Misc
        {
            TOTALOPTFIELDS = 4
            // Total # of optional categorizing fields for sequences
        }

        public struct OptFieldInfoType
        {
            public string FieldName;
            public string FieldAlias;
            public bool Enabled;
        }
        public static OptFieldInfoType[] OptFieldInfo = new OptFieldInfoType[Convert.ToInt32(Misc.TOTALOPTFIELDS + 1)];
        public static OptFieldInfoType[] DefaultOptFieldInfo = new OptFieldInfoType[Convert.ToInt32(Misc.TOTALOPTFIELDS + 1)];

        public const string GM_OPTFIELD1 = "Program";
        public const string GM_OPTFIELD2 = "Model";
        public const string GM_OPTFIELD3 = "Area";
        public const string GM_OPTFIELD4 = "Station";

        // Storage for handling categorizing fields in "frmConfig"
        //
        public struct TmpCategoryNameArray
        {
            public string Value;
        }
        public static TmpCategoryNameArray[] tempCategoryNameArray = new TmpCategoryNameArray[Convert.ToInt32(Misc.TOTALOPTFIELDS + 1)];

        public struct TmpFieldInfoChkBx
        {
            public short Value;
        }
        public static TmpFieldInfoChkBx[] tempFieldInfoChkBx = new TmpFieldInfoChkBx[Convert.ToInt32(Misc.TOTALOPTFIELDS + 1)];

        // Labels for "Description" field of Sequences records
        //
        public const string STR_MODEL_NUMBER = "Model Number";
        public const string STR_DESCRIPTION = "Description";



        //   Key names for settings stored in Registry
        //

        //  ---- Sequence Options ("SeqOptions") section
        //
        public const string SeqOpSECTION = "SeqOptions";
        public const string AutoStep = "AutoStep";
        //public const string PrintGraphIfReject = "PrintGraphIfReject";
        public const string AllowReruns = "AllowReruns";
        public const string AutoRerun = "AutoRerun";
        //public const string ProductionMode = "ProductionMode";
        //public const string PRODMODE_AUTO_BUILD_NAME = "ProdModeAutoBuildName";
        //public const string PromptForRejectReason = "PromptForRejectReason";
        //public const string ManualStepStart = "ManualStepStart";
        //public const string CollectGraphOptions = "CollectGraphOptions";
        //public const string DelayBetRunDwns = "DelayBetRunDwns";
        //public const string AllowTempChanges = "Allow temporary parameter changes";
        //public const string AutoPrintAfterStep = "AutoPrintAfterStep";
        //public const string Audit_Options = "Audit Options";
        //public const string Audit_Method = "Audit Method";
        //public const string AlternateRundownsAndAudits = "Alternate rundowns and audits";
        public const string Rerun_Option = "RerunOption";

        public const string Pattern_Option = "PatternOption";

        public const string MultiToolsSelectName = "MultiToolsSelect"; 

        //  ---- General Configuration ("Config") section
        //
        public const string ConfigSECTION = "Config";
        public const string AppType = "AppType";
        public const string DISABLE_PUSH_TO_START = "DisablePushToStart";
        public const string BeepOnReject = "BeepOnReject";
        public const string ReportOnlyGoodRundowns = "ReportOnlyGoodRundowns";
        public const string ScrollWAuxButton = "Scroll thru Steps with Auxiliary Button";
        public const string NonFasteningWAuxButton = "Use Auxiliary Button for non-fastening steps";
        public const string CartName = "CartName";
        public const string ComPortForBarcode = "ComPortForBarcode";
        public const string ComPortFor290Audit = "ComPortFor290Audit";
        public const string Cycle_Start_Mode = "Cycle_Start_Mode";
        public const string HighTorqueWarnLimit = "HighTorqueWarnLimit";
        public const string HighTorqueWarnLimitDefault = "55";
        public const string CalNeededWarningEna = "CalNeededWarningEna";
        public const string CalWarningLimit = "CalWarningLimit";
        public const string CalWarningLimitDefault = "2000";
        public const string CalNeededShutdnEna = "CalNeededShutdnEna";
        public const string GMStrategyPct = "GMStrategyPct";
        public const string AllowChangesDuringBuild = "AllowChangesDuringBuild";
        public const string GMStrategyPctDefault = "10";
        public const string SEQ_TOOL_LIB_PATH = "Seq_ToolLib_path";
        public const string SEQ_LIB_PATH = "Seq_Lib_Path";
        public const string SEQ_LIB_ConnectString = "Seq_Lib_ConnectString";
        public const string SEQ_LIB_RemoteConnectString = "Seq_Lib_RemoteConnectString";
        // added 3-13-2013 GDS
        public const string SER_LIB_PATH = "Ser_Lib_Path";
        // added 3-13-2013 GDS
        public const string AUTO_UPDATE_LIB = "Auto_Update_Lib";
        // added 3-13-2013 GDS
        public const string DAYS_OF_LIB_BACKUP = "Days_Of_Lib_Backup";
        public const string CONFIG_DATA_PATH = "ConfigData_Path";
        public const string BUILD_DATA_PATH = "BuildData_Path";
        public const string BARCODE_DATA_PATH = "BarcodeData_Path";
        public const string ToolsNetData_Path = "ToolsNetData_Path";
        public const string CURRENTSEQLIB = "CurrSeqLib";
        public const string PASSWORDS = "Passwords";
        public const string PASSWORDS_Encription_Schema = "DS7_Encription_Schema";
        public const string COMFUNC_290_ENABLED = "ComFunc_290_Enabled";
        public const string COMFUNC_290_PORT = "ComFunc_290_Port";
        public const string COMFUNC_290_BAUD = "ComFunc_290_BAUD";
        public const string COMFUNC_DATA_COLLECTION_ENABLED = "ComFunc_Data_Collection_Enabled";
        public const string COMFUNC_DATA_COLLECTION_PORT = "ComFunc_Data_Collection_Port";
        public const string COMFUNC_DATA_COLLECTION_BAUD = "ComFunc_Data_Collection_BAUD";
        public const string COMFUNC_BARCODE_ENABLED = "ComFunc_Barcode_Enabled";
        public const string COMFUNC_BARCODE_PORT = "ComFunc_Barcode_Port";
        public const string COMFUNC_BARCODE_BAUD = "ComFunc_Barcode_BAUD";

        public const string BARCODE_PARTID_ENA = "BarcodePartIdEna";
        public const string BARCODE_PARTID_MIN_LEN = "BarcodePartIdMinLen";
        public const string BARCODE_PARTID_MASK = "BarcodePartIdMask";
        public const string BARCODE_MODEL_ENA = "BarcodeModelEna";
        public const string BARCODE_MODEL_MIN_LEN = "BarcodeModelMinLen";
        public const string BARCODE_MODEL_MASK = "BarcodeModelMask";
        public const string BARCODE_FIRST_TYPE_TO_CHECK = "BarcodeFirstTypeToCheck";
        public const string BARCODE_AUTO_ACCEPT = "BarcodeAutoAccept";

        public const string Backup_Destination_Path = "Backup_Destination_Path";
        public const string Restore_From_Path = "Restore_From_Path";
        public const string BackupAllCheckbox = "BackupAllCheckbox";
        public const string RestoreAllCheckbox = "RestoreAllCheckbox";

        public const string CURRENT_SETTINGS_SECTION = "CurrentSettings";
        public const string LAST_SEQID = "LastSeqId";
        public const string LAST_BUILD = "LastBuild";
        public const string LAST_SEQ = "LastSequence";
        public const string LAST_STATION = "LastStation";
        public const string LAST_IMPORT_PATH = "LastImportPath";
        public const string LAST_IMPORT_DESTINATION = "LastImportDestination";

        // Connection strings for connecting to database files
        //
        public const string CONN_STR_PART1_Jet = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=";
        public const string CONN_STR_PART1 = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=";
        public const string CONN_STR_PART2 = ";Persist Security Info=False";

        // Debugging options: Part of "Config" section
        //
        public const string DEBUG_SHOW_INTERSTEP_TIME = "DebugShowInterStepTime";

        public const string DSTR_TOOLS = "DSTR_Tools";
        public const string DSTR_IP_ADDRESSES = "DSTR_IP_Addresses";
        public const string OP_IP_ADDRESSES = "OP_IP_Addresses";

        public const string DO_LOG_TRACES = "DoLogTraces";

        //
        // ---- Sequence Options
        //
        public struct SeqOptType
        {
            public bool AutoStep;
            public short DelayBetRunDwns;
            public bool bAllowReruns;
            public bool bAutoRerun;
            public bool PrintGraphIfReject;
            public string CollectGraphs;
            public bool ProductionMode;
            public bool ProdModeAutoBuildName;
            public bool PromptForRejectReason;
            public bool ManualStepStart;
            public short AuditOption;

            public short AuditMethod_Renamed;
            public short RerunOption;
            public short PatternOption;
            public bool AlternateRundownAudit;
            public bool bAllowTempChanges;
            public bool bAutoPrintAfterStep;
        }
        public static SeqOptType SeqOpt;

        public enum AuditOptions
        {
            AUDIT_NONE = 0,
            AUDIT_OPTIONAL = 1,
            AUDIT_REQUIRED = 2
        }

        public enum AuditMethod
        {
            AUDIT_USING_TCM = 0,
            AUDIT_USING_290 = 1
        }

        public enum RerunOptions
        {
            RERUN1FASTENER = 0,
            RERUNALLFASTENER = 1
        }

        public enum PatternOptions
        {
            STAR_PATTERN = 0,
            CIRCLE_PATTERN = 1,
            DEFAULT_PATTERN = 2
        }

        // Constants for bShowMsgs & bCreateFile param of "fRunSeqForm.OpenCurrBuildAndSeq"
        //
        public const bool SHOW_MSGS = true;
        public const bool DO_NOT_SHOW_MSGS = false;
        public const bool CREATE_FILE = true;
        public const bool DO_NOT_CREATE_FILE = false;

        // Constants for some spare Sequence Library fields which have been put to use
        //
        //public const string FIELD_STEP_ENABLE_REQD = "Integer1";
        //public const string FIELD_SOCKET_PRPT_FLAG = "Integer2";
        //public const string FIELD_SOCKET_PRPT_COLOR = "Integer3";
        //public const string FIELD_SOCKET_PRPT_PARTNUM = "String1";
        //public const string FIELD_SOCKET_PRPT_LOCATION = "String2";

        public const string FIELD_STEP_TYPE = "Integer4";

        //public const string FIELD_STEP_TYPE1_SPEC = "Num1";
        //public const string FIELD_STEP_TYPE1_TOLERANCE = "Num2";
        //public const string FIELD_STEP_TYPE1_DEVNUM = "Num3";
        //public const string FIELD_REV_JOG_ENABLED = "String3";
        //// Used to delete obsolete "Sequences" and "Steps"
        //public const string FIELD_RECORD_OBSOLETE = "String4";
        //// records after Import operations.


        // Constants for some spare Build Data Rundowns fields that have been put to use
        //
        public const string BUILD_FIELD_STEP_TYPE = "Integer1";
        public const string BUILD_FIELD_RUNDOWN_INVALID_FLAG = "Integer2";

        // Constants for GM torque strategies
        //
        public enum StategyEnums
        {
            STRATEGY_NOMINAL = 0,
            STRATEGY_LOW = 1,
            STRATEGY_HIGH = 2
        }

        // Constants for Step Type
        //
        public enum StepTypeEnums
        {
            STEP_TYPE_STD_FASTENING = 0,
            STEP_TYPE_DATACOLL_GAGE = 1,
            STEP_TYPE_TOTAL = 2
        }
        public static string[] sStepTypeDesc = new string[Convert.ToInt32(StepTypeEnums.STEP_TYPE_TOTAL + 1)];

        // Constants for tool specification parameter
        //
        public const string TOOLSPEC_ANY_CAPABLE = "Any Capable";
        public const string TOOLSPEC_ANY_CAPABLE_FROM_LIB = "Any Capable From Lib";


        // Constants and API declarations for browsing for database files

        public const short BIF_RETURNONLYFSDIRS = 1;
        public const short BIF_DONTGOBELOWDOMAIN = 2;
        public const int BIF_BROWSEFORCOMPUTER = 0x1000;
        public const int CSIDL_NETWORK = 0x12;
        public const short MAX_PATH = 260;

        [DllImport("shell32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int SHBrowseForFolder(ref BrowseInfo lpbi);

        [DllImport("shell32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int SHGetSpecialFolderLocation(int hwndOwner, int nFolder, ref int pidl);

        [DllImport("shell32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int SHGetPathFromIDList(int pidList, string lpBuffer);

        [DllImport("Kernel32", EntryPoint = "lstrcatA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        public static extern int lstrcat(string lpString1, string lpString2);

        public struct BrowseInfo
        {
            public int hwndOwner;
            public int pIDLRoot;
            public string pszDisplayName;
            public int lpszTitle;
            public int ulFlags;
            public int lpfnCallback;
            public int lParam;
            public int iImage;
        }
        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

        //specific to the STRING method
        public static extern int LocalAlloc(int uFlags, int uBytes);
        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

        public static extern int LocalFree(int hMem);
        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


        //public static extern int lstrcpyA(ref Any lpString1, ref Any lpString2);
        public static extern int lstrcpyA(ref object lpString1, ref object lpString2);
        [DllImport("Kernel32", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


        //public static extern int lstrlenA(ref Any lpString);
        public static extern int lstrlenA(ref object lpString);

        public const short LMEM_FIXED = 0x0;
        public const short LMEM_ZEROINIT = 0x40;
        public const short LPTR = (LMEM_FIXED | LMEM_ZEROINIT);
        [DllImport("Kernel32", EntryPoint = "RtlMoveMemory", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]

        public static extern void CopyMemory(ref object pDest, ref object pSource, int dwLength);
        [DllImport("user32", EntryPoint = "SendMessageA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


        //public static extern int SendMessage(int hWnd, int wMsg, int wParam, ref Any lParam);
        public static extern int SendMessage(int hWnd, int wMsg, int wParam, ref object lParam);
        [DllImport("ole32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]


        public static extern void CoTaskMemFree(int pv_Renamed);

        public const short WM_USER = 0x400;
         
        // ***********************************************************


        public class IniFile
        {
            [DllImport("kernel32")]
            static extern int GetPrivateProfileString(string Section, string Key, string Value, StringBuilder Result, int Size, string FileName);
            [DllImport("kernel32")]
            static extern int GetPrivateProfileString(string Section, int Key, string Value, [MarshalAs(UnmanagedType.LPArray)] byte[] Result, int Size, string FileName);
            [DllImport("kernel32")]
            static extern int GetPrivateProfileString(int Section, string Key, string Value, [MarshalAs(UnmanagedType.LPArray)] byte[] Result, int Size, string FileName);
            [DllImport("kernel32")]
            static extern int WritePrivateProfileString(string Section, string Key, string Value, string FileName); 

            public string path;
            public IniFile(string INIPath)
            {
                path = INIPath;
            }

            public string[] GetSectionNames()
            {
                for (int maxsize = 500; true; maxsize *= 2)
                {
                    byte[] bytes = new byte[maxsize];
                    int size = GetPrivateProfileString(0, "", "", bytes, maxsize, path);
                    if (size < maxsize - 2)
                    {
                        string Selected = Encoding.ASCII.GetString(bytes, 0, size - (size > 0 ? 1 : 0));
                        return Selected.Split(new char[] { '\0' });
                    }
                }
            }

            public string[] GetEntryKeyNames(string section)
            {
                for (int maxsize = 500; true; maxsize *= 2)
                {
                    byte[] bytes = new byte[maxsize];
                    int size = GetPrivateProfileString(section, 0, "", bytes, maxsize, path);
                    if (size < maxsize - 2)
                    {
                        string entries = Encoding.ASCII.GetString(bytes, 0, size - (size > 0 ? 1 : 0));
                        return entries.Split(new char[] { '\0' });
                    }
                }
            }

            public string GetEntryKeyValue(string section, string entry)
            {
                for (int maxsize = 250; true; maxsize *= 2)
                {
                    StringBuilder result = new StringBuilder(maxsize);
                    int size = GetPrivateProfileString(section, entry, "", result, maxsize, path);
                    if (size < maxsize - 1)
                    {
                        return result.ToString();
                    }
                }
            }

            public int WriteEntryKeyValue(string section, string entry, string value)
            {
                return WritePrivateProfileString(section, entry, value, path); 
            }

            public bool GetKeyValueWithUpdate(string section, string entry, ref string currentValue)
            {
                bool rc = false; 
                string value = GetEntryKeyValue(section, entry);
                if (string.IsNullOrEmpty(value))
                {
                    WriteEntryKeyValue(section, entry, currentValue);
                }
                else
                {
                    rc = currentValue != value;
                    if(rc)
                    {
                        currentValue = value;
                    }
                }
                return rc; 
            }

            public void SynchronizeKeyValue(string settingsKey, string section, string entry, ref string currentValue)
            {
                string value = Interaction.GetSetting(settingsKey, section, entry);
                if (string.IsNullOrEmpty(value))
                {
                    Interaction.SaveSetting(settingsKey, section, entry, currentValue);
                }
                else
                {
                    currentValue = value;
                }
                if (GetKeyValueWithUpdate(entry, "", ref currentValue))
                {
                    Interaction.SaveSetting(settingsKey, section, entry, currentValue);
                }
            }
        }

        public static void RegEncodeAndSavePasswordsString(string settingsKey)
        {
            if (GenCfg.PasswordsEncoded.StartsWith(PASSWORDS_Encription_Schema))
            {
                StringBuilder encoded = new StringBuilder(4096);
                DS7EncriptString(GenCfg.PasswordsEncoded, encoded);

                GenCfg.PasswordsEncoded = encoded.ToString();

                Interaction.SaveSetting(settingsKey, ConfigSECTION, PASSWORDS, GenCfg.PasswordsEncoded);
            }
        }

        public static IniFile INI; 
        public static string GetSettingsKey()
        {
            //string settingsKey = Assembly.GetExecutingAssembly().GetName().Name;
            string settingsKey = "DS7Cart";

            return settingsKey; 
        }

        // ************************************************************************
        // *
        // *    Function Name: CartConfigInit
        // *
        // *    Overview:
        // *    Initializes configuration for the MFS II on startup
        // *
        // ************************************************************************
        public static void CartConfigInit(Func<bool> SeqExInit = null)
        {
            //DS7TrqCartWpf.Properties.Settings.Default.DS7CARTSEQUENCESConnectionString; 

            GenCfg.Initialize();

            string settingsKey = GetSettingsKey();

            // If we didn't get Application Type from the HASP key, read it from the Registry.
            //
            // (We don't use the HASP key if we're Windows NT and not running in IDE.)
            //
            //GenCfg.AppType = Interaction.GetSetting(DS7Cart.MyProject.Application.Info.AssemblyName, ConfigSECTION, AppType, APPTYPE_GM);
            //GenCfg.AppType = Interaction.GetSetting(Assembly.GetExecutingAssembly().GetName().Name, ConfigSECTION, AppType, APPTYPE_GM);
            GenCfg.AppType = Interaction.GetSetting(settingsKey, ConfigSECTION, AppType, APPTYPE_GM);


            // Initialize Step Type Description Strings
            //
            sStepTypeDesc[Convert.ToInt32(StepTypeEnums.STEP_TYPE_STD_FASTENING)] = "Standard Fastening Step";
            sStepTypeDesc[Convert.ToInt32(StepTypeEnums.STEP_TYPE_DATACOLL_GAGE)] = "Data Collection, SmartCable Gage";


            String appDataFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + settingsKey;


            GenCfg.DataFolderPath = appDataFolderPath; 


            GenCfg.SeqLibPath = appDataFolderPath + "\\Sequence\\";
            GenCfg.BuildDataPath = appDataFolderPath + "\\History\\";
            GenCfg.StarImageDataPath = appDataFolderPath + "\\Images\\Star\\";
            GenCfg.CircleImageDataPath = appDataFolderPath + "\\Images\\Circle\\";
            GenCfg.DefaultImageDataPath = appDataFolderPath + "\\Images\\Default\\";
            GenCfg.BarcodeDataPath = appDataFolderPath + "\\Barcodes\\";
            GenCfg.ImageDataPath = appDataFolderPath + "\\Images\\";
            GenCfg.ToolsNetDataPath = appDataFolderPath + "\\";
            GenCfg.ConfigDataPath = appDataFolderPath + "\\";


            GenCfg.SeqLibconnectString = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=5;AttachDbFilename=" + GenCfg.SeqLibPath + "DS7CARTSEQUENCES.MDF";
            GenCfg.SeqLibRemoteconnectString = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=5;AttachDbFilename=" + GenCfg.SeqLibPath + "DS7CARTSEQUENCES.MDF";


            string configData_path = Interaction.GetSetting(settingsKey, ConfigSECTION, CONFIG_DATA_PATH);
            if (string.IsNullOrEmpty(configData_path))
            {
                Interaction.SaveSetting(settingsKey, ConfigSECTION, CONFIG_DATA_PATH, GenCfg.ConfigDataPath);
            }
            else
            {
                GenCfg.ConfigDataPath = configData_path; 
            }

            if(GenCfg.ConfigDataPath[GenCfg.ConfigDataPath.Length - 1] != '\\')
            {
                GenCfg.ConfigDataPath += "\\";
            }

            INI = new IniFile(GenCfg.ConfigDataPath + "DS7Config.txt");


            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, SEQ_LIB_PATH, ref GenCfg.SeqLibPath);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, BUILD_DATA_PATH, ref GenCfg.BuildDataPath);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, BARCODE_DATA_PATH, ref GenCfg.BarcodeDataPath);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, ToolsNetData_Path, ref GenCfg.ToolsNetDataPath);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, SEQ_LIB_ConnectString, ref GenCfg.SeqLibconnectString);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, SEQ_LIB_RemoteConnectString, ref GenCfg.SeqLibRemoteconnectString);


            GenCfg.SeqLibSQLfile = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=5;AttachDbFilename=" + GenCfg.SeqLibPath + "DS7CARTSEQUENCES.MDF";
            if (GenCfg.SeqLibconnectString.Length > 21)
            {
                GenCfg.SeqLibSQLfile = GenCfg.SeqLibconnectString;
            }

            GenCfg.SeqLibRemoteSQLfile = GenCfg.SeqLibSQLfile;

            if (GenCfg.SeqLibRemoteconnectString.Length > 21)
            {
                GenCfg.SeqLibRemoteSQLfile = GenCfg.SeqLibRemoteconnectString;
            }

            CurrCfg.SeqLibSQLfile = GenCfg.SeqLibSQLfile;
            CurrCfg.SeqLibRemoteSQLfile = GenCfg.SeqLibRemoteSQLfile;

            string strDSTR_Tools = Interaction.GetSetting(settingsKey, ConfigSECTION, DSTR_TOOLS);
            if (string.IsNullOrEmpty(strDSTR_Tools))
            {
                GenCfg.AutoUpdateLib = false;
                strDSTR_Tools = "15C93310:18.5";
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_TOOLS, strDSTR_Tools);
            }

            if (INI.GetKeyValueWithUpdate(DSTR_TOOLS, "", ref strDSTR_Tools))
            {
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_TOOLS, strDSTR_Tools);
            }


            string strDSTR_IPAddresses = Interaction.GetSetting(settingsKey, ConfigSECTION, DSTR_IP_ADDRESSES);
            if (string.IsNullOrEmpty(strDSTR_IPAddresses))
            {
                GenCfg.AutoUpdateLib = false;
                strDSTR_IPAddresses = "192.168.0.102:4545";
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_IP_ADDRESSES, strDSTR_IPAddresses);
            }

            if (INI.GetKeyValueWithUpdate(DSTR_IP_ADDRESSES, "", ref strDSTR_IPAddresses))
            {
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_IP_ADDRESSES, strDSTR_IPAddresses);
            }

            if (strDSTR_Tools.ToUpper() != "NONE")
            {
                var toolsList = strDSTR_Tools.Split(new char[] { ',' });
                foreach (var tool in toolsList)
                {
                    var toolExList = tool.Split(new char[] { ':' });
                    double max_torque = 0;
                    if (toolExList.Length > 1)
                    {
                        double.TryParse(toolExList[1], out max_torque);
                    }
                    listDSTR_Tools.Add(new OPTool() { ToolSerial = toolExList[0], MaxTorque = max_torque });
                }
            }

            if (strDSTR_IPAddresses.ToUpper() != "NONE")
            {
                var addrList = strDSTR_IPAddresses.Split(new char[] { ',' }); 
                foreach(var addr in addrList)
                {
                    var addrExList = addr.Split(new char[] { ':' });
                    int port = 0;
                    if (addrExList.Length > 1)
                    {
                        int.TryParse(addrExList[1], out port);
                    }
                    listDSTR_IPAddresses.Add(new OPAddress() { IPAddress = addrExList[0], Port = port, Options = "DSTR" }); 
                }
            }


            string strOPIPAddresses = Interaction.GetSetting(settingsKey, ConfigSECTION, OP_IP_ADDRESSES);
            if (string.IsNullOrEmpty(strOPIPAddresses))
            {
                GenCfg.AutoUpdateLib = false;
                strOPIPAddresses = "192.168.0.105:4545";
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_IP_ADDRESSES, strDSTR_IPAddresses);
            }

            if (INI.GetKeyValueWithUpdate(OP_IP_ADDRESSES, "", ref strOPIPAddresses))
            {
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DSTR_IP_ADDRESSES, strDSTR_IPAddresses);
            }

            if (strOPIPAddresses.ToUpper() != "NONE")
            {
                var addrList = strOPIPAddresses.Split(new char[] { ',' });
                foreach (var addr in addrList)
                {
                    var addrExList = addr.Split(new char[] { ':' });
                    int port = 0;
                    if (addrExList.Length > 1)
                    {
                        int.TryParse(addrExList[1], out port);
                    }
                    listOPIPAddresses.Add(new OPAddress() { IPAddress = addrExList[0], Port = port });
                }
            }


            string multiToolsEnabled = Interaction.GetSetting(settingsKey, SeqOpSECTION, MultiToolsSelectName, "Checked");
            if (INI.GetKeyValueWithUpdate(MultiToolsSelectName, "", ref multiToolsEnabled))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, MultiToolsSelectName, multiToolsEnabled);
            }

            string autoStep = Interaction.GetSetting(settingsKey, SeqOpSECTION, AutoStep, "Checked");
            if (INI.GetKeyValueWithUpdate(AutoStep, "", ref autoStep))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, AutoStep, autoStep);
            }

            if (autoStep == "Checked" || autoStep == "True")
            {
                SeqOpt.AutoStep = true;
            }
            else
            {
                SeqOpt.AutoStep = false;
            }

            string autoRerun = Interaction.GetSetting(settingsKey, SeqOpSECTION, AutoRerun, "Checked");
            if (INI.GetKeyValueWithUpdate(AutoRerun, "", ref autoRerun))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, AutoRerun, autoRerun);
            }

            if (autoRerun == "Checked" || autoRerun == "True")
            {
                SeqOpt.bAutoRerun = true;
            } 
            else
            {
                SeqOpt.bAutoRerun = false;
            }

            string allowReruns = Interaction.GetSetting(settingsKey, SeqOpSECTION, AllowReruns, "Checked");
            if (INI.GetKeyValueWithUpdate(AllowReruns, "", ref allowReruns))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, AllowReruns, allowReruns);
            }

            if (allowReruns == "Checked" || allowReruns == "True")
            {
                SeqOpt.bAllowReruns = true;
            }
            else
            {
                SeqOpt.bAllowReruns = false;
            }

            string rerunOption = Interaction.GetSetting(settingsKey, SeqOpSECTION, Rerun_Option, Convert.ToString(RerunOptions.RERUNALLFASTENER));
            if (INI.GetKeyValueWithUpdate(Rerun_Option, "", ref rerunOption))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, Rerun_Option, rerunOption);
            }

            SeqOpt.RerunOption = Convert.ToInt16((RerunOptions)Enum.Parse(typeof(RerunOptions), rerunOption));

            string patternOption = Interaction.GetSetting(settingsKey, SeqOpSECTION, Pattern_Option, Convert.ToString(PatternOptions.DEFAULT_PATTERN));

            if (INI.GetKeyValueWithUpdate(Pattern_Option, "", ref patternOption))
            {
                Interaction.SaveSetting(settingsKey, SeqOpSECTION, Pattern_Option, patternOption);
            }

            SeqOpt.PatternOption = Convert.ToInt16((PatternOptions)Enum.Parse(typeof(PatternOptions), patternOption));


            GenCfg.SerLibPath = Interaction.GetSetting(settingsKey, ConfigSECTION, SER_LIB_PATH);

            string strVal = Interaction.GetSetting(settingsKey, ConfigSECTION, AUTO_UPDATE_LIB);
            if (string.IsNullOrEmpty(strVal))
            {
                GenCfg.AutoUpdateLib = false;
                Interaction.SaveSetting(settingsKey, ConfigSECTION, AUTO_UPDATE_LIB, Convert.ToString(GenCfg.AutoUpdateLib));
            }
            else
            {
                GenCfg.AutoUpdateLib = (Strings.UCase(strVal) == "TRUE");
            }

            strVal = Interaction.GetSetting(settingsKey, ConfigSECTION, DAYS_OF_LIB_BACKUP);
            if (string.IsNullOrEmpty(strVal))
            {
                GenCfg.DaysOfLibBackup = 5;
                Interaction.SaveSetting(settingsKey, ConfigSECTION, DAYS_OF_LIB_BACKUP, Convert.ToString(GenCfg.DaysOfLibBackup));
            }
            else
            {
                GenCfg.DaysOfLibBackup = Convert.ToInt16(Conversion.Val(strVal));
            }


            // Read Current SeqLib file name from registry.  Default to "Default"
            //
            GenCfg.CurrSeqLib = Interaction.GetSetting(settingsKey, ConfigSECTION, CURRENTSEQLIB, "PPO");



            // Initialize Cartname from registry, if there is one.
            // Default setting is computer name
            //
            sComputerName = Strings.Space(128);
            int value = 128;
            int Retcode = GetComputerName(sComputerName, ref value);
            sComputerName = System.Environment.MachineName;
            //sComputerName = Strings.Left(sComputerName, Strings.InStr(sComputerName, Strings.Chr(0)) - 1);
            if (sComputerName.Contains("\0"))
            {
                sComputerName = sComputerName.Substring(0, sComputerName.IndexOf('\0'));
            }
            if ((Retcode == 0))
            {
                sComputerName = "CartWithSoftOpen";
            }
            GenCfg.CartName = sComputerName;

            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, CartName, ref GenCfg.CartName);



            GenCfg.DoLogTraces = Convert.ToString(CurrCfg.DoLogTraces = false);
            INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, DO_LOG_TRACES, ref GenCfg.DoLogTraces);
            CurrCfg.DoLogTraces = Convert.ToBoolean(GenCfg.DoLogTraces); 




            if (SeqExInit != null)
            {
                _ = SeqExInit();

                // Initialize Passwords from registry, if there is one.
                // Passwords are separated by '.'
                // Default Passwords are ppo
                // First word must be the encription schema
                //
                GenCfg.PasswordsEncoded = Interaction.GetSetting(settingsKey, ConfigSECTION, PASSWORDS, PASSWORDS_Encription_Schema + ".ppo");
                if (GenCfg.PasswordsEncoded.StartsWith(PASSWORDS_Encription_Schema))
                {
                    RegEncodeAndSavePasswordsString(settingsKey);
                }

                INI.SynchronizeKeyValue(settingsKey, ConfigSECTION, PASSWORDS, ref GenCfg.PasswordsEncoded);
                if (GenCfg.PasswordsEncoded.StartsWith(PASSWORDS_Encription_Schema))
                {
                    RegEncodeAndSavePasswordsString(settingsKey);
                    CartConfig.INI.WriteEntryKeyValue(PASSWORDS, "", GenCfg.PasswordsEncoded);
                }

                StringBuilder decoded = new StringBuilder(4096);
                DS7DecriptString(GenCfg.PasswordsEncoded, decoded);

                GenCfgType.Passw.Clear();

                var passwList = decoded.ToString().Split(new char[] { '.' });
                foreach (string passw in passwList)
                {
                    if (passw != PASSWORDS_Encription_Schema)
                    {
                        GenCfgType.Passw.Add(passw);
                    }
                }

            }



            // Initialize General Configuration settings
            //
            GenCfg.CycleStartMode = Convert.ToInt16((CycleModeEnums)Enum.Parse(typeof(CycleModeEnums), Interaction.GetSetting(settingsKey, ConfigSECTION, Cycle_Start_Mode, Convert.ToString(CycleModeEnums.Cycle_Mode_Trigger_Thresh))));
            GenCfg.bDisablePushToStart = Interaction.GetSetting(settingsKey, ConfigSECTION, DISABLE_PUSH_TO_START, Convert.ToString(false)).Equals("1");
            if (Interaction.GetSetting(settingsKey, ConfigSECTION, BeepOnReject, Convert.ToString(false)).Equals("1"))
                GenCfg.bBeepOnReject = true;
            else
                GenCfg.bBeepOnReject = false;
            if (Interaction.GetSetting(settingsKey, ConfigSECTION, ReportOnlyGoodRundowns, Convert.ToString(false)).Equals("1"))
                GenCfg.bReportOnlyGoodRundowns = true;
            else
                GenCfg.bReportOnlyGoodRundowns = false;

            if (GenCfg.AppType == APPTYPE_GM)
            {
                GenCfg.intScrollWAuxButton = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, ScrollWAuxButton, Convert.ToString(1)));
            }
            else
            {
                GenCfg.intScrollWAuxButton = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, ScrollWAuxButton, Convert.ToString(0)));
            }

            GenCfg.intNonFasteningWAuxButton = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, NonFasteningWAuxButton, Convert.ToString(1)));

            _ = Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_290_ENABLED, Convert.ToString(false));

            if (Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_290_ENABLED, Convert.ToString(false)).Equals("1"))
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_290)].Enabled = true;
            else
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_290)].Enabled = false;

            if (Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_DATA_COLLECTION_ENABLED, Convert.ToString(false)).Equals("1"))
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_DATA_COLLECTION)].Enabled = true;
            else
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_DATA_COLLECTION)].Enabled = false;


            if (Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_BARCODE_ENABLED, Convert.ToString(true)).Equals("1"))
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_BARCODE)].Enabled = true;
            else
                GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_BARCODE)].Enabled = false;

            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_290)].PortNum = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_290_PORT, Convert.ToString(2)));
            // COM2 for 290
            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_DATA_COLLECTION)].PortNum = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_DATA_COLLECTION_PORT, Convert.ToString(3)));
            // COM3 for Data Collection
            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_BARCODE)].PortNum = Convert.ToInt16(Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_BARCODE_PORT, Convert.ToString(1)));
            // COM1 for Barcode
            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_290)].BAUD = Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_290_BAUD, "9600");
            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_DATA_COLLECTION)].BAUD = Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_DATA_COLLECTION_BAUD, "9600");
            GenCfg.ComFuncInfo[Convert.ToInt32(ComFuncs.COMFUNC_BARCODE)].BAUD = Interaction.GetSetting(settingsKey, ConfigSECTION, COMFUNC_BARCODE_BAUD, "9600");


            GenCfg.HighTorqueWarnLimit = Convert.ToSingle(Interaction.GetSetting(settingsKey, ConfigSECTION, HighTorqueWarnLimit, HighTorqueWarnLimitDefault));
            GenCfg.HighTorqueWarnLimit = 55;

            bool bDefault = GenCfg.AppType == APPTYPE_GM;
            if (Interaction.GetSetting(settingsKey, ConfigSECTION, CalNeededWarningEna, Convert.ToString(bDefault)).Equals("1"))
                GenCfg.bCalNeededWarning = true;
            else
                GenCfg.bCalNeededWarning = false;

            GenCfg.CalWarningLimit = Convert.ToInt32(Interaction.GetSetting(settingsKey, ConfigSECTION, CalWarningLimit, CalWarningLimitDefault));
            if (Interaction.GetSetting(settingsKey, ConfigSECTION, CalNeededShutdnEna, Convert.ToString(bDefault)).Equals("1"))
                GenCfg.bCalNeededShutdn = true;
            else
                GenCfg.bCalNeededShutdn = false;


            string sTemp = Interaction.GetSetting(settingsKey, ConfigSECTION, GMStrategyPct, GMStrategyPctDefault);

            GenCfg.GMStrategyPct = Convert.ToSingle(sTemp) / 100.0;
            if (sTemp == GMStrategyPctDefault)
                Interaction.SaveSetting(settingsKey, ConfigSECTION, GMStrategyPct, sTemp);

            // For AllowChangesDuringBuild, also write out the registry key if it didn't exist
            //
            string strAllowChanged = Interaction.GetSetting(settingsKey, ConfigSECTION, AllowChangesDuringBuild, Convert.ToString(bDefault)); 
            if(strAllowChanged != "1" && strAllowChanged != "0")
            {
                strAllowChanged = "1"; 
            }
            bool allowChanged = Convert.ToBoolean(strAllowChanged.Equals("1"));
            GenCfg.bAllowChangesDuringBuild = allowChanged;
            if (GenCfg.bAllowChangesDuringBuild)
                Interaction.SaveSetting(settingsKey, ConfigSECTION, AllowChangesDuringBuild, "1");

        }


        public static void SetCurrentBuildAndSeq(ref string CurrSeq, ref int CurrSeqId, ref string CurrBuild)
        {
            string settingsKey = GetSettingsKey();
            string LastSeq = Interaction.GetSetting(settingsKey, CURRENT_SETTINGS_SECTION, LAST_SEQ, "");
            string LastBuild = Interaction.GetSetting(settingsKey, CURRENT_SETTINGS_SECTION, LAST_BUILD, "");
            int LastSeqId = Convert.ToInt32(Interaction.GetSetting(settingsKey, CURRENT_SETTINGS_SECTION, LAST_SEQID, Convert.ToString(-1)));
            if (!string.IsNullOrEmpty(LastSeq) & !string.IsNullOrEmpty(LastBuild) & LastSeqId != -1)
            {
                CurrSeq = LastSeq;
                CurrSeqId = LastSeqId;
                CurrBuild = LastBuild;
            }
            else
            {
                CurrSeq = "";
                CurrSeqId = -1;
                CurrBuild = "Unknown";
            }

        }
    }
}
