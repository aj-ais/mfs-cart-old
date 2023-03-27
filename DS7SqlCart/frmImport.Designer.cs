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
	partial class frmImport
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public frmImport() : base()
		{
			FormClosed += frmImport_FormClosed;
			Load += frmImport_Load;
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
		public System.Windows.Forms.TextBox txtCategory4;
		public System.Windows.Forms.TextBox txtActivityIndicator;
		public System.Windows.Forms.TextBox txtCategory3;
		public System.Windows.Forms.TextBox txtCategory2;
		public System.Windows.Forms.TextBox txtCategory1;
		public System.Windows.Forms.ProgressBar ProgressBar;
		public System.Windows.Forms.Label lblCategory4;
		public System.Windows.Forms.Label lblCategory3;
		public System.Windows.Forms.Label lblCategory2;
		public System.Windows.Forms.Label lblCategory1;
		public System.Windows.Forms.GroupBox fraStatus;
		public System.Windows.Forms.TextBox txtCurrentFile;
		private System.Windows.Forms.Button cmdBrowse;
        //public System.Windows.Forms.Button cmdBrowse {
        //    get { return withEventsField_cmdBrowse; }
        //    set {
        //        if (withEventsField_cmdBrowse != null) {
        //            withEventsField_cmdBrowse.Click -= cmdBrowse_Click;
        //        }
        //        withEventsField_cmdBrowse = value;
        //        if (withEventsField_cmdBrowse != null) {
        //            withEventsField_cmdBrowse.Click += cmdBrowse_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.GroupBox frmFromFile;
		private System.Windows.Forms.Button cmdDone;
        //public System.Windows.Forms.Button cmdDone {
        //    get { return withEventsField_cmdDone; }
        //    set {
        //        if (withEventsField_cmdDone != null) {
        //            withEventsField_cmdDone.Click -= cmdDone_Click;
        //        }
        //        withEventsField_cmdDone = value;
        //        if (withEventsField_cmdDone != null) {
        //            withEventsField_cmdDone.Click += cmdDone_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdImport;
        //public System.Windows.Forms.Button cmdImport {
        //    get { return withEventsField_cmdImport; }
        //    set {
        //        if (withEventsField_cmdImport != null) {
        //            withEventsField_cmdImport.Click -= cmdImport_Click;
        //        }
        //        withEventsField_cmdImport = value;
        //        if (withEventsField_cmdImport != null) {
        //            withEventsField_cmdImport.Click += cmdImport_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.OpenFileDialog cdlFromFileOpen;
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.fraStatus = new System.Windows.Forms.GroupBox();
            this.txtCategory4 = new System.Windows.Forms.TextBox();
            this.txtActivityIndicator = new System.Windows.Forms.TextBox();
            this.txtCategory3 = new System.Windows.Forms.TextBox();
            this.txtCategory2 = new System.Windows.Forms.TextBox();
            this.txtCategory1 = new System.Windows.Forms.TextBox();
            this.ProgressBar = new System.Windows.Forms.ProgressBar();
            this.lblCategory4 = new System.Windows.Forms.Label();
            this.lblCategory3 = new System.Windows.Forms.Label();
            this.lblCategory2 = new System.Windows.Forms.Label();
            this.lblCategory1 = new System.Windows.Forms.Label();
            this.frmFromFile = new System.Windows.Forms.GroupBox();
            this.txtCurrentFile = new System.Windows.Forms.TextBox();
            this.cmdBrowse = new System.Windows.Forms.Button();
            this.cmdDone = new System.Windows.Forms.Button();
            this.cmdImport = new System.Windows.Forms.Button();
            this.cdlFromFileOpen = new System.Windows.Forms.OpenFileDialog();
            this.frmToFile = new System.Windows.Forms.GroupBox();
            this.txtCurrentAccdbFile = new System.Windows.Forms.TextBox();
            this.cmdBrowseAccdb = new System.Windows.Forms.Button();
            this.fraStatus.SuspendLayout();
            this.frmFromFile.SuspendLayout();
            this.frmToFile.SuspendLayout();
            this.SuspendLayout();
            // 
            // fraStatus
            // 
            this.fraStatus.BackColor = System.Drawing.SystemColors.Control;
            this.fraStatus.Controls.Add(this.txtCategory4);
            this.fraStatus.Controls.Add(this.txtActivityIndicator);
            this.fraStatus.Controls.Add(this.txtCategory3);
            this.fraStatus.Controls.Add(this.txtCategory2);
            this.fraStatus.Controls.Add(this.txtCategory1);
            this.fraStatus.Controls.Add(this.ProgressBar);
            this.fraStatus.Controls.Add(this.lblCategory4);
            this.fraStatus.Controls.Add(this.lblCategory3);
            this.fraStatus.Controls.Add(this.lblCategory2);
            this.fraStatus.Controls.Add(this.lblCategory1);
            this.fraStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fraStatus.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fraStatus.Location = new System.Drawing.Point(3, 116);
            this.fraStatus.Name = "fraStatus";
            this.fraStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.fraStatus.Size = new System.Drawing.Size(635, 263);
            this.fraStatus.TabIndex = 5;
            this.fraStatus.TabStop = false;
            this.fraStatus.Text = "Status";
            // 
            // txtCategory4
            // 
            this.txtCategory4.AcceptsReturn = true;
            this.txtCategory4.BackColor = System.Drawing.SystemColors.Control;
            this.txtCategory4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCategory4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategory4.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCategory4.Location = new System.Drawing.Point(155, 174);
            this.txtCategory4.MaxLength = 0;
            this.txtCategory4.Name = "txtCategory4";
            this.txtCategory4.ReadOnly = true;
            this.txtCategory4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCategory4.Size = new System.Drawing.Size(470, 26);
            this.txtCategory4.TabIndex = 9;
            // 
            // txtActivityIndicator
            // 
            this.txtActivityIndicator.AcceptsReturn = true;
            this.txtActivityIndicator.BackColor = System.Drawing.SystemColors.Control;
            this.txtActivityIndicator.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtActivityIndicator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActivityIndicator.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtActivityIndicator.Location = new System.Drawing.Point(16, 223);
            this.txtActivityIndicator.MaxLength = 0;
            this.txtActivityIndicator.Name = "txtActivityIndicator";
            this.txtActivityIndicator.ReadOnly = true;
            this.txtActivityIndicator.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtActivityIndicator.Size = new System.Drawing.Size(609, 26);
            this.txtActivityIndicator.TabIndex = 10;
            this.txtActivityIndicator.TabStop = false;
            // 
            // txtCategory3
            // 
            this.txtCategory3.AcceptsReturn = true;
            this.txtCategory3.BackColor = System.Drawing.SystemColors.Control;
            this.txtCategory3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCategory3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategory3.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCategory3.Location = new System.Drawing.Point(155, 134);
            this.txtCategory3.MaxLength = 0;
            this.txtCategory3.Name = "txtCategory3";
            this.txtCategory3.ReadOnly = true;
            this.txtCategory3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCategory3.Size = new System.Drawing.Size(470, 26);
            this.txtCategory3.TabIndex = 8;
            // 
            // txtCategory2
            // 
            this.txtCategory2.AcceptsReturn = true;
            this.txtCategory2.BackColor = System.Drawing.SystemColors.Control;
            this.txtCategory2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCategory2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategory2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCategory2.Location = new System.Drawing.Point(155, 95);
            this.txtCategory2.MaxLength = 0;
            this.txtCategory2.Name = "txtCategory2";
            this.txtCategory2.ReadOnly = true;
            this.txtCategory2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCategory2.Size = new System.Drawing.Size(470, 26);
            this.txtCategory2.TabIndex = 7;
            // 
            // txtCategory1
            // 
            this.txtCategory1.AcceptsReturn = true;
            this.txtCategory1.BackColor = System.Drawing.SystemColors.Control;
            this.txtCategory1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCategory1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategory1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCategory1.Location = new System.Drawing.Point(155, 55);
            this.txtCategory1.MaxLength = 0;
            this.txtCategory1.Name = "txtCategory1";
            this.txtCategory1.ReadOnly = true;
            this.txtCategory1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCategory1.Size = new System.Drawing.Size(470, 26);
            this.txtCategory1.TabIndex = 6;
            // 
            // ProgressBar
            // 
            this.ProgressBar.Location = new System.Drawing.Point(11, 23);
            this.ProgressBar.Name = "ProgressBar";
            this.ProgressBar.Size = new System.Drawing.Size(614, 21);
            this.ProgressBar.TabIndex = 11;
            // 
            // lblCategory4
            // 
            this.lblCategory4.BackColor = System.Drawing.SystemColors.Control;
            this.lblCategory4.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCategory4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCategory4.Location = new System.Drawing.Point(11, 174);
            this.lblCategory4.Name = "lblCategory4";
            this.lblCategory4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCategory4.Size = new System.Drawing.Size(135, 23);
            this.lblCategory4.TabIndex = 15;
            this.lblCategory4.Text = "Station";
            this.lblCategory4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCategory3
            // 
            this.lblCategory3.BackColor = System.Drawing.SystemColors.Control;
            this.lblCategory3.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCategory3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCategory3.Location = new System.Drawing.Point(11, 134);
            this.lblCategory3.Name = "lblCategory3";
            this.lblCategory3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCategory3.Size = new System.Drawing.Size(135, 23);
            this.lblCategory3.TabIndex = 14;
            this.lblCategory3.Text = "Area";
            this.lblCategory3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCategory2
            // 
            this.lblCategory2.BackColor = System.Drawing.SystemColors.Control;
            this.lblCategory2.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCategory2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCategory2.Location = new System.Drawing.Point(11, 95);
            this.lblCategory2.Name = "lblCategory2";
            this.lblCategory2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCategory2.Size = new System.Drawing.Size(135, 26);
            this.lblCategory2.TabIndex = 13;
            this.lblCategory2.Text = "Model";
            this.lblCategory2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCategory1
            // 
            this.lblCategory1.BackColor = System.Drawing.SystemColors.Control;
            this.lblCategory1.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCategory1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCategory1.Location = new System.Drawing.Point(11, 55);
            this.lblCategory1.Name = "lblCategory1";
            this.lblCategory1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCategory1.Size = new System.Drawing.Size(135, 23);
            this.lblCategory1.TabIndex = 12;
            this.lblCategory1.Text = "Program";
            this.lblCategory1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // frmFromFile
            // 
            this.frmFromFile.AutoSize = true;
            this.frmFromFile.BackColor = System.Drawing.SystemColors.Control;
            this.frmFromFile.Controls.Add(this.txtCurrentFile);
            this.frmFromFile.Controls.Add(this.cmdBrowse);
            this.frmFromFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmFromFile.ForeColor = System.Drawing.SystemColors.ControlText;
            this.frmFromFile.Location = new System.Drawing.Point(5, 1);
            this.frmFromFile.Name = "frmFromFile";
            this.frmFromFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.frmFromFile.Size = new System.Drawing.Size(633, 80);
            this.frmFromFile.TabIndex = 2;
            this.frmFromFile.TabStop = false;
            this.frmFromFile.Text = "From File";
            // 
            // txtCurrentFile
            // 
            this.txtCurrentFile.AcceptsReturn = true;
            this.txtCurrentFile.BackColor = System.Drawing.SystemColors.Control;
            this.txtCurrentFile.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentFile.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCurrentFile.Location = new System.Drawing.Point(11, 25);
            this.txtCurrentFile.MaxLength = 0;
            this.txtCurrentFile.Name = "txtCurrentFile";
            this.txtCurrentFile.ReadOnly = true;
            this.txtCurrentFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCurrentFile.Size = new System.Drawing.Size(514, 26);
            this.txtCurrentFile.TabIndex = 4;
            this.txtCurrentFile.TabStop = false;
            // 
            // cmdBrowse
            // 
            this.cmdBrowse.AutoSize = true;
            this.cmdBrowse.BackColor = System.Drawing.SystemColors.Control;
            this.cmdBrowse.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmdBrowse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowse.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdBrowse.Location = new System.Drawing.Point(531, 18);
            this.cmdBrowse.Name = "cmdBrowse";
            this.cmdBrowse.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmdBrowse.Size = new System.Drawing.Size(92, 33);
            this.cmdBrowse.TabIndex = 3;
            this.cmdBrowse.Text = "&Browse";
            this.cmdBrowse.UseVisualStyleBackColor = false;
            this.cmdBrowse.Click += new System.EventHandler(this.cmdBrowse_Click);
            // 
            // cmdDone
            // 
            this.cmdDone.BackColor = System.Drawing.SystemColors.Control;
            this.cmdDone.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmdDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDone.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdDone.Location = new System.Drawing.Point(547, 387);
            this.cmdDone.Name = "cmdDone";
            this.cmdDone.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmdDone.Size = new System.Drawing.Size(81, 33);
            this.cmdDone.TabIndex = 1;
            this.cmdDone.Text = "&Done";
            this.cmdDone.UseVisualStyleBackColor = false;
            this.cmdDone.Click += new System.EventHandler(this.cmdDone_Click);
            // 
            // cmdImport
            // 
            this.cmdImport.BackColor = System.Drawing.SystemColors.Control;
            this.cmdImport.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmdImport.Enabled = false;
            this.cmdImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdImport.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdImport.Location = new System.Drawing.Point(449, 387);
            this.cmdImport.Name = "cmdImport";
            this.cmdImport.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmdImport.Size = new System.Drawing.Size(81, 33);
            this.cmdImport.TabIndex = 0;
            this.cmdImport.Text = "&Import";
            this.cmdImport.UseVisualStyleBackColor = false;
            this.cmdImport.Click += new System.EventHandler(this.cmdImport_Click);
            // 
            // frmToFile
            // 
            this.frmToFile.AutoSize = true;
            this.frmToFile.BackColor = System.Drawing.SystemColors.Control;
            this.frmToFile.Controls.Add(this.txtCurrentAccdbFile);
            this.frmToFile.Controls.Add(this.cmdBrowseAccdb);
            this.frmToFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmToFile.ForeColor = System.Drawing.SystemColors.ControlText;
            this.frmToFile.Location = new System.Drawing.Point(3, 58);
            this.frmToFile.Name = "frmToFile";
            this.frmToFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.frmToFile.Size = new System.Drawing.Size(635, 77);
            this.frmToFile.TabIndex = 6;
            this.frmToFile.TabStop = false;
            this.frmToFile.Text = "To File";
            // 
            // txtCurrentAccdbFile
            // 
            this.txtCurrentAccdbFile.AcceptsReturn = true;
            this.txtCurrentAccdbFile.BackColor = System.Drawing.SystemColors.Control;
            this.txtCurrentAccdbFile.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentAccdbFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentAccdbFile.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtCurrentAccdbFile.Location = new System.Drawing.Point(11, 22);
            this.txtCurrentAccdbFile.MaxLength = 0;
            this.txtCurrentAccdbFile.Name = "txtCurrentAccdbFile";
            this.txtCurrentAccdbFile.ReadOnly = true;
            this.txtCurrentAccdbFile.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCurrentAccdbFile.Size = new System.Drawing.Size(516, 26);
            this.txtCurrentAccdbFile.TabIndex = 4;
            this.txtCurrentAccdbFile.TabStop = false;
            // 
            // cmdBrowseAccdb
            // 
            this.cmdBrowseAccdb.AutoSize = true;
            this.cmdBrowseAccdb.BackColor = System.Drawing.SystemColors.Control;
            this.cmdBrowseAccdb.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmdBrowseAccdb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowseAccdb.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cmdBrowseAccdb.Location = new System.Drawing.Point(533, 19);
            this.cmdBrowseAccdb.Name = "cmdBrowseAccdb";
            this.cmdBrowseAccdb.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmdBrowseAccdb.Size = new System.Drawing.Size(92, 33);
            this.cmdBrowseAccdb.TabIndex = 3;
            this.cmdBrowseAccdb.Text = "&Browse";
            this.cmdBrowseAccdb.UseVisualStyleBackColor = false;
            this.cmdBrowseAccdb.Click += new System.EventHandler(this.cmdBrowseAccdb_Click);
            // 
            // frmImport
            // 
            this.AcceptButton = this.cmdImport;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(640, 432);
            this.ControlBox = false;
            this.Controls.Add(this.frmToFile);
            this.Controls.Add(this.fraStatus);
            this.Controls.Add(this.frmFromFile);
            this.Controls.Add(this.cmdDone);
            this.Controls.Add(this.cmdImport);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Location = new System.Drawing.Point(4, 23);
            this.Name = "frmImport";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "DS7CartImport Torque - Parameter Text or xlsx File";
            this.fraStatus.ResumeLayout(false);
            this.fraStatus.PerformLayout();
            this.frmFromFile.ResumeLayout(false);
            this.frmFromFile.PerformLayout();
            this.frmToFile.ResumeLayout(false);
            this.frmToFile.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
        #endregion

        public GroupBox frmToFile;
        public TextBox txtCurrentAccdbFile;
        private Button cmdBrowseAccdb;
    }
}
