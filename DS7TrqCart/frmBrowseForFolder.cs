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
	internal partial class frmBrowseForFolder : System.Windows.Forms.Form
	{

		private void cmdCancel_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Close();
		}

		private void cmdOK_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			CartConfig.strPathFromBrowseForFolder = txtFolderPath.Text;
			this.Close();
		}

		private void dirFolder_Change(System.Object eventSender, System.EventArgs eventArgs)
		{
			txtFolderPath.Text = dirFolder.Path;
		}


		private void drvDrive_SelectedIndexChanged(System.Object eventSender, System.EventArgs eventArgs)
		{

            try
            {
                //Set the drive displayed in the DirListBox
			//control to the user's selection.

			dirFolder.Path = drvDrive.Drive;
			txtFolderPath.Text = dirFolder.Path;
			return;
            }
            catch (Exception)
            {
                if (Information.Err().Number == 68) {
				Interaction.MsgBox("Device unavailable.");
			} else {
                    string errmsg="Invalid drive selected or drive unavailable.";
				DisplayErrorMessage(ref errmsg);
			}

            }
			
		}


		private void frmBrowseForFolder_Activated(System.Object eventSender, System.EventArgs eventArgs)
		{
			dirFolder.Focus();
		}

		private void frmBrowseForFolder_Load(System.Object eventSender, System.EventArgs eventArgs)
		{
			CartConfig.strPathFromBrowseForFolder = "";
			dirFolder.Path = "C:\\";
			txtFolderPath.Text = dirFolder.Path;
		}

		private void DisplayErrorMessage(ref string Msg)
		{

            Interaction.MsgBox(Msg + Constants.vbCrLf + "Error Number: " + Information.Err().Number + Constants.vbCrLf + "Error Source: " + Information.Err().Source + Constants.vbCrLf + "\"" + Information.Err().Description);

		}

        private void dirFolder_HelpRequest(object sender, EventArgs e)
        {

        }

        private void drvDrive_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void dirFolder_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //private void drvDrive_SelectedIndexChanged_1(object sender, EventArgs e)
        //{

        //}
	}
}
