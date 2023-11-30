using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace DS7TrqCartWpf
{
    public class DS7TrqCartDataModel : INotifyPropertyChanged
    {
        StatusSymbolsModel statusSymbols;
        SequenceOptions seqOptions;

        ObservableCollection<DSTRTools> dstrTools;
        ObservableCollection<DSTRControllers> dstrControllers;
        ObservableCollection<OPControllers> opControllers;

        ObservableCollection<StepTableModel> stepTable;
        ObservableCollection<FastTableModel> fastTable;
        ObservableCollection<string> buildNames;
        ObservableCollection<string> programNames;
        ObservableCollection<string> assemblyStations;
        ObservableCollection<string> equipmentTypes;
        ObservableCollection<string> equipments;

        ObservableCollection<IPAddresses> ipAddressList;

        string fastenerImage;
        string fastenerImageBase;

        public string FastenerImage
        {
            get
            {
                return fastenerImage;
            }
            set
            {
                fastenerImage = value;
                OnPropertyChanged("FastenerImage");
            }
        }
        public string FastenerImageBase
        {
            get
            {
                return fastenerImageBase;
            }
            set
            {
                fastenerImageBase = value;
                OnPropertyChanged("FastenerImageBase");
            }
        }
        public StatusSymbolsModel StatusSymbols
        {
            get
            {
                return statusSymbols;
            }
            set
            {
                statusSymbols = value;
                OnPropertyChanged("StatusSymbols");
            }
        }
        public SequenceOptions SeqOptions
        {
            get
            {
                return seqOptions;
            }
            set
            {
                seqOptions = value;
                OnPropertyChanged("SeqOptions");
            }
        }
        public ObservableCollection<StepTableModel> StepTable
        {
            get
            {
                return stepTable;
            }
            set
            {
                stepTable = value;
                OnPropertyChanged("StepTable");
            }
        }
        public ObservableCollection<FastTableModel> FastTable
        {
            get
            {
                return fastTable;
            }
            set
            {
                fastTable = value;
                OnPropertyChanged("FastTable");
            }
        }

        public ObservableCollection<string> BuildNames
        {
            get
            {
                return buildNames;
            }
            set
            {
                buildNames = value;
                OnPropertyChanged("BuildNames");
            }
        }
        public ObservableCollection<string> ProgramNames
        {
            get
            {
                return programNames;
            }
            set
            {
                programNames = value;
                OnPropertyChanged("ProgramNames");
            }
        }
        public ObservableCollection<string> AssemblyStations
        {
            get
            {
                return assemblyStations;
            }
            set
            {
                assemblyStations = value;
                OnPropertyChanged("AssemblyStations");
            }
        }

        public ObservableCollection<string> EquipmentTypes
        {
            get
            {
                return equipmentTypes;
            }
            set
            {
                equipmentTypes = new ObservableCollection<string>(value.Distinct());
                OnPropertyChanged("EquipmentTypes");
            }
        }

        public ObservableCollection<string> Equipments
        {
            get
            {
                return equipments;
            }
            set
            {
                equipments = value;
                OnPropertyChanged("Equipments");
            }
        }

        public ObservableCollection<IPAddresses> IPAddressList
        {
            get
            {
                return ipAddressList;
            }
            set
            {
                ipAddressList = value;
                OnPropertyChanged("IPAddressList");
            }
        }

        //public class DSTRControllersCollection : ObservableCollection<DSTRControllers>
        //{
        //    public event PropertyChangedEventHandler ItemPropertyChanged;

        //    protected override void InsertItem(int index, DSTRControllers item)
        //    {
        //        base.InsertItem(index, item);
        //        item.PropertyChanged -= Item_PropertyChanged;
        //        item.PropertyChanged += Item_PropertyChanged;
        //    }
        //    protected override void RemoveItem(int index)
        //    {
        //        base[index].PropertyChanged -= Item_PropertyChanged;
        //        base.RemoveItem(index);
        //    }

        //    private void Item_PropertyChanged(Object sender, PropertyChangedEventArgs args)
        //    {
        //        if (ItemPropertyChanged != null)
        //        {
        //            Dispatcher.CurrentDispatcher.BeginInvoke((Action)delegate () { ItemPropertyChanged(sender, args); });
        //        }
        //    }
        //}

        public ObservableCollection<DSTRTools> DSTRToolCollection
        {
            get
            {
                return dstrTools;
            }
            set
            {
                dstrTools = value;
                OnPropertyChanged("DSTRToolCollection");
            }
        }

        public ObservableCollection<DSTRControllers> DSTRControllerCollection
        {
            get
            {
                return dstrControllers;
            }
            set
            {
                dstrControllers = value;
                OnPropertyChanged("DSTRControllerCollection");
            }
        }

        public ObservableCollection<OPControllers> OPControllerCollection
        {
            get
            {
                return opControllers;
            }
            set
            {
                opControllers = value;
                OnPropertyChanged("OPControllerCollection");
            }
        }

        private string tay;
        private string status;
        private string statusBackground; 
        private string step;
        private string fast;
        private string nm;
        private string torqueValue;
        private string torqueValueColor;
        private string angleValueColor;
        private string angleValue;
        private string testRunValue;
        private string systemErrorDetails;
        private string systemErrorColor; 

        private string runDataNOProt;
        private string runDownDataNOProt;

        private string selectedBuildName;
        private string newBuildName;
        private string selectedProgramName;
        private string selectedAssemblyStationName;
        private string selectedEquipmentTypeName;
        private string selectedEquipmentName;
        private string runButtonText;
        private string runButtonImagePath;
        private string instructionBox;
        private string warningMessage;
        private DataTable rundownsTable;

        private string splashHint;

        public string SplashHint
        {
            get
            {
                return splashHint;
            }
            set
            {
                splashHint = value;
                OnPropertyChanged("SplashHint");
            }
        }

        public string RunDownDataNOProt
        {
            get
            {
                return runDownDataNOProt;
            }
            set
            {
                runDownDataNOProt = value;
                OnPropertyChanged("RunDownDataNOProt");
            }
        }
        public string RunNOProtData
        {
            get
            {
                return runDataNOProt;
            }
            set
            {
                runDataNOProt = value;
                OnPropertyChanged("RunNOProtData");
            }
        }
        public string Tay
        {
            get
            {
                return tay;
            }
            set
            {
                tay = value;
                OnPropertyChanged("Tay");
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
                OnPropertyChanged("Status");

            }
        }
        public string StatusBackground
        {
            get
            {
                return statusBackground;
            }
            set
            {
                statusBackground = value;
                OnPropertyChanged("StatusBackground");

            }
        }
        public string InstructionMessage
        {
            get
            {
                return instructionBox;
            }
            set
            {
                instructionBox = value;
                OnPropertyChanged("InstructionMessage");

            }
        }

        public string WarningMessage
        {
            get
            {
                return warningMessage;
            }
            set
            {
                warningMessage = value;
                OnPropertyChanged("WarningMessage");

            }
        }

        public string Step
        {
            get
            {
                return step;
            }
            set
            {
                step = value;
                OnPropertyChanged("Step");
            }
        }
        public string Fast
        {
            get
            {
                return fast;
            }
            set
            {
                fast = value;
                OnPropertyChanged("Fast");
            }
        }
        public string LB_FT
        {
            get
            {
                return nm;
            }
            set
            {
                nm = value;
                OnPropertyChanged("NM");
            }
        }

        public string TorqueValue
        {
            get
            {
                return torqueValue;
            }
            set
            {
                torqueValue = value;
                OnPropertyChanged("TorqueValue");
            }
        }
        public string TorqueValueColor
        {
            get
            {
                return torqueValueColor;
            }
            set
            {
                torqueValueColor = value;
                OnPropertyChanged("TorqueValueColor");
            }
        }
        public string AngleValue
        {
            get
            {
                return angleValue;
            }
            set
            {
                angleValue = value;
                OnPropertyChanged("AngleValue");
            }
        }
        public string AngleValueColor
        {
            get
            {
                return angleValueColor;
            }
            set
            {
                angleValueColor = value;
                OnPropertyChanged("AngleValueColor");
            }
        }
        public string TestRunValue
        {
            get
            {
                return testRunValue;
            }
            set
            {
                testRunValue = value;
                OnPropertyChanged("TestRunValue");
            }
        }
        public string SystemErrorDetails
        {
            get
            {
                return systemErrorDetails;
            }
            set
            {
                systemErrorDetails = value;
                OnPropertyChanged("SystemErrorDetails");
            }
        }
        public string SystemErrorColor
        {
            get
            {
                return systemErrorColor;
            }
            set
            {
                systemErrorColor = value;
                OnPropertyChanged("SystemErrorColor");
            }
        }

        public string RunButtonText
        {
            get
            {
                return runButtonText;
            }
            set
            {
                runButtonText = value;
                OnPropertyChanged("RunButtonText");

            }
        }

        public string RunButtonImagePath
        {
            get
            {
                return runButtonImagePath;
            }
            set
            {
                runButtonImagePath = value;
                OnPropertyChanged("RunButtonImagePath");

            }
        }

        public string SelectedBuildName
        {
            get
            {
                return selectedBuildName;
            }
            set
            {
                selectedBuildName = value;
                OnPropertyChanged("SelectedBuildName");
                NewBuildName = value; 

            }
        }
        public string NewBuildName
        {
            get
            {
                return newBuildName;
            }
            set
            {
                newBuildName = value;
                OnPropertyChanged("NewBuildName");

            }
        }
        public string SelectedProgramName
        {
            get
            {
                return selectedProgramName;
            }
            set
            {
                selectedProgramName = value;
                OnPropertyChanged("SelectedProgramName");

            }
        }
        public string SelectedAssemblyStationName
        {
            get
            {
                return selectedAssemblyStationName;
            }
            set
            {
                selectedAssemblyStationName = value;
                OnPropertyChanged("SelectedAssemblyStationName");
            }
        }

        public string SelectedEquipmentTypeName
        {
            get
            {
                return selectedEquipmentTypeName;
            }
            set
            {
                selectedEquipmentTypeName = value;
                OnPropertyChanged("SelectedEquipmentTypeName");
            }
        }

        public string SelectedEquipmentName
        {
            get
            {
                return selectedEquipmentName;
            }
            set
            {
                selectedEquipmentName = value;
                OnPropertyChanged("SelectedEquipmentName");
            }
        }

        public DataTable RundownsTable
        {
            get
            {
                return rundownsTable;
            }
            set
            {
                rundownsTable = value;
                OnPropertyChanged("RundownsTable");
            }
        }

        private DS7TrqCartDataModel()
        {
            StatusSymbols = new StatusSymbolsModel();
            TorqueValue = "99.99";
            AngleValue = "000";
            Tay = "TAY";
            Status = "Not Active";
            Step = "???";
            Fast = "???";
            LB_FT = "lb-ft";
            TestRunValue = "Test Run Status";
            SystemErrorDetails = "System Error Type Details";
            runButtonText = "Start";
            runButtonImagePath = "Images/bt-play2.png";

            stepTable = new ObservableCollection<DS7TrqCartWpf.StepTableModel>();
            fastTable = new ObservableCollection<DS7TrqCartWpf.FastTableModel>();

            buildNames = new ObservableCollection<string>();
            programNames = new ObservableCollection<string>();
            assemblyStations = new ObservableCollection<string>();
            equipmentTypes = new ObservableCollection<string>();
            equipments = new ObservableCollection<string>();

            IPAddressList = new ObservableCollection<IPAddresses>();
            RundownsTable = new DataTable();

            seqOptions = new SequenceOptions();
            dstrTools = new ObservableCollection<DSTRTools>();
            dstrControllers = new ObservableCollection<DSTRControllers>();
            opControllers = new ObservableCollection<OPControllers>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            if (propertyName == "IPAddressList" && App.RunSeqCtrl != null)
            {
                lock (App.RunSeqCtrl.Seq) // Lock(Seq)
                {
                    App.RunSeqCtrl.Seq.State = (short)DS7Cart.States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;

                    App.RunSeqCtrl.Seq.bDownloadInProcess = true;

                    if (!App.RunSeqCtrl.DownloadParameters(RunSeqControl.NOT_AUDIT, false))
                    {
                        App.RunSeqCtrl.Seq.bDownloadInProcess = false;
                        App.RunSeqCtrl.UpdateStatusAndInstr("Paused: Invalid parameters for step.", "");
                        App.RunSeqCtrl.Seq.State = (short)DS7Cart.States.STATE_PAUSED_ON_INVALID_PARAMETERS;
                    }
                    else
                    {
                        if (App.RunSeqCtrl.Seq.State != (short)DS7Cart.States.STATE_WAITING_FOR_RUNDOWN)
                        {
                            App.RunSeqCtrl.Seq.State = (short)DS7Cart.States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;
                        }
                    }
                }
            }
            //PropertyChanged?.BeginInvoke(this, new PropertyChangedEventArgs(propertyName), null, null);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            //if (PropertyChanged != null)
            //{
            //    ADispatcher.Invoke(() => PropertyChanged(this, new PropertyChangedEventArgs(propertyName)));
            //}
        }

        static DS7TrqCartDataModel model;
        public static DS7TrqCartDataModel GetInstance()
        {
            if(model == null)
            {
                model = new DS7TrqCartDataModel();
            }

            return model;
        }

        public void InitializeRunOptions()
        {
            DSTRToolCollection.Clear();

            foreach (var tool in DS7Cart.CartConfig.listDSTR_Tools)
            {
                var toolDSTR = (DS7Cart.CartConfig.OPTool)tool;
                DSTRToolCollection.Add(new DSTRTools { ToolSerial = tool.ToolSerial, MaxTorque = toolDSTR.MaxTorque });
            }

            DSTRControllerCollection.Clear();

            foreach (var addr in DS7Cart.CartConfig.listDSTR_IPAddresses)
            {
                var addrDSTR = (DS7Cart.CartConfig.OPAddress)addr;
                DSTRControllerCollection.Add(new DSTRControllers { IpAddress = addr.IPAddress, Port = addrDSTR.Port.ToString(), Options = addrDSTR.Options });
            }

            OPControllerCollection.Clear();
            foreach (var addr in DS7Cart.CartConfig.listOPIPAddresses)
            {
                var addrOP = (DS7Cart.CartConfig.OPAddress)addr;
                OPControllerCollection.Add(new OPControllers { IpAddress = addr.IPAddress, Port = addrOP.Port.ToString() });
            }

            SeqOptions.Initialize(); 
        }
    }

    public class StatusSymbolsModel
    {
        public Brush ServerStatus { get; set; }
        public Brush ToolNetStatus { get; set; }

        public StatusSymbolsModel()
        {
            ServerStatus = Brushes.Red;
            ToolNetStatus = Brushes.Red;
        }
    }

    public class StepTableModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _Step;
        public string Step { get { return _Step; } set { _Step = value; NotifyPropertyChanged("Step"); } }

        private string _Description;
        public string Description { get { return _Description; } set { _Description = value; NotifyPropertyChanged("Description"); } }

        private string _PartNumber;
        public string PartNumber { get { return _PartNumber; } set { _PartNumber = value; NotifyPropertyChanged("PartNumber"); } }

        private string _ReqId;
        public string ReqId { get { return _ReqId; } set { _ReqId = value; NotifyPropertyChanged("ReqId"); } }

        private string _Done;
        public string Done { get { return _Done; } set { 
                _Done = value;
                short done;
                bool parsedDone = short.TryParse(_Done, out done);
                short req;
                bool parsedReq = short.TryParse(_ReqId, out req);
                if (parsedDone && parsedReq && done > 0)
                {
                    if (done < req)
                    {
                        Status = "Partially Complete";
                    } else if (done == req)
                    {
                        Status = "Complete";
                    }
                } else
                {
                    Status = "0 Complete";
                }
                NotifyPropertyChanged("Done"); 
            } 
        }

        private string _stepDone; 
        public string StepDone { get { return _stepDone; } set { _stepDone = value; NotifyPropertyChanged("StepDone"); } }

        private string _status;
        public string Status { get { return _status; } set { _status = value; NotifyPropertyChanged("Status"); } }
    }

    public class FastTableModel
    {
        public string Fast { get; set; }
        public string Params { get; set; }
        public string PeakTorque { get; set; }
        public string Angle { get; set; }
        public string Status { get; set; }
        public string OK { get; set; }
        public string Graph { get; set; }
        //public System.Windows.Media.Imaging.BitmapImage Done { get; set; }
        public string Done { get; set; }
    }

    public class IPAddresses
    {
        public string ImageSrc { get; set; }
        public string IpAddress { get; set; }
    }

    public class SequenceOptions : INotifyPropertyChanged
    {
        bool isAllowreruns;
        public bool IsAutoStep { get; set; }
        public bool ISMultipleToolsSelect { get; set; }
        public bool IsAllowreruns
        {
            get
            {
                return isAllowreruns;
            }
            set
            {
                isAllowreruns = value;
                OnPropertyChanged("isAllowreruns");
            }
        }
        public bool IsAllowAutoRun { get; set; }
        public bool IsAllowRerun1Faster { get; set; }
        public bool IsAllowRerunAllInSteps { get; set; }

        public bool IsAllowStarPattern { get; set; }
        
        public bool IsAllowCirclePattern { get; set; }

        public bool IsAllowDefaultPattern { get; set; }

        public bool IsDoLogTraces { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Initialize() {
            IsAutoStep = DS7Cart.CartConfig.SeqOpt.AutoStep;

            IsAllowreruns = DS7Cart.CartConfig.SeqOpt.bAllowReruns;
            IsAllowAutoRun = DS7Cart.CartConfig.SeqOpt.bAutoRerun;

            IsDoLogTraces = DS7Cart.CartConfig.CurrCfg.DoLogTraces;

            if (Convert.ToBoolean(DS7Cart.CartConfig.SeqOpt.RerunOption))
            {
                IsAllowRerun1Faster = false;
                IsAllowRerunAllInSteps = true;
            }
            else
            {
                IsAllowRerun1Faster = true;
                IsAllowRerunAllInSteps = false;
            }

            switch (Convert.ToInt16(DS7Cart.CartConfig.SeqOpt.PatternOption))
            {
                case 0:
                    IsAllowStarPattern = true;
                    IsAllowCirclePattern = false;
                    IsAllowDefaultPattern = false;
                    break;
                case 1:
                    IsAllowStarPattern = false;
                    IsAllowCirclePattern = true;
                    IsAllowDefaultPattern = false;
                    break;
                default:
                    IsAllowStarPattern = false;
                    IsAllowCirclePattern = false;
                    IsAllowDefaultPattern = true;
                    break;
            }

            ISMultipleToolsSelect = DS7Cart.ToolLib.pBoolMultiToolsEnabled;

        }
    }

    public class OPControllers : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public string IpAddress { get; set; }
        string _port; 
        public string Port
        {
            get { return _port; }
            set
            {
                _port = value;
                Dispatcher.CurrentDispatcher.BeginInvoke(updateDependencies);
            }
        }
        protected Action updateDependencies = (Action)delegate () {}; 
    }

    public class DSTRTools : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public string ToolSerial { get; set; }
        double _max_torque;
        public double MaxTorque
        {
            get { return _max_torque; }
            set
            {
                _max_torque = value;
                Dispatcher.CurrentDispatcher.BeginInvoke(updateDependencies);
            }
        }
        protected Action updateDependencies = (Action)delegate () { };
    }

    public class DSTRControllers : OPControllers
    {
        public DSTRControllers()
        {
            updateDependencies = (Action)delegate ()
            {
                ToolNumber = _toolNumber;
            };
        }
        string _options = "DSTR";
        public string Options {
            get { return _options; }
            set {
                if (value == null || value == "")
                {
                    value = "DSTR";
                }
                _options = value;
                Dispatcher.CurrentDispatcher.BeginInvoke((Action)delegate () { OnPropertyChanged("Options"); });
            }
        }
        int _toolNumber = 0;
        public int ToolNumber
        {
            get { return _toolNumber; }
            set
            {
                if ((from v in new List<int>() { 0, 1, 51, 52, 53, 54, 55, 56, 57, 58, 59} where v == value select v).ToList().Count == 1)
                {
                    int port = 0;
                    if(Port != null)
                    try
                    {
                        port = Int32.Parse(Port);
                    }
                    catch (FormatException)
                    {
                        port = 0;
                    }
                    switch (port)
                    {
                        case 4545: value = 1; break;
                        case 4546: value = 51; break;
                        case 4547: value = 52; break;
                        case 4548: value = 53; break;
                        case 4549: value = 54; break;
                        case 4550: value = 55; break;
                        case 4551: value = 56; break;
                        case 4552: value = 57; break;
                        case 4553: value = 58; break;
                        case 4554: value = 59; break;
                    }
                    if(value == 0)
                    {
                        value = port - 4554 + 1;
                    }
                    if (value < 0)
                    {
                        value = 0;
                    }
                }
                _toolNumber = value;
                Dispatcher.CurrentDispatcher.BeginInvoke((Action)delegate () { OnPropertyChanged("ToolNumber"); });
            }
        }
    }

    public class ATimerTracker : INotifyPropertyChanged // it is a static resource datamodel:ATimerTracker
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private bool _isTriggered;
        public bool IsTriggered { get { return _isTriggered; } set { _isTriggered = value; NotifyPropertyChanged("IsTriggered"); ; NotifyPropertyChanged("AColor"); } }

        private Timer _aTimer;
        public Timer ATimer
        {
            get { return _aTimer; }
            set
            {
                if (_aTimer != null)
                {
                    _aTimer.Dispose();
                }
                _aTimer = value;
            }
        }

        public string AColor
        {
            get
            {
                return _isTriggered ? "LawnGreen" : "Yellow"; 
            }
        }
    }

    public class AQRCodeWindowTracker : INotifyPropertyChanged // it is a static resource datamodel:AQRCodeWindowTracker
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private bool _isTriggered;
        public bool IsTriggered { get { return _isTriggered; } set { _isTriggered = value; NotifyPropertyChanged("IsTriggered"); ; NotifyPropertyChanged("AColor"); } }

        public string AColor
        {
            get
            {
                return _isTriggered ? "LawnGreen" : "Yellow";
            }
        }
    }

    public class ADispatcher // A wrapper around Dispatcher object to simplify various checks.
    {
        public static Dispatcher dispatcher = null;
        public static DispatcherOperation Invoke(Action callback)
        {
            if (dispatcher == null)
            {
                dispatcher = Application.Current.Dispatcher;
            }
            DispatcherOperation op = null;
            if (dispatcher == null)
            {
                op = Application.Current.MainWindow.Dispatcher.BeginInvoke(callback);
            }
            else
            {
                op = dispatcher.BeginInvoke(callback);
                //dispatcher.Invoke(callback);
            }

            return op;
        }
    }
}
