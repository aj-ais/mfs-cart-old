using DS7Cart;
using DS7TrqCartSql;
using Microsoft.Office.Interop.PowerPoint;
using Microsoft.VisualBasic;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
//using XCoreNet;


namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for RunSeqControl.xaml
    /// </summary>
    public partial class RunSeqControl : UserControl
    {
        const bool CHECK_ALL_STEPS = false;
        const bool NEW_STEP = true;
        const bool NOT_NEW_STEP = false;
        const bool CHECK_CURRENT_STEP_ONLY = true;
        public const bool NOT_AUDIT = false;
        const bool DO_NOT_FORCE_NEW_STEP = false;

        private DS7TrqCartDataModel _ds7TrqCartDataModel;

        internal QRCodeGeneratorControl qrCodeGeneratorControlWindow;

        public string pstrToolSerial;

        public SeqExecInfoType Seq = new SeqExecInfoType();
        public StepInfoType[] Steps;
        public FastDataType[] FastData;

        object[] SetupParams = new object[(int)VsCartParmIds.NBR_CART_PARMS + 1];

        public string CurrBuild;
        // Current Sequence
        public string CurrSeq;
        // Current Sequence ID (Unique # within SeqLib file)
        public int CurrSeqId;
        // Current Sequence ID (Unique # within the current Build file)
        public int CurrSeqId_InBuild;

        // Category1 string - CurrSeq
        public string CurrSeqCat1;
        // Category2 string
        public string CurrSeqCat2;
        // Category3 string
        public string CurrSeqCat3;
        // Category4 string - CurrStation
        public string CurrSeqCat4;

        // Current GM torque strategy
        public short CurrStrategy;

        public delegate void UpdateRundownDelegate(bool tr);

        public SeqExecInfoType PropSeq { get { return Seq; } }
        public bool bShowRundowns;

        string[] StatesDesc = new string[(int)States.TOTAL_STATES + 1];
        string[] EventCodesDesc = new string[(int)EventCodes.TOTAL_EVCODES + 1];

        //XCoreNetExtension xcoreNet = null;
        //XSoftOpenExtension xsoftOpenExtension = null;

        public RunSeqControl()
        {
            InitializeComponent();

            //xcoreNet = XCoreNetExtension.GetInstance();

            _ds7TrqCartDataModel = App.RunSeqModel;

            DataContext = _ds7TrqCartDataModel;

        }

        public void Initialize()
        {
            modDatabase.AppendLogString("RunSeqControl.Initialize()");

            InitializeMyComm();

            // Load strings describing Sequence Executive States & Events
            //
            StatesDesc[(int)States.STATE_INITIAL] = "STATE_INITIAL";
            StatesDesc[(int)States.STATE_STOPPED] = "STATE_STOPPED";
            StatesDesc[(int)States.STATE_WAITING_FOR_STEP_ENABLE] = "STATE_WAITING_FOR_STEP_ENABLE";
            StatesDesc[(int)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC] = "STATE_PAUSED_ON_INVALID_TOOL_SPEC";
            StatesDesc[(int)States.STATE_WAITING_FOR_TOOL] = "STATE_WAITING_FOR_TOOL";
            StatesDesc[(int)States.STATE_WAITING_FOR_USER_TO_START_STEP] = "STATE_WAITING_FOR_USER_TO_START_STEP";
            StatesDesc[(int)States.STATE_PAUSED_ON_COMPLETE_FASTENER] = "STATE_PAUSED_ON_COMPLETE_FASTENER";
            StatesDesc[(int)States.STATE_PAUSED_ON_INVALID_PARAMETERS] = "STATE_PAUSED_ON_INVALID_PARAMETERS";
            StatesDesc[(int)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD] = "STATE_WAITING_FOR_PARAMETER_DOWNLOAD";
            StatesDesc[(int)States.STATE_WAITING_FOR_RUNDOWN] = "STATE_WAITING_FOR_RUNDOWN";
            StatesDesc[(int)States.STATE_WAITING_FOR_GRAPH] = "STATE_WAITING_FOR_GRAPH";
            StatesDesc[(int)States.STATE_DELAYING_BETWEEN_RUNDOWNS] = "STATE_DELAYING_BETWEEN_RUNDOWNS";
            StatesDesc[(int)States.STATE_WAITING_FOR_290_AUDIT] = "STATE_WAITING_FOR_290_AUDIT";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT_WRENCH] = "STATE_WAITING_FOR_TCM_AUDIT_WRENCH";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT_DOWNLOAD] = "STATE_WAITING_FOR_TCM_AUDIT_DOWNLOAD";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT] = "STATE_WAITING_FOR_TCM_AUDIT";
            StatesDesc[(int)States.STATE_WAITING_FOR_NEW_PROD_MODE_BUILD] = "STATE_WAITING_FOR_NEW_PROD_MODE_BUILD";
            StatesDesc[(int)States.STATE_STEPTYPE1_WAITING_FOR_READING] = "STATE_STEPTYPE1_WAITING_FOR_READING";
            StatesDesc[(int)States.STATE_STEPTYPE1_PAUSED_ON_COMPLETE_STEP] = "STATE_STEPTYPE1_PAUSED_ON_COMPLETE_STEP";


            EventCodesDesc[(int)EventCodes.EVCODE_START_PRESSED] = "EVCODE_START_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_START_FROM_PROGRAM] = "EVCODE_START_FROM_PROGRAM";
            EventCodesDesc[(int)EventCodes.EVCODE_TOOL_MODEL_CHANGE] = "EVCODE_TOOL_MODEL_CHANGE";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_CYCLECOUNT] = "EVCODE_NEW_CYCLECOUNT";
            EventCodesDesc[(int)EventCodes.EVCODE_DELAY_TIME_EXPIRED] = "EVCODE_DELAY_TIME_EXPIRED";
            EventCodesDesc[(int)EventCodes.EVCODE_STOP_PRESSED] = "EVCODE_STOP_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_DOWNLOAD_COMPLETE] = "EVCODE_DOWNLOAD_COMPLETE";
            EventCodesDesc[(int)EventCodes.EVCODE_GRAPH_IS_READY] = "EVCODE_GRAPH_IS_READY";

            EventCodesDesc[(int)EventCodes.EVCODE_RUN_STEP_PRESSED] = "EVCODE_RUN_STEP_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_RERUN_PRESSED] = "EVCODE_RERUN_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_STEP_SELECTED] = "EVCODE_NEW_STEP_SELECTED";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID] = "EVCODE_NEW_FASTENER_SELECTED_FROM_GRID";
            EventCodesDesc[(int)EventCodes.EVCODE_AUDIT_RECEIVED_FROM_290] = "EVCODE_AUDIT_RECEIVED_FROM_290";
            EventCodesDesc[(int)EventCodes.EVCODE_AUDIT_BUTTON_PRESSED] = "EVCODE_AUDIT_BUTTON_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_STEP_ENABLE_CHANGE] = "EVCODE_STEP_ENABLE_CHANGE";
            EventCodesDesc[(int)EventCodes.EVCODE_DATA_COLLECTED] = "EVCODE_DATA_COLLECTED";

            SetupGeneralParams();
            ReopenCurrBuildAndSeq();

            toolsNetPlaceholder.Child = App.iPAddressListCtrl;
        }

        private void Description_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.RightShift:
                case Key.RightCtrl:
                case Key.RightAlt:
                case Key.Right:
                case Key.Left:
                case Key.LeftAlt:
                case Key.LeftCtrl:
                case Key.LeftShift:
                    return;
            }

            bool isHandled = false;

            char s = KeyEventUtility.GetCharFromKey(e.Key);
            if (s != '\r')
            {
                ObservableCollection<StepTableModel> StepTable = DS7TrqCartDataModel.GetInstance().StepTable;

                string text = ((TextBox)sender).Text + s;

                int j;

                if (text[0] >= '0' && text[0] <= '9')
                {
                    j = (from aStep in StepTable
                         where aStep.PartNumber.StartsWith(text)
                         select Convert.ToInt32(aStep.Step)).FirstOrDefault();
                }
                else
                {
                    j = (from aStep in StepTable
                         where aStep.Description.StartsWith(text)
                         select Convert.ToInt32(aStep.Step)).FirstOrDefault();
                }

                if (j > 0)
                {
                    int n = j - 1;
                    if (stepTable.SelectedIndex != n)
                    {
                        var obj = Task.Run(async () =>
                        {
                            await Task.Delay(10);
                            await Dispatcher.BeginInvoke((Action)delegate ()
                            {
                                stepTable.SelectedIndex = n;
                            });
                        });
                    }
                }
                //isHandled = j <= 0;
            }
            e.Handled = isHandled;
        }

        private void generateQRCodeWindow()
        {
            modDatabase.AppendLogString(string.Format("enter: generateQRCodeWindow() {0}", qrCodeScanTextBox.Text));
            Dispatcher.BeginInvoke((Action)delegate ()
            {
                if (IsWindowOpen<QRCodeGeneratorControl>())
                {
                    qrCodeGeneratorControlWindow.Close();
                }
                qrCodeGeneratorControlWindow = new QRCodeGeneratorControl();
                qrCodeGeneratorControlWindow.Show();
                var vin = qrCodeScanTextBox.Text;
                var qrCodeFilename = qrCodeScanTextBox.Text;
                qrCodeGeneratorControlWindow.ShowQRCode(vin, QRCodeGenerator.ECCLevel.Q, qrCodeFilename);
                resetQRCodeText();
            });
            modDatabase.AppendLogString(string.Format("exit: generateQRCodeWindow() {0}", qrCodeScanTextBox.Text));
        }

        public void resetQRCodeText()
        {
            qrCodeScanTextBox.Text = "";
        }

        public delegate void UpdateToolRuntimeInfoDelegate();

        private void GetCycleStatusFromResultValues(int St, object peakTorque, object finalAngle, ref string strTorqueStatus, ref string bTorqueStatus)
        {
            strTorqueStatus = "Good";
            bTorqueStatus = "True";

            //Check Torque against limits with in program.
            if (Convert.ToSingle(peakTorque) > Convert.ToSingle(Steps[St].HighTqLim))
            {
                strTorqueStatus = "Torque High";
                bTorqueStatus = "False";
            }


            if (Convert.ToSingle(peakTorque) < Convert.ToSingle(Steps[St].LowTqLim))
            {
                strTorqueStatus = "Torque Low";
                bTorqueStatus = "False";
            }


            //Check Torque against limits with in program.
            if (Convert.ToInt32(finalAngle) > Convert.ToInt32(Steps[St].Ang_H))
            {
                if (strTorqueStatus.StartsWith("Good"))
                    strTorqueStatus = "";
                else
                    strTorqueStatus += ", ";
                strTorqueStatus += "Angle High";
                bTorqueStatus = "False";
            }


            if (Convert.ToInt32(finalAngle) < Convert.ToInt32(Steps[St].Ang_L))
            {
                if (Convert.ToBoolean(strTorqueStatus.StartsWith("Good")) == true)
                    strTorqueStatus = "";
                else
                    strTorqueStatus += ", ";
                strTorqueStatus += "Angle Low";
                bTorqueStatus = "False";
            }

        }

        public void LoadFastTableCrossThread()
        {
            if (!CheckAccess())
            {
                Dispatcher.Invoke(() => LoadFastTableCrossThread());
                return; 
            }

            modDatabase.AppendLogString("enter: LoadFastTableCrossThread()");

            // select PeakTorque, FastenerNum, Timestamp from Rundowns as z where z.StepID = 86722 and z.Timestamp = (select max(x.Timestamp) from Rundowns as x where x.StepID = 86722 and x.FastenerNum = z.FastenerNum) order by fastenernum;

            short Fast = 1;
            if (Steps.Length <= Seq.Step_Renamed)
            {
                Seq.Step_Renamed = (short)(Steps.Length - 1);
            }
            short iFDat = Steps[Seq.Step_Renamed].iFast1st;
            short nFasteners = Steps[Seq.Step_Renamed].nFastenersReqd;
            short totalFasteners = (short)(Steps[Seq.Step_Renamed].nFastenersReqd + Steps[Seq.Step_Renamed].nFastenersDone);

            ObservableCollection<FastTableModel> newTable = new ObservableCollection<FastTableModel>(); 

            for (int fastRowCount = 0; fastRowCount < nFasteners && CurrSeqCat4 != ""; fastRowCount++)
            {
                FastTableModel fastData = new FastTableModel();

                fastData.Fast = Fast.ToString();

                double fdHTq = Convert.ToDouble(Steps[Seq.Step_Renamed].HighTqLim);
                double fdTTq = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetTorque);
                double fdLTq = Convert.ToDouble(Steps[Seq.Step_Renamed].LowTqLim);
                double shTq = Convert.ToDouble(Steps[Seq.Step_Renamed].HighTqLim);
                double shTTq = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetTorque);
                double sLTq = Convert.ToDouble(Steps[Seq.Step_Renamed].LowTqLim);
                double shAnH = Convert.ToDouble(Steps[Seq.Step_Renamed].Ang_H);
                double shAnL = Convert.ToDouble(Steps[Seq.Step_Renamed].Ang_L);
                double shAnT = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetAng);

                if(Steps[Seq.Step_Renamed].graph_trace != null)
                {
                    fastData.Graph = Steps[Seq.Step_Renamed].graph_trace[fastRowCount].ToString();
                }


                if (FastData[iFDat].bFastHasRundowns)
                {
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        fastData.Params = "TH: " + FmtTorque(fdHTq) + " AH: " + shAnH + Environment.NewLine + "TT: " + FmtTorque(fdTTq) + " AT: " + shAnT + Environment.NewLine + "TL: " + FmtTorque(fdLTq) + " Al: " + shAnL;
                    }
                    else
                    {
                        fastData.Params = "HT: " + FmtTorque(fdHTq) + Environment.NewLine + "TT: " + FmtTorque(fdTTq) + Environment.NewLine + "TL: " + FmtTorque(fdLTq);
                    }
                }
                else
                {
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        fastData.Params = "TH: " + FmtTorque(shTq) + " AH: " + shAnH + Environment.NewLine + "TT: " + FmtTorque(shTTq) + " AT: " + shAnT + Environment.NewLine + "TL: " + FmtTorque(sLTq) + " AL: " + shAnL;
                    }
                    else
                    {
                        fastData.Params = "HT: " + FmtTorque(shTq) + Environment.NewLine + "TT: " + FmtTorque(shTTq) + Environment.NewLine + "TL: " + FmtTorque(sLTq);
                    }
                }

                // fastData.Done = blankimage; // Image.FromFile("blank.png");// imageToByteArray(blankimagedone1);
                // fastData.OK = blankimage; // Image.FromFile("blank.png"); //imageToByteArray(blankimage);

                if (FastData[iFDat].bFastHasRundowns)
                {
                    double peakTrq = Math.Round(Convert.ToDouble(FastData[iFDat].PeakTorque), 2);
                    fastData.PeakTorque = peakTrq.ToString();
                }
                else
                {
                    fastData.PeakTorque = "";
                }
                if (Steps[Seq.Step_Renamed].bAngleEnabled && FastData[iFDat].bFastHasRundowns)
                {
                    fastData.Angle = Strings.FormatNumber(FastData[iFDat].FinalAngle, 0, TriState.UseDefault, TriState.UseDefault, TriState.False);
                }
                else
                {
                    fastData.Angle = "";
                }

                if (FastData[iFDat].bFastHasRundowns)
                {
                    fastData.Status = FastData[iFDat].CycleStatus.ToString();
                }
                else
                {
                    fastData.Status = "";
                }


                if (FastData[iFDat].CycleGood)
                {
                    fastData.OK = checkmarksmallimage;
                }


                if (IsFastenerDone(Seq.Step_Renamed, Fast))
                {
                    fastData.Done = checkmarksmallimage;
                }
                else
                {
                    fastData.Done = blankimage;
                    fastData.OK = blankimage;
                }


                newTable.Add(fastData);

                iFDat++;

                Fast++;
            }

            _ds7TrqCartDataModel.FastTable = newTable;

            if (Seq.Fast > 0 && Seq.Fast < totalFasteners && _ds7TrqCartDataModel.FastTable.Count() > 0)
            {
                fastTable.SelectedIndex = Seq.Fast - 1;
            }

            Regex parseMasterSwitchBoardRegex = new Regex(@"^MSB-(\d{1,2})-CB(\d{1,2})", RegexOptions.IgnoreCase);
            // Select by sequence or fastener
            if (parseMasterSwitchBoardRegex.IsMatch(cmbAssemblyStations.Text))
            {
                // Select by step
                var currentStep = Steps[Seq.Step_Renamed];
                // select picture by a phase, b phase, c phase, n phase, g phase, or grounding flag
                Regex parsePhaseRegex = new Regex(@"(\w) phase.*", RegexOptions.IgnoreCase);

                var phase = "Grounding_Jumper";

                if (parsePhaseRegex.IsMatch(currentStep.Desc))
                {
                    phase = parsePhaseRegex.Match(currentStep.Desc).Groups[1].ToString() + "_Phase";
                } else if (currentStep.Desc.ToLower().Contains("neutral"))
                {
                    phase = "Neutral";
                } else if (currentStep.Desc.ToLower().Contains("grounding bar") || currentStep.Desc.ToLower().Contains("grounding flag"))
                {
                    phase = "Ground_Bar";
                }
                _ds7TrqCartDataModel.FastenerImageBase = AppDomain.CurrentDomain.BaseDirectory + $"Images\\MSB_CB_Panel_Torque_Display\\";
                _ds7TrqCartDataModel.FastenerImage = $"{_ds7TrqCartDataModel.FastenerImageBase}{phase}_MSB-{Seq.Fast}.png";
            }
            else if (_ds7TrqCartDataModel.FastTable.Count() > 0)
            {
                if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.DEFAULT_PATTERN)
                {
                    string fastener_bolt_default_image_path = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";
                    string fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";

                    string fastener_bolt_48_image_path_1_to_48ab = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48ab\\";
                    string fastener_bolt_48_image_path_48_to_1ab = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1ab\\";
                    string fastener_bolt_48_image_path_1_to_48cd = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48cd\\";
                    string fastener_bolt_48_image_path_48_to_1cd = $"{CartConfig.GenCfg.DefaultImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1cd\\";

                    int current_flange_number = Convert.ToInt32(CurrSeqCat3.Split('-')[CurrSeqCat3.Split('-').Length - 1]);

                    bool utilize_1_to_48ab = (CurrSeqCat3.Contains("TWA-") || CurrSeqCat3.Contains("TWB-")) && ((current_flange_number == 1 || current_flange_number % 2 == 0) && current_flange_number != 40);
                    bool utilize_48_to_1ab = (CurrSeqCat3.Contains("TWA-") || CurrSeqCat3.Contains("TWB-")) && ((current_flange_number == 40 || current_flange_number % 2 != 0) && current_flange_number != 1);

                    bool utilize_1_to_48cd = (CurrSeqCat3.Contains("TWC-") || CurrSeqCat3.Contains("TWD-")) && ((current_flange_number == 1 || current_flange_number % 2 == 0) && current_flange_number != 32);
                    bool utilize_48_to_1cd = (CurrSeqCat3.Contains("TWC-") || CurrSeqCat3.Contains("TWD-")) && ((current_flange_number == 32 || current_flange_number % 2 != 0) && current_flange_number != 1);

                    if (nFasteners != 48)
                    {
                        if (System.IO.Directory.Exists(fastener_bolt_selected_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_selected_image_path;
                        }
                        else if (System.IO.Directory.Exists(fastener_bolt_default_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_default_image_path;
                        }
                        else
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = null;
                        }

                        if (_ds7TrqCartDataModel.FastenerImageBase != null)
                        {
                            string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                            if (System.IO.File.Exists(fastener_file_path))
                            {
                                _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImage = null;
                            }
                        }
                    }
                    else
                    {
                        if (utilize_1_to_48ab)
                        {
                            if (System.IO.Directory.Exists(fastener_bolt_48_image_path_1_to_48ab))
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_48_image_path_1_to_48ab;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = null;
                            }

                            if (_ds7TrqCartDataModel.FastenerImageBase != null)
                            {
                                string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                                if (System.IO.File.Exists(fastener_file_path))
                                {
                                    _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                                }
                                else
                                {
                                    _ds7TrqCartDataModel.FastenerImage = null;
                                }
                            }
                        } else if (utilize_48_to_1ab)
                        {
                            if (System.IO.Directory.Exists(fastener_bolt_48_image_path_48_to_1ab))
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_48_image_path_48_to_1ab;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = null;
                            }

                            if (_ds7TrqCartDataModel.FastenerImageBase != null)
                            {
                                string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                                if (System.IO.File.Exists(fastener_file_path))
                                {
                                    _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                                }
                                else
                                {
                                    _ds7TrqCartDataModel.FastenerImage = null;
                                }
                            }
                        }
                        else if (utilize_1_to_48cd)
                        {
                            if (System.IO.Directory.Exists(fastener_bolt_48_image_path_1_to_48cd))
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_48_image_path_1_to_48cd;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = null;
                            }

                            if (_ds7TrqCartDataModel.FastenerImageBase != null)
                            {
                                string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                                if (System.IO.File.Exists(fastener_file_path))
                                {
                                    _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                                }
                                else
                                {
                                    _ds7TrqCartDataModel.FastenerImage = null;
                                }
                            }
                        }
                        else if (utilize_48_to_1cd)
                        {
                            if (System.IO.Directory.Exists(fastener_bolt_48_image_path_48_to_1cd))
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_48_image_path_48_to_1cd;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImageBase = null;
                            }

                            if (_ds7TrqCartDataModel.FastenerImageBase != null)
                            {
                                string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                                if (System.IO.File.Exists(fastener_file_path))
                                {
                                    _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                                }
                                else
                                {
                                    _ds7TrqCartDataModel.FastenerImage = null;
                                }
                            }
                        }
                    }
                }
                else
                {
                    string fastener_bolt_default_image_path = $"";
                    string fastener_bolt_selected_image_path = $"";

                    string fastener_bolt_48_image_path_1_to_48ab = $"";
                    string fastener_bolt_48_image_path_48_to_1ab = $"";
                    string fastener_bolt_48_image_path_1_to_48cd = $"";
                    string fastener_bolt_48_image_path_48_to_1cd = $"";

                    int current_flange_number = Convert.ToInt32(CurrSeqCat3.Split('-')[CurrSeqCat3.Split('-').Length - 1]);

                    bool utilize_1_to_48ab = (CurrSeqCat3.Contains("TWA-") || CurrSeqCat3.Contains("TWB-")) && ((current_flange_number == 1 || current_flange_number % 2 == 0) && current_flange_number != 40);
                    bool utilize_48_to_1ab = (CurrSeqCat3.Contains("TWA-") || CurrSeqCat3.Contains("TWB-")) && ((current_flange_number == 40 || current_flange_number % 2 != 0) && current_flange_number != 1);

                    bool utilize_1_to_48cd = (CurrSeqCat3.Contains("TWC-") || CurrSeqCat3.Contains("TWD-")) && ((current_flange_number == 1 || current_flange_number % 2 == 0) && current_flange_number != 32);
                    bool utilize_48_to_1cd = (CurrSeqCat3.Contains("TWC-") || CurrSeqCat3.Contains("TWD-")) && ((current_flange_number == 32 || current_flange_number % 2 != 0) && current_flange_number != 1);

                    if (nFasteners != 48)
                    {
                        if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.STAR_PATTERN)
                        {
                            fastener_bolt_default_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";
                            fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";
                        }
                        else if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.CIRCLE_PATTERN)
                        {
                            fastener_bolt_default_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";
                            fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display\\";
                        }

                        if (System.IO.Directory.Exists(fastener_bolt_selected_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_selected_image_path;
                        }
                        else if (System.IO.Directory.Exists(fastener_bolt_default_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_default_image_path;
                        }
                        else
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = null;
                        }

                        if (_ds7TrqCartDataModel.FastenerImageBase != null)
                        {
                            string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                            if (System.IO.File.Exists(fastener_file_path))
                            {
                                _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImage = null;
                            }
                        }
                    } else
                    {
                        if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.STAR_PATTERN)
                        {
                            if (utilize_1_to_48ab)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48ab\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48ab\\";
                            } else if (utilize_48_to_1ab)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1ab\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1ab\\";
                            } else if (utilize_1_to_48cd)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48cd\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48cd\\";
                            } else
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1cd\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.StarImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1cd\\";
                            }
                        }
                        else if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.CIRCLE_PATTERN)
                        {
                            if (utilize_1_to_48ab)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48ab\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48ab\\";
                            }
                            else if (utilize_48_to_1ab)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1ab\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1ab\\";
                            }
                            else if (utilize_1_to_48cd)
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48cd\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_1_to_48cd\\";
                            }
                            else
                            {
                                fastener_bolt_default_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1cd\\";
                                fastener_bolt_selected_image_path = $"{CartConfig.GenCfg.CircleImageDataPath}{nFasteners}Bolts_Flange_Torque_Display_48_to_1cd\\";
                            }
                        }

                        if (System.IO.Directory.Exists(fastener_bolt_selected_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_selected_image_path;
                        }
                        else if (System.IO.Directory.Exists(fastener_bolt_default_image_path))
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = fastener_bolt_default_image_path;
                        }
                        else
                        {
                            _ds7TrqCartDataModel.FastenerImageBase = null;
                        }

                        if (_ds7TrqCartDataModel.FastenerImageBase != null)
                        {
                            string fastener_file_path = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";

                            if (System.IO.File.Exists(fastener_file_path))
                            {
                                _ds7TrqCartDataModel.FastenerImage = fastener_file_path;
                            }
                            else
                            {
                                _ds7TrqCartDataModel.FastenerImage = null;
                            }
                        }
                    }
                }
            }
            else
            {
                _ds7TrqCartDataModel.FastenerImage = null;
            }

            modDatabase.AppendLogString("exit: LoadFastTableCrossThread()");
        }

        private bool IsFastenerDone(short st, short Fast)
        {
            bool functionReturnValue = false;

            short ifast = 0;

            functionReturnValue = false;

            ifast = (short)(Steps[st].iFast1st + Fast - 1);

            if (Steps[st].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                if (!FastData[ifast].bAuditWasRead)
                    return functionReturnValue;
                if (!Convert.ToBoolean(FastData[ifast].bAuditGood))
                    return functionReturnValue;
                functionReturnValue = true;
                return functionReturnValue;
            }


            if (!FastData[ifast].bFastHasRundowns)
                return functionReturnValue;

            if (!FastData[ifast].CycleGood)
                return functionReturnValue;

            if (Seq.SeqOpt.AuditOption == (short)CartConfig.AuditOptions.AUDIT_REQUIRED)
            {
                if (!FastData[ifast].bAuditWasRead)
                    return functionReturnValue;
                if (!Convert.ToBoolean(FastData[ifast].bAuditGood))
                    return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;

        }

        public string FmtTorque(double ItemVal)
        {
            string functionReturnValue = null;
            if (ItemVal < 0.9995)
            {

                functionReturnValue = string.Format("{0:.000}", ItemVal);
            }
            else if (ItemVal < 9.995)
            {

                functionReturnValue = string.Format("{0:0.00}", ItemVal);
            }
            else if (ItemVal < 99.95)
            {

                functionReturnValue = string.Format("{0:00.0}", ItemVal); ;
            }
            else if (ItemVal < 999.5)
            {

                functionReturnValue = string.Format("{0:000.}", ItemVal);
            }
            else if (ItemVal < 9999.5)
            {

                functionReturnValue = string.Format("{0:0000}", ItemVal);
            }
            else
            {

                functionReturnValue = ItemVal.ToString();
            }
            return functionReturnValue;
        }

        public delegate void StoreRunDownresultsDelegate(ref short sp);

        void SeqEx_STATE_STOPPED(short EventCode)
        {
            switch (EventCode)
            {

                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    UpdateDisplayForCurrentState();
                    break;

                case (short)EventCodes.EVCODE_START_PRESSED:
                case (short)EventCodes.EVCODE_START_FROM_PROGRAM:

                    if (EventCode == (short)EventCodes.EVCODE_START_PRESSED)
                    {
                        UpdateStatusAndInstr("", "Reselecting Build and Seq data...", "Green");
                        System.Windows.Forms.Application.DoEvents();
                    }


                    RunSeqData.ToolCalWarningInit();

                    DisableTool();

                    SetSequenceOptions();
                    UpdateRundownInfo(false);
                    SeqEx_UpdateSequenceComplete();

                    {
                        short NextFast = 1;
                        short NextStep = 0;
                        short FastAction = 0;
                        SeqEx_SelectNextFastener(CHECK_ALL_STEPS, 1, 1, ref NextStep, ref NextFast, ref FastAction);
                        Seq.Step_Renamed = NextStep;

                        SetCurrFastFromProgram(NextFast, Seq.Step_Renamed);

                        if (Steps.Count() > Seq.Step_Renamed && Steps[Seq.Step_Renamed].StepType == (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
                        {
                            SeqEx_StartProcessingForFastener(NEW_STEP, FastAction);
                        }

                    }


                    break;

                default:
                    break;

            }
        }
        void SeqEx_STATE_PAUSED_ON_INVALID_TOOL_SPEC(short EventCode)
        {
            switch (EventCode)
            {

                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    SeqEx_HandleNewStepSelection();
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;

                default:
                    break;

            }
        }
        void SeqEx_STATE_WAITING_FOR_USER_TO_START_STEP(short EventCode)
        {
            switch (EventCode)
            {
                case (short)EventCodes.EVCODE_RUN_STEP_PRESSED:
                    SeqEx_HandleStartOfNewStep();
                    break;

                case (short)EventCodes.EVCODE_TOOL_MODEL_CHANGE:
                    SeqEx_HandleStartOfNewStep();
                    break;

                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    SeqEx_HandleNewStepSelection();
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;

                default:
                    break;

            }
        }

        void SeqEx_EVCODE_NEW_FASTENER_SELECTED_FROM_GRID()
        {
            SetCurrFastFromGrid();
            bool bFastNeedsWorkRightNow = false;
            short FastAction = SeqEx_GetFastAction(ref Seq.Step_Renamed, ref Seq.Fast, ref bFastNeedsWorkRightNow);
            SeqEx_StartProcessingForFastener(NOT_NEW_STEP, FastAction);
        }
        void SeqEx_STATE_PAUSED_ON_COMPLETE_FASTENER(short EventCode)
        {
            switch (EventCode)
            {
                case (short)EventCodes.EVCODE_RERUN_PRESSED:
                    SeqEx_HandleRerun();
                    break;

                case (short)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID:
                    SeqEx_EVCODE_NEW_FASTENER_SELECTED_FROM_GRID();
                    break;

                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    SeqEx_HandleNewStepSelection();
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;

                default:
                    break;
            }
        }
        void SeqEx_STATE_PAUSED_ON_INVALID_PARAMETERS(short EventCode)
        {
            switch (EventCode)
            {
                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    SeqEx_HandleNewStepSelection();
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;

                default:
                    break;
            }
        }
        void SeqEx_STATE_WAITING_FOR_PARAMETER_DOWNLOAD(short EventCode)
        {
            switch (EventCode)
            {
                case (short)EventCodes.EVCODE_DOWNLOAD_COMPLETE:
                    if (Convert.ToInt32(CartConfig.GenCfg.HighTorqueWarnLimit) > 0)
                    {
                        string str = null;

                        if (Convert.ToInt32(Steps[Seq.Step_Renamed].TargetTorque) >= (dynamic)CartConfig.GenCfg.HighTorqueWarnLimit)
                        {
                            string val = Constants.vbCrLf;
                            str = "********* CAUTION! ********  High Torque Operation.  Make sure tool is properly supported to avoid injury." + val + val + "If Torque is over 120 Nm then use a Wrench.";

                            //DisableTool();

                            //Dispatcher.Invoke((Action)delegate ()
                            //{
                            //dlgWarning dlgWarning_Renamed = MyProject.Forms.DlgWarning;
                            //dlgWarning_Renamed.lblWarnMsg.Text = str;
                            //try
                            //{
                            //dlgWarning_Renamed.ShowDialog();

                            //WarningForm warning = new DS7TrqCartWpf.WarningForm()
                            //{
                            //    WarningText = str,
                            //    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            //    Owner = this.Parent != null ? this.Parent as Window : null
                            //};
                            //warning.ShowDialog();
                            //}
                            //catch (Exception)
                            //{
                            //}
                            //});
                            //SendCartStepParameters();
                        }

                        UpdateWarningMessage(str);
                    }

                    Seq.State = (short)States.STATE_WAITING_FOR_RUNDOWN;

                    UpdateStatusAndInstr(GetUseToolString(), GetReadyString(), "Green");

                    UpdateDisplayForCurrentState();
                    break;


                case (short)EventCodes.EVCODE_DELAY_TIME_EXPIRED:
                    Interaction.MsgBox("**** Timed out waiting for parameter download.");
                    Seq.State = (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS;
                    UpdateDisplayForCurrentState();
                    break;

                default:
                    break;

            }
        }
        void SeqEx_STATE_WAITING_FOR_RUNDOWN(short EventCode)
        {
            switch (EventCode)
            {

                case (short)EventCodes.EVCODE_NEW_CYCLECOUNT:

                    short Sp = Steps[Seq.Step_Renamed].Sp;

                    GetRundownData(Sp);


                    if (RunSeqData.SpData[Sp - 1].strDateTimeNew != null)
                    {
                        if (RunSeqData.SpData[Sp - 1].strDateTimeStored != null)
                        {
                            if (RunSeqData.SpData[Sp - 1].strDateTimeNew == RunSeqData.SpData[Sp - 1].strDateTimeStored)
                            {
                                return;
                            }
                        }
                    }


                    Steps[Seq.Step_Renamed].nFastenersDone = GetNumFastenersDone(Seq.Step_Renamed);

                    Dispatcher.Invoke(new UpdateRundownDelegate(UpdateRundownInfo), true);


                    SeqEx_UpdateSequenceComplete();

                    if (!FastData[Seq.iFastCurr].CycleGood)
                        HandleBadRundown();


                    object[] myArray = new object[1];
                    myArray[0] = Steps[Seq.Step_Renamed].Sp;
                    Dispatcher.Invoke(new StoreRunDownresultsDelegate(StoreRundownResults2Db), myArray);

                    if (Seq.SeqOpt.DelayBetRunDwns > 0)
                    {
                        UpdateStatusAndInstr("", "Delaying between rundowns", "Yellow");
                        Seq.State = (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS;
                        UpdateDisplayForCurrentState();
                        return;
                    }

                    SeqEx_GoToNextFastener(DO_NOT_FORCE_NEW_STEP);
                    break;


                case (short)EventCodes.EVCODE_TOOL_MODEL_CHANGE:
                    DisableTool();
                    SeqEx_HandleStartOfNewStep();
                    break;

                case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                    DisableTool();
                    SeqEx_HandleNewStepSelection();
                    break;

                case (short)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID:
                    DisableTool();
                    SeqEx_EVCODE_NEW_FASTENER_SELECTED_FROM_GRID(); 
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;
                case (short)EventCodes.EVCODE_RERUN_PRESSED:
                    SeqEx_HandleRerun();
                    break;

                default:
                    break;

            }
        }
        void SeqEx_STATE_DELAYING_BETWEEN_RUNDOWNS(short EventCode)
        {
            switch (EventCode)
            {
                case (short)EventCodes.EVCODE_DELAY_TIME_EXPIRED:
                    SeqEx_GoToNextFastener(DO_NOT_FORCE_NEW_STEP);
                    break;

                case (short)EventCodes.EVCODE_STOP_PRESSED:
                    SeqEx_HandleStopButton(true);
                    break;

                default:
                    break;

            }
        }
        public void SeqEx_Main(short EventCode)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_Main() {0} {1}", Seq.State.ToString(), ((EventCodes)EventCode).ToString()));

            short OldState = 0;


            OldState = Seq.State;

            //this.StepTableGrid.DefaultCellStyle.BackColor = Color.LemonChiffon;

            switch (Seq.State)
            {
                case (short)States.STATE_INITIAL:
                    break;

                case (short)States.STATE_STOPPED:
                    SeqEx_STATE_STOPPED(EventCode);
                    break;

                case (short)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC:
                    SeqEx_STATE_PAUSED_ON_INVALID_TOOL_SPEC(EventCode);
                    break;

                case (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS:
                    SeqEx_STATE_PAUSED_ON_INVALID_PARAMETERS(EventCode);
                    break;

                case (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER:
                    SeqEx_STATE_PAUSED_ON_COMPLETE_FASTENER(EventCode);
                    break;

                case (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD:
                    SeqEx_STATE_WAITING_FOR_PARAMETER_DOWNLOAD(EventCode);
                    break;

                case (short)States.STATE_WAITING_FOR_USER_TO_START_STEP:
                    SeqEx_STATE_WAITING_FOR_USER_TO_START_STEP(EventCode);
                    break;

                case (short)States.STATE_WAITING_FOR_RUNDOWN:
                    SeqEx_STATE_WAITING_FOR_RUNDOWN(EventCode);
                    break;


                case (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS:
                    SeqEx_STATE_DELAYING_BETWEEN_RUNDOWNS(EventCode);
                    break;

                default:
                    break;

            }

            StepTableAdjustDoneFlag(_ds7TrqCartDataModel.StepTable);

            modDatabase.AppendLogString(string.Format("exit: SeqEx_Main() {0} {1}", Seq.State.ToString(), ((EventCodes)EventCode).ToString()));

            modDatabase.FlushLogFile(); 
        }

        private void HandleBadRundown()
        {

            if (CartConfig.GenCfg.bBeepOnReject)
                BeepForReject();

        }

        private void BeepForReject()
        {
            Interaction.Beep();
        }

        private void GetRundownData(short Sp)
        {
            modDatabase.AppendLogString(string.Format("enter: GetRundownData() {0}", Sp));
            short i = 0;

            i = Seq.iFastCurr;

            FastData[i].bIsRerun = FastData[i].bFastHasRundowns | FastData[i].bWaitingForRerun;

            FastData[i].bFastHasRundowns = true;
            FastData[i].bWaitingForRerun = false;



            FastData[i].ToolSerialNum = RunSeqData.SpData[Sp - 1].ToolSerialNum.Value;


            FastData[i].PeakTorque = RunSeqData.SpData[Sp - 1].PeakTorque.Value;


            FastData[i].FinalAngle = RunSeqData.SpData[Sp - 1].FinalAngle.Value;


            FastData[i].HighTqLim = Steps[Seq.Step_Renamed].HighTqLim;


            FastData[i].TargetTorque = Steps[Seq.Step_Renamed].TargetTorque;


            FastData[i].LowTqLim = Steps[Seq.Step_Renamed].LowTqLim;


            FastData[i].ThresholdTk = Steps[Seq.Step_Renamed].ThresholdTk;


            FastData[i].CtlRefTq = Steps[Seq.Step_Renamed].CtlRefTq;


            FastData[i].DownShiftTk = Steps[Seq.Step_Renamed].DownShiftTk;


            FastData[i].RunDownSpd = Steps[Seq.Step_Renamed].RunDownSpd;


            FastData[i].DownShiftSpd = Steps[Seq.Step_Renamed].DownShiftSpd;


            FastData[i].TorqueFilter = Steps[Seq.Step_Renamed].TorqueFilter;


            FastData[i].TargetAng = Steps[Seq.Step_Renamed].TargetAng;


            FastData[i].Ang_H = Steps[Seq.Step_Renamed].Ang_H;


            FastData[i].Ang_L = Steps[Seq.Step_Renamed].Ang_L;


            if (Convert.ToBoolean(RunSeqData.SpData[Sp - 1].CycleGood.Value))
            {
                FastData[i].CycleGood = true;
            }
            else
            {
                FastData[i].CycleGood = false;
            }



            FastData[i].CycleStatus = RunSeqData.SpData[Sp - 1].CycleStatus.Value;

            modDatabase.AppendLogString(string.Format("exit: GetRundownData() {0}", Sp));
        }

        public delegate void SeqExStartProcecssingFastnerDelegate(bool newstep, short fastaction);
        private void SeqEx_GoToNextFastener(object bForceNewStep)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_GoToNextFastener() {0}", bForceNewStep));

            short NextStep = 0;
            short NextFast = 0;
            short FastAction = 0;

            SeqEx_SelectNextFastener(!Seq.SeqOpt.AutoStep, Seq.Step_Renamed, Seq.Fast, ref NextStep, ref NextFast, ref FastAction);

            if (Steps[NextStep].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                SetCurrFastFromProgram(NextFast, NextStep);
                modDatabase.AppendLogString(string.Format("exit: SeqEx_GoToNextFastener() {0}", bForceNewStep));
                return;
            }


            bool bNewStep = (Seq.Step_Renamed != NextStep);


            if (bNewStep)
            {
                Dispatcher.Invoke((Action)delegate () { 
                    stepTable.SelectedIndex = NextStep - 1; 
                });
            }
            else
            {
                bool bNewStepProcessing = Convert.ToBoolean(bForceNewStep) | bNewStep;

                SetCurrFastFromProgram(NextFast, NextStep);

                Seq.Step_Renamed = NextStep;

                object[] input = new object[2];
                input[0] = bNewStepProcessing;
                input[1] = FastAction;
                Dispatcher.Invoke(new SeqExStartProcecssingFastnerDelegate(SeqEx_StartProcessingForFastener), input);
            }
            modDatabase.AppendLogString(string.Format("exit: SeqEx_GoToNextFastener() {0}", bForceNewStep));
        }
        private void SetCurrFastFromGrid()
        {
            modDatabase.AppendLogString(string.Format("enter: SetCurrFastFromGrid() {0}", "!"));

            //UpdateRundownInfo(false);

            SetCurrFastFromProgram(1, Seq.Step_Renamed);

            UpdateAvailableUserFunctions();
            modDatabase.AppendLogString(string.Format("exit: SetCurrFastFromGrid() {0}", "!"));
        }

        private void SeqEx_HandleRerun()
        {
            short iFast1st = 0;
            short ifast = 0;
            short iFastLast = 0;
            short fastenerToSelect = (short)(iFast1st + Seq.Fast);

            iFast1st = (short)Steps[Seq.Step_Renamed].iFast1st;
            ifast = (short)(Steps[Seq.Step_Renamed].nFastenersReqd - 1);
            iFastLast = (short)(Convert.ToInt32(iFast1st) + ifast);

            if (Seq.sRerunFastNo < iFast1st || Seq.sRerunFastNo > iFastLast)
            {
                Seq.sRerunFastNo = Seq.iFastCurr;
            }

            /*ANB - do not modify anything for rerun 1 fastener - LoadFastTableCrossThread will handle clearing and selection*/

            if (Seq.SeqOpt.RerunOption == Convert.ToInt16(CartConfig.RerunOptions.RERUNALLFASTENER))
            {
                for (ifast = iFast1st; ifast <= iFastLast; ifast++)
                {
                    if (FastData[ifast].bFastHasRundowns | FastData[ifast].bAuditWasRead)
                    {
                        FastData[ifast].bWaitingForRerun = true;
                        FastData[ifast].bFastHasRundowns = false;
                        FastData[ifast].bAuditWasRead = false;
                    }
                }
            }
            else
            {
                //Seq.
                iFast1st = (short)(Seq.sRerunFastNo);
                iFastLast = (short)Seq.sRerunFastNo;

                FastData[iFast1st].bWaitingForRerun = true;
                FastData[iFast1st].bFastHasRundowns = false;
                FastData[iFast1st].bAuditWasRead = false;
            }

            Steps[Seq.Step_Renamed].nFastenersDone = GetNumFastenersDone(Seq.Step_Renamed);

            _ds7TrqCartDataModel.StepTable[Seq.Step_Renamed - 1].Done = Steps[Seq.Step_Renamed].nFastenersDone.ToString(); 

            SetCurrFastFromProgram(Seq.SeqOpt.RerunOption == Convert.ToInt16(CartConfig.RerunOptions.RERUNALLFASTENER) ? (short)1 : fastenerToSelect, Seq.Step_Renamed); 

            SeqEx_HandleStartOfNewStep();
        }

        private void SeqEx_HandleNewStepSelection()
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_HandleNewStepSelection() {0}", "!"));
            short NextStep = 0;
            short NextFast = 0;
            short FastAction = 0;

            //UpdateRundownInfo(false);

            SeqEx_SelectNextFastener(CHECK_CURRENT_STEP_ONLY, Seq.Step_Renamed, Seq.Fast, ref NextStep, ref NextFast, ref FastAction);
            SetCurrFastFromProgram(NextFast, Seq.Step_Renamed);

            if (Steps[Seq.Step_Renamed].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                return;
            }

            SeqEx_StartProcessingForFastener(NEW_STEP, FastAction);

            modDatabase.AppendLogString(string.Format("exit: SeqEx_HandleNewStepSelection() {0}", "!"));
        }

        private void SeqEx_StartProcessingForFastener(bool bNewStep, short FastAction)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_StartProcessingForFastener() {0} {1}", bNewStep, FastAction));


            if (myComm.bolPINPointConnected)
            {
                FastAction = (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN;
            }

            if(FastAction == (short)FastActionCodes.FAST_ACTION_DONE)
            {
                DisableTool();
            }

            switch (FastAction)
            {
                case (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN:
                case (short)FastActionCodes.FAST_ACTION_DO_RERUN:
                    if (bNewStep)
                    {
                        SeqEx_HandleStartOfNewStep();
                    }
                    else
                    {
                        UpdateStatusAndInstr(GetUseToolString(), GetReadyString(), "Green");


                        Seq.State = (short)States.STATE_WAITING_FOR_RUNDOWN;
                        UpdateDisplayForCurrentState();
                    }
                    break;

                case (short)FastActionCodes.FAST_ACTION_DONE:
                case (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT:
                    UpdateStatusAndInstr("Paused on reject", "Paused", "Green");
                    UpdateWarningMessage();
                    DS7TrqCartDataModel.GetInstance().SystemErrorDetails = "";
                    Seq.State = (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER;
                    UpdateDisplayForCurrentState();
                    DisableTool();
                    break;
            }

            modDatabase.AppendLogString(string.Format("exit: SeqEx_StartProcessingForFastener() {0} {1}", bNewStep, FastAction));
        }

        private string GetUseToolString()
        {
            string functionReturnValue = null;

            if (ToolLib.pstrMultiToolsString.Length > 0)
            {
                functionReturnValue = "Use " + ToolLib.pstrMultiToolsString;
            }
            return functionReturnValue;
        }

        private string GetReadyString()
        {
            string functionReturnValue = null;
            if(FastData.Length > Seq.iFastCurr)
            {
                if (FastData[Seq.iFastCurr].bFastHasRundowns)
                {
                    functionReturnValue = "Ready (Rerun)";
                }
                else
                {
                    functionReturnValue = "Ready";
                }
            }
            else
            {
                functionReturnValue = "Done";
            }
            return functionReturnValue;
        }

        private void SeqEx_HandleStartOfNewStep()
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_HandleStartOfNewStep() {0} {1}", "!", "!"));
            UpdateStatusAndInstr("", "Downloading parameters for step", "Yellow");

            lock (Seq) // Lock(Seq)
            {
                Seq.State = (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;

                Seq.bDownloadInProcess = true;

                if (!DownloadParameters(NOT_AUDIT, false))
                {
                    Seq.bDownloadInProcess = false;
                    UpdateStatusAndInstr("Paused: Invalid parameters for step.", "");
                    Seq.State = (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS;
                }
                else
                {
                    if (Seq.State != (short)States.STATE_WAITING_FOR_RUNDOWN)
                    {
                        Seq.State = (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;
                    }
                }
            }

            UpdateDisplayForCurrentState();
            //UpdateRundownInfo(true);

            modDatabase.AppendLogString(string.Format("exit: SeqEx_HandleStartOfNewStep() {0} {1}", "!", "!"));
        }

        public bool DownloadParameters(bool bIsAudit, bool bAuxTrig, bool repeatDownload = true)
        {
            modDatabase.AppendLogString(string.Format("enter: DownloadParameters() {0} {1}", bIsAudit, bAuxTrig));
            bool functionReturnValue = false;
            int Result = (int)VsMainErrors.VS_SUCCESS;

            //DisableTool();


            SetupParams[(int)VsCartParmIds.CARTID_SPINDLE_NAME] = "MFS II Spindle#" + Conversion.Str(Steps[Seq.Step_Renamed].Sp);

            SetupParams[(int)VsCartParmIds.CARTID_PSET_NAME] = Steps[Seq.Step_Renamed].Desc;

            string strReturnString = null;
            SetupParams[(int)VsCartParmIds.CARTID_CYCLE_MODE] = CartConfig.GenCfg.CycleStartMode;

            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_UNITS] = "lb-ft";

            SetupParams[(int)VsCartParmIds.CARTID_TARGET_TORQUE] = Steps[Seq.Step_Renamed].TargetTorque;


            SetupParams[(int)VsCartParmIds.CARTID_THRESHOLD_TORQUE] = Steps[Seq.Step_Renamed].ThresholdTk;


            SetupParams[(int)VsCartParmIds.CARTID_CTL_REF_TORQUE] = Steps[Seq.Step_Renamed].CtlRefTq;


            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_HIGH_LIM] = Steps[Seq.Step_Renamed].HighTqLim;


            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_LOW_LIM] = Steps[Seq.Step_Renamed].LowTqLim;



            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_TORQUE] = Steps[Seq.Step_Renamed].DownShiftTk;


            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_SPEED] = Steps[Seq.Step_Renamed].DownShiftSpd;


            SetupParams[(int)VsCartParmIds.CARTID_RUNDOWN_SPEED] = Steps[Seq.Step_Renamed].RunDownSpd;




            SetupParams[(int)VsCartParmIds.CARTID_DAS_ENABLE] = true;

            SetupParams[(int)VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL] = true;

            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_FILTER] = Steps[Seq.Step_Renamed].TorqueFilter;

            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ENABLE] = Steps[Seq.Step_Renamed].bAngleEnabled;



            SetupParams[(int)VsCartParmIds.CARTID_TARGET_ANGLE] = Steps[Seq.Step_Renamed].TargetAng;


            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT] = Steps[Seq.Step_Renamed].Ang_H;


            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_LOW_LIMIT] = Steps[Seq.Step_Renamed].Ang_L;

            SetupParams[(int)VsCartParmIds.CARTID_PREFASTENING_THRESHOLD] = Steps[Seq.Step_Renamed].PreFasThres;

            SetupParams[(int)VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE] = Steps[Seq.Step_Renamed].CCW;

            SetupParams[(int)VsCartParmIds.CARTID_COMMENT] = "SQL Server Downloaded these parameters";

            SetupParams[(int)VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT] = false;

            SetupParams[(int)VsCartParmIds.CARTID_DISABLE_CONTROL] = false;

            SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST] = false;

            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_ADJUSTMENT] = 0.0;

            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ADJUSTMENT] = 0.0;

            SetupParams[(int)VsCartParmIds.CARTID_DISABLE_PUSH_TO_START] = CartConfig.GenCfg.bDisablePushToStart;
            SetupParams[(int)VsCartParmIds.CARTID_HEADLIGHT_OPTION] = eInterfaceEnums.CARTID_HEADLIGHT_OPTION_DEFAULT;

            strReturnString = SendCartStepParameters();

            var valReturnString = Conversion.Val(Strings.Mid(strReturnString, 1, 1)); 

            string msg = "";
            if (valReturnString == (double)0 && Conversion.Val(strReturnString) != 999)
            {
            }
            else
            if (Conversion.Val(strReturnString) == 999)
            {
                msg = "999 Tool not capable.  The high or target torque selected for this rundown can not be perfromed with the current tool.  The tool will still torque the bolt to its max capacity (look on the tool to find max capacity).";
            }
            else
            {
                msg = "Error = " + strReturnString;
                Result = (int)VsMainErrors.VS_NO_DEVICE_AVAILABLE;
                if (Conversion.Val(strReturnString) == 1 && repeatDownload)
                {
                    return DownloadParameters(NOT_AUDIT, false, false);
                }
            }

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (msg.Length == 0)
                {
                    DS7TrqCartDataModel.GetInstance().SystemErrorDetails = "";
                }
                else
                {
                    if (Result == (int)VsMainErrors.VS_NO_DEVICE_AVAILABLE)
                    {
                        DS7TrqCartDataModel.GetInstance().SystemErrorDetails = $"**** Parameters Error = {strReturnString} ****";
                        DS7TrqCartDataModel.GetInstance().SystemErrorColor = valReturnString == 3? "Yellow": "Red";
                    }
                    else
                    {
                        DS7TrqCartDataModel.GetInstance().SystemErrorDetails = msg;
                        DS7TrqCartDataModel.GetInstance().SystemErrorColor = "Orange";
                    }
                }
            }));

            if (Result != 0 && Result != 3)
            {
                functionReturnValue = false;
            }
            else
            {
                functionReturnValue = true;
                ParamDownLoadComplete(null, null);
            }
            modDatabase.AppendLogString(string.Format("exit: DownloadParameters() {0} {1}", bIsAudit, bAuxTrig));
            return functionReturnValue;

        }

        private void ParamDownLoadComplete(System.Object eventSender, System.EventArgs eventArgs)
        {
            modDatabase.AppendLogString(string.Format("enter: ParamDownLoadComplete() {0} {1}", "!", "!"));

            Seq.bDownloadInProcess = false;
            SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);

            modDatabase.AppendLogString(string.Format("exit: ParamDownLoadComplete() {0} {1}", "!", "!"));
        }

        private void SeqEx_HandleStopButton(bool bButtonPressed)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_HandleStopButton() {0} {1}", bButtonPressed, "!"));

            UpdateStatusAndInstr("", "Stopping", "Red");


            Seq.State = (short)States.STATE_STOPPED;
            DisableTool();
            UpdateRunningIndicator();

            UpdateDisplayForCurrentState();

            BuildFileRelease();

            UpdateStatusAndInstr("", "Stopped", "Yellow");

            modDatabase.AppendLogString(string.Format("exit: SeqEx_HandleStopButton() {0} {1}", bButtonPressed, "!"));
        }


        public bool SeqExInit()
        {
            CurrBuild = "";
            CurrSeq = "";
            Seq.bBuildAndSeqIsOpen = false;


            Seq.bDisplayPictures = false;
            bShowRundowns = false;

            UpdateAvailableUserFunctions();

            return true;

        }

        private void StepTableAdjustDoneFlag(ObservableCollection<StepTableModel> stepTable)
        {
            for (int stepCount = 1; stepCount <= stepTable.Count; stepCount++)
            {
                if(Steps[stepCount].nFastenersDone > 0)
                {
                    string nmbrDone = Steps[stepCount].nFastenersDone.ToString();
                    if(!nmbrDone.Equals(stepTable[stepCount - 1].Done))
                    {
                        stepTable[stepCount - 1].Done = nmbrDone;
                   }
                }
                else 
                if(stepTable[stepCount - 1].Done != null)
                {
                    stepTable[stepCount - 1].Done = null;
                }

                string stepDoneImage = null;
                if (Steps[stepCount].nFastenersDone == Steps[stepCount].nFastenersReqd)
                {
                    stepDoneImage = checkmarksmallimage;
                }

                if (stepTable[stepCount - 1].StepDone != stepDoneImage)
                {
                    stepTable[stepCount - 1].StepDone = stepDoneImage;
                }
            }
        }

        public void SetCurrFastFromProgram(short Fast, short Step)
        {
            modDatabase.AppendLogString(string.Format("enter: SetCurrFastFromProgram() {0} {1}", Fast, Step));
            Seq.Fast = Fast;
            if (Steps.Length <= Step)
            {
                Seq.iFastCurr = (short)(Steps[Steps.Length - 1].iFast1st + Seq.Fast - 1);
            } else
            {
                Seq.iFastCurr = (short)(Steps[Step].iFast1st + Seq.Fast - 1);
            }
            Seq.sRerunFastNo = Seq.iFastCurr;

            Dispatcher.BeginInvoke((Action)delegate ()
            {
                string aPath = null;
                if (_ds7TrqCartDataModel.FastenerImageBase != null)
                {
                    aPath = $"{_ds7TrqCartDataModel.FastenerImageBase}f{Seq.Fast}.png";
                }

                if (CartConfig.SeqOpt.PatternOption == (short)CartConfig.PatternOptions.DEFAULT_PATTERN)
                {
                    Regex parseMasterSwitchBoardRegex = new Regex(@"^MSB-(\d{1,2})-CB(\d{1,2})", RegexOptions.IgnoreCase);
                    // Select by sequence or fastener
                    if (parseMasterSwitchBoardRegex.IsMatch(cmbAssemblyStations.Text))
                    {
                        // Select by step
                        var currentStep = Steps[Seq.Step_Renamed];
                        // select picture by a phase, b phase, c phase, n phase, g phase, or grounding flag
                        Regex parsePhaseRegex = new Regex(@"(\w) phase", RegexOptions.IgnoreCase);

                        var phase = "Grounding_Jumper";

                        if (parsePhaseRegex.IsMatch(currentStep.Desc))
                        {
                            phase = parsePhaseRegex.Match(currentStep.Desc).Groups[1].ToString() + "_Phase";
                        }
                        else if (currentStep.Desc.ToLower().Contains("neutral"))
                        {
                            phase = "Neutral";
                        }
                        else if (currentStep.Desc.ToLower().Contains("grounding bar") || currentStep.Desc.ToLower().Contains("grounding flag"))
                        {
                            phase = "Ground_Bar";
                        }
                        aPath = $"{_ds7TrqCartDataModel.FastenerImageBase}{phase}_MSB-{Seq.Fast}.png";
                        if (_ds7TrqCartDataModel.FastenerImage != aPath)
                        {
                            _ds7TrqCartDataModel.FastenerImage = aPath;
                        }
                    }
                    else
                    {
                        if (_ds7TrqCartDataModel.FastenerImage != aPath && _ds7TrqCartDataModel.FastenerImage != null)
                        {
                            _ds7TrqCartDataModel.FastenerImage = aPath;
                        }
                    }
                }
                else
                {
                    if (_ds7TrqCartDataModel.FastenerImage != aPath && _ds7TrqCartDataModel.FastenerImage != null)
                    {
                        _ds7TrqCartDataModel.FastenerImage = aPath;
                    }
                }
            });

            modDatabase.AppendLogString(string.Format("exit: SetCurrFastFromProgram() {0} {1}", Fast, Step));
        }

        private void SeqEx_SelectNextFastener(bool bWithinCurrStepOnly, short st, short Fast, ref short NextSt, ref short NextFast, ref short Action)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_SelectNextFastener() {0} {1}", st, Fast));
            short nS = 0;
            short nF = 0;
            bool bFastNeedsWorkRightNow = false;
            short nStepsToCheck = 0;
            short ifast = 0;

            if (bWithinCurrStepOnly || myComm.bolPINPointConnected)
            {
                nStepsToCheck = 1;
            }
            else
            {
                nStepsToCheck = Seq.StepsTot;
            }
            nS = 0;
            NextSt = st;
            NextFast = Fast;
            while (nS < nStepsToCheck)
            {

                switch (Steps[NextSt].StepType)
                {

                    case (short)CartConfig.StepTypeEnums.STEP_TYPE_DATACOLL_GAGE:
                        if (Steps[NextSt].nFastenersDone < Steps[NextSt].nFastenersReqd)
                        {
                            NextFast = 1;
                            modDatabase.AppendLogString(string.Format("exit: SeqEx_SelectNextFastener() {0} {1}", st, Fast));
                            return;
                        }
                        break;

                    default:

                        nF = 0;
                        while (nF < Steps[NextSt].nFastenersReqd)
                        {
                            Action = SeqEx_GetFastAction(ref NextSt, ref NextFast, ref bFastNeedsWorkRightNow);
                            if (bFastNeedsWorkRightNow)
                            {
                                modDatabase.AppendLogString(string.Format("exit: SeqEx_SelectNextFastener() {0} {1}", st, Fast));
                                return;
                            }
                            else
                            {
                                nF = (short)(nF + 1);
                                NextFast = (short)(NextFast + 1);
                                if (NextFast > Steps[NextSt].nFastenersReqd)
                                    NextFast = 1;
                            }
                        }
                        break;
                }

                nS = (short)(nS + 1);
                if (nS < nStepsToCheck)
                {
                    NextSt = (short)(NextSt + 1);
                    if (NextSt > Seq.StepsTot)
                        NextSt = 1;
                    NextFast = 1;
                }
            }


            if (Seq.SeqOpt.AuditOption != (short)CartConfig.AuditOptions.AUDIT_NONE)
            {
                nS = 0;
                NextSt = st;
                NextFast = Fast;
                while (nS < nStepsToCheck)
                {
                    nF = 0;
                    while (nF < Steps[NextSt].nFastenersReqd)
                    {
                        ifast = (short)(Steps[NextSt].iFast1st + NextFast - 1);

                        if (!FastData[ifast].bAuditWasRead)
                        {
                            Action = (short)FastActionCodes.FAST_ACTION_DO_AUDIT;
                            modDatabase.AppendLogString(string.Format("exit: SeqEx_SelectNextFastener() {0} {1}", st, Fast));
                            return;
                        }
                        else
                        {
                            nF = (short)(nF + 1);
                            NextFast = (short)(NextFast + 1);
                            if (NextFast > Steps[NextSt].nFastenersReqd)
                                NextFast = 1;
                        }
                    }


                    nS = (short)(nS + 1);
                    NextSt = (short)(NextSt + 1);
                    if (NextSt > Seq.StepsTot)
                        NextSt = 1;
                    NextFast = 1;
                }
            }

            modDatabase.AppendLogString(string.Format("exit: SeqEx_SelectNextFastener() {0} {1}", st, Fast));
        }

        private short SeqEx_GetFastAction(ref short st, ref short Fast, ref bool bFastNeedsWorkRightNow)
        {
            modDatabase.AppendLogString(string.Format("enter: SeqEx_GetNextFastAction() {0} {1}", st, Fast));
            short functionReturnValue = 0;

            short ifast = 0;

            ifast = (short)(Steps[st].iFast1st + Fast - 1);

            bFastNeedsWorkRightNow = false;

            if (FastData[ifast].bFastHasRundowns)
            {
                if (FastData[ifast].CycleGood)
                {
                    functionReturnValue = (short)FastActionCodes.FAST_ACTION_DONE;
                    bFastNeedsWorkRightNow = false;
                }
                else
                {
                    if (Seq.SeqOpt.bAllowReruns)
                    {
                        if (Seq.SeqOpt.bAutoRerun)
                        {
                            functionReturnValue = (short)FastActionCodes.FAST_ACTION_DO_RERUN;
                            bFastNeedsWorkRightNow = true;
                        }
                        else
                        {
                            functionReturnValue = (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT;
                            bFastNeedsWorkRightNow = false;
                        }
                    }
                    else
                    {
                        functionReturnValue = (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT;
                        bFastNeedsWorkRightNow = false;
                    }
                }
            }
            else
            {
                functionReturnValue = (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN;
                bFastNeedsWorkRightNow = true;
            }
            modDatabase.AppendLogString(string.Format("exit: SeqEx_GetNextFastAction() {0} {1}", st, Fast));
            return functionReturnValue;

        }

        private bool SeqEx_UpdateSequenceComplete()
        {
            short NumStepsDone = 0;
            short st = 0;

            NumStepsDone = 0;
            for (st = 1; st <= Seq.StepsTot; st++)
            {
                Steps[st].nFastenersDone = GetNumFastenersDone(st);
                if (Steps[st].nFastenersDone >= Steps[st].nFastenersReqd)
                {
                    NumStepsDone = (short)(NumStepsDone + 1);
                }
            }

            return (NumStepsDone >= Seq.StepsTot);

        }

        private short GetNumFastenersDone(short Step_Renamed)
        {
            short nFastDone = 0;
            for (short f = 1; f <= Steps[Step_Renamed].nFastenersReqd; f++)
            {
                if (IsFastenerDone(Step_Renamed, f))
                    nFastDone = (short)(nFastDone + 1);
            }

            return nFastDone;

        }

        public void ClearRundownInfo()
        {
            _ds7TrqCartDataModel.Step = "";
            _ds7TrqCartDataModel.Fast = "";

            _ds7TrqCartDataModel.TorqueValue = "";
            _ds7TrqCartDataModel.AngleValue = "";
            _ds7TrqCartDataModel.LB_FT = "";
            _ds7TrqCartDataModel.TorqueValueColor = "";
            _ds7TrqCartDataModel.AngleValueColor = "";
        }

        private void UpdateRundownInfo(bool bDisplay)
        {
            modDatabase.AppendLogString(string.Format("enter: UpdateRundownInfo() {0} {1}", bDisplay, "!"));
            if (bDisplay)
            {
                short i = (short)(Seq.iFastCurr);
                if(FastData[i].PeakTorque != null)
                {
                    double fData;
                    Double.TryParse(FastData[i].PeakTorque.ToString(), out fData);

                    _ds7TrqCartDataModel.LB_FT = "lb-ft";
                    _ds7TrqCartDataModel.TorqueValue = FmtTorque(Math.Round(Convert.ToDouble(FastData[i].PeakTorque), 2));
                    _ds7TrqCartDataModel.TorqueValueColor = FastData[i].CycleGood ? "Green" : "Red";
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        _ds7TrqCartDataModel.AngleValue = Strings.FormatNumber(FastData[i].FinalAngle, 0, TriState.UseDefault, TriState.UseDefault, TriState.False);
                        _ds7TrqCartDataModel.AngleValueColor = FastData[i].CycleGood ? "Green" : "Red";
                    }
                    else 
                    if(_ds7TrqCartDataModel.AngleValue != null)
                    {
                        _ds7TrqCartDataModel.AngleValue = null;
                        _ds7TrqCartDataModel.AngleValueColor = "";
                    }
                }
                else
                {
                    ClearRundownInfo();
                }

                _ds7TrqCartDataModel.Fast = "Fast " + Conversion.Str(Seq.Fast);
                _ds7TrqCartDataModel.Step = "Step " + Conversion.Str(Seq.Step_Renamed);
            }
            else
            {
                ClearRundownInfo(); 
            }

            modDatabase.AppendLogString(string.Format("exit: UpdateRundownInfo() {0} {1}", bDisplay, "!"));
        }

        public void SetSequenceOptions()
        {


            Seq.SeqOpt = CartConfig.SeqOpt;

            if (Seq.SeqOpt.CollectGraphs == "Never")
            {
                Seq.bCollectGraphs = false;
            }
            else
            {
                Seq.bCollectGraphs = true;
                if (Seq.SeqOpt.CollectGraphs == "RejectsOnly")
                {
                    Seq.bRejectGraphsOnly = true;
                }
                else
                {
                    Seq.bRejectGraphsOnly = false;
                }
            }

        }

        public void UpdateDisplayForCurrentState()
        {
            if (!CheckAccess())
            {
                Dispatcher.Invoke(() => UpdateDisplayForCurrentState());
                return; 
            }

            modDatabase.AppendLogString(string.Format("enter: UpdateDisplayForCurrentState() {0} {1}", "!", "!"));

            UpdateAvailableUserFunctions();
            UpdateRunningIndicator();

            if (Seq.bBuildAndSeqIsOpen)
            {
                LoadFastTableCrossThread();
            }
            if (Seq.Fast > 0 && fastTable.SelectedIndex != (Seq.Fast - 1))
            {
                fastTable.SelectedIndex = Seq.Fast - 1;
            }
            modDatabase.AppendLogString(string.Format("exit: UpdateDisplayForCurrentState() {0} {1}", "!", "!"));
        }

        public delegate void UpdateStatusAndStrDelegate(string instruction, string status, string statusBackground);

        public void UpdateStatusAndInstr(string Instructions, string Status, string StatusBackground = null)
        {
            if (!CheckAccess())
            {
                object[] myArray = new object[3];
                myArray[0] = Status;
                myArray[1] = Instructions;
                myArray[2] = StatusBackground;
                Dispatcher.Invoke(() => UpdateStatus(Status, Instructions, StatusBackground));
            }
            else
            {
                UpdateStatus(Status, Instructions, StatusBackground);
            }

        }

        private void UpdateWarningMessage(string str = null)
        {
            Dispatcher.Invoke((Action)delegate ()
            {
                try
                {
                    if (str != null)
                    {
                        _ds7TrqCartDataModel.WarningMessage = str;
                        txtCaution.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        txtCaution.Visibility = Visibility.Hidden;
                    }
                }
                catch (Exception)
                {
                }
            });
        }

        public void UpdateStatus(string status, string instr, string statusBackground)
        {
            modDatabase.AppendLogString(string.Format("enter: UpdateStatus() {0} {1} {2}", status, instr, statusBackground));
            if (status.Length > 0)
            {
                _ds7TrqCartDataModel.Status = status;
            }
            _ds7TrqCartDataModel.InstructionMessage = instr;
            if(statusBackground != null)
            {
                _ds7TrqCartDataModel.StatusBackground = statusBackground;
            }
            modDatabase.AppendLogString(string.Format("exit: UpdateStatus() {0} {1} {2}", status, instr, statusBackground));
        }


        private void UpdateRunningIndicator()
        {

            if (Seq.State != (short)States.STATE_INITIAL & Seq.State != (short)States.STATE_STOPPED)
            {

            }
            else
            {

            }

        }

        private delegate void xUpdateAvailableUserFunctions();
        private void UpdateAvailableUserFunctions()
        {
            if (!CheckAccess())
            {
                Dispatcher.Invoke(() => UpdateAvailableUserFunctions());
            }
            else
            {
                modDatabase.AppendLogString(string.Format("enter: UpdateAvailableUserFunctions() {0} {1}", Seq.State.ToString(), "!"));

                switch (Seq.State)
                {
                    case (short)States.STATE_INITIAL:
                        _ds7TrqCartDataModel.RunButtonText = "Start";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-play2.png";

                        btnStart.IsEnabled = false;

                        Seq.bUserCanChangeStepOrFast = false;
                        break;

                    case (short)States.STATE_STOPPED:
                        _ds7TrqCartDataModel.RunButtonText = "Start";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-play2.png";

                        btnStart.IsEnabled = true;

                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_WAITING_FOR_USER_TO_START_STEP:
                    case (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER:



                        _ds7TrqCartDataModel.RunButtonText = "Stop";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-stop.png";

                        btnStart.IsEnabled = true;

                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC:
                    case (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS:

                        _ds7TrqCartDataModel.RunButtonText = "Stop";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-stop.png";

                        btnStart.IsEnabled = true;

                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD:
                    case (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS:

                        _ds7TrqCartDataModel.RunButtonText = "Stop";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-stop.png";

                        if (Seq.State == (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS)
                        {
                            btnStart.IsEnabled = true;
                        }
                        else
                        {
                            btnStart.IsEnabled = false;
                        }

                        Seq.bUserCanChangeStepOrFast = false;
                        break;



                    case (short)States.STATE_WAITING_FOR_RUNDOWN:



                        _ds7TrqCartDataModel.RunButtonText = "Stop";
                        _ds7TrqCartDataModel.RunButtonImagePath = "Images/bt-stop.png";

                        btnStart.IsEnabled = true;

                        Seq.bUserCanChangeStepOrFast = true;
                        break;





                    default:
                        break;

                }

                modDatabase.AppendLogString(string.Format("exit: UpdateAvailableUserFunctions() {0} {1}", Seq.State.ToString(), "!"));

            }
        }

        private void UpdateCurrentBuildAndSeq()
        {
            if (!string.IsNullOrEmpty(CurrBuild))
            {
                _ds7TrqCartDataModel.SelectedBuildName = CurrBuild;
            }
        }

        private void ClearStepAndFastTableData(List<string> program_list, List<string> assembly_list)
        {
            _ds7TrqCartDataModel.StepTable.Clear();
            _ds7TrqCartDataModel.FastTable.Clear();
            if (program_list.Count() == 0)
            {
                CurrSeqCat1 = "";
            }
            if (assembly_list.Count() == 0)
            {
                CurrSeqCat4 = "";
            }
        }

        private void AdjustForGMStrategy(short st)
        {
            double HiLoRange;

            switch (CurrStrategy)
            {
                case (short)CartConfig.StategyEnums.STRATEGY_NOMINAL:
                    break;
                case (short)CartConfig.StategyEnums.STRATEGY_LOW:



                    HiLoRange = Convert.ToDouble(CartConfig.GenCfg.GMStrategyPct) * Convert.ToDouble(Steps[st].LowTqLim);



                    Steps[st].HighTqLim = Convert.ToDouble(Steps[st].LowTqLim) + Convert.ToDouble(HiLoRange);



                    Steps[st].TargetTorque = Convert.ToDouble(Steps[st].LowTqLim) + Convert.ToDouble(HiLoRange / 2.0);
                    break;
                case (short)CartConfig.StategyEnums.STRATEGY_HIGH:



                    HiLoRange = Convert.ToDouble(CartConfig.GenCfg.GMStrategyPct) * Convert.ToDouble(Steps[st].HighTqLim);



                    Steps[st].LowTqLim = Convert.ToDouble(Steps[st].HighTqLim) - Convert.ToDouble(HiLoRange);



                    Steps[st].TargetTorque = Convert.ToDouble(Steps[st].HighTqLim) - (HiLoRange / 2.0);
                    break;
                default:
                    break;
            }

        }
        public void LoadConnectivityStatusView()
        {
            modDatabase.AppendLogString(string.Format("enter: LoadConnectivityStatusView() {0} {1}", "!", "!"));
            try
            {
                System.Data.DataTable dataTable = new System.Data.DataTable();

                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("IPAddress", typeof(string));

                List<string> addresses = (from k in CartConfig.listAddresses select k.IPAddress).Distinct().ToList();

                dataGridView2_AddControllerAddresses(addresses, ref dataTable);

                _ds7TrqCartDataModel.IPAddressList.Clear();
                foreach (DataRow x in dataTable.Rows)
                {
                    _ds7TrqCartDataModel.IPAddressList.Add(new DS7TrqCartWpf.IPAddresses
                    {
                        ImageSrc = x["Status"].ToString(),
                        IpAddress = x["IPAddress"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            modDatabase.AppendLogString(string.Format("exit: LoadConnectivityStatusView() {0} {1}", "!", "!"));
        }
        const string checkmarksmallimage = @"\Images\checkmarksmall.png";
        const string blankimage = @"\Images\blank.png";

        protected void dataGridView2_AddControllerAddresses(List<string> addresses, ref System.Data.DataTable dataTable)
        {
            string assemblyPath = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            List<string> notConnected = new List<string>();
            foreach (var addr in addresses)
            {
                List<string> toolNames = (from t in ToolLib.ToolInfo where t.strIPAddress == addr select t.strToolName + "=" + t.sngMaxTorque + "lb-ft").ToList<string>();
                if (toolNames.Count > 0)
                {
                    foreach (var toolName in toolNames)
                    {
                        DataRow dataRow = dataTable.NewRow();
                        dataRow["Status"] = assemblyPath + checkmarksmallimage;
                        dataRow["IPAddress"] = toolName + ":" + addr;

                        dataTable.Rows.Add(dataRow);
                    }
                }
                else
                {
                    notConnected.Add(addr);
                }
            }
            foreach (var addr in notConnected)
            {
                DataRow dataRow = dataTable.NewRow();
                dataRow["Status"] = assemblyPath + blankimage;
                dataRow["IPAddress"] = addr;

                dataTable.Rows.Add(dataRow);
            }
        }

        private void StoreRundownResult2FastData(float sngTorque, float sngAngle, string strDateTime, int resBits, string pstrToolModel_Spindle)
        {
            modDatabase.AppendLogString(string.Format("enter: StoreRundownResult2FastData() {0} {1}", strDateTime, pstrToolModel_Spindle));
            string ControllerDate = null;
            string ControllerTime = null;
            string strTorqueStatus = null;

            string bTorqueStatus = "False";

            short Sp = Steps[Seq.Step_Renamed].Sp;


            if (Sp == 0)
                Steps[Seq.Step_Renamed].Sp = Sp = 1;

            RunSeqData.SpData[Sp - 1].strDateTimeNew = strDateTime;

            RunSeqData.SpData[Sp - 1].PeakTorque.Value = sngTorque;

            RunSeqData.SpData[Sp - 1].FinalAngle.Value = sngAngle;

            RunSeqData.SpData[Sp - 1].ToolSerialNum.Value = pstrToolSerial;



            GetCycleStatusFromResultValues(Seq.Step_Renamed, RunSeqData.SpData[Sp - 1].PeakTorque.Value, RunSeqData.SpData[Sp - 1].FinalAngle.Value, ref strTorqueStatus, ref bTorqueStatus);

            if(resBits != 0)
            {
                if(bTorqueStatus != "False")
                {
                    strTorqueStatus = $"Err:{resBits}"; 
                }
                bTorqueStatus = "False";
            }



            RunSeqData.SpData[Sp - 1].TimeStamp.Value = ControllerDate + " " + ControllerTime;

            RunSeqData.SpData[Sp - 1].CycleGood.Value = bTorqueStatus;

            RunSeqData.SpData[Sp - 1].CycleStatus.Value = strTorqueStatus;

            RunSeqData.SpData[Sp - 1].ToolModel.Value = pstrToolModel_Spindle;

            short i = Seq.iFastCurr;
            FastData[i].bIsRerun = FastData[i].bFastHasRundowns | FastData[i].bWaitingForRerun;


            FastData[i].bFastHasRundowns = true;
            FastData[i].bWaitingForRerun = false;



            FastData[i].ToolSerialNum = RunSeqData.SpData[Sp - 1].ToolSerialNum.Value;


            FastData[i].PeakTorque = RunSeqData.SpData[Sp - 1].PeakTorque.Value;


            FastData[i].FinalAngle = RunSeqData.SpData[Sp - 1].FinalAngle.Value;

            FastData[i].HighTqLim = Steps[Seq.Step_Renamed].HighTqLim;


            FastData[i].TargetTorque = Steps[Seq.Step_Renamed].TargetTorque;


            FastData[i].LowTqLim = Steps[Seq.Step_Renamed].LowTqLim;


            FastData[i].ThresholdTk = Steps[Seq.Step_Renamed].ThresholdTk;


            FastData[i].CtlRefTq = Steps[Seq.Step_Renamed].CtlRefTq;


            FastData[i].DownShiftTk = Steps[Seq.Step_Renamed].DownShiftTk;


            FastData[i].RunDownSpd = Steps[Seq.Step_Renamed].RunDownSpd;


            FastData[i].DownShiftSpd = Steps[Seq.Step_Renamed].DownShiftSpd;


            FastData[i].TorqueFilter = Steps[Seq.Step_Renamed].TorqueFilter;


            FastData[i].TargetAng = Steps[Seq.Step_Renamed].TargetAng;


            FastData[i].Ang_H = Steps[Seq.Step_Renamed].Ang_H;


            FastData[i].Ang_L = Steps[Seq.Step_Renamed].Ang_L;


            if (Convert.ToBoolean(RunSeqData.SpData[Sp - 1].CycleGood.Value) != false)
            {
                FastData[i].CycleGood = true;
            }
            else
            {
                FastData[i].CycleGood = false;
            }



            FastData[i].CycleStatus = RunSeqData.SpData[Sp - 1].CycleStatus.Value;

            modDatabase.AppendLogString(string.Format("exit: StoreRundownResult2FastData() {0} {1}", strDateTime, pstrToolModel_Spindle));
        }

        public void ReopenCurrBuildAndSeq(short step_number = -1)
        {
            modDatabase.AppendLogString(string.Format("enter: ReopenCurrBuildAndSeq() {0} {1}", "!", "!"));

            LinqOpenCurrBuildAndSeq(step_number);
            UpdateAvailableUserFunctions();

            modDatabase.AppendLogString(string.Format("exit: ReopenCurrBuildAndSeq() {0} {1}", "!", "!"));
        }

        public void SetupGeneralParams()
        {
            Seq.OpMode = (short)0;
        }

        private void cmbProgram_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            modDatabase.CreateNewLogFile("Selection");
            modDatabase.AppendLogString(string.Format("enter: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
            var obj = Task.Run(() =>
            {
                Dispatcher.Invoke((Action)delegate () {
                    OnSequencesSelectedIndexChanged();
                });
            });
            modDatabase.AppendLogString(string.Format("exit: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
        }

        private bool cmbAssemblyStations_RebuildInProgress = false; 

        private void cmbAssemblyStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(cmbAssemblyStations_RebuildInProgress)
            {
                return; 
            }
            modDatabase.AppendLogString(string.Format("enter: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
            var obj = Task.Run(() =>
            {
                Dispatcher.Invoke((Action)delegate() { 
                    OnStationsSelectedIndexChanged(); 
                });
            });
            modDatabase.AppendLogString(string.Format("exit: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
        }

        private void stepTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!Seq.bUserCanChangeStepOrFast || stepTable.SelectedIndex < 0)
                return;
            if(RunSeqComm.sendAppData_threadsStarted > 0)
            {
                int s = Steps[Seq.Step_Renamed].Step_; 

                for (int x = 0; x < _ds7TrqCartDataModel.StepTable.Count(); ++x)
                {
                    if (int.Parse(_ds7TrqCartDataModel.StepTable[x].Step) == s)
                    {
                        if(stepTable.SelectedIndex != x)
                        {
                            stepTable.SelectedIndex = x;
                        }
                        return;
                    }
                }
            }

            modDatabase.AppendLogString(string.Format("enter: stepTable_SelectionChanged() {0} {1}", "!", "!"));

            int step = int.Parse(_ds7TrqCartDataModel.StepTable[stepTable.SelectedIndex].Step);

            for(short x = 1; x <= Seq.StepsTot; ++x)
            {
                if(Steps[x].Step_ == step)
                {
                    if (x != Seq.Step_Renamed)
                    {
                        Seq.Step_Renamed = x;
                        SetCurrFastFromProgram(1, Seq.Step_Renamed);

                        //var obj = Task.Run(() =>
                        //{
                        //});
                        //if (obj.IsFaulted)
                        //{
                        //}
                        //new Thread((delegate ()
                        //{
                        //})).Start();

                        bool oldOPToolEnabled = modCommunicationStatus.pboolOPToolEnabled;
                        modCommunicationStatus.pboolOPToolEnabled = true;
                        SeqEx_Main((short)EventCodes.EVCODE_NEW_STEP_SELECTED);
                        modCommunicationStatus.pboolOPToolEnabled = oldOPToolEnabled;

                        if (Seq.State == (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD)
                        {
                            Seq.bDownloadInProcess = false;
                            SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);
                        }
                    }
                    else
                    {
                        LoadFastTableCrossThread();
                    }
                    break; 
                }
            }

            modDatabase.AppendLogString(string.Format("exit: stepTable_SelectionChanged() {0} {1}", "!", "!"));
        }


        private Object Start_Programmatically_inProgress_lock = new object();
        public bool Start_Programmatically_inProgress = false;


        private void Start_Programmatically()
        {
            bool proceed = false; 
            lock(Start_Programmatically_inProgress_lock)
            {
                if(Start_Programmatically_inProgress == false)
                {
                    Start_Programmatically_inProgress = true;
                    proceed = true; 
                }
            }
            modDatabase.AppendLogString(string.Format("enter: Start_Programmatically() {0} {1}", "!", "!"));
            if(proceed)
            {
                CartConfig.pbolDisplayData2Grid = true;

                bool oldOPToolEnabled = modCommunicationStatus.pboolOPToolEnabled;
                modCommunicationStatus.pboolOPToolEnabled = true;

                if(Seq.State == (short)States.STATE_STOPPED)
                {
                    SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM/*EVCODE_START_PRESSED*/);
                }
                else {
                    SeqEx_HandleStartOfNewStep();
                }
                modCommunicationStatus.pboolOPToolEnabled = oldOPToolEnabled;

                Seq.bDownloadInProcess = false;

                SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);
                //UpdateRundownInfo(true); 
                Start_Programmatically_inProgress = false;

                stepTable.Focus(); 
            }
            modDatabase.AppendLogString(string.Format("exit: Start_Programmatically() {0} {1}", "!", "!"));
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: btnStart_Click() {0} {1}", "!", "!"));
            if (_ds7TrqCartDataModel.RunButtonText == "Start")
            {
                Start_Programmatically(); 
            }
            else
            {
                SeqEx_Main((short)EventCodes.EVCODE_STOP_PRESSED);
                DisableTool();

            }
            modDatabase.AppendLogString(string.Format("exit: btnStart_Click() {0} {1}", "!", "!"));
        }

        private void btnRerun_Click(object sender, RoutedEventArgs e)
        {
            modDatabase.CreateNewLogFile("Rerun");

            for (int x = 1; x < ToolLib.ToolInfo.Length; ++x)
            {
                ToolLib.ToolInfo[x].intCurrentStepNumber = -1;
            }
            bool oldOPToolEnabled = modCommunicationStatus.pboolOPToolEnabled;
            modCommunicationStatus.pboolOPToolEnabled = true;
            SeqEx_Main((short)EventCodes.EVCODE_RERUN_PRESSED);
            modCommunicationStatus.pboolOPToolEnabled = oldOPToolEnabled;
        }

        public void stepTable_LostFocus(object sender, RoutedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: stepTable_LostFocus() {0} {1}", "!", "!"));
            modDatabase.AppendLogString(string.Format("exit: stepTable_LostFocus() {0} {1}", "!", "!"));
        }

        public void fastTable_LostFocus(object sender, RoutedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: fastTable_LostFocus() {0} {1}", "!", "!"));
            modDatabase.AppendLogString(string.Format("exit: fastTable_LostFocus() {0} {1}", "!", "!"));
        }

        private void Description_LostFocus(object sender, RoutedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: descriptionHeader_LostFocus() {0} {1}", "!", "!"));
            modDatabase.AppendLogString(string.Format("exit: descriptionHeader_LostFocus() {0} {1}", "!", "!"));
        }

        private void UpdateControls_evNewRundown(float sngTorque, float sngAngle, string strTimeStamp)
        {
            if (CartConfig.pbolDisplayData2Grid == false)
            {
                string text = "Torque = " + string.Format("{0:0.00}", sngTorque) + "   Angle = " + string.Format("{0:0.00}", sngAngle) + "   Time Stamp = " + strTimeStamp;

                App.RunSeqModel.RunNOProtData = text;
                App.RunSeqModel.RunDownDataNOProt = text;

            }
        }
        public void InvokeToolRuntimeControls()
        {
            if (!Dispatcher.CheckAccess())
            {
                App.RunSeqCtrl.Dispatcher.BeginInvoke(new UpdateToolRuntimeInfoDelegate(UpdateToolRuntimeInfoControls));
            }
            else
            {
                UpdateToolRuntimeInfoControls();
            }
        }

        private void UpdateToolRuntimeInfoControls()
        {
        }

        static private int cmbBuildNames_counter = 0;
        private void cmbBuildNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: cmbBuildNames_SelectionChanged() {0} {1}", "!", "!"));
            if (_ds7TrqCartDataModel.BuildNames.Count > 0 && _ds7TrqCartDataModel.SelectedBuildName != null)
            {
                var obj = Task.Run(async () =>
                    {
                        int j = 0;
                        while (j++ < 15)
                        {
                            await Task.Delay(100);
                            if(cmbBuildNames_counter > 1)
                            {
                                j = 0;
                                cmbBuildNames_counter = 1; 
                            }
                        }
                        await Dispatcher.BeginInvoke((Action)delegate ()
                        {
                            cboBuildNamesSelectedIndexChanged();
                        });
                    });
            }
            modDatabase.AppendLogString(string.Format("exit: cmbBuildNames_SelectionChanged() {0} {1}", "!", "!"));
        }

        public void DisplayException(Exception ex)
        {
            string err = ex.Message;
            if (ex.StackTrace != null)
            {
                err += "\r\n" + ex.StackTrace.ToString();
            }
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                if (inner.Message != null)
                {
                    err += "\r\n" + inner.Message;
                }
                inner = inner.InnerException;
            }
            Util.DisplayErrorMessage(ref err);
        }

        private void FastTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            short fastener = (short)(((DataGrid)sender).SelectedIndex + 1); 
            if(fastener > 0 && fastener != Seq.Fast)
            {
                SetCurrFastFromProgram(fastener, Seq.Step_Renamed);
            }
        }

        public static bool IsWindowOpen<T>(string name = "") where T : Window
        {
            return string.IsNullOrEmpty(name)
               ? System.Windows.Application.Current.Windows.OfType<T>().Any()
               : System.Windows.Application.Current.Windows.OfType<T>().Any(w => w.Name.Equals(name));
        }
    }

    public static class KeyEventUtility
    {
        // ReSharper disable InconsistentNaming
        public enum MapType : uint
        {
            MAPVK_VK_TO_VSC = 0x0,
            MAPVK_VSC_TO_VK = 0x1,
            MAPVK_VK_TO_CHAR = 0x2,
            MAPVK_VSC_TO_VK_EX = 0x3,
        }
        // ReSharper restore InconsistentNaming

        [DllImport("user32.dll")]
        public static extern int ToUnicode(
            uint wVirtKey,
            uint wScanCode,
            byte[] lpKeyState,
            [Out, MarshalAs( UnmanagedType.LPWStr, SizeParamIndex = 4 )]
        StringBuilder pwszBuff,
            int cchBuff,
            uint wFlags);

        [DllImport("user32.dll")]
        public static extern bool GetKeyboardState(byte[] lpKeyState);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, MapType uMapType);

        public static char GetCharFromKey(Key key)
        {
            char ch = '\r';

            int virtualKey = KeyInterop.VirtualKeyFromKey(key);
            var keyboardState = new byte[256];
            GetKeyboardState(keyboardState);

            uint scanCode = MapVirtualKey((uint)virtualKey, MapType.MAPVK_VK_TO_VSC);
            var stringBuilder = new StringBuilder(2);

            int result = ToUnicode((uint)virtualKey, scanCode, keyboardState, stringBuilder, stringBuilder.Capacity, 0);
            switch (result)
            {
                case -1:
                    break;
                case 0:
                    break;
                case 1:
                    {
                        ch = stringBuilder[0];
                        break;
                    }
                default:
                    {
                        ch = stringBuilder[0];
                        break;
                    }
            }
            return ch;
        }
    }
}
