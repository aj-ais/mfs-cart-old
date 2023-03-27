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
	static class RunSeqData
	{
        public const short MAX_SP = 102;


        public struct DataItemInfo
        {
            public object Value;
        }

        public struct SpDataType
		{
			//public DataItemInfo FirmwareVersion;
			//public DataItemInfo NoToolAttached;
			public DataItemInfo ToolModel;
			public DataItemInfo ToolSerialNum;
			//public DataItemInfo ToolIsIntelligentWrench;
			//public DataItemInfo ToolMaxTorque;
			//public DataItemInfo ToolMaxSpeed;
			//public DataItemInfo ToolCycles;
			//public DataItemInfo ToolCyclesAtLastRepair;
			//public DataItemInfo ToolPMInterval;
			//public DataItemInfo InvalidServo;
			//public DataItemInfo InCycle;
			//public DataItemInfo AuxiliaryPBState;
			public DataItemInfo CycleCount;
			public DataItemInfo TimeStamp;
			public DataItemInfo CycleGood;
			public DataItemInfo CycleStatus;
			public DataItemInfo PeakTorque;
			public DataItemInfo FinalAngle;
			//public DataItemInfo Barcode;
			//// --- Other data items for the spindle
			////
			// TRUE if CalWarning has already been overridden
			public bool bCalWarningOverridden;
            // original timestamp of last stored rundown
            public string strDateTimeStored;
            // original timestamp of new rundown
            public string strDateTimeNew;
        }

        static public void ToolCalWarningInit()
        {
            for (short i = 0; i <= MAX_SP; i++)
            {
                SpData[i].bCalWarningOverridden = false;
            }
        }

        // Data items for each spindle with OPC info
        public static SpDataType[] SpData = new SpDataType[MAX_SP + 1];
	}
}
