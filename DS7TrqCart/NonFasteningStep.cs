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
	public class NonFasteningStep
	{

		public string MachId;
		public string Desc;
		public short nStep;
		public short nSteps;

		public void Clear()
		{
			MachId = "";
			Desc = "";
			nStep = 0;
			nSteps = 0;
		}

	}
}
