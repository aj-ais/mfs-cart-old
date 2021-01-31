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
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	partial class frmBrowseForFolder
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public frmBrowseForFolder() : base()
		{
			Load += frmBrowseForFolder_Load;
			Activated += frmBrowseForFolder_Activated;
			//This call is required by the Windows Form Designer.
			InitializeComponent();
		}
//Form overrides dispose to clean up the component list.
		[System.Diagnostics.DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing) {
				if ((components != null)) {
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}
//Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;
		public System.Windows.Forms.ToolTip ToolTip1;
		private System.Windows.Forms.Button cmdCancel;
        //public System.Windows.Forms.Button cmdCancel1 {
        //    get { return withEventsField_cmdCancel1; }
        //    set {
        //        if (withEventsField_cmdCancel1 != null) {
        //            withEventsField_cmdCancel1.Click -= cmdCancel1_Click;
        //        }
        //        withEventsField_cmdCancel1 = value;
        //        if (withEventsField_cmdCancel1 != null) {
        //            withEventsField_cmdCancel1.Click += cmdCancel1_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdOK;
        //public System.Windows.Forms.Button cmdOK1 {
        //    get { return withEventsField_cmdOK1; }
        //    set {
        //        if (withEventsField_cmdOK1 != null) {
        //            withEventsField_cmdOK1.Click -= cmdOK1_Click;
        //        }
        //        withEventsField_cmdOK1 = value;
        //        if (withEventsField_cmdOK1 != null) {
        //            withEventsField_cmdOK1.Click += cmdOK1_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.TextBox txtFolderPath;
		private Microsoft.VisualBasic.Compatibility.VB6.DirListBox dirFolder;
        //public Microsoft.VisualBasic.Compatibility.VB6.DirListBox dirFolder {
        //    get { return withEventsField_dirFolder; }
        //    set {
        //        if (withEventsField_dirFolder != null) {
        //            withEventsField_dirFolder.Change -= dirFolder_Change;
        //        }
        //        withEventsField_dirFolder = value;
        //        if (withEventsField_dirFolder != null) {
        //            withEventsField_dirFolder.Change += dirFolder_Change;
        //        }
        //    }
        //}
		private Microsoft.VisualBasic.Compatibility.VB6.DriveListBox drvDrive;
        //public Microsoft.VisualBasic.Compatibility.VB6.DriveListBox drvDrive {
        //    get { return withEventsField_drvDrive; }
        //    set {
        //        if (withEventsField_drvDrive != null) {
        //            withEventsField_drvDrive.SelectedIndexChanged -= drvDrive_SelectedIndexChanged;
        //        }
        //        withEventsField_drvDrive = value;
        //        if (withEventsField_drvDrive != null) {
        //            withEventsField_drvDrive.SelectedIndexChanged += drvDrive_SelectedIndexChanged;
        //        }
        //    }
        //}
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.cmdOK = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.drvDrive = new Microsoft.VisualBasic.Compatibility.VB6.DriveListBox();
            this.dirFolder = new Microsoft.VisualBasic.Compatibility.VB6.DirListBox();
            this.SuspendLayout();
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.AcceptsReturn = true;
            this.txtFolderPath.BackColor = System.Drawing.SystemColors.Window;
            this.txtFolderPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFolderPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFolderPath.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtFolderPath.Location = new System.Drawing.Point(3, 203);
            this.txtFolderPath.MaxLength = 0;
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtFolderPath.Size = new System.Drawing.Size(303, 20);
            this.txtFolderPath.TabIndex = 2;
            // 
            // cmdOK
            // 
            this.cmdOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdOK.Location = new System.Drawing.Point(104, 229);
            this.cmdOK.Name = "cmdOK";
            this.cmdOK.Size = new System.Drawing.Size(75, 23);
            this.cmdOK.TabIndex = 3;
            this.cmdOK.Text = "OK";
            this.cmdOK.UseVisualStyleBackColor = true;
            this.cmdOK.Click += new System.EventHandler(this.cmdOK_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancel.Location = new System.Drawing.Point(185, 229);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(115, 23);
            this.cmdCancel.TabIndex = 4;
            this.cmdCancel.Text = "Cancel";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // drvDrive
            // 
            this.drvDrive.FormattingEnabled = true;
            this.drvDrive.Location = new System.Drawing.Point(12, 12);
            this.drvDrive.Name = "drvDrive";
            this.drvDrive.Size = new System.Drawing.Size(263, 21);
            this.drvDrive.TabIndex = 6;
            this.drvDrive.SelectedIndexChanged += new System.EventHandler(this.drvDrive_SelectedIndexChanged);
            // 
            // dirFolder
            // 
            this.dirFolder.FormattingEnabled = true;
            this.dirFolder.IntegralHeight = false;
            this.dirFolder.Location = new System.Drawing.Point(12, 58);
            this.dirFolder.Name = "dirFolder";
            this.dirFolder.Size = new System.Drawing.Size(263, 96);
            this.dirFolder.TabIndex = 5;
            this.dirFolder.Change += new System.EventHandler(this.dirFolder_Change);
            // 
            // frmBrowseForFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(312, 264);
            this.ControlBox = false;
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.cmdOK);
            this.Controls.Add(this.txtFolderPath);
            this.Controls.Add(this.dirFolder);
            this.Controls.Add(this.drvDrive);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(3, 22);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBrowseForFolder";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "Browse For Folder";
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

        //private FolderBrowserDialog dirFolder;

        //private OpenFileDialog drvDrive;

        //private Button cmdOK11;
        //private Button cmdCancel11;
	}
}
