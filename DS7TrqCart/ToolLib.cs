using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
 
namespace DS7Cart
{
	static class ToolLib
	{
		public static string pstrMultiToolsString;
        public static bool pBoolMultiToolsEnabled = true; 

		public struct ToolInfoType
		{
			public string strToolName;
			public string strToolSerial;
            public int intToolType;

			public string strSpNumber;

			//public float sngRecMaxTorque;
			//public float sngRecMinTorque;
			public float sngMinTorque;
			public float sngMaxTorque;
			//public float sngMinSpeed;
			public float sngMaxSpeed;
            //public short intToolOrWrench;
            //public short intJogSpeed;
            //public short intJogTime;
            //public float sngThresholdToque;
            //public float sngDownShiftTorque;
            //public short intDownShiftSpeed;
            //public short intRundownSpeed;
            //public float sngGraphTorqueThreshold;
            //public short intGraphSampleInterval;
            //public short intTorqueFilter;
            //public string strAuditWrenchName;
            //public string strAuditWrenchModel;

            public int intCurrentStepNumber;

            public int intHostIndex; // communication channel index
            public string strIPAddress; // communication channel ip-address

			public int intToolDataError; 
		}


			// Total # of tools in Tool Lib
		public static short ToolsTot;

			// Tool Info array
		public static ToolInfoType[] ToolInfo;


// The following table is used to provide default max speed info based on target torque
//
// The 56-series right-angle tools were used as a "least common denominator" of
// speed capabilities for tools.  The table is based on the following lines from that file:
//
//        {48056A-07   ,         ,   0.0,   7.0,  3730.0,    0.0,   102.0,    13.56,    18.1,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x1658 }
//        {48056A-15   ,         ,   0.0,  15.1,  1612.0,    0.0,   236.0,    27.12,    36.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0xe157 }
//        {48056A-20   ,         ,   0.0,  23.2,  1045.0,    0.0,   364.0,     40.7,    55.6,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0xe542 }
//        {48056A-25   ,         ,   0.0,  27.4,   882.0,    0.0,   364.0,     40.7,    55.6,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0xe915 }
//        {48056A-35   ,         ,   0.0,  35.9,   660.0,    0.0,   576.0,    81.36,   111.2,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x23f9 }
//        {48056A-40   ,         ,   0.0,  42.4,   557.0,    0.0,   576.0,    81.36,   111.2,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0xda32 }
//        {48056A-50   ,         ,   0.0,  50.1,   462.0,    0.0,   822.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x4e01 }
//        {48056A-60   ,         ,   0.0,  59.3,   390.0,    0.0,   822.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0xebb1 }
//        {48056A-70   ,         ,   0.0,  69.3,   327.0,    0.0,  1163.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x8072 }
//        {48056A-80   ,         ,   0.0,  79.4,   278.0,    0.0,  1366.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x1978 }
//        {48056A-90   ,         ,   0.0,  93.9,   235.0,    0.0,  1366.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x822e }
//        {48056A-130  ,         ,   0.0, 129.1,   162.0,    0.0,  2339.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x24ae }
//        {48056A-150  ,         ,   0.0, 152.7,   137.0,    0.0,  2339.0,    81.36,   155.3,   982, 0,0,0,0,0,0,0,0,   0.0,   0.0,     1,  1.50 , 0x148f }
//


		public static void ToolLib_Init()
		{
            ToolsTot = RunSeqData.MAX_SP;
            ToolInfo = new ToolInfoType[ToolsTot + 1];
		}

	}
}
