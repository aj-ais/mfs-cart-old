using ClosedXML.Excel;
using DS7Cart;
using Microsoft.VisualBasic;
using Syroot.Windows.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for ShowRundownsControl.xaml
    /// </summary>
    public partial class ShowRundownsControl : UserControl
    {
        public event CloseControlEventHandler OnCloseControl;
        public enum ColumnIds
        {
            // Ids for for data in each col of grid displaying steps
            COLID_STEPNUM = 0,
            COLID_STEPID = 1,
            COLID_STEPDESCRIPTION = 2,
            COLID_FASTNUM = 3,
            COLID_TIMESTAMP = 4,
            COLID_RERUN = 5,
            COLID_TARGETTORQUE = 6,
            COLID_PEAKTORQUE = 7,
            COLID_ANGLE = 8,
            COLID_STATUS = 9,
            COLID_GOOD = 10,
            COLID_AUDITWASREAD = 11,
            COLID_AUDITTIMESTAMP = 12,
            COLID_AUDITTORQUE = 13,
            COLID_AUDITGOOD = 14
        }

        DataTable rundownsTable = null;
        DataTable cupertinoTable = null;
        DataTable waldingerTable = null;
        public ShowRundownsControl()
        {
            InitializeComponent();

            rundownsTable = App.RunSeqModel.RundownsTable;
            DataContext = App.RunSeqModel;
        }

        private void RefreshDataTable()
        {
            try
            {
                rundownsTable.Clear();

                MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset.Requery();

                LoadData();
            }
            catch (Exception ex)
            {
                string errmsg = "frmShowRundowns: RefreshDataTable: Failed to Requery RundownsDisplayCtl2." + Constants.vbCrLf + ex.Message;
                DisplayErrorMessage(ref errmsg);
            }
        }

        void LoadData()
        {
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(rundownsTable, MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset);

            rundownsTable.Rows.Add(rundownsTable.NewRow());
        }

        private void btnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateExcelDataTables();
        }

        private void GenerateExcelDataTables()
        {
            int records = MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset.RecordCount;
            /*DataTable fullRundownsTable = App.RunSeqModel.RundownsTable;
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(fullRundownsTable, MyProject.Forms.fAdo.RundownsStorageCtl.Recordset);

            fullRundownsTable.Rows.Add(fullRundownsTable.NewRow());*/

            XLWorkbook wb = new XLWorkbook();
            string _cupertinoSqlWhere = "SeqId > 3000";
            string _waldingerSqlWhere = "SeqId <= 3000";
            cupertinoTable = rundownsTable.Select(_cupertinoSqlWhere).Length > 0 ? rundownsTable.Select(_cupertinoSqlWhere).CopyToDataTable() : null;
            waldingerTable = rundownsTable.Select(_waldingerSqlWhere).Length > 0 ? rundownsTable.Select(_waldingerSqlWhere).CopyToDataTable() : null;

            DataTable cupertinoTableToExport = null;
            DataTable waldingerTableToExport = null;

            bool addedCupertinoRows = false;
            bool addedWaldingerRows = false;

            if (cupertinoTable != null)
            {
                /*var cupertinoTableQuery = 
                    from rundown in cupertinoTable.AsEnumerable()
                    where rundown.Field<bool>("Good") == true
                    group rundown by new
                    {
                        SeqId = rundown.Field<int?>("SeqId"),
                        StepNumber = rundown.Field<short?>("Step#"),
                        StepID = rundown.Field<int?>("StepID"),
                        FastenerNum = rundown.Field<short?>("FastenerNum"),
                        Description = rundown.Field<string>("Description"),
                        CycleCount = rundown.Field<int?>("CycleCount"),
                        IsRerun = rundown.Field<bool>("IsRerun"),
                        PeakTorque = rundown.Field<double?>("PeakTorque"),
                        FinalAngle = rundown.Field<double?>("FinalAngle"),
                        Good = rundown.Field<bool>("Good"),
                        YieldPointTorque = rundown.Field<double?>("YieldPointTorque"),
                        YieldPointAngle = rundown.Field<double?>("YieldPointAngle"),
                        SelfTapTorque = rundown.Field<double?>("SelfTapTorque"),
                        StopAngle = rundown.Field<double?>("StopAngle"),
                        GraphFile = rundown.Field<string>("GraphFile"),
                        ToolSerialNum = rundown.Field<string>("ToolSerialNum"),
                        ToolModelNum = rundown.Field<string>("ToolModelNum"),
                        TorqueUnits = rundown.Field<string>("TorqueUnits"),
                        TorqueSpec = rundown.Field<double?>("TorqueSpec"),
                        TargetTorque = rundown.Field<double?>("TargetTorque"),
                        HighTqLim = rundown.Field<double?>("HighTqLim"),
                        LowTqLim = rundown.Field<double?>("LowTqLim"),
                        ThresholdTk = rundown.Field<double?>("ThresholdTk"),
                        CtlRefTq = rundown.Field<double?>("CtlRefTq"),
                        DownShiftTk = rundown.Field<double?>("DownShiftTk"),
                        DownShiftSpd = rundown.Field<short?>("DownShiftSpd"),
                        RunDownSpd = rundown.Field<short?>("RunDownSpd"),
                        TorqueFilter = rundown.Field<short?>("Torque Filter"),
                        AngleEnable = rundown.Field<bool?>("AngleEnable"),
                        TargetAng = rundown.Field<short?>("TargetAng"),
                        Ang_H = rundown.Field<short?>("Ang_H"),
                        Ang_L = rundown.Field<short?>("Ang_L"),
                        PreFasThres = rundown.Field<double?>("PreFasThres"),
                        YieldTurnAngle = rundown.Field<short?>("YieldTurnAngle"),
                        YieldDurationAngle = rundown.Field<short?>("YieldDurationAngle"),
                        YieldRatio = rundown.Field<double?>("YieldRatio"),
                        YieldSampleFreq = rundown.Field<short?>("YieldSampleFreq"),
                        YieldSampleCt = rundown.Field<double?>("YieldSampleCt")
                    } into g
                    orderby
                    g.Key.SeqId,
                    g.Key.StepNumber,
                    g.Key.FastenerNum
                    select new
                    {
                        RundownId = (int?)g.Max(p => p.Field<int>("RundownId")),
                        SeqId = g.Key.SeqId,
                        StepNumber = g.Key.StepNumber,
                        StepID = g.Key.StepID,
                        FastenerNum = g.Key.FastenerNum,
                        Description = g.Key.Description,
                        Timestamp = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp")),
                        CycleCount = g.Key.CycleCount,
                        IsRerun = g.Key.IsRerun,
                        PeakTorque = g.Key.PeakTorque,
                        FinalAngle = g.Key.FinalAngle,
                        Good = g.Key.Good,
                        YieldPointTorque = g.Key.YieldPointTorque,
                        YieldPointAngle = g.Key.YieldPointAngle,
                        SelfTapTorque = g.Key.SelfTapTorque,
                        StopAngle = g.Key.StopAngle,
                        GraphFile = g.Key.GraphFile,
                        ToolSerialNum = g.Key.ToolSerialNum,
                        ToolModelNum = g.Key.ToolModelNum,
                        TorqueUnits = g.Key.TorqueUnits,
                        TorqueSpec = g.Key.TorqueSpec,
                        TargetTorque = g.Key.TargetTorque,
                        HighTqLim = g.Key.HighTqLim,
                        LowTqLim = g.Key.LowTqLim,
                        ThresholdTk = g.Key.ThresholdTk,
                        CtlRefTq = g.Key.CtlRefTq,
                        DownShiftTk = g.Key.DownShiftTk,
                        DownShiftSpd = g.Key.DownShiftSpd,
                        RunDownSpd = g.Key.RunDownSpd,
                        TorqueFilter = g.Key.TorqueFilter,
                        AngleEnable = g.Key.AngleEnable,
                        TargetAng = g.Key.TargetAng,
                        Ang_H = g.Key.Ang_H,
                        Ang_L = g.Key.Ang_L,
                        PreFasThres = g.Key.PreFasThres,
                        YieldTurnAngle = g.Key.YieldTurnAngle,
                        YieldDurationAngle = g.Key.YieldDurationAngle,
                        YieldRatio = g.Key.YieldRatio,
                        YieldSampleFreq = g.Key.YieldSampleFreq,
                        YieldSampleCt = g.Key.YieldSampleCt
                    };*/

                var filteredCupertinoTableQuery =
                    from rundown in cupertinoTable.AsEnumerable()
                    where rundown.Field<bool>("Good") == true
                    group rundown by new
                    {
                        SeqId = rundown.Field<int?>("SeqId"),
                        StepNumber = rundown.Field<short?>("Step#"),
                        StepID = rundown.Field<int?>("StepID"),
                        FastenerNum = rundown.Field<short?>("FastenerNum"),
                        Good = rundown.Field<bool>("Good")
                    } into g
                    orderby
                    g.Key.SeqId,
                    g.Key.StepNumber,
                    g.Key.FastenerNum
                    select new
                    {
                        RundownId = (int?)g.Max(p => p.Field<int>("RundownId")),
                        SeqId = g.Key.SeqId,
                        StepNumber = g.Key.StepNumber,
                        StepID = g.Key.StepID,
                        FastenerNum = g.Key.FastenerNum,
                        Timestamp = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp")),
                        Good = g.Key.Good
                    };

                if (filteredCupertinoTableQuery.Count() > 0)
                {
                    DataTable filteredCupertinoTable = new DataTable();
                    filteredCupertinoTable.Columns.Add("RundownId");
                    filteredCupertinoTable.Columns.Add("SeqId");
                    filteredCupertinoTable.Columns.Add("Step#");
                    filteredCupertinoTable.Columns.Add("StepID");
                    filteredCupertinoTable.Columns.Add("FastenerNum");
                    filteredCupertinoTable.Columns.Add("Timestamp");
                    filteredCupertinoTable.Columns.Add("Good");
                    foreach (var rundownRow in filteredCupertinoTableQuery)
                    {
                        filteredCupertinoTable.Rows.Add(
                            rundownRow.RundownId,
                            rundownRow.SeqId,
                            rundownRow.StepNumber,
                            rundownRow.StepID,
                            rundownRow.FastenerNum,
                            rundownRow.Timestamp,
                            rundownRow.Good
                        );
                    }

                    var cupertinoTableQuery =
                        from rundown in cupertinoTable.AsEnumerable()
                        join filteredRundown in filteredCupertinoTable.AsEnumerable() on new { RundownId = Convert.ToInt32(rundown.Field<int>("RundownId")) } equals new { RundownId = Convert.ToInt32(filteredRundown.ItemArray[0]) }
                        select new
                        {
                            RundownId = rundown.Field<int>("RundownId"),
                            SeqId = rundown.Field<int?>("SeqId"),
                            StepNumber = rundown.Field<short?>("Step#"),
                            StepID = rundown.Field<int?>("StepID"),
                            FastenerNum = rundown.Field<short?>("FastenerNum"),
                            Description = rundown.Field<string>("Description"),
                            Timestamp = rundown.Field<DateTime?>("Timestamp"),
                            CycleCount = rundown.Field<int?>("CycleCount"),
                            IsRerun = rundown.Field<bool>("IsRerun"),
                            PeakTorque = rundown.Field<double?>("PeakTorque"),
                            FinalAngle = rundown.Field<double?>("FinalAngle"),
                            Good = rundown.Field<bool>("Good"),
                            YieldPointTorque = rundown.Field<double?>("YieldPointTorque"),
                            YieldPointAngle = rundown.Field<double?>("YieldPointAngle"),
                            SelfTapTorque = rundown.Field<double?>("SelfTapTorque"),
                            StopAngle = rundown.Field<double?>("StopAngle"),
                            GraphFile = rundown.Field<string>("GraphFile"),
                            ToolSerialNum = rundown.Field<string>("ToolSerialNum"),
                            ToolModelNum = rundown.Field<string>("ToolModelNum"),
                            TorqueUnits = rundown.Field<string>("TorqueUnits"),
                            TorqueSpec = rundown.Field<double?>("TorqueSpec"),
                            TargetTorque = rundown.Field<double?>("TargetTorque"),
                            HighTqLim = rundown.Field<double?>("HighTqLim"),
                            LowTqLim = rundown.Field<double?>("LowTqLim"),
                            ThresholdTk = rundown.Field<double?>("ThresholdTk"),
                            CtlRefTq = rundown.Field<double?>("CtlRefTq"),
                            DownShiftTk = rundown.Field<double?>("DownShiftTk"),
                            DownShiftSpd = rundown.Field<short?>("DownShiftSpd"),
                            RunDownSpd = rundown.Field<short?>("RunDownSpd"),
                            TorqueFilter = rundown.Field<short?>("Torque Filter"),
                            AngleEnable = rundown.Field<bool?>("AngleEnable"),
                            TargetAng = rundown.Field<short?>("TargetAng"),
                            Ang_H = rundown.Field<short?>("Ang_H"),
                            Ang_L = rundown.Field<short?>("Ang_L"),
                            PreFasThres = rundown.Field<double?>("PreFasThres"),
                            YieldTurnAngle = rundown.Field<short?>("YieldTurnAngle"),
                            YieldDurationAngle = rundown.Field<short?>("YieldDurationAngle"),
                            YieldRatio = rundown.Field<double?>("YieldRatio"),
                            YieldSampleFreq = rundown.Field<short?>("YieldSampleFreq"),
                            YieldSampleCt = rundown.Field<double?>("YieldSampleCt")
                        };

                    if (cupertinoTableQuery.Count() > 0)
                    {
                        cupertinoTableToExport = new DataTable();
                        cupertinoTableToExport.Columns.Add("RundownId");
                        cupertinoTableToExport.Columns.Add("SeqId");
                        cupertinoTableToExport.Columns.Add("Step#");
                        cupertinoTableToExport.Columns.Add("StepID");
                        cupertinoTableToExport.Columns.Add("FastenerNum");
                        cupertinoTableToExport.Columns.Add("Description");
                        cupertinoTableToExport.Columns.Add("Timestamp");
                        cupertinoTableToExport.Columns.Add("CycleCount");
                        cupertinoTableToExport.Columns.Add("IsRerun");
                        cupertinoTableToExport.Columns.Add("PeakTorque");
                        cupertinoTableToExport.Columns.Add("FinalAngle");
                        cupertinoTableToExport.Columns.Add("Good");
                        cupertinoTableToExport.Columns.Add("YieldPointTorque");
                        cupertinoTableToExport.Columns.Add("YieldPointAngle");
                        cupertinoTableToExport.Columns.Add("SelfTapTorque");
                        cupertinoTableToExport.Columns.Add("StopAngle");
                        cupertinoTableToExport.Columns.Add("GraphFile");
                        cupertinoTableToExport.Columns.Add("ToolSerialNum");
                        cupertinoTableToExport.Columns.Add("ToolModelNum");
                        cupertinoTableToExport.Columns.Add("TorqueUnits");
                        cupertinoTableToExport.Columns.Add("TorqueSpec");
                        cupertinoTableToExport.Columns.Add("TargetTorque");
                        cupertinoTableToExport.Columns.Add("HighTqLim");
                        cupertinoTableToExport.Columns.Add("LowTqLim");
                        cupertinoTableToExport.Columns.Add("ThresholdTk");
                        cupertinoTableToExport.Columns.Add("CtlRefTq");
                        cupertinoTableToExport.Columns.Add("DownShiftTk");
                        cupertinoTableToExport.Columns.Add("DownShiftSpd");
                        cupertinoTableToExport.Columns.Add("RunDownSpd");
                        cupertinoTableToExport.Columns.Add("TorqueFilter");
                        cupertinoTableToExport.Columns.Add("AngleEnable");
                        cupertinoTableToExport.Columns.Add("TargetAng");
                        cupertinoTableToExport.Columns.Add("Ang_H");
                        cupertinoTableToExport.Columns.Add("Ang_L");
                        cupertinoTableToExport.Columns.Add("PreFasThres");
                        cupertinoTableToExport.Columns.Add("YieldTurnAngle");
                        cupertinoTableToExport.Columns.Add("YieldDurationAngle");
                        cupertinoTableToExport.Columns.Add("YieldRatio");
                        cupertinoTableToExport.Columns.Add("YieldSampleFreq");
                        cupertinoTableToExport.Columns.Add("YieldSampleCt");
                        foreach (var rundownRow in cupertinoTableQuery)
                        {
                            cupertinoTableToExport.Rows.Add(
                                rundownRow.RundownId,
                                rundownRow.SeqId,
                                rundownRow.StepNumber,
                                rundownRow.StepID,
                                rundownRow.FastenerNum,
                                rundownRow.Description,
                                rundownRow.Timestamp,
                                rundownRow.CycleCount,
                                rundownRow.IsRerun,
                                rundownRow.PeakTorque,
                                rundownRow.FinalAngle,
                                rundownRow.Good,
                                rundownRow.YieldPointTorque,
                                rundownRow.YieldPointAngle,
                                rundownRow.SelfTapTorque,
                                rundownRow.StopAngle,
                                rundownRow.GraphFile,
                                rundownRow.ToolSerialNum,
                                rundownRow.ToolModelNum,
                                rundownRow.TorqueUnits,
                                rundownRow.TorqueSpec,
                                rundownRow.TargetTorque,
                                rundownRow.HighTqLim,
                                rundownRow.LowTqLim,
                                rundownRow.ThresholdTk,
                                rundownRow.CtlRefTq,
                                rundownRow.DownShiftTk,
                                rundownRow.DownShiftSpd,
                                rundownRow.RunDownSpd,
                                rundownRow.TorqueFilter,
                                rundownRow.AngleEnable,
                                rundownRow.TargetAng,
                                rundownRow.Ang_H,
                                rundownRow.Ang_L,
                                rundownRow.PreFasThres,
                                rundownRow.YieldTurnAngle,
                                rundownRow.YieldDurationAngle,
                                rundownRow.YieldRatio,
                                rundownRow.YieldSampleFreq,
                                rundownRow.YieldSampleCt
                            );
                        }
                        wb.Worksheets.Add(cupertinoTableToExport, "Cupertino");
                        addedCupertinoRows = true;
                    }
                }
                /*
                cupertinoTableToExport = cupertinoTable.AsEnumerable()
                .Where(row => (row.Field<bool>("Good") == true))
                .GroupBy(r => new {
                    SeqId = r["SeqId"],
                    StepNumber = r["StepNum"],
                    StepID = r["StepID"],
                    FastenerNum = r["FastenerNum"],
                    Description = r["Description"],
                    CycleCount = r["CycleCount"],
                    IsRerun = r["IsRerun"],
                    PeakTorque = r["PeakTorque"],
                    FinalAngle = r["FinalAngle"],
                    Good = r["Good"],
                    YieldPointTorque = r["YieldPointTorque"],
                    YieldPointAngle = r["YieldPointAngle"],
                    SelfTapTorque = r["SelfTapTorque"],
                    PrevailingTorque = r["PrevailingTorque"],
                    StopAngle = r["StopAngle"],
                    GraphFile = r["GraphFile"],
                    ToolSerialNum = r["ToolSerialNum"],
                    ToolModelNum = r["ToolModelNum"],
                    TorqueUnits = r["TorqueUnits"],
                    TorqueSpec = r["TorqueSpec"],
                    TargetTorque = r["TargetTorque"],
                    HighTqLim = r["HighTqLim"],
                    LowTqLim = r["LowTqLim"],
                    ThresholdTk = r["ThresholdTk"],
                    CtlRefTq = r["CtlRefTq"],
                    DownShiftTk = r["DownShiftTk"],
                    DownShiftSpd = r["DownShiftSpd"],
                    RunDownSpd = r["RunDownSpd"],
                    Torque_Filter = r["Torque Filter"],
                    AngleEnable = r["AngleEnable"],
                    TargetAng = r["TargetAng"],
                    Ang_H = r["Ang_H"],
                    Ang_L = r["Ang_L"],
                    PreFasThres = r["PreFasThres"],
                    YieldTurnAngle = r["YieldTurnAngle"],
                    YieldDurationAngle = r["YieldDurationAngle"],
                    YieldRatio = r["YieldRatio"],
                    YieldSampleFreq = r["YieldSampleFreq"]
                })
                .OrderBy(g => g.Key.StepID)
                .ThenBy(g => g.Key.StepNumber)
                .ThenBy(g => g.Key.FastenerNum)
                .Select(g =>
                {
                    var row = cupertinoTable.NewRow();

                    row["RundownId"] = (Int32?)g.Max(p => p.Field<Int32>("RundownId"));
                    row["SeqId"] = g.Key.SeqId;
                    row["StepNum"] = g.Key.StepNumber;
                    row["StepID"] = g.Key.StepID;
                    row["FastenerNum"] = g.Key.FastenerNum;
                    row["Description"] = g.Key.Description;
                    row["Timestamp"] = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp"));
                    row["CycleCount"] = g.Key.CycleCount;
                    row["IsRerun"] = g.Key.IsRerun;
                    row["PeakTorque"] = g.Key.PeakTorque;
                    row["FinalAngle"] = g.Key.FinalAngle;
                    row["Good"] = g.Key.Good;
                    row["YieldPointTorque"] = g.Key.YieldPointTorque;
                    row["YieldPointAngle"] = g.Key.YieldPointAngle;
                    row["SelfTapTorque"] = g.Key.SelfTapTorque;
                    row["PrevailingTorque"] = g.Key.PrevailingTorque;
                    row["StopAngle"] = g.Key.StopAngle;
                    row["GraphFile"] = g.Key.GraphFile;
                    row["ToolSerialNum"] = g.Key.ToolSerialNum;
                    row["ToolModelNum"] = g.Key.ToolModelNum;
                    row["TorqueUnits"] = g.Key.TorqueUnits;
                    row["TorqueSpec"] = g.Key.TorqueSpec;
                    row["TargetTorque"] = g.Key.TargetTorque;
                    row["HighTqLim"] = g.Key.HighTqLim;
                    row["LowTqLim"] = g.Key.LowTqLim;
                    row["ThresholdTk"] = g.Key.ThresholdTk;
                    row["CtlRefTq"] = g.Key.CtlRefTq;
                    row["DownShiftTk"] = g.Key.DownShiftTk;
                    row["DownShiftSpd"] = g.Key.DownShiftSpd;
                    row["RunDownSpd"] = g.Key.RunDownSpd;
                    row["Torque Filter"] = g.Key.Torque_Filter;
                    row["AngleEnable"] = g.Key.AngleEnable;
                    row["TargetAng"] = g.Key.TargetAng;
                    row["Ang_H"] = g.Key.Ang_H;
                    row["Ang_L"] = g.Key.Ang_L;
                    row["PreFasThres"] = g.Key.PreFasThres;
                    row["YieldTurnAngle"] = g.Key.YieldTurnAngle;
                    row["YieldDurationAngle"] = g.Key.YieldDurationAngle;
                    row["YieldRatio"] = g.Key.YieldRatio;
                    row["YieldSampleFreq"] = g.Key.YieldSampleFreq;

                    return row;

                }).Count() > 0 ?
                cupertinoTable.AsEnumerable()
                .Where(row => (row.Field<bool>("Good") == true))
                .GroupBy(r => new {
                    SeqId = r["SeqId"],
                    StepNumber = r["StepNum"],
                    StepID = r["StepID"],
                    FastenerNum = r["FastenerNum"],
                    Description = r["Description"],
                    CycleCount = r["CycleCount"],
                    IsRerun = r["IsRerun"],
                    PeakTorque = r["PeakTorque"],
                    FinalAngle = r["FinalAngle"],
                    Good = r["Good"],
                    YieldPointTorque = r["YieldPointTorque"],
                    YieldPointAngle = r["YieldPointAngle"],
                    SelfTapTorque = r["SelfTapTorque"],
                    PrevailingTorque = r["PrevailingTorque"],
                    StopAngle = r["StopAngle"],
                    GraphFile = r["GraphFile"],
                    ToolSerialNum = r["ToolSerialNum"],
                    ToolModelNum = r["ToolModelNum"],
                    TorqueUnits = r["TorqueUnits"],
                    TorqueSpec = r["TorqueSpec"],
                    TargetTorque = r["TargetTorque"],
                    HighTqLim = r["HighTqLim"],
                    LowTqLim = r["LowTqLim"],
                    ThresholdTk = r["ThresholdTk"],
                    CtlRefTq = r["CtlRefTq"],
                    DownShiftTk = r["DownShiftTk"],
                    DownShiftSpd = r["DownShiftSpd"],
                    RunDownSpd = r["RunDownSpd"],
                    Torque_Filter = r["Torque Filter"],
                    AngleEnable = r["AngleEnable"],
                    TargetAng = r["TargetAng"],
                    Ang_H = r["Ang_H"],
                    Ang_L = r["Ang_L"],
                    PreFasThres = r["PreFasThres"],
                    YieldTurnAngle = r["YieldTurnAngle"],
                    YieldDurationAngle = r["YieldDurationAngle"],
                    YieldRatio = r["YieldRatio"],
                    YieldSampleFreq = r["YieldSampleFreq"]
                })
                .OrderBy(g => g.Key.StepID)
                .ThenBy(g => g.Key.StepNumber)
                .ThenBy(g => g.Key.FastenerNum)
                .Select(g =>
                {
                    var row = cupertinoTable.NewRow();

                    row["RundownId"] = (Int32?)g.Max(p => p.Field<int>("RundownId"));
                    row["SeqId"] = g.Key.SeqId;
                    row["StepNum"] = g.Key.StepNumber;
                    row["StepID"] = g.Key.StepID;
                    row["FastenerNum"] = g.Key.FastenerNum;
                    row["Description"] = g.Key.Description;
                    row["Timestamp"] = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp"));
                    row["CycleCount"] = g.Key.CycleCount;
                    row["IsRerun"] = g.Key.IsRerun;
                    row["PeakTorque"] = g.Key.PeakTorque;
                    row["FinalAngle"] = g.Key.FinalAngle;
                    row["Good"] = g.Key.Good;
                    row["YieldPointTorque"] = g.Key.YieldPointTorque;
                    row["YieldPointAngle"] = g.Key.YieldPointAngle;
                    row["SelfTapTorque"] = g.Key.SelfTapTorque;
                    row["PrevailingTorque"] = g.Key.PrevailingTorque;
                    row["StopAngle"] = g.Key.StopAngle;
                    row["GraphFile"] = g.Key.GraphFile;
                    row["ToolSerialNum"] = g.Key.ToolSerialNum;
                    row["ToolModelNum"] = g.Key.ToolModelNum;
                    row["TorqueUnits"] = g.Key.TorqueUnits;
                    row["TorqueSpec"] = g.Key.TorqueSpec;
                    row["TargetTorque"] = g.Key.TargetTorque;
                    row["HighTqLim"] = g.Key.HighTqLim;
                    row["LowTqLim"] = g.Key.LowTqLim;
                    row["ThresholdTk"] = g.Key.ThresholdTk;
                    row["CtlRefTq"] = g.Key.CtlRefTq;
                    row["DownShiftTk"] = g.Key.DownShiftTk;
                    row["DownShiftSpd"] = g.Key.DownShiftSpd;
                    row["RunDownSpd"] = g.Key.RunDownSpd;
                    row["Torque Filter"] = g.Key.Torque_Filter;
                    row["AngleEnable"] = g.Key.AngleEnable;
                    row["TargetAng"] = g.Key.TargetAng;
                    row["Ang_H"] = g.Key.Ang_H;
                    row["Ang_L"] = g.Key.Ang_L;
                    row["PreFasThres"] = g.Key.PreFasThres;
                    row["YieldTurnAngle"] = g.Key.YieldTurnAngle;
                    row["YieldDurationAngle"] = g.Key.YieldDurationAngle;
                    row["YieldRatio"] = g.Key.YieldRatio;
                    row["YieldSampleFreq"] = g.Key.YieldSampleFreq;

                    return row;

                }).CopyToDataTable() : null;
                if (cupertinoTableToExport != null)
                {
                    wb.Worksheets.Add(cupertinoTableToExport, "Cupertino");
                    addedCupertinoRows = true;
                }*/
            }

            if (waldingerTable != null)
            {
                waldingerTableToExport = waldingerTable.AsEnumerable()
                .GroupBy(r => new { StepID = r["StepID"], FastenerNum = r["FastenerNum"], Timestamp = r["Timestamp"] })
                .Select(g =>
                {
                    var row = waldingerTable.NewRow();

                    row["RundownId"] = g.Max(r => r.Field<int>("RundownId"));
                    row["StepID"] = g.Key.StepID;
                    row["StepNum"] = g.Max(r => r.Field<int>("StepNum"));
                    row["Timestamp"] = g.Max(r => r.Field<DateTime>("Timestamp"));
                    row["Good"] = -1;

                    return row;

                }).Count() > 0 ?
                waldingerTable.AsEnumerable()
                .GroupBy(r => new { StepID = r["StepID"], FastenerNum = r["FastenerNum"], Timestamp = r["Timestamp"] })
                .Select(g =>
                {
                    var row = waldingerTable.NewRow();

                    row["RundownId"] = g.Max(r => r.Field<int>("RundownId"));
                    row["StepID"] = g.Key.StepID;
                    row["StepNum"] = g.Max(r => r.Field<int>("StepNum"));
                    row["Timestamp"] = g.Max(r => r.Field<DateTime>("Timestamp"));
                    row["Good"] = -1;

                    return row;

                })
                .CopyToDataTable() : null;
                if (waldingerTableToExport != null)
                {
                    wb.Worksheets.Add(waldingerTableToExport, "Waldinger");
                    addedWaldingerRows = true;
                }
            }

            if (addedCupertinoRows || addedWaldingerRows)
            {
                string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss")}.xlsx";
                wb.SaveAs(rundownExcelFilePath);
                MessageBox.Show($"Exported rundown data to {rundownExcelFilePath}.",
                                          "Rundown Export",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Information);
            }
        }

        private void DisplayErrorMessage(ref string Msg)
        {
            MessageBox.Show(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshDataTable();
        }

        public void UpdateRundowns()
        {
            header.Text = "Data collected for Build = \"" + App.RunSeqCtrl.CurrBuild + "\"";
            RefreshDataTable();

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }

        private void dataGrid_AutoGeneratedColumns(object sender, EventArgs e)
        {
            int i = ((DataGrid)sender).Columns.Count;

            if (i > 0)
            {
                DataGridColumn column;

                for (int j = 0; j < i - 1; j++)
                {
                    column = ((DataGrid)sender).Columns[j];
                    column.Width = new DataGridLength(280);
                }

                column = ((DataGrid)sender).Columns[i - 1];
                column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            }
        }
    }
}
