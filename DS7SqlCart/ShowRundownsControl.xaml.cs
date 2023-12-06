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
            GenerateExcelDataTables(App.RunSeqCtrl.CurrBuild);
        }

        private void btnExportSequenceToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateExcelDataTables(cmbProgram.Text);
        }


        private void GenerateExcelDataTables(string sProgram)
        {
            int records = MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.RecordCount;

            XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Mechanical");

            ws.Cell("A1").Value = "Mechanical Torque Report Sheet";
            ws.Range("A1:I1").Row(1).Merge();
            var rngTitle = ws.Range("A1:I1");
            rngTitle.Style.Font.Bold = true;

            rngTitle = ws.Range("A2");
            ws.Cells("A2").Value = "Project / Building";
            rngTitle.Style.Font.Bold = true;

            ws.Cells("B2").Value = App.RunSeqCtrl.CurrBuild;
            rngTitle = ws.Range("B2");
            rngTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

            var tableRow = 4;

            if (sProgram != App.RunSeqCtrl.CurrBuild)
            {
                var rngSequenceTitle = ws.Range("A3");
                ws.Cells("A3").Value = "Torque Schedule";
                rngSequenceTitle.Style.Font.Bold = true;

                ws.Cells("B3").Value = cmbProgram.Text;
                rngSequenceTitle = ws.Range("B3");
                rngSequenceTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

                tableRow += 1;
            }

            string mechanical_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
            mechanicalTable = rundownsTable.Select(mechanical_query).Length > 0 ? rundownsTable.Select(mechanical_query).CopyToDataTable() : null;

            DataTable mechanicalTableToExport = null;

            bool addedMechanicalRows = false;

            DataTable combinedTable = new DataTable();
            combinedTable.Columns.Add("RundownId", typeof(int));
            combinedTable.Columns.Add("Category4Label", typeof(string));
            combinedTable.Columns.Add("SeqId", typeof(int));
            combinedTable.Columns.Add("StepId", typeof(int));
            combinedTable.Columns.Add("Step#", typeof(short));
            combinedTable.Columns.Add("FastenerNum", typeof(short));
            combinedTable.Columns.Add("Description", typeof(string));
            combinedTable.Columns.Add("TorqueUnits", typeof(string));
            combinedTable.Columns.Add("PeakTorque", typeof(double));
            combinedTable.Columns.Add("FinalAngle", typeof(double));
            combinedTable.Columns.Add("Timestamp", typeof(DateTime));
            combinedTable.Columns.Add("Good", typeof(bool));
            combinedTable.Columns.Add("TargetTorque", typeof(double));

            if (mechanicalTable != null)
            {
                List<string> category4LabelsForProgram = App.RunSeqCtrl.ExtractAreasFromSequences(sProgram);
                for (short k = 0; k < category4LabelsForProgram.Count; k++)
                {
                    StepInfoType[] steps = App.RunSeqCtrl.LinqBuildStepsAndReturnDataArray(App.RunSeqModel.SelectedBuildName, category4LabelsForProgram[k]);
                    steps = steps.Skip(1).ToArray();
                    combinedTable.Merge(GetFilteredMechanicalTableBySteps(mechanicalTable, category4LabelsForProgram[k], steps));
                }

                if (combinedTable.Rows.Count > 0)
                {
                    // Filter the rows based on the conditions
                    IEnumerable<DataRow> filteredRows = combinedTable.AsEnumerable()
                        .Where(row => !row.IsNull("SeqId") && !string.IsNullOrEmpty(row["SeqId"].ToString()));

                    // Check if any rows exist
                    if (filteredRows.Any())
                    {
                        // Convert the filtered rows to a new DataTable
                        combinedTable = filteredRows.CopyToDataTable();
                    }
                    else
                    {
                        // Handle the case when no rows satisfy the conditions
                        // For example, you can create a new empty DataTable
                        combinedTable = new DataTable();
                    }
                }
                else
                {
                    // Handle the case when combinedTable has no rows
                    // For example, you can create a new empty DataTable
                    combinedTable = new DataTable();
                }

                if (combinedTable.Rows.Count > 0)
                {
                    DataView sortedView = combinedTable.DefaultView;
                    sortedView.Sort = "SeqId, Category4Label, [Step#], FastenerNum";
                    DataTable sortedTable = sortedView.ToTable();

                    // Convert the sorted table to a list of RundownInfo objects
                    List<RundownInfo> mechanicalTableQuery = sortedTable.AsEnumerable()
                        .Select(row => new RundownInfo
                        {
                            RundownId = row.Field<int>("RundownId"),
                            Category4Label = row.Field<string>("Category4Label"),
                            SeqId = row.Field<int>("SeqId"),
                            StepId = row.Field<int>("StepId"),
                            StepNumber = row.Field<short?>("Step#"),
                            FastenerNum = row.Field<short?>("FastenerNum"),
                            Description = row.Field<string>("Description"),
                            TorqueUnits = row.Field<string>("TorqueUnits"),
                            PeakTorque = row.Field<double?>("PeakTorque"),
                            FinalAngle = row.Field<double?>("FinalAngle"),
                            Timestamp = row.Field<DateTime?>("Timestamp"),
                            Good = row.Field<bool>("Good"),
                            TargetTorque = row.Field<double?>("TargetTorque")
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
                            if (cmbStatus.Text == "All") {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    rundownRow.Good ? "Pass" : "Open",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            } else if (cmbStatus.Text == "Pass" && rundownRow.Good)
                            {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    "Pass",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            } else if (cmbStatus.Text == "Open" && !rundownRow.Good)
                            {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    "Open",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            }
                        }
                        ws.Cell($"A{tableRow}").InsertTable(mechanicalTableToExport);
                        rngTitle = ws.Range($"A{tableRow}:I{tableRow}");
                        rngTitle.Style.Font.Bold = true;
                        rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
                        addedMechanicalRows = true;
                    }
                }
            }

            if (addedMechanicalRows)
            {
                string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{(tableRow > 4 ? ReplaceInvalidChars(cmbProgram.Text) + "_" : "")}{(cmbStartDatePicker.SelectedDate ?? DateTime.MinValue).ToString("MM-dd-yyyy")}_{(cmbEndDatePicker.SelectedDate ?? DateTime.Now).ToString("MM-dd-yyyy")}_{cmbStatus.Text}.xlsx";
                try
                {
                    wb.SaveAs(rundownExcelFilePath);
                    MessageBox.Show($"Exported torque rundown data to {rundownExcelFilePath}.",
                                              "Rundown Export",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Information);
                } catch (System.IO.IOException)
                {
                    MessageBox.Show($"Could not export torque rundown data to {rundownExcelFilePath}. Please check if a file by that name is open in Excel.",
                                          "Rundown Export",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Error);
                }
            }
            else if (!addedMechanicalRows)
            {
                MessageBox.Show($"Could not find any torque rundown data for building {App.RunSeqModel.SelectedBuildName}{(tableRow > 4 ? ", schedule" + cmbProgram.Text : "")}.",
                                         "Rundown Export",
                                         MessageBoxButton.OK,
                                         MessageBoxImage.Warning);
            }
        }

        public string ReplaceInvalidChars(string filename)
        {
            return string.Join("_", filename.Split(System.IO.Path.GetInvalidFileNameChars()));
        }

        private void btnExportTorqueNumberToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateTorqueNumberExcelDataTables();
        }

        private void GenerateTorqueNumberExcelDataTables()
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

            DataTable combinedTable = new DataTable();
            combinedTable.Columns.Add("RundownId", typeof(int));
            combinedTable.Columns.Add("Category4Label", typeof(string));
            combinedTable.Columns.Add("SeqId", typeof(int));
            combinedTable.Columns.Add("StepId", typeof(int));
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

            var tupleList = new List<Tuple<DataTable, bool>>();

            bool containsRundownData = false;

            if (mechanicalTable != null)
            {
                for (short i = 1; i < App.RunSeqCtrl.Steps.Length; i++)
                {
                    StepInfoType step = App.RunSeqCtrl.Steps[i];

                    short numberOfFastenersForStep = step.nFastenersReqd;
                    for (short j = 1; j <= numberOfFastenersForStep; j++)
                    {
                        Tuple<DataTable, bool> filteredMechanicalTableTuple = GetFilteredMechanicalTable(mechanicalTable, category4Label, step, j);

                        if (filteredMechanicalTableTuple.Item2)
                        {
                            containsRundownData = filteredMechanicalTableTuple.Item2;
                        }

                        DataTable filteredMechanicalTable = filteredMechanicalTableTuple.Item1;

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
                sortedView.Sort = "SeqId, Category4Label, [Step#], FastenerNum";
                DataTable sortedTable = sortedView.ToTable();

                // Convert the sorted table to a list of RundownInfo objects
                List<RundownInfo> mechanicalTableQuery = sortedTable.AsEnumerable()
                    .Select(row => new RundownInfo
                    {
                        RundownId = row.Field<int>("RundownId"),
                        Category4Label = row.Field<string>("Category4Label"),
                        SeqId = row.Field<int>("SeqId"),
                        StepId = row.Field<int>("StepId"),
                        StepNumber = row.Field<short?>("Step#"),
                        FastenerNum = row.Field<short?>("FastenerNum"),
                        Description = row.Field<string>("Description"),
                        TorqueUnits = row.Field<string>("TorqueUnits"),
                        PeakTorque = row.Field<double?>("PeakTorque"),
                        FinalAngle = row.Field<double?>("FinalAngle"),
                        Timestamp = row.Field<DateTime?>("Timestamp"),
                        Good = row.Field<bool>("Good"),
                        TargetTorque = row.Field<double?>("TargetTorque"),
                    })
                    .ToList();

                if (mechanicalTableQuery.Count() > 0)
                    {
                        DataTable mechanicalTableToExport = new DataTable();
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
                            if (cmbStatus.Text == "All")
                            {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    rundownRow.Good ? "Pass" : "Open",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            }
                            else if (cmbStatus.Text == "Pass" && rundownRow.Good)
                            {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    "Pass",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            }
                            else if (cmbStatus.Text == "Open" && !rundownRow.Good)
                            {
                                mechanicalTableToExport.Rows.Add(
                                    rundownRow.FastenerNum,
                                    rundownRow.Category4Label,
                                    rundownRow.Description,
                                    rundownRow.Timestamp,
                                    Math.Round(rundownRow.PeakTorque ?? 0, 2),
                                    rundownRow.FinalAngle,
                                    "Open",
                                    rundownRow.TorqueUnits,
                                    rundownRow.TargetTorque
                                );
                            }
                    }
                    ws.Cell("A5").InsertTable(mechanicalTableToExport);
                    rngTitle = ws.Range("A5:I5");
                    rngTitle.Style.Font.Bold = true;
                    rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;

                        addedMechanicalRows = true;
                    }
            }

            if (!containsRundownData)
            {
                addedMechanicalRows = false;
            }

            if (addedMechanicalRows)
            {
                string regexSearch = new string(System.IO.Path.GetInvalidFileNameChars()) + new string(System.IO.Path.GetInvalidFileNameChars());
                System.Text.RegularExpressions.Regex r = new System.Text.RegularExpressions.Regex(string.Format("[{0}]", System.Text.RegularExpressions.Regex.Escape(regexSearch)));
                string modifiedCategory4Label = category4Label;
                modifiedCategory4Label = r.Replace(modifiedCategory4Label, "");

                string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{DateTime.Now.ToString("MM-dd-yyyy_HH-mm-ss")}_{ReplaceInvalidChars(cmbProgram.Text)}_{modifiedCategory4Label}_{cmbStatus.Text}.xlsx";
                try
                {
                    wb.SaveAs(rundownExcelFilePath);
                    MessageBox.Show($"Exported torque rundown data to {rundownExcelFilePath}.",
                                              "Rundown Export",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Information);
                }
                catch (System.IO.IOException)
                {
                    MessageBox.Show($"Could not export torque rundown data to {rundownExcelFilePath}. Please check if a file by that name is open in Excel.",
                                          "Rundown Export",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Error);
                }
            }
            else if (!addedMechanicalRows)
            {
                MessageBox.Show($"Could not find any final torque rundown data for torque number {category4Label}.",
                                         "Rundown Export",
                                         MessageBoxButton.OK,
                                         MessageBoxImage.Warning);
            }
        }

        private DataTable GetFilteredMechanicalTableBySteps(DataTable mainTable, string category4Label, StepInfoType[] aSteps)
        {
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

            var tupleList = new List<Tuple<DataTable, bool>>();

            bool containsRundownData = cmbStatus.Text == "Open" || cmbStatus.Text == "All";

            foreach (StepInfoType aStep in aSteps)
            {
                if (aStep.Desc.Contains("FinalTrq"))
                {
                    tupleList.Add(GetFilteredMechanicalTableByStep(mainTable, category4Label, aStep, aStep.nFastenersReqd));
                    if (tupleList.LastOrDefault().Item2)
                    {
                        containsRundownData = tupleList.LastOrDefault().Item2;
                    }
                    filteredMechanicalTable.Merge(tupleList.LastOrDefault().Item1);
                }
            }

            if (!containsRundownData)
            {
                filteredMechanicalTable = new DataTable();
            }

            return filteredMechanicalTable;
        }

        private Tuple<DataTable, bool> GetFilteredMechanicalTableByStep(DataTable mainTable, string category4Label, StepInfoType aStep, short fastenerNumberCount)
        {
            DateTime startDate = cmbStartDatePicker.SelectedDate ?? DateTime.MinValue;
            DateTime endDate = cmbEndDatePicker.SelectedDate?.Date.Add(new TimeSpan(23, 59, 59)) ?? DateTime.Now;
            int defaultSequenceId = App.RunSeqCtrl.CurrSeqId;
            short defaultStepNumber = (short)aStep.Step_;
            int defaultStepId = aStep.StepId;
            string defaultStepUnits = aStep.TorqueUnits;
            string defaultDescription = aStep.Desc;
            double defaultTargetTorque = Convert.ToDouble(aStep.TargetTorque);

            DataTable filteredMechanicalTable = new DataTable();
            filteredMechanicalTable.Columns.Add("RundownId", typeof(int));
            filteredMechanicalTable.Columns.Add("Category4Label", typeof(string));
            filteredMechanicalTable.Columns.Add("SeqId", typeof(int));
            filteredMechanicalTable.Columns.Add("StepId", typeof(int));
            filteredMechanicalTable.Columns.Add("Step#", typeof(short));
            filteredMechanicalTable.Columns.Add("FastenerNum", typeof(short));
            filteredMechanicalTable.Columns.Add("Description", typeof(string));
            filteredMechanicalTable.Columns.Add("TorqueUnits", typeof(string));
            filteredMechanicalTable.Columns.Add("PeakTorque", typeof(double));
            filteredMechanicalTable.Columns.Add("FinalAngle", typeof(double));
            filteredMechanicalTable.Columns.Add("Timestamp", typeof(DateTime));
            filteredMechanicalTable.Columns.Add("Good", typeof(bool));
            filteredMechanicalTable.Columns.Add("TargetTorque", typeof(double));

            IEnumerable<short> fastenerNumbers = Enumerable.Range(1, fastenerNumberCount).Select(i => (short)i).ToList();

            bool containsRundownData = cmbStatus.Text == "Open" || cmbStatus.Text == "All";

            try
            {
                IEnumerable<RundownInfo> fastenerRundownRecordsQuery = from rundown in mainTable.AsEnumerable()
                                  where rundown.Field<string>("Category4Label") == category4Label
                                  && rundown.Field<int?>("StepId") == defaultStepId
                                  && fastenerNumbers.Contains(rundown.Field<short?>("FastenerNum") ?? 0)
                                  && rundown.Field<bool>("Good")
                                  && rundown.Field<string>("Description").Contains("FinalTrq")
                                  group rundown by rundown.Field<short?>("FastenerNum") into g
                                  let latestRecord = g.OrderByDescending(r => r.Field<DateTime?>("Timestamp")).First()
                                  select new RundownInfo
                                  {
                                      RundownId = latestRecord.Field<int?>("RundownId") ?? 0,
                                      Category4Label = category4Label,
                                      SeqId = latestRecord.Field<int?>("SeqId") ?? defaultSequenceId,
                                      StepId = latestRecord.Field<int?>("StepId") ?? defaultStepId,
                                      StepNumber = latestRecord.Field<short?>("Step#") ?? defaultStepNumber,
                                      FastenerNum = latestRecord.Field<short?>("FastenerNum") ?? fastenerNumberCount,
                                      Description = latestRecord.Field<string>("Description") ?? defaultDescription,
                                      Timestamp = latestRecord.Field<DateTime?>("Timestamp") ?? endDate,
                                      TorqueUnits = latestRecord.Field<string>("TorqueUnits") ?? defaultStepUnits,
                                      PeakTorque = latestRecord.Field<double?>("PeakTorque") ?? 0,
                                      FinalAngle = latestRecord.Field<double?>("FinalAngle") ?? 0,
                                      Good = latestRecord.Field<bool>("Good"),
                                      TargetTorque = latestRecord.Field<double?>("TargetTorque") ?? defaultTargetTorque
                                  };

                IEnumerable<short> openFastenerNumbers = fastenerNumbers.Skip(fastenerRundownRecordsQuery.Count());

                IOrderedEnumerable<RundownInfo> openRecordForFastenerQuery = from num in openFastenerNumbers
                                                                             select new RundownInfo
                                                 {
                                                     RundownId = 0,
                                                     Category4Label = category4Label,
                                                     SeqId = defaultSequenceId,
                                                     StepId = defaultStepId,
                                                     StepNumber = defaultStepNumber,
                                                     FastenerNum = num,
                                                     Description = defaultDescription,
                                                     Timestamp = endDate,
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

                IEnumerable<RundownInfo> combinedQuery = fastenerRundownRecordsQuery.Union(openRecordForFastenerQuery)
                                               .GroupBy(r => r.FastenerNum)
                                               .Select(g => g.First());

                containsRundownData = fastenerRundownRecordsQuery.Count() > 0;

                foreach (RundownInfo rundownRow in combinedQuery)
                {
                    if (rundownRow.Timestamp >= startDate && rundownRow.Timestamp <= endDate)
                    {
                        filteredMechanicalTable.Rows.Add(
                            rundownRow.RundownId,
                            rundownRow.Category4Label,
                            rundownRow.SeqId,
                            rundownRow.StepId,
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
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it, display an error message)
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return Tuple.Create(filteredMechanicalTable, containsRundownData);
        }
        private Tuple<DataTable, bool> GetFilteredMechanicalTable(DataTable mainTable, string category4Label, StepInfoType aStep, short defaultFastenerNumber)
        {
            DateTime defaultTimestamp = DateTime.Now;
            int defaultSequenceId = App.RunSeqCtrl.CurrSeqId;
            int defaultStepId = aStep.StepId;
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

            if (!defaultDescription.Contains("FinalTrq"))
            {
                return new Tuple<DataTable, bool>(filteredMechanicalTable, false);
            }

            bool containsRundownData = cmbStatus.Text == "Open";

            try
            {
                var fastenerRundownRecordsQuery = from rundown in mechanicalTable.AsEnumerable()
                                       where rundown.Field<string>("Category4Label") == category4Label
                                       && rundown.Field<int?>("StepId") == defaultStepId
                                       && rundown.Field<short?>("FastenerNum") == defaultFastenerNumber
                                       && defaultDescription.Contains("FinalTrq")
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

                if (fastenerRundownRecordsQuery.Count() == 0)
                {
                    revisedQuery = openRecordForFastenerQuery;
                    containsRundownData = false;
                }

                containsRundownData = fastenerRundownRecordsQuery.Count() > 0;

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
                            StepId = mechanicalRundown.Field<int?>("StepId"),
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
                        rundownRow.StepId,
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

            return new Tuple<DataTable, bool>(filteredMechanicalTable, containsRundownData);
        }

        // Custom class representing the rundown information
        public class RundownInfo
        {
            public int RundownId { get; set; }
            public int? SeqId { get; set; }
            public int? StepId { get; set; }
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

            var obj = Task.Run(() =>
            {
                Dispatcher.Invoke((Action)delegate () {
                    App.RunSeqCtrl.OnSequencesSelectedIndexChanged();
                });
            });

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
