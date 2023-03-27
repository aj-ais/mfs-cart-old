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
	partial class frmShowRundowns
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public frmShowRundowns() : base()
		{
			Load += frmShowRundowns_Load;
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
		private System.Windows.Forms.Button cmdRefresh;
        //public System.Windows.Forms.Button cmdRefresh1 {
        //    get { return withEventsField_cmdRefresh1; }
        //    set {
        //        if (withEventsField_cmdRefresh1 != null) {
        //            withEventsField_cmdRefresh1.Click -= cmdRefresh1_Click;
        //        }
        //        withEventsField_cmdRefresh1 = value;
        //        if (withEventsField_cmdRefresh1 != null) {
        //            withEventsField_cmdRefresh1.Click += cmdRefresh1_Click;
        //        }
        //    }
        //}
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
        //private AxTrueOleDBGrid60.AxTDBGrid withEventsField_DataTable;
        //public AxTrueOleDBGrid60.AxTDBGrid DataTable {
        //    get { return withEventsField_DataTable; }
        //    set {
        //        if (withEventsField_DataTable != null) {
        //            withEventsField_DataTable.FormatText -= DataTable_FormatText;
        //        }
        //        withEventsField_DataTable = value;
        //        if (withEventsField_DataTable != null) {
        //            withEventsField_DataTable.FormatText += DataTable_FormatText;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowRundowns));
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.cmdRefresh = new System.Windows.Forms.Button();
            this.cmdDone = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdRefresh
            // 
            this.cmdRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdRefresh.Location = new System.Drawing.Point(650, 28);
            this.cmdRefresh.Name = "cmdRefresh";
            this.cmdRefresh.Size = new System.Drawing.Size(75, 23);
            this.cmdRefresh.TabIndex = 0;
            this.cmdRefresh.Text = "Refresh";
            this.cmdRefresh.UseVisualStyleBackColor = true;
            this.cmdRefresh.Click += new System.EventHandler(this.cmdRefresh_Click);
            // 
            // cmdDone
            // 
            this.cmdDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDone.Location = new System.Drawing.Point(756, 28);
            this.cmdDone.Name = "cmdDone";
            this.cmdDone.Size = new System.Drawing.Size(75, 23);
            this.cmdDone.TabIndex = 1;
            this.cmdDone.Text = "Done";
            this.cmdDone.UseVisualStyleBackColor = true;
            this.cmdDone.Click += new System.EventHandler(this.cmdDone_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 102);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(922, 296);
            this.dataGridView1.TabIndex = 2;
           // this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // frmShowRundowns
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(952, 538);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmdDone);
            this.Controls.Add(this.cmdRefresh);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(15, 34);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmShowRundowns";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Data collected for current build";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

		}

        
		#endregion

        private DataGridView dataGridView1;

        //private Button cmdDone;

        //private Button cmdRefresh;
	}
}
