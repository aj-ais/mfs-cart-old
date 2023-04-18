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

        string buildingLabel = "";
        string category4Label = "";

        public ShowRundownsControl()
        {
            InitializeComponent();

            rundownsTable = App.RunSeqModel.RundownsTable;
            DataContext = App.RunSeqModel;
            buildingLabel = App.RunSeqCtrl.cmbProgram.Text;
            category4Label = App.RunSeqCtrl.cmbAssemblyStations.Text;
        }

        private void RefreshDataTable()
        {
            try
            {
                rundownsTable.Clear();

                App.RunSeqCtrl.RefreshRundownTable(MyProject.Forms.fAdo.RundownsDisplayCtl3);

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

            if ((ADODB.ObjectStateEnum)App.RunSeqCtrl.rundownRecordset.State == ADODB.ObjectStateEnum.adStateClosed)
            {
                App.RunSeqCtrl.rundownRecordset.Open(); // Open the recordset
            }

            oleAdapter.Fill(rundownsTable, App.RunSeqCtrl.rundownRecordset);

            rundownsTable.Rows.Add(rundownsTable.NewRow());
        }

        private void btnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateExcelDataTables();
        }

        private void GenerateExcelDataTables()
        {
            int records = App.RunSeqCtrl.rundownRecordset.RecordCount;

            XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Waldinger");

            ws.Cell("A1").Value = "Mechanical Torque Report Sheet";
            ws.Range("A1:J1").Row(1).Merge();
            var rngTitle = ws.Range("A1:J1");
            rngTitle.Style.Font.Bold = true;

            rngTitle = ws.Range("A2");
            ws.Cells("A2").Value = "Project / Building";
            rngTitle.Style.Font.Bold = true;

            ws.Cells("B2").Value = cmbProgram.Text;
            rngTitle = ws.Range("B2");
            rngTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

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
                        StepId = rundown.Field<int?>("StepID"),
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
                        StepId = g.Key.StepId,
                        StepNumber = g.Key.StepNumber,
                        FastenerNum = g.Key.FastenerNum,
                        Timestamp = (DateTime?)g.Max(p => p.Field<DateTime>("Timestamp")),
                        Good = g.Key.Good
                    };

                List<Tuple<int, int>> archived_step_ids = new List<Tuple<int, int>>();

                using (var ctx = new DS7TrqCartSql.DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var steps =
                        from step in ctx.Steps
                        where step.Step_ > 0 && step.Archived == false
                        orderby step.Step_
                        select new
                        {
                            step.StepID,
                            step.Step_,
                            step.Archived
                        };

                    foreach (var Step in steps)
                    {
                        if (Step.Archived == true)
                        {
                            archived_step_ids.Add(Tuple.Create(Step.StepID, Step.Step_));
                        }
                    }
                }

                filteredWaldingerTableQuery = filteredWaldingerTableQuery.Where(result => !archived_step_ids.Any(tuple => tuple.Item1 == result.StepId && tuple.Item2 == result.StepNumber));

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
                        waldingerTableToExport.Columns.Add("Flange #");
                        waldingerTableToExport.Columns.Add("Fastener #");
                        waldingerTableToExport.Columns.Add("Flange # - System Abreviation - Size");
                        waldingerTableToExport.Columns.Add("Family");
                        waldingerTableToExport.Columns.Add("Time Stamp");
                        waldingerTableToExport.Columns.Add("Peak / Final Torque (Actual)");
                        waldingerTableToExport.Columns.Add("Final Angle");
                        waldingerTableToExport.Columns.Add("Pass / Fail");
                        waldingerTableToExport.Columns.Add("Torque Units");
                        waldingerTableToExport.Columns.Add("Target Torque");
                        foreach (var rundownRow in waldingerTableQuery)
                        {
                            waldingerTableToExport.Rows.Add(
                                rundownRow.Category4Label.Split('-')[rundownRow.Category4Label.Split('-').Length - 1],
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Description,
                                rundownRow.Timestamp,
                                Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                rundownRow.FinalAngle,
                                rundownRow.Good ? "Pass" : "Fail",
                                rundownRow.TorqueUnits,
                                rundownRow.TargetTorque
                            );
                        }
                        ws.Cell("A4").InsertTable(waldingerTableToExport);
                        rngTitle = ws.Range("A4:J4");
                        rngTitle.Style.Font.Bold = true;
                        rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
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
            int records = App.RunSeqCtrl.rundownRecordset.RecordCount;

            XLWorkbook wb = new XLWorkbook();

            var ws = wb.Worksheets.Add("Cupertino");

            ws.Cell("A1").Value = "Mechanical Torque Report Sheet";
            ws.Range("A1:J1").Row(1).Merge();
            var rngTitle = ws.Range("A1:K1");
            rngTitle.Style.Font.Bold = true;

            rngTitle = ws.Range("A2");
            ws.Cells("A2").Value = "Project / Building";
            rngTitle.Style.Font.Bold = true;

            rngTitle = ws.Range("A3");
            ws.Cells("A3").Value = "Equipment / System";
            rngTitle.Style.Font.Bold = true;

            ws.Cells("B2").Value = cmbProgram.Text;
            ws.Cells("B3").Value = cmbAssemblyStations.Text;
            rngTitle = ws.Range("B2:B3");
            rngTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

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
                        waldingerTableToExport.Columns.Add("Flange #");
                        waldingerTableToExport.Columns.Add("Fastener #");
                        waldingerTableToExport.Columns.Add("Flange # - System Abbreviation - Size");
                        waldingerTableToExport.Columns.Add("Family");
                        waldingerTableToExport.Columns.Add("Time Stamp");
                        waldingerTableToExport.Columns.Add("Peak / Final Torque (Actual)");
                        waldingerTableToExport.Columns.Add("Final Angle");
                        waldingerTableToExport.Columns.Add("Pass / Fail");
                        waldingerTableToExport.Columns.Add("Torque Units");
                        waldingerTableToExport.Columns.Add("Target Torque");
                        foreach (var rundownRow in waldingerTableQuery)
                        {
                            waldingerTableToExport.Rows.Add(
                                rundownRow.Category4Label.Split('-')[rundownRow.Category4Label.Split('-').Length - 1],
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Description,
                                rundownRow.Timestamp,
                                Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                rundownRow.FinalAngle,
                                rundownRow.Good ? "Pass" : "Fail",
                                rundownRow.TorqueUnits,
                                rundownRow.TargetTorque
                            );
                        }
                        ws.Cell("A5").InsertTable(waldingerTableToExport);
                        rngTitle = ws.Range("A5:J5");
                        rngTitle.Style.Font.Bold = true;
                        rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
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

        private void cmbProgram_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            modDatabase.CreateNewLogFile("Selection");
            modDatabase.AppendLogString(string.Format("enter: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
            buildingLabel = "";
            if (cmbAssemblyStations.SelectedItem == null)
            {
                ((ComboBox)sender).SelectedIndex = App.RunSeqCtrl.cmbProgram.SelectedIndex;
                if (((ComboBox)sender).SelectedItem != null)
                {
                    buildingLabel = ((ComboBox)sender).SelectedItem.ToString();
                }
            }
            else
            {
                if (cmbProgram.SelectedItem != null) {
                    buildingLabel = cmbProgram.SelectedItem.ToString();
                }
            }
            modDatabase.AppendLogString(string.Format("exit: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
        }

        private void cmbAssemblyStations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            modDatabase.AppendLogString(string.Format("enter: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
            category4Label = "";
            if (cmbAssemblyStations.SelectedItem == null)
            {
                ((ComboBox)sender).SelectedIndex = ((ComboBox)sender).Items.Count - 1;
                if (((ComboBox)sender).SelectedItem != null)
                {
                    category4Label = ((ComboBox)sender).SelectedItem.ToString();
                }
            } else
            {
                if (cmbAssemblyStations.SelectedItem != null)
                {
                    category4Label = cmbAssemblyStations.SelectedItem.ToString();
                }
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
