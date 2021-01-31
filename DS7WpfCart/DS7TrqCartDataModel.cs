using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace DS7TrqCartWpf
{
    public class DS7TrqCartDataModel : INotifyPropertyChanged
    {
        StatusSymbolsModel statusSymbols;
        SequenceOptions seqOptions;

        ObservableCollection<ATGControllers> atgControllers;
        ObservableCollection<OPControllers> opControllers;

        ObservableCollection<StepTableModel> stepTable;
        ObservableCollection<FastTableModel> fastTable;
        ObservableCollection<string> buildNames;
        ObservableCollection<string> programNames;
        ObservableCollection<string> assemblyStations;

        ObservableCollection<IPAddresses> ipAddressList;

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

        public ObservableCollection<ATGControllers> ATGControllerCollection
        {
            get
            {
                return atgControllers;
            }
            set
            {
                atgControllers = value;
                OnPropertyChanged("ATGControllerCollection");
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
        private string step;
        private string fast;
        private string nm;
        private string torqueValue;
        private string angleValue;
        private string testRunValue;
        private string systemErrorDetails;
        private string runClecoData;
        private string runClecoDownData;

        private string selectedBuildName;
        private string selectedProgramName;
        private string selectedAssemblyStationName;
        private string runButtonText;
        private string runButtonImagePath;
        private string instructionBox;
        private DataTable rundownsTable;

        public string RunClecoDownData
        {
            get
            {
                return runClecoDownData;
            }
            set
            {
                runClecoDownData = value;
                OnPropertyChanged("RunClecoDownData");
            }
        }
        public string RunClecoData
        {
            get
            {
                return runClecoData;
            }
            set
            {
                runClecoData = value;
                OnPropertyChanged("RunClecoData");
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
        public string NM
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

        public DS7TrqCartDataModel()
        {
            StatusSymbols = new StatusSymbolsModel();
            TorqueValue = "99.99";
            AngleValue = "000";
            Tay = "TAY";
            Status = "Not Active";
            Step = "Step 1";
            Fast = "Fast 1";
            NM = "Nm";
            TestRunValue = "Test Run Status";
            SystemErrorDetails = "System Error Type Details";
            runButtonText = "Start";
            runButtonImagePath = "Images/bt-play2.png";

            stepTable = new ObservableCollection<DS7TrqCartWpf.StepTableModel>();
            fastTable = new ObservableCollection<DS7TrqCartWpf.FastTableModel>();

            buildNames = new ObservableCollection<string>();
            programNames = new ObservableCollection<string>();
            assemblyStations = new ObservableCollection<string>();

            IPAddressList = new ObservableCollection<IPAddresses>();
            RundownsTable = new DataTable();

            seqOptions = new SequenceOptions();
            atgControllers = new ObservableCollection<ATGControllers>();
            opControllers = new ObservableCollection<OPControllers>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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

    public class StepTableModel
    {
        public string Step { get; set; }
        public string Description { get; set; }
        public string ReqId { get; set; }
        public string Done { get; set; }
        public string StepDone { get; set; }
    }

    public class FastTableModel
    {
        public string Fast { get; set; }
        public string Params { get; set; }
        public string PeekTorque { get; set; }
        public string Angle { get; set; }
        public string Status { get; set; }
        public string OK { get; set; }
        public string Graph { get; set; }
        public string Done { get; set; }
    }

    public class IPAddresses
    {
        public string ImageSrc { get; set; }
        public string IpAddress { get; set; }
    }

    public class SequenceOptions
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
                CanEnableAllowAutoRerun = !isAllowreruns;
                OnPropertyChanged("CanEnableAllowAutoRerun");
            }
        }
        public bool IsAllowAutoRun { get; set; }
        public bool CanEnableAllowAutoRerun { get; set; }
        public bool IsAllowRerun1Faster { get; set; }
        public bool IsAllowRerunAllInSteps { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ATGControllers
    {
        public string IpAddress { get; set; }
        public string Options { get; set; }
    }

    public class OPControllers
    {
        public string IpAddress { get; set; }
        public string Port { get; set; }
    }
}
