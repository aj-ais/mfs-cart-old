using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS7Cart
{
    public enum VsMainErrors
    {
        // VsMain error return codes
        VS_SUCCESS = 0,
        VS_INVALID_COMMADDRESS,
        VS_INVALID_DEVICEADDRESS,
        VS_NO_DEVICE_AVAILABLE,
        VS_FUNCTION_NOT_IMPLEMENTED,
        VS_INVALID_NUMBER_OF_CYCLES,
        VS_INVALID_PARAMETERS
    }


    public enum VsCartParmIds
    {
        // IDs for params passed to TCMs through "VsMainSvr.SetupTCM"
        CARTID_SPINDLE_NAME = 0,
        CARTID_PSET_NAME,
        CARTID_CYCLE_MODE,
        CARTID_TORQUE_UNITS,
        CARTID_TARGET_TORQUE,
        CARTID_THRESHOLD_TORQUE,
        CARTID_CTL_REF_TORQUE,
        CARTID_TORQUE_HIGH_LIM,
        CARTID_TORQUE_LOW_LIM,
        CARTID_DOWNSHIFT_TORQUE,
        CARTID_DOWNSHIFT_SPEED,
        CARTID_RUNDOWN_SPEED,
        CARTID_JOG_SPEED,
        CARTID_JOG_TIME,
        CARTID_DAS_ENABLE,
        CARTID_DAS_STOP_WHEN_FULL,
        CARTID_DAS_THRESHOLD,
        CARTID_DAS_RATE,
        CARTID_TORQUE_FILTER,
        CARTID_ANGLE_ENABLE,
        CARTID_TARGET_ANGLE,
        CARTID_ANGLE_HIGH_LIMIT,
        CARTID_ANGLE_LOW_LIMIT,
        CARTID_PREFASTENING_THRESHOLD,
        CARTID_SELFTAP_MODE_ENABLE,
        CARTID_SELFTAP_HIGH_LIMIT,
        CARTID_SELFTAP_LOW_LIMIT,
        CARTID_SELFTAP_END_ANGLE,
        CARTID_PREVAILING_TORQUE_MODE_ENABLE,
        CARTID_PREVAILING_TORQUE_HIGH_LIMIT,
        CARTID_PREVAILING_TORQUE_LOW_LIMIT,
        CARTID_PREVAILING_TORQUE_ANGLE_1,
        CARTID_PREVAILING_TORQUE_ANGLE_2,
        CARTID_COUNTER_CLOCKWISE_ENABLE,
        CARTID_COMMENT,
        CARTID_INCOMPLETE_IS_REJECT,
        CARTID_DISABLE_CONTROL,
        // The following params were added in Ver1 of the interface
        //
        CARTID_PREVAILING_TORQUE_ADJUST,
        CARTID_JOG_IN_FORWARD,
        CARTID_JOG_IN_REVERSE,
        CARTID_IOMAP_SEL,
        CARTID_TORQUE_ADJUSTMENT,
        CARTID_ANGLE_ADJUSTMENT,
        CARTID_DISABLE_PUSH_TO_START,
        CARTID_HEADLIGHT_OPTION,
        NBR_CART_PARMS
    }

    public enum eInterfaceEnums
    {
        VSCART_INTERFACE_VER2 = 2,
        CARTID_IOMAP_DEFAULT = 0,
        CARTID_IOMAP_OPT1 = 1,
        CARTID_IOMAP_AUXTRIG = 2,
        // Use aux button for trigger
        CARTID_HEADLIGHT_OPTION_DEFAULT = 0,
        CARTID_HEADLIGHT_OPTION_FWD_ON__REV_OFF = 1
    }
    public enum States
    {
        STATE_INITIAL,
        STATE_STOPPED,
        STATE_WAITING_FOR_STEP_ENABLE,
        STATE_PAUSED_ON_INVALID_TOOL_SPEC,
        STATE_WAITING_FOR_TOOL,
        STATE_WAITING_FOR_USER_TO_START_STEP,
        STATE_PAUSED_ON_COMPLETE_FASTENER,
        STATE_PAUSED_ON_INVALID_PARAMETERS,
        STATE_WAITING_FOR_PARAMETER_DOWNLOAD,
        STATE_WAITING_FOR_RUNDOWN,
        STATE_WAITING_FOR_GRAPH,
        STATE_DELAYING_BETWEEN_RUNDOWNS,
        STATE_WAITING_FOR_290_AUDIT,
        STATE_WAITING_FOR_TCM_AUDIT_WRENCH,
        STATE_WAITING_FOR_TCM_AUDIT_DOWNLOAD,
        STATE_WAITING_FOR_TCM_AUDIT,
        STATE_WAITING_FOR_NEW_PROD_MODE_BUILD,
        STATE_STEPTYPE1_WAITING_FOR_READING,
        STATE_STEPTYPE1_PAUSED_ON_COMPLETE_STEP,
        STATE_CLOSED,
        TOTAL_STATES
    }
    public enum EventCodes
    {
        // Events which can kick Sequence Executive
        EVCODE_START_PRESSED,
        // User has pressed "Start" button
        EVCODE_START_FROM_PROGRAM,
        // "Start" is being initiated by program,
        EVCODE_TOOL_MODEL_CHANGE,
        // Change in tool model attached to a TCM has occurred
        EVCODE_NEW_CYCLECOUNT,
        // A TCM has completed a fastening cycle
        EVCODE_DELAY_TIME_EXPIRED,
        // Delay time has expired.
        EVCODE_STOP_PRESSED,
        // User has pressed "Stop" button
        EVCODE_DOWNLOAD_COMPLETE,
        // Download of params to TCM has completed
        EVCODE_GRAPH_IS_READY,
        // Requested graph for last rundown has been saved
        EVCODE_INCYCLE_CHANGE,
        // "In Cycle" logical output on a TCM has changed
        EVCODE_RUN_STEP_PRESSED,
        // User has pressed "Run Step" button
        EVCODE_RERUN_PRESSED,
        // Rerun button pressed
        EVCODE_NEW_STEP_SELECTED,
        // User selected new step
        EVCODE_NEW_FASTENER_SELECTED_FROM_GRID,
        // User selected a new fastener from the grid
        EVCODE_AUDIT_RECEIVED_FROM_290,
        // Audit torque has come in from 290
        EVCODE_AUDIT_BUTTON_PRESSED,
        // User has pressed the "Audit" button
        EVCODE_STEP_ENABLE_CHANGE,
        // Step Enable input has changed
        EVCODE_DATA_COLLECTED,
        // StepType 1: Data collected from Com port
        TOTAL_EVCODES
    }
    public enum FastActionCodes
    {
        FAST_ACTION_DONE,
        FAST_ACTION_DO_RUNDOWN,
        FAST_ACTION_DO_RERUN,
        FAST_ACTION_PAUSE_ON_REJECT,
        FAST_ACTION_DO_AUDIT
    }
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
    public enum ImageEnums
    {
        IMAGE_START = 0,
        IMAGE_STOP = 1
    }

    public enum ToolSpecEnums
    {
        TOOLSPECMODE_ANY_CAPABLE = 0,
        TOOLSPECMODE_ANY_CAPABLE_FROM_LIB = 1,
        TOOLSPECMODE_SPECIFIC = 2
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

    public enum OptEnums
    {
        CTLID_optDevNumAny = 0,
        CTLID_optDevNumSpecific = 1
    }

    public enum TabEnums
    {
        TAB_GENERAL = 1,
        TAB_EXTRA = 2,
        TAB_SPECIAL_STEP_TYPE = 3
    }
}
