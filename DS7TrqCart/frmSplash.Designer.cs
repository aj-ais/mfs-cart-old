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
	partial class frmSplash
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public frmSplash() : base()
		{
			Load += frmSplash_Load;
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
		public System.Windows.Forms.Label lblCompanyProduct;
		public System.Windows.Forms.Label lblVersion;
		public System.Windows.Forms.Label lblCompany;
		public System.Windows.Forms.Label lblCopyright;
		public System.Windows.Forms.GroupBox fraMainFrame;
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.fraMainFrame = new System.Windows.Forms.GroupBox();
            this.lblLog = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblCompanyProduct = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblCompany = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.fraMainFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // fraMainFrame
            // 
            this.fraMainFrame.AutoSize = true;
            this.fraMainFrame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.fraMainFrame.Controls.Add(this.lblLog);
            this.fraMainFrame.Controls.Add(this.lblProductName);
            this.fraMainFrame.Controls.Add(this.lblCompanyProduct);
            this.fraMainFrame.Controls.Add(this.lblVersion);
            this.fraMainFrame.Controls.Add(this.lblCompany);
            this.fraMainFrame.Controls.Add(this.lblCopyright);
            this.fraMainFrame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fraMainFrame.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fraMainFrame.Location = new System.Drawing.Point(7, 1);
            this.fraMainFrame.Name = "fraMainFrame";
            this.fraMainFrame.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.fraMainFrame.Size = new System.Drawing.Size(498, 319);
            this.fraMainFrame.TabIndex = 3;
            this.fraMainFrame.TabStop = false;
            // 
            // lblLog
            // 
            this.lblLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLog.Location = new System.Drawing.Point(20, 283);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(458, 20);
            this.lblLog.TabIndex = 7;
            this.lblLog.Text = "Activating";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(146, 103);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(171, 29);
            this.lblProductName.TabIndex = 6;
            this.lblProductName.Text = "DS7Cart";
            // 
            // lblCompanyProduct
            // 
            this.lblCompanyProduct.AutoSize = true;
            this.lblCompanyProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblCompanyProduct.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCompanyProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompanyProduct.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCompanyProduct.Location = new System.Drawing.Point(166, 51);
            this.lblCompanyProduct.Name = "lblCompanyProduct";
            this.lblCompanyProduct.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCompanyProduct.Size = new System.Drawing.Size(0, 29);
            this.lblCompanyProduct.TabIndex = 2;
            this.lblCompanyProduct.Tag = "1012";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblVersion.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblVersion.Location = new System.Drawing.Point(259, 185);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblVersion.Size = new System.Drawing.Size(0, 20);
            this.lblVersion.TabIndex = 5;
            this.lblVersion.Tag = "1014";
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblCompany.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompany.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCompany.Location = new System.Drawing.Point(404, 8);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCompany.Size = new System.Drawing.Size(88, 13);
            this.lblCompany.TabIndex = 0;
            this.lblCompany.Tag = "1012";
            this.lblCompany.Text = "Soft(on)Wire LLC";
            // 
            // lblCopyright
            // 
            this.lblCopyright.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblCopyright.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCopyright.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopyright.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCopyright.Location = new System.Drawing.Point(260, 211);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCopyright.Size = new System.Drawing.Size(175, 17);
            this.lblCopyright.TabIndex = 1;
            this.lblCopyright.Tag = "1011";
            // 
            // frmSplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(497, 319);
            this.ControlBox = false;
            this.Controls.Add(this.fraMainFrame);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(489, 233);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSplash";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.fraMainFrame.ResumeLayout(false);
            this.fraMainFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
        #endregion

        private Label lblProductName;
        public Label lblLog;
    }
}
