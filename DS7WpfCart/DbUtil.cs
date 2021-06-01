using DS7TrqCartWpf;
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
	static class DbUtil
	{


		public static bool FindSeqInLib(ref string Seq, ref string sCat1Lab, ref string sCat2Lab, ref string sCat3Lab, ref string sCat4Lab, ref int SeqId, ref bool bDbFail, ref string sErr)
		{
			bool functionReturnValue = false;
			string sconnect = null;
			string sWhere = null;
			ADODB.Connection DbaseConnection = default(ADODB.Connection);
			ADODB.Recordset Rs = default(ADODB.Recordset);


			// Open "Sequences" table of SeqLib and find sequence that matches description
			
            try
            {
                modDatabase.CheckForDatabaseUpdate();

                functionReturnValue = false;

                sconnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
                DbaseConnection = new ADODB.Connection();
                DbaseConnection.Open(sconnect);
                Rs = new ADODB.Recordset();

                sWhere = "Description = '" + Seq + "' ";
                if (!string.IsNullOrEmpty(sCat1Lab))
                    sWhere = sWhere + "AND Category1Label = '" + sCat1Lab + "'";
                if (!string.IsNullOrEmpty(sCat2Lab))
                    sWhere = sWhere + "AND Category2Label = '" + sCat2Lab + "'";
                if (!string.IsNullOrEmpty(sCat3Lab))
                    sWhere = sWhere + "AND Category3Label = '" + sCat3Lab + "'";
                if (!string.IsNullOrEmpty(sCat4Lab))
                    sWhere = sWhere + "AND Category4Label = '" + sCat4Lab + "'";
                Rs.Open("SELECT * FROM Sequences WHERE " + sWhere + " ORDER BY SeqID DESC;", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic);
                if (Rs.RecordCount > 0)
                {
                    Rs.MoveFirst();
                    SeqId = Convert.ToInt32(Rs.Fields["SeqID"].Value);
                    functionReturnValue = true;
                }

                bDbFail = false;
                //goto FunctionExit;
            }
            catch (Exception)
            {
                sErr = "**** Db error \"" + Information.Err().Description + "\"";
                Debug.Print("**** Failed reading Sequence Library file \"" + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb\"" + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);
                bDbFail = true;
            //FunctionExit:
                

                if ((DbaseConnection != null))
                {
                    if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    {
                        DbaseConnection.Close();
                    }
                    
                    DbaseConnection = null;
                }
                if ((Rs != null))
                {
                    if (Rs.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    {
                        Rs.Close();
                    }
                    
                    Rs = null;
                }
            }
			

			
			return functionReturnValue;

		}
		// Find SeqInLib


		public static bool AddSeqToLib(ref string Seq, ref int SeqId, ref bool bDbFail, ref string sErr)
		{
			bool functionReturnValue = false;
			string sconnect = null;
			ADODB.Connection DbaseConnection = default(ADODB.Connection);
			ADODB.Recordset Rs = default(ADODB.Recordset);
			object CreateDate = null;


			// Open "Sequences" table
            try
            {
                modDatabase.CheckForDatabaseUpdate();

                functionReturnValue = false;

                sconnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
                DbaseConnection = new ADODB.Connection();
                DbaseConnection.Open(sconnect);
                Rs = new ADODB.Recordset();
                Rs.Open("SELECT * FROM Sequences;", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockOptimistic);

                Rs.AddNew();
                Rs.Fields["Description"].Value = Seq;
                
                CreateDate = DateAndTime.Now;
                
                Rs.Fields["CreationDate"].Value = Convert.ToDateTime(CreateDate);
                Rs.Fields["CreatorName"].Value = CartConfig.CurrCfg.OperatorLastName + ", " + CartConfig.CurrCfg.OperatorFirstName;
                
                Rs.Fields["ModificationDate"].Value = Convert.ToDateTime(CreateDate);
                Rs.Update();

                // Now we close and reopen the recordset to get the SeqID of the new record.
                // SeqID is an auto-increment field created by Access.
                // We close and reopen to make sure the record is written and the SeqID can be read
                //
                Rs.Close();
                Rs.Open("SELECT SeqID FROM Sequences ORDER BY SeqID DESC;", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic);
                Rs.MoveFirst();
                SeqId = Convert.ToInt32(Rs.Fields["SeqID"].Value);

                bDbFail = false;
                functionReturnValue = true;
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
                bDbFail = true;
            }

            if ((DbaseConnection != null))
            {
                if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    DbaseConnection.Close();
                }

                DbaseConnection = null;
            }
            if ((Rs != null))
            {
                if (Rs.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    Rs.Close();
                }

                Rs = null;
            }

            return functionReturnValue;

		}
		// AddSeqToLib


	}
}
