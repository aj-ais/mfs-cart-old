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
	internal class GraphInfoType
	{

//NOTE:
// these are explicit labels -- a generic list should be made and search for specific labels
		public string TimeLabel;

		public object TimeValue_Renamed;
		public string CycleCntLabel;
		public string CycleCnt;
		public string PSetNbrLabel;
		public object PSetNbr;
		public string PSLogicalNameLabel;
		public object PSLogicalName;
		public string GPSLogicalNameLabel;
		public object GPSLogicalName;

		public bool Initialize(ref short ItemTypeIdx, ref dynamic Data)
		{
			bool functionReturnValue = false;
			short Idx = 0;
			//short i = 0;

			short NbrItems = 0;

			NbrItems = Information.UBound(Data) - Information.LBound(Data) + 1;

            short val = 5;
			Idx = Module1.GetItemIdx(ref ItemTypeIdx, ref val, ref Data);
			if ((Idx > 0) & (NbrItems > Idx + 12)) {
				
				TimeLabel = Data(Idx + 3);
				
				
				TimeValue_Renamed = Data(Idx + 4);
				
				CycleCntLabel = Data(Idx + 5);
				
				CycleCnt = Data(Idx + 6);
				
				PSetNbrLabel = Data(Idx + 7);
				
				
				PSetNbr = Data(Idx + 8);
				
				PSLogicalNameLabel = Data(Idx + 9);
				
				
				PSLogicalName = Data(Idx + 10);
				
				GPSLogicalNameLabel = Data(Idx + 11);
				
				
				GPSLogicalName = Data(Idx + 12);

				functionReturnValue = true;
			} else {
				functionReturnValue = false;
			}
			return functionReturnValue;
		}

		public object GetLogicalName()
		{
			
			
			
			return GPSLogicalName + " - " + PSLogicalName;
		}
	}
}
