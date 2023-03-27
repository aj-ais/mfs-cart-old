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
	internal class GraphDataType
	{

		public short NbrSamples;
		public float SampleInterval;
		public float SampleStartOffset;
		public string SampleUnits;
		public string SampleLabel;
		public short NbrChannels;
		string[] ChannelUnits;
		string[] ChannelLabel;
		float[] ChannelData;
		public bool bGraphExists;

		public bool Initialize(ref short ItemTypeIdx, ref dynamic Data)
		{
			bool functionReturnValue = false;
			short Idx = 0;
			short i = 0;
			short j = 0;
			short NbrItems = 0;

			NbrItems = Information.UBound(Data) - Information.LBound(Data) + 1;

            short val = 2;
			Idx = Module1.GetItemIdx(ref ItemTypeIdx, ref val, ref Data);
			if ((Idx > 0) & (NbrItems > Idx + 7)) {
				
				NbrSamples = Data[Idx + 2];
				
				SampleInterval = Data[Idx + 3];
				
				SampleStartOffset = Data[Idx + 4];
				
				SampleUnits = Data[Idx + 5];
				
				SampleLabel = Data[Idx + 6];
				
				NbrChannels = Data[Idx + 7];
				if (NbrItems > (Idx + 10 + (NbrChannels * 3))) {
					ChannelUnits = new string[NbrChannels];
					ChannelLabel = new string[NbrChannels];
					//ChannelData = new float[NbrChannels, NbrSamples];
					for (i = 0; i <= NbrChannels - 1; i++) {
						
						ChannelUnits[i] = Data(Idx + 8 + (i * 3));
						
						ChannelLabel[i] = Data(Idx + 9 + (i * 3));
						for (j = 0; j <= NbrSamples - 1; j++) {
							
							//ChannelData[i, j] = Data(Idx + 10 + (i * 3))(j);
						}
					}
					functionReturnValue = true;
				} else {
					functionReturnValue = false;
				}
			} else {
				functionReturnValue = false;
			}
			return functionReturnValue;
		}

		public float GetData(ref short ArrayIdx, ref short Idx)
		{
			//return ChannelData[ArrayIdx, Idx];
            return 0;
		}

		public string GetChannelUnits(ref short ArrayIdx)
		{
			return ChannelUnits[ArrayIdx];
		}

		public string GetChannelLabel(ref short ArrayIdx)
		{
			return ChannelLabel[ArrayIdx];
		}

		public float GetSampleData(ref short Idx)
		{
			return SampleStartOffset + SampleInterval * Idx;
		}
	}
}
