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
	internal class GraphPointWithValueType
	{

		public string FasteningThresholdLabel;
		public object FasteningThresholdIndex;
		public object FasteningThresholdValue;
		public string DownshiftTorqueLabel;
		public object DownshiftTorqueIndex;
		public object DownshiftTorqueValue;
		public string PeakTorqueLabel;
		public object PeakTorqueIndex;
		public object PeakTorqueValue;
		public string ControlReferenceLabel;
		public object ControlReferenceIndex;
		public object ControlReferenceValue;
		public string YieldPointReferenceLabel;
		public object YieldPointReferenceIndex;
		public object YieldPointReferenceValue;
		public string TorqueAtYieldLabel;
		public object TorqueAtYieldIndex;
		public object TorqueAtYieldValue;
		public string PTM_TorqueLabel;
		public object PTM_TorqueIndex;
		public object PTM_TorqueValue;
		public string STM_TorqueLabel;
		public object STM_TorqueIndex;
		public object STM_TorqueValue;


		public bool Initialize(ref short ItemTypeIdx, ref dynamic Data)
		{
			bool functionReturnValue = false;
			short Idx = 0;
			//short i = 0;
			short NbrItems = 0;

			NbrItems = Information.UBound(Data) - Information.LBound(Data) + 1;

            short val = 6;
			Idx = Module1.GetItemIdx(ref ItemTypeIdx, ref val, ref Data);
			if ((Idx > 0) & (NbrItems > Idx + 27)) {
				
				FasteningThresholdLabel = Data(Idx + 4);
				
				
				FasteningThresholdIndex = Data(Idx + 5);
				
				
				FasteningThresholdValue = Data(Idx + 6);
				
				DownshiftTorqueLabel = Data(Idx + 7);
				
				
				DownshiftTorqueIndex = Data(Idx + 8);
				
				
				DownshiftTorqueValue = Data(Idx + 9);
				
				PeakTorqueLabel = Data(Idx + 10);
				
				
				PeakTorqueIndex = Data(Idx + 11);
				
				
				PeakTorqueValue = Data(Idx + 12);
				
				ControlReferenceLabel = Data(Idx + 13);
				
				
				ControlReferenceIndex = Data(Idx + 14);
				
				
				ControlReferenceValue = Data(Idx + 15);
				
				YieldPointReferenceLabel = Data(Idx + 16);
				
				
				YieldPointReferenceIndex = Data(Idx + 17);
				
				
				YieldPointReferenceValue = Data(Idx + 18);
				
				TorqueAtYieldLabel = Data(Idx + 19);
				
				
				TorqueAtYieldIndex = Data(Idx + 20);
				
				
				TorqueAtYieldValue = Data(Idx + 21);
				
				PTM_TorqueLabel = Data(Idx + 22);
				
				
				PTM_TorqueIndex = Data(Idx + 23);
				
				
				PTM_TorqueValue = Data(Idx + 24);
				
				STM_TorqueLabel = Data(Idx + 25);
				
				
				STM_TorqueIndex = Data(Idx + 26);
				
				
				STM_TorqueValue = Data(Idx + 27);

				functionReturnValue = true;
			} else {
				functionReturnValue = false;
			}
			return functionReturnValue;
		}
	}
}
