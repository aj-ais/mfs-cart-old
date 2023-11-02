using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Threading;
using XCoreNet;
using XSoftOpen;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic.Compatibility.VB6;

namespace DS7Cart
{

    internal class RunSeqComm 
    {
        public string[] pstrSelectedToolModel = new string[128];

        private StepInfoType[] Steps => onGet_Steps(); 
        private SeqExecInfoType Seq => onGet_Seq();
        public int SeqIdFromCategory3Label(string cat3Label) => onGet_SeqIdFromCategory3Label(cat3Label);


        public Func<StepInfoType[]> onGet_Steps;
        public Func<SeqExecInfoType> onGet_Seq;
        public Func<string, int> onGet_SeqIdFromCategory3Label;
        public Func<String> onGet_CurrentBuildNumber;
        public Func<String> onGet_CurrentStationName;

        public Func<string> onGet_pstrToolSerial;
        public Action<string> onSet_pstrToolSerial;

        public static Action<string> onSplashHint;

        public Action<string> onGuiBarCodeRead;

        public Action<bool> onMyAPI_evChangeConnectionStatus;
        public Action<float, float, string> onUpdateControls_evNewRundown;
        public Action<string, string> onChangeTcpStatus;
        public Action<string> onStartCommunicationsCallback;
        public Action<bool, int, int> onStopCommunicationsCallback;
        public Action onIdentifierDownloadCallback;
        public Action onSendCartStepParameters;
        public Action<short> onSelectPsetByMID18;
        public Action<float, float, string, int, string> synchrStoreRundownResults;
        public Action<string, DS7TrqCartWpf.RunSequenceDropdownType> onActivateEquipmentTypeOrEquipment;
        public Action<string, string, string, string, string, DS7TrqCartWpf.RunSequenceDropdownType> onActivateSeqId; 

        public Action<Delegate> doBeginInvoke;
        public Action<Delegate> doInvoke;

        public Action<Delegate> doRunIdle;

        public static string[] pstrSpindlesIsUsed = new string[128]; // is used for Disable; 888 - if OP, else spindle number from ToolInfo, or 777 - if not used. 




        private void RunIdle()
        {
            doRunIdle(null); 
        }

        // Nm

        public double ConvertTorqueFromNm(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal);
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) * 0.1019716212977928;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) * 10.197162129779283;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) * 0.7375621492772657;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) * 8.85074576737892;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) * 141.6119322780592;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToNm(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal);
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) / 0.1019716212977928;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) / 10.197162129779283;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) / 0.7375621492772657;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) / 8.85074576737892;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) / 141.6119322780592;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToNm(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToNm(OrigUnits, Convert.ToDouble(OrigVal));

        }


        // kgm

        public double ConvertTorqueFromKgm(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) * 9.80665;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal);
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) * 100;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) * 7.233013851209894;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) * 86.796165979664;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) * 1388.7386556746;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToKgm(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) / 9.80665;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal);
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) / 100;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) / 7.233013851209894;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) / 86.796165979664;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) / 1388.7386556746;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToKgm(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToKgm(OrigUnits, Convert.ToDouble(OrigVal));

        }

        // kgcm

        public double ConvertTorqueFromKgcm(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) * 0.0980665;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) * 0.01;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal);
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) * 0.072330138512099;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) * 0.8679616597966708;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) * 13.887386556746;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToKgcm(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) / 0.0980665;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) / 0.01;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal);
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) / 0.072330138512099;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) / 0.8679616597966708;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) / 13.887386556746;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToKgcm(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToKgcm(OrigUnits, Convert.ToDouble(OrigVal));

        }

        // lb-ft

        public double ConvertTorqueFromLbft(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) * 1.3558179483314;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) * 0.138254954376;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) * 13.8254954376;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal);
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) * 12;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) * 192;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToLbft(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) / 1.3558179483314;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) / 0.138254954376;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) / 13.8254954376;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal);
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) / 12;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) / 192;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToLbft(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToLbft(OrigUnits, Convert.ToDouble(OrigVal));

        }

        // lb-in

        public double ConvertTorqueFromLbin(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) * 0.1129848293333328;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) * 0.011521246229174;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) * 1.1521246229174;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) * 0.08333;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal);
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) * 16;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToLbin(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) / 0.1129848293333328;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) / 0.011521246229174;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) / 1.1521246229174;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) / 0.08333;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal);
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal) / 16;
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToLbin(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToLbin(OrigUnits, Convert.ToDouble(OrigVal));

        }

        // oz-in

        public double ConvertTorqueFromOzin(double OrigVal, string OrigUnits)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) * 0.0070615518333333;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) * 0.0007200778893234;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) * 0.07200778893234;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) * 0.0052083333474261;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) * 0.0625;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal);
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToOzin(string OrigUnits, double OrigVal)
        {
            double functionReturnValue;

            switch (OrigUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = (OrigVal) / 0.0070615518333333;
                    break;
                case "kgm":
                    functionReturnValue = (OrigVal) / 0.0007200778893234;
                    break;
                case "kgcm":
                    functionReturnValue = (OrigVal) / 0.07200778893234;
                    break;
                case "lb-ft":
                    functionReturnValue = (OrigVal) / 0.0052083333474261;
                    break;
                case "lb-in":
                    functionReturnValue = (OrigVal) / 0.0625;
                    break;
                case "oz-in":
                    functionReturnValue = (OrigVal);
                    break;
                default:
                    functionReturnValue = (OrigVal);
                    break;
            }
            return functionReturnValue;

        }
        public double ConvertTorqueToOzin(string OrigUnits, object OrigVal)
        {
            return ConvertTorqueToOzin(OrigUnits, Convert.ToDouble(OrigVal));

        }

        public double ConvertTorqueValue(string OrigUnits, string ConvertedUnits, object OrigVal)
        {
            double functionReturnValue;
            switch (ConvertedUnits.ToLower())
            {
                case "nm":
                    functionReturnValue = Math.Round(ConvertTorqueToNm(OrigUnits, OrigVal), 5);
                    break;
                case "kgm":
                    functionReturnValue = Math.Round(ConvertTorqueToKgm(OrigUnits, OrigVal), 5);
                    break;
                case "kgcm":
                    functionReturnValue = Math.Round(ConvertTorqueToKgcm(OrigUnits, OrigVal), 5);
                    break;
                case "lb-ft":
                    functionReturnValue = Math.Round(ConvertTorqueToLbft(OrigUnits, OrigVal), 5);
                    break;
                case "lb-in":
                    functionReturnValue = Math.Round(ConvertTorqueToLbin(OrigUnits, OrigVal), 5);
                    break;
                case "oz-in":
                    functionReturnValue = Math.Round(ConvertTorqueToOzin(OrigUnits, OrigVal), 5);
                    break;
                default:
                    functionReturnValue = Math.Round(ConvertTorqueToLbft(OrigUnits, OrigVal), 5);
                    break;
            }
            return functionReturnValue;
        }

        public int GetPSetNumberFromStepSpec(int nstep)
        {
            string fastenerSpec = Steps[nstep].FastenerPartNum;
            return GetPSetNumberFromStepSpec(fastenerSpec); 
        }
        public int GetPSetNumberFromStepSpec(string fastenerSpec)
        {
            int pset = -1;
            if(fastenerSpec != null)
            {
                Regex parseRegex = new Regex(@"^PSET-(\d{1,3})$");
                MatchCollection matches = parseRegex.Matches(fastenerSpec);
                if (matches.Count == 1)
                {
                    GroupCollection groups = matches[0].Groups;
                    if (groups.Count == 2)
                    {
                        if (groups[1].Value.Length > 0)
                        {
                            pset = Int16.Parse(groups[1].Value);
                        }
                    }
                }
            }
            return pset;
        }



        public bool OnLogEvent(int connector, int subscriber, String msg)
        {
            doBeginInvoke((Action)delegate ()
            {
                Console.WriteLine($"~~op~~{DateTime.Now.Minute}:{DateTime.Now.Second}:{DateTime.Now.Millisecond}");
                Console.WriteLine($"S{subscriber}: {msg}");
                Console.WriteLine("--op--");
            });

            return true; 

        }


        public XSoftOpen.SoftOpen myOP = null;

        private static XSoftOpen.SoftOpen ActivatingXSoftOpen()
        {
            onSplashHint("Activating XSoftOpen");
            XSoftOpen.SoftOpen obj = new SoftOpen(); ;
            onSplashHint("XSoftOpen Activated");
            return obj;
        }



        public bool bolPINPointConnected;

        static List<int> myOP_active_connections;



        private string SendAppData(ref XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS AppSettings, int producerIndex, int spindleNumber, bool isNOProt, bool isQShield)
        {
            string rv;
            if (isNOProt)
            {
                rv = SendAppDataNOProt(producerIndex, spindleNumber, ref AppSettings);
            }
            else
            {
                AppSettings.isQShield = isQShield;
                rv = SendAppDataOP(producerIndex, spindleNumber, ref AppSettings);
            }

            return rv;
        }
        private string SendAppDataOP(int producerIndex, int spindleNumber, ref XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS AppSettings)
        {
            modDatabase.AppendLogString(string.Format("enter: SendAppDataOP() {0} {1}", producerIndex, spindleNumber));
            int error = 0;

            myOP.SendPSetLimits(producerIndex, spindleNumber, AppSettings, ref error);

            modDatabase.AppendLogString(string.Format("exit: SendAppDataOP() {0} {1}", producerIndex, spindleNumber));
            return error + "    ";
        }
        private string SendAppDataNOProt(int producerIndex, int spindleNumber, ref XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS AppSettings)
        {
            modDatabase.AppendLogString(string.Format("enter: SendAppDataNOProt() {0} {1}", producerIndex, spindleNumber));


            XCoreNet.XCOREAPI_CREATE_BASIC_APPLICATION CreateBasicApp = new XCoreNet.XCOREAPI_CREATE_BASIC_APPLICATION();



            XCoreNet.XCOREAPI_SPINDLE_BASIC_APP basic_App = new XCoreNet.XCOREAPI_SPINDLE_BASIC_APP();

            basic_App.basic_appl = AppSettings;

            basic_App.name = "Application 1";

            basic_App.sequence_description = "DS7Cart App.";

            basic_App.sequence_number = 1;
            basic_App.spindle = Convert.ToInt32(Conversion.Val(spindleNumber));
            basic_App.timestamp = "";

            basic_App.uid = 1;
            //0 = Nm
            basic_App.units = 0;


            //Transfer data to the variable to be passed to the controller

            CreateBasicApp.appl = basic_App;
            //This is an override
            CreateBasicApp.no_duplicates = 1;


            modDatabase.AppendLogString(string.Format("exit: SendAppDataNOProt() {0} {1}", producerIndex, spindleNumber));

            //Place error mesage for call to controller.  0 = no error
            return basic_App.errorcode + "    " + basic_App.errorstr;


        }

        private void ClearToolInfoByHostIndex(int hostindex, string mfr)
        {
            modDatabase.AppendLogString(string.Format("enter: ClearToolInfoByHostIndex() {0} {1}", hostindex, mfr));
            lock (ToolLib.ToolInfo)
            {
                if (string.IsNullOrEmpty(mfr))
                {
                    mfr = "AtlasCopco";
                }
                List<int> result = ToolLib.ToolInfo.Select((k, i) => new { i, k })
                    .Where(t => t.k.intHostIndex == hostindex && Strings.InStr(t.k.strToolName, mfr) != 0)
                    .Select(t => t.i).ToList();

                result.ForEach(x => {
                    ToolLib.ToolInfo[x] = new ToolLib.ToolInfoType();
                    pstrSpindlesIsUsed[x] = "777";
                }); 

                ToolLib.ToolInfo = ToolLib.ToolInfo.OrderBy(inf => inf.sngMaxTorque).ToArray();
            }
            modDatabase.AppendLogString(string.Format("exit: ClearToolInfoByHostIndex() {0} {1}", hostindex, mfr));
        }

        private void myAPI_evChangeConnectionStatus(int p1, int p2)
        {
            modDatabase.AppendLogString(string.Format("enter: myAPI_evChangeConnectionStatus() {0} {1}", p1, p2));
            doBeginInvoke((Action)delegate ()
            {
                onMyAPI_evChangeConnectionStatus(true);
            });
            modDatabase.AppendLogString(string.Format("exit: myAPI_evChangeConnectionStatus() {0} {1}", p1, p2));
        }

        private Task onMyAPI_EventNewRundown(short pintProducerIndex, int Spindle, int Aplication)
        {
            modDatabase.AppendLogString(string.Format("enter: onMyAPI_EventNewRundown() {0} {1}", pintProducerIndex, Spindle));
            var obj = Task.Run(() =>
            {
                float sngTorque = 0;
                float sngAngle = 0;
                string strTimeStamp = null;
                onUpdateControls_evNewRundown(sngTorque, sngAngle, strTimeStamp);
            });
            modDatabase.AppendLogString(string.Format("exit: onMyAPI_EventNewRundown() {0} {1}", pintProducerIndex, Spindle));
            return obj; 
        }
        private void myAPI_evNewRundown(int p1, int Spindle, int Aplication)
        {
            var obj = onMyAPI_EventNewRundown((short)p1, Spindle, Aplication);
            if(obj.IsFaulted)
            {

            }
        }

        private bool DiscoverOPSpindlesMaxTorque(int producer_index, int spindleNumber)
        {
            bool rc = false; 
            modDatabase.AppendLogString(string.Format("enter: DiscoverOPSpindlesMaxTorque() {0} {1}", producer_index, "!"));
            SoftOpenToolData obj = new SoftOpenToolData();
            myOP.QueryToolDataMID40(producer_index, spindleNumber, obj);
            if (obj.error == 97)
            {
                obj.isValid = true;
                if (String.IsNullOrEmpty(obj.tool_serialnumber)) {
                    obj.tool_serialnumber = "ToolDoesNotSupportRev3mid41";
                }

                var addr = CartConfig.FindAddressByIndex(producer_index);
                doBeginInvoke((Action)delegate ()
                {
                    string msg = $"Controller {addr.IPAddress} does not support Mid 41 Rev.3 and higher"; 
                    Console.WriteLine(msg);
                    onChangeTcpStatus(msg, "Yellow"); 
                });
            }
            string strSpindleNumber = spindleNumber.ToString();
            if (obj.error == 79)
            {
                obj.isValid = false;

                var toolInfo = (from k in ToolLib.ToolInfo where k.intHostIndex == producer_index && k.strSpNumber == strSpindleNumber select k).SingleOrDefault();
                toolInfo.intHostIndex = 0;
                toolInfo.strSpNumber = null; 

                var addr = CartConfig.FindAddressByIndex(producer_index);
                doBeginInvoke((Action)delegate ()
                {
                    string msg = $"Controller {addr.IPAddress} Spindle {spindleNumber} in error";
                    Console.WriteLine(msg);
                    onChangeTcpStatus(msg, "Yellow");
                });
            }
            if (obj.isValid && (obj.error == 0 || obj.error == 97))
            {
                lock (ToolLib.ToolInfo)
                {
                    int x;
                    for (x = 1; x < ToolLib.ToolInfo.Length; ++x)
                    {
                        if (Strings.InStr(ToolLib.ToolInfo[x].strToolName, "AtlasCopco") != 0)
                        {
                            if (ToolLib.ToolInfo[x].intHostIndex == 0 || ToolLib.ToolInfo[x].intHostIndex == producer_index)
                            {
                                ToolLib.ToolInfo[x] = new ToolLib.ToolInfoType();
                            }
                        }
                    }

                    var infoData = (CartConfig.OPAddress)(from k in CartConfig.listAddresses where k.index == producer_index select k).SingleOrDefault();
                    if (infoData.Options == null)
                    {
                        infoData.Options = "AtlasCopco";
                    }
                    string strToolName = obj.tool_serialnumber.TrimEnd();
                    if (strToolName.Length == 0)
                    {
                        strToolName = obj.tool_model.TrimEnd();
                    }
                    if (strToolName.Length == 0)
                    {
                        strToolName = "???";
                    }
                    strToolName = infoData.Options + "_" + strToolName;

                    var toolinfo = ToolLib.ToolInfo[ToolLib.ToolInfo.Length - 1];
                    for (x = ToolLib.ToolInfo.Length - 1; x > 0; --x)
                    {
                        if(toolinfo.strSpNumber == strSpindleNumber && toolinfo.strToolName == strToolName && toolinfo.intHostIndex == producer_index)
                        {
                            toolinfo = ToolLib.ToolInfo[x];
                            break; 
                        }
                    }
                    if (toolinfo.strSpNumber == null || toolinfo.strSpNumber != strSpindleNumber || toolinfo.strToolName != strToolName || toolinfo.intHostIndex != producer_index)
                    {
                        for (x = ToolLib.ToolInfo.Length - 1; x > 0; --x)
                        {
                            if (toolinfo.strSpNumber == null)
                            {
                                toolinfo = ToolLib.ToolInfo[x];
                                break;
                            }
                        }
                    }

                    toolinfo.strSpNumber = strSpindleNumber;

                    toolinfo.intHostIndex = producer_index;

                    toolinfo.intToolDataError = obj.error;

                    toolinfo.strIPAddress = infoData.IPAddress;
                    toolinfo.strToolName = strToolName;
                    toolinfo.strToolSerial = obj.tool_serialnumber.TrimEnd();

                    toolinfo.intToolType = obj.tool_type;
                    toolinfo.sngMaxTorque = obj.tool_max_torque;
                    toolinfo.sngMaxTorque /= (float)100.0;

                    if (CartConfig.listDSTR_Tools.Count > 0)
                    {
                        float maxTorque = toolinfo.sngMaxTorque;
                        List<CartConfig.OPTool> maxOPTools = CartConfig.listDSTR_Tools.Where(t => t.ToolSerial == toolinfo.strToolSerial).ToList();
                        if (maxOPTools.Count > 0)
                        {
                            float derivedMaxTorque = (float)maxOPTools.DefaultIfEmpty().Max(m => m.MaxTorque);
                            if (derivedMaxTorque > maxTorque)
                            {
                                toolinfo.sngMaxTorque = derivedMaxTorque;
                            }
                        }
                    }

                    toolinfo.sngMinTorque = toolinfo.sngMaxTorque * 0.01f;

                    if (obj.gear_ratio == 0 && obj.error == 79)
                    {
                        obj.gear_ratio = 2000;
                    }
                    if (toolinfo.intToolType > 0)
                    {
                        toolinfo.sngMaxSpeed = (float)(-1.9408 * (obj.gear_ratio / 100.0) - 0.5617 * toolinfo.sngMaxTorque + 27.5829 * toolinfo.intToolType + 495.1568);
                    }
                    else
                    if (obj.motor_size != 0 || obj.gear_ratio != 0)
                    {
                        toolinfo.sngMaxSpeed = (float)(-2.52923 * (obj.gear_ratio / 100.0) - 0.05563 * toolinfo.sngMaxTorque + 669.59815);
                    }
                    else
                    {
                        toolinfo.sngMaxSpeed = 0;
                    }

                    ToolLib.ToolInfo[x] = toolinfo;
                    toolinfo.intCurrentStepNumber = -1;

                    modDatabase.AppendLogString(string.Format("tool: DiscoverOPSpindlesMaxTorque() {0} {1} {2} {3}", producer_index, toolinfo.strSpNumber, toolinfo.strToolName, toolinfo.sngMaxSpeed));
                    rc = true;

                    ToolLib.ToolInfo = ToolLib.ToolInfo.OrderBy(inf => inf.sngMaxTorque).ToArray();
                }

            }
            modDatabase.AppendLogString(string.Format("exit: DiscoverOPSpindlesMaxTorque() {0} {1}", producer_index, "!"));

            return rc; 
        }


        private void IntializeConnectionToXSoftOpen()
        {
            if (myOP_active_connections != null)
            {
                return;
            }

            modDatabase.AppendLogString(string.Format("enter: IntializeConnectionToXSoftOpen() {0} {1}", "!", "!"));
            if (myOP == null)
            {
                myOP = ActivatingXSoftOpen(); 
            }

            myOP_active_connections = new List<int>();

            myOP.Set_OnChangeTcpStatusDelegate(OnChangeTcpStatus);
            myOP.Set_OnDisableToolDelegate(OnDisableTool);
            myOP.Set_OnEnableToolDelegate(OnEnableTool);
            myOP.Set_OnFasteningDataSubscribeDelegate(OnFasteningDataSubscribe);
            myOP.Set_OnIdentifierDownloadDelegate(OnIdentifierDownload);
            myOP.Set_OnLogEventDelegate(OnLogEvent);
            myOP.Set_OnSelectPSetDelegate(OnSelectPSet);
            myOP.Set_OnRequest2SendPSetNumbersDelegate(OnRequest2SendPSetNumbers);
            myOP.Set_OnStartCommunicationsDelegate(OnStartCommunications);
            myOP.Set_OnStopCommunicationsDelegate(OnStopCommunications);
            myOP.Set_OnRundownResults(OnRundownResult);
            myOP.Set_OnApplicationAlarmDelegate(OnApplicationAlarm);
            myOP.Set_OnApplicationAlarmStatusDelegate(OnApplicationAlarmStatus);
            myOP.Set_OnVehicleIDNumberDelegate(OnVehicleIDNumber); 
            myOP.Set_OnGetDbDataDelegate(OnGetDbData); 

            myOP.Set_ControllerName(CartConfig.GenCfg.CartName, CartConfig.GenCfg.ToolsNetDataPath);

            myOP.Start();

            CartConfig.listAddresses = CartConfig.listOPIPAddresses.Concat(CartConfig.listDSTR_IPAddresses).ToList(); 

            List<XSoftOpen.SoftOpenProducerAddress> addresses = new List<SoftOpenProducerAddress>();
            int producer_index = 0;
            foreach (var addrEx in CartConfig.listAddresses)
            {
                producer_index += 1;
                string addr = addrEx.IPAddress;

                var addrOP = (CartConfig.OPAddress)addrEx;
                if (addrOP.Port > 0)
                {
                    addr += ':' + addrOP.Port.ToString();
                }
                addrEx.index = producer_index; 
                addresses.Add(new SoftOpenProducerAddress() { address = addr, index = producer_index, options = addrOP.Options });
            }
            if (addresses.Count > 0)
            {
                myOP.Set_Producers(addresses.ToArray());
            }

            myOP.Connect_ToolsNet("");
            modDatabase.AppendLogString(string.Format("exit: IntializeConnectionToXSoftOpen() {0} {1}", "!", "!"));
        }




        public void OnChangeTcpStatus(int connector, int subscriber, int status)
        {
            modDatabase.AppendLogString(string.Format("enter: OnChangeTcpStatus() {0} {1} {2}", connector, subscriber, status));
            if (status == 0)
            {
                OnStopCommunications(connector, subscriber);

                IEnumerable<int> akey = from k in myOP_active_connections where k == (connector * 1000 + subscriber) select k;
                myOP_active_connections.RemoveAll(k => akey.Contains<int>(k));
            }
            else
            {
                myOP_active_connections.Add(connector * 1000 + subscriber);
            }

            string text = "Subscriber " + connector.ToString() + "," + subscriber.ToString() + " " + (status > 0 ? "connected" : "disconnected");

            onChangeTcpStatus(text, status == 0? "Yellow": "Green");
            modDatabase.AppendLogString(string.Format("exit: OnChangeTcpStatus() {0} {1} {2}", connector, subscriber, status));
        }

        public CartConfig.OPAddress OPAddress_FromProducerIndex(int producer_index)
        {
            var infoData = (CartConfig.OPAddress)(from k in CartConfig.listAddresses where k.index == producer_index select k).SingleOrDefault();
            return infoData; 
        }

        public int OP_ToolNumber_FromProducerIndex(int producer_index)
        {
            var infoData = OPAddress_FromProducerIndex(producer_index);
            int spNumber = 0;
            if (infoData.Options == "DSTR")
            {
                switch (infoData.Port)
                {
                    case 4545: spNumber = 1; break;
                    case 4546: spNumber = 51; break;
                    case 4547: spNumber = 52; break;
                    case 4548: spNumber = 53; break;
                    case 4549: spNumber = 54; break;
                    case 4550: spNumber = 55; break;
                    case 4551: spNumber = 56; break;
                    case 4552: spNumber = 57; break;
                    case 4553: spNumber = 58; break;
                    case 4554: spNumber = 59; break;
                }
            }
            return spNumber; 
        }

        public bool OnStartCommunications(int conn, int subs)
        { // return defines ACK/NACK to send. 
            new Thread(delegate (object o) {
                dynamic obj = Convert.ChangeType(o, o.GetType());
                int connector = obj.conn;
                int subscriber = obj.subs;
                modDatabase.AppendLogString(string.Format("enter: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                string text = null;
                int error = 0;
                if (connector == 0) // i.e. subscriber is producer, i.e. OP Tool
                {
                    while(!Seq.bBuildAndSeqIsOpen)
                    {
                        Thread.Sleep(10); 
                        if(Seq.State == (short)States.STATE_CLOSED)
                        {
                            modDatabase.AppendLogString(string.Format("quit: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                            return; 
                        }
                    }

                    int producer_index = subscriber;
                    int spNumber = OP_ToolNumber_FromProducerIndex(producer_index);

                    lock (Seq) // Lock(Seq)
                    {
                        if (DiscoverOPSpindlesMaxTorque(producer_index, spNumber))
                        {
                            modDatabase.AppendLogString(string.Format("sending disable: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                            myOP.DisableTool(producer_index, spNumber, ref error);
                        }

                        modDatabase.AppendLogString(string.Format("subscribing results: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                        myOP.SubscribeResults(producer_index, spNumber, 4, ref error);
                        if (error != 0)
                        {
                            modDatabase.AppendLogString(string.Format("subscribing results: error {0}", error));
                        }

                        modDatabase.AppendLogString(string.Format("subscribing alarms: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                        myOP.SubscribeApplicationAlarm(true, producer_index, spNumber, ref error);
                        if (error != 0)
                        {
                            modDatabase.AppendLogString(string.Format("subscribing alarms: error {0}", error));
                        }

                        modDatabase.AppendLogString(string.Format("subscribing scans: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
                        myOP.SubscribeVehicleIDNumber(true, producer_index, spNumber, ref error);
                        if(error != 0)
                        {
                            modDatabase.AppendLogString(string.Format("subscribing scans: error {0}", error));
                        }

                        onMyAPI_evChangeConnectionStatus(true);
                    }

                    text = "OP Tool " + producer_index.ToString() + " " + "started communication";
                }
                else
                {
                    bolPINPointConnected = true;
                    text = "PINPoint " + connector.ToString() + "," + subscriber.ToString() + " " + "started communication";
                }

                onStartCommunicationsCallback(text);

                modDatabase.AppendLogString(string.Format("exit: thread OnStartCommunications() {0} {1} {2}", connector, subscriber, "!"));
            }).Start(new { conn, subs });

            return true;
        }

        public bool OnStopCommunications(int connector, int subscriber)
        { // return defines ACK/NACK to send. 
            modDatabase.AppendLogString(string.Format("entering gate: OnStopCommunications() {0} {1} {2}", connector, subscriber, "!"));
            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }

            //the Interlocked.Decrement is deffered to onStopCommunicationsCallback() which is executed in main thread. 

            modDatabase.AppendLogString(string.Format("enter: OnStopCommunications() {0} {1} {2}", connector, subscriber, "!"));

            bool lock_GUI = false; 

            if (connector == 0) // OP controller, i.e. subscriber is producer
            {
                int producer_index = subscriber;
                var infoData = OPAddress_FromProducerIndex(producer_index);

                ClearToolInfoByHostIndex(subscriber, infoData.Options);
                onMyAPI_evChangeConnectionStatus(false);
            }
            else // PINPoint
            {
                bolPINPointConnected = false;
                lock_GUI = true; 

            }

            onStopCommunicationsCallback(lock_GUI, connector, subscriber);

            modDatabase.AppendLogString(string.Format("exit: OnStopCommunications() {0} {1} {2}", connector, subscriber, "!"));
            return true;
        }

        public bool OnFasteningDataSubscribe(int connector, int subscriber, int request)
        {
            bool isActive = new int[] { 1, 3 }.Contains(request);
            if (!isActive)
            {
                if (modCommunicationStatus.pboolOPFasteningDataSubscribed &&
                    modCommunicationStatus.pintOPSubscriberSequentialNumber == subscriber &&
                    modCommunicationStatus.pintOPActivePort == connector)
                {
                    modCommunicationStatus.pintOPActivePort = connector;
                    modCommunicationStatus.pintOPSubscriberSequentialNumber = subscriber;
                    modCommunicationStatus.pboolOPFasteningDataSubscribed = false;
                }
            }
            else
            {
                modCommunicationStatus.pintOPActivePort = connector;
                modCommunicationStatus.pintOPSubscriberSequentialNumber = subscriber;
                modCommunicationStatus.pboolOPFasteningDataSubscribed = true;
            }
            return true;
        }

        public bool OnIdentifierDownload(int connector, int subscriber, String id)
        {
            // make sure no previously started Action running. 
            // obtain a lock. 
            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }

            bool isGood = false;

            doInvoke((Action)delegate () {
                isGood = SelectSequenceByMID150(id);
            });

            if(isGood)
            {
                onIdentifierDownloadCallback();
            }
            else
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
            }

            return isGood;
        }

        public bool OnEnableTool(int connector, int subscriber, int tool_index /*for open protocol it is zero*/)
        {
            bool rc = true;
            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                modDatabase.AppendLogString(string.Format("entering gate: OnEnableTool() {0} {1} {2}", connector, subscriber, "!"));
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }
            modDatabase.AppendLogString(string.Format("enter: OnEnableTool() {0} {1} {2}", connector, subscriber, "!"));
            doInvoke((Action)delegate () {
                modCommunicationStatus.pboolOPToolEnabled = true;
                EnableTool();
                modDatabase.AppendLogString(string.Format("releasing gate: OnEnableTool() {0} {1} {2}", connector, subscriber, "!"));
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
            });
            modDatabase.AppendLogString(string.Format("exit: OnEnableTool() {0} {1} {2}", connector, subscriber, "!"));
            return rc;
        }
        public bool OnDisableTool(int connector, int subscriber, int tool_index /*for open protocol it is zero*/)
        {
            modDatabase.AppendLogString(string.Format("entering gate: OnDisableTool() {0} {1} {2}", connector, subscriber, "!"));
            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }
            modDatabase.AppendLogString(string.Format("enter: OnDisableTool() {0} {1} {2}", connector, subscriber, "!"));
            doInvoke((Action)delegate () {
                DisableTool();
                modCommunicationStatus.pboolOPToolEnabled = false;
                modDatabase.AppendLogString(string.Format("releasing gate: OnDisableTool() {0} {1} {2}", connector, subscriber, "!"));
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
            });
            modDatabase.AppendLogString(string.Format("exit: OnDisableTool() {0} {1} {2}", connector, subscriber, "!"));
            return true;
        }

        public bool OnSelectPSet(int connector, int subscriber, int pset)
        {
            modDatabase.AppendLogString(string.Format("entering gate: OnSelectPSet() {0} {1} {2}", connector, subscriber, pset));
            // pset is step number (Step#) in current sequence (SeqID).
            bool isOk = true;

            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }
            modDatabase.AppendLogString(string.Format("enter: OnSelectPSet() {0} {1} {2}", connector, subscriber, pset));
            isOk = SelectPsetByMID18((short)pset);

            modDatabase.AppendLogString(string.Format("releasing gate: OnSelectPSet() {0} {1} {2}", connector, subscriber, pset));
            Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);

            modDatabase.AppendLogString(string.Format("exit: OnSelectPSet() {0} {1} {2}", connector, subscriber, pset));
            return isOk;
        }

        public bool OnRequest2SendPSetNumbers(int connector, int subscriber, ref short[] psets)
        {
            modDatabase.AppendLogString(string.Format("enter: OnRequest2SendPSetNumbers() {0} {1} {2}", connector, subscriber, "!"));
            while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
            {
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                Thread.Sleep(10);
            }
            bool rv = GetPsetsArray(ref psets);
            Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
            modDatabase.AppendLogString(string.Format("exit: OnRequest2SendPSetNumbers() {0} {1} {2}", connector, subscriber, "!"));
            return rv;
        }

        public bool OnRundownResult(int connector, int subscriber, XCOREAPI_SPINDLE_FCRDRESULT result)
        {
            modDatabase.CreateNewLogFile("Result"); 
            modDatabase.AppendLogString(string.Format("enter: OnRundownResult() {0} {1} {2}", connector, subscriber, "!"));
            var obj = Task.Run(() =>
            {
                PutRundownResults(result, out float sngTorque, out float sngAngle, out string strTimeStamp, ""); // also increments and decrements pintBackgroundCommunications
                onUpdateControls_evNewRundown(sngTorque, sngAngle, strTimeStamp);
            });

            modDatabase.AppendLogString(string.Format("exit: OnRundownResult() {0} {1} {2}", connector, subscriber, "!"));
            return !obj.IsCanceled;
        }

        public bool OnApplicationAlarm(int connector, int connection_index, int spNumber, int ctrl_status, int tool_status, string error)
        {
            new Thread(delegate () {
                modDatabase.AppendLogString(string.Format("enter: OnApplicationAlarm() {0} {1} {2} {3} {4} {5}", connector, connection_index, spNumber, ctrl_status, tool_status, error));
                if (spNumber == 0)
                {
                    spNumber = OP_ToolNumber_FromProducerIndex(connection_index);

                }
                bool anError = false; 
                if(error != null)
                {
                    switch(error[0])
                    {
                        case 'E':
                            anError = error != "E000" && error != "E017";
                            break;
                        case 'I':
                            anError = error == "I003";
                            break;
                    }
                }
                //var toolInfo = (from k in ToolLib.ToolInfo where k.intHostIndex == connection_index && k.strSpNumber == spNumber.ToString() select k).SingleOrDefault();
                List<int> result = ToolLib.ToolInfo.Select((k, i) => new { i, k })
                    .Where(t => t.k.intHostIndex == connection_index && t.k.strSpNumber == spNumber.ToString())
                    .Select(t => t.i).ToList();
                if(result.Count > 0)
                {
                    if (tool_status != 1 && anError)
                    {
                        ToolLib.ToolInfo[result[0]].intHostIndex = 0;
                        ToolLib.ToolInfo[result[0]].strSpNumber = null;
                        ToolLib.ToolInfo[result[0]].strIPAddress = null;
                        ToolLib.ToolInfo[result[0]].strToolName = null;
                        onMyAPI_evChangeConnectionStatus(false);
                    }
                }
                else
                if (tool_status == 1 || error == "I002")
                {
                    doBeginInvoke((Action)delegate ()
                    {
                        lock (Seq) // Lock(Seq)
                        {
                            if (DiscoverOPSpindlesMaxTorque(connection_index, spNumber))
                            {
                                onMyAPI_evChangeConnectionStatus(Seq.State != (short)States.STATE_STOPPED);
                            }
                        }
                    });
                }
                modDatabase.AppendLogString(string.Format("exit: OnApplicationAlarm() {0} {1} {2} {3} {4} {5}", connector, connection_index, spNumber, ctrl_status, tool_status, error));
            }).Start();

            return true;
        }

        public bool OnApplicationAlarmStatus(int connector, int connection_index, int spNumber, int status, int ctrl_status, int tool_status, string error)
        {
            modDatabase.AppendLogString(string.Format("enter: OnApplicationAlarmStatus() {0} {1} {2} {3} {4} {5} {6}", connector, connection_index, spNumber, status, ctrl_status, tool_status, error));
            modDatabase.AppendLogString(string.Format("exit: OnApplicationAlarmStatus() {0} {1} {2} {3} {4} {5} {6}", connector, connection_index, spNumber, status, ctrl_status, tool_status, error));
            return true;
        }

        public bool OnVehicleIDNumber(int connector, int connection_index, int spNumber, string vin, string ident2, string ident3, string ident4)
        {
            if (vin != null && vin.Length > 0)
            {
                vin = vin.Split('\r')[0];
            }
            int seqId = -1; 
            modDatabase.AppendLogString(string.Format("enter: OnVehicleIDNumber() {0} {1} {2} {3} {4} {5} {6}", connector, connection_index, spNumber, vin, ident2, ident3, ident4));
            try
            {
                if(vin != null && vin.Length > 0)
                {
                    seqId = SeqIdFromCategory3Label(vin);

                    onGuiBarCodeRead(vin);
                }
            }
            catch (Exception)
            {
            }
            modDatabase.AppendLogString(string.Format("exit: OnVehicleIDNumber() {0} {1} {2} {3} {4} {5} {6} seq.id={7}", connector, connection_index, spNumber, vin, ident2, ident3, ident4, seqId));
            return true;
        }




        public bool OnGetDbData(ref XCOREAPI_SPINDLE_FCRDRESULT result, double aDateTime)
        {
            bool rv = false;
            return rv;
        }

        class Para
        {
            public int N;
            public bool isNOProt;
            public bool selectAnyway;
            public XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS A;
            public int pset; 
        };



        public void InitializeConnections()
        {
            IntializeConnectionToXSoftOpen();
        }

        private double GetTargetTorque4Fastener(bool isNOProt, string trqUnits)
        {
            double Torque = float.Parse(Steps[Seq.Step_Renamed].TargetTorque.ToString()); 
            if (Torque < Convert.ToInt64(Steps[Seq.Step_Renamed].LowTqLim))
            {
                Torque = Convert.ToInt64(Steps[Seq.Step_Renamed].HighTqLim);
            }

            Torque = ConvertTorqueToLbft(trqUnits, Torque);

            return Torque;
        }


        static public int sendAppData_threadsStarted = 0;



        public string SendCartStepParameters()
        {
            modDatabase.AppendLogString(string.Format("enter: SendCartStepParameters() {0} {1} {2}", "!", "!", "!"));
            short i = 0;

            InitializeConnections(); 


            short intDir = 0;

            string strMess = null;

            XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS BasicAppSettings = new XCoreNet.XCOREAPI_BASIC_APPLICATION_SETTINGS();

            if (Steps[Seq.Step_Renamed].bAngleEnabled && Convert.ToInt32(Steps[Seq.Step_Renamed].TargetAng) != 0)
            {
                BasicAppSettings.eStrategy = 2;
            }
            else
            {
                BasicAppSettings.eStrategy = 1;

                //Steps[Seq.Step_Renamed].Ang_H = 9999;

                //Steps[Seq.Step_Renamed].Ang_L = 0;

                Steps[Seq.Step_Renamed].TargetAng = 0;
            }

            onSendCartStepParameters();

            string trqUnits = "lb-ft";
            if (Steps[Seq.Step_Renamed].TorqueUnits.Length > 0)
            {
                trqUnits = Steps[Seq.Step_Renamed].TorqueUnits;
            }

            ;


            //Remove fastner torque limit....If tool hits this torque value the tool is bad and needs to be replaced.  Controller will put up a message.
            //Rundown result will have an error code to signify
            BasicAppSettings.flRemFastTorqueLimit = 0;

            //High torque limit for current rundowm
            BasicAppSettings.flTqHighLimit = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].HighTqLim.ToString()));// (float)(Steps[Seq.Step_Renamed].HighTqLim);

            //Low torque limit for current rundowm
            BasicAppSettings.flTqLowLimit = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].LowTqLim.ToString()));

            //Torque from which angle mesurment starts
            BasicAppSettings.flTqThreshold = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].ThresholdTk.ToString()));

            //Torque when data collection starts.  Must be lower than everything else but higher than noise from free run
            BasicAppSettings.flTqTrigger = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].PreFasThres.ToString()));

            //Torque to shut off first stage.  first stage is fast rundown to get bolt engauged.  Maybe same as threashold
            BasicAppSettings.flTqTurnOffStage1 = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].DownShiftTk.ToString()));

            //Final Stage to stop tool motor.  Taget torque to achinve for staragy 1
            BasicAppSettings.flTqTurnOffStage2 = (float)ConvertTorqueValue(trqUnits, "lb-ft", double.Parse(Steps[Seq.Step_Renamed].TargetTorque.ToString()));


            //Angle limit

            BasicAppSettings.iAngleHighLimit = Convert.ToInt32(Steps[Seq.Step_Renamed].Ang_H);
            if (BasicAppSettings.iAngleHighLimit <= 0)
            {
                BasicAppSettings.iAngleHighLimit = 9999;

                Steps[Seq.Step_Renamed].Ang_H = 9999;
            }

            //Angle limit

            BasicAppSettings.iAngleLowLimit = Convert.ToInt32(Steps[Seq.Step_Renamed].Ang_L);
            //Does not work with eStrategy = 1.  only used for eStrategy = 2

            if (Convert.ToInt32(Steps[Seq.Step_Renamed].TargetAng) > 0)
            {

                BasicAppSettings.iShutOffAngle = Convert.ToInt32(Steps[Seq.Step_Renamed].TargetAng);
            }
            else
            {
                BasicAppSettings.iShutOffAngle = 0;
            }

            intDir = 1;
            if (Steps[Seq.Step_Renamed].CCW == true)
                intDir = -1;

            //Stage 1 speed, high speed
            BasicAppSettings.iStage1Speed = Convert.ToInt16(Steps[Seq.Step_Renamed].RunDownSpd) * intDir; // 10/26/2017

            //60-70 Nm at high speed is dangerous
            //Stage 2 speed

            BasicAppSettings.iStage2Speed = Convert.ToInt16(Steps[Seq.Step_Renamed].DownShiftSpd) * intDir;
            //60-70 Nm at high speed is dangerous
            //Max limit of torque when tool is in reverse
            BasicAppSettings.iBackOffMaxTorque = 30;
            //Speed when tool is starting to reverse
            BasicAppSettings.iStartingBackOffSpeed = 20 * intDir;
            //Second statge for backoff reverse. Controller controls time of speed switch
            BasicAppSettings.iBackoffSpeed = 90 * intDir;

            BasicAppSettings.clockwiseRotation = Steps[Seq.Step_Renamed].CCW == false;

            double Torque = 0;

            for (i = 0; i <= ToolLib.ToolsTot; ++i)
            {
                pstrSpindlesIsUsed[i] = "777";
            }

            ToolLib.pstrMultiToolsString = ""; 

            int idxToolInfo = -1; 

            for (i = ToolLib.ToolsTot; i >= 0; i--) // sorted ASC by max. torque 
            {
                bool sendNow = false;
                bool isNOProt = Strings.InStr(ToolLib.ToolInfo[i].strToolName, "NOProt") != 0;

                bool selectAnyway = false/*isNOProt && i == ToolLib.ToolsTot*/;

                if (ToolLib.ToolInfo[i].strSpNumber == null)
                {
                    continue;
                }
                //if (ToolLib.ToolInfo[i].sngMaxSpeed == 0 && BasicAppSettings.iStage2Speed > 0)
                //{
                //    continue; 
                //}
                if (ToolLib.ToolInfo[i].sngMaxSpeed > 0 && BasicAppSettings.iStage2Speed == 0)
                {
                    continue;
                }

                Torque = GetTargetTorque4Fastener(isNOProt, trqUnits);

                if (Torque >= ToolLib.ToolInfo[i].sngMinTorque && (selectAnyway || Torque < ToolLib.ToolInfo[i].sngMaxTorque))
                {
                    sendNow = ToolLib.pBoolMultiToolsEnabled;

                    if (isNOProt)
                    {
                        pstrSpindlesIsUsed[i] = ToolLib.ToolInfo[i].strSpNumber;
                    }
                    else
                    {
                        pstrSpindlesIsUsed[i] = "888";
                    }
                    idxToolInfo = i; 
                }
                else
                if (Torque >= ToolLib.ToolInfo[i].sngMaxTorque)
                {
                    sendNow = idxToolInfo > 0 && !ToolLib.pBoolMultiToolsEnabled;
                }

                int pset = -1;

                if (ToolLib.ToolInfo[i].sngMaxSpeed == 0)
                {
                    if(Strings.InStr(ToolLib.ToolInfo[i].strToolName, "DeltaWrench") != 0)
                    {
                        ToolLib.ToolInfo[i].intCurrentStepNumber = Seq.Step_Renamed; // do not download, the PSet is preprogrammed on Desoutter wrench. 
                        pset = GetPSetNumberFromStepSpec(Seq.Step_Renamed);
                    } else
                    {
                        pset = 1;
                    }
                    
                    if (pset == -1)
                    {
                        pset = Seq.Step_Renamed;
                    }
                }


                if (sendNow)
                {
                    ++sendAppData_threadsStarted;

                    InitializeConnections();

                    new Thread((delegate (object j) {
                        Para obj = (Para)j;
                        modDatabase.AppendLogString(string.Format("enter: Thread((delegate (object j)) {0} {1} {2} {3}", obj.N, obj.isNOProt, obj.selectAnyway, obj.pset));
                        string msg = "";
                        int err = 0;
                        bool downloadingQShield = ToolLib.ToolInfo[obj.N].sngMaxSpeed == 0;
                        if (Microsoft.VisualBasic.Strings.InStr(ToolLib.ToolInfo[obj.N].strToolName, "DeltaWrench") == 0)
                        {
                            msg = SendAppData(ref obj.A, ToolLib.ToolInfo[obj.N].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[obj.N].strSpNumber)), obj.isNOProt, downloadingQShield);
                        }
                        err = (int)Conversion.Val(msg); 
                        if (err == 0)
                        {
                            msg = "";
                            if (modCommunicationStatus.pboolOPToolEnabled)
                            {
                                if(ToolLib.ToolInfo[obj.N].intCurrentStepNumber != Seq.Step_Renamed || pset >= 0) {
                                    string errstr = SelectApplicationCurrent(ToolLib.ToolInfo[obj.N].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[obj.N].strSpNumber)), obj.isNOProt, obj.pset);
                                    if (!String.IsNullOrEmpty(errstr))
                                    {
                                        err = (int)Conversion.Val(errstr);
                                        if (err != 0)
                                        {
                                            msg = errstr; // String.Format("{0}", err);
                                        }
                                    }
                                }

                                if (err == 0) {
                                    string strToolindication = String.Format("<{0}={1}Nm>", ToolLib.ToolInfo[obj.N].strToolName, ToolLib.ToolInfo[obj.N].sngMaxTorque);
                                    if(!ToolLib.pstrMultiToolsString.Contains(strToolindication))
                                    {
                                        ToolLib.pstrMultiToolsString += strToolindication;
                                    }
                                    ToolLib.ToolInfo[obj.N].intCurrentStepNumber = Seq.Step_Renamed;
                                }
                            }
                        }

                        if (err != 0)
                        {
                            if (pstrSpindlesIsUsed[obj.N] == "888" || (!ToolLib.pBoolMultiToolsEnabled && !obj.selectAnyway))
                            {
                                pstrSpindlesIsUsed[obj.N] = "";
                            }
                        }
                        else
                        if (!ToolLib.pBoolMultiToolsEnabled)
                        {
                            for (int x = obj.N + 2; x <= ToolLib.ToolsTot; ++x)
                            {
                                pstrSpindlesIsUsed[x] = "";
                            }
                        }

                        if(msg.Length > 0)
                        {
                            if(strMess?.Length > 0)
                            {
                                strMess += ' ';
                            }
                            strMess += msg;
                        }
                        modDatabase.AppendLogString(string.Format("exit: Thread((delegate (object j)) {0} {1} {2} {3}", obj.N, obj.isNOProt, obj.selectAnyway, obj.pset));

                        --sendAppData_threadsStarted;

                    })).Start(new Para { N = idxToolInfo, isNOProt = isNOProt, selectAnyway = selectAnyway, A = BasicAppSettings, pset = pset });
                }

                if (Torque >= ToolLib.ToolInfo[i].sngMaxTorque)
                {
                    break;
                }
            }

            int count = 0; 
            while (sendAppData_threadsStarted > 0)
            {
                RunIdle();
                ++count; 
            }

            if (!bolPINPointConnected)
            {
                double err = Conversion.Val(strMess); 
                if (err == 0 || err == 999)
                {
                    EnableOP();
                }
            }

            modDatabase.AppendLogString(string.Format("exit: SendCartStepParameters() {0} {1} {2}", strMess, "!", "!"));
            return strMess;

        }

        public string EnableTool()
        {
            string str;
            str = EnableNOProt();
            str += EnableOP();

            return str;
        }

        private string EnableNOProt()
        {
            modDatabase.AppendLogString(string.Format("enter: EnableNOProt() {0} {1} {2}", "!", "!", "!"));
            string rv = "";
            XCoreNet.XCOREAPI_SELECT_APPLICATION SelectApp = new XCoreNet.XCOREAPI_SELECT_APPLICATION();
            short i = 0;

            XCoreNet.XCOREAPI_SELECT_APP selapp = new XCoreNet.XCOREAPI_SELECT_APP();
            SelectApp.appsel = selapp;
            for (i = 1; i <= ToolLib.ToolsTot; i++)
            {
                if (pstrSpindlesIsUsed[i] != "888" & pstrSpindlesIsUsed[i] != "777" & !string.IsNullOrEmpty(pstrSpindlesIsUsed[i]))
                {
                    rv += SelectApplicationCurrentNOProt(ToolLib.ToolInfo[i].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[i].strSpNumber)), SelectApp.appsel.uidApplication);

                    pstrSelectedToolModel[i] = ToolLib.ToolInfo[i].strToolName;
                }

            }

            modDatabase.AppendLogString(string.Format("exit: EnableNOProt() {0} {1} {2}", "!", "!", "!"));
            return rv;

        }

        private string EnableOP()
        {
            modDatabase.AppendLogString(string.Format("enter: EnableOP() {0} {1} {2}", "!", "!", "!"));
            string rv = "";

            for (short i = 1; i <= ToolLib.ToolsTot; i++)
            {
                if (pstrSpindlesIsUsed[i] == "888")
                {
                    int error = 0;
                    myOP.EnableTool(ToolLib.ToolInfo[i].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[i].strSpNumber)), ref error);
                    if (error != 0)
                    {
                        rv += String.Format("EnableTool OP error {0};", error);
                    }
                    else
                    {
                        rv += SelectApplicationCurrentOP(ToolLib.ToolInfo[i].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[i].strSpNumber)), -1);

                        pstrSelectedToolModel[i] = ToolLib.ToolInfo[i].strToolName;
                    }
                }
            }

            modDatabase.AppendLogString(string.Format("exit: EnableOP() {0} {1} {2}", "!", "!", rv.Length > 0? rv: "!"));
            return rv;
        }

        public string DisableTool()
        {
            string str;
            str = DisableNOProt();
            str += DisableOP();

            for (int x = 0; x < pstrSelectedToolModel.Length; ++x)
            {
                pstrSelectedToolModel[x] = "";
            }


            return str;
        }

        private string DisableNOProt()
        {
            modDatabase.AppendLogString(string.Format("enter: DisableNOProt() {0} {1} {2}", "!", "!", "!"));

            modDatabase.AppendLogString(string.Format("exit: DisableNOProt() {0} {1} {2}", "!", "!", "!"));

            return "";

        }

        private string DisableOP()
        {
            modDatabase.AppendLogString(string.Format("enter: DisableOP() {0} {1} {2}", "!", "!", "!"));
            string functionReturnValue = "";

            for (short i = 1; i <= ToolLib.ToolsTot; i++)
            {
                bool isOP = Strings.InStr(ToolLib.ToolInfo[i].strToolName, "AtlasCopco") != 0;
                if(!isOP)
                {
                    isOP = Strings.InStr(ToolLib.ToolInfo[i].strToolName, "DSTR") != 0;
                }

                if (isOP && pstrSpindlesIsUsed[i] != "777")
                {
                    int error = 0;
                    myOP.DisableTool(ToolLib.ToolInfo[i].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[i].strSpNumber)), ref error);

                    if (error != 0) {
                        functionReturnValue += String.Format("DisableTool OP error {0};", error);
                        myOP.SelectPSet(ToolLib.ToolInfo[i].intHostIndex, Convert.ToInt32(Conversion.Val(ToolLib.ToolInfo[i].strSpNumber)), 0, ref error);
                    }
                }

            }

            modDatabase.AppendLogString(string.Format("exit: DisableOP() {0} {1} {2}", "!", "!", "!"));
            return functionReturnValue;

        }

        private string SelectApplicationCurrent(int producerIndex, int spindleNumber, bool isNOProt, int pset = -1)
        {
            string rv = "";
            if (isNOProt)
            {
                rv = SelectApplicationCurrentNOProt(producerIndex, spindleNumber, pset);
            }
            else
            {
                rv = SelectApplicationCurrentOP(producerIndex, spindleNumber, pset);
            }
            return rv;
        }
        private string SelectApplicationCurrentOP(int producerIndex, int spindleNumber, int pset)
        {
            modDatabase.AppendLogString(string.Format("enter: SelectApplicationCurrentOP() {0} {1} {2}", producerIndex, spindleNumber, pset));
            string rv = "";
            int error = 0;
            myOP.SelectPSet(producerIndex, spindleNumber, pset, ref error); // -1 means use last updated PSet; it is because DSTR support may use PSet 2 for angle control. 
            if (error != 0)
            {
                rv = error.ToString() + " :Open Protocol error";
            }
            modDatabase.AppendLogString(string.Format("exit: SelectApplicationCurrentOP() {0} {1} {2}", producerIndex, spindleNumber, pset));
            return rv;
        }
        private string SelectApplicationCurrentNOProt(int producerIndex, int spindleNumber, int pset)
        {
            modDatabase.AppendLogString(string.Format("enter: SelectApplicationCurrentNOProt() {0} {1} {2}", producerIndex, spindleNumber, pset));

            modDatabase.AppendLogString(string.Format("exit: SelectApplicationCurrentNOProt() {0} {1} {2}", producerIndex, spindleNumber, pset));

            return "";

        }

        public void PutRundownResults(XCoreNet.XCOREAPI_SPINDLE_FCRDRESULT res, out float sngTorque, out float sngAngle, out string strTimeStamp, string pstrToolModel_Spindle)
        {
            bool decrementOnExit = false;
            bool doSendRFesult = true; 

            if(String.IsNullOrEmpty(res.rdresult.Vehicle) || String.IsNullOrWhiteSpace(res.rdresult.Vehicle))
            {
                res.rdresult.Vehicle = onGet_CurrentBuildNumber();
                res.rdresult.Controller = onGet_CurrentStationName(); 
            }

            if (modCommunicationStatus.pboolOPFasteningDataSubscribed || doSendRFesult)
            {
                modDatabase.AppendLogString(string.Format("entering gate: PutRundownResults() {0} {1} {2}", pstrToolModel_Spindle, "!", "!"));
                while (Interlocked.Increment(ref modCommunicationStatus.pintBackgroundCommunications) > 1)
                {
                    Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                    Thread.Sleep(10);
                }
                myOP.Send_SpindleFCRundownResult(res, modCommunicationStatus.pintOPActivePort, modCommunicationStatus.pintOPSubscriberSequentialNumber);
                decrementOnExit = true;
            }

            modDatabase.AppendLogString(string.Format("enter: PutRundownResults() {0} {1} {2}", pstrToolModel_Spindle, "!", "!"));

            float torq = sngTorque = (float)ConvertTorqueFromLbft(res.rdresult.FINALTRQ, Steps[Seq.Step_Renamed].TorqueUnits);
            float angl = sngAngle = res.rdresult.FINALANGLE;
            string tmst = strTimeStamp = res.rdresult.CREATIONTIME;


            int resBits = res.rdresult.ENDResultBits; 

            //Bit 1 Rundown angle max shut off
            //Bit 2 Rundown angle min shut off
            //Bit 3 Torque max shut off
            //Bit 4 Angle max shut off
            //Bit 5 Self - tap torque max shut off
            //Bit 6 Self - tap torque min shut off
            //Bit 7 Prevail torque max shut off
            //Bit 8 Prevail torque min shut off
            //Bit 9 Prevail torque compensate overflow
            //Bit 10 Current monitoring max shut off
            //Bit 11 Post view torque min torque shut off
            //Bit 12 Post view torque max torque shut off
            //Bit 13 Post view torque Angle too small
            //Bit 14 Trigger lost
            //Bit 15 Torque less than target
            //Bit 16 Tool hot
            //Bit 17 Multistage abort
            //Bit 18 Rehit
            //Bit 19 DS measure failed
            //Bit 20 Current limit reached
            //Bit 21 End Time out shutoff
            //Bit 22 Remove fastener limit exceeded
            //Bit 23 Disable drive
            //Bit 24 Transducer lost
            //Bit 25 Transducer shorted
            //Bit 26 Transducer corrupt
            //Bit 27 Sync timeout
            //Bit 28 Dynamic current monitoring min
            //Bit 29 Dynamic current monitoring max
            //Bit 30 Angle max monitor
            //Bit 31 Yield nut off
            //Bit 32 Yield too few samples


            onSet_pstrToolSerial(res.rdresult.Serialnumber);


            if (CartConfig.pbolDisplayData2Grid == true)
            {
                int iCurrFast = Seq.Fast;
                int iCurrStep = Seq.Step_Renamed;

                modCommunicationStatus.pboolOPToolEnabled = true;

                synchrStoreRundownResults(torq, angl, tmst, resBits, pstrToolModel_Spindle); 

                modCommunicationStatus.pboolOPToolEnabled = false; 
            }

            if (decrementOnExit)
            {
                modDatabase.AppendLogString(string.Format("releasing gate: PutRundownResults() {0} {1} {2}", pstrToolModel_Spindle, "!", "!"));
                Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
            }
            modDatabase.AppendLogString(string.Format("exit: PutRundownResults() {0} {1} {2}", pstrToolModel_Spindle, "!", "!"));
        }


        public bool SelectPsetByMID18(short pset)
        {
            modDatabase.AppendLogString(string.Format("enter: SelectPsetByMID18() {0} {1} {2}", pset, "!", "!"));
            bool isOk = modCommunicationStatus.pintOPSequenceSelected > 0 && pset > 0 && pset < Steps.Length;
            if (isOk)
            {
                var obj = Task.Run(() =>
                {
                    onSelectPsetByMID18(pset);
                });
            }
            modDatabase.AppendLogString(string.Format("exit: SelectPsetByMID18() {0} {1} {2}", pset, "!", "!"));
            return isOk;
        }

        public bool GetPsetsArray(ref short[] psets)
        {
            if (modCommunicationStatus.pintOPSequenceSelected == 0 || Steps == null)
            {
                return false;
            }
            if (Steps.Length <= 1)
            {
                return false;
            }
            psets = new short[Steps.Length - 1];
            for (int j = 0; j < psets.Length; ++j)
            {
                psets[j] = (short)(j + 1);
            }
            return true;
        }

        public bool SelectSequenceByEquipmentTypeOrEquipment(string equipmentOrEquipmentType, DS7TrqCartWpf.RunSequenceDropdownType runSequenceDropdownType)
        {
            modDatabase.AppendLogString(string.Format("enter: SelectSequenceByEquipmentTypeOrEquipment() {0} {1} {2}", equipmentOrEquipmentType, "!", "!"));
            onActivateEquipmentTypeOrEquipment(equipmentOrEquipmentType, runSequenceDropdownType);
            modDatabase.AppendLogString(string.Format("exit: SelectSequenceByEquipmentTypeOrEquipment() {0} {1} {2}", equipmentOrEquipmentType, "!", "!"));
            return false;
        }

        public bool SelectSequenceByMID150(string identificator)
        {
            modDatabase.AppendLogString(string.Format("enter: SelectSequenceByMID150() {0} {1} {2}", identificator, "!", "!"));
            Regex parseRegex = new Regex(@"(?:\%([\w\s\-/\\\x22\x27\.\!\:\(\)\#\,\[\]]*)\%([\w\s\-/\\\x22\x27\.\!\:\(\)\#\,\[\]]*)\%([\w\s\-/\\\x22\x27\.\!\:\(\)\#\,\[\]]*))|(^\d{1,6}$)");

            //          PS> "%Program-name%Area51%111" -Match '(?:\%([\w\s\-]*)\%([\w\s\-]*))|(^\d{1,6}$)'
            //          True
            //          PS> $matches
            //          Name                           Value
            //          -------- -
            //          2                              Area51
            //          1                              Program-name
            //          0                              %Program-name%Area51

            //          PS> "12346" - Match '(?:\%([\w\s\-]*)\%([\w\s\-]*))|(^\d{1,6}$)'
            //          True
            //          PS> $matches
            //          Name                           Value
            //          -------- -
            //          3                              12346
            //          0                              12346

            String seqId = "";
            String cat1Label = "";
            String cat4Label = "";

            string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;

            MatchCollection matches = parseRegex.Matches(identificator);
            if (matches.Count == 1)
            {
                GroupCollection groups = matches[0].Groups;
                if (groups.Count == 5)
                {
                    if (groups[4].Value.Length > 0)
                    {
                        seqId = groups[4].Value;
                    }
                    else
                    {
                        cat1Label = groups[1].Value;
                        if (groups[2].Value.Length == 0 && groups[3].Value.Length == 0)
                        {
                            cat4Label = "";
                        }
                        else
                        {
                            cat4Label = $"{groups[2].Value}-{groups[3].Value}";
                        }
                    }
                }
            }
            else
            {
                cat1Label = identificator;
            }

            var cat4LabelArray = cat4Label.Contains("-") ? cat4Label.Split('-') : new string[0];
            var equipmentType = cat4LabelArray.Length > 0 ? cat4LabelArray[0] : "";
            var equipment = cat4LabelArray.Length > 1 ? string.Join("-", cat4LabelArray.Skip(1)) : "";

            onActivateSeqId(seqId, cat1Label, cat4Label, equipmentType, equipment, DS7TrqCartWpf.RunSequenceDropdownType.AssemblyStations);

            modDatabase.AppendLogString(string.Format("exit: SelectSequenceByMID150() {0} {1} {2}", identificator, "!", "!"));
            return false;
        }

    }


}
