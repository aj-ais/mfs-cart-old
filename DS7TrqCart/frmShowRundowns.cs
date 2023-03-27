using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
 
namespace DS7Cart
{
	internal partial class frmShowRundowns : System.Windows.Forms.Form
	{
        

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




		private void cmdDone_Click(System.Object eventSender, System.EventArgs eventArgs)
		{

			Module1.fRunSeqForm.bShowRundowns = false;
			Hide();

		}


		private void cmdRefresh_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			RefreshDataTable();
		}




		private void frmShowRundowns_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
            System.Windows.Forms.Form form = this;
            Module1.RemoveCloseMenu(ref form);

		}

        void LoadData()
        {
            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            DataTable dataTable = new DataTable();
            oleAdapter.Fill(dataTable, DS7Cart.MyProject.Forms.fAdo.RundownsDisplayCtl.Recordset);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dataTable;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.ScrollBars = ScrollBars.Both;
        }

        public void UpdateRundowns()
		{
			Text = "Data collected for Build = \"" + Module1.fRunSeqForm.CurrBuild + "\",  Sequence = \"" + Module1.fRunSeqForm.CurrSeq + "\"";
			RefreshDataTable();

		}




		private void RefreshDataTable()
		{

			 

            try
            {

                if (dataGridView1.DataSource != null)
                {
                    DataTable dataTable = (DataTable)dataGridView1.DataSource;
                    dataTable.Clear(); 
                }
                
                MyProject.Forms.fAdo.RundownsDisplayCtl.Recordset.Requery();

                LoadData(); 
            }
            catch (Exception ex)
            {
                string errmsg = "frmShowRundowns: RefreshDataTable: Failed to Requery RundownsDisplayCtl." + Constants.vbCrLf + ex.Message;
                DisplayErrorMessage(ref errmsg);
            }
        }




        //private void DataTable_FetchCellStyle(short Condition, short Split_Renamed, ref object Bookmark, short Col, TrueOleDBGrid60.StyleDisp CellStyle)
        //{


        //    switch (Col) {
        //        case (short)ColumnIds.COLID_PEAKTORQUE:
        //            // If no rundown, don't change color
        //            if (!string.IsNullOrEmpty(DataTable.Columns[Col].CellText(Bookmark))) {
						
        //                //if ((bool)DataTable.Columns[ColumnIds.COLID_GOOD].CellValue(Bookmark)) {
        //                if ((bool)DataTable.Columns[ColumnIds.COLID_GOOD].CellValue(Bookmark))
        //                {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(0xc000);
        //                } else {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red));
        //                }
        //            }
        //            break;

        //        case (short)ColumnIds.COLID_AUDITTORQUE:
        //            // If no audit, don't change color
        //            if (!string.IsNullOrEmpty(DataTable.Columns[Col].CellText(Bookmark))) {
						
        //                if ((bool)DataTable.Columns[ColumnIds.COLID_AUDITGOOD].CellValue(Bookmark)) {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(0xc000);
        //                } else {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red));
        //                }
        //            }
        //            break;

        //    }

        //}

        //void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        //{

        //    switch (e.ColumnIndex)
        //    {

        //        case (short)ColumnIds.COLID_PEAKTORQUE:
        //            // If no rundown, don't change color
        //            if (!string.IsNullOrEmpty(dataGridView1.Columns[e.ColumnIndex].ToString()))
        //            {

        //                //if ((bool)DataTable.Columns[ColumnIds.COLID_GOOD].CellValue(Bookmark)) {
        //                if ((bool)dataGridView1.Columns[ColumnIds.COLID_GOOD].ToString())
        //                {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(0xc000);
        //                }
        //                else
        //                {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red));
        //                }
        //            }
        //            break;

        //        case (short)ColumnIds.COLID_AUDITTORQUE:
        //            // If no audit, don't change color
        //            if (!string.IsNullOrEmpty(DataTable.Columns[Col].CellText(Bookmark)))
        //            {

        //                if ((bool)DataTable.Columns[ColumnIds.COLID_AUDITGOOD].CellValue(Bookmark))
        //                {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(0xc000);
        //                }
        //                else
        //                {
        //                    CellStyle.BackColor = System.Convert.ToUInt32(System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red));
        //                }
        //            }
        //            break;

        //    }
        //}


        //private void DataTable_FormatText(System.Object eventSender, AxTrueOleDBGrid60.TrueDBGridEvents_FormatTextEvent eventArgs)
        //{
        //    switch (eventArgs.colIndex) {
        //        case (short)ColumnIds.COLID_TARGETTORQUE:
					
        //            if (!Information.IsDBNull(eventArgs.value)) {
        //                double eArgs = Convert.ToInt64(eventArgs.value);
        //                if (!string.IsNullOrEmpty((string)eventArgs.value))
                             
        //                    eventArgs.value = Module1.fRunSeqForm.FmtTorque(ref eArgs);
        //            }
        //            break;

        //        case (short)ColumnIds.COLID_PEAKTORQUE:
					
        //            if (!Information.IsDBNull(eventArgs.value)) {
        //                double argCP = Convert.ToInt64(eventArgs.value);
        //                if (!string.IsNullOrEmpty((string)eventArgs.value))
                            
        //                    eventArgs.value = Module1.fRunSeqForm.FmtTorque(ref argCP);
        //            }
        //            break;

        //        case (short)ColumnIds.COLID_ANGLE:
					
        //            if (!Information.IsDBNull(eventArgs.value)) {
						
        //                if (!string.IsNullOrEmpty((string)eventArgs.value))
        //                    eventArgs.value = Strings.FormatNumber(eventArgs.value, 0, TriState.UseDefault, TriState.UseDefault, TriState.False);
        //            }
        //            break;

        //        case (short)ColumnIds.COLID_AUDITTORQUE:
        //            if (!Information.IsDBNull(eventArgs.value)) {
        //                double eArgCA = Convert.ToInt64(eventArgs.value);
        //                if (!string.IsNullOrEmpty((string)eventArgs.value))                            
        //                    eventArgs.value = Module1.fRunSeqForm.FmtTorque(ref eArgCA);
        //            }
        //            break;

        //        default:
        //            eventArgs.value = "";
        //            break;
        //    }

        //}




		private void DisplayErrorMessage(ref string Msg)
		{

            Interaction.MsgBox(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);

		}
	}
}
