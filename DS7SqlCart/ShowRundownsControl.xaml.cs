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
            try
            {
                if (firstTorqueScheduleRefresh)
                {
                    refreshTorqueScheduleValues();
                    firstTorqueScheduleRefresh = false;
                }

                LoadData();

            }
            catch (Exception ex)
            {
                string errmsg = "frmShowRundowns: RefreshDataTable: Failed to Requery RundownsDisplayCtl3." + Constants.vbCrLf + ex.Message;
                DisplayErrorMessage(ref errmsg);
            }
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


        private void cmbProgram_SelectionChangedV2(object sender, SelectionChangedEventArgs e)
        {
            refreshTorqueNumberValues();
        }


        private void cmbAssemblyStations_SelectionChangedV2(object sender, SelectionChangedEventArgs e)
        {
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
