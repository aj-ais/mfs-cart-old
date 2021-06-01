using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;

using VB = Microsoft.VisualBasic;
using System.Threading;
using System.IO;
using XCoreNet;
using XSoftOpen;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DS7Cart;
using System.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace DS7TrqCartWpf
{

    public partial class RunSeqControl : UserControl
    {
        public const short MIN_DBVER_SEQLIB = 2;

        public void SetCurrSeqCat(string str1, string str2, string str3, string str4)
        {
            CurrSeqCat1 = str1;
            CurrSeqCat2 = str2;
            CurrSeqCat3 = str3;
            CurrSeqCat4 = str4;
        }

        public void CloseDbFiles()
        {
            modDatabase.AppendLogString(string.Format("enter: CloseDbFiles() {0} {1} {2}", "!", "!", "!"));
            string sAdoCtlName = null;
            try
            {

                Seq.bBuildAndSeqIsOpen = false;

                Seq.State = (short)States.STATE_INITIAL;

                UpdateAvailableUserFunctions();

                sAdoCtlName = "StepDataCtl";
                MyProject.Forms.fAdo.StepDataCtl.Recordset.Close();
                sAdoCtlName = "SeqDataCtl";
                MyProject.Forms.fAdo.SeqDataCtl.Recordset.Close();
                sAdoCtlName = "MiscDataCtl";
                MyProject.Forms.fAdo.MiscDataCtl.Recordset.Close();
                sAdoCtlName = "RundownsStorageCtl";
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Close();
                sAdoCtlName = "RundownsDisplayCtl";
                MyProject.Forms.fAdo.RundownsDisplayCtl.Recordset.Close();
                sAdoCtlName = "RundownsDisplayCtl2";
                MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset.Close();

                MyProject.Forms.fAdo.Close();


                BuildFileRelease();
            }
            catch (Exception)
            {
                Debug.Print("**** CloseDbFiles:: Error closing \"" + sAdoCtlName + "\"" + Constants.vbCrLf + "#" + Information.Err().Number + ": " + "Source = " + Information.Err().Source + "; " + "\"" + Information.Err().Description + "\"");
            }
            modDatabase.AppendLogString(string.Format("exit: CloseDbFiles() {0} {1} {2}", "!", "!", "!"));
        }


        public bool ActivateSeqID(string seqId, string cat1Label, string cat4Label)
        {
            modDatabase.AppendLogString(string.Format("enter: ActivateSeqID() {0} {1} {2}", seqId, cat1Label, cat4Label));

            string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
            if (seqId.Length == 0)
            {
                var adoSeqs = DS7Cart.MyProject.Forms.fAdo.SeqDataCtl;
                adoSeqs.CommandType = ADODB.CommandTypeEnum.adCmdText;

                adoSeqs.ConnectionString = sConnect;

                string sql = String.Format("Select * from Sequences where Category1Label = '{0}'", cat1Label);
                if (cat4Label.Length > 0)
                {
                    sql += String.Format(" and Category4Label = '{0}'", cat4Label);
                }
                sql += " order by SeqID";

                adoSeqs.RecordSource = sql;
                adoSeqs.Refresh();

                if (adoSeqs.Recordset.RecordCount > 0)
                {
                    seqId = adoSeqs.Recordset.Fields["SeqID"].Value.ToString();

                    SetCurrSeqCat(
                        adoSeqs.Recordset.Fields["Category1Label"].Value.ToString(),
                        adoSeqs.Recordset.Fields["Category2Label"].Value.ToString(),
                        adoSeqs.Recordset.Fields["Category3Label"].Value.ToString(),
                        adoSeqs.Recordset.Fields["Category4Label"].Value.ToString()
                    );
                }
            }

            CurrSeqId = 0; 
            Int32.TryParse(seqId, out CurrSeqId);

            var adoSteps = DS7Cart.MyProject.Forms.fAdo.StepDataCtl;

            adoSteps.CommandType = ADODB.CommandTypeEnum.adCmdText;

            adoSteps.ConnectionString = sConnect;

            string sRecSrc = "Select * from Steps where SeqID = " + Conversion.Str(seqId) + " AND [Step#] > 0 Order by [Step#] Asc;";
            adoSteps.RecordSource = sRecSrc;
            adoSteps.Refresh();

            Seq.StepsTot = (short)adoSteps.Recordset.RecordCount;
            Seq.Step_Renamed = 1;

            bool rc;
            if (!ActivateRundownsDatabase(CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.accdb"))
            {
                rc = false;
            }
            else
            {
                short nTotal = BuildStepsArray(adoSteps.Recordset);
                BuildFastDataArray(DS7Cart.MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset, nTotal);

                modApexAPI.pintOPSequenceSelected = CurrSeqId;

                rc = true;
            }

            modDatabase.AppendLogString(string.Format("exit: ActivateSeqID() {0} {1} {2}", seqId, cat1Label, cat4Label));
            return rc;
        }

        public bool ActivateRundownsDatabase(string sBuildDataFile, bool bNewBuild = false, bool bshowmsgs = false)
        {
            modDatabase.AppendLogString(string.Format("enter: ActivateRundownsDatabase() {0} {1} {2}", bNewBuild, "!", "!"));

            // Create a new Build database file if necessary
            //
            string sConnect = CartConfig.CONN_STR_PART1 + sBuildDataFile + CartConfig.CONN_STR_PART2;
            if (bNewBuild)
            {
                FileSystem.FileCopy("DS7BuildData Template.accdb", sBuildDataFile);

                FileSystem.SetAttr(sBuildDataFile, FileAttribute.Normal);
            }

            var _with7 = MyProject.Forms.fAdo.MiscDataCtl;
            var _with8 = MyProject.Forms.fAdo.RundownsStorageCtl;
            var _with9 = MyProject.Forms.fAdo.RundownsDisplayCtl;
            var _with10 = MyProject.Forms.fAdo.RundownsDisplayCtl2;



            _with7.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with7.ConnectionString = sConnect;
            _with7.RecordSource = "Select * from BuildInfo";
            if (_with7.Recordset.State != 0)
                _with7.Recordset.Close();
            _with7.Refresh();

            if (bNewBuild)
            {
                _with7.Recordset.Fields["SpecialTorqueStrategy"].Value = CurrStrategy;
                _with7.Recordset.Fields["AssemblyOrVIN"].Value = CurrBuild;

                _with7.Recordset.Update();
            }
            else
            {
                CurrStrategy = (short)_with7.Recordset.Fields["SpecialTorqueStrategy"].Value;
            }
            _with7.Recordset.Close();


            string sRecSrc = "Select * from SequencesRun where SeqId = " + Conversion.Str(CurrSeqId) + " AND SeqLib = \"" + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb\"";

            _with7.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with7.ConnectionString = sConnect;
            _with7.RecordSource = sRecSrc;
            if (_with7.Recordset.State != 0)
                _with7.Recordset.Close();
            _with7.Refresh();

            if (_with7.Recordset.RecordCount <= 0)
            {
                _with7.Recordset.AddNew();
                _with7.Recordset.Fields["SeqId"].Value = CurrSeqId;
                _with7.Recordset.Fields["Category1Label"].Value = CurrSeqCat1;
                _with7.Recordset.Fields["Category2Label"].Value = CurrSeqCat2;
                _with7.Recordset.Fields["Category3Label"].Value = CurrSeqCat3;
                _with7.Recordset.Fields["Category4Label"].Value = CurrSeqCat4;
                _with7.Recordset.Fields["Description"].Value = CurrSeq;
                _with7.Recordset.Fields["SeqLib"].Value = CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                _with7.Recordset.Fields["StartTime"].Value = DateAndTime.Now;
            }

            _with7.Recordset.Fields["LastRunTime"].Value = DateAndTime.Now;
            _with7.Recordset.Fields["LastOperator"].Value = CartConfig.CurrCfg.OperatorLastName + ", " + CartConfig.CurrCfg.OperatorFirstName;
            _with7.Recordset.Fields["CartName"].Value = CartConfig.GenCfg.CartName;
            _with7.Recordset.Update();

            _with7.Recordset.Requery();
            _with7.Recordset.MoveFirst();

            CurrSeqId_InBuild = (int)_with7.Recordset.Fields["SeqIdInBuild"].Value;

            bool recordsetCreated = _with8.Recordset.ActiveConnection != null;
            try
            {
                if (recordsetCreated)
                    _with8.Recordset.Close();
            }
            catch (Exception)
            {
            }
            recordsetCreated = _with9.Recordset.ActiveConnection != null;
            try
            {
                if (recordsetCreated)
                    _with9.Recordset.Close();
            }
            catch (Exception)
            {
            }


            sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " ORDER BY Timestamp DESC;";

            _with8.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with8.ConnectionString = sConnect;
            _with8.RecordSource = sRecSrc;
            if (_with8.Recordset.State != 0)
                _with8.Recordset.Close();
            _with8.Refresh();


            string sDS7SeqLibConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
            string stepIDList = SELECTStepIDFROMSteps(sDS7SeqLibConnect, CurrSeqId);

            sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " AND StepID IN (" + stepIDList + ") ORDER BY [Step#] ASC, StepID ASC, FastenerNum ASC, Timestamp DESC;";

            _with9.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with9.ConnectionString = sConnect;
            _with9.RecordSource = sRecSrc;
            _with9.CacheSize = 4096;
            if (_with9.Recordset.State != 0)
                _with9.Recordset.Close();
            _with9.Refresh();

            sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " AND StepID IN (" + stepIDList + ") ORDER BY StepID ASC, FastenerNum ASC, Timestamp DESC;";

            _with10.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with10.ConnectionString = sConnect;
            _with10.RecordSource = sRecSrc;
            if (_with10.Recordset.State != 0)
                _with10.Recordset.Close();
            _with10.Refresh();

            modDatabase.AppendLogString(string.Format("exit: ActivateRundownsDatabase() {0} {1} {2}", bNewBuild, "!", "!"));
            return true;
        }


        private void StoreRundownData(ref short Sp)
        {
            modDatabase.AppendLogString(string.Format("enter: StoreRundownData() {0} {1} {2}", Sp, "!", "!"));
            if (RunSeqData.SpData[Sp - 1].strDateTimeNew != null)
            {
                if (RunSeqData.SpData[Sp - 1].strDateTimeStored != null)
                {
                    if (RunSeqData.SpData[Sp - 1].strDateTimeNew == RunSeqData.SpData[Sp - 1].strDateTimeStored)
                    {
                        return;
                    }
                }
            }

            try
            {
                MyProject.Forms.fAdo.RundownsStorageCtl = MyProject.Forms.fAdo.RundownsStorageCtl;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.AddNew();
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["SeqId"].Value = CurrSeqId_InBuild;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Step#"].Value = Seq.Step_Renamed;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["StepID"].Value = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["StepID"].Value;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["FastenerNum"].Value = Seq.Fast;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["TorqueUnits"].Value = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["TorqueUnits"].Value;

                object CurrTimeStamp = DateAndTime.Now;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Timestamp"].Value = CurrTimeStamp;


                if (RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value == null)
                    RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value = 1;
                else if (Convert.ToInt32(RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value.ToString()) < -2)
                    RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value = 1;


                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["CycleCount"].Value = RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["IsRerun"].Value = FastData[Seq.iFastCurr].bIsRerun;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["PeakTorque"].Value = RunSeqData.SpData[Sp - 1].PeakTorque.Value;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["FinalAngle"].Value = RunSeqData.SpData[Sp - 1].FinalAngle.Value;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Good"].Value = RunSeqData.SpData[Sp - 1].CycleGood.Value;


                string sTemp = Seq.LastGraphFile;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["GraphFile"].Value = sTemp;


                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["ToolModelNum"].Value = RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].ToolModel.Value;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["ToolSerialNum"].Value = RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].ToolSerialNum.Value;


                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["HighTqLim"].Value = Steps[Seq.Step_Renamed].HighTqLim;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["TargetTorque"].Value = Steps[Seq.Step_Renamed].TargetTorque;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["LowTqLim"].Value = Steps[Seq.Step_Renamed].LowTqLim;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["ThresholdTk"].Value = Steps[Seq.Step_Renamed].ThresholdTk;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["CtlRefTq"].Value = Steps[Seq.Step_Renamed].CtlRefTq;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["DownShiftTk"].Value = Steps[Seq.Step_Renamed].DownShiftTk;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["RunDownSpd"].Value = Steps[Seq.Step_Renamed].RunDownSpd;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["DownShiftSpd"].Value = Steps[Seq.Step_Renamed].DownShiftSpd;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Torque Filter"].Value = Steps[Seq.Step_Renamed].TorqueFilter;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["TargetAng"].Value = Steps[Seq.Step_Renamed].TargetAng;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Ang_H"].Value = Steps[Seq.Step_Renamed].Ang_H;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Ang_L"].Value = Steps[Seq.Step_Renamed].Ang_L;

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["AngleEnable"].Value = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["AngleEnable"].Value;
                if (Steps[Seq.Step_Renamed].bAngleEnabled)
                {
                    MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["PreFasThres"].Value = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["PreFasThres"].Value;
                }

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Update();

                RunSeqData.SpData[Sp - 1].strDateTimeStored = RunSeqData.SpData[Sp - 1].strDateTimeNew;


                FastData[Seq.iFastCurr].TimeStamp = CurrTimeStamp;


                FastData[Seq.iFastCurr].CycleCount = RunSeqData.SpData[Steps[Seq.Step_Renamed].Sp - 1].CycleCount.Value;

                // The new rundown invalidates any earlier audit operation
                //
                FastData[Seq.iFastCurr].bAuditWasRead = false;
                FastData[Seq.iFastCurr].bAuditNotWritten = false;
            }

            catch (Exception ex)
            {
                DisplayException(ex);
            }

            modDatabase.AppendLogString(string.Format("exit: StoreRundownData() {0} {1} {2}", Sp, "!", "!"));
        }


        public string SELECTStepIDFROMSteps(string sConnect, int intCurrSeqId)
        {
            modDatabase.AppendLogString(string.Format("enter: SELECTStepIDFROMSteps() {0} {1} {2}", intCurrSeqId, "!", "!"));
            ADODB.Connection DbaseConnection = null;
            ADODB.Recordset Rs = null;

            StringBuilder str = new StringBuilder();

            try
            {
                DbaseConnection = new ADODB.Connection();
                DbaseConnection.Open(sConnect);
                Rs = new ADODB.Recordset();
                Rs.Open("SELECT StepID FROM Steps WHERE SeqID = " + Conversion.Str(intCurrSeqId) + " AND [Step#] > 0", DbaseConnection, ADODB.CursorTypeEnum.adOpenStatic);
                if (Rs.RecordCount > 0)
                {
                    Rs.MoveFirst();
                    while (!Rs.EOF)
                    {
                        if (str.Length > 0)
                        {
                            str.Append(",");
                        }
                        str.Append(Convert.ToString(Rs.Fields[0].Value));
                        Rs.MoveNext();
                    }
                }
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
            }
            if ((DbaseConnection != null))
            {
                if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                {
                    DbaseConnection.Close();
                }
            }
            modDatabase.AppendLogString(string.Format("exit: SELECTStepIDFROMSteps() {0} {1} {2}", intCurrSeqId, "!", "!"));
            return str.ToString();
        }




        public short BuildStepsArray(ADODB.Recordset adoStepRecs)
        {
            modDatabase.AppendLogString(string.Format("enter: BuildStepsArray() {0} {1} {2}", "!", "!", "!"));
            Steps = new StepInfoType[adoStepRecs.RecordCount + 1];



            short iFastData = 1;
            short st = 1;
            adoStepRecs.MoveFirst();

            while (st <= adoStepRecs.RecordCount)
            {


                Steps[st].StepType = (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING;

                Steps[st].Desc = adoStepRecs.Fields["Description"].Value.ToString();
                Steps[st].StepId = Convert.ToInt32(adoStepRecs.Fields["StepID"].Value);
                Steps[st].FastenerPartNum = adoStepRecs.Fields["FastenerPartNum"].Value.ToString();

                Steps[st].UPC = adoStepRecs.Fields["UPC"].Value.ToString();
                Steps[st].FNA = adoStepRecs.Fields["FNA"].Value.ToString();
                Steps[st].TorqueUnits = adoStepRecs.Fields["TorqueUnits"].Value.ToString();
                Steps[st].nFastenersReqd = Convert.ToInt16(adoStepRecs.Fields["NumberOfFasteners"].Value);
                Steps[st].graph_trace = new bool[Steps[st].nFastenersReqd];

                Steps[st].ToolSpecMode = (short)ToolSpecEnums.TOOLSPECMODE_ANY_CAPABLE;

                if (Convert.ToBoolean(adoStepRecs.Fields["AngleEnable"].Value))
                {
                    Steps[st].bAngleEnabled = true;
                }
                else
                {
                    Steps[st].bAngleEnabled = false;
                }


                Steps[st].nFastenersDone = 0;


                Steps[st].HighTqLim = adoStepRecs.Fields["HighTqLim"].Value;

                Steps[st].TargetTorque = adoStepRecs.Fields["TargetTorque"].Value;

                Steps[st].LowTqLim = adoStepRecs.Fields["LowTqLim"].Value;

                if (CartConfig.GenCfg.AppType == CartConfig.APPTYPE_GM)
                    AdjustForGMStrategy(st);

                Steps[st].HighTqLim_WasChanged = false;
                Steps[st].TargetTorque_WasChanged = false;
                Steps[st].LowTqLim_WasChanged = false;

                Steps[st].TargetAng = adoStepRecs.Fields["TargetAng"].Value;
                Steps[st].TargetAng_WasChanged = false;

                Steps[st].Ang_H = adoStepRecs.Fields["Ang_H"].Value;
                Steps[st].Ang_H_WasChanged = false;

                Steps[st].Ang_L = adoStepRecs.Fields["Ang_L"].Value;
                Steps[st].Ang_L_WasChanged = false;

                Steps[st].bParamsFromToolLib = false;

                Steps[st].ThresholdTk = adoStepRecs.Fields["ThresholdTk"].Value;

                Steps[st].CtlRefTq = adoStepRecs.Fields["CtlRefTq"].Value;

                Steps[st].DownShiftTk = adoStepRecs.Fields["DownShiftTk"].Value;

                Steps[st].RunDownSpd = adoStepRecs.Fields["RunDownSpd"].Value;

                Steps[st].DownShiftSpd = adoStepRecs.Fields["DownShiftSpd"].Value;

                Steps[st].TorqueFilter = adoStepRecs.Fields["Torque Filter"].Value;


                Steps[st].ThresholdTk_WasChanged = false;
                Steps[st].DownShiftTk_WasChanged = false;
                Steps[st].RunDownSpd_WasChanged = false;
                Steps[st].DownShiftSpd_WasChanged = false;
                Steps[st].TorqueFilter_WasChanged = false;
                Steps[st].CtlRefTq_WasChanged = false;


                Steps[st].iFast1st = iFastData;
                iFastData = (short)(iFastData + Steps[st].nFastenersReqd);
                adoStepRecs.MoveNext();
                st = (short)(st + 1);
            }

            modDatabase.AppendLogString(string.Format("exit: BuildStepsArray() {0} {1} {2}", "!", "!", "!"));
            return iFastData;
        }

        public void BuildFastDataArray(ADODB.Recordset adoRundownsRecset, short iFastData)
        {
            modDatabase.AppendLogString(string.Format("enter: BuildFastDataArray() {0} {1} {2}", iFastData, "!", "!"));

            short st = -1;
            if (adoRundownsRecset.RecordCount > 0)
                adoRundownsRecset.MoveFirst();
            int rundowndispalyCount = 0;
            int rundownCount = 0;

            FastData = new FastDataType[iFastData];
            for (short i = 1; i <= Information.UBound(FastData); i++)
            {
                FastData[i].bFastHasRundowns = false;
                FastData[i].bWaitingForRerun = false;
                FastData[i].bAuditNotWritten = false;
                FastData[i].bAuditWasRead = false;
            }

            while (rundowndispalyCount < adoRundownsRecset.RecordCount)
            {
                short St_R = Convert.ToInt16(adoRundownsRecset.Fields["Step#"].Value);

                int StepId_R = Convert.ToInt32(adoRundownsRecset.Fields["StepID"].Value);
                int var = -1;
                try
                {
                    var = Steps[St_R].StepId;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                if (var == StepId_R)
                {
                    st = St_R;
                }
                else
                {
                    bool done = false; 
                    for (short i = 1; i <= Seq.StepsTot && !done; i++)
                    {
                        if (Steps[i].StepId == StepId_R)
                        {
                            st = i;
                            done = true; 
                        }
                    }
                    if(!done)
                    {
                        int iRecordcnt = 0;
                        adoRundownsRecset.MoveNext();
                        while (iRecordcnt++ < adoRundownsRecset.RecordCount)
                        {
                            if (Convert.ToBoolean((int)adoRundownsRecset.Fields["StepID"].Value != StepId_R))
                            {
                                goto NextIteration1;
                            }
                            adoRundownsRecset.MoveNext();
                        }

                        goto NextIteration1;
                    }
                }

                short FastNum = (short)adoRundownsRecset.Fields["FastenerNum"].Value;
                if (FastNum > Steps[st].nFastenersReqd)
                    goto NextRundown;
                iFastData = (short)(Steps[st].iFast1st + FastNum - 1);


                if (!Information.IsDBNull(adoRundownsRecset.Fields["PeakTorque"].Value))
                {
                    FastData[iFastData].bFastHasRundowns = true;


                    FastData[iFastData].CycleCount = adoRundownsRecset.Fields["CycleCount"].Value;

                    FastData[iFastData].TimeStamp = adoRundownsRecset.Fields["Timestamp"].Value;

                    FastData[iFastData].ToolSerialNum = adoRundownsRecset.Fields["ToolSerialNum"].Value;

                    FastData[iFastData].PeakTorque = adoRundownsRecset.Fields["PeakTorque"].Value;

                    FastData[iFastData].FinalAngle = adoRundownsRecset.Fields["FinalAngle"].Value;

                    object CycleGood = adoRundownsRecset.Fields["Good"].Value;
                    if (Convert.ToBoolean(CycleGood))
                    {
                        FastData[iFastData].CycleGood = true;
                    }
                    else
                    {
                        FastData[iFastData].CycleGood = false;
                    }


                    FastData[iFastData].HighTqLim = adoRundownsRecset.Fields["HighTqLim"].Value;

                    FastData[iFastData].TargetTorque = adoRundownsRecset.Fields["TargetTorque"].Value;

                    FastData[iFastData].LowTqLim = adoRundownsRecset.Fields["LowTqLim"].Value;

                    FastData[iFastData].ThresholdTk = adoRundownsRecset.Fields["ThresholdTk"].Value;

                    FastData[iFastData].CtlRefTq = adoRundownsRecset.Fields["CtlRefTq"].Value;

                    FastData[iFastData].DownShiftTk = adoRundownsRecset.Fields["DownShiftTk"].Value;

                    FastData[iFastData].RunDownSpd = adoRundownsRecset.Fields["RunDownSpd"].Value;

                    FastData[iFastData].DownShiftSpd = adoRundownsRecset.Fields["DownShiftSpd"].Value;

                    FastData[iFastData].TorqueFilter = adoRundownsRecset.Fields["Torque Filter"].Value;

                    FastData[iFastData].TargetAng = adoRundownsRecset.Fields["TargetAng"].Value;

                    FastData[iFastData].Ang_H = adoRundownsRecset.Fields["Ang_H"].Value;

                    FastData[iFastData].Ang_L = adoRundownsRecset.Fields["Ang_L"].Value;

                    string strTorqueStatus = "";
                    string bTorqueStatus = "";

                    GetCycleStatusFromResultValues(st, FastData[iFastData].PeakTorque, FastData[iFastData].FinalAngle, ref strTorqueStatus, ref bTorqueStatus);

                    FastData[iFastData].CycleStatus = strTorqueStatus;

                }


            NextRundown:


                adoRundownsRecset.MoveNext();

                while (rundownCount <= adoRundownsRecset.RecordCount)
                {
                    if (Convert.ToInt32(adoRundownsRecset.Fields["StepID"].Value) != StepId_R)
                    {
                        goto NextIteration;
                    }
                    if (Convert.ToInt32(adoRundownsRecset.Fields["FastenerNum"].Value) != FastNum)
                    {
                        goto NextIteration;
                    }
                    adoRundownsRecset.MoveNext();
                    rundownCount++;
                }
            NextIteration:
                rundowndispalyCount++;
                continue;
            NextIteration1:
                rundowndispalyCount++;
                break;

            }
            modDatabase.AppendLogString(string.Format("exit: BuildFastDataArray() {0} {1} {2}", iFastData, "!", "!"));
        }


        public void ShowStepsData(ADODB.Recordset adoStepRecs)
        {
            if (!CheckAccess())
            {
                Dispatcher.Invoke(() => ShowStepsData(adoStepRecs));
                return;
            }

            modDatabase.AppendLogString(string.Format("enter: ShowStepsData() {0} {1} {2}", "!", "!", "!"));

            // Set the number of fasteners completed for each Step
            //
            for (short st = 1; st <= Seq.StepsTot; st++)
            {
                Steps[st].nFastenersDone = GetNumFastenersDone(st);
            }

            //string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            string assemblyName = CartConfig.GetSettingsKey(); 


            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_SEQ, CurrSeq);
            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_SEQID, Convert.ToString(CurrSeqId));
            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_BUILD, CurrBuild);


            Seq.bBuildAndSeqIsOpen = true;
            UpdateCurrentBuildAndSeq();

            Seq.State = (short)States.STATE_STOPPED;
            //Seq.Step_Renamed = 1;
            SetCurrFastFromProgram(1, Seq.Step_Renamed); 

            adoStepRecs.MoveFirst();

            DataTable dataTable = new DataTable();

            System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
            oleAdapter.Fill(dataTable, adoStepRecs);

            var StepTable = new ObservableCollection<StepTableModel>();

            int stepDoneCount = 1;
            foreach (DataRow aRow in dataTable.Rows)
            {
                string description = string.Format("{0} [{1}] {2}UPC:{3}; FNA:{4} {5}{6}", Convert.ToString(aRow["description"]), aRow["torqueunits"], Environment.NewLine, aRow["UPC"], aRow["FNA"], Environment.NewLine, aRow["fastenerpartnum"]);

                StepTable.Add(new StepTableModel
                {
                    Step = aRow["Step#"].ToString(),
                    Description = description.TrimEnd(),
                    PartNumber = aRow["fastenerpartnum"].ToString().Trim(),
                    ReqId = aRow["numberoffasteners"].ToString(),
                    Done = Steps[stepDoneCount].nFastenersDone > 0 ? Steps[stepDoneCount].nFastenersDone.ToString() : null
                });

                stepDoneCount++;
            }

            HighlightCurrentStep(StepTable);

            _ds7TrqCartDataModel.StepTable = StepTable; 

            UpdateDisplayForCurrentState();

            modDatabase.AppendLogString(string.Format("exit: ShowStepsData() {0} {1} {2}", "!", "!", "!"));
        }

        public bool OpenCurrBuildAndSeq(bool bshowmsgs = false, bool bCreateFile = false, short step_number = -1)
        {
            modDatabase.AppendLogString(string.Format("enter: OpenCurrBuildAndSeq() {0} {1} {2}", bshowmsgs, bCreateFile, "!"));
            Seq.bBuildAndSeqIsOpen = false;
            _ = new fAdo();
            _ds7TrqCartDataModel.StepTable.Clear();

            for (int x = 0; x < ToolLib.ToolInfo.Length; ++x)
            {
                ToolLib.ToolInfo[x].intCurrentStepNumber = -1; 
            }

            Seq.State = (short)States.STATE_INITIAL;
            UpdateAvailableUserFunctions();

            if (string.IsNullOrEmpty(CurrBuild))
            {
                UpdateCurrentBuildAndSeq();
                return false;
            }

            string sBuildDataFile = CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.accdb";

            bool bNewBuild = string.IsNullOrEmpty(FileSystem.Dir(sBuildDataFile));
            if (bNewBuild)
            {
                if (!bCreateFile)
                {
                    CurrBuild = "";
                    CurrSeq = "";
                    UpdateCurrentBuildAndSeq();
                    return false;
                }
            }

            try
            {
                string sSequencesDataFile = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";

                if (string.IsNullOrEmpty(FileSystem.Dir(sSequencesDataFile)))
                {
                    FileSystem.FileCopy(CartConfig.GenCfg.SeqLibPath + "Default.DS7SeqLib.accdb", sSequencesDataFile);
                }

                string sConnect = CartConfig.CONN_STR_PART1 + sSequencesDataFile + CartConfig.CONN_STR_PART2;

                string sDS7SeqLibConnect = null;

                if (Util.GetDbFileVersion(ref sConnect) < MIN_DBVER_SEQLIB)
                {
                    Interaction.MsgBox("The Sequence Library file '" + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb' cannot be opened." + Constants.vbCrLf + "Its version is older than is required by the software.");
                }
                else
                {
                    sDS7SeqLibConnect = sConnect;
                }

                var _with4 = MyProject.Forms.fAdo.StepDataCtl;
                var _with5 = MyProject.Forms.fAdo.SeqDataCtl;
                var _with10 = MyProject.Forms.fAdo.RundownsDisplayCtl2;

                string sRecSrc;
                if (CurrSeqId < 0)
                {
                    sRecSrc = "Select top 1 * from Sequences";
                }
                else
                {
                    sRecSrc = "Select * from Sequences where SeqID = " + Conversion.Str(CurrSeqId);
                }

                //MyProject.Forms.frmSplash.lblLog.Text = "Reading sequences"; System.Windows.Forms.Application.DoEvents();

                _with5.CommandType = ADODB.CommandTypeEnum.adCmdText;
                _with5.ConnectionString = sConnect;
                _with5.RecordSource = sRecSrc;
                if (_with5.Recordset.State != 0)
                    _with5.Recordset.Close();
                _with5.Refresh();
                _with5.Recordset.MoveFirst();

                CurrSeqId = (int)_with5.Recordset.Fields["SeqID"].Value;
                CurrSeq = _with5.Recordset.Fields["Description"].Value.ToString();

                CurrSeqCat1 = _with5.Recordset.Fields["Category1Label"].Value.ToString();
                CurrSeqCat2 = _with5.Recordset.Fields["Category2Label"].Value.ToString();
                CurrSeqCat3 = _with5.Recordset.Fields["Category3Label"].Value.ToString();
                CurrSeqCat4 = _with5.Recordset.Fields["Category4Label"].Value.ToString();


                //MyProject.Forms.frmSplash.lblLog.Text = "Reading Steps"; System.Windows.Forms.Application.DoEvents();

                sRecSrc = "Select * from Steps where SeqID = " + Conversion.Str(CurrSeqId) + " AND [Step#] > 0 Order by [Step#] Asc;";

                _with4.CommandType = ADODB.CommandTypeEnum.adCmdText;
                _with4.ConnectionString = sConnect;
                _with4.RecordSource = sRecSrc;
                if (_with4.Recordset.State != 0)
                    _with4.Recordset.Close();
                _with4.Refresh();
                if (!(_with4.Recordset.RecordCount > 0))
                {
                    if (bshowmsgs)
                        Interaction.MsgBox("Sequence \"" + CurrSeq + "\" has no steps." + Constants.vbCrLf + "Add steps or select a different sequence.", MsgBoxStyle.Exclamation);
                    CurrSeq = "";
                    UpdateCurrentBuildAndSeq();
                    return false;
                }

                Seq.StepsTot = (short)MyProject.Forms.fAdo.StepDataCtl.Recordset.RecordCount;
                Seq.Step_Renamed = (step_number > 0 && step_number <= Seq.StepsTot)? step_number: (short)1;

                //MyProject.Forms.frmSplash.lblLog.Text = "Activating rundowns"; System.Windows.Forms.Application.DoEvents();

                if (!ActivateRundownsDatabase(sBuildDataFile, bNewBuild, bshowmsgs))
                {
                    return false;
                }

                //MyProject.Forms.frmSplash.lblLog.Text = "Building internal storage"; System.Windows.Forms.Application.DoEvents();

                BuildFastDataArray(_with10.Recordset, BuildStepsArray(_with4.Recordset));


                ShowStepsData(_with4.Recordset);

                //MyProject.Forms.frmSplash.lblLog.Text = "Read Database Ok"; System.Windows.Forms.Application.DoEvents();

                UpdateBuildList();
                UpdateProgramsList();

                LoadConnectivityStatusView();

                Seq.bBuildAndSeqIsOpen = true;

            }
            catch (Exception ex)
            {
                DisplayException(ex);
                return false;
            }

            modDatabase.AppendLogString(string.Format("exit: OpenCurrBuildAndSeq() {0} {1} {2}", bshowmsgs, bCreateFile, "!"));
            return true;
        }


        public List<string> ExtractProgramsFromSequences()
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractProgramsFromSequences() {0} {1} {2}", "!", "!", "!"));
            List<string> aList = new List<string>();
            try
            {

                string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
                string sRecSrc = "select distinct Category1Label from Sequences where Category4Label<>''";

                var _with5 = MyProject.Forms.fAdo.SeqDataCtl;

                // MyProject.Forms.frmSplash.lblLog.Text = "Reading sequences"; System.Windows.Forms.Application.DoEvents();

                _with5.CommandType = ADODB.CommandTypeEnum.adCmdText;
                _with5.ConnectionString = sConnect;
                _with5.RecordSource = sRecSrc;
                _with5.Refresh();

                _with5.Recordset.MoveFirst();
                for (int r = 0; r < _with5.Recordset.RecordCount; ++r)
                {
                    aList.Add(_with5.Recordset.Fields["Category1Label"].Value.ToString());
                    _with5.Recordset.MoveNext();
                }
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
            modDatabase.AppendLogString(string.Format("exit: ExtractProgramsFromSequences() {0} {1} {2}", "!", "!", "!"));
            return aList;
        }

        public List<string> ExtractAreasFromSequences(string sProgram)
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));
            List<string> aList = new List<string>();
            try
            {

                string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb" + CartConfig.CONN_STR_PART2;
                string sRecSrc = String.Format("select distinct Category4Label from Sequences sq where Category1Label='{0}' and 0 < (select count(*) from Steps st where st.SeqID=sq.SeqID)", sProgram);

                var _with5 = MyProject.Forms.fAdo.SeqDataCtl;

                //MyProject.Forms.frmSplash.lblLog.Text = "Reading sequences"; System.Windows.Forms.Application.DoEvents();

                _with5.CommandType = ADODB.CommandTypeEnum.adCmdText;
                _with5.ConnectionString = sConnect;
                _with5.RecordSource = sRecSrc;
                _with5.Refresh();

                _with5.Recordset.MoveFirst();
                for (int r = 0; r < _with5.Recordset.RecordCount; ++r)
                {
                    aList.Add(_with5.Recordset.Fields["Category4Label"].Value.ToString());
                    _with5.Recordset.MoveNext();
                }

            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
            modDatabase.AppendLogString(string.Format("exit: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));
            return aList;
        }

        public bool BuildFileLock()
        {
            if (BuildFileInUse(CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.accdb"))
            {
                return false;
            }

            return true;

        }


        public void BuildFileRelease()
        {
            try
            {
                string sSentryFileName = CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.laccdb";

                if (!string.IsNullOrEmpty(FileSystem.Dir(sSentryFileName)))
                {
                    FileSystem.Kill(sSentryFileName);
                }
                return;
            }
            catch (Exception)
            {
            }


        }


        private bool BuildFileInUse(string sFile)
        {
            try
            {
                FileSystem.FileClose(1);
            }
            catch (Exception)
            {
            }
            try
            {
                string sSentryFileName = Util.TrimLastExtensionFromFilename(sFile) + ".txt";
                FileSystem.FileOpen(1, sSentryFileName, OpenMode.Output, OpenAccess.Default, OpenShare.LockReadWrite);
                return false;
            }
            catch (Exception)
            {
                return true;
            }

        }


    }
}
