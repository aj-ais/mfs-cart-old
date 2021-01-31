using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using VB = Microsoft.VisualBasic;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace DS7Cart
{
	internal partial class frmImport : System.Windows.Forms.Form
	{

		private dynamic[] values;
		private ADODB.Connection DbaseConnection;
		private ADODB.Recordset rstRecordset;
		private ADODB.Recordset rstSteps;
		public enum RecIDs
		{
			IDX_PROGRAM = 0,
			IDX_MODEL_YEAR = 1,
			IDX_BUILD_NUMBER = 2,
			IDX_AREA = 3,
			IDX_STATION = 4,
			IDX_FNA_DESCRIPTION = 5,
			IDX_PART_NUMBER = 6,
			IDX_UPC_CODE = 7,
			IDX_FNA = 8,
			IDX_PAD_NUMBER = 9,
			IDX_QUANTITY = 10,
			IDX_SEQUENCE_NUMBER = 11,
			IDX_PRODUCT_TORQUE = 12,
			IDX_PRODUCT_VARIANCE = 13,
			IDX_TARGET_ANGLE = 14,
			IDX_AUDIT_TORQUE = 15,
			IDX_AUDIT_VARIANCE = 16,
			IDX_DYNAMIC_STRATEGY_TYPE = 17,
			IDX_NO_STATIC_AUDIT = 18,
			IDX_RUNDOWN_MODE = 19,
            IDX_DOWNSHIFT_TORQUE = 20,
            IDX_TRIGGER_TORQUE = 21,
            IDX_HIGH_ANGLE = 22
        }

        public enum AtlasStrategies
		{
            TQCTL_BASEDON_TORQUE_ANGLE = 0,
			TQCTL_1STAGE = 1,
			TQCTL_2STAGE = 2,
			TQCTL_ANGMON_1STAGE = 4,
			TQCTL_ANGMON_2STAGE = 5,
			TQCTL_ANGCTL_1STAGE = 7,
			TQCTL_ANGCTL_2STAGE = 8,
			TQMON_ANGCTL_1STAGE = 10,
			TQMON_ANGCTL_2STAGE = 11
		}

		private const short Line1 = 1;


		public bool CheckFloppyDrive()
		{
			bool functionReturnValue = false;
            try
            {
                string sTemp = FileSystem.Dir("a:\\*.*");
                functionReturnValue = true;
            }
            catch (Exception)
            {
            }
            return functionReturnValue;
        }


        private void cmdBrowse_Click(System.Object eventSender, System.EventArgs eventArgs)
		{

			short fnum = 0;
			bool isOpen = false;
			string[] Header = new string[21];
			
            try
            {
                // Clear previous values in .FileName which may cause the Common Dialog to open in the wrong directory.
                cdlFromFileOpen.FileName = "";

                // Set Title
                cdlFromFileOpen.Title = "Select Torque-Parameter Text File";

                // Set flags
                cdlFromFileOpen.RestoreDirectory = false;
                cdlFromFileOpen.ShowReadOnly = false;
                cdlFromFileOpen.CheckFileExists = true;
                cdlFromFileOpen.CheckPathExists = true;
                
                // Set filter
                cdlFromFileOpen.Filter = "(*.txt;*.csv;*.xlsx)|*.txt;*.csv;*.xlsx";

                cdlFromFileOpen.FilterIndex = 1;

                if (CheckFloppyDrive())
                {
                    cdlFromFileOpen.InitialDirectory = "a:\\";
                }
                else
                {
                    cdlFromFileOpen.InitialDirectory = "c:\\";
                }

                // Display the dialog box
                //
                cdlFromFileOpen.ShowDialog();
                txtCurrentFile.Text = cdlFromFileOpen.FileName;

                if (!string.IsNullOrEmpty(txtCurrentFile.Text))
                {

                    string extension = Path.GetExtension(txtCurrentFile.Text);
                    if(extension.ToLower() == ".xlsx")
                    {
                        DataTable data = ReadXlsx(txtCurrentFile.Text); 
                        if (data != null) {
                            cmdImport.Enabled = true;
                            txtActivityIndicator.Text = "Ready to read file " + txtCurrentFile.Text;
                            StringBuilder str = new StringBuilder();
                            foreach (var column in data.Columns)
                            {
                                str.Append(column.ToString() + "\n");
                            }
                            Interaction.MsgBox("Available Columns\n" + str.ToString());
                        }
                        else
                        {
                            Interaction.MsgBox("Invalid Torque-Parameter File." + MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly + "Import Torque-Parameter Text File");
                            txtCurrentFile.Text = "";
                        }
                        return;
                    }

                    // Get the next free file number.
                    fnum = (short)FileSystem.FreeFile();

                    FileSystem.FileOpen(fnum, txtCurrentFile.Text, OpenMode.Input);

                    // If execution flow got here, the file has been open without error.
                    isOpen = true;

                    string LineText = FileSystem.LineInput(fnum);
                    string[] Lines = Strings.Split(LineText, ",");

                    Header[0] = "PROGRAM";
                    Header[1] = "MODEL YEAR";
                    Header[2] = "BUILD NUMBER";
                    Header[3] = "AREA";
                    Header[4] = "STATION";
                    Header[5] = "FNA DESCRIPTION";
                    Header[6] = "PART NUMBER";
                    Header[7] = "UPC CODE";
                    Header[8] = "FNA";
                    Header[9] = "PAD NUMBER";
                    Header[10] = "QUANTITY";
                    Header[11] = "BUILD SEQUENCE";
                    Header[12] = "PRODUCT TORQUE";
                    Header[13] = "PRODUCT VARIANCE";
                    Header[14] = "TARGET ANGLE";
                    Header[15] = "AUDIT TORQUE";
                    Header[16] = "AUDIT VARIANCE";
                    Header[17] = "DYNAMIC STRATEGY TYPE";
                    Header[18] = "NO STATIC AUDIT";
                    Header[19] = "RUNDOWN_MODE";

                    // Redimension the Lines() array, in case it is smaller than Header(20) array.
                    Array.Resize(ref Lines, 21);

                    // Check file selected by looking at first row.
                    // Only the first 12 fields are checked because some fields
                    // after 12 are different in the file from K. Wethy compared
                    // to the one we got from Preferred Engineering.
                    for (int i = 0; i <= 11; i++)
                    {
                        if (!(Strings.UCase(Strings.Trim(Lines[i])) == Header[i]))
                        {
                            Interaction.MsgBox("Invalid Torque-Parameter File." + MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly + "Import Torque-Parameter Text File");
                            txtCurrentFile.Text = "";
                            return;
                        }
                    }

                    cmdImport.Enabled = true;
                    txtActivityIndicator.Text = "Ready to read file " + txtCurrentFile.Text;
                }
                // if file is open then close the file -- added by Govardhan
                if (isOpen)
                    FileSystem.FileClose(fnum);
            }
            catch (Exception)
            {
                // txtCurrentFile.Text <> ""

                // Intentionally flow into the error handler to close the file.

                // Raise the error (if any), but first close the file.

                if (isOpen)
                    FileSystem.FileClose(fnum);

                if (Convert.ToBoolean(Information.Err().Number))
                {
                    // Err # 32755 = user pressed the cancel button.
                    if (Information.Err().Number != 32755)
                    {
                        string errmsg = "Error browsing for file.";
                        DisplayErrorMessage(ref errmsg);
                    }
                }
            }
        }


		private void cmdDone_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Close();
		}


		private void DisplayErrorMessage(ref string Msg)
		{

			Interaction.MsgBox(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description+ this.Text);

		}


		public string ReadTextFileContents(ref string FileName)
		{
			string functionReturnValue = null;

			short fnum = 0;
			bool isOpen = false;

			
            try
            {
                // Get the next free file number.
                //FileSystem.FileClose(fnum);
                fnum = (short)FileSystem.FreeFile();
                FileSystem.FileOpen(fnum, FileName, OpenMode.Input);                

                // If execution flow got here, the file has been open without error.
                isOpen = true;

                // Read the entire contents in one single operation.
                int fnumlof = (int)FileSystem.LOF(fnum);
                functionReturnValue = FileSystem.InputString(fnum, fnumlof);
            }
            catch (Exception)
            {
                // Intentionally flow into the error handler to close the file.

			// Raise the error (if any), but first close the file.
			if (isOpen)
				FileSystem.FileClose(fnum);
			if (Convert.ToBoolean(Information.Err().Number))
				Information.Err().Raise(Information.Err().Number, Information.Err().Description);
			
            }
            return functionReturnValue;
			
		}

        List<SelectListItem> GetXlsxSheetNames(string fileName)
        {
            string excelconnectionstring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties=Excel 12.0;Persist Security Info=False";

            System.Data.OleDb.OleDbConnection Connection = null;
            DataTable activityDataTable = null;


            try
            {
                Connection = new System.Data.OleDb.OleDbConnection(excelconnectionstring);
                Connection.Open();
                activityDataTable = Connection.GetOleDbSchemaTable(System.Data.OleDb.OleDbSchemaGuid.Tables, null);
            }
            catch (Exception ex)
            {
                string msg = ex.ToString();
                Debug.Print(msg);
            }

            if (activityDataTable != null)
            {
                //validate worksheet name.
                var itemsOfWorksheet = new List<SelectListItem>();
                string worksheetName;
                for (int cnt = 0; cnt < activityDataTable.Rows.Count; cnt++)
                {
                    worksheetName = activityDataTable.Rows[cnt]["TABLE_NAME"].ToString();

                    if (worksheetName.Contains("\'"))
                    {
                        worksheetName = worksheetName.Replace('\'', ' ').Trim();
                    }
                    if (worksheetName.Trim().EndsWith("$"))
                    {
                        itemsOfWorksheet.Add(new SelectListItem { Text = worksheetName.TrimEnd('$'), Value = worksheetName });
                    }
                }
                Connection.Close();
                activityDataTable.Dispose();
                return itemsOfWorksheet;
            }
            return null;
        }


        private DataTable ReadXlsx(string fileName)
        {
            List<SelectListItem> sheetNames = GetXlsxSheetNames(fileName); 
            if(sheetNames == null)
            {
                return null; 
            }

            DataTable sheetData = new DataTable();
            string sConnection = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties=Excel 12.0;";
            ADODB.Connection dbaseConnection = null;
            ADODB.Recordset Rs = null;

            try
            {
                dbaseConnection = new ADODB.Connection();
                dbaseConnection.Open(sConnection);
                Rs = new ADODB.Recordset();
                Rs.Open("select [Program],[Vehicle],[Asm],[UPC_CDE],[FNA_CDE],[PartDlsPls],[Fna Desc],[Qty],[PAD_NO],[Target Torque],[Torque High],[Torque Low],[Angle Low],[Angle High],[Target Angle],[Rundown Speed High (rpm)],[Rundown Speed Low (rpm)],[Downshift Torque],[Trigger Torque] from [MAIN WITH SEQUENCE$]", dbaseConnection);

                System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
                oleAdapter.Fill(sheetData, Rs);
            }
            catch (Exception ex)
            {
                Debug.Print("**** " + ex.ToString());
            }

            if ((Rs != null))
            {
                if (Rs.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    Rs.Close();
                }

                Rs = null;
            }
            if ((dbaseConnection != null))
            {
                if (dbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    dbaseConnection.Close();
                }

                dbaseConnection = null;
            }

            return sheetData;
        }

// The contents of a delimited text file as an array of strings arrays
// NOTE: requires the GetTextFileLines routine
		private object ImportDelimitedFile(ref string FileName,string delimiter )
		{

			string[] Lines = null;

            string extension = Path.GetExtension(txtCurrentFile.Text);
            if (extension.ToLower() == ".xlsx")
            {
                DataTable data = null;
                string err = "";
                try
                {
                    data = ReadXlsx(txtCurrentFile.Text);
                }
                catch(Exception ex)
                {
                    err = ex.Message; 
                }
                if (data != null)
                {
                    //PROGRAM, [Program]
                    //MODELYEAR,  
                    //BUILD NUMBER, [Vehicle]
                    //AREA, 
                    //STATION, [Asm]
                    //FNA DESCRIPTION, [Fna Desc],
                    //PART NUMBER, [PartDlsPls]
                    //UPC CODE, [UPC_CDE]
                    //FNA, [FNA_CDE]
                    //PAD NUMBER, [PAD_NO]
                    //QUANTITY, [Qty]
                    //BUILD SEQUENCE, <--- put "xlsx" to indicate that the parameter's order is different
                    //DYNAMIC TORQUE, [Target Torque]
                    //DYNAMIC VARIANCE, [Torque High]
                    //TARGET ANGLE, [Target Angle]
                    //STATIC TORQUE, [Torque Low]
                    //STATIC VARIANCE, [Angle Low]
                    //DYNAMIC STRATEGY TYPE, <-- put zero
                    //NO STATIC AUDIT, [Rundown Speed High (rpm)]
                    //RUNDOWN_MODE, [Rundown Speed Low (rpm)]
                    //[Downshift Torque]
                    //[Trigger Torque]
                    //[Angle High]

                    values = new object[data.Rows.Count + 1];
                    int idx = 1; 
                    foreach (DataRow row in data.Rows)
                    {
                        var obj = new string[23];
                        obj[0] = row["Program"].ToString();
                        obj[1] = "";
                        obj[2] = row["Vehicle"].ToString();
                        obj[3] = "";
                        obj[4] = row["Asm"].ToString();
                        obj[5] = row["Fna Desc"].ToString();
                        obj[6] = row["PartDlsPls"].ToString();
                        obj[7] = row["UPC_CDE"].ToString();
                        obj[8] = row["FNA_CDE"].ToString();
                        obj[9] = row["PAD_NO"].ToString();
                        obj[10] = row["Qty"].ToString();
                        obj[11] = "xlsx";
                        obj[12] = row["Target Torque"].ToString();
                        obj[13] = row["Torque High"].ToString();
                        obj[14] = row["Target Angle"].ToString();
                        obj[15] = row["Torque Low"].ToString();
                        obj[16] = row["Angle Low"].ToString();
                        obj[17] = "0";
                        obj[18] = row["Rundown Speed High (rpm)"].ToString();
                        obj[19] = row["Rundown Speed Low (rpm)"].ToString();
                        obj[20] = row["Downshift Torque"].ToString();
                        obj[21] = row["Trigger Torque"].ToString();
                        obj[22] = row["Angle High"].ToString();
                        values[idx++] = obj; 
                    }
                }
                else
                {
                    Interaction.MsgBox("Invalid Torque-Parameter File. " + err + MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly + "Import Torque-Parameter Text File");
                    txtCurrentFile.Text = "";
                }
            }
            else
            {
                // Get all lines in the file.
                //Lines = Strings.Split(ReadTextFileContents(ref FileName), Constants.vbCrLf);
                Lines = File.ReadAllLines(FileName);

                // To quickly delete all empty lines, load them with a special char.
                for (int i = 0; i <= Information.UBound(Lines); i++)
                {
                    if (Strings.Len(Lines[i]) == 0)
                        Lines[i] = Constants.vbNullChar;
                }

                // Then use the Filter function to delete these lines.
                Lines = Strings.Filter(Lines, Constants.vbNullChar, false);

                // Create a string array out of each line of text
                // and store it in a Variant element.
                values = new object[Information.UBound(Lines) + 1];
                for (int i = 0; i <= Information.UBound(Lines); i++)
                {
                    values[i] = Strings.Split(Lines[i], delimiter);
                }
            }

#pragma warning disable CS0618 // Type or member is obsolete
            return VB.Compatibility.VB6.Support.CopyArray(values);
#pragma warning restore CS0618 // Type or member is obsolete
        }


		private void cmdImport_Click(System.Object eventSender, System.EventArgs eventArgs)
		{

			if (string.IsNullOrEmpty(txtCurrentFile.Text))
				return;

			Import_GM();

		}




// ************************************************************************
// *
// *    Import_GM, WriteSequence_GM, WriteStep_GM
// *
// *    Overview:
// *    These routines are used to import GM text files.
// *
// ************************************************************************

		private void Import_GM()
		{
			string sTemp = null;

			int CurrentSeqID = 0;
			int CurrentStepNum = 0;
			short nBadProgramRecs = 0;

			string sFirstSeq_Desc = null;
			int sFirstSeq_SeqID = 0;


			int RecordsAffected = 0;

            try
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
                cmdDone.Enabled = false;
                cmdImport.Enabled = false;

                txtActivityIndicator.Text = "Reading file " + txtCurrentFile.Text;
                System.Windows.Forms.Application.DoEvents();

                // Values(0)(n) is the name of the Nth field.
                // Values(i)(n) is the value of the Nth field on the ith record.
                string txtCurrentFile1 = txtCurrentFile.Text;
                string valnul = ",";
                values = (dynamic)ImportDelimitedFile(ref txtCurrentFile1, valnul);

                bool bSavedFirstSeq = false;
                int idxprogram = (int)RecIDs.IDX_PROGRAM;
                string CurrentProgram = Strings.Trim(values[Line1][idxprogram]);
                int idxbuild = (int)RecIDs.IDX_BUILD_NUMBER;
                string CurrentModel = Strings.Trim(values[Line1][idxbuild]) + "XXXX";
                int idxarea = (int)RecIDs.IDX_AREA;
                string CurrentArea = Strings.Trim(values[Line1][idxarea]) + "XXXX";
                int idxstation = (int)RecIDs.IDX_STATION;
                string CurrentStation = Strings.Trim(values[Line1][idxstation]) + "XXXX";

                txtCategory1.Text = Strings.Trim(values[1][idxprogram]);

                // Open Sequence Library recordset with all Sequences that have this Program name.
                int adCmdText = (int)ADODB.CommandTypeEnum.adCmdText;
                rstRecordset.Open("SELECT Category1Label, SeqID " + "FROM Sequences " + "WHERE Category1Label = '" + Strings.Trim(values[Line1][idxprogram]) + "'", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockReadOnly, adCmdText);

                if (rstRecordset.RecordCount > 0)
                {
                    // Bring up warning that all Sequences with this Program name will be deleted.
                    // If OK, deleted all Steps and Sequences of this Program.
                    // If NO, exit Import.
                    DialogResult dialogResult = MessageBox.Show("All sequences for Program \"" + CurrentProgram + "\" will be overwritten." + Constants.vbCrLf + "Do you want to continue?", "Import Sequences", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        txtActivityIndicator.Text = "Deleting Program " + Strings.Trim(values[Line1][idxprogram]);
                        System.Windows.Forms.Application.DoEvents();
                        rstRecordset.MoveFirst();
                        object objRecordsAffected = RecordsAffected;
                        while (!rstRecordset.EOF)
                        {
                            // Delete recordset of all Steps with Program name values(i)(IDX_PROGRAM)
                            DbaseConnection.Execute("DELETE * " + "FROM Steps " + "WHERE SeqID = " + rstRecordset.Fields["SeqID"].Value, out objRecordsAffected, adCmdText);
                            rstRecordset.MoveNext();
                        }

                        // Delete recordset of all Sequences with Program name values(i)(IDX_PROGRAM)
                        DbaseConnection.Execute("DELETE * " + "FROM Sequences " + "WHERE Category1Label = '" + Strings.Trim(values[Line1][idxprogram]) + "'", out objRecordsAffected, adCmdText);

                        txtActivityIndicator.Text = "";
                        rstRecordset.Close();
                    }
                    else // User chose to cancel. Exit Import subroutine.
                    {
                        txtActivityIndicator.Text = "";
                        rstRecordset.Close();
                        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                        cmdDone.Enabled = true;
                        cmdImport.Enabled = true;
                        return;
                    }
                }

                // Run through array and create a record in Sequences table for each unique sequence.
                // Write each step to Steps table under its unique SeqID.
                //

                // LineNumber refers to the line in the text file. 0 based.

                for (short LineNumber = 1; LineNumber <= Information.UBound(values); LineNumber++)
                {
                    // If record is not for current "Program", ignore it & increment counter
                    if (Strings.Trim(values[LineNumber][idxprogram]) != CurrentProgram)
                    {
                        nBadProgramRecs = (short)(nBadProgramRecs + 1);
                        goto NextRecord;
                    }

                    // If record is for current Sequence, simply write it out
                    int idxbuildnum=(int)RecIDs.IDX_BUILD_NUMBER;

                    if (CurrentModel == Strings.Trim(values[LineNumber][idxbuildnum]) & CurrentArea == Strings.Trim(values[LineNumber][idxarea]) & CurrentStation == Strings.Trim(values[LineNumber][idxstation]))
                    {

                        // write step info to Steps table. Update user interface.
                        WriteStep_GM(ref LineNumber, ref CurrentSeqID, ref CurrentStepNum);

                        // If sequence changed, add it to Sequences table if necessary
                        //
                    }
                    else
                    {
                        // Update sequence indicators on screen
                        txtCategory2.Text = Strings.Trim(values[LineNumber][idxbuildnum]);
                        txtCategory3.Text = Strings.Trim(values[LineNumber][idxarea]);
                        txtCategory4.Text = Strings.Trim(values[LineNumber][idxstation]);

                        // Update current sequence info in memory.
                        CurrentProgram = Strings.Trim(values[LineNumber][idxprogram]);
                        CurrentModel = Strings.Trim(values[LineNumber][idxbuildnum]);
                        CurrentArea = Strings.Trim(values[LineNumber][idxarea]);
                        CurrentStation = Strings.Trim(values[LineNumber][idxstation]);

                        // Get recordset of current sequences and see if the current sequence
                        // already exist. If exist then get SeqID and write step to database.
                        // If current sequence does not exist then create new sequence in Sequences table.
                        // Update user interface.
                        if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                        {
                            rstRecordset.Close();
                        }
                        rstRecordset.Open("SELECT SeqID, CreationDate FROM Sequences " + "WHERE Category1Label = '" + CurrentProgram + "' AND Category2Label = '" + CurrentModel + "' AND Category3Label = '" + CurrentArea + "' AND Category4Label = '" + CurrentStation + "' ORDER BY CreationDate DESC", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockReadOnly, adCmdText);

                        if (rstRecordset.RecordCount > 0)
                        {
                            rstRecordset.MoveFirst();
                            CurrentSeqID = (int)rstRecordset.Fields["SeqID"].Value;
                        }
                        else
                        {
                            CurrentSeqID = WriteSequence_GM(ref LineNumber, ref sTemp);
                        }

                        // Save 1st sequence to make it current after import is done
                        //
                        if (!bSavedFirstSeq)
                        {
                            sFirstSeq_Desc = sTemp;
                            sFirstSeq_SeqID = CurrentSeqID;
                            bSavedFirstSeq = true;
                        }


                        // Now open a recordset for writing steps under this SeqID
                        // If steps exist, set CurrentStepNum to last Step # + 1
                        // If no steps exist, set CurrentStepNum to 1
                        //
                        if (rstSteps.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                        {
                            rstSteps.Close();
                        }
                        rstSteps.Open("SELECT * FROM Steps " + "WHERE SeqID = " + Conversion.Str(CurrentSeqID) + " ORDER BY [Step#] ASC", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic, adCmdText);
                        if (rstSteps.RecordCount > 0)
                        {
                            rstSteps.MoveLast();
                            CurrentStepNum = (int)rstSteps.Fields["Step#"].Value + 1;
                        }
                        else
                        {
                            CurrentStepNum = 1;
                        }

                        // Finally, write the step record
                        //
                        WriteStep_GM(ref LineNumber, ref CurrentSeqID, ref CurrentStepNum);

                    }
                    // Block for new current sequence


                    CurrentStepNum += 1;
                NextRecord:

                    // update progress bar
                    ProgressBar.Value = 100 * (LineNumber / Information.UBound(values));
                }

                if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    rstRecordset.Close();
                }

                
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                cmdDone.Enabled = true;
                cmdImport.Enabled = true;
                txtActivityIndicator.Text = "Done";

                //if(CartConfig.GenCfg.AppType != "Import")
                //{
                //    this.Close();
                //}
            }
            catch (Exception ex)
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                cmdDone.Enabled = true;
                cmdImport.Enabled = true;
                txtActivityIndicator.Text = "Import aborted";
                string errmsg = "Error importing sequence file: " + ex.Message;
                DisplayErrorMessage(ref errmsg);

                if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    rstRecordset.Close();
                }

            }


        }
		// End Import_GM


		private int WriteSequence_GM(ref short LineNumber, ref string sDesc)
		{
			int functionReturnValue = 0;

			int RecordsAffected = 0;

			 

            try
            {
                int adCmdText = (int)ADODB.CommandTypeEnum.adCmdText;
                object objRecordsAffected = RecordsAffected;
                int idxprogram = (int)RecIDs.IDX_PROGRAM;
                int idxbuildnum = (int)(RecIDs.IDX_BUILD_NUMBER);
                int idxarea = (int)(RecIDs.IDX_AREA);
                int idxstation = (int)(RecIDs.IDX_STATION);
                string sql = "INSERT INTO Sequences (Category1Label, Category2Label, Category3Label, Category4Label, CreatorName, CreationDate) " + "VALUES ('" + Strings.Trim(values[LineNumber][idxprogram]) + "','" + Strings.Trim(values[LineNumber][idxbuildnum]) + "','" + Strings.Trim(values[LineNumber][idxarea]) + "','" + Strings.Trim(values[LineNumber][idxstation]) + "','" + CartConfig.CurrCfg.OperatorLastName + ", " + CartConfig.CurrCfg.OperatorFirstName + "'," + "#" + DateAndTime.Now + "#)";
                DbaseConnection.Execute(sql, out objRecordsAffected, adCmdText);
                RecordsAffected = (int)objRecordsAffected;
                System.Diagnostics.Debug.Assert(RecordsAffected > 0, "");

                if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    rstRecordset.Close();
                }

                rstRecordset.Open("SELECT SeqID, CreationDate FROM Sequences " + "WHERE Category1Label = '" + Strings.Trim(values[LineNumber][idxprogram]) + "' AND Category2Label = '" + Strings.Trim(values[LineNumber][idxbuildnum]) + "' AND Category3Label = '" + Strings.Trim(values[LineNumber][idxarea]) + "' AND Category4Label = '" + Strings.Trim(values[LineNumber][idxstation]) + "' ORDER BY SeqID DESC", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockReadOnly, adCmdText);
                if (rstRecordset.RecordCount > 0)
                {
                    rstRecordset.MoveFirst();
                    functionReturnValue = (int)rstRecordset.Fields["SeqID"].Value;
                    sDesc = "Imported Sequence#" + Conversion.Str(rstRecordset.Fields["SeqID"].Value);
                    DbaseConnection.Execute("UPDATE Sequences SET Description = '" + sDesc + "'" + " WHERE Category1Label = '" + Strings.Trim(values[LineNumber][idxprogram]) + "' AND Category2Label = '" + Strings.Trim(values[LineNumber][idxbuildnum]) + "' AND Category3Label = '" + Strings.Trim(values[LineNumber][idxarea]) + "' AND Category4Label = '" + Strings.Trim(values[LineNumber][idxstation]) + "'", out objRecordsAffected, adCmdText);
                }

                rstRecordset.Close();
            }
                
            catch (Exception)
            {
                if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    rstRecordset.Close();

                string errmsg = "Error writing Sequenece to database during import.";
                DisplayErrorMessage(ref errmsg);
            }

            return functionReturnValue;
        }
        // End WriteSequence_GM


        private void WriteStep_GM(ref short LineNumber, ref int SeqId, ref int CurrentStepNum)
        {
            string sTemp = null;
            //Soft(on)Wire changes related to xlsx


            short intDSP = 0;
            short intRDS = 0;


            try
            {
                string[] inpArray = values[LineNumber]; 
                for (int j = 0; j < inpArray.Length; ++j)
                {
                    if(inpArray[j] == null) {
                        inpArray[j] = " ";
                    }
                    else
                        if (inpArray[j].Length == 0) {
                        inpArray[j] = " ";
                    }
                }
                txtActivityIndicator.Text = "Line #" + Conversion.Str(LineNumber + 1) + "; Step #" + Conversion.Str(CurrentStepNum);
                System.Windows.Forms.Application.DoEvents();

                rstSteps.AddNew();

                sTemp = "SeqID";
                rstSteps.Fields["SeqID"].Value = SeqId;

                sTemp = "Step#";
                rstSteps.Fields["Step#"].Value = CurrentStepNum;

                sTemp = "IDX_FNA_DESCRIPTION";
                rstSteps.Fields["Description"].Value = Strings.Left(Strings.Trim(values[LineNumber][(int)RecIDs.IDX_FNA_DESCRIPTION]), 50);

                sTemp = "IDX_QUANTITY";
                int idxquantity = (int)RecIDs.IDX_QUANTITY;
                short IntVal = 1;
                if (Information.IsNumeric(values[LineNumber][idxquantity]))
                {
                    IntVal = Convert.ToInt16(values[LineNumber][idxquantity]);
                }
                rstSteps.Fields["NumberOfFasteners"].Value = IntVal;

                sTemp = "IDX_PART_NUMBER";
                rstSteps.Fields["FastenerPartNum"].Value = Strings.Left(Strings.Trim(values[LineNumber][(int)RecIDs.IDX_PART_NUMBER]), 50);

                //sTemp = "CPSC";
                //rstSteps.Fields["CPSC"].Value = "";

                sTemp = "UPC";
                rstSteps.Fields["UPC"].Value = Strings.Left(Strings.Trim(values[LineNumber][(int)RecIDs.IDX_UPC_CODE]), 50);

                sTemp = "FNA";
                rstSteps.Fields["FNA"].Value = Strings.Left(Strings.Trim(values[LineNumber][(int)RecIDs.IDX_FNA]), 50);

                sTemp = "Variance";

                bool isXlsx = values[LineNumber][(int)RecIDs.IDX_SEQUENCE_NUMBER] == "xlsx";

                sTemp = "Torque Values";
                int idxprdvariance = (int)RecIDs.IDX_PRODUCT_VARIANCE;
                float ProdVariance = 0;
                if (isXlsx)
                {
                }
                else
                if (!Information.IsNumeric(values[LineNumber][idxprdvariance]))
                {
                }
                else
                {
                    ProdVariance = Convert.ToSingle(values[LineNumber][idxprdvariance]);
                }

                int idxproducttorque = (int)RecIDs.IDX_PRODUCT_TORQUE;
                float ProdTorque = 0;
                if (!Information.IsNumeric(values[LineNumber][idxproducttorque]))
                {
                }
                else
                {
                    ProdTorque = Convert.ToSingle(values[LineNumber][idxproducttorque]);
                }

                if ((ProdTorque - ProdVariance) < 0)
                    ProdVariance = ProdTorque;

                rstSteps.Fields["TargetTorque"].Value = ProdTorque;

                float HighTorque = 0;
                float LowTorque = 0;
                if (isXlsx)
                {
                    int idxhightorque = (int)RecIDs.IDX_PRODUCT_VARIANCE;
                    int idxlowtorque = (int)RecIDs.IDX_AUDIT_TORQUE;
                    bool isnumeric = Information.IsNumeric(values[LineNumber][idxhightorque]);
                    rstSteps.Fields["HighTqLim"].Value = HighTorque = (isnumeric ? Convert.ToSingle(values[LineNumber][idxhightorque]) : (float)(ProdTorque*1.1));
                    isnumeric = Information.IsNumeric(values[LineNumber][idxlowtorque]);
                    rstSteps.Fields["LowTqLim"].Value = LowTorque = (isnumeric ? Convert.ToSingle(values[LineNumber][idxlowtorque]) : (float)(ProdTorque*0.9));
                }
                else
                {
                    rstSteps.Fields["HighTqLim"].Value = ProdTorque + ProdVariance;
                    rstSteps.Fields["LowTqLim"].Value = ProdTorque - ProdVariance;
                }

                sTemp = "TorqueUnits";
                rstSteps.Fields["TorqueUnits"].Value = "Nm";
                // Torque units are always Nm
                sTemp = "Torque Filter";
                rstSteps.Fields["Torque Filter"].Value = 3;
                // Always default this to 2**3 = average 8 samples
                int idxtargetangle = (int)RecIDs.IDX_TARGET_ANGLE;
                float ProdAngle = 0;
                if (!Information.IsNumeric(values[LineNumber][idxtargetangle]))
                {
                }
                else
                {
                    ProdAngle = Convert.ToSingle(values[LineNumber][idxtargetangle]);
                }

                float HighAngle = 0;
                float LowAngle = 0;
                float HighSpeed = 0;
                float LowSpeed = 0;
                float DownshiftTorque = 0;
                float ThresholdTorque = 0;
                float TriggerTorque = 0;
                short StrategyType = 0;
                
                if (isXlsx)
                {
                    int idxhighangle = (int)RecIDs.IDX_HIGH_ANGLE;
                    int idxlowangle = (int)RecIDs.IDX_AUDIT_VARIANCE;
                    int idxhighspeed = (int)RecIDs.IDX_NO_STATIC_AUDIT;
                    int idxlowspeed = (int)RecIDs.IDX_RUNDOWN_MODE;
                    int idxdownshifttorque = (int)RecIDs.IDX_DOWNSHIFT_TORQUE;
                    int idxtriggertorque = (int)RecIDs.IDX_TRIGGER_TORQUE;
                    HighAngle = Information.IsNumeric(values[LineNumber][idxhighangle]) ? Convert.ToSingle(values[LineNumber][idxhighangle]) : 0;
                    LowAngle = Information.IsNumeric(values[LineNumber][idxlowangle]) ? Convert.ToSingle(values[LineNumber][idxlowangle]) : 0;
                    HighSpeed = Information.IsNumeric(values[LineNumber][idxhighspeed]) ? Convert.ToSingle(values[LineNumber][idxhighspeed]) : 0;
                    LowSpeed = Information.IsNumeric(values[LineNumber][idxlowspeed]) ? Convert.ToSingle(values[LineNumber][idxlowspeed]) : 0;
                    DownshiftTorque = Information.IsNumeric(values[LineNumber][idxdownshifttorque]) ? Convert.ToSingle(values[LineNumber][idxdownshifttorque]) : 0;
                    ThresholdTorque = DownshiftTorque;
                    TriggerTorque = Information.IsNumeric(values[LineNumber][idxtriggertorque]) ? Convert.ToSingle(values[LineNumber][idxtriggertorque]) : 0;
                }

                sTemp = "CCW";
                rstSteps.Fields["CCW"].Value = false;

                // The remaining values depend on Dynamic Strategy Type
                // If Strategy Type is invalid, set to Torque Ctl, Angle Monitoring, 2 Stage
                int idxdynamic = (int)RecIDs.IDX_DYNAMIC_STRATEGY_TYPE;
                if (!Information.IsNumeric(values[LineNumber][idxdynamic]))
                {
                    StrategyType = (short)AtlasStrategies.TQCTL_ANGMON_2STAGE;
                }
                else
                {
                    StrategyType = Convert.ToInt16(values[LineNumber][idxdynamic]);
                }
                switch (StrategyType)
                {
                    case (short)AtlasStrategies.TQCTL_1STAGE:
                    case (short)AtlasStrategies.TQCTL_2STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGMON_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGMON_2STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGCTL_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGCTL_2STAGE:
                    case (short)AtlasStrategies.TQMON_ANGCTL_1STAGE:
                    case (short)AtlasStrategies.TQMON_ANGCTL_2STAGE:
                        break;
                    case (short)AtlasStrategies.TQCTL_BASEDON_TORQUE_ANGLE:
                        if (ProdTorque > LowTorque && ProdTorque < HighTorque)
                        {
                            StrategyType = (short)AtlasStrategies.TQCTL_ANGMON_2STAGE;
                        }
                        else
                        if (ProdAngle > LowAngle && ProdAngle < HighAngle)
                        {
                            StrategyType = (short)AtlasStrategies.TQMON_ANGCTL_2STAGE;
                        }
                        else
                        {
                            StrategyType = (short)AtlasStrategies.TQMON_ANGCTL_2STAGE;
                        }
                        break;
                    default:
                        StrategyType = (short)AtlasStrategies.TQCTL_ANGMON_2STAGE;
                        break;
                }

                // First set downshift params based on 1 stage / 2 stage
                //
                FindDefaultSpeeds(ref ProdTorque, ref intRDS, ref intDSP);
                if (HighSpeed > 1)
                {
                    intRDS = (short)HighSpeed; 
                }
                if (LowSpeed > 1)
                {
                    intDSP = (short)LowSpeed;
                }

                float sngPercentTarget = (float)0.75;

                switch (StrategyType)
                {
                    // One stage:
                    // Set Downshift Tq to 0, set Rundown & Downshift speeds to same value
                    //
                    case (short)AtlasStrategies.TQCTL_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGMON_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGCTL_1STAGE:
                        rstSteps.Fields["DownShiftSpd"].Value = intDSP;
                        //CInt(0.5 * MaxSpeed)
                        rstSteps.Fields["DownShiftTk"].Value = DownshiftTorque > 0 ? DownshiftTorque : (sngPercentTarget * ProdTorque);
                        rstSteps.Fields["RunDownSpd"].Value = intDSP;
                        break;
                    case (short)AtlasStrategies.TQCTL_ANGMON_2STAGE:
                    case (short)AtlasStrategies.TQMON_ANGCTL_2STAGE:
                        rstSteps.Fields["DownShiftSpd"].Value = intDSP;
                        //CInt(0.5 * MaxSpeed)
                        rstSteps.Fields["DownShiftTk"].Value = DownshiftTorque > 0? DownshiftTorque: (sngPercentTarget * ProdTorque);
                        //0
                        rstSteps.Fields["RunDownSpd"].Value = intRDS;
                        //CInt(0.5 * MaxSpeed)
                        break;

                    // Two stage
                    // Set Downshift Tq to .5 of Target Torque
                    // Set speeds as percentages of max tool speed
                    //
                    default:
                        rstSteps.Fields["DownShiftSpd"].Value = intDSP;
                        //CInt(0.5 * MaxSpeed)
                        rstSteps.Fields["DownShiftTk"].Value = DownshiftTorque > 0 ? DownshiftTorque : (sngPercentTarget * ProdTorque);
                        rstSteps.Fields["RunDownSpd"].Value = intRDS;
                        //CInt(0.75 * MaxSpeed)
                        break;
                }

                // Now set other parameters based on strategy
                //
                sTemp = "ThresholdTk";
                rstSteps.Fields["ThresholdTk"].Value = ThresholdTorque > 0? ThresholdTorque: (float)(0.2 * ProdTorque);
                // Threshold = .2 * Target

                switch (StrategyType)
                {

                    case (short)AtlasStrategies.TQCTL_1STAGE:
                    case (short)AtlasStrategies.TQCTL_2STAGE:
                        rstSteps.Fields["AngleEnable"].Value = false;
                        rstSteps.Fields["Ang_H"].Value = 9999;
                        break;

                    case (short)AtlasStrategies.TQCTL_ANGMON_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGMON_2STAGE:
                        rstSteps.Fields["AngleEnable"].Value = true;
                        rstSteps.Fields["CtlRefTq"].Value = TriggerTorque > 0 ? TriggerTorque : (float)(0.2 * ProdTorque);
                        // CtlRef = .2 * Target
                        rstSteps.Fields["Ang_H"].Value = HighAngle > 0? HighAngle: 9999;
                        rstSteps.Fields["TargetAng"].Value = 0;
                        rstSteps.Fields["Ang_L"].Value = LowAngle > 0? LowAngle: 0;
                        break;

                    case (short)AtlasStrategies.TQCTL_ANGCTL_1STAGE:
                    case (short)AtlasStrategies.TQCTL_ANGCTL_2STAGE:
                        rstSteps.Fields["AngleEnable"].Value = true;
                        rstSteps.Fields["CtlRefTq"].Value = TriggerTorque > 0 ? TriggerTorque : (0.2 * ProdTorque);
                        // CtlRef = .5 * Target
                        rstSteps.Fields["Ang_H"].Value = HighAngle > 0 ? HighAngle : (float)(1.2 * ProdAngle);
                        rstSteps.Fields["TargetAng"].Value = ProdAngle;
                        rstSteps.Fields["Ang_L"].Value = LowAngle > 0 ? LowAngle : (float)(0.8 * ProdAngle);
                        break;

                    case (short)AtlasStrategies.TQMON_ANGCTL_1STAGE:
                    case (short)AtlasStrategies.TQMON_ANGCTL_2STAGE:
                        rstSteps.Fields["AngleEnable"].Value = true;
                        rstSteps.Fields["CtlRefTq"].Value = TriggerTorque > 0 ? TriggerTorque : (float)(0.2 * ProdTorque);
                        // CtlRef = .5 * Target
                        rstSteps.Fields["Ang_H"].Value = HighAngle > 0 ? HighAngle : (float)(1.2 * ProdAngle);
                        rstSteps.Fields["TargetAng"].Value = ProdAngle;
                        rstSteps.Fields["Ang_L"].Value = LowAngle > 0 ? LowAngle : (float)(0.8 * ProdAngle);
                        break;
                }

                //// The rest of these parameters won't be handled in the first version of import
                ////
                //sTemp = "STM_EN";
                //rstSteps.Fields["STM_EN"].Value = false;
                sTemp = "PreFasThres";
                rstSteps.Fields["PreFasThres"].Value = TriggerTorque;
                //sTemp = "STM_Hi";
                //rstSteps.Fields["STM_Hi"].Value = 0.0;
                //sTemp = "STM_Low";
                //rstSteps.Fields["STM_Low"].Value = 0.0;
                //sTemp = "STM_End_Ang";
                //rstSteps.Fields["STM_End_Ang"].Value = 0;
                //sTemp = "PTM_EN";
                //rstSteps.Fields["PTM_EN"].Value = false;
                //sTemp = "PTM_TK_Hi";
                //rstSteps.Fields["PTM_TK_Hi"].Value = 0.0;
                //sTemp = "PTM_TK_Low";
                //rstSteps.Fields["PTM_TK_Low"].Value = 0.0;
                //sTemp = "PTM_Ang1";
                //rstSteps.Fields["PTM_Ang1"].Value = 0;
                //sTemp = "PTM_Ang2";
                //rstSteps.Fields["PTM_Ang2"].Value = 0;
                //sTemp = "FIELD_STEP_ENABLE_REQD";
                //rstSteps.Fields[CartConfig.FIELD_STEP_ENABLE_REQD].Value = false;
                //// Stored in database as a number, not boolean

                sTemp = "rstSteps.Update";
                rstSteps.Update();
                return;
            }
            catch (Exception ex)
            {
                string errmsg = "Error [" + ex.Message + "] writing " + sTemp + " on Step #" + Conversion.Str(CurrentStepNum);
                DisplayErrorMessage(ref errmsg);
            }


        }
        // End WriteStep_GM
        private void FindDefaultSpeeds(ref float sngTorque, ref short intRDS, ref short intDSP)
		{
            intRDS = 150;
            intDSP = 20; 
		}

        void CloseDbConnection() 
        {
            if ((rstRecordset != null))
            {
                if (rstRecordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    rstRecordset.Close();
                }
                rstRecordset = null;
            }

            if ((rstSteps != null))
            {
                if (rstSteps.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    rstSteps.Close();
                }
                rstSteps = null;
            }
            if ((DbaseConnection != null))
            {
                if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    DbaseConnection.Close();
                }
                DbaseConnection = null;
            }
        }

        void OpenDbConnection(string target)
        {
            CloseDbConnection(); 
            try
            {
                DbaseConnection = new ADODB.Connection();
                rstRecordset = new ADODB.Recordset();
                rstSteps = new ADODB.Recordset();

                string strConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;" + "Data Source=" + target + "; " + "Persist Security Info=False";

                txtActivityIndicator.Text = "File Not Found: " + target;

                DbaseConnection.Open(strConnectionString);

                txtActivityIndicator.Text = "No File Selected";
            }
            catch (Exception ex)
            {
                string errmsg = "Startup: " + ex.Message;
                DisplayErrorMessage(ref errmsg);
            }
        }

		private void frmImport_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
            txtCurrentFile.AutoSize = true;
            txtCurrentAccdbFile.AutoSize = true; 

            if (String.IsNullOrEmpty(CartConfig.GenCfg.SeqLibPath))
            {
                CartConfig.GenCfg.SeqLibPath = @"C:\ProgramData\DS7Cart\Sequence";
            }
            if (String.IsNullOrEmpty(CartConfig.GenCfg.CurrSeqLib))
            {
                CartConfig.GenCfg.CurrSeqLib = @"PPO";
            }

            string target = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";

            txtCurrentAccdbFile.Text = target;

            ProgressBar.Value = 0;

            // Set Category labels.
            //
            lblCategory1.Text = CartConfig.GM_OPTFIELD1;
            lblCategory2.Text = CartConfig.GM_OPTFIELD2;
            lblCategory3.Text = CartConfig.GM_OPTFIELD3;
            lblCategory4.Text = CartConfig.GM_OPTFIELD4;

            OpenDbConnection(target);

        }


        private void frmImport_FormClosed(System.Object eventSender, System.Windows.Forms.FormClosedEventArgs eventArgs)
		{

            try
            {

                CloseDbConnection();
            }
            catch (Exception)
            {
                Debug.Print("**** Error on Form_Unload, Error#" + Conversion.Str(Information.Err().Number) + "; \"" + Information.Err().Description + "\"");
            }

			
		}

        private void cmdBrowseAccdb_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous values in .FileName which may cause the Common Dialog to open in the wrong directory.
                cdlFromFileOpen.FileName = "";

                // Set Title
                cdlFromFileOpen.Title = "Select Target accdb File";

                // Set flags
                cdlFromFileOpen.RestoreDirectory = false;
                cdlFromFileOpen.ShowReadOnly = false;
                cdlFromFileOpen.CheckFileExists = true;
                cdlFromFileOpen.CheckPathExists = true;

                // Set filter
                cdlFromFileOpen.Filter = "(*.DS7SeqLib.accdb)|*.DS7SeqLib.accdb";

                cdlFromFileOpen.FilterIndex = 1;

                if (CheckFloppyDrive())
                {
                    cdlFromFileOpen.InitialDirectory = "a:\\";
                }
                else
                {
                    cdlFromFileOpen.InitialDirectory = "c:\\";
                }

                // Display the dialog box
                //
                if (cdlFromFileOpen.ShowDialog() == DialogResult.OK)
                {
                    OpenDbConnection(txtCurrentAccdbFile.Text = cdlFromFileOpen.FileName); 

                }
            }
            catch (Exception)
            {
            }
        }
    }

    internal class SelectListItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }
}
