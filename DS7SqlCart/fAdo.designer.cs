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
	partial class fAdo
	{
		#region "Windows Form Designer generated code "
		//[System.Diagnostics.DebuggerNonUserCode()]
		public fAdo() : base()
		{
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
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC ToolLibCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC RundownsStorageCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC MiscDataCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC SeqDataCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC StepDataCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC RundownsDisplayCtl;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC RundownsDisplayCtl2;
		public Microsoft.VisualBasic.Compatibility.VB6.ADODC RundownsDisplayCtl3;
		//NOTE: The following procedure is required by the Windows Form Designer
		//It can be modified using the Windows Form Designer.
		//Do not modify it using the code editor.
		//[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(fAdo));
			this.components = new System.ComponentModel.Container();
			this.ToolTip1 = new System.Windows.Forms.ToolTip(components);
			this.ToolLibCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.RundownsStorageCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.MiscDataCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.SeqDataCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.StepDataCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.RundownsDisplayCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
            this.RundownsDisplayCtl2 = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.RundownsDisplayCtl3 = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
			this.SuspendLayout();
			this.ToolTip1.Active = true;
			this.Text = "Hidden Form to hold Ado Data Ctls";
			this.ClientSize = new System.Drawing.Size(318, 305);
			this.Location = new System.Drawing.Point(4, 23);
			this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultLocation;
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Control;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
			this.ControlBox = true;
			this.Enabled = true;
			this.KeyPreview = false;
			this.MaximizeBox = true;
			this.MinimizeBox = true;
			this.Cursor = System.Windows.Forms.Cursors.Default;
			this.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.ShowInTaskbar = true;
			this.HelpButton = false;
			this.WindowState = System.Windows.Forms.FormWindowState.Normal;
			this.Name = "fAdo";
			this.ToolLibCtl.Size = new System.Drawing.Size(201, 25);
			this.ToolLibCtl.Location = new System.Drawing.Point(56, 24);
			this.ToolLibCtl.Visible = false;
			this.ToolLibCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.ToolLibCtl.ConnectionTimeout = 15;
			this.ToolLibCtl.CommandTimeout = 30;
			this.ToolLibCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.ToolLibCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.ToolLibCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.ToolLibCtl.CacheSize = 50;
			this.ToolLibCtl.MaxRecords = 0;
			this.ToolLibCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.ToolLibCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.ToolLibCtl.BackColor = System.Drawing.SystemColors.Window;
			this.ToolLibCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.ToolLibCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.ToolLibCtl.Enabled = true;
			this.ToolLibCtl.UserName = "";
			this.ToolLibCtl.RecordSource = "";
			this.ToolLibCtl.Text = "ToolLibCtl";
			this.ToolLibCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.ToolLibCtl.ConnectionString = "";
			this.ToolLibCtl.Name = "ToolLibCtl";
			this.RundownsStorageCtl.Size = new System.Drawing.Size(201, 25);
			this.RundownsStorageCtl.Location = new System.Drawing.Point(56, 56);
			this.RundownsStorageCtl.Visible = false;
			this.RundownsStorageCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.RundownsStorageCtl.ConnectionTimeout = 15;
			this.RundownsStorageCtl.CommandTimeout = 30;
			this.RundownsStorageCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.RundownsStorageCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.RundownsStorageCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.RundownsStorageCtl.CacheSize = 50;
			this.RundownsStorageCtl.MaxRecords = 0;
			this.RundownsStorageCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.RundownsStorageCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.RundownsStorageCtl.BackColor = System.Drawing.SystemColors.Window;
			this.RundownsStorageCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.RundownsStorageCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.RundownsStorageCtl.Enabled = true;
			this.RundownsStorageCtl.UserName = "";
			this.RundownsStorageCtl.RecordSource = "";
			this.RundownsStorageCtl.Text = "RundownsStorageCtl";
			this.RundownsStorageCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.RundownsStorageCtl.ConnectionString = "";
			this.RundownsStorageCtl.Name = "RundownsStorageCtl";
			this.MiscDataCtl.Size = new System.Drawing.Size(201, 25);
			this.MiscDataCtl.Location = new System.Drawing.Point(56, 152);
			this.MiscDataCtl.Visible = Convert.ToBoolean(0);
			this.MiscDataCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.MiscDataCtl.ConnectionTimeout = 15;
			this.MiscDataCtl.CommandTimeout = 30;
			this.MiscDataCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.MiscDataCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.MiscDataCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.MiscDataCtl.CacheSize = 50;
			this.MiscDataCtl.MaxRecords = 0;
			this.MiscDataCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.MiscDataCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.MiscDataCtl.BackColor = System.Drawing.SystemColors.Window;
			this.MiscDataCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.MiscDataCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.MiscDataCtl.Enabled = true;
			this.MiscDataCtl.UserName = "";
			this.MiscDataCtl.RecordSource = "";
			this.MiscDataCtl.Text = "MiscDataCtl";
			this.MiscDataCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.MiscDataCtl.ConnectionString = "";
			this.MiscDataCtl.Name = "MiscDataCtl";
			this.SeqDataCtl.Size = new System.Drawing.Size(201, 25);
			this.SeqDataCtl.Location = new System.Drawing.Point(56, 216);
			this.SeqDataCtl.Visible = Convert.ToBoolean(0);
			this.SeqDataCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.SeqDataCtl.ConnectionTimeout = 15;
			this.SeqDataCtl.CommandTimeout = 30;
			this.SeqDataCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.SeqDataCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.SeqDataCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.SeqDataCtl.CacheSize = 50;
			this.SeqDataCtl.MaxRecords = 0;
			this.SeqDataCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.SeqDataCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.SeqDataCtl.BackColor = System.Drawing.SystemColors.Window;
			this.SeqDataCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.SeqDataCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.SeqDataCtl.Enabled = true;
			this.SeqDataCtl.UserName = "";
			this.SeqDataCtl.RecordSource = "";
			this.SeqDataCtl.Text = "SeqDataCtl";
			this.SeqDataCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.SeqDataCtl.ConnectionString = "";
			this.SeqDataCtl.Name = "SeqDataCtl";
			this.StepDataCtl.Size = new System.Drawing.Size(201, 25);
			this.StepDataCtl.Location = new System.Drawing.Point(56, 184);
			this.StepDataCtl.Visible = Convert.ToBoolean(0);
			this.StepDataCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.StepDataCtl.ConnectionTimeout = 15;
			this.StepDataCtl.CommandTimeout = 30;
			this.StepDataCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.StepDataCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.StepDataCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.StepDataCtl.CacheSize = 50;
			this.StepDataCtl.MaxRecords = 0;
			this.StepDataCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.StepDataCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.StepDataCtl.BackColor = System.Drawing.SystemColors.Window;
			this.StepDataCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.StepDataCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.StepDataCtl.Enabled = true;
			this.StepDataCtl.UserName = "";
			this.StepDataCtl.RecordSource = "";
			this.StepDataCtl.Text = "StepDataCtl";
			this.StepDataCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.StepDataCtl.ConnectionString = "";
			this.StepDataCtl.Name = "StepDataCtl";
			this.RundownsDisplayCtl.Size = new System.Drawing.Size(201, 25);
			this.RundownsDisplayCtl.Location = new System.Drawing.Point(56, 88);
            this.RundownsDisplayCtl.Visible = Convert.ToBoolean(0);
			this.RundownsDisplayCtl.CursorLocation = ADODB.CursorLocationEnum.adUseClient;
			this.RundownsDisplayCtl.ConnectionTimeout = 15;
			this.RundownsDisplayCtl.CommandTimeout = 30;
			this.RundownsDisplayCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
			this.RundownsDisplayCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
			this.RundownsDisplayCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
			this.RundownsDisplayCtl.CacheSize = 50;
			this.RundownsDisplayCtl.MaxRecords = 0;
			this.RundownsDisplayCtl.BOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.BOFActionEnum.adDoMoveFirst;
			this.RundownsDisplayCtl.EOFAction = Microsoft.VisualBasic.Compatibility.VB6.ADODC.EOFActionEnum.adDoMoveLast;
			this.RundownsDisplayCtl.BackColor = System.Drawing.SystemColors.Window;
			this.RundownsDisplayCtl.ForeColor = System.Drawing.SystemColors.WindowText;
			this.RundownsDisplayCtl.Orientation = Microsoft.VisualBasic.Compatibility.VB6.ADODC.OrientationEnum.adHorizontal;
			this.RundownsDisplayCtl.Enabled = true;
			this.RundownsDisplayCtl.UserName = "";
			this.RundownsDisplayCtl.RecordSource = "";
			this.RundownsDisplayCtl.Text = "RundownsDisplayCtl";
			this.RundownsDisplayCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, Convert.ToByte(0));
			this.RundownsDisplayCtl.ConnectionString = "";
			this.RundownsDisplayCtl.Name = "RundownsDisplayCtl";
			this.Controls.Add(ToolLibCtl);
			this.Controls.Add(RundownsStorageCtl);
			this.Controls.Add(MiscDataCtl);
			this.Controls.Add(SeqDataCtl);
			this.Controls.Add(StepDataCtl);
			this.Controls.Add(RundownsDisplayCtl);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		#endregion
	}
}
