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
	partial class dlgRerun
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public dlgRerun() : base()
		{
			Load += dlgRerun_Load;
			Activated += dlgRerun_Activated;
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
		private System.Windows.Forms.Button CancelRerunButton;
        //public System.Windows.Forms.Button CancelRerunButton {
        //    get { return withEventsField_CancelRerunButton; }
        //    set {
        //        if (withEventsField_CancelRerunButton != null) {
        //            withEventsField_CancelRerunButton.Click -= CancelRerunButton_Click;
        //        }
        //        withEventsField_CancelRerunButton = value;
        //        if (withEventsField_CancelRerunButton != null) {
        //            withEventsField_CancelRerunButton.Click += CancelRerunButton_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.PictureBox Picture1;
		private System.Windows.Forms.Button OKButton;
        //public System.Windows.Forms.Button OKButton1 {
        //    get { return withEventsField_OKButton1; }
        //    set {
        //        if (withEventsField_OKButton1 != null) {
        //            withEventsField_OKButton1.Click -= OKButton1_Click;
        //        }
        //        withEventsField_OKButton1 = value;
        //        if (withEventsField_OKButton1 != null) {
        //            withEventsField_OKButton1.Click += OKButton1_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.ListBox ReasonList;
		private System.Windows.Forms.TextBox Comment;
        //public System.Windows.Forms.TextBox Comment1 {
        //    get { return withEventsField_Comment1; }
        //    set {
        //        if (withEventsField_Comment1 != null) {
        //            withEventsField_Comment1.KeyPress -= Comment1_KeyPress;
        //        }
        //        withEventsField_Comment1 = value;
        //        if (withEventsField_Comment1 != null) {
        //            withEventsField_Comment1.KeyPress += Comment1_KeyPress;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label lblSpecifyCause;
		public System.Windows.Forms.Label Label1;
		public System.Windows.Forms.GroupBox Frame1;
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dlgRerun));
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Frame1 = new System.Windows.Forms.GroupBox();
            this.OKButton = new System.Windows.Forms.Button();
            this.CancelRerunButton = new System.Windows.Forms.Button();
            this.Comment = new System.Windows.Forms.TextBox();
            this.Picture1 = new System.Windows.Forms.PictureBox();
            this.ReasonList = new System.Windows.Forms.ListBox();
            this.lblSpecifyCause = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.Frame1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Picture1)).BeginInit();
            this.SuspendLayout();
            // 
            // Frame1
            // 
            this.Frame1.BackColor = System.Drawing.SystemColors.Control;
            this.Frame1.Controls.Add(this.OKButton);
            this.Frame1.Controls.Add(this.CancelRerunButton);
            this.Frame1.Controls.Add(this.Comment);
            this.Frame1.Controls.Add(this.Picture1);
            this.Frame1.Controls.Add(this.ReasonList);
            this.Frame1.Controls.Add(this.lblSpecifyCause);
            this.Frame1.Controls.Add(this.Label1);
            this.Frame1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame1.Location = new System.Drawing.Point(8, 0);
            this.Frame1.Name = "Frame1";
            this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame1.Size = new System.Drawing.Size(481, 401);
            this.Frame1.TabIndex = 0;
            this.Frame1.TabStop = false;
            // 
            // OKButton
            // 
            this.OKButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OKButton.Location = new System.Drawing.Point(371, 353);
            this.OKButton.Name = "OKButton";
            this.OKButton.Size = new System.Drawing.Size(95, 23);
            this.OKButton.TabIndex = 9;
            this.OKButton.Text = "OK";
            this.OKButton.UseVisualStyleBackColor = true;
            this.OKButton.Click += new System.EventHandler(this.OKButton_Click);
            // 
            // CancelRerunButton
            // 
            this.CancelRerunButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelRerunButton.Location = new System.Drawing.Point(230, 353);
            this.CancelRerunButton.Name = "CancelRerunButton";
            this.CancelRerunButton.Size = new System.Drawing.Size(95, 23);
            this.CancelRerunButton.TabIndex = 8;
            this.CancelRerunButton.Text = "CancelRerun";
            this.CancelRerunButton.UseVisualStyleBackColor = true;
            this.CancelRerunButton.Click += new System.EventHandler(this.CancelRerunButton_Click);
            // 
            // Comment
            // 
            this.Comment.Location = new System.Drawing.Point(13, 257);
            this.Comment.Multiline = true;
            this.Comment.Name = "Comment";
            this.Comment.Size = new System.Drawing.Size(453, 80);
            this.Comment.TabIndex = 7;
            // 
            // Picture1
            // 
            this.Picture1.BackColor = System.Drawing.SystemColors.Control;
            this.Picture1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Picture1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Picture1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Picture1.Image = ((System.Drawing.Image)(resources.GetObject("Picture1.Image")));
            this.Picture1.Location = new System.Drawing.Point(16, 16);
            this.Picture1.Name = "Picture1";
            this.Picture1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Picture1.Size = new System.Drawing.Size(41, 41);
            this.Picture1.TabIndex = 6;
            this.Picture1.TabStop = false;
            // 
            // ReasonList
            // 
            this.ReasonList.BackColor = System.Drawing.SystemColors.Window;
            this.ReasonList.Cursor = System.Windows.Forms.Cursors.Default;
            this.ReasonList.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReasonList.ForeColor = System.Drawing.SystemColors.WindowText;
            this.ReasonList.ItemHeight = 21;
            this.ReasonList.Location = new System.Drawing.Point(8, 56);
            this.ReasonList.Name = "ReasonList";
            this.ReasonList.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ReasonList.Size = new System.Drawing.Size(465, 151);
            this.ReasonList.TabIndex = 2;
            // 
            // lblSpecifyCause
            // 
            this.lblSpecifyCause.BackColor = System.Drawing.SystemColors.Control;
            this.lblSpecifyCause.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSpecifyCause.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecifyCause.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSpecifyCause.Location = new System.Drawing.Point(56, 16);
            this.lblSpecifyCause.Name = "lblSpecifyCause";
            this.lblSpecifyCause.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSpecifyCause.Size = new System.Drawing.Size(399, 37);
            this.lblSpecifyCause.TabIndex = 5;
            this.lblSpecifyCause.Tag = "1405";
            this.lblSpecifyCause.Text = "Please select reason for rerun:";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(8, 216);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(135, 37);
            this.Label1.TabIndex = 4;
            this.Label1.Tag = "1405";
            this.Label1.Text = "Comment:";
            // 
            // dlgRerun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(495, 408);
            this.ControlBox = false;
            this.Controls.Add(this.Frame1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(82, 91);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgRerun";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Rerun Fastening";
            this.Frame1.ResumeLayout(false);
            this.Frame1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Picture1)).EndInit();
            this.ResumeLayout(false);

		}
		#endregion

        //private TextBox Comment;
        //private Button CancelRerunButton;
        //private Button OKButton;
	}
}
