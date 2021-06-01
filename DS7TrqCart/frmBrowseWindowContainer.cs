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
	internal partial class frmBrowseWindowContainer : System.Windows.Forms.Form
	{

		public void DisplayBrowseWindow(ref string sCurrentDir, ref string sFileName, ref object sDialogTitle)
		{
			string sPath = null;

            try
            {
                
                CommonDialog1Open.Title = (string)sDialogTitle;
                
                CommonDialog1Open.RestoreDirectory = false;
                //CommonDialog1Open.ShowReadOnly = false;
                //CommonDialog1Open.Flags = MSComDlg.FileOpenConstants.cdlOFNExplorer;
                
                CommonDialog1Open.Filter = "(*.txt)|*.txt";
                CommonDialog1Open.FilterIndex = 1;
                
                //CommonDialog1Open.CancelError = true;
                CommonDialog1Open.InitialDirectory = sCurrentDir;
                CommonDialog1Open.FileName = sFileName;
                CommonDialog1Open.ShowDialog();

                // Retrieve the selected file; change current dir if necessary
                //
                if (!string.IsNullOrEmpty(CommonDialog1Open.FileName))
                {
                    sFileName = CommonDialog1Open.FileName;
                    short length = (short)Strings.Len(sFileName);
                    sPath = Util.TrimFileNameFromPath(ref sFileName, ref length);
                    if (!string.IsNullOrEmpty(sPath))
                        sCurrentDir = sPath;
                }

                this.Close();

                return;
            }
            catch (Exception)
            {
                sFileName = sCurrentDir + sFileName + ".txt";

			// Error # 32755 = user pressed cancel button.
            if (Information.Err().Number != 32755)
            {
                string errmsg="Error browsing for file.";
                Util.DisplayErrorMessage(ref errmsg);
            }
			this.Close();
            }
			
		}

		private void frmBrowseWindowContainer_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Left = (int)Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsX(System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width) * 0.6);
			this.Top = (int)Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height) * 0.6);
		}
	}
}
