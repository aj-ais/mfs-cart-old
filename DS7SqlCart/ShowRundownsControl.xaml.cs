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
        DataTable mechanicalTable = null;

        string buildingLabel = "";
        string category4Label = "";

        public ShowRundownsControl()
        {
            InitializeComponent();

            rundownsTable = App.RunSeqModel.RundownsTable;
            DataContext = App.RunSeqModel;
            category4Label = App.RunSeqCtrl.cmbAssemblyStations.Text;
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

            XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Mechanical");

            ws.Cell("A1").Value = "Mechanical Torque Report Sheet";
            ws.Range("A1:J1").Row(1).Merge();
            var rngTitle = ws.Range("A1:J1");
            rngTitle.Style.Font.Bold = true;

            rngTitle = ws.Range("A2");
            ws.Cells("A2").Value = "Project / Building";
            rngTitle.Style.Font.Bold = true;

            ws.Cells("B2").Value = App.RunSeqCtrl.CurrBuild;
            rngTitle = ws.Range("B2");
            rngTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

            string mechanical_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
            mechanicalTable = rundownsTable.Select(mechanical_query).Length > 0 ? rundownsTable.Select(mechanical_query).CopyToDataTable() : null;

            DataTable mechanicalTableToExport = null;

            bool addedMechanicalRows = false;

            if (mechanicalTable != null)
            {
                var filteredMechanicalTableQuery =
                    from rundown in mechanicalTable.AsEnumerable()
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

                if (filteredMechanicalTableQuery.Count() > 0)
                {
                    DataTable filteredMechanicalTable = new DataTable();
                    filteredMechanicalTable.Columns.Add("RundownId");
                    filteredMechanicalTable.Columns.Add("SeqId");
                    filteredMechanicalTable.Columns.Add("Step#");
                    filteredMechanicalTable.Columns.Add("FastenerNum");
                    filteredMechanicalTable.Columns.Add("Timestamp");
                    filteredMechanicalTable.Columns.Add("Good");
                    foreach (var rundownRow in filteredMechanicalTableQuery)
                    {
                        filteredMechanicalTable.Rows.Add(
                            rundownRow.RundownId,
                            rundownRow.SeqId,
                            rundownRow.StepNumber,
                            rundownRow.FastenerNum,
                            rundownRow.Timestamp,
                            rundownRow.Good
                        );
                    }

                    var mechanicalTableQuery =
                        from rundown in mechanicalTable.AsEnumerable()
                        join filteredRundown in filteredMechanicalTable.AsEnumerable() on new { RundownId = Convert.ToInt32(rundown.Field<int>("RundownId")) } equals new { RundownId = Convert.ToInt32(filteredRundown.ItemArray[0]) }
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

                    if (mechanicalTableQuery.Count() > 0)
                    {
                        mechanicalTableToExport = new DataTable();
                        mechanicalTableToExport.Columns.Add("Flange #");
                        mechanicalTableToExport.Columns.Add("Fastener #");
                        mechanicalTableToExport.Columns.Add("Flange # - System Abreviation - Size");
                        mechanicalTableToExport.Columns.Add("Family");
                        mechanicalTableToExport.Columns.Add("Time Stamp");
                        mechanicalTableToExport.Columns.Add("Peak / Final Torque (Actual)");
                        mechanicalTableToExport.Columns.Add("Final Angle");
                        mechanicalTableToExport.Columns.Add("Pass / Fail");
                        mechanicalTableToExport.Columns.Add("Torque Units");
                        mechanicalTableToExport.Columns.Add("Target Torque");
                        mechanicalTableToExport.Columns.Add("Tool Serial #");
                        foreach (var rundownRow in mechanicalTableQuery)
                        {
                            mechanicalTableToExport.Rows.Add(
                                rundownRow.Category4Label.Split('-')[rundownRow.Category4Label.Split('-').Length - 1],
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Description,
                                rundownRow.Timestamp,
                                Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                rundownRow.FinalAngle,
                                rundownRow.Good ? "Pass" : "Fail",
                                rundownRow.TorqueUnits,
                                rundownRow.TargetTorque,
                                rundownRow.ToolSerialNum
                            );
                        }
                        ws.Cell("A4").InsertTable(mechanicalTableToExport);
                        rngTitle = ws.Range("A4:K4");
                        rngTitle.Style.Font.Bold = true;
                        rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
                        addedMechanicalRows = true;
                    }
                }
            }

            if (addedMechanicalRows)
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

            XLWorkbook wb = new XLWorkbook();

            var ws = wb.Worksheets.Add("Mechanical");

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

            string mechanical_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
            mechanicalTable = rundownsTable.Select(mechanical_query).Length > 0 ? rundownsTable.Select(mechanical_query).CopyToDataTable() : null;

            DataTable mechanicalTableToExport = null;

            DataTable combinedTable = new DataTable();
            combinedTable.Columns.Add("RundownId", typeof(int));
            combinedTable.Columns.Add("Category4Label", typeof(string));
            combinedTable.Columns.Add("SeqId", typeof(int));
            combinedTable.Columns.Add("Step#", typeof(short));
            combinedTable.Columns.Add("FastenerNum", typeof(short));
            combinedTable.Columns.Add("Description", typeof(string));
            combinedTable.Columns.Add("TorqueUnits", typeof(string));
            combinedTable.Columns.Add("PeakTorque", typeof(double));
            combinedTable.Columns.Add("FinalAngle", typeof(double));
            combinedTable.Columns.Add("Timestamp", typeof(DateTime));
            combinedTable.Columns.Add("Good", typeof(bool));
            combinedTable.Columns.Add("TargetTorque", typeof(double));

            bool addedMechanicalRows = false;

            if (mechanicalTable != null)
            {
                for (short i = 1; i < App.RunSeqCtrl.Steps.Length; i++)
                {
                    var step = App.RunSeqCtrl.Steps[i];

                    short numberOfFastenersForStep = step.nFastenersReqd;
                    for (short j = 1; j <= numberOfFastenersForStep; j++)
                    {
                        DataTable filteredMechanicalTable = GetFilteredMechanicalTable(mechanicalTable, category4Label, step, j);

                        // Create a new DataTable with the desired schema
                        DataTable filteredMechanicalTableWithSchema = new DataTable();
                        foreach (DataColumn column in combinedTable.Columns)
                        {
                            string columnName = column.ColumnName;
                            Type columnType = column.DataType;
                            filteredMechanicalTableWithSchema.Columns.Add(columnName, columnType);
                        }

                        // Copy the data from filteredMechanicalTable to the new table
                        foreach (DataRow row in filteredMechanicalTable.Rows)
                        {
                            DataRow newRow = filteredMechanicalTableWithSchema.Rows.Add();
                            foreach (DataColumn column in filteredMechanicalTable.Columns)
                            {
                                newRow[column.ColumnName] = row[column.ColumnName];
                            }
                        }

                        // Merge the tables
                        combinedTable.Merge(filteredMechanicalTableWithSchema);
                    }
                }

                // Remove rows with empty or null SeqId values
                combinedTable = combinedTable.AsEnumerable()
                    .Where(row => !row.IsNull("SeqId") && !string.IsNullOrEmpty(row["SeqId"].ToString()))
                    .CopyToDataTable();

                DataView sortedView = combinedTable.DefaultView;
                sortedView.Sort = "SeqId, [Step#], FastenerNum";
                DataTable sortedTable = sortedView.ToTable();

                // Convert the sorted table to a list of RundownInfo objects
                List<RundownInfo> mechanicalTableQuery = sortedTable.AsEnumerable()
                    .Select(row => new RundownInfo
                    {
                        RundownId = row.Field<int>("RundownId"),
                        Category4Label = row.Field<string>("Category4Label"),
                        SeqId = row.Field<int>("SeqId"),
                        StepNumber = row.Field<short?>("Step#"),
                        FastenerNum = row.Field<short?>("FastenerNum"),
                        Barcode = row.Field<string>("Barcode"),
                        Description = row.Field<string>("Description"),
                        TorqueUnits = row.Field<string>("TorqueUnits"),
                        PeakTorque = row.Field<double?>("PeakTorque"),
                        FinalAngle = row.Field<double?>("FinalAngle"),
                        Timestamp = row.Field<DateTime?>("Timestamp"),
                        Good = row.Field<bool>("Good"),
                        TargetTorque = row.Field<double?>("TargetTorque"),
                        ToolSerialNum = row.Field<string>("ToolSerialNum"),
                    })
                    .ToList();

                if (mechanicalTableQuery.Count() > 0)
                    {
                        mechanicalTableToExport = new DataTable();
                        mechanicalTableToExport.Columns.Add("Fastener #");
                        mechanicalTableToExport.Columns.Add("Equipment / Gear Tag");
                        mechanicalTableToExport.Columns.Add("Description");
                        mechanicalTableToExport.Columns.Add("Time Stamp");
                        mechanicalTableToExport.Columns.Add("Peak / Final Torque (Actual)");
                        mechanicalTableToExport.Columns.Add("Final Angle");
                        mechanicalTableToExport.Columns.Add("Pass / Open");
                        mechanicalTableToExport.Columns.Add("Torque Units");
                        mechanicalTableToExport.Columns.Add("Target Torque");
                        foreach (var rundownRow in mechanicalTableQuery)
                        {
                            mechanicalTableToExport.Rows.Add(
                                rundownRow.Category4Label.Split('-')[rundownRow.Category4Label.Split('-').Length - 1],
                                rundownRow.FastenerNum,
                                rundownRow.Barcode,
                                rundownRow.Description,
                                rundownRow.Timestamp,
                                Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                rundownRow.FinalAngle,
                                rundownRow.Good ? "Pass" : "Open",
                                rundownRow.TorqueUnits,
                                rundownRow.TargetTorque,
                                rundownRow.ToolSerialNum
                            );
                        }
                        ws.Cell("A5").InsertTable(mechanicalTableToExport);
                        rngTitle = ws.Range("A5:K5");
                        rngTitle.Style.Font.Bold = true;
                        rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
                        addedMechanicalRows = true;
                    }
            }

            if (addedMechanicalRows)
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
            } else if (!addedMechanicalRows)
            {
                MessageBox.Show($"Could not find any rundown data for torque schedule {category4Label}.",
                                         "Rundown Export",
                                         MessageBoxButton.OK,
                                         MessageBoxImage.Warning);
            }
        }
        private DataTable GetFilteredMechanicalTable(DataTable mainTable, string category4Label, StepInfoType aStep, short defaultFastenerNumber)
        {
            DateTime defaultTimestamp = DateTime.Now;
            int defaultSequenceId = App.RunSeqCtrl.CurrSeqId;
            short defaultStepNumber = (short)aStep.Step_;
            string defaultStepUnits = aStep.TorqueUnits;
            string defaultDescription = aStep.Desc;
            double defaultTargetTorque = Convert.ToDouble(aStep.TargetTorque);

            DataTable filteredMechanicalTable = new DataTable();
            filteredMechanicalTable.Columns.Add("RundownId", typeof(int));
            filteredMechanicalTable.Columns.Add("Category4Label", typeof(string));
            filteredMechanicalTable.Columns.Add("SeqId", typeof(int));
            filteredMechanicalTable.Columns.Add("Step#", typeof(short));
            filteredMechanicalTable.Columns.Add("FastenerNum", typeof(short));
            filteredMechanicalTable.Columns.Add("Description", typeof(string));
            filteredMechanicalTable.Columns.Add("TorqueUnits", typeof(string));
            filteredMechanicalTable.Columns.Add("PeakTorque", typeof(double));
            filteredMechanicalTable.Columns.Add("FinalAngle", typeof(double));
            filteredMechanicalTable.Columns.Add("Timestamp", typeof(DateTime));
            filteredMechanicalTable.Columns.Add("Good", typeof(bool));
            filteredMechanicalTable.Columns.Add("TargetTorque", typeof(double));

            try
            {
                var fastenerRundownRecordsQuery = from rundown in mechanicalTable.AsEnumerable()
                                       where rundown.Field<string>("Category4Label") == category4Label
                                       && rundown.Field<int?>("SeqId") == defaultSequenceId
                                       && rundown.Field<short?>("Step#") == defaultStepNumber
                                       && rundown.Field<short?>("FastenerNum") == defaultFastenerNumber
                                       group rundown by new RundownInfo
                                       {
                                           SeqId = rundown.Field<int?>("SeqId"),
                                           StepNumber = rundown.Field<short?>("Step#"),
                                           FastenerNum = rundown.Field<short?>("FastenerNum"),
                                           Good = rundown.Field<bool>("Good")
                                       } into g
                                       orderby g.Key.SeqId,
                                       g.Key.StepNumber,
                                       g.Key.FastenerNum
                                       select new RundownInfo
                                       {
                                           RundownId = g.Max(p => p.Field<int?>("RundownId")) ?? 0,
                                           Category4Label = category4Label,
                                           SeqId = g.Key.SeqId ?? defaultSequenceId,
                                           StepNumber = g.Key.StepNumber ?? defaultStepNumber,
                                           FastenerNum = g.Key.FastenerNum ?? defaultFastenerNumber,
                                           Description = g.Key.Description ?? defaultDescription,
                                           Timestamp = g.Key.Timestamp ?? defaultTimestamp,
                                           TorqueUnits = g.Key.TorqueUnits ?? defaultStepUnits,
                                           PeakTorque = g.Key.PeakTorque ?? 0,
                                           FinalAngle = g.Key.FinalAngle ?? 0,
                                           Good = g.Key.Good,
                                           TargetTorque = g.Key.TargetTorque ?? defaultTargetTorque
                                       };

                var openRecordForFastenerQuery = from num in Enumerable.Range(defaultFastenerNumber, 1)
                                            select new RundownInfo
                                            {
                                                RundownId = 0,
                                                Category4Label = category4Label,
                                                SeqId = defaultSequenceId,
                                                StepNumber = defaultStepNumber,
                                                FastenerNum = defaultFastenerNumber,
                                                Description = defaultDescription,
                                                Timestamp = defaultTimestamp,
                                                TorqueUnits = defaultStepUnits,
                                                PeakTorque = 0,
                                                FinalAngle = 0,
                                                Good = false,
                                                TargetTorque = defaultTargetTorque
                                            } into missingFastener
                                            orderby missingFastener.SeqId,
                                            missingFastener.StepNumber,
                                            missingFastener.FastenerNum
                                            select missingFastener;

                var revisedQuery = fastenerRundownRecordsQuery;
                bool containsRundownData = true;

                if (fastenerRundownRecordsQuery.Count() == 0)
                {
                    revisedQuery = openRecordForFastenerQuery;
                    containsRundownData = false;
                }

                var finalQuery = revisedQuery
                .OrderByDescending(rundown => rundown.Timestamp)
                .Take(1)
                .ToList();

                if (containsRundownData)
                {
                    revisedQuery =
                        from groupedRundown in finalQuery.AsEnumerable()
                        join mechanicalRundown in mainTable.AsEnumerable() on new
                        {
                            SeqId = groupedRundown.SeqId,
                            StepNumber = groupedRundown.StepNumber,
                            FastenerNum = groupedRundown.FastenerNum
                        } equals new
                        {
                            SeqId = mechanicalRundown.Field<int?>("SeqId"),
                            StepNumber = mechanicalRundown.Field<short?>("Step#"),
                            FastenerNum = mechanicalRundown.Field<short?>("FastenerNum")
                        }
                        orderby groupedRundown.SeqId, groupedRundown.StepNumber, groupedRundown.FastenerNum
                        select new RundownInfo
                        {
                            RundownId = mechanicalRundown.Field<int?>("RundownId") ?? 0,
                            Category4Label = mechanicalRundown.Field<string>("Category4Label"),
                            SeqId = mechanicalRundown.Field<int?>("SeqId"),
                            StepNumber = mechanicalRundown.Field<short?>("Step#"),
                            FastenerNum = mechanicalRundown.Field<short?>("FastenerNum"),
                            Description = mechanicalRundown.Field<string>("Description"),
                            Timestamp = mechanicalRundown.Field<DateTime?>("Timestamp"),
                            TorqueUnits = mechanicalRundown.Field<string>("TorqueUnits"),
                            PeakTorque = mechanicalRundown.Field<double?>("PeakTorque") ?? 0,
                            FinalAngle = mechanicalRundown.Field<double?>("FinalAngle") ?? 0,
                            Good = mechanicalRundown.Field<bool>("Good"),
                            TargetTorque = mechanicalRundown.Field<double?>("TargetTorque")
                        };

                    finalQuery = revisedQuery
                    .OrderByDescending(rundown => rundown.Timestamp)
                    .Take(1)
                    .ToList();
                }

                foreach (var rundownRow in finalQuery)
                {
                    filteredMechanicalTable.Rows.Add(
                        rundownRow.RundownId,
                        rundownRow.Category4Label,
                        rundownRow.SeqId,
                        rundownRow.StepNumber,
                        rundownRow.FastenerNum,
                        rundownRow.Description,
                        rundownRow.TorqueUnits,
                        rundownRow.PeakTorque,
                        rundownRow.FinalAngle,
                        rundownRow.Timestamp,
                        rundownRow.Good,
                        rundownRow.TargetTorque
                    );
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it, display an error message)
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return filteredMechanicalTable;
        }

        // Custom class representing the rundown information
        public class RundownInfo
        {
            public int RundownId { get; set; }
            public int? SeqId { get; set; }
            public short? StepNumber { get; set; }
            public short? FastenerNum { get; set; }
            public DateTime? Timestamp { get; set; }
            public string Category4Label { get; set; }
            public string Description { get; set; }
            public string TorqueUnits { get; set; }
            public double? PeakTorque { get; set; }
            public double? FinalAngle { get; set; }
            public bool Good { get; set; }
            public double? TargetTorque { get; set; }
            public string Barcode { get; set; }
            public string ToolSerialNum { get; set; }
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
