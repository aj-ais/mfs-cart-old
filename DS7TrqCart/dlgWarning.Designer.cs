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
	partial class dlgWarning
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public dlgWarning() : base()
		{
			//This call is required by the Windows Form Designer.
			InitializeComponent();
		}
//Form overrides dispose to clean up the component list.
		[System.Diagnostics.DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			base.Dispose(Disposing);
		}
//Required by the Windows Form Designer
		public System.Windows.Forms.Label lblWarnMsg;
        public System.Windows.Forms.Button cmdOK11;

        //NOTE: The following procedure is required by the Windows Form Designer
        //It can be modified using the Windows Form Designer.
        //Do not modify it using the code editor.
        [System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.lblWarnMsg = new System.Windows.Forms.Label();
            this.cmdOK11 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWarnMsg
            // 
            this.lblWarnMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblWarnMsg.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblWarnMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWarnMsg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblWarnMsg.Location = new System.Drawing.Point(24, 10);
            this.lblWarnMsg.Name = "lblWarnMsg";
            this.lblWarnMsg.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblWarnMsg.Size = new System.Drawing.Size(391, 291);
            this.lblWarnMsg.TabIndex = 0;
            this.lblWarnMsg.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmdOK11
            // 
            this.cmdOK11.Location = new System.Drawing.Point(179, 318);
            this.cmdOK11.Name = "cmdOK11";
            this.cmdOK11.Size = new System.Drawing.Size(75, 23);
            this.cmdOK11.TabIndex = 1;
            this.cmdOK11.Text = "OK";
            this.cmdOK11.UseVisualStyleBackColor = true;
            this.cmdOK11.Click += new System.EventHandler(this.cmdOK1_Click);
            // 
            // dlgWarning
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(448, 362);
            this.ControlBox = false;
            this.Controls.Add(this.cmdOK11);
            this.Controls.Add(this.lblWarnMsg);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(15, 46);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgWarning";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Caution!";
            this.ResumeLayout(false);

		}
		#endregion
	}
}
