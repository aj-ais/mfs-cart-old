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
	internal partial class dlgRerun : System.Windows.Forms.Form
	{


		string[] Reasons = new string[4];
		const short IDX_OTHER = 3;




		private void CancelRerunButton_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
            string val = "";
            Module1.fRunSeqForm.SeqExSetRerunInfo(ref val, ref val);
			Module1.fRunSeqForm.SeqExCancelRerun();
			this.Close();
		}


		private void dlgRerun_Activated(System.Object eventSender, System.EventArgs eventArgs)
		{

			// ***** 8/31/2001:  At some point, we realized that this whole
			//                   work-around wasn't necessary.  If the problem
			//                   with the opening screen seems to be solved after
			//                   further testing, we should delete all of this.
			//                   We'll leave it in for documentation for now.
			//
			// ***** 10/03/2000: For some reason, bringing up the Rerun dialog
			//       was causing the opening screen to be displayed over the
			//       Run Sequence screen.  We call "Show" here to make sure that
			//       the Run Sequence form stays just below this form.
			//       However, this is just a work-around.  We need to study it further.
			//
			// !!!!!! fRunSeqForm.Show

		}

		private void dlgRerun_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
			short i = 0;
			//int Retcode = 0;


			// 08/31/2001: Since this is displayed modally, "SetTopMostWindow" isn't needed.
			//
			// !!!!!!!! Retcode = SetTopMostWindow(Me.hWnd, True)   ' Make sure this stays on top
            System.Windows.Forms.Form form = this;
			Module1.RemoveCloseMenu(ref form);
			// Disable the close button ("x")

			Reasons[0] = "Bad rundown";
			Reasons[1] = "Change torque";
			Reasons[2] = "Replace part";
			Reasons[3] = "Other";

			for (i = 0; i <= 3; i++) {
				ReasonList.Items.Add(Reasons[i]);
			}

		}




		private void OKButton_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			short i = 0;

			i = (short)ReasonList.SelectedIndex;
			if (i == -1) {
				Interaction.MsgBox("Please select a reason from the list");
			} else if (i == IDX_OTHER & string.IsNullOrEmpty(Comment.Text)) {
				Interaction.MsgBox("A Comment is required if \"Other\" is selected");
			} else {
                string comment = Comment.Text;
				Module1.fRunSeqForm.SeqExSetRerunInfo(ref Reasons[i], ref comment);
				this.Close();
			}
		}




		private void Comment_KeyPress(System.Object eventSender, System.Windows.Forms.KeyPressEventArgs eventArgs)
		{
			short KeyAscii = (short)Strings.Asc(eventArgs.KeyChar);
			if (KeyAscii == (short)System.Windows.Forms.Keys.Return)
				OKButton_Click(OKButton, new System.EventArgs());
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0) {
				eventArgs.Handled = true;
			}
		}
	}
}
