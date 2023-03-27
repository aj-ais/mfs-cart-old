using DS7Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS7Cart
{
    public struct DataChangeMsgType
    {
        // Structure for queuing up "Data Changed" events from OPC
        // TRUE if a msg is queued up
        public bool bPending;
        // New value of data item
        public object ItemVal;
        // Spindle # associated with item
        public short Sp;
    }
    public class SeqExecInfoType
    {
        // Current state of sequence executive
        public short State;

        // Current step
        public short Step_Renamed;
        // Current fastener within step (1..n)
        public short Fast;
        // Index into FastData of current fastener
        public short iFastCurr;
        // Total # of steps
        public short StepsTot;
        // Operating mode of Sequence Executive
        public short OpMode;
        // 0 : Normal,   <>0 : Special (e.g. Tool Verif.)
        // TRUE if user is allowed to change step or fast#
        public bool bUserCanChangeStepOrFast;
        // TRUE if a Build & Sequence is open for running
        public bool bBuildAndSeqIsOpen;
        // Sequence options
        public CartConfig.SeqOptType SeqOpt;
        // TRUE if any graphs are to be collected
        public bool bCollectGraphs;
        // TRUE if graphs are to be collected only for rejects
        public bool bRejectGraphsOnly;
        // True if step pictures are currently displayed.
        public bool bDisplayPictures;
        // TRUE if Step Enable input is on
        public bool bStepEnableOn;
        // TRUE while parameter download to TCM is in process
        public bool bDownloadInProcess;
        // TRUE when a reject packet needs to be forced for PFCS
        public bool bForceRejectPacket;
        // TRUE if last requested graph is ready
        public bool bGraphReady;
        // Name of last graph file saved for a rundown
        public string LastGraphFile;
        // Cycle count associated with last graph file.
        public object LastGraphCycleCount;

        public int sRerunFastNo;
        // Rerun reason
        public string sRerunReason;
        // Rerun comment
        public string sRerunComment;
        // TRUE if rerun cancelled
        public bool bRerunCancelled;
        // Cause for reject on last rundown
        public string sRejectCause;
        // Reject comment on last rundown
        public string sRejectComment;
        // Timestamp of last rundown completion
        public int Dbg_LastRundownTimestamp;
        // (Used to calculate time until tool is re-enabled)
        // Name of user who stopped build while incomplete
        public string sStoppedIncompleteBy;
        // If null string, build was not stopped while incomplete

        public bool bToolNotCapable;
    }

    public struct StepInfoType
    {
        // Spindle # being used for step
        public short Sp;
        // Index into FastData (below) for first fastener in step
        public short iFast1st;
        // Step Type:  0=Standard Fastening Step, >0=Special
        public short StepType;
        // Unique StepId
        public int StepId;
        public int Step_;
        // Step Description
        public string Desc;
        // Fastener Part #
        public string FastenerPartNum;
        // CPSC (for Ford)
        public string CPSC;
        // UPC (for GM)
        public string UPC;
        // FNA (for GM)
        public string FNA;
        // Image File Path
        public string ImageFilePath;
        // Torque Units
        public string TorqueUnits;
        // # of Fasteners reqd for step
        public short nFastenersReqd;
        // TRUE if Step Enable input from digital I/O card is required
        public bool bStepEnableReqd;
        // TRUE if socket prompting required
        public bool bSockPrpt;
        public string SockPartNum;
        public string SockLoc;
        public int SockColorConst;
        // TRUE if angle is enabled
        public bool bAngleEnabled;
        // Step Type 1: Spec value
        public float StepType1_Spec;
        // Step Type 1: Tolerance
        public float StepType1_Tolerance;
        // Step Type 1: Device(Gage) #
        public short StepType1_DeviceNum;
        // Tool Specification mode
        public short ToolSpecMode;
        //   0 = Any Capable
        //   1 = Any Capable from library
        //   2 = Specific named tool
        // Name of tool from Tool Lib
        public string ToolName;
        // Model # of tool
        public string ToolNumber;
        // TRUE if some params come from Tool Lib rather than Seq Lib
        public bool bParamsFromToolLib;
        // Prev Cycle Count for TCM (used to recognize new cycle)
        //public object CycleCountPrev;
        // # of good rundowns completed
        public short nFastenersDone;

        public bool CCW; 

        public object PreFasThres;
        public bool PreFasThres_WasChanged;
        public object ThresholdTk;
        public bool ThresholdTk_WasChanged;
        public object DownShiftTk;
        public bool DownShiftTk_WasChanged;
        public object RunDownSpd;
        public bool RunDownSpd_WasChanged;
        public object DownShiftSpd;
        public bool DownShiftSpd_WasChanged;
        public object TorqueFilter;
        public bool TorqueFilter_WasChanged;
        // These items are always pulled from the Sequence Library, regardless of AppType
        //
        public object HighTqLim;
        public bool HighTqLim_WasChanged;
        public object TargetTorque;
        public bool TargetTorque_WasChanged;
        public object LowTqLim;
        public bool LowTqLim_WasChanged;
        public object CtlRefTq;
        public bool CtlRefTq_WasChanged;
        public object TargetAng;
        public bool TargetAng_WasChanged;
        public object Ang_H;
        public bool Ang_H_WasChanged;
        public object Ang_L;
        public bool Ang_L_WasChanged;

        // Has this item been selected to graph the trace?
        public bool[] graph_trace;
    }

    public struct FastDataType
    {
        public bool bFastHasRundowns;
        // TRUE if operator has requested a rerun & not yet done it
        public bool bWaitingForRerun;
        // TRUE if last rundown was a rerun
        public bool bIsRerun;
        // Comment entered for last rundown
        public string Comment;
        public object CycleCount;
        public object TimeStamp;
        public object ToolSerialNum;
        public bool CycleGood;
        public object CycleStatus;
        public object PeakTorque;
        public object FinalAngle;
        // TRUE if audit value needs to be written to Build database
        public bool bAuditNotWritten;
        public bool bAuditWasRead;
        // StepId under which this audit was done
        public int AuditStepId;
        public object AuditTime;
        public object AuditTorque;
        public object bAuditGood;
        public object HighTqLim;
        public object TargetTorque;
        public object LowTqLim;
        public object ThresholdTk;
        public object CtlRefTq;
        public object DownShiftTk;
        public object RunDownSpd;
        public object DownShiftSpd;
        public object TorqueFilter;
        public object TargetAng;
        public object Ang_H;
        public object Ang_L;
    }

    public struct ClipBoardType
    {
        public bool bLoaded;
        public bool bStepWasCut;
        public object Desc;
        public object NumFastReqd;
        public object Tool;
        public object FastPartNum;
        public object CPSC;
        public object UPC;
        public object FNA;
        public object ImageFilePath;
        public object Sheet;
        public object Option1;
        public object Option2;
        public object Part1;
        public object Part2;
        public object PicFile;
        public object HighTqLim;
        public object TargetTq;
        public object LowTqLim;
        public object ThresholdTq;
        public object ControlRefTq;
        public object TqUnits;
        public object DownshiftSpeed;
        public object DownshiftTq;
        public object RundownSpeed;
        public object JogEna;
        public object RevJogEna;
        public object JogSpeed;
        public object JogTime;
        public object CCW;
        public object AngleEna;
        public object HighAngLim;
        public object TargetAng;
        public object LowAngLim;
        public object SelfTapEna;
        public object PreFastThresh;
        public object SelfTapHigh;
        public object SelfTapLow;
        public object SelfTapEndAng;
        public object PrevTqEna;
        public object PrevTqHigh;
        public object PrevTqLow;
        public object PrevTqAng1;
        public object PrevTqAng2;
        public object StepEnableReqd;
        public object SockPrptEna;
        public object SockPartNum;
        public object SockLoc;
        public object SockColorIdx;
        public object StepType;
        public object Spec;
        public object Tolerance;
        public object DeviceNum;
    }
}
