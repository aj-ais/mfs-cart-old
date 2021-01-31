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
	partial class dlgEnterNewBuildAndSeq
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public dlgEnterNewBuildAndSeq() : base()
		{
			Activated += dlgEnterNewBuildAndSeq_Activated;
			Load += dlgEnterNewBuildAndSeq_Load;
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
		private System.Windows.Forms.TextBox withEventsField_txtSeq1;
		public System.Windows.Forms.TextBox txtSeq1 {
			get { return withEventsField_txtSeq1; }
			set {
				if (withEventsField_txtSeq1 != null) {
					withEventsField_txtSeq1.KeyPress -= txtSeq1_KeyPress;
				}
				withEventsField_txtSeq1 = value;
				if (withEventsField_txtSeq1 != null) {
					withEventsField_txtSeq1.KeyPress += txtSeq1_KeyPress;
				}
			}
		}
		public System.Windows.Forms.Label lblSeq;
		public System.Windows.Forms.GroupBox frmSeq;
		public System.Windows.Forms.RadioButton _optStrategy_2;
		public System.Windows.Forms.RadioButton _optStrategy_1;
		public System.Windows.Forms.RadioButton _optStrategy_0;
		private System.Windows.Forms.TextBox withEventsField_txtBuild1;
		public System.Windows.Forms.TextBox txtBuild1 {
			get { return withEventsField_txtBuild1; }
			set {
				if (withEventsField_txtBuild1 != null) {
					withEventsField_txtBuild1.KeyPress -= txtBuild1_KeyPress;
					withEventsField_txtBuild1.Leave -= txtBuild1_Leave;
				}
				withEventsField_txtBuild1 = value;
				if (withEventsField_txtBuild1 != null) {
					withEventsField_txtBuild1.KeyPress += txtBuild1_KeyPress;
					withEventsField_txtBuild1.Leave += txtBuild1_Leave;
				}
			}
		}
		public System.Windows.Forms.Label Label3;
		public System.Windows.Forms.Label lblBuild;
		public System.Windows.Forms.GroupBox frmBuild;
		private System.Windows.Forms.Button withEventsField_cmdCancel1;
		public System.Windows.Forms.Button cmdCancel1 {
			get { return withEventsField_cmdCancel1; }
			set {
				if (withEventsField_cmdCancel1 != null) {
					withEventsField_cmdCancel1.Click -= cmdCancel11_Click;
				}
				withEventsField_cmdCancel1 = value;
				if (withEventsField_cmdCancel1 != null) {
					withEventsField_cmdCancel1.Click += cmdCancel11_Click;
				}
			}
		}
		private System.Windows.Forms.Button withEventsField_cmdOK1;
		public System.Windows.Forms.Button cmdOK1 {
			get { return withEventsField_cmdOK1; }
			set {
				if (withEventsField_cmdOK1 != null) {
					withEventsField_cmdOK1.Click -= cmdOK1_Click;
				}
				withEventsField_cmdOK1 = value;
				if (withEventsField_cmdOK1 != null) {
					withEventsField_cmdOK1.Click += cmdOK1_Click;
				}
			}
		}
		private System.Windows.Forms.Timer withEventsField_BarcodeTimer;
		public System.Windows.Forms.Timer BarcodeTimer {
			get { return withEventsField_BarcodeTimer; }
			set {
				if (withEventsField_BarcodeTimer != null) {
					withEventsField_BarcodeTimer.Tick -= BarcodeTimer_Tick;
				}
				withEventsField_BarcodeTimer = value;
				if (withEventsField_BarcodeTimer != null) {
					withEventsField_BarcodeTimer.Tick += BarcodeTimer_Tick;
				}
			}
		}
		public System.Windows.Forms.Label lblStatus;
		public System.Windows.Forms.Label lblMain;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optStrategy;
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		//[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.frmSeq = new System.Windows.Forms.GroupBox();
            this.txtSeq = new System.Windows.Forms.TextBox();
            this.lblSeq = new System.Windows.Forms.Label();
            this.frmBuild = new System.Windows.Forms.GroupBox();
            this.txtBuild = new System.Windows.Forms.TextBox();
            this._optStrategy_2 = new System.Windows.Forms.RadioButton();
            this._optStrategy_1 = new System.Windows.Forms.RadioButton();
            this._optStrategy_0 = new System.Windows.Forms.RadioButton();
            this.Label3 = new System.Windows.Forms.Label();
            this.lblBuild = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblMain = new System.Windows.Forms.Label();
            this.optStrategy = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(this.components);
            this.cmdCancel = new System.Windows.Forms.Button();
            this.cmdOK = new System.Windows.Forms.Button();
            this.frmSeq.SuspendLayout();
            this.frmBuild.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.optStrategy)).BeginInit();
            this.SuspendLayout();
            // 
            // frmSeq
            // 
            this.frmSeq.BackColor = System.Drawing.SystemColors.Control;
            this.frmSeq.Controls.Add(this.txtSeq);
            this.frmSeq.Controls.Add(this.lblSeq);
            this.frmSeq.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmSeq.ForeColor = System.Drawing.SystemColors.ControlText;
            this.frmSeq.Location = new System.Drawing.Point(8, 176);
            this.frmSeq.Name = "frmSeq";
            this.frmSeq.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.frmSeq.Size = new System.Drawing.Size(857, 105);
            this.frmSeq.TabIndex = 11;
            this.frmSeq.TabStop = false;
            // 
            // txtSeq11
            // 
            this.txtSeq.Location = new System.Drawing.Point(20, 62);
            this.txtSeq.Name = "txtSeq11";
            this.txtSeq.Size = new System.Drawing.Size(805, 23);
            this.txtSeq.TabIndex = 13;
            // 
            // lblSeq
            // 
            this.lblSeq.BackColor = System.Drawing.SystemColors.Control;
            this.lblSeq.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSeq.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeq.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSeq.Location = new System.Drawing.Point(16, 16);
            this.lblSeq.Name = "lblSeq";
            this.lblSeq.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSeq.Size = new System.Drawing.Size(348, 28);
            this.lblSeq.TabIndex = 12;
            this.lblSeq.Text = "Sequence  (Model Number):";
            // 
            // frmBuild
            // 
            this.frmBuild.BackColor = System.Drawing.SystemColors.Control;
            this.frmBuild.Controls.Add(this.txtBuild);
            this.frmBuild.Controls.Add(this._optStrategy_2);
            this.frmBuild.Controls.Add(this._optStrategy_1);
            this.frmBuild.Controls.Add(this._optStrategy_0);
            this.frmBuild.Controls.Add(this.Label3);
            this.frmBuild.Controls.Add(this.lblBuild);
            this.frmBuild.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmBuild.ForeColor = System.Drawing.SystemColors.ControlText;
            this.frmBuild.Location = new System.Drawing.Point(8, 48);
            this.frmBuild.Name = "frmBuild";
            this.frmBuild.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.frmBuild.Size = new System.Drawing.Size(857, 121);
            this.frmBuild.TabIndex = 8;
            this.frmBuild.TabStop = false;
            // 
            // txtBuild11
            // 
            this.txtBuild.Location = new System.Drawing.Point(20, 47);
            this.txtBuild.Name = "txtBuild11";
            this.txtBuild.Size = new System.Drawing.Size(805, 23);
            this.txtBuild.TabIndex = 14;
            this.txtBuild.Text = "WWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWW";
            // 
            // _optStrategy_2
            // 
            this._optStrategy_2.BackColor = System.Drawing.SystemColors.Control;
            this._optStrategy_2.Cursor = System.Windows.Forms.Cursors.Default;
            this._optStrategy_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._optStrategy_2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.optStrategy.SetIndex(this._optStrategy_2, ((short)(2)));
            this._optStrategy_2.Location = new System.Drawing.Point(388, 85);
            this._optStrategy_2.Name = "_optStrategy_2";
            this._optStrategy_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optStrategy_2.Size = new System.Drawing.Size(116, 34);
            this._optStrategy_2.TabIndex = 6;
            this._optStrategy_2.Text = "High";
            this._optStrategy_2.UseVisualStyleBackColor = false;
            // 
            // _optStrategy_1
            // 
            this._optStrategy_1.BackColor = System.Drawing.SystemColors.Control;
            this._optStrategy_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._optStrategy_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._optStrategy_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.optStrategy.SetIndex(this._optStrategy_1, ((short)(1)));
            this._optStrategy_1.Location = new System.Drawing.Point(160, 88);
            this._optStrategy_1.Name = "_optStrategy_1";
            this._optStrategy_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optStrategy_1.Size = new System.Drawing.Size(85, 27);
            this._optStrategy_1.TabIndex = 5;
            this._optStrategy_1.Text = "Low";
            this._optStrategy_1.UseVisualStyleBackColor = false;
            // 
            // _optStrategy_0
            // 
            this._optStrategy_0.BackColor = System.Drawing.SystemColors.Control;
            this._optStrategy_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._optStrategy_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._optStrategy_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this.optStrategy.SetIndex(this._optStrategy_0, ((short)(0)));
            this._optStrategy_0.Location = new System.Drawing.Point(251, 88);
            this._optStrategy_0.Name = "_optStrategy_0";
            this._optStrategy_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optStrategy_0.Size = new System.Drawing.Size(128, 27);
            this._optStrategy_0.TabIndex = 4;
            this._optStrategy_0.Text = "Nominal";
            this._optStrategy_0.UseVisualStyleBackColor = false;
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.SystemColors.Control;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label3.Location = new System.Drawing.Point(8, 88);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(147, 30);
            this.Label3.TabIndex = 10;
            this.Label3.Text = "TorqueStrategy: ";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblBuild
            // 
            this.lblBuild.BackColor = System.Drawing.SystemColors.Control;
            this.lblBuild.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblBuild.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuild.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblBuild.Location = new System.Drawing.Point(16, 16);
            this.lblBuild.Name = "lblBuild";
            this.lblBuild.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblBuild.Size = new System.Drawing.Size(277, 28);
            this.lblBuild.TabIndex = 9;
            this.lblBuild.Text = "Build  (Part Number):";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.SystemColors.Control;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblStatus.Location = new System.Drawing.Point(24, 296);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblStatus.Size = new System.Drawing.Size(825, 32);
            this.lblStatus.TabIndex = 13;
            this.lblStatus.Text = "Status";
            // 
            // lblMain
            // 
            this.lblMain.BackColor = System.Drawing.SystemColors.Control;
            this.lblMain.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMain.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblMain.Location = new System.Drawing.Point(24, 16);
            this.lblMain.Name = "lblMain";
            this.lblMain.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblMain.Size = new System.Drawing.Size(403, 28);
            this.lblMain.TabIndex = 7;
            this.lblMain.Text = "Enter or scan in information for new Build.  ";
            // 
            // cmdCancel11
            // 
            this.cmdCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancel.Location = new System.Drawing.Point(573, 348);
            this.cmdCancel.Name = "cmdCancel11";
            this.cmdCancel.Size = new System.Drawing.Size(97, 31);
            this.cmdCancel.TabIndex = 14;
            this.cmdCancel.Text = "Cancel";
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel11_Click);
            // 
            // cmdOK11
            // 
            this.cmdOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdOK.Location = new System.Drawing.Point(693, 348);
            this.cmdOK.Name = "cmdOK11";
            this.cmdOK.Size = new System.Drawing.Size(97, 31);
            this.cmdOK.TabIndex = 15;
            this.cmdOK.Text = "OK";
            this.cmdOK.UseVisualStyleBackColor = true;
            this.cmdOK.Click += new System.EventHandler(this.cmdOK1_Click);
            // 
            // dlgEnterNewBuildAndSeq
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(874, 383);
            this.ControlBox = false;
            this.Controls.Add(this.cmdOK);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.frmSeq);
            this.Controls.Add(this.frmBuild);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblMain);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(81, 190);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(880, 418);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(880, 418);
            this.Name = "dlgEnterNewBuildAndSeq";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Select New Build, Sequence";
            this.frmSeq.ResumeLayout(false);
            this.frmSeq.PerformLayout();
            this.frmBuild.ResumeLayout(false);
            this.frmBuild.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.optStrategy)).EndInit();
            this.ResumeLayout(false);

		}
		#endregion

        private TextBox txtSeq;
        private TextBox txtBuild;
        private Button cmdCancel;
        private Button cmdOK;

	}
}
