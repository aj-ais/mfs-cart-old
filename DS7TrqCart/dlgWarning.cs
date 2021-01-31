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
	internal partial class dlgWarning : System.Windows.Forms.Form
	{


		private void cmdOK1_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Close();
		}

		public void LabelText(string strMsg)
		{
			lblWarnMsg.Text = strMsg;
		}        
	}
}
