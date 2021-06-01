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
	internal partial class dlgEnterNewBuildAndSeq : System.Windows.Forms.Form
	{


		bool bScanEna;
		bool bSeqScanEna;
		bool bSeqScanned;
		bool bBuildScanEna;
		bool bBuildScanned;

		const string MSG_EnterOrScanNewBuild = "Enter or scan in information for new Build.";
		const string MSG_EnterNewBuild = "Enter information for new Build.";
		const string MSG_Build_PartNumber = "Build  (Part Number):";
		const string MSG_Build = "Build:";


		private void dlgEnterNewBuildAndSeq_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
			bBuildScanEna = CartConfig.GenCfg.BarcodeCfg.PartID_Ena;
			bSeqScanEna = CartConfig.GenCfg.BarcodeCfg.Model_Ena;
			bScanEna = (bBuildScanEna | bSeqScanEna);
			bBuildScanned = false;
			bSeqScanned = false;

			if (bScanEna)
				lblMain.Text = MSG_EnterOrScanNewBuild;
			else
				lblMain.Text = MSG_EnterNewBuild;

			if (bBuildScanEna)
				lblBuild.Text = MSG_Build_PartNumber;
			else
				lblBuild.Text = MSG_Build;
			if (!bSeqScanEna) {
				frmSeq.Visible = false;

				lblStatus.Top = Convert.ToInt32(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(lblStatus.Top) - Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(frmSeq.Height)));

				this.Height = Convert.ToInt32(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(this.Height) - Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(frmSeq.Height)));
			}

			if (bBuildScanEna)
				txtBuild.Text = "";
			else
				txtBuild.Text = Module1.fRunSeqForm.CurrBuild;
			if (bSeqScanEna)
				txtSeq.Text = "";
			else
				txtSeq.Text = Module1.fRunSeqForm.CurrSeq;
			lblStatus.Text = "";
			System.Windows.Forms.Application.DoEvents();
			System.Windows.Forms.Application.DoEvents();

			InitGMTorqueStrategyArea();

		}



		private void dlgEnterNewBuildAndSeq_Activated(System.Object eventSender, System.EventArgs eventArgs)
		{

			if (!CartConfig.GenCfg.BarcodeCfg.PartID_Ena)
				txtBuild.Focus();
		}


		private void BarcodeTimer_Tick(System.Object eventSender, System.EventArgs eventArgs)
		{
		}


		private void cmdOK1_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			short SelStrategy = 0;
			bool bSuccess = false;
			bool bDbFailure = false;
			string SeqDesc = null;
			int SeqId = 0;
			string NewBuild = null;
			string sErr = null;

			lblStatus.Text = "";
			System.Windows.Forms.Application.DoEvents();
			System.Windows.Forms.Application.DoEvents();

			if (optStrategy[(short)CartConfig.StategyEnums.STRATEGY_NOMINAL].Checked) {
                SelStrategy = (short)CartConfig.StategyEnums.STRATEGY_NOMINAL;
            }
            else if (optStrategy[(short)CartConfig.StategyEnums.STRATEGY_LOW].Checked)
            {
                SelStrategy = (short)CartConfig.StategyEnums.STRATEGY_LOW;
			} else {
                SelStrategy = (short)CartConfig.StategyEnums.STRATEGY_HIGH;
			}


			NewBuild = txtBuild.Text;
			if (string.IsNullOrEmpty(NewBuild)) {
				bBuildScanned = false;
				lblStatus.Text = "**** No Build specified.";
				System.Windows.Forms.Application.DoEvents();
				return;
			}
			if (Strings.Len(NewBuild) > 50) {
				bBuildScanned = false;
				lblStatus.Text = "**** Invalid Build length.  Must be 1..50";
				System.Windows.Forms.Application.DoEvents();
				return;
			}
			if (!Util.CheckForValidBuildName(NewBuild)) {
				bBuildScanned = false;
				lblStatus.Text = "**** Invalid chars in Build number";
				System.Windows.Forms.Application.DoEvents();
				return;
			}

			if (bSeqScanEna) {
				SeqDesc = txtSeq1.Text;
				if (string.IsNullOrEmpty(SeqDesc)) {
					bSeqScanned = false;
					lblStatus.Text = "**** No Sequence specified.";
					System.Windows.Forms.Application.DoEvents();
					return;
				}
                string val = "";
				if (!DbUtil.FindSeqInLib(ref SeqDesc, ref val, ref val, ref val, ref val, ref SeqId, ref bDbFailure, ref sErr)) {
					bSeqScanned = false;
					if (bDbFailure) {
						lblStatus.Text = sErr;
					} else {
						lblStatus.Text = "**** Sequence \"" + SeqDesc + "\" not found";
					}
					System.Windows.Forms.Application.DoEvents();
					return;
				}

				Module1.fRunSeqForm.CurrSeq = SeqDesc;
				Module1.fRunSeqForm.CurrSeqId = SeqId;
			}

			if (!string.IsNullOrEmpty(Module1.fRunSeqForm.CurrSeq)) {
				lblStatus.Text = "Loading Build and Seq.  Please wait...";
				System.Windows.Forms.Application.DoEvents();

				Cursor = System.Windows.Forms.Cursors.WaitCursor;

				Module1.fRunSeqForm.CurrBuild = NewBuild;
				Module1.fRunSeqForm.CurrStrategy = SelStrategy;

				bSuccess = Module1.fRunSeqForm.OpenCurrBuildAndSeq(CartConfig.SHOW_MSGS, CartConfig.CREATE_FILE);

				Cursor = System.Windows.Forms.Cursors.Default;

				if (bSuccess) {
					this.Close();
				} else {
					bBuildScanned = false;
					bSeqScanned = false;
					lblStatus.Text = "**** Failed to load new Build.";
					System.Windows.Forms.Application.DoEvents();
				}
			} else {
				lblStatus.Text = "**** No Sequence specified.";
				System.Windows.Forms.Application.DoEvents();
				this.Close();
			}

		}


		private void cmdCancel11_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Close();
		}


		private void InitGMTorqueStrategyArea()
		{
			short i = 0;
			if (CartConfig.GenCfg.AppType == CartConfig.APPTYPE_GM) {
				Label3.Enabled = true;
				Label3.Visible = true;
				for (i = 0; i <= 2; i++) {
					optStrategy[i].Visible = true;
				}
				UpdateGMTorqueStrategyArea();
			} else {
				Label3.Enabled = false;
				Label3.Visible = false;
				for (i = 0; i <= 2; i++) {
					optStrategy[i].Enabled = false;
					optStrategy[i].Visible = false;
				}
			}
		}


		private void EnableDisableGMTorqueStrategy(bool bEnabled)
		{
			short i = 0;
			for (i = 0; i <= 2; i++) {
				optStrategy[i].Enabled = bEnabled;
			}

		}


		private void UpdateGMTorqueStrategyArea()
		{
			if (txtBuild.Text == Module1.fRunSeqForm.CurrBuild) {
				EnableDisableGMTorqueStrategy(false);
				SetGMTorqueStrategy((Module1.fRunSeqForm.CurrStrategy));
			} 
            else 
            if (Util.FileIsAccessible(CartConfig.GenCfg.BuildDataPath + txtBuild.Text + ".DS7BuildData.accdb")) {
				EnableDisableGMTorqueStrategy(false);
                SetGMTorqueStrategy((short)CartConfig.StategyEnums.STRATEGY_NOMINAL);

			} else {
				EnableDisableGMTorqueStrategy(true);
				SetGMTorqueStrategy((short)CartConfig.StategyEnums.STRATEGY_NOMINAL);
			}

		}


		private void SetGMTorqueStrategy(short Strategy)
		{
			short i = 0;
			for (i = 0; i <= 2; i++) {
				optStrategy[i].Checked = false;
			}
			optStrategy[Strategy].Checked = true;
		}

		private void txtBuild1_KeyPress(System.Object eventSender, System.Windows.Forms.KeyPressEventArgs eventArgs)
		{
			short KeyAscii = (short)Strings.Asc(eventArgs.KeyChar);

			if (KeyAscii == (short)System.Windows.Forms.Keys.Return) {
				System.Windows.Forms.SendKeys.Send("{tab}");
				KeyAscii = 0;
				goto EventExitSub;
			}
			bBuildScanned = false;

			EventExitSub:
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0) {
				eventArgs.Handled = true;
			}
		}

		private void txtSeq1_KeyPress(System.Object eventSender, System.Windows.Forms.KeyPressEventArgs eventArgs)
		{
			short KeyAscii = (short)Strings.Asc(eventArgs.KeyChar);

            if (KeyAscii == (short)System.Windows.Forms.Keys.Return)
            {
				System.Windows.Forms.SendKeys.Send("{tab}");
				KeyAscii = 0;
				goto EventExitSub;
			}

			bSeqScanned = false;
			EventExitSub:

			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0) {
				eventArgs.Handled = true;
			}
		}

		private void txtBuild1_Leave(System.Object eventSender, System.EventArgs eventArgs)
		{
			if (CartConfig.GenCfg.AppType == CartConfig.APPTYPE_GM)
				UpdateGMTorqueStrategyArea();

		}
	}
}
