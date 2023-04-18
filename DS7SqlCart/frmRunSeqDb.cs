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
using DS7TrqCartSql;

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

                Seq.State = (short)States.STATE_CLOSED;

                UpdateAvailableUserFunctions();

                sAdoCtlName = "RundownsStorageCtl";
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Close();
                sAdoCtlName = "RundownsDisplayCtl";
                MyProject.Forms.fAdo.RundownsDisplayCtl.Recordset.Close();
                sAdoCtlName = "RundownsDisplayCtl2";
                MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset.Close();
                sAdoCtlName = "RundownsDisplayCtl3";
                MyProject.Forms.fAdo.RundownsDisplayCtl3.Recordset.Close();

                rundownRecordset.Close();

                MyProject.Forms.fAdo.Close();


                BuildFileRelease();
            }
            catch (Exception)
            {
                Debug.Print("**** CloseDbFiles:: Error closing \"" + sAdoCtlName + "\"" + Constants.vbCrLf + "#" + Information.Err().Number + ": " + "Source = " + Information.Err().Source + "; " + "\"" + Information.Err().Description + "\"");
            }
            modDatabase.AppendLogString(string.Format("exit: CloseDbFiles() {0} {1} {2}", "!", "!", "!"));
        }

        public int LingGetSeqIdFromCategory3Label(string cat3Label)
        {
            int seqId = -1;
            try
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var seqIds =
                        from sequence in ctx.Sequences
                        where (sequence.Category3Label == cat3Label)
                        select sequence.SeqID;

                    var arrSequences = seqIds.ToArray();
                    if (arrSequences.Length > 0)
                    {
                        seqId = arrSequences[0];
                    }
                }
            }
            catch (Exception)
            {
            }
            return seqId;
        }

        public bool LinqActivateSeqID(string seqId, string cat1Label = "", string cat4Label = "")
        {
            modDatabase.AppendLogString(string.Format("enter: LinqActivateSeqID() {0} {1} {2}", seqId, cat1Label, cat4Label));

            int intseqId = 0;

            if (seqId.Length > 0)
            {
                try
                {
                    intseqId = Int32.Parse(seqId);
                    using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                    {
                        ctx.Log = Console.Out;
                        var seqIds =
                            from sequence in ctx.Sequences
                            where (sequence.SeqID == intseqId)
                            select
                            new
                            {
                                sequence.SeqID,
                                sequence.Category1Label,
                                sequence.Category2Label,
                                sequence.Category3Label,
                                sequence.Category4Label,
                                sequence.Description
                            };

                        var recSequence = seqIds.SingleOrDefault();

                        if (recSequence != null)
                        {

                            intseqId = recSequence.SeqID;
                            if (App.MainWindow.qRCodeWindowTracker.IsTriggered)
                            {
                                string newQRCode = string.Copy(recSequence.Category3Label);
                                App.RunSeqCtrl.qrCodeGeneratorControlWindow.ShowQRCode(newQRCode, QRCoder.QRCodeGenerator.ECCLevel.Q, newQRCode);
                                App.RunSeqCtrl.resetQRCodeText();
                                App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Text = "";
                                App.RunSeqCtrl.qrCodeGeneratorControlWindow.SetupQRCodeScan();
                            }
                            SetCurrSeqCat(recSequence.Category1Label, recSequence.Category2Label, recSequence.Category3Label, recSequence.Category4Label);

                            CurrSeqId = recSequence.SeqID;
                            CurrSeq = recSequence.Description;
                        }
                        else
                        {
                            intseqId = 0;
                        }
                    }
                }
                catch (Exception)
                {
                    intseqId = 0;
                }
            }
            if (intseqId <= 0)
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var seqIds =
                        from sequence in ctx.Sequences
                        where (cat1Label.Length == 0 || sequence.Category1Label == cat1Label) && (cat4Label.Length == 0 || sequence.Category4Label == cat4Label)
                        orderby sequence.SeqID
                        select
                        new
                        {
                            sequence.SeqID,
                            sequence.Category1Label,
                            sequence.Category2Label,
                            sequence.Category3Label,
                            sequence.Category4Label,
                            sequence.Description
                        };

                    var recSequence = seqIds.Take(1).SingleOrDefault();
                    if (recSequence != null)
                    {
                        intseqId = recSequence.SeqID;
                        if (App.MainWindow.qRCodeWindowTracker.IsTriggered)
                        {
                            string newQRCode = string.Copy(recSequence.Category3Label);
                            App.RunSeqCtrl.qrCodeGeneratorControlWindow.ShowQRCode(newQRCode, QRCoder.QRCodeGenerator.ECCLevel.Q, newQRCode);
                            App.RunSeqCtrl.resetQRCodeText();
                            App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Text = "";
                            App.RunSeqCtrl.qrCodeGeneratorControlWindow.SetupQRCodeScan();
                        }
                        SetCurrSeqCat(recSequence.Category1Label, recSequence.Category2Label, recSequence.Category3Label, recSequence.Category4Label);

                        CurrSeqId = recSequence.SeqID;
                        CurrSeq = recSequence.Description;
                    }
                    else
                    {
                        MessageBox.Show($"Impossible to select {cat1Label}:{cat4Label}\r\nDisregard current selection");
                    }
                }
            }

            bool rc = false;
            try
            {
                rc = LinqBuildStepsAndDataArray(intseqId);
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            modDatabase.AppendLogString(string.Format("exit: LinqActivateSeqID() {0} {1} {2}", seqId, cat1Label, cat4Label));

            return rc;
        }

        public bool LinqBuildStepsAndDataArray(int intseqId)
        {
            modDatabase.AppendLogString(string.Format("enter: LinqBuildStepsAndDataArray() {0}", intseqId));

            if (intseqId == 0)
            {
                intseqId = CurrSeqId;
            }

            bool rc = false;
            using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
            {
                ctx.Log = Console.Out;
                var seqWithSteps =
                    from sequence in ctx.Sequences
                    where sequence.SeqID == intseqId
                    join step in ctx.Steps on sequence.SeqID equals step.SeqID
                    where step.Step_ > 0 && step.Archived == false
                    orderby sequence.SeqID, step.Step_
                    select new { sequence, step };

                var StepTable = new ObservableCollection<StepTableModel>();
                int stepDoneCount = 1;

                Seq.StepsTot = (short)seqWithSteps.Count();

                Steps = new StepInfoType[Seq.StepsTot + 1];

                short iFastData = 1;
                short st = 1;
                foreach (var aRec in seqWithSteps)
                {
                    Step aStep = aRec.step;
                    if (aStep.Step_ <= 0)
                    {
                        continue;
                    }

                    Steps[st].StepType = (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING;

                    Steps[st].Desc = aStep.Description;
                    Steps[st].StepId = aStep.StepID;
                    Steps[st].Step_ = aStep.Step_;
                    Steps[st].FastenerPartNum = aStep.FastenerPartNum;

                    Steps[st].UPC = aStep.UPC;
                    Steps[st].FNA = aStep.FNA;
                    Steps[st].TorqueUnits = aStep.TorqueUnits;
                    Steps[st].nFastenersReqd = (short)(aStep.NumberOfFasteners ?? 0);

                    Steps[st].graph_trace = null; //new bool[Steps[st].nFastenersReqd];

                    Steps[st].ToolSpecMode = (short)ToolSpecEnums.TOOLSPECMODE_ANY_CAPABLE;

                    Steps[st].bAngleEnabled = aStep.AngleEnable == true;


                    Steps[st].nFastenersDone = 0;


                    Steps[st].HighTqLim = aStep.HighTqLim;

                    Steps[st].TargetTorque = aStep.TargetTorque;

                    Steps[st].LowTqLim = aStep.LowTqLim;

                    if (CartConfig.GenCfg.AppType == CartConfig.APPTYPE_GM)
                    {
                        AdjustForGMStrategy(st);
                    }

                    Steps[st].HighTqLim_WasChanged = false;
                    Steps[st].TargetTorque_WasChanged = false;
                    Steps[st].LowTqLim_WasChanged = false;

                    Steps[st].TargetAng = aStep.TargetAng;
                    Steps[st].TargetAng_WasChanged = false;

                    Steps[st].Ang_H = aStep.Ang_H;
                    Steps[st].Ang_H_WasChanged = false;

                    Steps[st].Ang_L = aStep.Ang_L;
                    Steps[st].Ang_L_WasChanged = false;

                    Steps[st].bParamsFromToolLib = false;

                    Steps[st].PreFasThres = aStep.PreFasThres;

                    Steps[st].ThresholdTk = aStep.ThresholdTk;

                    Steps[st].CtlRefTq = aStep.CtlRefTq;

                    Steps[st].DownShiftTk = aStep.DownShiftTk;

                    Steps[st].RunDownSpd = aStep.RunDownSpd;

                    Steps[st].DownShiftSpd = aStep.DownShiftSpd;

                    Steps[st].TorqueFilter = aStep.Torque_Filter;

                    Steps[st].CCW = aStep.CCW == true;
                    Steps[st].Archived = aStep.Archived == true;


                    Steps[st].ThresholdTk_WasChanged = false;
                    Steps[st].DownShiftTk_WasChanged = false;
                    Steps[st].RunDownSpd_WasChanged = false;
                    Steps[st].DownShiftSpd_WasChanged = false;
                    Steps[st].TorqueFilter_WasChanged = false;
                    Steps[st].CtlRefTq_WasChanged = false;

                    //aStep.Description = Regex.Replace(aStep.Description, "[^a-zA-Z0-9_.%@#$!-+ \"\']+", "", RegexOptions.Compiled);
                    aStep.Description = Regex.Replace(aStep.Description, "[\r\n]+", "", RegexOptions.Compiled);

                    string fastenerSpec = aStep.FastenerPartNum;

                    if (myComm.GetPSetNumberFromStepSpec(fastenerSpec) > -1)
                    {
                        fastenerSpec = $"Torque Wrench {fastenerSpec}";
                    }
                    else
                    {
                        fastenerSpec = $"PSET {st} for Torque Wrench";
                    }

                    string description = string.Format("{0}{1}{2} {3} {4} {5}{6}{7}", aStep.Description, Environment.NewLine, aStep.UPC, aStep.FNA, aStep.TargetTorque, aStep.TorqueUnits, Environment.NewLine, fastenerSpec);

                    if (!Steps[st].Archived)
                    {
                        StepTable.Add(new StepTableModel
                        {
                            Step = $"{aStep.Step_:D}",
                            Description = description.TrimEnd(),
                            PartNumber = aStep.FastenerPartNum.Trim(),
                            ReqId = $"{aStep.NumberOfFasteners:D}",
                            Done = Steps[stepDoneCount].nFastenersDone > 0 ? Steps[stepDoneCount].nFastenersDone.ToString() : null
                        });

                        stepDoneCount++;

                        Steps[st].iFast1st = iFastData;
                        iFastData = (short)(iFastData + Steps[st].nFastenersReqd);

                        ++st;
                    }
                }

                try
                {
                    if (!ActivateRundownsDatabase(CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.accdb"))
                    {
                        rc = false;
                    }
                    else
                    {
                        if (DS7Cart.MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset.State != 0)
                        {
                            BuildFastDataArray(DS7Cart.MyProject.Forms.fAdo.RundownsDisplayCtl2.Recordset, iFastData);

                            modCommunicationStatus.pintOPSequenceSelected = CurrSeqId;

                            int current_step_index = Seq.StepsTot;

                            for (st = 1; st <= Seq.StepsTot; st++)
                            {
                                Steps[st].nFastenersDone = GetNumFastenersDone(st);
                                if (Steps[st].nFastenersDone != Steps[st].nFastenersReqd && current_step_index != st)
                                {
                                    current_step_index = st;
                                }
                            }

                            Seq.bStepEnableOn = Steps[current_step_index].nFastenersDone != Steps[current_step_index].nFastenersReqd;
                            int fastener_index = Convert.ToInt32(Seq.Fast - 1);
                            int fastener_table_count = _ds7TrqCartDataModel.FastTable.Count();
                            if (fastener_table_count > 0 && fastener_index >= 0 && fastener_index <= fastener_table_count)
                            {
                                Seq.bStepEnableOn = _ds7TrqCartDataModel.FastTable[fastener_index].OK != checkmarksmallimage;
                            }
                            rc = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    DisplayException(ex);
                }

                StepTableAdjustDoneFlag(StepTable);

                _ds7TrqCartDataModel.StepTable = StepTable;
            }

            modDatabase.AppendLogString(string.Format("exit: LinqBuildStepsAndDataArray() {0}", intseqId));

            return rc;
        }
        public bool ActivateRundownsDatabase(string sBuildDataFile)
        {
            modDatabase.AppendLogString(string.Format("enter: ActivateRundownsDatabase() {0}", sBuildDataFile));

            Util.CheckCreateDbFileFromTemplate(sBuildDataFile, CartConfig.GenCfg.BuildDataPath + "DS7BuildData Template.accdb");

            // Create a new Build database file if necessary
            //
            string sConnect = CartConfig.CONN_STR_PART1 + sBuildDataFile + CartConfig.CONN_STR_PART2;

            var _with8 = MyProject.Forms.fAdo.RundownsStorageCtl;
            var _with9 = MyProject.Forms.fAdo.RundownsDisplayCtl;
            var _with10 = MyProject.Forms.fAdo.RundownsDisplayCtl2;
            var _with11 = MyProject.Forms.fAdo.RundownsDisplayCtl3;

            CurrSeqId_InBuild = CurrSeqId;

            bool recordsetCreated = _with8.Recordset.ActiveConnection != null && _with8.Recordset.State != 0;
            try
            {
                if (recordsetCreated)
                    _with8.Recordset.Close();
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
            recordsetCreated = _with9.Recordset.ActiveConnection != null && _with9.Recordset.State != 0;
            try
            {
                if (recordsetCreated)
                    _with9.Recordset.Close();
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            string stepIDList = SELECTStepIDFROMSteps(CurrSeqId);
            try
            {
                string sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " ORDER BY Timestamp DESC;";

                _with8.CommandType = ADODB.CommandTypeEnum.adCmdText;
                _with8.ConnectionString = sConnect;
                _with8.RecordSource = sRecSrc;
                if (_with8.Recordset.State != 0)
                    _with8.Recordset.Close();
                _with8.Refresh();

                if (stepIDList != "")
                {
                    sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " AND [StepID] IN (" + stepIDList + ") ORDER BY [Step#] ASC, StepID ASC, FastenerNum ASC, Timestamp DESC;";

                    _with9.CommandType = ADODB.CommandTypeEnum.adCmdText;
                    _with9.ConnectionString = sConnect;
                    _with9.RecordSource = sRecSrc;
                    _with9.CacheSize = 4096;
                    if (_with9.Recordset.State != 0)
                        _with9.Recordset.Close();
                    _with9.Refresh();

                    sRecSrc = "SELECT * FROM Rundowns WHERE [SeqID] = " + Conversion.Str(CurrSeqId_InBuild) + " AND [StepID] IN (" + stepIDList + ") ORDER BY StepID ASC, FastenerNum ASC, Timestamp DESC;";

                    _with10.CommandType = ADODB.CommandTypeEnum.adCmdText;
                    _with10.ConnectionString = sConnect;
                    _with10.RecordSource = sRecSrc;
                    if (_with10.Recordset.State != 0)
                        _with10.Recordset.Close();
                    _with10.Refresh();
                }

                sRecSrc = "SELECT * FROM Rundowns ORDER BY StepID ASC, FastenerNum ASC, Timestamp DESC;";

                RefreshRundownTable(_with11);
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }


            modDatabase.AppendLogString(string.Format("exit: ActivateRundownsDatabase() {0}", sBuildDataFile));
            return true;
        }

        public void RefreshRundownTable(VB.Compatibility.VB6.ADODC _with11_original)
        {
            var _with11 = new ADODB.Recordset();
            _with11.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
            string sBuildDataFile = CartConfig.GenCfg.BuildDataPath + CurrBuild + ".DS7BuildData.accdb";
            string sConnect = CartConfig.CONN_STR_PART1 + sBuildDataFile + CartConfig.CONN_STR_PART2;
            string sRecSrc = "SELECT * FROM Rundowns ORDER BY StepID ASC, FastenerNum ASC, Timestamp DESC;";

            List<Tuple<int, int>> archived_step_ids = new List<Tuple<int, int>>();

            using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
            {
                ctx.Log = Console.Out;
                var steps =
                    from step in ctx.Steps
                    where step.Step_ > 0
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

            _with11_original.CommandType = ADODB.CommandTypeEnum.adCmdText;
            _with11_original.ConnectionString = sConnect;
            _with11_original.RecordSource = sRecSrc;
            if (_with11_original.Recordset.State != 0)
                _with11_original.Recordset.Close();
            _with11_original.Refresh();

            int recordCount = _with11_original.Recordset.RecordCount;

            if (_with11.State == (int)ADODB.ObjectStateEnum.adStateClosed)
            {
                _with11.Open(sRecSrc, sConnect, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic, -1);
            }

            int counter = 0;

            // loop through the original Recordset and copy only the desired records to the new Recordset
            if (!_with11.EOF)
            {
                _with11.MoveFirst();
            }
            while (!_with11.EOF && counter < recordCount)
            {
                bool shouldDelete = false;
                foreach (Tuple<int, int> step in archived_step_ids)
                {
                    if (Convert.ToInt32(_with11.Fields["StepID"].Value) == step.Item1 && Convert.ToInt32(_with11.Fields["Step#"].Value) == step.Item2)
                    {
                        shouldDelete = true;
                        break;
                    }
                }
                if (shouldDelete)
                {
                    _with11.Delete();
                }

                _with11.MoveNext();
                counter += 1;
            }

            if (_with11_original.Recordset.State == (int)ADODB.ObjectStateEnum.adStateOpen)
            {
                _with11_original.Recordset.Close();
            }
            if (_with11.State == (int)ADODB.ObjectStateEnum.adStateOpen)
            {
                _with11.Close();
            }

            App.RunSeqCtrl.rundownRecordset = _with11;
        }

        private void StoreRundownResults2DbDebug(ref short Sp)
        {
            modDatabase.AppendLogString(string.Format("enter: StoreRundownResults2Db() {0} {1} {2}", Sp, "!", "!"));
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
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["StepID"].Value = Steps[Seq.Step_Renamed].StepId;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["FastenerNum"].Value = Seq.Fast;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Barcode"].Value = CurrSeqCat3;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Category4Label"].Value = CurrSeqCat4;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Description"].Value = Steps[Seq.Step_Renamed].Desc;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["TorqueUnits"].Value = Steps[Seq.Step_Renamed].TorqueUnits;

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

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["AngleEnable"].Value = Steps[Seq.Step_Renamed].bAngleEnabled;
                if (Steps[Seq.Step_Renamed].bAngleEnabled)
                {
                    MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["PreFasThres"].Value = Steps[Seq.Step_Renamed].PreFasThres;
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

            modDatabase.AppendLogString(string.Format("exit: StoreRundownResults2Db() {0} {1} {2}", Sp, "!", "!"));
        }


        private void StoreRundownResults2Db(ref short Sp)
        {
            modDatabase.AppendLogString(string.Format("enter: StoreRundownResults2Db() {0} {1} {2}", Sp, "!", "!"));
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
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["StepID"].Value = Steps[Seq.Step_Renamed].StepId;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["FastenerNum"].Value = Seq.Fast;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Barcode"].Value = CurrSeqCat3;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Category4Label"].Value = CurrSeqCat4;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["Description"].Value = Steps[Seq.Step_Renamed].Desc;
                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["TorqueUnits"].Value = Steps[Seq.Step_Renamed].TorqueUnits;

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

                MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["AngleEnable"].Value = Steps[Seq.Step_Renamed].bAngleEnabled;
                if (Steps[Seq.Step_Renamed].bAngleEnabled)
                {
                    MyProject.Forms.fAdo.RundownsStorageCtl.Recordset.Fields["PreFasThres"].Value = Steps[Seq.Step_Renamed].PreFasThres;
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

            modDatabase.AppendLogString(string.Format("exit: StoreRundownResults2Db() {0} {1} {2}", Sp, "!", "!"));
        }


        public string SELECTStepIDFROMSteps(int intCurrSeqId)
        {
            StringBuilder str = new StringBuilder();

            modDatabase.AppendLogString(string.Format("enter: SELECTStepIDFROMSteps() {0} {1} {2}", intCurrSeqId, "!", "!"));

            using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
            {
                ctx.Log = Console.Out;
                var steps =
                    from step in ctx.Steps
                    where step.Step_ > 0 && step.SeqID == intCurrSeqId && step.Archived == false
                    orderby step.Step_
                    select step.StepID;

                foreach (var Step in steps)
                {
                    if (str.Length > 0)
                    {
                        str.Append(",");
                    }
                    str.Append($"{Step}");
                }
            }

            modDatabase.AppendLogString(string.Format("exit: SELECTStepIDFROMSteps() {0} {1} {2}", intCurrSeqId, "!", "!"));
            return str.ToString();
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

                short FastNum = (short)adoRundownsRecset.Fields["FastenerNum"].Value;

                int var = -1;
                try
                {
                    var = Steps[St_R].StepId;
                }
                catch
                {
                    goto NextRundown;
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
                    if (!done)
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

                if (FastNum > Steps[st].nFastenersReqd)
                    goto NextRundown;
                iFastData = (short)(Steps[st].iFast1st + FastNum - 1);


                if (!Information.IsDBNull(adoRundownsRecset.Fields["PeakTorque"].Value))
                {
                    bool should_update_fastener = true;
                    if (FastData[iFastData].TimeStamp != null && DateTime.Compare((DateTime)FastData[iFastData].TimeStamp, (DateTime)adoRundownsRecset.Fields["Timestamp"].Value) != -1)
                    {
                        should_update_fastener = false;
                    }

                    if (should_update_fastener)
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

        public void LinqShowStepsData()
        {
            if (!CheckAccess())
            {
                Dispatcher.Invoke(() => LinqShowStepsData());
                return;
            }

            modDatabase.AppendLogString(string.Format("enter: LinqShowStepsData() {0} {1} {2}", "!", "!", "!"));


            //string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            string assemblyName = CartConfig.GetSettingsKey();


            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_SEQ, CurrSeq);
            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_SEQID, Convert.ToString(CurrSeqId));
            Interaction.SaveSetting(assemblyName, CartConfig.CURRENT_SETTINGS_SECTION, CartConfig.LAST_BUILD, CurrBuild);


            Seq.bBuildAndSeqIsOpen = true;

            UpdateCurrentBuildAndSeq();

            List<string> program_list = ExtractProgramsFromSequences();
            List<string> assembly_list = ExtractStationsFromSequences();

            if (program_list.Count() == 0 || assembly_list.Count() == 0)
            {
                ClearStepAndFastTableData(program_list, assembly_list);
            }

            Seq.State = (short)States.STATE_STOPPED;

            UpdateDisplayForCurrentState();

            modDatabase.AppendLogString(string.Format("exit: LinqShowStepsData() {0} {1} {2}", "!", "!", "!"));
        }

        public bool LinqOpenCurrBuildAndSeq(short step_number = -1, int sequence_number = -1)
        {
            bool intialLoad = sequence_number == -1;

            modDatabase.AppendLogString(string.Format("enter: LinqOpenCurrBuildAndSeq() {0} {1}", step_number, sequence_number));
            Seq.bBuildAndSeqIsOpen = false;

            Seq.State = (short)States.STATE_INITIAL;
            UpdateAvailableUserFunctions();

            try
            {
                lock (Seq) // Lock(Seq)
                {
                    _ds7TrqCartDataModel.StepTable.Clear();

                    for (int x = 0; x < ToolLib.ToolInfo.Length; ++x)
                    {
                        ToolLib.ToolInfo[x].intCurrentStepNumber = -1;
                    }

                    if (sequence_number == -1)
                    {
                        sequence_number = CurrSeqId;
                    }


                    LinqActivateSeqID($"{sequence_number:D}");

                    Seq.Step_Renamed = (step_number > 0 && step_number <= Seq.StepsTot) ? step_number : (short)1;

                    SetCurrFastFromProgram(1, Seq.Step_Renamed);

                    App.RunSeqCtrl.stepTable.SelectedIndex = Seq.Step_Renamed - 1;

                    if (intialLoad)
                    {
                        UpdateBuildList();
                        UpdateProgramsList();
                        LoadConnectivityStatusView();
                    }

                    OnSequencesSelectedIndexChanged(CurrSeqCat1);
                }


                Seq.bBuildAndSeqIsOpen = true;


                Dispatcher.BeginInvoke((Action)delegate () {
                    App.RunSeqCtrl.stepTable.SelectedIndex = Seq.Step_Renamed - 1;
                    App.RunSeqCtrl.stepTable.Focus();
                });

            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            modDatabase.AppendLogString(string.Format("exit: LinqOpenCurrBuildAndSeq() {0} {1}", step_number, sequence_number));
            return true;
        }

        public List<string> ExtractProgramsFromSequences()
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractProgramsFromSequences() {0} {1} {2}", "!", "!", "!"));
            List<string> aList = new List<string>();
            int nTries = 2;
            if (CartConfig.CurrCfg.SeqLibRemoteSQLfile == CartConfig.CurrCfg.SeqLibSQLfile)
            {
                nTries = 1;
            }
            for (int nCount = 0; nCount < nTries; ++nCount)
            {
                try
                {
                    using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibRemoteSQLfile))
                    {
                        ctx.Log = Console.Out;
                        var seqs =
                            from sequence in ctx.Sequences
                            where sequence.Category4Label != "" && sequence.Category1Label.Contains(SelBuild)
                            join step in ctx.Steps on sequence.SeqID equals step.SeqID
                            where step.Archived == false
                            orderby sequence.Category1Label
                            select sequence.Category1Label;

                        List<string> category1Labels = new List<string>();

                        foreach (var label in seqs)
                        {
                            if (category1Labels.Contains(label))
                            {
                                continue;
                            } else
                            {
                                category1Labels.Add(label);
                                aList.Add(label);
                            }
                        }
                    }

                    nCount = nTries;
                }
                catch (Exception ex)
                {
                    CartConfig.CurrCfg.SeqLibRemoteSQLfile = CartConfig.CurrCfg.SeqLibSQLfile;
                    if (nCount > 0)
                    {
                        DisplayException(ex);
                    }
                }
            }
            modDatabase.AppendLogString(string.Format("exit: ExtractProgramsFromSequences() {0} {1} {2}", "!", "!", "!"));
            return aList;
        }

        public List<string> ExtractStationsFromSequences()
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractStationsFromSequences() {0} {1} {2}", "!", "!", "!"));
            List<string> aList = new List<string>();
            int nTries = 2;
            if (CartConfig.CurrCfg.SeqLibRemoteSQLfile == CartConfig.CurrCfg.SeqLibSQLfile)
            {
                nTries = 1;
            }
            for (int nCount = 0; nCount < nTries; ++nCount)
            {
                try
                {
                    using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibRemoteSQLfile))
                    {
                        ctx.Log = Console.Out;
                        var seqs =
                            from sequence in ctx.Sequences
                            where sequence.Category4Label != "" && sequence.Category1Label.Contains(SelBuild) && CurrSeqCat1 != "" && sequence.Category1Label == SelProgram
                            join step in ctx.Steps on sequence.SeqID equals step.SeqID
                            where step.Archived == false
                            orderby sequence.Category1Label
                            select sequence.Category4Label;

                        List<string> category4Labels = new List<string>();

                        foreach (var label in seqs)
                        {
                            if (category4Labels.Contains(label))
                            {
                                continue;
                            }
                            else
                            {
                                category4Labels.Add(label);
                                aList.Add(label);
                            }
                        }
                    }

                    nCount = nTries;
                }
                catch (Exception ex)
                {
                    CartConfig.CurrCfg.SeqLibRemoteSQLfile = CartConfig.CurrCfg.SeqLibSQLfile;
                    if (nCount > 0)
                    {
                        DisplayException(ex);
                    }
                }
            }
            modDatabase.AppendLogString(string.Format("exit: ExtractStationsFromSequences() {0} {1} {2}", "!", "!", "!"));
            return aList;
        }

        public List<string> ExtractAreasFromSequences(string sProgram)
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));

            List<string>[] aList = new List<string>[2] {
                new List<string>(),
                new List<string> ()
            };

            List<Tuple<string, DateTime>>[] aListOfTuples = new List<Tuple<string, DateTime>>[2] {
                new List<Tuple<string, DateTime>>(),
                new List<Tuple<string, DateTime>>()
            };

            int nCount = 0;
            if (CartConfig.CurrCfg.SeqLibRemoteSQLfile == CartConfig.CurrCfg.SeqLibSQLfile)
            {
                nCount = 1;
            }

            string[] connectString = new string[2] {
                CartConfig.CurrCfg.SeqLibRemoteSQLfile,
                CartConfig.CurrCfg.SeqLibSQLfile
            };

            for (; nCount < 2; ++nCount)
            {
                try
                {
                    using (var ctx = new DS7CartSequencesDataContext(connectString[nCount]))
                    {
                        ctx.Log = Console.Out;
                        var seqs =
                            from sequence in ctx.Sequences
                            where sequence.Category1Label == sProgram
                            join step in ctx.Steps on sequence.SeqID equals step.SeqID
                            where step.Archived == false
                            orderby sequence.Category4Label
                            select new
                            {
                                sequence.Category4Label,
                                sequence.ModificationDate
                            };

                        foreach (var label in seqs.Distinct())
                        {
                            aList[nCount].Add(label.Category4Label);
                            aListOfTuples[nCount].Add(new Tuple<string, DateTime>(label.Category4Label, Convert.ToDateTime(label.ModificationDate)));
                        }
                    }

                    aList[nCount] = aList[nCount].Distinct().ToList();
                }
                catch (Exception ex)
                {
                    aList[nCount].Clear();
                    if (nCount > 0)
                    {
                        DisplayException(ex);
                        CartConfig.CurrCfg.SeqLibSQLfile = CartConfig.CurrCfg.SeqLibRemoteSQLfile;
                    }
                    else
                    {
                        CartConfig.CurrCfg.SeqLibRemoteSQLfile = CartConfig.CurrCfg.SeqLibSQLfile;
                    }
                }
            }

            if (aListOfTuples[0].Count() > 0)
            {
                foreach (var aRemote in aListOfTuples[0])
                {
                    var aLocal = aListOfTuples[1].Find(a => a.Item1 == aRemote.Item1);
                    if (aLocal != null)
                    {
                        if (aLocal.Item2 >= aRemote.Item2)
                        {
                            aListOfTuples[1].Remove(aLocal);
                        }
                    }
                    else
                    {
                        aListOfTuples[1].Add(aRemote);
                    }
                }
            }

            if (aListOfTuples[1].Count() > 0 && CartConfig.CurrCfg.SeqLibSQLfile != CartConfig.CurrCfg.SeqLibRemoteSQLfile)
            {
            }

            modDatabase.AppendLogString(string.Format("exit: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));

            return aList[0].Count() > 0 ? aList[0] : aList[1];
        }

        public List<string> ExtractBarcodesFromSequences(string sProgram, bool allBarcodes = false)
        {
            modDatabase.AppendLogString(string.Format("enter: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));

            List<string>[] aList = new List<string>[2] {
                new List<string>(),
                new List<string> ()
            };

            List<Tuple<string, DateTime>>[] aListOfTuples = new List<Tuple<string, DateTime>>[2] {
                new List<Tuple<string, DateTime>>(),
                new List<Tuple<string, DateTime>>()
            };

            int nCount = 0;
            if (CartConfig.CurrCfg.SeqLibRemoteSQLfile == CartConfig.CurrCfg.SeqLibSQLfile)
            {
                nCount = 1;
            }

            string[] connectString = new string[2] {
                CartConfig.CurrCfg.SeqLibRemoteSQLfile,
                CartConfig.CurrCfg.SeqLibSQLfile
            };

            if (allBarcodes)
            {
                for (; nCount < 2; ++nCount)
                {
                    try
                    {
                        using (var ctx = new DS7CartSequencesDataContext(connectString[nCount]))
                        {
                            ctx.Log = Console.Out;
                            var seqs =
                                from sequence in ctx.Sequences
                                orderby sequence.Category4Label
                                select new
                                {
                                    sequence.Category3Label,
                                    sequence.ModificationDate
                                };

                            foreach (var label in seqs.Distinct())
                            {
                                aList[nCount].Add(label.Category3Label);
                                aListOfTuples[nCount].Add(new Tuple<string, DateTime>(label.Category3Label, Convert.ToDateTime(label.ModificationDate)));
                            }
                        }

                        aList[nCount] = aList[nCount].Distinct().ToList();
                    }
                    catch (Exception ex)
                    {
                        aList[nCount].Clear();
                        if (nCount > 0)
                        {
                            DisplayException(ex);
                            CartConfig.CurrCfg.SeqLibSQLfile = CartConfig.CurrCfg.SeqLibRemoteSQLfile;
                        }
                        else
                        {
                            CartConfig.CurrCfg.SeqLibRemoteSQLfile = CartConfig.CurrCfg.SeqLibSQLfile;
                        }
                    }
                }
                return aList[0].Count() > 0 ? aList[0] : aList[1];
            } else
            {
                for (; nCount < 2; ++nCount)
                {
                    try
                    {
                        using (var ctx = new DS7CartSequencesDataContext(connectString[nCount]))
                        {
                            ctx.Log = Console.Out;
                            var seqs =
                                from sequence in ctx.Sequences
                                where sequence.Category1Label == sProgram
                                join step in ctx.Steps on sequence.SeqID equals step.SeqID
                                where step.Archived == false
                                orderby sequence.Category4Label
                                select new
                                {
                                    sequence.Category3Label,
                                    sequence.ModificationDate
                                };

                            foreach (var label in seqs.Distinct())
                            {
                                aList[nCount].Add(label.Category3Label);
                                aListOfTuples[nCount].Add(new Tuple<string, DateTime>(label.Category3Label, Convert.ToDateTime(label.ModificationDate)));
                            }
                        }

                        aList[nCount] = aList[nCount].Distinct().ToList();
                    }
                    catch (Exception ex)
                    {
                        aList[nCount].Clear();
                        if (nCount > 0)
                        {
                            DisplayException(ex);
                            CartConfig.CurrCfg.SeqLibSQLfile = CartConfig.CurrCfg.SeqLibRemoteSQLfile;
                        }
                        else
                        {
                            CartConfig.CurrCfg.SeqLibRemoteSQLfile = CartConfig.CurrCfg.SeqLibSQLfile;
                        }
                    }
                }
            }

            if (aListOfTuples[0].Count() > 0)
            {
                foreach (var aRemote in aListOfTuples[0])
                {
                    var aLocal = aListOfTuples[1].Find(a => a.Item1 == aRemote.Item1);
                    if (aLocal != null)
                    {
                        if (aLocal.Item2 >= aRemote.Item2)
                        {
                            aListOfTuples[1].Remove(aLocal);
                        }
                    }
                    else
                    {
                        aListOfTuples[1].Add(aRemote);
                    }
                }
            }

            if (aListOfTuples[1].Count() > 0 && CartConfig.CurrCfg.SeqLibSQLfile != CartConfig.CurrCfg.SeqLibRemoteSQLfile)
            {
            }

            modDatabase.AppendLogString(string.Format("exit: ExtractAreasFromSequences() {0} {1} {2}", sProgram, "!", "!"));

            return aList[0].Count() > 0 ? aList[0] : aList[1];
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