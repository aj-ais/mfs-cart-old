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
        DataTable waldingerTable = null;

        string category4Label = "";

        public ShowRundownsControl()
        {
            InitializeComponent();

            rundownsTable = App.RunSeqModel.RundownsTable;
            DataContext = App.RunSeqModel;
            category4Label = cmbAssemblyStations.Text;
        }

        private void RefreshDataTable()
        {
            try
            {
                rundownsTable.Clear();

                MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.Requery();

                LoadData();
            }
            catch (Exception ex)
            {
                string errmsg = "frmShowRundowns: RefreshDataTable: Failed to Requery RundownsDisplayCtl3." + Constants.vbCrLf + ex.Message;
                DisplayErrorMessage(ref errmsg);
            }
        }

        void LoadData()
        {
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(rundownsTable, MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset);

            rundownsTable.Rows.Add(rundownsTable.NewRow());
        }

        private void btnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateExcelDataTables();
        }

        private void GenerateExcelDataTables()
        {
            int records = MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.RecordCount;
            /*DataTable fullRundownsTable = App.RunSeqModel.RundownsTable;
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(fullRundownsTable, MyProject.Forms.fAdo.RundownsStorageCtl.Recordset);
            fullRundownsTable.Rows.Add(fullRundownsTable.NewRow());*/

            XLWorkbook wb = new XLWorkbook();
            string waldinger_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
            waldingerTable = rundownsTable.Select(waldinger_query).Length > 0 ? rundownsTable.Select(waldinger_query).CopyToDataTable() : null;

            DataTable waldingerTableToExport = null;

            bool addedWaldingerRows = false;

            if (waldingerTable != null)
            {
                var filteredWaldingerTableQuery =
                    from rundown in waldingerTable.AsEnumerable()
                    where rundown.Field<bool>("Good") == true
                    && rundown.Field<string>("Description").Contains("FinalTrq.")
                    group rundown by new
                    {
                        SeqId = rundown.Field<int?>("SeqId"),
                        StepNumber = rundown.Field<short?>("Step#"),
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
                        FastenerNum = g.Key.FastenerNum,
                        Timestamp = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp")),
                        Good = g.Key.Good
                    };

                if (filteredWaldingerTableQuery.Count() > 0)
                {
                    DataTable filteredWaldingerTable = new DataTable();
                    filteredWaldingerTable.Columns.Add("RundownId");
                    filteredWaldingerTable.Columns.Add("SeqId");
                    filteredWaldingerTable.Columns.Add("Step#");
                    filteredWaldingerTable.Columns.Add("FastenerNum");
                    filteredWaldingerTable.Columns.Add("Timestamp");
                    filteredWaldingerTable.Columns.Add("Good");
                    foreach (var rundownRow in filteredWaldingerTableQuery)
                    {
                        filteredWaldingerTable.Rows.Add(
                            rundownRow.RundownId,
                            rundownRow.SeqId,
                            rundownRow.StepNumber,
                            rundownRow.FastenerNum,
                            rundownRow.Timestamp,
                            rundownRow.Good
                        );
                    }

                    var waldingerTableQuery =
                        from rundown in waldingerTable.AsEnumerable()
                        join filteredRundown in filteredWaldingerTable.AsEnumerable() on new { RundownId = Convert.ToInt32(rundown.Field<int>("RundownId")) } equals new { RundownId = Convert.ToInt32(filteredRundown.ItemArray[0]) }
                        orderby rundown.Field<int?>("SeqId"), rundown.Field<short?>("Step#"), rundown.Field<short?>("FastenerNum")
                        select new
                        {
                            RundownId = rundown.Field<int>("RundownId"),
                            SeqId = rundown.Field<int?>("SeqId"),
                            StepNumber = rundown.Field<short?>("Step#"),
                            StepID = rundown.Field<int?>("StepID"),
                            FastenerNum = rundown.Field<short?>("FastenerNum"),
                            Barcode = rundown.Field<string>("Barcode"),
                            Category4Label = rundown.Field<string>("Category4Label"),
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

                    if (waldingerTableQuery.Count() > 0)
                    {
                        waldingerTableToExport = new DataTable();
                        waldingerTableToExport.Columns.Add("RundownId");
                        waldingerTableToExport.Columns.Add("SeqId");
                        waldingerTableToExport.Columns.Add("Step#");
                        waldingerTableToExport.Columns.Add("StepID");
                        waldingerTableToExport.Columns.Add("FastenerNum");
                        waldingerTableToExport.Columns.Add("Barcode");
                        waldingerTableToExport.Columns.Add("Category4Label");
                        waldingerTableToExport.Columns.Add("Description");
                        waldingerTableToExport.Columns.Add("Timestamp");
                        waldingerTableToExport.Columns.Add("CycleCount");
                        waldingerTableToExport.Columns.Add("IsRerun");
                        waldingerTableToExport.Columns.Add("PeakTorque");
                        waldingerTableToExport.Columns.Add("FinalAngle");
                        waldingerTableToExport.Columns.Add("Good");
                        waldingerTableToExport.Columns.Add("YieldPointTorque");
                        waldingerTableToExport.Columns.Add("YieldPointAngle");
                        waldingerTableToExport.Columns.Add("SelfTapTorque");
                        waldingerTableToExport.Columns.Add("StopAngle");
                        waldingerTableToExport.Columns.Add("GraphFile");
                        waldingerTableToExport.Columns.Add("ToolSerialNum");
                        waldingerTableToExport.Columns.Add("ToolModelNum");
                        waldingerTableToExport.Columns.Add("TorqueUnits");
                        waldingerTableToExport.Columns.Add("TorqueSpec");
                        waldingerTableToExport.Columns.Add("TargetTorque");
                        waldingerTableToExport.Columns.Add("HighTqLim");
                        waldingerTableToExport.Columns.Add("LowTqLim");
                        waldingerTableToExport.Columns.Add("ThresholdTk");
                        waldingerTableToExport.Columns.Add("CtlRefTq");
                        waldingerTableToExport.Columns.Add("DownShiftTk");
                        waldingerTableToExport.Columns.Add("DownShiftSpd");
                        waldingerTableToExport.Columns.Add("RunDownSpd");
                        waldingerTableToExport.Columns.Add("TorqueFilter");
                        waldingerTableToExport.Columns.Add("AngleEnable");
                        waldingerTableToExport.Columns.Add("TargetAng");
                        waldingerTableToExport.Columns.Add("Ang_H");
                        waldingerTableToExport.Columns.Add("Ang_L");
                        waldingerTableToExport.Columns.Add("PreFasThres");
                        waldingerTableToExport.Columns.Add("YieldTurnAngle");
                        waldingerTableToExport.Columns.Add("YieldDurationAngle");
                        waldingerTableToExport.Columns.Add("YieldRatio");
                        waldingerTableToExport.Columns.Add("YieldSampleFreq");
                        waldingerTableToExport.Columns.Add("YieldSampleCt");
                        foreach (var rundownRow in waldingerTableQuery)
                        {
                            waldingerTableToExport.Rows.Add(
                                rundownRow.RundownId,
                                rundownRow.SeqId,
                                rundownRow.StepNumber,
                                rundownRow.StepID,
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Category4Label,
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
                        wb.Worksheets.Add(waldingerTableToExport, "Waldinger");
                        addedWaldingerRows = true;
                    }
                }
            }

            if (addedWaldingerRows)
            {
                string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss")}.xlsx";
                wb.SaveAs(rundownExcelFilePath);
                MessageBox.Show($"Exported rundown data to {rundownExcelFilePath}.",
                                          "Rundown Export",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Information);
            }
        }

        private void btnExportSequenceToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateSequenceExcelDataTables();
        }

        private void GenerateSequenceExcelDataTables()
        {
            int records = MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.RecordCount;
            /*DataTable fullRundownsTable = App.RunSeqModel.RundownsTable;
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(fullRundownsTable, MyProject.Forms.fAdo.RundownsStorageCtl.Recordset);

            fullRundownsTable.Rows.Add(fullRundownsTable.NewRow());*/

            XLWorkbook wb = new XLWorkbook();
            string waldinger_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
            waldingerTable = rundownsTable.Select(waldinger_query).Length > 0 ? rundownsTable.Select(waldinger_query).CopyToDataTable() : null;

            DataTable waldingerTableToExport = null;

            bool addedWaldingerRows = false;

            if (waldingerTable != null)
            {
                var filteredWaldingerTableQuery =
                    from rundown in waldingerTable.AsEnumerable()
                    where rundown.Field<bool>("Good") == true 
                    && rundown.Field<string>("Description").Contains("FinalTrq.")
                    && rundown.Field<string>("Category4Label") == category4Label

                    group rundown by new
                    {
                        SeqId = rundown.Field<int?>("SeqId"),
                        StepNumber = rundown.Field<short?>("Step#"),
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
                        FastenerNum = g.Key.FastenerNum,
                        Timestamp = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp")),
                        Good = g.Key.Good
                    };

                if (filteredWaldingerTableQuery.Count() > 0)
                {
                    DataTable filteredWaldingerTable = new DataTable();
                    filteredWaldingerTable.Columns.Add("RundownId");
                    filteredWaldingerTable.Columns.Add("SeqId");
                    filteredWaldingerTable.Columns.Add("Step#");
                    filteredWaldingerTable.Columns.Add("FastenerNum");
                    filteredWaldingerTable.Columns.Add("Timestamp");
                    filteredWaldingerTable.Columns.Add("Good");
                    foreach (var rundownRow in filteredWaldingerTableQuery)
                    {
                        filteredWaldingerTable.Rows.Add(
                            rundownRow.RundownId,
                            rundownRow.SeqId,
                            rundownRow.StepNumber,
                            rundownRow.FastenerNum,
                            rundownRow.Timestamp,
                            rundownRow.Good
                        );
                    }

                    var waldingerTableQuery =
                        from rundown in waldingerTable.AsEnumerable()
                        join filteredRundown in filteredWaldingerTable.AsEnumerable() on new { RundownId = Convert.ToInt32(rundown.Field<int>("RundownId")) } equals new { RundownId = Convert.ToInt32(filteredRundown.ItemArray[0]) }
                        orderby rundown.Field<int?>("SeqId"), rundown.Field<short?>("Step#"), rundown.Field<short?>("FastenerNum")
                        select new
                        {
                            RundownId = rundown.Field<int>("RundownId"),
                            SeqId = rundown.Field<int?>("SeqId"),
                            StepNumber = rundown.Field<short?>("Step#"),
                            StepID = rundown.Field<int?>("StepID"),
                            FastenerNum = rundown.Field<short?>("FastenerNum"),
                            Barcode = rundown.Field<string>("Barcode"),
                            Category4Label = rundown.Field<string>("Category4Label"),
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

                    if (waldingerTableQuery.Count() > 0)
                    {
                        waldingerTableToExport = new DataTable();
                        waldingerTableToExport.Columns.Add("RundownId");
                        waldingerTableToExport.Columns.Add("SeqId");
                        waldingerTableToExport.Columns.Add("Step#");
                        waldingerTableToExport.Columns.Add("StepID");
                        waldingerTableToExport.Columns.Add("FastenerNum");
                        waldingerTableToExport.Columns.Add("Barcode");
                        waldingerTableToExport.Columns.Add("Category4Label");
                        waldingerTableToExport.Columns.Add("Description");
                        waldingerTableToExport.Columns.Add("Timestamp");
                        waldingerTableToExport.Columns.Add("CycleCount");
                        waldingerTableToExport.Columns.Add("IsRerun");
                        waldingerTableToExport.Columns.Add("PeakTorque");
                        waldingerTableToExport.Columns.Add("FinalAngle");
                        waldingerTableToExport.Columns.Add("Good");
                        waldingerTableToExport.Columns.Add("YieldPointTorque");
                        waldingerTableToExport.Columns.Add("YieldPointAngle");
                        waldingerTableToExport.Columns.Add("SelfTapTorque");
                        waldingerTableToExport.Columns.Add("StopAngle");
                        waldingerTableToExport.Columns.Add("GraphFile");
                        waldingerTableToExport.Columns.Add("ToolSerialNum");
                        waldingerTableToExport.Columns.Add("ToolModelNum");
                        waldingerTableToExport.Columns.Add("TorqueUnits");
                        waldingerTableToExport.Columns.Add("TorqueSpec");
                        waldingerTableToExport.Columns.Add("TargetTorque");
                        waldingerTableToExport.Columns.Add("HighTqLim");
                        waldingerTableToExport.Columns.Add("LowTqLim");
                        waldingerTableToExport.Columns.Add("ThresholdTk");
                        waldingerTableToExport.Columns.Add("CtlRefTq");
                        waldingerTableToExport.Columns.Add("DownShiftTk");
                        waldingerTableToExport.Columns.Add("DownShiftSpd");
                        waldingerTableToExport.Columns.Add("RunDownSpd");
                        waldingerTableToExport.Columns.Add("TorqueFilter");
                        waldingerTableToExport.Columns.Add("AngleEnable");
                        waldingerTableToExport.Columns.Add("TargetAng");
                        waldingerTableToExport.Columns.Add("Ang_H");
                        waldingerTableToExport.Columns.Add("Ang_L");
                        waldingerTableToExport.Columns.Add("PreFasThres");
                        waldingerTableToExport.Columns.Add("YieldTurnAngle");
                        waldingerTableToExport.Columns.Add("YieldDurationAngle");
                        waldingerTableToExport.Columns.Add("YieldRatio");
                        waldingerTableToExport.Columns.Add("YieldSampleFreq");
                        waldingerTableToExport.Columns.Add("YieldSampleCt");
                        foreach (var rundownRow in waldingerTableQuery)
                        {
                            waldingerTableToExport.Rows.Add(
                                rundownRow.RundownId,
                                rundownRow.SeqId,
                                rundownRow.StepNumber,
                                rundownRow.StepID,
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Category4Label,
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
                        wb.Worksheets.Add(waldingerTableToExport, "Waldinger");
                        addedWaldingerRows = true;
                    }
                }
            }

            if (addedWaldingerRows)
            {
                string regexSearch = new string(System.IO.Path.GetInvalidFileNameChars()) + new string(System.IO.Path.GetInvalidFileNameChars());
                System.Text.RegularExpressions.Regex r = new System.Text.RegularExpressions.Regex(string.Format("[{0}]", System.Text.RegularExpressions.Regex.Escape(regexSearch)));
                string modifiedCategory4Label = category4Label;
                modifiedCategory4Label = r.Replace(modifiedCategory4Label, "");

                string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss")}_{modifiedCategory4Label}.xlsx";
                wb.SaveAs(rundownExcelFilePath);
                MessageBox.Show($"Exported rundown data to {rundownExcelFilePath}.",
                                          "Rundown Export",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Information);
            } else if (!addedWaldingerRows)
            {
                MessageBox.Show($"Could not find any rundown data for torque schedule {category4Label}.",
                                         "Rundown Export",
                                         MessageBoxButton.OK,
                                         MessageBoxImage.Warning);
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

        private void cmbAssemblyStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
            if (cmbAssemblyStations.SelectedItem == null)
            {
                ((ComboBox)sender).SelectedIndex = ((ComboBox)sender).Items.Count - 1;
                category4Label = ((ComboBox)sender).SelectedItem.ToString();
            } else
            {
                category4Label = cmbAssemblyStations.SelectedItem.ToString();
            }
            modDatabase.AppendLogString(string.Format("exit: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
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
