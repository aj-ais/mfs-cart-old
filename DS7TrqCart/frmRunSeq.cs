using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Text;

using VB = Microsoft.VisualBasic;
using System.Threading;
using System.IO;
using XCoreNet;
using XSoftOpen; 
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace DS7Cart
{

    internal partial class frmRunSeq : System.Windows.Forms.Form
    {
        DataTable stepDataTable;

        public string pstrToolSerial;


        // Array for downloading params through SetupTCM
        object[] SetupParams = new object[(int)VsCartParmIds.NBR_CART_PARMS + 1];
        // Will point to array of errors ret'd by SetupTCM
        object SetupErrs;


        //
        //  Current database files and current sequence info
        //
        // Current Build
        public string CurrBuild;
        // Current Sequence
        public string CurrSeq;
        // Current Sequence ID (Unique # within SeqLib file)
        public int CurrSeqId;
        // Current Sequence ID (Unique # within the current Build file)
        public int CurrSeqId_InBuild;
        // Category1 string for CurrSeq
        public string CurrSeqCat1;
        // Category2 string for CurrSeq
        public string CurrSeqCat2;
        // Category3 string for CurrSeq
        public string CurrSeqCat3;
        // Category4 string for CurrSeq
        public string CurrSeqCat4;

        // Current GM torque strategy
        public short CurrStrategy;



        string[] StatesDesc = new string[(int)States.TOTAL_STATES + 1];

        string[] EventCodesDesc = new string[(int)EventCodes.TOTAL_EVCODES + 1];

        public SeqExecInfoType Seq = new SeqExecInfoType(); 

        public ref SeqExecInfoType PropSeq { get { return ref Seq; } }

        public StepInfoType[] Steps;


        // Parameters from tool library for current tool
        ToolLib.ToolInfoType ToolParams;

        private NonFasteningStep Op;


        // Data for the last rundown / audit on each fastener in a step
        // Displayed in "FastTable" grid
        //

        FastDataType[] FastData;


        // True if "show rundowns" form is displayed
        public bool bShowRundowns;



        private struct DataChangeMsgType
        {
            // Structure for queuing up "Data Changed" events from OPC
            // TRUE if a msg is queued up
            public bool bPending;
            // New value of data item
            public object ItemVal;
            // Spindle # associated with item
            public short Sp;
        }
        // For queueing up "CycleCount changed" msg
        DataChangeMsgType ChgCycCtMsg;
        // For queueing up "InCycle bit changed" msg
        DataChangeMsgType ChgInCycMsg;
        // For queueing up "Aux PB changed" msg
        DataChangeMsgType ChgAuxPBMsg;

        private struct DataCollMsgType
        {
            // Structure for queuing up data-rec'd event for Data Collection Step
            // TRUE if a msg is queued up
            public bool bPending;
        }

        // Interval (in ms) for reading Step Enable input.
        const short STEP_ENABLE_READ_INTERVAL = 500;



        // Ids for columns in StepTable grid
        //
        public enum ColIds
        {
            // Ids for for data in each col of grid displaying steps
            COLID_STEPNUM = 0,
            COLID_DESCRIPTION = 1,
            COLID_FASTREQD = 2,
            COLID_FASTDONE = 3,
            COLID_STEPSTATUS = 4
        }

        // Ids for columns in FastTable grid
        //
        public enum FColIds
        {
            FCOLID_FASTNUM = 0,
            FCOLID_TORQUEPARAMS = 1,
            FCOLID_PEAKTORQUE = 2,
            FCOLID_ANGLE = 3,
            FCOLID_RUNDOWNSTATUS = 4,
            FCOLID_RUNDOWNSTATUSSYMBOL = 5,
            FCOLID_SPACER = 6,
            FCOLID_AUDITTORQUE = 7,
            FCOLID_AUDITSTATUSSYMBOL = 8,
            FCOLID_SPACER2 = 9,
            FCOLID_FASTDONESYMBOL = 10
        }

        // Values for displaying status symbols in  FastTable
        //
        const short SYMBOL_BLANK = 0;
        const short SYMBOL_GOOD = 1;
        const short SYMBOL_REJECT = 2;


        public enum ImageEnums
        {
            IMAGE_START = 0,
            IMAGE_STOP = 1
        }
        const string START_TEXT = "St&art";
        const string STOP_TEXT = "St&op";
        const string NEWBUILD_TEXT = "New &Build";
        const string ENDBUILD_TEXT = "End &Build";

        // # of beeps to be sounded by BeepTimer
        short BeepCt;


        // Constants for "bIsAudit" param of "DownloadParameters"
        //
        const bool AUDIT = true;
        const bool NOT_AUDIT = false;

        // Constants for "bWithinCurrentStepOnly" param of "SeqEx_SelectNextFastener"
        //
        const bool CHECK_CURRENT_STEP_ONLY = true;
        const bool CHECK_ALL_STEPS = false;

        // Constants for "bNewStep" param of "SeqEx_StartProcessingForFastener"
        //
        const bool NEW_STEP = true;
        const bool NOT_NEW_STEP = false;

        // Constants for "bForceNewStep" param of "SeqEx_GoToNextFastener"
        //
        const bool FORCE_NEW_STEP = true;
        const bool DO_NOT_FORCE_NEW_STEP = false;

        bool bStartOnce;
        bool gPFCS_Running;
        bool gPFCS_Connected;
        double gStartTime;
        bool gShowTime;
        bool gReRunInProgress;
        string sgBuildDataFile;

        string sTitle;


        public void DisplayException(Exception ex)
        {
            string err = ex.Message;
            if (ex.StackTrace != null)
            {
                err += "\r\n" + ex.StackTrace.ToString();
            }
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                if (inner.Message != null)
                {
                    err += "\r\n" + inner.Message;
                }
                inner = inner.InnerException;
            }
            Util.DisplayErrorMessage(ref err);
        }

        public delegate void UpdateRundownDelegate(bool tr);

        public void SeqEx_Main(short EventCode)
        {

            short NextStep = 0;
            short NextFast = 0;
            short FastAction = 0;
            bool bFastNeedsWorkRightNow = false;
            bool bGotAuditFrom290 = false;
            bool bValid = false;
            bool bSeqComplete = false;
            string sStatus = null;
            string sInstr = null;
            string sTemp = null;
            short OldState = 0;
            string sDataColl = null;
            bool bDataCollValid = false;
            short ReadingNum = 0;
            short DeviceNum = 0;
            float Reading = 0;
            string RdgType = null;
            bool bIncycle = false;

            OldState = Seq.State;

            this.StepTableGrid.DefaultCellStyle.BackColor = Color.LemonChiffon;


            switch (Seq.State)
            {
                case (short)States.STATE_INITIAL:
                    goto ExitSub;
                //break;


                case (short)States.STATE_STOPPED:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            Seq.Step_Renamed = Convert.ToInt16(MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["Step#"].Value);

                            UpdateDisplayForCurrentState();
                            break;

                        case (short)EventCodes.EVCODE_START_PRESSED:
                        case (short)EventCodes.EVCODE_START_FROM_PROGRAM:

                            if (EventCode == (short)EventCodes.EVCODE_START_PRESSED)
                            {
                                UpdateStatusAndInstr("Reselecting Build and Seq data...", "");
                                System.Windows.Forms.Application.DoEvents();
                            }


                            RunSeqData.ToolCalWarningInit();

                            DisableAllSpindles();

                            SetSequenceOptions();
                            UpdateRundownInfo(false);
                            bSeqComplete = SeqEx_UpdateSequenceComplete();

                            SeqEx_SelectNextFastener(CHECK_ALL_STEPS, 1, 1, ref NextStep, ref NextFast, ref FastAction);
                            Seq.Step_Renamed = NextStep;

                            MyProject.Forms.fAdo.StepDataCtl.Recordset.Bookmark = Steps[Seq.Step_Renamed].Bookmark;
                            SetCurrFastFromProgram((NextFast));

                            if (Steps[Seq.Step_Renamed].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
                            {
                                goto ExitSub;
                            }

                            SeqEx_StartProcessingForFastener(NEW_STEP, FastAction);

                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;



                case (short)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            SeqEx_HandleNewStepSelection();
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;

                case (short)States.STATE_WAITING_FOR_USER_TO_START_STEP:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_RUN_STEP_PRESSED:
                            UpdateStatusAndInstr("Downloading parameters for step", "");

                            Seq.bDownloadInProcess = true;

                            if (!DownloadParameters(NOT_AUDIT, false))
                            {
                                Seq.bDownloadInProcess = false;
                                UpdateStatusAndInstr("Paused: Invalid parameters for step.", "");
                                Seq.State = (short)(short)States.STATE_PAUSED_ON_INVALID_PARAMETERS;
                            }
                            else
                            {
                                StartDelayTimer((Module1.pintTimeoutDelay));
                                Seq.State = (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;
                            }
                            UpdateDisplayForCurrentState();
                            break;

                        case (short)EventCodes.EVCODE_TOOL_MODEL_CHANGE:
                            SeqEx_HandleStartOfNewStep();
                            break;

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            SeqEx_HandleNewStepSelection();
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;

                case (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_RERUN_PRESSED:
                            SeqEx_HandleRerun();
                            break;

                        case (short)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID:
                            SetCurrFastFromGrid();
                            FastAction = SeqEx_GetNextFastAction(ref Seq.Step_Renamed, ref Seq.Fast, ref bFastNeedsWorkRightNow);
                            SeqEx_StartProcessingForFastener(NOT_NEW_STEP, FastAction);
                            break;

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            SeqEx_HandleNewStepSelection();
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;

                case (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS:

                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            SeqEx_HandleNewStepSelection();
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;

                case (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD:

                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_DOWNLOAD_COMPLETE:
                            StopDelayTimer();

                            if (Convert.ToInt32(CartConfig.GenCfg.HighTorqueWarnLimit) > 0)
                            {


                                if (myComm.ConvertTorqueToNm(Steps[Seq.Step_Renamed].TorqueUnits, Steps[Seq.Step_Renamed].TargetTorque) >= (dynamic)CartConfig.GenCfg.HighTorqueWarnLimit)
                                {
                                    DisableTool();

                                    string val = Constants.vbCrLf;
                                    string str = "********* CAUTION! ********" + val + val + "High Torque Operation.  Make sure tool is properly supported to avoid injury." + val + val + "If Torque is over 120 Nm then use a Wrench.";
                                    this.Invoke((Action)delegate () {
                                        dlgWarning dlgWarning_Renamed = DS7Cart.MyProject.Forms.DlgWarning;
                                        dlgWarning_Renamed.lblWarnMsg.Text = str;
                                        try
                                        {
                                            dlgWarning_Renamed.ShowDialog();
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    });
                                    SendCartStepParameters();
                                }
                            }

                            Seq.State = (short)States.STATE_WAITING_FOR_RUNDOWN;

                            UpdateStatusAndInstr(GetReadyString(), GetUseToolString());

                            UpdateDisplayForCurrentState();
                            break;


                        case (short)EventCodes.EVCODE_DELAY_TIME_EXPIRED:
                            Interaction.MsgBox("**** Timed out waiting for parameter download." + sTitle);
                            Seq.State = (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS;
                            UpdateDisplayForCurrentState();
                            break;

                        default:
                            break;

                    }
                    goto ExitSub;
                //break;


                case (short)States.STATE_WAITING_FOR_RUNDOWN:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_NEW_CYCLECOUNT:

                            if ((Strings.InStr(Steps[Seq.Step_Renamed].ToolName, "Sigma6") > 0))
                            {
                                goto ExitSub;
                            }

                            int Sp = Steps[Seq.Step_Renamed].Sp;

                            GetRundownData(ref (Steps[Seq.Step_Renamed].Sp));


                            if (RunSeqData.SpData[Sp - 1].strDateTimeNew != null)
                            {
                                if (RunSeqData.SpData[Sp - 1].strDateTimeStored != null)
                                {
                                    if (RunSeqData.SpData[Sp - 1].strDateTimeNew == RunSeqData.SpData[Sp - 1].strDateTimeStored)
                                    {
                                        goto ExitSub;
                                    }
                                }
                            }


                            Steps[Seq.Step_Renamed].nFastenersDone = GetNumFastenersDone(Seq.Step_Renamed);

                            this.Invoke(new UpdateRundownDelegate(UpdateRundownInfo), true);


                            bSeqComplete = SeqEx_UpdateSequenceComplete();

                            if (!FastData[Seq.iFastCurr].CycleGood)
                                HandleBadRundown();


                            object[] myArray = new object[1];
                            myArray[0] = Steps[Seq.Step_Renamed].Sp;
                            this.Invoke(new StoreRunDownresultsDelegate(StoreRundownData), myArray);

                            if (Seq.SeqOpt.DelayBetRunDwns > 0)
                            {
                                StartDelayTimer((short)(Seq.SeqOpt.DelayBetRunDwns * 1000));

                                UpdateStatusAndInstr("Delaying between rundowns", "");
                                Seq.State = (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS;
                                UpdateDisplayForCurrentState();
                                goto ExitSub;
                            }

                            SeqEx_GoToNextFastener(DO_NOT_FORCE_NEW_STEP);
                            break;


                        case (short)EventCodes.EVCODE_TOOL_MODEL_CHANGE:
                            DisableAllSpindles();
                            SeqEx_HandleStartOfNewStep();
                            // This checks tool and, if OK, starts download
                            break;

                        case (short)EventCodes.EVCODE_NEW_STEP_SELECTED:
                            DisableAllSpindles();
                            SeqEx_HandleNewStepSelection();
                            //ANB 2017-09-27 UpdateDisplayForCurrentState();
                            break;

                        case (short)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID:
                            DisableAllSpindles();
                            SetCurrFastFromGrid();
                            FastAction = SeqEx_GetNextFastAction(ref Seq.Step_Renamed, ref Seq.Fast, ref bFastNeedsWorkRightNow);
                            SeqEx_StartProcessingForFastener(NOT_NEW_STEP, FastAction);
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;
                        case (short)EventCodes.EVCODE_RERUN_PRESSED:
                            SeqEx_HandleRerun();
                            break;

                        default:
                            break;

                    }

                    goto ExitSub;
                //break;


                case (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS:
                    switch (EventCode)
                    {

                        case (short)EventCodes.EVCODE_DELAY_TIME_EXPIRED:
                            SeqEx_GoToNextFastener(DO_NOT_FORCE_NEW_STEP);
                            break;

                        case (short)EventCodes.EVCODE_STOP_PRESSED:
                            SeqEx_HandleStopButton(true);
                            break;

                        default:
                            break;

                    }

                    goto ExitSub;
                //break;


                default:
                    goto ExitSub;

            }
            ExitSub:

            HighlightCurrentStep();
        }




        private void HighlightCurrentStep()
        {
            for (int stepCount = 1; stepCount <= StepTableGrid.Rows.Count; stepCount++)
            {
                this.StepTableGrid.Rows[stepCount - 1].Selected = false;
                if (stepCount != Seq.Step_Renamed)
                    this.StepTableGrid.Rows[stepCount - 1].DefaultCellStyle.BackColor = Color.LemonChiffon;
                else
                {
                    this.StepTableGrid.Rows[stepCount - 1].DefaultCellStyle.BackColor = Color.Cyan;
                }

                if (Steps[stepCount].nFastenersDone != 0)
                {
                    this.StepTableGrid.Rows[stepCount - 1].Cells["Done"].Value = Steps[stepCount].nFastenersDone;
                    if (this.StepTableGrid.Rows[stepCount - 1].Cells["Done"].Value.Equals(this.StepTableGrid.Rows[stepCount - 1].Cells["Reqd"].Value))
                        this.StepTableGrid.Rows[stepCount - 1].Cells["StepDone"].Value = Image.FromFile("checkmarklarge.png"); 
                }
            }
        }


        private short SeqEx_GetNextFastAction(ref short st, ref short Fast, ref bool bFastNeedsWorkRightNow)
        {
            short functionReturnValue = 0;

            short ifast = 0;

            ifast = (short)(Steps[st].iFast1st + Fast - 1);

            bFastNeedsWorkRightNow = false;

            if (FastData[ifast].bFastHasRundowns)
            {
                if (FastData[ifast].CycleGood)
                {
                    functionReturnValue = (short)FastActionCodes.FAST_ACTION_DONE;
                    bFastNeedsWorkRightNow = false;
                }
                else
                {
                    if (Seq.SeqOpt.bAllowReruns)
                    {
                        if (Seq.SeqOpt.bAutoRerun)
                        {
                            functionReturnValue = (short)FastActionCodes.FAST_ACTION_DO_RERUN;
                            bFastNeedsWorkRightNow = true;
                        }
                        else
                        {
                            functionReturnValue = (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT;
                            bFastNeedsWorkRightNow = false;
                        }
                    }
                    else
                    {
                        functionReturnValue = (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT;
                        bFastNeedsWorkRightNow = false;
                    }
                }
            }
            else
            {
                functionReturnValue = (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN;
                bFastNeedsWorkRightNow = true;
            }
            return functionReturnValue;

        }

        private void SeqEx_SelectNextFastener(bool bWithinCurrStepOnly, short st, short Fast, ref short NextSt, ref short NextFast, ref short Action)
        {
            short nS = 0;
            short nF = 0;
            bool bFastNeedsWorkRightNow = false;
            short nStepsToCheck = 0;
            short ifast = 0;

            if (bWithinCurrStepOnly || myComm.bolPINPointConnected)
            {
                nStepsToCheck = 1;
            }
            else
            {
                nStepsToCheck = Seq.StepsTot;
            }
            nS = 0;
            NextSt = st;
            NextFast = Fast;
            while (nS < nStepsToCheck)
            {

                switch (Steps[NextSt].StepType)
                {

                    case (short)CartConfig.StepTypeEnums.STEP_TYPE_DATACOLL_GAGE:
                          if (Steps[NextSt].nFastenersDone < Steps[NextSt].nFastenersReqd)
                        {
                            NextFast = 1;
                            return;
                        }
                        break;

                    default:

                        nF = 0;
                        while (nF < Steps[NextSt].nFastenersReqd)
                        {
                            Action = SeqEx_GetNextFastAction(ref NextSt, ref NextFast, ref bFastNeedsWorkRightNow);
                            if (bFastNeedsWorkRightNow)
                            {
                                return;
                            }
                            else
                            {
                                nF = (short)(nF + 1);
                                NextFast = (short)(NextFast + 1);
                                if (NextFast > Steps[NextSt].nFastenersReqd)
                                    NextFast = 1;
                            }
                        }
                        break;
                }

                nS = (short)(nS + 1);
                if (nS < nStepsToCheck)
                {
                    NextSt = (short)(NextSt + 1);
                    if (NextSt > Seq.StepsTot)
                        NextSt = 1;
                    NextFast = 1;
                }
            }


            if (Seq.SeqOpt.AuditOption != (short)CartConfig.AuditOptions.AUDIT_NONE)
            {
                nS = 0;
                NextSt = st;
                NextFast = Fast;
                while (nS < nStepsToCheck)
                {
                    nF = 0;
                    while (nF < Steps[NextSt].nFastenersReqd)
                    {
                        ifast = (short)(Steps[NextSt].iFast1st + NextFast - 1);

                        if (!FastData[ifast].bAuditWasRead)
                        {
                            Action = (short)FastActionCodes.FAST_ACTION_DO_AUDIT;
                            return;
                        }
                        else
                        {
                            nF = (short)(nF + 1);
                            NextFast = (short)(NextFast + 1);
                            if (NextFast > Steps[NextSt].nFastenersReqd)
                                NextFast = 1;
                        }
                    }


                    nS = (short)(nS + 1);
                    NextSt = (short)(NextSt + 1);
                    if (NextSt > Seq.StepsTot)
                        NextSt = 1;
                    NextFast = 1;
                }
            }



        }

        private void SeqEx_StartProcessingForFastener(bool bNewStep, short FastAction)
        {
            short i = 0;


            if (myComm.bolPINPointConnected)
            {
                FastAction = (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN; 
            }

            switch (FastAction)
            {
                case (short)FastActionCodes.FAST_ACTION_DO_RUNDOWN:
                case (short)FastActionCodes.FAST_ACTION_DO_RERUN:
                    if (bNewStep)
                    {
                        SeqEx_HandleStartOfNewStep();
                    }
                    else
                    {
                        UpdateStatusAndInstr(GetReadyString(), GetUseToolString());


                        Seq.State = (short)States.STATE_WAITING_FOR_RUNDOWN;
                        UpdateDisplayForCurrentState();
                    }
                    break;

                case (short)FastActionCodes.FAST_ACTION_DONE:
                    DisableAllSpindles();
                    UpdateStatusAndInstr("Paused on complete fastener", "");
                    Seq.State = (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER;
                    UpdateDisplayForCurrentState();
                    DisableTool();
                    break;

                case (short)FastActionCodes.FAST_ACTION_PAUSE_ON_REJECT:
                    UpdateStatusAndInstr("Paused on reject", "");
                    Seq.State = (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER;
                    UpdateDisplayForCurrentState();
                    DisableTool();
                    break;
            }

        }

        private void SeqEx_GoToNextFastener(object bForceNewStep)
        {

            short NextStep = 0;
            short NextFast = 0;
            short FastAction = 0;
            bool bNewStepProcessing = false;
            bool bNewStep = false;
            short iLocalReRunStep = 0;

            iLocalReRunStep = Seq.Step_Renamed;

            SeqEx_SelectNextFastener(!Seq.SeqOpt.AutoStep, Seq.Step_Renamed, Seq.Fast, ref NextStep, ref NextFast, ref FastAction);
            bNewStep = (Seq.Step_Renamed != NextStep);



            bNewStepProcessing = Convert.ToBoolean(bForceNewStep) | bNewStep;
            Seq.Step_Renamed = NextStep;

            int aStep = 0;
            this.Invoke((Action)delegate () {
                var dset = MyProject.Forms.fAdo.StepDataCtl.Recordset;
                dset.MoveFirst();
                for (int j = 0; j < dset.RecordCount; ++j)
                {
                    aStep = Convert.ToInt16(dset.Fields["Step#"].Value);
                    if (aStep == NextStep)
                    {
                        break;
                    }
                    dset.MoveNext();
                }
            }); 


            SetCurrFastFromProgram((NextFast));


            if (Steps[Seq.Step_Renamed].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                return;
            }


            object[] input = new object[2];
            input[0] = bNewStepProcessing;
            input[1] = FastAction;
            this.Invoke(new SeqExStartProcecssingFastnerDelegate(SeqEx_StartProcessingForFastener), input);
        }


        public delegate void SeqExStartProcecssingFastnerDelegate(bool newstep, short fastaction);


        private void SeqEx_HandleStartOfNewStep()
        {
            UpdateStatusAndInstr("Downloading parameters for step", "");

            Seq.State = (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;

            Seq.bDownloadInProcess = true;

            if (!DownloadParameters(NOT_AUDIT, IsNonFasteningStep("", Op)))
            {
                Seq.bDownloadInProcess = false;
                UpdateStatusAndInstr("Paused: Invalid parameters for step.", "");
                Seq.State = (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS;
            }
            else
            {
                if(Seq.State != (short)States.STATE_WAITING_FOR_RUNDOWN)
                {
                    Seq.State = (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD;
                }
            }

            UpdateDisplayForCurrentState();
        }

        private void SeqEx_HandleNewStepSelection()
        {
            short NextStep = 0;
            short NextFast = 0;
            short FastAction = 0;

            UpdateRundownInfo(false);

            SeqEx_SelectNextFastener(CHECK_CURRENT_STEP_ONLY, Seq.Step_Renamed, Seq.Fast, ref NextStep, ref NextFast, ref FastAction);
            SetCurrFastFromProgram((NextFast));

            if (Steps[Seq.Step_Renamed].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                return;
            }

            SeqEx_StartProcessingForFastener(NEW_STEP, FastAction);

        }




        private void lBuildLabel_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            gShowTime = !gShowTime;
        }



        private bool SeqEx_UpdateSequenceComplete()
        {
            short NumStepsDone = 0;
            short st = 0;

            NumStepsDone = 0;
            for (st = 1; st <= Seq.StepsTot; st++)
            {
                Steps[st].nFastenersDone = GetNumFastenersDone(st);
                if (Steps[st].nFastenersDone >= Steps[st].nFastenersReqd)
                {
                    NumStepsDone = (short)(NumStepsDone + 1);
                }
            }

            return (NumStepsDone >= Seq.StepsTot);

        }

        private void StartPostBuildTimer(ref short Interval)
        {
            PostBuildTimer.Interval = Interval;
            PostBuildTimer.Enabled = true;
        }


        private void StopPostBuildTimer()
        {
            PostBuildTimer.Enabled = false;
        }


        private void PostBuildTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
        {
            StopPostBuildTimer();
            SeqEx_HandleStopButton(false);
        }




        private bool IsFastenerDone(short st, short Fast)
        {
            bool functionReturnValue = false;

            short ifast = 0;

            functionReturnValue = false;

            ifast = (short)(Steps[st].iFast1st + Fast - 1);

            if (Steps[st].StepType != (short)CartConfig.StepTypeEnums.STEP_TYPE_STD_FASTENING)
            {
                if (!FastData[ifast].bAuditWasRead)
                    return functionReturnValue;
                if (!Convert.ToBoolean(FastData[ifast].bAuditGood))
                    return functionReturnValue;
                functionReturnValue = true;
                return functionReturnValue;
            }


            if (!FastData[ifast].bFastHasRundowns)
                return functionReturnValue;

            if (!FastData[ifast].CycleGood)
                return functionReturnValue;

            if (Seq.SeqOpt.AuditOption == (short)CartConfig.AuditOptions.AUDIT_REQUIRED)
            {
                if (!FastData[ifast].bAuditWasRead)
                    return functionReturnValue;
                if (!Convert.ToBoolean(FastData[ifast].bAuditGood))
                    return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;

        }





        private short GetNumFastenersDone(short Step_Renamed)
        {
            short nFastDone = 0;
            for (short f = 1; f <= Steps[Step_Renamed].nFastenersReqd; f++)
            {
                if (IsFastenerDone(Step_Renamed, f))
                    nFastDone = (short)(nFastDone + 1);
            }

            return nFastDone;

        }




        public bool SequenceIsComplete()
        {
            bool functionReturnValue = false;

            short st = 0;

            for (st = 1; st <= Seq.StepsTot; st++)
            {
                if (Steps[st].nFastenersDone < Steps[st].nFastenersReqd)
                {
                    functionReturnValue = false;
                    return functionReturnValue;
                }
            }

            functionReturnValue = true;
            return functionReturnValue;

        }




        private bool AllFastenersHaveRundowns()
        {
            bool functionReturnValue = false;

            short f = 0;
            short st = 0;
            short ifast = 0;

            functionReturnValue = false;

            for (st = 1; st <= Seq.StepsTot; st++)
            {
                for (f = 1; f <= Steps[st].nFastenersReqd; f++)
                {
                    ifast = (short)(Steps[st].iFast1st + f - 1);

                    if (!FastData[ifast].bFastHasRundowns)
                        return functionReturnValue;
                }
            }

            functionReturnValue = true;
            return functionReturnValue;

        }



        private void SeqEx_HandleStopButton(bool bButtonPressed)
        {
            bool bStop = false;


            UpdateStatusAndInstr("Stopping", "");


            Seq.State = (short)States.STATE_STOPPED;
            DisableAllSpindles();
            UpdateRunningIndicator();

            UpdateRundownInfo(false);
            UpdateDisplayForCurrentState();

            DataCollMsgTimer.Enabled = false;
            ChgCycCtMsg.bPending = false;

            ChgAuxPBMsg.bPending = false;

            ChgInCycMsg.bPending = false;
            ChgInCycTimer.Enabled = false;
            ToolCheckTimer.Enabled = false;
            ReadStepEnableTimer.Enabled = false;



            BuildFileRelease();

            UpdateStatusAndInstr("Stopped", "");

        }


        public void SeqEx_HandleExit(ref bool bButtonPressed)
        {


            if (bShowRundowns)
            {
                bShowRundowns = false;
                Module1.fShowRundownsForm.Hide();
            }


            CloseDbFiles();
            // Close all connections to Build & Sequence Lib database files

            Hide();
            // Don't unload this form until we exit the program.

        }





        private void ToolCalShutdownCheck(ref bool bToolCanRun)
        {
            bToolCanRun = true;

        }


        private void ToolCalWarningCheck(ref bool bToolCanRun)
        {
            bToolCanRun = true;

        }



        private bool SeqEx_HandleDelayBetweenRundowns()
        {
            bool functionReturnValue = false;

            if (Seq.SeqOpt.DelayBetRunDwns > 0)
            {
                StartDelayTimer((short)(Seq.SeqOpt.DelayBetRunDwns * 1000));
                UpdateStatusAndInstr("Delaying between rundowns", "");
                Seq.State = (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS;
                UpdateDisplayForCurrentState();
                functionReturnValue = true;
            }
            else
            {
                functionReturnValue = false;
            }
            return functionReturnValue;

        }






        public bool SeqExInit()
        {
            bool functionReturnValue = false;

            CurrBuild = "";
            CurrSeq = "";
            Seq.bBuildAndSeqIsOpen = false;


            Seq.bDisplayPictures = false;
            bShowRundowns = false;

            UpdateAvailableUserFunctions();

            ChgCycCtMsg.bPending = false;

            ChgAuxPBMsg.bPending = false;

            ChgInCycMsg.bPending = false;
            ChgInCycTimer.Enabled = false;
            ToolCheckTimer.Enabled = false;
            ReadStepEnableTimer.Enabled = false;



            functionReturnValue = true;
            return functionReturnValue;

        }

        public void SetupGeneralParams()
        {
            this.Height = (int)Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(13000);

            Seq.OpMode = (short)0;
        }


        public void RunBuildScreen()
        {
            SetupGeneralParams();

            ReopenCurrBuildAndSeq();

            this.ShowDialog();
        }



        private void frmRunSeq_Load(System.Object eventSender, System.EventArgs eventArgs)
        {
            //this.PerformAutoScale(); 

            InitializeMyComm(); 


            this.StepTableGrid.CellFormatting += new DataGridViewCellFormattingEventHandler(StepTableGrid_CellFormatting);


            bStartOnce = true;

            Op = new NonFasteningStep();
            System.Windows.Forms.Form form = this;

            Module1.RemoveCloseMenu(ref form);


            // Set up various labels in data display area
            //
            StepLabel.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            LastRundownStep.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            FastLabel.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            LastRundownFast.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            Label2.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            Label3.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            lblTqUnits.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            LastRundownPeakTorque.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;
            LastRundownFinalAngle.BorderStyle = (System.Windows.Forms.BorderStyle)System.Windows.Forms.FormBorderStyle.None;


            // Save caption without current sequence lib display.
            // The saved caption is used for all slave windows, such as MsgBoxes,
            // so that they will not be made too wide by the main window's title bar.
            //
            sTitle = Text;

            // Load strings describing Sequence Executive States & Events
            //
            StatesDesc[(int)States.STATE_INITIAL] = "STATE_INITIAL";
            StatesDesc[(int)States.STATE_STOPPED] = "STATE_STOPPED";
            StatesDesc[(int)States.STATE_WAITING_FOR_STEP_ENABLE] = "STATE_WAITING_FOR_STEP_ENABLE";
            StatesDesc[(int)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC] = "STATE_PAUSED_ON_INVALID_TOOL_SPEC";
            StatesDesc[(int)States.STATE_WAITING_FOR_TOOL] = "STATE_WAITING_FOR_TOOL";
            StatesDesc[(int)States.STATE_WAITING_FOR_USER_TO_START_STEP] = "STATE_WAITING_FOR_USER_TO_START_STEP";
            StatesDesc[(int)States.STATE_PAUSED_ON_COMPLETE_FASTENER] = "STATE_PAUSED_ON_COMPLETE_FASTENER";
            StatesDesc[(int)States.STATE_PAUSED_ON_INVALID_PARAMETERS] = "STATE_PAUSED_ON_INVALID_PARAMETERS";
            StatesDesc[(int)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD] = "STATE_WAITING_FOR_PARAMETER_DOWNLOAD";
            StatesDesc[(int)States.STATE_WAITING_FOR_RUNDOWN] = "STATE_WAITING_FOR_RUNDOWN";
            StatesDesc[(int)States.STATE_WAITING_FOR_GRAPH] = "STATE_WAITING_FOR_GRAPH";
            StatesDesc[(int)States.STATE_DELAYING_BETWEEN_RUNDOWNS] = "STATE_DELAYING_BETWEEN_RUNDOWNS";
            StatesDesc[(int)States.STATE_WAITING_FOR_290_AUDIT] = "STATE_WAITING_FOR_290_AUDIT";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT_WRENCH] = "STATE_WAITING_FOR_TCM_AUDIT_WRENCH";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT_DOWNLOAD] = "STATE_WAITING_FOR_TCM_AUDIT_DOWNLOAD";
            StatesDesc[(int)States.STATE_WAITING_FOR_TCM_AUDIT] = "STATE_WAITING_FOR_TCM_AUDIT";
            StatesDesc[(int)States.STATE_WAITING_FOR_NEW_PROD_MODE_BUILD] = "STATE_WAITING_FOR_NEW_PROD_MODE_BUILD";
            StatesDesc[(int)States.STATE_STEPTYPE1_WAITING_FOR_READING] = "STATE_STEPTYPE1_WAITING_FOR_READING";
            StatesDesc[(int)States.STATE_STEPTYPE1_PAUSED_ON_COMPLETE_STEP] = "STATE_STEPTYPE1_PAUSED_ON_COMPLETE_STEP";


            EventCodesDesc[(int)EventCodes.EVCODE_START_PRESSED] = "EVCODE_START_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_START_FROM_PROGRAM] = "EVCODE_START_FROM_PROGRAM";
            EventCodesDesc[(int)EventCodes.EVCODE_TOOL_MODEL_CHANGE] = "EVCODE_TOOL_MODEL_CHANGE";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_CYCLECOUNT] = "EVCODE_NEW_CYCLECOUNT";
            EventCodesDesc[(int)EventCodes.EVCODE_DELAY_TIME_EXPIRED] = "EVCODE_DELAY_TIME_EXPIRED";
            EventCodesDesc[(int)EventCodes.EVCODE_STOP_PRESSED] = "EVCODE_STOP_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_DOWNLOAD_COMPLETE] = "EVCODE_DOWNLOAD_COMPLETE";
            EventCodesDesc[(int)EventCodes.EVCODE_GRAPH_IS_READY] = "EVCODE_GRAPH_IS_READY";

            EventCodesDesc[(int)EventCodes.EVCODE_RUN_STEP_PRESSED] = "EVCODE_RUN_STEP_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_RERUN_PRESSED] = "EVCODE_RERUN_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_STEP_SELECTED] = "EVCODE_NEW_STEP_SELECTED";
            EventCodesDesc[(int)EventCodes.EVCODE_NEW_FASTENER_SELECTED_FROM_GRID] = "EVCODE_NEW_FASTENER_SELECTED_FROM_GRID";
            EventCodesDesc[(int)EventCodes.EVCODE_AUDIT_RECEIVED_FROM_290] = "EVCODE_AUDIT_RECEIVED_FROM_290";
            EventCodesDesc[(int)EventCodes.EVCODE_AUDIT_BUTTON_PRESSED] = "EVCODE_AUDIT_BUTTON_PRESSED";
            EventCodesDesc[(int)EventCodes.EVCODE_STEP_ENABLE_CHANGE] = "EVCODE_STEP_ENABLE_CHANGE";
            EventCodesDesc[(int)EventCodes.EVCODE_DATA_COLLECTED] = "EVCODE_DATA_COLLECTED";

        }


        void StepTableGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (StepTableGrid.Rows[e.RowIndex].Cells[2].Value != null && StepTableGrid.Rows[e.RowIndex].Cells[3].Value != null)
            {
                if (e.ColumnIndex == 4 && StepTableGrid.Rows[e.RowIndex].Cells[2].Value.Equals(StepTableGrid.Rows[e.RowIndex].Cells[3].Value))
                {
                    Image image = Image.FromFile("checkmarklarge.png"); ;
                    image.Tag = "CheckLarge";

                    if (StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Value == null)
                    {
                        StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Value = image;// imageToByteArray(Image.FromFile("checkmarklarge.png"));
                        StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Tag = "CheckLarge";
                    }
                    else if (StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Tag == null)
                    {
                        StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Value = image;//imageToByteArray(Image.FromFile("checkmarklarge.png"));
                        StepTableGrid.Rows[e.RowIndex].Cells["StepDone"].Tag = "CheckLarge";
                    }
                }

            }
        }

        private void frmRunSeq_FormClosed(System.Object eventSender, System.Windows.Forms.FormClosedEventArgs eventArgs)
        {

            Module1.fShowRundownsForm.Close();

            System.Environment.Exit(1);

            MyProject.Forms.fAdo.Close();

        }


        protected void dataGridView2_AddControllerAddresses(List<CartConfig.ControllerAddressBase> addresses, ref DataTable dataTable)
        {
            List<CartConfig.ControllerAddressBase> notConnected = new List<CartConfig.ControllerAddressBase>(); 
            foreach (var addr in addresses)
            {
                int index = addr.index;
                List<string> toolNames = (from t in ToolLib.ToolInfo where t.strIPAddress == addr.IPAddress select t.strToolName).ToList<string>();
                if (toolNames.Count > 0)
                {
                    foreach (var toolName in toolNames)
                    {
                        DataRow dataRow = dataTable.NewRow();
                        dataRow["Status"] = checkmarksmallimage;
                        dataRow["IPAddress"] = toolName + ":" + addr.IPAddress;

                        dataTable.Rows.Add(dataRow); 
                    }
                }
                else
                {
                    notConnected.Add(addr); 
                }
            }
            foreach (var addr in notConnected)
            {
                DataRow dataRow = dataTable.NewRow();
                dataRow["Status"] = blankimage;
                dataRow["IPAddress"] = addr.IPAddress;

                dataTable.Rows.Add(dataRow);
            }
        }

        public void LoadConnectivityStatusView()
        {
            try
            {
                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("Status", typeof(Image));
                dataTable.Columns.Add("IPAddress", typeof(string));

                List<CartConfig.ControllerAddressBase> addresses = new List<CartConfig.ControllerAddressBase>();
                foreach (var addr in CartConfig.listATGIPAddresses) addresses.Add(addr);
                foreach (var addr in CartConfig.listOPIPAddresses) addresses.Add(addr);

                dataGridView2_AddControllerAddresses(addresses, ref dataTable);

                if (dataGridView2.DataSource != null)
                {
                    DataTable x = (DataTable)dataGridView2.DataSource;
                    x.Clear();
                    dataGridView2.DataSource = null; 
                }

                dataGridView2.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);

                dataGridView2.AutoGenerateColumns = false;

                dataGridView2.ColumnCount = 2;
                dataGridView2.Columns[0].Name = "Status";
                dataGridView2.Columns[0].HeaderText = "";
                dataGridView2.Columns[0].Width = 10;
                dataGridView2.Columns[0].DataPropertyName = "Status";
                dataGridView2.Columns[0].ValueType = typeof(DataGridViewImageColumn);

                dataGridView2.Columns[1].HeaderText = "";
                dataGridView2.Columns[1].Name = "NumberOfFasteners";
                dataGridView2.Columns[1].Width = 60;
                dataGridView2.Columns[1].DataPropertyName = "IPAddress";

                dataGridView2.RowHeadersVisible = false;
                dataGridView2.ColumnHeadersVisible = false; 
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.AllowUserToDeleteRows = false;

                foreach (DataRow x in dataTable.Rows)
                {
                    string str = x["IPAddress"].ToString();  
                    int w = TextRenderer.MeasureText(str, dataGridView2.Font).Width + 40;
                    if (w > dataGridView2.Width)
                    {
                        dataGridView2.Width = w;
                    }
                }

                dataGridView2.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }
            
        }




        public void ReopenCurrBuildAndSeq()
        {
            Cursor = System.Windows.Forms.Cursors.WaitCursor;
            OpenCurrBuildAndSeq(!CartConfig.DO_NOT_SHOW_MSGS, !CartConfig.DO_NOT_CREATE_FILE);
            UpdateRundownInfo(false);
            Cursor = System.Windows.Forms.Cursors.Default;

        }




        private void AdjustForGMStrategy(ref short st)
        {
            double HiLoRange;

            switch (CurrStrategy)
            {
                case (short)CartConfig.StategyEnums.STRATEGY_NOMINAL:
                    break;
                case (short)CartConfig.StategyEnums.STRATEGY_LOW:



                    HiLoRange = Convert.ToDouble(CartConfig.GenCfg.GMStrategyPct) * Convert.ToDouble(Steps[st].LowTqLim);



                    Steps[st].HighTqLim = Convert.ToDouble(Steps[st].LowTqLim) + Convert.ToDouble(HiLoRange);



                    Steps[st].TargetTorque = Convert.ToDouble(Steps[st].LowTqLim) + Convert.ToDouble(HiLoRange / 2.0);
                    break;
                case (short)CartConfig.StategyEnums.STRATEGY_HIGH:



                    HiLoRange = Convert.ToDouble(CartConfig.GenCfg.GMStrategyPct) * Convert.ToDouble(Steps[st].HighTqLim);



                    Steps[st].LowTqLim = Convert.ToDouble(Steps[st].HighTqLim) - Convert.ToDouble(HiLoRange);



                    Steps[st].TargetTorque = Convert.ToDouble(Steps[st].HighTqLim) - (HiLoRange / 2.0);
                    break;
                default:
                    break;
            }

        }



        public string BuildParamErrorString(ref dynamic SetupErrs)
        {
            string TempStr = null;
            TempStr = "";

            if (Information.VarType(SetupErrs) == (VariantType.Array | VariantType.Object))
            {


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_SPINDLE_NAME)))
                    TempStr = TempStr + "**** Spindle Name: " + SetupErrs(VsCartParmIds.CARTID_SPINDLE_NAME) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PSET_NAME)))
                    TempStr = TempStr + "**** Parameter set name: " + SetupErrs(VsCartParmIds.CARTID_PSET_NAME) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_CYCLE_MODE)))
                    TempStr = TempStr + "**** Cycle Start Mode: " + SetupErrs(VsCartParmIds.CARTID_CYCLE_MODE) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TORQUE_UNITS)))
                    TempStr = TempStr + "**** Torque Units: " + SetupErrs(VsCartParmIds.CARTID_TORQUE_UNITS) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TARGET_TORQUE)))
                    TempStr = TempStr + "**** Target Torque: " + SetupErrs(VsCartParmIds.CARTID_TARGET_TORQUE) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_THRESHOLD_TORQUE)))
                    TempStr = TempStr + "**** Threshold Tq: " + SetupErrs(VsCartParmIds.CARTID_THRESHOLD_TORQUE) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_CTL_REF_TORQUE)))
                    TempStr = TempStr + "**** Control Ref Tq: " + SetupErrs(VsCartParmIds.CARTID_CTL_REF_TORQUE) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TORQUE_HIGH_LIM)))
                    TempStr = TempStr + "**** High Torque limit: " + SetupErrs(VsCartParmIds.CARTID_TORQUE_HIGH_LIM) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TORQUE_LOW_LIM)))
                    TempStr = TempStr + "**** Low Torque limit: " + SetupErrs(VsCartParmIds.CARTID_TORQUE_LOW_LIM) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DOWNSHIFT_TORQUE)))
                    TempStr = TempStr + "**** Downshift Torque: " + SetupErrs(VsCartParmIds.CARTID_DOWNSHIFT_TORQUE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DOWNSHIFT_SPEED)))
                    TempStr = TempStr + "**** Downshift Speed: " + SetupErrs(VsCartParmIds.CARTID_DOWNSHIFT_SPEED) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_RUNDOWN_SPEED)))
                    TempStr = TempStr + "**** Rundown Speed: " + SetupErrs(VsCartParmIds.CARTID_RUNDOWN_SPEED) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_JOG_SPEED)))
                    TempStr = TempStr + "**** Jog Speed: " + SetupErrs(VsCartParmIds.CARTID_JOG_SPEED) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_JOG_TIME)))
                    TempStr = TempStr + "**** Jog Time: " + SetupErrs(VsCartParmIds.CARTID_JOG_TIME) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DAS_ENABLE)))
                    TempStr = TempStr + "**** DAS Enable: " + SetupErrs(VsCartParmIds.CARTID_DAS_ENABLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL)))
                    TempStr = TempStr + "**** DAS Stop-when-full: " + SetupErrs(VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DAS_THRESHOLD)))
                    TempStr = TempStr + "**** Graph Tq Threshold: " + SetupErrs(VsCartParmIds.CARTID_DAS_THRESHOLD) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DAS_RATE)))
                    TempStr = TempStr + "**** Graph Sample Interval: " + SetupErrs(VsCartParmIds.CARTID_DAS_RATE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TORQUE_FILTER)))
                    TempStr = TempStr + "**** Torque Filter: " + SetupErrs(VsCartParmIds.CARTID_TORQUE_FILTER) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_ANGLE_ENABLE)))
                    TempStr = TempStr + "**** Angle Enabled: " + SetupErrs(VsCartParmIds.CARTID_ANGLE_ENABLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TARGET_ANGLE)))
                    TempStr = TempStr + "**** Target Angle: " + SetupErrs(VsCartParmIds.CARTID_TARGET_ANGLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT)))
                    TempStr = TempStr + "**** High Angle limit: " + SetupErrs(VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_ANGLE_LOW_LIMIT)))
                    TempStr = TempStr + "**** Low Angle limit: " + SetupErrs(VsCartParmIds.CARTID_ANGLE_LOW_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREFASTENING_THRESHOLD)))
                    TempStr = TempStr + "**** Pre-Fast Thresh: " + SetupErrs(VsCartParmIds.CARTID_PREFASTENING_THRESHOLD) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_SELFTAP_MODE_ENABLE)))
                    TempStr = TempStr + "**** SelfTap Enabled: " + SetupErrs(VsCartParmIds.CARTID_SELFTAP_MODE_ENABLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_SELFTAP_HIGH_LIMIT)))
                    TempStr = TempStr + "**** Self Tap High limit: " + SetupErrs(VsCartParmIds.CARTID_SELFTAP_HIGH_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_SELFTAP_LOW_LIMIT)))
                    TempStr = TempStr + "**** Self Tap Low limit: " + SetupErrs(VsCartParmIds.CARTID_SELFTAP_LOW_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_SELFTAP_END_ANGLE)))
                    TempStr = TempStr + "**** ST End Ang: " + SetupErrs(VsCartParmIds.CARTID_SELFTAP_END_ANGLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_MODE_ENABLE)))
                    TempStr = TempStr + "**** Prevailing Tq Enabled: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_MODE_ENABLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_HIGH_LIMIT)))
                    TempStr = TempStr + "**** Prev Tq High limit: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_HIGH_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_LOW_LIMIT)))
                    TempStr = TempStr + "**** Prev Tq Low limit: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_LOW_LIMIT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_1)))
                    TempStr = TempStr + "**** Prev Tq Ang 1: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_1) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_2)))
                    TempStr = TempStr + "**** Prev Tq Ang 2: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_2) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE)))
                    TempStr = TempStr + "**** Left-hand tightening flag: " + SetupErrs(VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_COMMENT)))
                    TempStr = TempStr + "**** Comment: " + SetupErrs(VsCartParmIds.CARTID_COMMENT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT)))
                    TempStr = TempStr + "**** Incomplete-cycle-is-reject flag: " + SetupErrs(VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT) + Constants.vbCrLf;


                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DISABLE_CONTROL)))
                    TempStr = TempStr + "**** Disable-control flag: " + SetupErrs(VsCartParmIds.CARTID_DISABLE_CONTROL) + Constants.vbCrLf;



                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST)))
                    TempStr = TempStr + "**** Prevailing Torque adjustment enable flag: " + SetupErrs(VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_JOG_IN_FORWARD)))
                    TempStr = TempStr + "**** Forward jog enable flag: " + SetupErrs(VsCartParmIds.CARTID_JOG_IN_FORWARD) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_JOG_IN_REVERSE)))
                    TempStr = TempStr + "**** Reverse jog enable flag: " + SetupErrs(VsCartParmIds.CARTID_JOG_IN_REVERSE) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_IOMAP_SEL)))
                    TempStr = TempStr + "**** I/O Map selection flag: " + SetupErrs(VsCartParmIds.CARTID_IOMAP_SEL) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_TORQUE_ADJUSTMENT)))
                    TempStr = TempStr + "**** Torque calibration adjustment factor: " + SetupErrs(VsCartParmIds.CARTID_TORQUE_ADJUSTMENT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_ANGLE_ADJUSTMENT)))
                    TempStr = TempStr + "**** Angle calibration adjustment factor: " + SetupErrs(VsCartParmIds.CARTID_ANGLE_ADJUSTMENT) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_DISABLE_PUSH_TO_START)))
                    TempStr = TempStr + "**** Disable push-to-start flag: " + SetupErrs(VsCartParmIds.CARTID_DISABLE_PUSH_TO_START) + Constants.vbCrLf;

                if (!string.IsNullOrEmpty(SetupErrs(VsCartParmIds.CARTID_HEADLIGHT_OPTION)))
                    TempStr = TempStr + "**** Headlight option: " + SetupErrs(VsCartParmIds.CARTID_DISABLE_PUSH_TO_START) + Constants.vbCrLf;
            }

            return TempStr;

        }

        private bool UsingAuxForStep()
        {
            bool functionReturnValue = false;

            if (Convert.ToBoolean(CartConfig.GenCfg.intNonFasteningWAuxButton))
            {
                if (IsNonFasteningStep("", Op))
                {
                    short Step_Renamed = (short)MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["Step#"].Value;
                    if (!IsFastenerDone(Step_Renamed, 1))
                    {
                        functionReturnValue = true;
                    }
                }
            }
            return functionReturnValue;
        }

        public bool IsNonFasteningStep(string strPSetName, NonFasteningStep Op)
        {
            bool functionReturnValue = false;
            try
            {
                string str_Renamed = null;
                string strN = null;
                short Pos = 0;
                short nStep = 0;
                short nSteps = 0;
                string strMachId = null;
                string strDesc = null;

                Op.Clear();
                if (string.IsNullOrEmpty(strPSetName))
                {

                    strPSetName = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["Description"].Value.ToString();
                }
                if (Strings.Len(strPSetName) < 4)
                    strPSetName = strPSetName + "    ";
                strMachId = Strings.Left(strPSetName, 4);
                str_Renamed = Strings.Right(strPSetName, Strings.Len(strPSetName) - 4);
                str_Renamed = Strings.Trim(str_Renamed);
                if (Strings.Left(str_Renamed, 1) == "[")
                {
                    str_Renamed = Strings.Right(str_Renamed, Strings.Len(str_Renamed) - 1);
                    str_Renamed = Strings.Trim(str_Renamed);
                    Pos = (short)Strings.InStr(str_Renamed, "/");
                    if ((Pos > 0))
                    {
                        strN = Strings.Left(str_Renamed, Pos - 1);
                        nStep = (short)Conversion.Int(Convert.ToDouble(strN));
                        str_Renamed = Strings.Right(str_Renamed, Strings.Len(str_Renamed) - Pos);
                        Pos = (short)Strings.InStr(str_Renamed, "]");
                        if ((Pos > 0))
                        {
                            strDesc = Strings.Right(str_Renamed, Strings.Len(str_Renamed) - Pos);
                            strDesc = Strings.Trim(strDesc);
                            strN = Strings.Left(str_Renamed, Pos - 1);
                            nSteps = (short)Conversion.Int(Convert.ToDouble(strN));
 
                            functionReturnValue = true;
                            Op.MachId = strMachId;
                            Op.Desc = strDesc;
                            Op.nStep = nStep;
                            Op.nSteps = nSteps;
                            //End If
                        }
                    }
                }
                return functionReturnValue;
            }
            catch (Exception)
            {
                return functionReturnValue;
            }
        }

        private bool DownloadParameters(bool bIsAudit, bool bAuxTrig)
        {
            bool functionReturnValue = false;
            int Result = (int)VsMainErrors.VS_SUCCESS;

            short Sp = 0;
            short i = 0;
            bool bSuccess = false;
            NonFasteningStep Op = null;

            Op = new NonFasteningStep();

            DisableAllSpindles();


            SetupParams[(int)VsCartParmIds.CARTID_SPINDLE_NAME] = "MFS II Spindle#" + Conversion.Str(Steps[Seq.Step_Renamed].Sp);

            SetupParams[(int)VsCartParmIds.CARTID_PSET_NAME] = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["Description"].Value;

            string strReturnString = null;
            if (!IsNonFasteningStep(SetupParams[(int)VsCartParmIds.CARTID_PSET_NAME].ToString(), Op))
            {

                SetupParams[(int)VsCartParmIds.CARTID_CYCLE_MODE] = CartConfig.GenCfg.CycleStartMode;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_UNITS] = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["TorqueUnits"].Value;



                SetupParams[(int)VsCartParmIds.CARTID_TARGET_TORQUE] = Steps[Seq.Step_Renamed].TargetTorque;


                SetupParams[(int)VsCartParmIds.CARTID_THRESHOLD_TORQUE] = Steps[Seq.Step_Renamed].ThresholdTk;


                SetupParams[(int)VsCartParmIds.CARTID_CTL_REF_TORQUE] = Steps[Seq.Step_Renamed].CtlRefTq;


                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_HIGH_LIM] = Steps[Seq.Step_Renamed].HighTqLim;


                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_LOW_LIM] = Steps[Seq.Step_Renamed].LowTqLim;



                SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_TORQUE] = Steps[Seq.Step_Renamed].DownShiftTk;


                SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_SPEED] = Steps[Seq.Step_Renamed].DownShiftSpd;


                SetupParams[(int)VsCartParmIds.CARTID_RUNDOWN_SPEED] = Steps[Seq.Step_Renamed].RunDownSpd;




                SetupParams[(int)VsCartParmIds.CARTID_DAS_ENABLE] = true;

                SetupParams[(int)VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL] = true;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_FILTER] = Steps[Seq.Step_Renamed].TorqueFilter;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ENABLE] = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["AngleEnable"].Value;



                SetupParams[(int)VsCartParmIds.CARTID_TARGET_ANGLE] = Steps[Seq.Step_Renamed].TargetAng;


                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT] = Steps[Seq.Step_Renamed].Ang_H;


                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_LOW_LIMIT] = Steps[Seq.Step_Renamed].Ang_L;

                SetupParams[(int)VsCartParmIds.CARTID_PREFASTENING_THRESHOLD] = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["PreFasThres"].Value;

                SetupParams[(int)VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE] = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["CCW"].Value;

                SetupParams[(int)VsCartParmIds.CARTID_COMMENT] = "MFS II Downloaded these parameters";

                SetupParams[(int)VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT] = false;

                SetupParams[(int)VsCartParmIds.CARTID_DISABLE_CONTROL] = false;
                Sp = Steps[Seq.Step_Renamed].Sp;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST] = false;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_ADJUSTMENT] = 0.0;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ADJUSTMENT] = 0.0;

                SetupParams[(int)VsCartParmIds.CARTID_DISABLE_PUSH_TO_START] = CartConfig.GenCfg.bDisablePushToStart;
                SetupParams[(int)VsCartParmIds.CARTID_HEADLIGHT_OPTION] = eInterfaceEnums.CARTID_HEADLIGHT_OPTION_DEFAULT;

                strReturnString = SendCartStepParameters();

                string msg = "";
                if (Conversion.Val(Strings.Mid(strReturnString, 1, 1)) == (double)VsMainErrors.VS_SUCCESS && Conversion.Val(strReturnString) != 999)
                {
                    bSuccess = true;
                    StopDelayTimer();
                    ParamDownLoadComplete(null, null);
                }
                else
                if (Conversion.Val(strReturnString) == 999)
                {
                    msg = "999 Tool not capable.  The target torque selected for this rundown can not be perfromed with the current tool.  The tool will still torque the bolt to its max capacity (look on the tool to find max capacity).  To fix this, click the Stop button, change the wired tool or have Sal change the sequence to use a different tool. Then click the Start button.";
                    bSuccess = true;
                    StopDelayTimer();
                    ParamDownLoadComplete(null, null);
                }
                else
                {
                    strReturnString = "Error = " + strReturnString;
                    Result = (int)VsMainErrors.VS_NO_DEVICE_AVAILABLE;
                    msg = strReturnString; 
                }

                BeginInvoke(new Action(() => {
                    lblClecoTestOutput.Text = msg;
                    if (msg.Length == 0)
                    {
                        lblClecoTestOutput.BackColor = System.Drawing.ColorTranslator.FromOle(0x808080);
                    }
                    else
                    {
                        lblClecoTestOutput.Visible = true;

                        if(msg == strReturnString)
                        {
                            lblClecoTestOutput.Text = "**** Invalid parameters; Error = " + Conversion.Str(Result) + " " + BuildParamErrorString(ref SetupErrs) + strReturnString;
                        }
                        else
                        {
                            lblClecoTestOutput.Text = msg; 
                        }
                        lblClecoTestOutput.BackColor = System.Drawing.Color.Yellow;
                    }
                }));


            }
            else // NonFastening Settings
            {

                SetupParams[(int)VsCartParmIds.CARTID_CYCLE_MODE] = CartConfig.GenCfg.CycleStartMode;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_UNITS] = "Nm";


                SetupParams[(int)VsCartParmIds.CARTID_TARGET_TORQUE] = 10;

                SetupParams[(int)VsCartParmIds.CARTID_THRESHOLD_TORQUE] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_CTL_REF_TORQUE] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_HIGH_LIM] = 15;

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_LOW_LIM] = 0;


                SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_TORQUE] = 5;

                SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_SPEED] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_RUNDOWN_SPEED] = 0;


                SetupParams[(int)VsCartParmIds.CARTID_JOG_IN_FORWARD] = false;

                SetupParams[(int)VsCartParmIds.CARTID_JOG_TIME] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_JOG_SPEED] = 0;


                SetupParams[(int)VsCartParmIds.CARTID_DAS_ENABLE] = false;
                // Non torque operations

                SetupParams[(int)VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL] = true;
                // Always default to no wraparound of buffer

                SetupParams[(int)VsCartParmIds.CARTID_DAS_THRESHOLD] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_DAS_RATE] = 40;


                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_FILTER] = 3;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ENABLE] = false;


                SetupParams[(int)VsCartParmIds.CARTID_TARGET_ANGLE] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT] = 1000;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_LOW_LIMIT] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_PREFASTENING_THRESHOLD] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_SELFTAP_MODE_ENABLE] = false;

                SetupParams[(int)VsCartParmIds.CARTID_SELFTAP_HIGH_LIMIT] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_SELFTAP_LOW_LIMIT] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_SELFTAP_END_ANGLE] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_MODE_ENABLE] = false;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_HIGH_LIMIT] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_LOW_LIMIT] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_1] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ANGLE_2] = 0;

                SetupParams[(int)VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE] = false;


                SetupParams[(int)VsCartParmIds.CARTID_COMMENT] = "Non-Fastening Operation";

                SetupParams[(int)VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT] = false;
                // Default to incomplete cycle is not reject


                SetupParams[(int)VsCartParmIds.CARTID_DISABLE_CONTROL] = false;
                Sp = Steps[Seq.Step_Renamed].Sp;


                SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST] = false;

                SetupParams[(int)VsCartParmIds.CARTID_JOG_IN_REVERSE] = false;
                if (bAuxTrig)
                {

                    SetupParams[(int)VsCartParmIds.CARTID_IOMAP_SEL] = eInterfaceEnums.CARTID_IOMAP_AUXTRIG;
                }
                else
                {

                    SetupParams[(int)VsCartParmIds.CARTID_IOMAP_SEL] = eInterfaceEnums.CARTID_IOMAP_DEFAULT;
                }

                SetupParams[(int)VsCartParmIds.CARTID_TORQUE_ADJUSTMENT] = 0.0;

                SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ADJUSTMENT] = 0.0;

                SetupParams[(int)VsCartParmIds.CARTID_DISABLE_PUSH_TO_START] = CartConfig.GenCfg.bDisablePushToStart;
                SetupParams[(int)VsCartParmIds.CARTID_HEADLIGHT_OPTION] = eInterfaceEnums.CARTID_HEADLIGHT_OPTION_DEFAULT;
                bSuccess = false;

                if (bSuccess)
                {
                    Result = (int)VsMainErrors.VS_SUCCESS;
                }
            }
            if (Result != (int)VsMainErrors.VS_SUCCESS)
            {
                functionReturnValue = false;
            }
            else
            {
                functionReturnValue = true;
                ParamDownLoadComplete(null, null);

            }
            return functionReturnValue;

        }




        private void StatusTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
        {
        }


        private void SetCurrFastFromProgram(short Fast)
        {
            Seq.Fast = Fast;
            Seq.iFastCurr = (short)(Steps[Seq.Step_Renamed].iFast1st + Seq.Fast - 1);
        }




        private void SetCurrFastFromGrid()
        {

            UpdateRundownInfo(false);

            object obj = StepTableGrid.CurrentCell.RowIndex;
            Seq.Fast = (short)(IndexFromBookmark(obj, 0) + 1);
            Seq.iFastCurr = (short)(Steps[Seq.Step_Renamed].iFast1st + Seq.Fast - 1);
            UpdateAvailableUserFunctions();
        }



        private delegate void xUpdateAvailableUserFunctions();
        private void UpdateAvailableUserFunctions()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new xUpdateAvailableUserFunctions(this.UpdateAvailableUserFunctions));
            }
            else
            {
                NonFasteningStep Op = null;
                Op = new NonFasteningStep();






                switch (Seq.State)
                {
                    case (short)States.STATE_INITIAL:
                        _cmdToolBarBtn_0.Text = START_TEXT;
                        // Set Start/Stop to "Start", disabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_START];
                        _cmdToolBarBtn_0.Enabled = false;

                        // Comment
                        _cmdToolBarBtn_4.Enabled = false;
                        // Rerun
                        _cmdToolBarBtn_12.Enabled = true;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = false;
                        // Show Rundowns
                        _cmdToolBarBtn_9.Enabled = true;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = false;
                        break;

                    case (short)States.STATE_STOPPED:
                        _cmdToolBarBtn_0.Text = START_TEXT;
                        // Set Start/Stop to "Start", enabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_START];
                        _cmdToolBarBtn_0.Enabled = true;


                        _cmdToolBarBtn_4.Enabled = false;
                        // Rerun
                        _cmdToolBarBtn_12.Enabled = true;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = true;
                        // Show Rundowns

                        _cmdToolBarBtn_9.Enabled = true;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_WAITING_FOR_USER_TO_START_STEP:
                    case (short)States.STATE_PAUSED_ON_COMPLETE_FASTENER:



                        _cmdToolBarBtn_0.Text = STOP_TEXT;
                        // Set Start/Stop to "Stop", enabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_STOP];
                        _cmdToolBarBtn_0.Enabled = true;



                        // Rerun: allow only if at least 1 rundown
                        _cmdToolBarBtn_4.Enabled = (Seq.SeqOpt.bAllowReruns & FastData[Seq.iFastCurr].bFastHasRundowns);


                        _cmdToolBarBtn_12.Enabled = true;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = true;
                        // Show Rundowns
                        _cmdToolBarBtn_9.Enabled = false;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_PAUSED_ON_INVALID_TOOL_SPEC:
                    case (short)States.STATE_PAUSED_ON_INVALID_PARAMETERS:

                        _cmdToolBarBtn_0.Text = STOP_TEXT;
                        // Set Start/Stop to "Stop", enabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_STOP];


                        _cmdToolBarBtn_0.Enabled = true;

                        _cmdToolBarBtn_4.Enabled = false;
                        // Rerun

                        _cmdToolBarBtn_12.Enabled = true;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = true;
                        // Show Rundowns
                        _cmdToolBarBtn_9.Enabled = false;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = true;
                        break;

                    case (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD:
                    case (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS:

                        _cmdToolBarBtn_0.Text = STOP_TEXT;
                        // Set Start/Stop to "Stop", conditionally enabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_STOP];
                        if (Seq.State == (short)States.STATE_DELAYING_BETWEEN_RUNDOWNS)
                        {
                            _cmdToolBarBtn_0.Enabled = true;
                        }
                        else
                        {
                            _cmdToolBarBtn_0.Enabled = false;
                        }
                        _cmdToolBarBtn_4.Enabled = false;
                        // Rerun
                        _cmdToolBarBtn_12.Enabled = false;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = false;
                        // Show Rundowns
                        _cmdToolBarBtn_9.Enabled = false;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = false;
                        break;



                    case (short)States.STATE_WAITING_FOR_RUNDOWN:



                        _cmdToolBarBtn_0.Text = STOP_TEXT;
                        // Set Start/Stop to "Stop", enabled

                        _cmdToolBarBtn_0.Image = this.ImageList1.Images[(int)ImageEnums.IMAGE_STOP];
                        _cmdToolBarBtn_0.Enabled = true;

                        // Rerun: allow only if at least 1 rundown
                        _cmdToolBarBtn_4.Enabled = Seq.SeqOpt.bAllowReruns;// & FastData[Seq.iFastCurr].bFastHasRundowns;
                        _cmdToolBarBtn_12.Enabled = true;
                        // Sequence Options
                        _cmdToolBarBtn_10.Enabled = true;

                        _cmdToolBarBtn_9.Enabled = false;
                        // Exit
                        Seq.bUserCanChangeStepOrFast = true;
                        break;





                    default:
                        return;

                }


            }


        }












































































        public delegate void UpdateStatusAndStrDelegate(string status, string instruction);

        private void UpdateStatusAndInstr(string Status, string Instructions)
        {
            if (this.InvokeRequired)
            {
                object[] myArray = new object[2];
                myArray[0] = Status;
                myArray[1] = Instructions;
                this.BeginInvoke(new UpdateStatusAndStrDelegate(UpdateStatus), myArray);
            }
            else
            {
                UpdateStatus(Status, Instructions);
            }

        }

        private void UpdateStatus(string status, string instr)
        {
            StatusBox.Text = status;
            ToolTip1.SetToolTip(StatusBox, status);
            InstructionsBox.Text = instr;
            ToolTip1.SetToolTip(InstructionsBox, instr);
        }

        private void SetSequenceOptions()
        {


            Seq.SeqOpt = CartConfig.SeqOpt;

            if (Seq.SeqOpt.CollectGraphs == "Never")
            {
                Seq.bCollectGraphs = false;
            }
            else
            {
                Seq.bCollectGraphs = true;
                if (Seq.SeqOpt.CollectGraphs == "RejectsOnly")
                {
                    Seq.bRejectGraphsOnly = true;
                }
                else
                {
                    Seq.bRejectGraphsOnly = false;
                }
            }

        }

        private void UpdateRunningIndicator()
        {
            SeqRunningIndicator.Text = ""; 

            if (Seq.State != (short)States.STATE_INITIAL & Seq.State != (short)States.STATE_STOPPED)
            {

                SeqRunningIndicator.BackColor = System.Drawing.ColorTranslator.FromOle(Information.QBColor(11));

                // Light blue if running
            }
            else
            {

                SeqRunningIndicator.BackColor = System.Drawing.ColorTranslator.FromOle(0xc0c0c0);
                // Gray if not
            }

        }

        private void UpdateCurrentBuildAndSeq()
        {
            if (!string.IsNullOrEmpty(CurrBuild))
            {
                cboBuildNames.Text = CurrBuild;
            }
        }

        private void UpdateDisplayForCurrentState()
        {

            UpdateAvailableUserFunctions();
            UpdateRunningIndicator();

            if (Seq.bBuildAndSeqIsOpen)
            {
                StepTableGrid.Refresh();
                LoadFastTable();
                dataGridView1.Refresh();
            }
        }

        public delegate void LoadFastTableDelegate();
        public void LoadFastTable()
        {
            if (this.dataGridView1.InvokeRequired)
            {
                this.BeginInvoke(new LoadFastTableDelegate(LoadFastTableCrossThread));
            }
            else
            {
                LoadFastTableCrossThread();
            }
        }

        Image checkmarkmediumimage = Image.FromFile("checkmarkmedium.png");
        Image checkmarksmallimage = Image.FromFile("checkmarksmall.png");
        Image blankimage = Image.FromFile("blank.png");
        DataTable fastDT;

        private void LoadFastTableCrossThread()
        {

            // select PeakTorque, FastenerNum, Timestamp from Rundowns as z where z.StepID = 86722 and z.Timestamp = (select max(x.Timestamp) from Rundowns as x where x.StepID = 86722 and x.FastenerNum = z.FastenerNum) order by fastenernum;

            if (dataGridView1.DataSource != null)
            {
                DataTable dataTable = (DataTable)dataGridView1.DataSource;
                dataTable.Clear();
            }


            short Fast = 1;
            short iFDat = 0;


            fastDT = new DataTable();

            fastDT.Columns.Add("Fast#", typeof(int));
            fastDT.Columns.Add("Params", typeof(string));
            fastDT.Columns.Add("PeakTorque", typeof(string));
            fastDT.Columns.Add("Angle", typeof(string));
            fastDT.Columns.Add("Status", typeof(string));
            fastDT.Columns.Add("OK", typeof(Image));
            //fastDT.Columns.Add("AuditValue", typeof(string));
            fastDT.Columns.Add("Graph", typeof(bool));
            fastDT.Columns.Add("Done?", typeof(Image));

            iFDat = (short)(Steps[Seq.Step_Renamed].iFast1st);

            for (int fastRowCount = 0; fastRowCount < Steps[Seq.Step_Renamed].nFastenersReqd; fastRowCount++)
            {
                DataRow dataRow = fastDT.NewRow();
                dataRow["Fast#"] = Conversion.Str(Fast);
                double fdHTq = Convert.ToDouble(Steps[Seq.Step_Renamed].HighTqLim);
                double fdTTq = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetTorque);
                double fdLTq = Convert.ToDouble(Steps[Seq.Step_Renamed].LowTqLim);
                double shTq = Convert.ToDouble(Steps[Seq.Step_Renamed].HighTqLim);
                double shTTq = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetTorque);
                double sLTq = Convert.ToDouble(Steps[Seq.Step_Renamed].LowTqLim);
                double shAnH = Convert.ToDouble(Steps[Seq.Step_Renamed].Ang_H);
                double shAnL = Convert.ToDouble(Steps[Seq.Step_Renamed].Ang_L);
                double shAnT = Convert.ToDouble(Steps[Seq.Step_Renamed].TargetAng);

                // Set the check-box based on what is on the steps data
                dataRow["Graph"] = Steps[Seq.Step_Renamed].graph_trace[fastRowCount];


                if (FastData[iFDat].bFastHasRundowns)
                {
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        dataRow["Params"] = "TH: " + FmtTorque(ref fdHTq) + " AH: " + shAnH + Environment.NewLine + "TT: " + FmtTorque(ref fdTTq) + " AT: " + shAnT + Environment.NewLine + "TL: " + FmtTorque(ref fdLTq) + " Al: " + shAnL;
                    }
                    else
                    {
                        dataRow["Params"] = "HT: " + FmtTorque(ref fdHTq) + Environment.NewLine + "TT: " + FmtTorque(ref fdTTq) + Environment.NewLine + "TL: " + FmtTorque(ref fdLTq);
                    }
                }
                else
                {
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        dataRow["Params"] = "TH: " + FmtTorque(ref shTq) + " AH: " + shAnH + Environment.NewLine + "TT: " + FmtTorque(ref shTTq) + " AT: " + shAnT + Environment.NewLine + "TL: " + FmtTorque(ref sLTq) + " AL: " + shAnL;
                    }
                    else
                    {
                        dataRow["Params"] = "HT: " + FmtTorque(ref shTq) + Environment.NewLine + "TT: " + FmtTorque(ref shTTq) + Environment.NewLine + "TL: " + FmtTorque(ref sLTq);
                    }
                }
                fastDT.Rows.Add(dataRow);

                fastDT.Rows[fastRowCount]["Done?"] = blankimage; // Image.FromFile("blank.png");// imageToByteArray(blankimagedone1);
                fastDT.Rows[fastRowCount]["OK"] = blankimage; // Image.FromFile("blank.png"); //imageToByteArray(blankimage);

                if (FastData[iFDat].bFastHasRundowns && !IsNonFasteningStep("", Op))
                {
                    double peakTrq = Math.Round(Convert.ToDouble(FastData[iFDat].PeakTorque), 2);
                    fastDT.Rows[fastRowCount]["PeakTorque"] = peakTrq.ToString();
                }
                else
                {
                    fastDT.Rows[fastRowCount]["PeakTorque"] = "";
                }
                if (Steps[Seq.Step_Renamed].bAngleEnabled && FastData[iFDat].bFastHasRundowns & !IsNonFasteningStep("", Op))
                {
                    fastDT.Rows[fastRowCount]["Angle"] = Strings.FormatNumber(FastData[iFDat].FinalAngle, 0, TriState.UseDefault, TriState.UseDefault, TriState.False);
                }
                else
                {
                    fastDT.Rows[fastRowCount]["Angle"] = "";
                }

                if (FastData[iFDat].bFastHasRundowns)
                {
                    fastDT.Rows[fastRowCount]["Status"] = FastData[iFDat].CycleStatus;
                }
                else
                {
                    fastDT.Rows[fastRowCount]["Status"] = "";
                }


                if (FastData[iFDat].CycleGood)
                {
                    fastDT.Rows[fastRowCount]["OK"] = checkmarksmallimage;
                }


                if (Seq.State != (short)States.STATE_WAITING_FOR_RUNDOWN || Fast != Seq.Fast) {
                    if (IsFastenerDone(Seq.Step_Renamed, Fast))
                    {
                        fastDT.Rows[fastRowCount]["Done?"] = checkmarksmallimage;
                    }
                    else
                    {
                        fastDT.Rows[fastRowCount]["Done?"] = blankimage;
                        fastDT.Rows[fastRowCount]["OK"] = fastDT.Rows[fastRowCount]["Done?"];
                    }
                }
                else
                {
                    fastDT.Rows[fastRowCount]["Done?"] = blankimage;
                    fastDT.Rows[fastRowCount]["OK"] = fastDT.Rows[fastRowCount]["Done?"];
                    fastDT.Rows[fastRowCount]["PeakTorque"] = "";
                    fastDT.Rows[fastRowCount]["Angle"] = "";
                    fastDT.Rows[fastRowCount]["Status"] = "";
                }

                iFDat++;

                Fast++;
            }

            dataGridView1.DataSource = fastDT;
            dataGridView1.ClearSelection();


            dataGridView1.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Pixel);

            dataGridView1.BackgroundColor = Color.LemonChiffon;
            dataGridView1.BackgroundColor = this.BackColor; 

            dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Columns[0].DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            this.dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //dataGridView1.Columns[0].Width = 50;
            //dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //dataGridView1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //dataGridView1.Columns[2].Width = 90;
            //dataGridView1.Columns[3].Width = 50;
            //dataGridView1.Columns[4].Width = 90;

            //dataGridView1.Columns["OK"].Width = 40;
            //dataGridView1.Columns["Graph"].Width = 50;

            for (int l = 0; l < dataGridView1.Columns.Count; ++l)
            {
                dataGridView1.Columns[l].ReadOnly = true;
                dataGridView1.Columns[l].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = false;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top;




            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (Seq.State == (short)States.STATE_STOPPED)
            {
                int l = Steps[Seq.Step_Renamed].nFastenersDone - 1;
                if (l < 0)
                {
                    l = 0;
                }
                this.dataGridView1.Rows[l].DefaultCellStyle.BackColor = Color.Cyan;
                this.dataGridView1.Rows[l].Cells["OK"].Style.ForeColor = Color.Cyan;
            }
            else
            if (this.dataGridView1.Rows.Count > 0)
            {
                if (Seq.Fast <= this.dataGridView1.Rows.Count)
                {
                    this.dataGridView1.Rows[Seq.Fast - 1].DefaultCellStyle.BackColor = Color.Cyan;
                }
                else
                {
                    this.dataGridView1.Rows[0].DefaultCellStyle.BackColor = Color.Cyan;
                }
            }

            if (Steps[Seq.Step_Renamed].bAngleEnabled == true)
            {
                lblTAY.Visible = true;
            }
            else
            {
                lblTAY.Visible = false;
            }

        }


        public void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }


        private byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
            return ms.ToArray();
        }


        public void cmdToolBarBtn_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            short Index = Convert.ToInt16(((Button)eventSender).Name.Split('_')[2]);

            lblRunClecoDownData.Visible = false;
            lblClecoTestOutput.Visible = false;

            switch (Index)
            {
                case 0:
                    // Start / Stop
                    if (_cmdToolBarBtn_0.Text == START_TEXT)
                    {
                        CartConfig.pbolDisplayData2Grid = true;

                        bool oldOPToolEnabled = modApexAPI.pboolOPToolEnabled;
                        modApexAPI.pboolOPToolEnabled = true;

                        SeqEx_Main((short)EventCodes.EVCODE_START_PRESSED);
                        modApexAPI.pboolOPToolEnabled = oldOPToolEnabled;

                        Seq.bDownloadInProcess = false;

                        SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);

                    }
                    else
                    {

                        SeqEx_Main((short)EventCodes.EVCODE_STOP_PRESSED);
                        DisableTool();

                    }
                    break;

                case 1:
                    break;

                case 2:
                    // Run Step
                    SeqEx_Main((short)EventCodes.EVCODE_RUN_STEP_PRESSED);
                    break;

                case 3:
                    // Comment
                    break;

                case 4:
                    // Rerun
                    {
                        bool oldOPToolEnabled = modApexAPI.pboolOPToolEnabled;
                        modApexAPI.pboolOPToolEnabled = true;
                        SeqEx_Main((short)EventCodes.EVCODE_RERUN_PRESSED);
                        modApexAPI.pboolOPToolEnabled = oldOPToolEnabled;
                    }

                    break;

                case 5:
                    break;

                case 6:
                    break;

                case 7:
                    break;

                case 8:
                    break;

                case 9:
                    // Exit
                    bool tru = true;
                    SeqEx_HandleExit(ref tru);
                    break;

                case 10:
                    // Show Rundowns
                    bShowRundowns = true;
                    Module1.fShowRundownsForm.Show();
                    Module1.fShowRundownsForm.UpdateRundowns();
                    break;

                case 11:
                    break;


                case 12:
                    {
                        if (MFSIISecurity.Login((short)(MFSIISecurity.MFSIIUsersType.MFSII_UsersType_OrdinaryUsers), false, "", -1, -1))
                        {
                            MyProject.Forms.dlgSeqOptions.ShowDialog();
                            SetSequenceOptions();
                            UpdateAvailableUserFunctions();
                        }
                    }
                    break;

                case 13:
                    break;
                case 14:
                    // Edit Sequence Library
                    {
                        if (MFSIISecurity.Login((short)(MFSIISecurity.MFSIIUsersType.MFSII_UsersType_OrdinaryUsers), false, "", -1, -1))
                        {
                            if (Seq.bBuildAndSeqIsOpen)
                            {
                                Module1.CurrEdit_SeqId = CurrSeqId;
                                Module1.CurrEdit_Step = Seq.Step_Renamed;
                            }
                            MyProject.Forms.frmEditSeq.cmdDelete.Visible = false;
                            MyProject.Forms.frmEditSeq.ShowDialog();
                            ReopenCurrBuildAndSeq();
                        }
                    }
                    break;
            }

        }


        public void SetStepPicDisplay(ref bool bStatus)
        {
            Seq.bDisplayPictures = bStatus;
        }




        public enum CtlIDs
        {
            // Indices for control arrays
            CTLID_Desc = 0,
            CTLID_NumFastReqd = 1,
            CTLID_FastPartNum = 2,
            CTLID_UPC = 3,
            CTLID_FNA = 4,
            CTLID_Sheet = 5,
            CTLID_Option1 = 6,
            CTLID_Option2 = 7,
            CTLID_Part1 = 8,
            CTLID_Part2 = 9,
            CTLID_PicFile = 10,
            CTLID_HighTqLim = 11,
            CTLID_TargetTq = 12,
            CTLID_LowTqLim = 13,
            CTLID_ThresholdTq = 14,
            CTLID_ControlRefTq = 15,
            CTLID_DownshiftSpeed = 16,
            CTLID_DownshiftTq = 17,
            CTLID_RundownSpeed = 18,
            CTLID_JogSpeed = 19,
            CTLID_JogTime = 20,
            CTLID_DASThreshold = 21,
            CTLID_DASInterval = 22,
            CTLID_HighAngLim = 23,
            CTLID_TargetAng = 24,
            CTLID_LowAngLim = 25,
            CTLID_PreFastThresh = 26,
            CTLID_SelfTapHigh = 27,
            CTLID_SelfTapLow = 28,
            CTLID_SelfTapEndAng = 29,
            CTLID_PrevTqHigh = 30,
            CTLID_PrevTqLow = 31,
            CTLID_PrevTqAng1 = 32,
            CTLID_PrevTqAng2 = 33,
            CTLID_CPSC = 34,
            CTLID_SockPartNum = 35,
            CTLID_SockLoc = 36,
            CTLID_Spec = 37,
            CTLID_Tolerance = 38,
            CTLID_DeviceNum = 39,
            CTLID_DescCopy1 = 40,
            CTLID_NF_DESC = 41,
            CTLID_StartingStepNbr = 42,
            CTLID_NbrSteps = 43
        }



        private void UpdateRundownInfo(bool bDisplay)
        {
            bool bNonTorqueStep = false;

            // Always reset for displaying a standard fastening step
            //
            lblTqUnits.Visible = true;
            LastRundownPeakTorque.Visible = true;
            LastRundownFinalAngle.Visible = true;

            bNonTorqueStep = IsNonFasteningStep("", Op);
            if (bNonTorqueStep)
            {
                _cmdToolBarBtn_4.Text = "&Undo";
            }
            else
            {
                _cmdToolBarBtn_4.Text = "&Rerun";
            }

            if (bDisplay)
            {

                short i = (short)(Seq.iFastCurr);

                StepLabel.Text = "Step";
                LastRundownStep.Text = Conversion.Str(Seq.Step_Renamed);
                FastLabel.Text = "Fast";
                LastRundownFast.Text = Conversion.Str(Seq.Fast);

                Color backcolor = System.Drawing.ColorTranslator.FromOle(0xc000);
                if (!FastData[i].CycleGood)
                {
                    backcolor = System.Drawing.Color.Red;
                }

                StepLabel.BackColor = backcolor;
                LastRundownStep.BackColor = backcolor;
                FastLabel.BackColor = backcolor;
                LastRundownFast.BackColor = backcolor;
                LastRundownStatusFrame.BackColor = backcolor;
                Label2.BackColor = backcolor;
                Label3.BackColor = backcolor;
                lblTqUnits.BackColor = backcolor;
                LastRundownPeakTorque.BackColor = backcolor;
                LastRundownFinalAngle.BackColor = backcolor;

                if (!bNonTorqueStep)
                {
                    double fData;
                    Double.TryParse(FastData[i].PeakTorque.ToString(), out fData);

                    Label2.Text = "Torque";
                    LastRundownPeakTorque.Text = FmtTorque(ref fData);

                    lblTqUnits.Text = MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["TorqueUnits"].Value.ToString();
                    if (Steps[Seq.Step_Renamed].bAngleEnabled)
                    {
                        Label3.Text = "Angle";
                        LastRundownFinalAngle.Text = Strings.FormatNumber(FastData[i].FinalAngle, 0, TriState.UseDefault, TriState.UseDefault, TriState.False);
                    }
                }
                else
                {
                    Label2.Text = "Operation";
                    if (FastData[i].CycleGood)
                    {
                        LastRundownPeakTorque.Text = "Good";
                    }
                    else
                    {
                        LastRundownPeakTorque.Text = "Undo";
                    }
                }

            }
            else
            {
                LastRundownStatusFrame.BackColor = this.BackColor;
                StepLabel.Text = "";
                LastRundownStep.Text = "";
                FastLabel.Text = "";
                LastRundownFast.Text = "";
                Label2.Text = "";
                Label3.Text = "";
                lblTqUnits.Text = "";
                StepLabel.BackColor = this.BackColor;
                LastRundownStep.BackColor = this.BackColor;
                FastLabel.BackColor = this.BackColor;
                LastRundownFast.BackColor = this.BackColor;
                Label2.BackColor = this.BackColor;
                Label3.BackColor = this.BackColor;
                lblTqUnits.BackColor = this.BackColor;
                LastRundownPeakTorque.BackColor = this.BackColor;
                LastRundownFinalAngle.BackColor = this.BackColor;

                LastRundownPeakTorque.Text = "";
                LastRundownFinalAngle.Text = "";
                return;
            }

        }




        private void GetRundownData(ref short Sp)
        {
            bool bResult = false;
            int ItemQuality = 0;
            short i = 0;

            i = Seq.iFastCurr;

            FastData[i].bIsRerun = FastData[i].bFastHasRundowns | FastData[i].bWaitingForRerun;

            FastData[i].bFastHasRundowns = true;
            FastData[i].bWaitingForRerun = false;



            FastData[i].ToolSerialNum = RunSeqData.SpData[Sp - 1].ToolSerialNum.Value;


            FastData[i].PeakTorque = RunSeqData.SpData[Sp - 1].PeakTorque.Value;


            FastData[i].FinalAngle = RunSeqData.SpData[Sp - 1].FinalAngle.Value;


            FastData[i].HighTqLim = Steps[Seq.Step_Renamed].HighTqLim;


            FastData[i].TargetTorque = Steps[Seq.Step_Renamed].TargetTorque;


            FastData[i].LowTqLim = Steps[Seq.Step_Renamed].LowTqLim;


            FastData[i].ThresholdTk = Steps[Seq.Step_Renamed].ThresholdTk;


            FastData[i].CtlRefTq = Steps[Seq.Step_Renamed].CtlRefTq;


            FastData[i].DownShiftTk = Steps[Seq.Step_Renamed].DownShiftTk;


            FastData[i].RunDownSpd = Steps[Seq.Step_Renamed].RunDownSpd;


            FastData[i].DownShiftSpd = Steps[Seq.Step_Renamed].DownShiftSpd;


            FastData[i].TorqueFilter = Steps[Seq.Step_Renamed].TorqueFilter;


            FastData[i].TargetAng = Steps[Seq.Step_Renamed].TargetAng;


            FastData[i].Ang_H = Steps[Seq.Step_Renamed].Ang_H;


            FastData[i].Ang_L = Steps[Seq.Step_Renamed].Ang_L;


            if (Convert.ToBoolean(RunSeqData.SpData[Sp - 1].CycleGood.Value))
            {
                FastData[i].CycleGood = true;
            }
            else
            {
                FastData[i].CycleGood = false;
            }



            FastData[i].CycleStatus = RunSeqData.SpData[Sp - 1].CycleStatus.Value;

        }






        private void SeqEx_HandleRerun()
        {
            short iFast1st = 0;
            short ifast = 0;
            short iFastLast = 0;

            iFast1st = (short)Steps[Seq.Step_Renamed].iFast1st;
            ifast = (short)(Steps[Seq.Step_Renamed].nFastenersReqd - 1);
            iFastLast = (short)(Convert.ToInt32(iFast1st) + ifast);

            if (Seq.sRerunFastNo < iFast1st || Seq.sRerunFastNo > iFastLast)
            {
                Seq.sRerunFastNo = Seq.iFastCurr;
            }

            // --- Now reset "bFastHasRundowns" to False for 1 or all fasteners in Step.
            //     Do this only for fasteners that have rundowns or audits.
            //     Update "NumFastenersDone" for the Step
            //

            /*ANB - do not modify anything for rerun 1 fastener - LoadFastTableCrossThread will handle clearing and selection*/

            if (Seq.SeqOpt.RerunOption == Convert.ToInt16(CartConfig.RerunOptions.RERUNALLFASTENER))
            {
                for (ifast = iFast1st; ifast <= iFastLast; ifast++)
                {
                    if (FastData[ifast].bFastHasRundowns | FastData[ifast].bAuditWasRead)
                    {
                        FastData[ifast].bWaitingForRerun = true;
                        FastData[ifast].bFastHasRundowns = false;
                        FastData[ifast].bAuditWasRead = false;
                    }
                }
            }
            else
            {
                //Seq.
                iFast1st = (short)(Seq.sRerunFastNo);
                iFastLast = (short)Seq.sRerunFastNo;
            }

            Steps[Seq.Step_Renamed].nFastenersDone = GetNumFastenersDone(Seq.Step_Renamed);
            gReRunInProgress = true;

            Seq.iFastCurr = iFast1st;

            SeqEx_HandleStartOfNewStep();
        }


        public void SeqExCancelRerun()
        {
            Seq.bRerunCancelled = true;
        }



        public void SeqExSetRerunInfo(ref string sReason, ref string sComment)
        {
            Seq.sRerunReason = sReason;
            Seq.sRerunComment = sComment;
        }



        private string GetReadyString()
        {
            string functionReturnValue = null;
            if (FastData[Seq.iFastCurr].bFastHasRundowns)
            {
                functionReturnValue = "Ready (Rerun)";
            }
            else
            {
                functionReturnValue = "Ready";
            }
            return functionReturnValue;
        }




        private string GetUseToolString()
        {
            string functionReturnValue = null;

            if (!IsNonFasteningStep("", Op))
            {
                if (ToolLib.pstrMultiToolsString.Length > 0)
                {
                    functionReturnValue = "Use " + ToolLib.pstrMultiToolsString;
                }
                else
                {
                    if (Steps[Seq.Step_Renamed].ToolSpecMode == Convert.ToInt16(ToolSpecEnums.TOOLSPECMODE_SPECIFIC))
                    {
                        functionReturnValue = "Use \"" + Steps[Seq.Step_Renamed].ToolName + "\"";
                    }
                    else
                    {
                        functionReturnValue = "No Tool Selected to Run this Step";
                    }
                }

            }
            else
            {
                if (Convert.ToBoolean(CartConfig.GenCfg.intNonFasteningWAuxButton))
                {
                    functionReturnValue = "Press the auxiliary button on any tool";
                }
                else
                {
                    functionReturnValue = "Press the trigger on any tool";
                }
            }
            return functionReturnValue;
        }



        private void HandleBadRundown()
        {

            if (CartConfig.GenCfg.bBeepOnReject)
                BeepForReject();

        }




        private void BeepForReject()
        {
            Interaction.Beep();
            BeepCt = 3;
            BeepTimer.Interval = 250;
            BeepTimer.Enabled = true;
        }




        private void BeepTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
        {
            Interaction.Beep();
            int beepCt = BeepCt - 1;
            BeepCt = Convert.ToInt16(beepCt);
            if (BeepCt <= 0)
                BeepTimer.Enabled = false;
        }



        public void SeqExSetBadRundownInfo(ref string sCause, ref string sComment)
        {
            Seq.sRejectCause = sCause;
            Seq.sRejectComment = sComment;
        }





        private void DisableAllSpindles()
        {

            DisableTool(); 

        }



        private void StartDelayTimer(short Interval)
        {

            DelayTimer.Interval = Interval;
            DelayTimer.Enabled = true;
        }




        private void StopDelayTimer()
        {
            DelayTimer.Enabled = false;
        }




        private void DelayTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
        {
            DelayTimer.Enabled = false;
            SeqEx_Main((short)EventCodes.EVCODE_DELAY_TIME_EXPIRED);

        }






        public void ParamDownLoadComplete(System.Object eventSender, System.EventArgs eventArgs)
        {

            tmrClecoParamDownLoadComplete.Enabled = false;
            Seq.bDownloadInProcess = false;
            SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);

        }


        private void ToolCheckTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
        {

            ToolCheckTimer.Enabled = false;
            SeqEx_Main((short)EventCodes.EVCODE_TOOL_MODEL_CHANGE);

        }


        private void VsMainSvr_FireDownloadComplete(int CommAddress, int DeviceAddress)
        {
            Seq.bDownloadInProcess = false;
            SeqEx_Main((short)EventCodes.EVCODE_TOOL_MODEL_CHANGE);

        }







        public string FmtTorque(ref double ItemVal)
        {
            string functionReturnValue = null;
            if (ItemVal < 0.9995)
            {

                functionReturnValue = String.Format("{0:.000}", ItemVal);
            }
            else if (ItemVal < 9.995)
            {

                functionReturnValue = String.Format("{0:0.00}", ItemVal);
            }
            else if (ItemVal < 99.95)
            {

                functionReturnValue = String.Format("{0:00.0}", ItemVal);
            }
            else if (ItemVal < 999.5)
            {

                functionReturnValue = String.Format("{0:000.}", ItemVal);
            }
            else if (ItemVal < 9999.5)
            {

                functionReturnValue = String.Format("{0:0000}", ItemVal);
            }
            else
            {

                functionReturnValue = Conversion.Str(ItemVal);
            }
            return functionReturnValue;
        }
        // End TorqueFmt




        private int IndexFromBookmark(object Bookmark, int Offset)
        {
            int functionReturnValue = 0;

            int Index = 0;


            if (Information.IsDBNull(Bookmark))
            {
                if (Offset < 0)
                {
                    functionReturnValue = Steps[Seq.Step_Renamed].nFastenersReqd - 1 + Offset;
                }
                else
                {
                    functionReturnValue = -1 + Offset;
                }
            }
            else
            {
                functionReturnValue = (int)Conversion.Val(Bookmark) + Offset;
            }
            return functionReturnValue;
        }




        public bool UseClecoTools()
        {
            bool functionReturnValue = false;


            bool bUse = false;



            if (Strings.InStr(Steps[Seq.Step_Renamed].ToolName, "Cleco") != 0)
            {
                bUse = true;
            }
            else
            {
                if (Strings.InStr(ToolParams.strToolName, "Cleco") != 0)
                {
                    bUse = true;
                }
                else
                {
                    bUse = false;
                }
            }

            functionReturnValue = bUse;
            return functionReturnValue;

        }

        public void UpdateControls_evNewRundown(float sngTorque, float sngAngle, string strTimeStamp)
        {
            if (CartConfig.pbolDisplayData2Grid == false)
            {
                string text = "Torque = " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(sngTorque, "0.00") + "   Angle = " + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(sngAngle, "0.00") + "   Time Stamp = " + strTimeStamp;
                lblRunClecoDataText = text;
                InvokeUpdateControls();
                lblRunClecoDownData.Text = text;
            }
        }


        public static string lblRunClecoDataText;
        public delegate void UpdateContolsDelegate();
        public void InvokeUpdateControls()
        {
            if (lblRunClecoDownData.InvokeRequired)
            {
                this.BeginInvoke(new UpdateContolsDelegate(UpdateControls));
            }
            else
            {
                UpdateControls();
            }
        }
        private void UpdateControls()
        {
            lblRunClecoDownData.Text = lblRunClecoDataText;
            lblRunClecoDownData.BringToFront();
        }
        private static void AddStringItem(string aresource, string msg, string apaired_resource = "")
        {
        }

        public delegate void UpdateClecoTestDelegate();
        public void InvokelblClecoControls()
        {
            if (lblClecoTestOutput.InvokeRequired)
            {
                this.BeginInvoke(new UpdateClecoTestDelegate(UpdateClecoTestControls));
            }
            else
            {
                UpdateClecoTestControls();
            }
        }
        private void UpdateClecoTestControls()
        {
            lblClecoTestOutput.Visible = false;
        }
        public delegate void StoreRunDownresultsDelegate(ref short sp);
        public void InvokeLoadFastTable()
        {
            this.Invoke(new LoadFastTableDelegate(LoadFastTable));
        }

        private void GetCycleStatusFromResultValues(int St, object peakTorque, object finalAngle, ref string strTorqueStatus, ref string bTorqueStatus)
        {
            strTorqueStatus = "Good";
            bTorqueStatus = "True";

            //Check Torque against limits with in program.  see comments in GetRundownResults to get falure codes from Cleco


            if (Convert.ToInt32(peakTorque) > Convert.ToInt32(Steps[St].HighTqLim))
            {
                strTorqueStatus = "Torque High";
                bTorqueStatus = "False";
            }


            if (Convert.ToInt32(peakTorque) < Convert.ToInt32(Steps[St].LowTqLim))
            {
                strTorqueStatus = "Torque Low";
                bTorqueStatus = "False";
            }


            //Check Torque against limits with in program.  see comments in GetRundownResults to get falure codes from Cleco


            if (Convert.ToInt32(finalAngle) > Convert.ToInt32(Steps[St].Ang_H))
            {
                if (Strings.InStr(strTorqueStatus, "Good") == 1)
                    strTorqueStatus = "";
                else
                    strTorqueStatus += ", "; 
                strTorqueStatus += "Angle High";
                bTorqueStatus = "False";
            }


            if (Convert.ToInt32(finalAngle) < Convert.ToInt32(Steps[St].Ang_L))
            {
                if (Convert.ToBoolean(Strings.InStr(strTorqueStatus, "Good")) == true)
                    strTorqueStatus = "";
                else
                    strTorqueStatus += ", ";
                strTorqueStatus += "Angle Low";
                bTorqueStatus = "False";
            }

        }

        public void LoadCartProgramWithClecoResults(float sngTorque, float sngAngle, string strDateTime, string pstrToolModel_Spindle)
        {
            string ControllerDate = null;
            string ControllerTime = null;
            string strTorqueStatus = null;
            string bTorqueStatus = null;

            bTorqueStatus = "False";

            InvokelblClecoControls();


            short Sp = 0;
            short i = 0;

            Sp = Steps[Seq.Step_Renamed].Sp;


            if (Sp == 0)
                Steps[Seq.Step_Renamed].Sp = Sp = 1;

            RunSeqData.SpData[Sp - 1].strDateTimeNew = strDateTime;

            RunSeqData.SpData[Sp - 1].PeakTorque.Value = sngTorque;

            RunSeqData.SpData[Sp - 1].FinalAngle.Value = sngAngle;

            RunSeqData.SpData[Sp - 1].ToolSerialNum.Value = pstrToolSerial;



            GetCycleStatusFromResultValues(Seq.Step_Renamed, RunSeqData.SpData[Sp - 1].PeakTorque.Value, RunSeqData.SpData[Sp - 1].FinalAngle.Value, ref strTorqueStatus, ref bTorqueStatus);



            RunSeqData.SpData[Sp - 1].TimeStamp.Value = ControllerDate + " " + ControllerTime;

            RunSeqData.SpData[Sp - 1].CycleGood.Value = bTorqueStatus;

            RunSeqData.SpData[Sp - 1].CycleStatus.Value = strTorqueStatus;

            RunSeqData.SpData[Sp - 1].ToolModel.Value = pstrToolModel_Spindle;

            i = Seq.iFastCurr;




            FastData[i].bIsRerun = FastData[i].bFastHasRundowns | FastData[i].bWaitingForRerun;


            FastData[i].bFastHasRundowns = true;
            FastData[i].bWaitingForRerun = false;



            FastData[i].ToolSerialNum = RunSeqData.SpData[Sp - 1].ToolSerialNum.Value;


            FastData[i].PeakTorque = RunSeqData.SpData[Sp - 1].PeakTorque.Value;


            FastData[i].FinalAngle = RunSeqData.SpData[Sp - 1].FinalAngle.Value;

            FastData[i].HighTqLim = Steps[Seq.Step_Renamed].HighTqLim;


            FastData[i].TargetTorque = Steps[Seq.Step_Renamed].TargetTorque;


            FastData[i].LowTqLim = Steps[Seq.Step_Renamed].LowTqLim;


            FastData[i].ThresholdTk = Steps[Seq.Step_Renamed].ThresholdTk;


            FastData[i].CtlRefTq = Steps[Seq.Step_Renamed].CtlRefTq;


            FastData[i].DownShiftTk = Steps[Seq.Step_Renamed].DownShiftTk;


            FastData[i].RunDownSpd = Steps[Seq.Step_Renamed].RunDownSpd;


            FastData[i].DownShiftSpd = Steps[Seq.Step_Renamed].DownShiftSpd;


            FastData[i].TorqueFilter = Steps[Seq.Step_Renamed].TorqueFilter;


            FastData[i].TargetAng = Steps[Seq.Step_Renamed].TargetAng;


            FastData[i].Ang_H = Steps[Seq.Step_Renamed].Ang_H;


            FastData[i].Ang_L = Steps[Seq.Step_Renamed].Ang_L;


            if (Convert.ToBoolean(RunSeqData.SpData[Sp - 1].CycleGood.Value) != false)
            {
                FastData[i].CycleGood = true;
            }
            else
            {
                FastData[i].CycleGood = false;
            }



            FastData[i].CycleStatus = RunSeqData.SpData[Sp - 1].CycleStatus.Value;

            SeqEx_Main((short)EventCodes.EVCODE_NEW_CYCLECOUNT);

            InvokeLoadFastTable();

        }



        private void _cmdToolBarBtn_9_Click(object sender, EventArgs e)
        {

        }

        private void fraSockPrpt_Enter(object sender, EventArgs e)
        {

        }

        private void _cmdToolBarBtn_0_Click(object sender, EventArgs e)
        {

        }

        private void _cmdToolBarBtn_2_Click(object sender, EventArgs e)
        {

        }

        private void CurrBuildLabel_Click(object sender, EventArgs e)
        {

        }
        public static int previousrow = -1;

        private void StepTableGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int row = e.RowIndex;
                int pvalue = previousrow;
                if (previousrow > -1)
                    this.StepTableGrid.Rows[previousrow].DefaultCellStyle.BackColor = Color.LemonChiffon;
                previousrow = row;
                this.StepTableGrid.Rows[row].Selected = false;

                this.StepTableGrid.Rows[row].DefaultCellStyle.BackColor = Color.Cyan;

            }
            catch (Exception)
            {

            }

            short NewStep = 0;

            if (!Seq.bUserCanChangeStepOrFast || StepTableGrid.CurrentRow == null)
                return;
            MyProject.Forms.fAdo.StepDataCtl.Recordset.MoveFirst();

            if (Convert.ToInt32(StepTableGrid.CurrentRow.Cells[0].Value) != 1)
            {
                MyProject.Forms.fAdo.StepDataCtl.Recordset.Move((Convert.ToInt32(StepTableGrid.CurrentRow.Cells[0].Value) - 1));
            }

            NewStep = Convert.ToInt16(MyProject.Forms.fAdo.StepDataCtl.Recordset.Fields["Step#"].Value);
            if (NewStep != Seq.Step_Renamed)
            {
                Seq.Step_Renamed = NewStep;
                bool oldOPToolEnabled = modApexAPI.pboolOPToolEnabled;
                modApexAPI.pboolOPToolEnabled = true;
                SeqEx_Main((short)EventCodes.EVCODE_NEW_STEP_SELECTED);
                modApexAPI.pboolOPToolEnabled = oldOPToolEnabled;

                if(Seq.State == (short)States.STATE_WAITING_FOR_PARAMETER_DOWNLOAD)
                {
                    Seq.bDownloadInProcess = false;
                    SeqEx_Main((short)EventCodes.EVCODE_DOWNLOAD_COMPLETE);
                }
            }
            else
            {
                LoadFastTable();
            }
        }


        void dataGridView1_CurrentCellDirtyStateChanged(object sender,EventArgs e)
        {

        }

        public static int selectedFastDataRow;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int column = e.ColumnIndex;

                int row = e.RowIndex;
                selectedFastDataRow = e.RowIndex;

                List<Object> graphValue = new List<object>();
                foreach (DataGridViewRow aRow in dataGridView1.Rows)
                {
                    graphValue.Add(aRow.Cells["Graph"].Value);
                }

                foreach (DataGridViewRow aRow in this.dataGridView1.Rows)
                {
                    aRow.DefaultCellStyle.BackColor = Color.LemonChiffon;
                }
                this.dataGridView1.DefaultCellStyle.BackColor = Color.LemonChiffon;
                this.dataGridView1.Rows[row].Selected = false;
                this.dataGridView1.Rows[row].DefaultCellStyle.BackColor = Color.Cyan;

                int iFast1st = Steps[Seq.Step_Renamed].iFast1st;
                Seq.sRerunFastNo = (short)(Convert.ToInt32(iFast1st) + e.RowIndex);

                SetCurrFastFromProgram((short)(row + 1));

                LoadFastTable();
                for (int l = 0; l < graphValue.Count; ++l)
                {
                    dataGridView1.Rows[l].Cells["Graph"].Value = graphValue[l];
                }
            }
            catch (Exception)
            {

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmRunSeq_Shown(object sender, EventArgs e)
        {
            this.BeginInvoke((Action)delegate ()
            {
                StepTableGrid_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            });


        }

        private void cboBuildNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboBuildNamesSelectedIndexChanged(); 
        }

        private void cboBuildNames_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = cboBuildNamesValidating();
        }

        private void cboBuildNames_Leave(object sender, EventArgs e)
        {
            if(cboBuildNamesValidating())
            {
                cboBuildNamesLeave();
            }
        }

        private void cboBuildNames_Validated(object sender, EventArgs e)
        {
            cboBuildNamesLeave();
        }

        private void cboBuildNames_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                if (cboBuildNamesValidating())
                {
                    cboBuildNamesLeave();
                }
                e.Handled = true; 
            }
        }

        private void cboSequences_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSequencesSelectedIndexChanged(); 
        }

        private void cboStations_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboStationsSelectedIndexChanged(); 
        }
    }







}
