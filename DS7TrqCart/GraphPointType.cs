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
	internal class GraphPointType
	{

		public string FirstFailureLabel;
		public object FirstFailureIndex;
		public string PrefasteningThresholdLabel;
		public object PrefasteningThresholdIndex;
		public string TargetAchievedLabel;
		public object TargetAchievedIndex;
		public string CrossoverTorqueLabel;
		public object CrossoverTorqueIndex;
		public string SequenceAdvanceLabel;
		public object SequenceAdvanceIndex;
		public string ControlShutoffLabel;
		public object ControlShutoffIndex;
		public string PTM_Angle1Label;
		public object PTM_Angle1Index;
		public string PTM_Angle2Label;
		public object PTM_Angle2Index;

		public bool Initialize(ref short ItemTypeIdx, ref dynamic Data)
		{
			bool functionReturnValue = false;
			short Idx = 0;
			//short i = 0;
			short NbrItems = 0;

			NbrItems = Information.UBound(Data) - Information.LBound(Data) + 1;

            short val = 3;
			Idx = Module1.GetItemIdx(ref ItemTypeIdx, ref val, ref Data);
			if ((Idx > 0) & (NbrItems > Idx + 19)) {
				
				FirstFailureLabel = Data(Idx + 4);
				
				
				FirstFailureIndex = Data(Idx + 5);
				
				PrefasteningThresholdLabel = Data(Idx + 6);
				
				
				PrefasteningThresholdIndex = Data(Idx + 7);
				
				TargetAchievedLabel = Data(Idx + 8);
				
				
				TargetAchievedIndex = Data(Idx + 9);
				
				CrossoverTorqueLabel = Data(Idx + 10);
				
				
				CrossoverTorqueIndex = Data(Idx + 11);
				
				SequenceAdvanceLabel = Data(Idx + 12);
				
				
				SequenceAdvanceIndex = Data(Idx + 13);
				
				ControlShutoffLabel = Data(Idx + 14);
				
				
				ControlShutoffIndex = Data(Idx + 15);
				
				PTM_Angle1Label = Data(Idx + 16);
				
				
				PTM_Angle1Index = Data(Idx + 17);
				
				PTM_Angle2Label = Data(Idx + 18);
				
				
				PTM_Angle2Index = Data(Idx + 19);

				functionReturnValue = true;
			} else {
				functionReturnValue = false;
			}
			return functionReturnValue;
		}
	}
}
