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
using System.Configuration;
using System.Data.OleDb;
using System.IO;
using System.Data.SqlClient;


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
        DataTable electricalTable = null;
        bool firstTorqueScheduleRefresh = true;

        string buildingLabel = "";
        string category4Label = "";

        List<string> torqueScheduleComboboxValues = new List<string>();
        List<string> torqueNumberComboboxValues = new List<string>();


        public ShowRundownsControl()
        {
            InitializeComponent();

            rundownsTable = App.RunSeqModel.RundownsTable;
            DataContext = App.RunSeqModel;
            buildingLabel = App.RunSeqCtrl.cmbProgram.Text;
            category4Label = App.RunSeqCtrl.CurrSeqCat4;
        }

        private void RefreshDataTable()
        {
            //try
            //{
                if (firstTorqueScheduleRefresh)
                {
                    refreshTorqueScheduleValues();
                    firstTorqueScheduleRefresh = false;
                }

                LoadData();

            //}
            //catch (Exception ex)
            //{
            //    string errmsg = "frmShowRundowns: RefreshDataTable: Failed to Requery RundownsDisplayCtl3." + Constants.vbCrLf + ex.Message;
            //    DisplayErrorMessage(ref errmsg);
            //}
        }

        private void refreshTorqueScheduleValues()
        {
            // Clear existing values
            torqueScheduleComboboxValues.Clear();

            string connectionString = App.RunSeqCtrl.GetRundownsConnectionString();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Barcode FROM [Rundowns]"; // Update with your table name

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        HashSet<string> uniqueTransformedBarcodes = new HashSet<string>();

                        while (reader.Read())
                        {
                            string barcode = reader["Barcode"].ToString();
                            if (!string.IsNullOrEmpty(barcode))
                            {
                                string[] parts = barcode.Split('_');
                                string transformedBarcode = parts.Length > 1 ? parts[0] + ", " + parts[1] : barcode;
                                uniqueTransformedBarcodes.Add(transformedBarcode);
                            }
                        }

                        torqueScheduleComboboxValues.AddRange(uniqueTransformedBarcodes);
                    }
                }
            }

            torqueScheduleComboboxValues.Insert(0, "All");

            // Optionally, you can update the ComboBox with these values
            cmbProgramShow.ItemsSource = torqueScheduleComboboxValues;
            refreshTorqueNumberValues();
        }

        private void refreshTorqueNumberValues()
        {
            // Clear existing values
            torqueNumberComboboxValues.Clear();

            string connectionString = App.RunSeqCtrl.GetRundownsConnectionString();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();

                string selectedBarcode = cmbProgramShow.SelectedItem?.ToString().Replace(", ", "_");
                StringBuilder queryBuilder = new StringBuilder("SELECT DISTINCT Category4Label FROM [Rundowns] WHERE 1=1 ");

                if (!string.IsNullOrEmpty(selectedBarcode) && selectedBarcode != "All")
                {
                    queryBuilder.Append($"AND Barcode LIKE '{selectedBarcode}%' ");
                }

                string query = queryBuilder.ToString();

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    using (OleDbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string category4Label = reader["Category4Label"].ToString();
                            if (!string.IsNullOrEmpty(category4Label))
                            {
                                torqueNumberComboboxValues.Add(category4Label);
                            }
                        }
                    }
                }
            }

            torqueNumberComboboxValues.Insert(0, "All");

            // Update the ComboBox with these values
            cmbAssemblyStationsShow.ItemsSource = null; // This line can be necessary to refresh the binding
            cmbAssemblyStationsShow.ItemsSource = torqueNumberComboboxValues;
            cmbAssemblyStationsShow.SelectedIndex = 0; // Optional: set the selected index to the first item
        }

        void LoadData()
        {
            string rundownsConnectionString = App.RunSeqCtrl.GetRundownsConnectionString();
            string sequencesConnectionString = App.RunSeqCtrl.GetSequencesConnectionString();

            DateTime? startDate = cmbStartDatePicker.SelectedDate;
            DateTime? endDate = cmbEndDatePicker.SelectedDate?.Date.Add(new TimeSpan(23, 59, 59));
            string torqueSchedule = cmbProgramShow.SelectedItem?.ToString().Replace(", ", "_");
            string torqueNumber = cmbAssemblyStationsShow.SelectedItem?.ToString();
            string status = cmbStatus.Text;

            DataTable rundownsData = new DataTable();
            using (OleDbConnection connection = new OleDbConnection(rundownsConnectionString))
            {
                connection.Open();
                using (OleDbDataAdapter adapter = new OleDbDataAdapter("SELECT * FROM [Rundowns]", connection))
                {
                    adapter.Fill(rundownsData);
                }
            }

            using (SqlConnection seqConnection = new SqlConnection(sequencesConnectionString))
            {
                seqConnection.Open();
                using (SqlCommand command = new SqlCommand("SELECT * FROM [Sequences]", seqConnection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    var sequencesData = new DataTable();
                    sequencesData.Load(reader);

                    var joinedData = from sequence in sequencesData.AsEnumerable()
                                     join rundown in rundownsData.AsEnumerable()
                                     on sequence.Field<string>("Category3Label") equals rundown.Field<string>("Barcode")
                                     select new
                                     {
                                         Rundown = rundown,
                                         Sequence = sequence
                                     };

                    var latestRundowns = joinedData
                        .GroupBy(j =>
                        {
                            string barcode = j.Rundown.Field<string>("Barcode");
                            int seqId = j.Rundown.Field<int>("SeqId");
                            int stepNumber = j.Rundown.Field<short>("Step#");
                            int stepID = j.Rundown.Field<int>("StepID");
                            int fastenerNum = j.Rundown.Field<short>("FastenerNum");
                            return new { Barcode = barcode, SeqId = seqId, StepNumber = stepNumber, StepID = stepID, FastenerNum = fastenerNum };
                        })
                        .Select(subGroup => subGroup.OrderByDescending(r => r.Rundown.Field<DateTime>("Timestamp"))
                                                    .First());

                    var filteredData = latestRundowns
                        .GroupBy(j => j.Rundown.Field<string>("Barcode"))
                        .Where(g =>
                        {
                            // Filtering based on status
                            if (status == "All")
                                return true;

                            if (status == "Pass")
                                return g.All(r => r.Rundown.Field<bool>("Good"));

                            if (status == "Open")
                                return g.Any(r => !r.Rundown.Field<bool>("Good"));

                            return false; // No match for the filter
                        })
                        .Where(g => // Additional filtering based on start and end date
                        {
                            var latestRundownTimestamp = g.Max(r => r.Rundown.Field<DateTime>("Timestamp"));

                            // Case when both start and end dates are specified
                            if (startDate != null && endDate != null)
                            {
                                return latestRundownTimestamp >= startDate.Value && latestRundownTimestamp <= endDate.Value;
                            }

                            // Case when only start date is specified
                            if (startDate != null && endDate == null)
                            {
                                return latestRundownTimestamp >= startDate.Value;
                            }

                            // Case when only end date is specified
                            if (endDate != null && startDate == null)
                            {
                                return latestRundownTimestamp <= endDate.Value;
                            }

                            return true; // No timestamp filtering
                        })
                        .SelectMany(g => g);

                    rundownsTable.Clear();

                    // Define the columns for rundownsTable based on a sample Rundown DataRow, but only if there are no columns already defined.
                    if (rundownsData.Rows.Count > 0 && rundownsTable.Columns.Count == 0)
                    {
                        DataRow sampleRundown = rundownsData.Rows[0];

                        // Define the columns for rundownsTable.
                        foreach (DataColumn col in sampleRundown.Table.Columns)
                        {
                            rundownsTable.Columns.Add(col.ColumnName, col.DataType);
                        }
                    }

                    // Apply additional filters and populate the final table.
                    foreach (var row in filteredData)
                    {
                        if (torqueSchedule != null && torqueSchedule != "All" && !row.Rundown.Field<string>("Barcode").StartsWith(torqueSchedule))
                            continue;

                        if (torqueNumber != null && torqueNumber != "All" && row.Rundown.Field<string>("Category4Label") != torqueNumber)
                            continue;

                        // Create a new row for the rundownsTable.
                        DataRow newRow = rundownsTable.NewRow();

                        // Iterate over the columns in rundownsData and add the corresponding values from the Rundown DataRow.
                        foreach (DataColumn col in rundownsTable.Columns)
                        {
                            newRow[col.ColumnName] = row.Rundown[col.ColumnName];
                        }

                        // Add the newly created row to the rundownsTable.
                        rundownsTable.Rows.Add(newRow);
                    }

                    rundownsTable.Rows.Add(rundownsTable.NewRow());
                }
            }
        }


        private void btnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            GenerateExcelDataTables();
        }

        private void GenerateExcelDataTables()
        {
            if (rundownsTable.Rows.Count < 2)
            {
                MessageBox.Show($"Could not find any rundown data for torque schedule {category4Label}.",
                                "Rundown Export",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            XLWorkbook wb = new XLWorkbook();

            var ws = wb.Worksheets.Add("Electrical");

            ws.Cell("A1").Value = "Electrical Torque Report Sheet";
            ws.Range("A1:I1").Row(1).Merge();
            var rngTitle = ws.Range("A1:I1");
            rngTitle.Style.Font.Bold = true;

            ws.Cells("A2").Value = "Project / Building";
            ws.Cells("B2").Value = cmbProgramShow.Text;
            ws.Range("B2").Style.Fill.BackgroundColor = XLColor.Yellow;

            ws.Cells("A3").Value = "Torque Number";
            ws.Cells("B3").Value = cmbAssemblyStationsShow.Text;
            ws.Range("B3").Style.Fill.BackgroundColor = XLColor.Yellow;

            ws.Cells("A4").Value = "Status";
            ws.Cells("B4").Value = cmbStatus.Text;
            ws.Range("B4").Style.Fill.BackgroundColor = XLColor.Yellow;

            DataTable electricalTableToExport = new DataTable();
            electricalTableToExport.Columns.Add("Fastener #");
            electricalTableToExport.Columns.Add("Equipment / Gear Tag");
            electricalTableToExport.Columns.Add("Description");
            electricalTableToExport.Columns.Add("Time Stamp");
            electricalTableToExport.Columns.Add("Peak / Final Torque (Actual)");
            electricalTableToExport.Columns.Add("Final Angle");
            electricalTableToExport.Columns.Add("Pass / Open");
            electricalTableToExport.Columns.Add("Torque Units");
            electricalTableToExport.Columns.Add("Target Torque");


            for (int i = 0; i < rundownsTable.Rows.Count - 1; i++)
            {
                DataRow row = rundownsTable.Rows[i];
                object peakTorqueObj = row["PeakTorque"];
                double peakTorque = peakTorqueObj != DBNull.Value ? Convert.ToDouble(peakTorqueObj) : 0;

                object finalAngleObj = row["FinalAngle"];
                object targetTorqueObj = row["TargetTorque"];
                object goodObj = row["Good"];

                electricalTableToExport.Rows.Add(
                    row["FastenerNum"],
                    row["Category4Label"],
                    row["Description"],
                    row["Timestamp"],
                    Math.Round(peakTorque, 2),
                    finalAngleObj != DBNull.Value ? finalAngleObj : null,
                    goodObj != DBNull.Value && Convert.ToBoolean(goodObj) ? "Pass" : "Open",
                    row["TorqueUnits"],
                    targetTorqueObj != DBNull.Value ? targetTorqueObj : null
                );
            }
            ws.Cell("A6").InsertTable(electricalTableToExport);
            rngTitle = ws.Range("A6:I6");
            rngTitle.Style.Font.Bold = true;
            // rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
            ws.Columns("A:I").AdjustToContents();

            string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{(cmbStartDatePicker.SelectedDate ?? DateTime.MinValue).ToString("dd-MM-yyyy")}_{DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}.xlsx";
            try
            {
                wb.SaveAs(rundownExcelFilePath);
                MessageBox.Show($"Exported rundown data to {rundownExcelFilePath}.",
                                "Rundown Export",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Error saving Rundown Export.\n\n{ex.Message}",
                                "Rundown Export",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }


        //private void btnExportSequenceToExcel_Click(object sender, RoutedEventArgs e)
        //{
        //    GenerateSequenceExcelDataTables();
        //}

        //private void GenerateSequenceExcelDataTables()
        //{
        //    int records = MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.RecordCount;

        //    XLWorkbook wb = new XLWorkbook();
        //    string electrical_query = "(SeqId IS NOT NULL) OR (LEN(SeqId) > 0)";
        //    electricalTable = rundownsTable.Select(electrical_query).Length > 0 ? rundownsTable.Select(electrical_query).CopyToDataTable() : null;

        //    var ws = wb.Worksheets.Add("Electrical");

        //    ws.Cell("A1").Value = "Electrical Torque Report Sheet";
        //    ws.Range("A1:I1").Row(1).Merge();
        //    var rngTitle = ws.Range("A1:I1");
        //    rngTitle.Style.Font.Bold = true;

        //    rngTitle = ws.Range("A2");
        //    ws.Cells("A2").Value = "Project / Building";
        //    rngTitle.Style.Font.Bold = true;

        //    rngTitle = ws.Range("A3");
        //    ws.Cells("A3").Value = "Equipment / System";
        //    rngTitle.Style.Font.Bold = true;

        //    ws.Cells("B2").Value = cmbProgramShow.Text;
        //    ws.Cells("B3").Value = cmbAssemblyStationsShow.Text;
        //    rngTitle = ws.Range("B2:B3");
        //    rngTitle.Style.Fill.BackgroundColor = XLColor.Yellow;

        //    DataTable electricalTableToExport = null;

        //    bool addedElectricalRows = false;

        //    DataTable combinedTable = new DataTable();
        //    combinedTable.Columns.Add("RundownId", typeof(int));
        //    combinedTable.Columns.Add("Category4Label", typeof(string));
        //    combinedTable.Columns.Add("SeqId", typeof(int));
        //    combinedTable.Columns.Add("Step#", typeof(short));
        //    combinedTable.Columns.Add("FastenerNum", typeof(short));
        //    combinedTable.Columns.Add("Description", typeof(string));
        //    combinedTable.Columns.Add("TorqueUnits", typeof(string));
        //    combinedTable.Columns.Add("PeakTorque", typeof(double));
        //    combinedTable.Columns.Add("FinalAngle", typeof(double));
        //    combinedTable.Columns.Add("Timestamp", typeof(DateTime));
        //    combinedTable.Columns.Add("Good", typeof(bool));
        //    combinedTable.Columns.Add("TargetTorque", typeof(double));

        //    if (electricalTable != null)
        //    {
        //        for (short i = 1; i < App.RunSeqCtrl.Steps.Length; i++)
        //        {
        //            var step = App.RunSeqCtrl.Steps[i];
        //            short numberOfFastenersForStep = step.nFastenersReqd;
        //            for (short j = 1; j <= numberOfFastenersForStep; j++)
        //            {
        //                DataTable filteredElectricalTable = GetFilteredElectricalTable(electricalTable, category4Label, step, j);

        //                // Create a new DataTable with the desired schema
        //                DataTable filteredElectricalTableWithSchema = new DataTable();
        //                foreach (DataColumn column in combinedTable.Columns)
        //                {
        //                    string columnName = column.ColumnName;
        //                    Type columnType = column.DataType;
        //                    filteredElectricalTableWithSchema.Columns.Add(columnName, columnType);
        //                }

        //                // Copy the data from filteredElectricalTable to the new table
        //                foreach (DataRow row in filteredElectricalTable.Rows)
        //                {
        //                    DataRow newRow = filteredElectricalTableWithSchema.Rows.Add();
        //                    foreach (DataColumn column in filteredElectricalTable.Columns)
        //                    {
        //                        newRow[column.ColumnName] = row[column.ColumnName];
        //                    }
        //                }

        //                // Merge the tables
        //                combinedTable.Merge(filteredElectricalTableWithSchema);
        //            }
        //        }

        //        // Remove rows with empty or null SeqId values
        //        combinedTable = combinedTable.AsEnumerable()
        //            .Where(row => !row.IsNull("SeqId") && !string.IsNullOrEmpty(row["SeqId"].ToString()))
        //            .CopyToDataTable();

        //        DataView sortedView = combinedTable.DefaultView;
        //        sortedView.Sort = "SeqId, [Step#], FastenerNum";
        //        DataTable sortedTable = sortedView.ToTable();

        //        // Convert the sorted table to a list of RundownInfo objects
        //        List<RundownInfo> electricalTableQuery = sortedTable.AsEnumerable()
        //            .Select(row => new RundownInfo
        //            {
        //                RundownId = row.Field<int>("RundownId"),
        //                Category4Label = row.Field<string>("Category4Label"),
        //                SeqId = row.Field<int>("SeqId"),
        //                StepNumber = row.Field<short?>("Step#"),
        //                FastenerNum = row.Field<short?>("FastenerNum"),
        //                Description = row.Field<string>("Description"),
        //                TorqueUnits = row.Field<string>("TorqueUnits"),
        //                PeakTorque = row.Field<double?>("PeakTorque"),
        //                FinalAngle = row.Field<double?>("FinalAngle"),
        //                Timestamp = row.Field<DateTime?>("Timestamp"),
        //                Good = row.Field<bool>("Good"),
        //                TargetTorque = row.Field<double?>("TargetTorque")
        //            })
        //            .ToList();

        //        if (electricalTableQuery.Count() > 0)
        //            {
        //                electricalTableToExport = new DataTable();
        //                electricalTableToExport.Columns.Add("Fastener #");
        //                electricalTableToExport.Columns.Add("Equipment / Gear Tag");
        //                electricalTableToExport.Columns.Add("Description");
        //                electricalTableToExport.Columns.Add("Time Stamp");
        //                electricalTableToExport.Columns.Add("Peak / Final Torque (Actual)");
        //                electricalTableToExport.Columns.Add("Final Angle");
        //                electricalTableToExport.Columns.Add("Pass / Open");
        //                electricalTableToExport.Columns.Add("Torque Units");
        //                electricalTableToExport.Columns.Add("Target Torque");
        //                foreach (var rundownRow in electricalTableQuery)
        //                {
        //                    electricalTableToExport.Rows.Add(
        //                        rundownRow.FastenerNum,
        //                        rundownRow.Category4Label,
        //                        rundownRow.Description,
        //                        rundownRow.Timestamp,
        //                        Math.Round(rundownRow.PeakTorque ?? 0, 2),
        //                        rundownRow.FinalAngle,
        //                        rundownRow.Good ? "Pass" : "Open",
        //                        rundownRow.TorqueUnits,
        //                        rundownRow.TargetTorque
        //                    );
        //                }
        //                ws.Cell("A5").InsertTable(electricalTableToExport);
        //                rngTitle = ws.Range("A5:I5");
        //                rngTitle.Style.Font.Bold = true;
        //                rngTitle.Style.Fill.BackgroundColor = XLColor.Cyan;
        //                addedElectricalRows = true;
        //            }
        //    }

        //    if (addedElectricalRows)
        //    {
        //        string regexSearch = new string(System.IO.Path.GetInvalidFileNameChars()) + new string(System.IO.Path.GetInvalidFileNameChars());
        //        System.Text.RegularExpressions.Regex r = new System.Text.RegularExpressions.Regex(string.Format("[{0}]", System.Text.RegularExpressions.Regex.Escape(regexSearch)));
        //        string modifiedCategory4Label = category4Label;
        //        modifiedCategory4Label = r.Replace(modifiedCategory4Label, "");

        //        string rundownExcelFilePath = $"{new KnownFolder(KnownFolderType.Downloads).Path}\\RundownData_{DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss")}_{modifiedCategory4Label}.xlsx";
        //        wb.SaveAs(rundownExcelFilePath);
        //        MessageBox.Show($"Exported rundown data to {rundownExcelFilePath}.",
        //                                  "Rundown Export",
        //                                  MessageBoxButton.OK,
        //                                  MessageBoxImage.Information);
        //    } else if (!addedElectricalRows)
        //    {
        //        MessageBox.Show($"Could not find any rundown data for torque schedule {category4Label}.",
        //                                 "Rundown Export",
        //                                 MessageBoxButton.OK,
        //                                 MessageBoxImage.Warning);
        //    }
        //}

        //private DataTable GetFilteredElectricalTableBySteps(DataTable mainTable, string category4Label, StepInfoType[] aSteps)
        //{
        //    DataTable filteredElectricalTable = new DataTable();
        //    filteredElectricalTable.Columns.Add("RundownId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Category4Label", typeof(string));
        //    filteredElectricalTable.Columns.Add("SeqId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Step#", typeof(short));
        //    filteredElectricalTable.Columns.Add("FastenerNum", typeof(short));
        //    filteredElectricalTable.Columns.Add("Description", typeof(string));
        //    filteredElectricalTable.Columns.Add("TorqueUnits", typeof(string));
        //    filteredElectricalTable.Columns.Add("PeakTorque", typeof(double));
        //    filteredElectricalTable.Columns.Add("FinalAngle", typeof(double));
        //    filteredElectricalTable.Columns.Add("Timestamp", typeof(DateTime));
        //    filteredElectricalTable.Columns.Add("Good", typeof(bool));
        //    filteredElectricalTable.Columns.Add("TargetTorque", typeof(double));

        //    var tupleList = new List<Tuple<DataTable, bool>>();

        //    bool containsRundownData = false;

        //    foreach (StepInfoType aStep in aSteps)
        //    {
        //        tupleList.Add(GetFilteredElectricalTableByStep(mainTable, category4Label, aStep, aStep.nFastenersReqd));
        //        containsRundownData = tupleList.LastOrDefault().Item2;
        //        filteredElectricalTable.Merge(tupleList.LastOrDefault().Item1);
        //    }

        //    if (!containsRundownData)
        //    {
        //        filteredElectricalTable = new DataTable();
        //    }

        //    return filteredElectricalTable;
        //}

        //private Tuple<DataTable, bool> GetFilteredElectricalTableByStep(DataTable mainTable, string category4Label, StepInfoType aStep, short fastenerNumberCount)
        //{
        //    DateTime startDate = cmbStartDatePicker.SelectedDate ?? DateTime.MinValue;
        //    DateTime endDate = DateTime.Now;
        //    int defaultSequenceId = App.RunSeqCtrl.CurrSeqId;
        //    short defaultStepNumber = (short)aStep.Step_;
        //    string defaultStepUnits = aStep.TorqueUnits;
        //    string defaultDescription = aStep.Desc;
        //    double defaultTargetTorque = Convert.ToDouble(aStep.TargetTorque);

        //    DataTable filteredElectricalTable = new DataTable();
        //    filteredElectricalTable.Columns.Add("RundownId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Category4Label", typeof(string));
        //    filteredElectricalTable.Columns.Add("SeqId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Step#", typeof(short));
        //    filteredElectricalTable.Columns.Add("FastenerNum", typeof(short));
        //    filteredElectricalTable.Columns.Add("Description", typeof(string));
        //    filteredElectricalTable.Columns.Add("TorqueUnits", typeof(string));
        //    filteredElectricalTable.Columns.Add("PeakTorque", typeof(double));
        //    filteredElectricalTable.Columns.Add("FinalAngle", typeof(double));
        //    filteredElectricalTable.Columns.Add("Timestamp", typeof(DateTime));
        //    filteredElectricalTable.Columns.Add("Good", typeof(bool));
        //    filteredElectricalTable.Columns.Add("TargetTorque", typeof(double));

        //    var fastenerNumbers = Enumerable.Range(1, fastenerNumberCount).Select(i => (short)i).ToList();

        //    bool containsRundownData = false;

        //    try
        //    {
        //        var fastenerRundownRecordsQuery = from rundown in mainTable.AsEnumerable()
        //                          where rundown.Field<string>("Category4Label") == category4Label
        //                          && rundown.Field<short?>("Step#") == defaultStepNumber
        //                          && fastenerNumbers.Contains(rundown.Field<short?>("FastenerNum") ?? 0)
        //                          && (rundown.Field<DateTime>("Timestamp") >= startDate || rundown.Field<bool>("Good") == false)
        //                          && rundown.Field<DateTime>("Timestamp") <= endDate
        //                          && rundown.Field<bool>("Good") == false
        //                                          group rundown by rundown.Field<short?>("FastenerNum") into g
        //                          let latestRecord = g.OrderByDescending(r => r.Field<DateTime?>("Timestamp")).First()
        //                          select new RundownInfo
        //                          {
        //                              RundownId = latestRecord.Field<int?>("RundownId") ?? 0,
        //                              Category4Label = category4Label,
        //                              SeqId = latestRecord.Field<int?>("SeqId") ?? defaultSequenceId,
        //                              StepNumber = latestRecord.Field<short?>("Step#") ?? defaultStepNumber,
        //                              FastenerNum = latestRecord.Field<short?>("FastenerNum") ?? fastenerNumberCount,
        //                              Description = latestRecord.Field<string>("Description") ?? defaultDescription,
        //                              Timestamp = latestRecord.Field<DateTime?>("Timestamp") ?? endDate,
        //                              TorqueUnits = latestRecord.Field<string>("TorqueUnits") ?? defaultStepUnits,
        //                              PeakTorque = latestRecord.Field<double?>("PeakTorque") ?? 0,
        //                              FinalAngle = latestRecord.Field<double?>("FinalAngle") ?? 0,
        //                              Good = latestRecord.Field<bool>("Good"),
        //                              TargetTorque = latestRecord.Field<double?>("TargetTorque") ?? defaultTargetTorque
        //                          };

        //        var openRecordForFastenerQuery = from num in fastenerNumbers
        //                                         select new RundownInfo
        //                                         {
        //                                             RundownId = 0,
        //                                             Category4Label = category4Label,
        //                                             SeqId = defaultSequenceId,
        //                                             StepNumber = defaultStepNumber,
        //                                             FastenerNum = num,
        //                                             Description = defaultDescription,
        //                                             Timestamp = endDate,
        //                                             TorqueUnits = defaultStepUnits,
        //                                             PeakTorque = 0,
        //                                             FinalAngle = 0,
        //                                             Good = false,
        //                                             TargetTorque = defaultTargetTorque
        //                                         } into missingFastener
        //                                         orderby missingFastener.SeqId,
        //                                         missingFastener.StepNumber,
        //                                         missingFastener.FastenerNum
        //                                         select missingFastener;

        //        var combinedQuery = fastenerRundownRecordsQuery.Union(openRecordForFastenerQuery)
        //                                       .GroupBy(r => r.FastenerNum)
        //                                       .Select(g => g.First());

        //        containsRundownData = fastenerRundownRecordsQuery.Count() > 0;

        //        foreach (var rundownRow in combinedQuery)
        //        {
        //            filteredElectricalTable.Rows.Add(
        //                rundownRow.RundownId,
        //                rundownRow.Category4Label,
        //                rundownRow.SeqId,
        //                rundownRow.StepNumber,
        //                rundownRow.FastenerNum,
        //                rundownRow.Description,
        //                rundownRow.TorqueUnits,
        //                rundownRow.PeakTorque,
        //                rundownRow.FinalAngle,
        //                rundownRow.Timestamp,
        //                rundownRow.Good,
        //                rundownRow.TargetTorque
        //            );
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle the exception (e.g., log it, display an error message)
        //        Console.WriteLine($"An error occurred: {ex.Message}");
        //    }

        //    return Tuple.Create(filteredElectricalTable, containsRundownData);
        //}
        //private DataTable GetFilteredElectricalTable(DataTable mainTable, string category4Label, StepInfoType aStep, short defaultFastenerNumber)
        //{
        //    DateTime defaultTimestamp = DateTime.Now;
        //    int defaultSequenceId = App.RunSeqCtrl.CurrSeqId;
        //    short defaultStepNumber = (short)aStep.Step_;
        //    string defaultStepUnits = aStep.TorqueUnits;
        //    string defaultDescription = aStep.Desc;
        //    double defaultTargetTorque = Convert.ToDouble(aStep.TargetTorque);

        //    DataTable filteredElectricalTable = new DataTable();
        //    filteredElectricalTable.Columns.Add("RundownId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Category4Label", typeof(string));
        //    filteredElectricalTable.Columns.Add("SeqId", typeof(int));
        //    filteredElectricalTable.Columns.Add("Step#", typeof(short));
        //    filteredElectricalTable.Columns.Add("FastenerNum", typeof(short));
        //    filteredElectricalTable.Columns.Add("Description", typeof(string));
        //    filteredElectricalTable.Columns.Add("TorqueUnits", typeof(string));
        //    filteredElectricalTable.Columns.Add("PeakTorque", typeof(double));
        //    filteredElectricalTable.Columns.Add("FinalAngle", typeof(double));
        //    filteredElectricalTable.Columns.Add("Timestamp", typeof(DateTime));
        //    filteredElectricalTable.Columns.Add("Good", typeof(bool));
        //    filteredElectricalTable.Columns.Add("TargetTorque", typeof(double));

        //    try
        //    {
        //        var fastenerRundownRecordsQuery = from rundown in electricalTable.AsEnumerable()
        //                               where rundown.Field<string>("Category4Label") == category4Label
        //                               && rundown.Field<short?>("Step#") == defaultStepNumber
        //                               && rundown.Field<short?>("FastenerNum") == defaultFastenerNumber
        //                               group rundown by new RundownInfo
        //                               {
        //                                   SeqId = rundown.Field<int?>("SeqId"),
        //                                   StepNumber = rundown.Field<short?>("Step#"),
        //                                   FastenerNum = rundown.Field<short?>("FastenerNum"),
        //                                   Good = rundown.Field<bool>("Good")
        //                               } into g
        //                               orderby g.Key.SeqId,
        //                               g.Key.StepNumber,
        //                               g.Key.FastenerNum
        //                               select new RundownInfo
        //                               {
        //                                   RundownId = g.Max(p => p.Field<int?>("RundownId")) ?? 0,
        //                                   Category4Label = category4Label,
        //                                   SeqId = g.Key.SeqId ?? defaultSequenceId,
        //                                   StepNumber = g.Key.StepNumber ?? defaultStepNumber,
        //                                   FastenerNum = g.Key.FastenerNum ?? defaultFastenerNumber,
        //                                   Description = g.Key.Description ?? defaultDescription,
        //                                   Timestamp = g.Key.Timestamp ?? defaultTimestamp,
        //                                   TorqueUnits = g.Key.TorqueUnits ?? defaultStepUnits,
        //                                   PeakTorque = g.Key.PeakTorque ?? 0,
        //                                   FinalAngle = g.Key.FinalAngle ?? 0,
        //                                   Good = g.Key.Good,
        //                                   TargetTorque = g.Key.TargetTorque ?? defaultTargetTorque
        //                               };

        //        var openRecordForFastenerQuery = from num in Enumerable.Range(defaultFastenerNumber, 1)
        //                                    select new RundownInfo
        //                                    {
        //                                        RundownId = 0,
        //                                        Category4Label = category4Label,
        //                                        SeqId = defaultSequenceId,
        //                                        StepNumber = defaultStepNumber,
        //                                        FastenerNum = defaultFastenerNumber,
        //                                        Description = defaultDescription,
        //                                        Timestamp = defaultTimestamp,
        //                                        TorqueUnits = defaultStepUnits,
        //                                        PeakTorque = 0,
        //                                        FinalAngle = 0,
        //                                        Good = false,
        //                                        TargetTorque = defaultTargetTorque
        //                                    } into missingFastener
        //                                    orderby missingFastener.SeqId,
        //                                    missingFastener.StepNumber,
        //                                    missingFastener.FastenerNum
        //                                    select missingFastener;

        //        var revisedQuery = fastenerRundownRecordsQuery;
        //        bool containsRundownData = true;

        //        if (fastenerRundownRecordsQuery.Count() == 0)
        //        {
        //            revisedQuery = openRecordForFastenerQuery;
        //            containsRundownData = false;
        //        }

        //        var finalQuery = revisedQuery
        //        .OrderByDescending(rundown => rundown.Timestamp)
        //        .Take(1)
        //        .ToList();

        //        if (containsRundownData)
        //        {
        //            revisedQuery =
        //                from groupedRundown in finalQuery.AsEnumerable()
        //                join electricalRundown in mainTable.AsEnumerable() on new
        //                {
        //                    SeqId = groupedRundown.SeqId,
        //                    StepNumber = groupedRundown.StepNumber,
        //                    FastenerNum = groupedRundown.FastenerNum
        //                } equals new
        //                {
        //                    SeqId = electricalRundown.Field<int?>("SeqId"),
        //                    StepNumber = electricalRundown.Field<short?>("Step#"),
        //                    FastenerNum = electricalRundown.Field<short?>("FastenerNum")
        //                }
        //                orderby groupedRundown.SeqId, groupedRundown.StepNumber, groupedRundown.FastenerNum
        //                select new RundownInfo
        //                {
        //                    RundownId = electricalRundown.Field<int?>("RundownId") ?? 0,
        //                    Category4Label = electricalRundown.Field<string>("Category4Label"),
        //                    SeqId = electricalRundown.Field<int?>("SeqId"),
        //                    StepNumber = electricalRundown.Field<short?>("Step#"),
        //                    FastenerNum = electricalRundown.Field<short?>("FastenerNum"),
        //                    Description = electricalRundown.Field<string>("Description"),
        //                    Timestamp = electricalRundown.Field<DateTime?>("Timestamp"),
        //                    TorqueUnits = electricalRundown.Field<string>("TorqueUnits"),
        //                    PeakTorque = electricalRundown.Field<double?>("PeakTorque") ?? 0,
        //                    FinalAngle = electricalRundown.Field<double?>("FinalAngle") ?? 0,
        //                    Good = electricalRundown.Field<bool>("Good"),
        //                    TargetTorque = electricalRundown.Field<double?>("TargetTorque")
        //                };

        //            finalQuery = revisedQuery
        //            .OrderByDescending(rundown => rundown.Timestamp)
        //            .Take(1)
        //            .ToList();
        //        }

        //        foreach (var rundownRow in finalQuery)
        //        {
        //            filteredElectricalTable.Rows.Add(
        //                rundownRow.RundownId,
        //                rundownRow.Category4Label,
        //                rundownRow.SeqId,
        //                rundownRow.StepNumber,
        //                rundownRow.FastenerNum,
        //                rundownRow.Description,
        //                rundownRow.TorqueUnits,
        //                rundownRow.PeakTorque,
        //                rundownRow.FinalAngle,
        //                rundownRow.Timestamp,
        //                rundownRow.Good,
        //                rundownRow.TargetTorque
        //            );
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle the exception (e.g., log it, display an error message)
        //        Console.WriteLine($"An error occurred: {ex.Message}");
        //    }

        //    return filteredElectricalTable;
        //}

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
        }


        //private void DisplayErrorMessage(ref string Msg)
        //{
        //    MessageBox.Show(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);
        //}

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshDataTable();
        }

        public void UpdateRundowns()
        {
            header.Text = "Data collected for Build = \"" + App.RunSeqCtrl.CurrBuild + "\"";
            RefreshDataTable();
        }


        private void cmbProgram_SelectionChangedV2(object sender, SelectionChangedEventArgs e)
        {
            // modDatabase.CreateNewLogFile("Selection");
            // modDatabase.AppendLogString(string.Format("enter: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
            // buildingLabel = "";
            // if (cmbAssemblyStations.SelectedItem == null)
            // {
            //     ((ComboBox)sender).SelectedIndex = App.RunSeqCtrl.cmbProgramShow.SelectedIndex;
            //     if (((ComboBox)sender).SelectedItem != null)
            //     {
            //         buildingLabel = ((ComboBox)sender).SelectedItem.ToString();
            //     }
            // }
            // else
            // {
            //     if (cmbProgramShow.SelectedItem != null)
            //     {
            //         buildingLabel = cmbProgramShow.SelectedItem.ToString();
            //     }
            // }

            // Set the selected index of cmbAssemblyStationsShow to 0
            // cmbAssemblyStationsShow.SelectedIndex = 0;

            // modDatabase.AppendLogString(string.Format("exit: cmbProgram_SelectionChanged() {0} {1}", "!", "!"));
            refreshTorqueNumberValues();
        }


        private void cmbAssemblyStations_SelectionChangedV2(object sender, SelectionChangedEventArgs e)
        {
            // modDatabase.AppendLogString(string.Format("enter: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
            // category4Label = "";
            // if (cmbAssemblyStationsShow.SelectedItem == null)
            // {
            //     ((ComboBox)sender).SelectedIndex = ((ComboBox)sender).Items.Count - 1;
            //     if (((ComboBox)sender).SelectedItem != null)
            //     {
            //         category4Label = ((ComboBox)sender).SelectedItem.ToString();
            //     }
            // } else
            // {
            //     if (cmbAssemblyStationsShow.SelectedItem != null)
            //     {
            //         category4Label = cmbAssemblyStationsShow.SelectedItem.ToString();
            //     }
            // }
            // App.RunSeqCtrl.OnStationsSelectedIndexChanged(category4Label);
            // modDatabase.AppendLogString(string.Format("exit: cmbAssemblyStations_SelectionChanged() {0} {1}", "!", "!"));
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
