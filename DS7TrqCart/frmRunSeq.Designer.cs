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
	partial class frmRunSeq
	{
		#region "Windows Form Designer generated code "
		//[System.Diagnostics.DebuggerNonUserCode()]
		public frmRunSeq() : base()
		{
            //MyProject.Forms.frmSplash.lblLog.Text = "Initializing components frmRunSeq"; System.Windows.Forms.Application.DoEvents();
            //FormClosed += frmRunSeq_FormClosed;
			//Load += frmRunSeq_Load;
			//This call is required by the Windows Form Designer.
			InitializeComponent();
            //MyProject.Forms.frmSplash.lblLog.Text = "frmRunSeq components initialized"; System.Windows.Forms.Application.DoEvents();
        }
//Form overrides dispose to clean up the component list.
		//[System.Diagnostics.DebuggerNonUserCode()]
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
		private System.Windows.Forms.Timer tmrClecoParamDownLoadComplete;
        //public System.Windows.Forms.Timer tmrClecoParamDownLoadComplete {
        //    get { return withEventsField_tmrClecoParamDownLoadComplete; }
        //    set {
        //        if (withEventsField_tmrClecoParamDownLoadComplete != null) {
        //            withEventsField_tmrClecoParamDownLoadComplete.Tick -= tmrClecoParamDownLoadComplete_Tick;
        //        }
        //        withEventsField_tmrClecoParamDownLoadComplete = value;
        //        if (withEventsField_tmrClecoParamDownLoadComplete != null) {
        //            withEventsField_tmrClecoParamDownLoadComplete.Tick += tmrClecoParamDownLoadComplete_Tick;
        //        }
        //    }
        //}
		//private System.Windows.Forms.Button cmdClecoTest;
        //public System.Windows.Forms.Button cmdClecoTest {
        //    get { return withEventsField_cmdClecoTest; }
        //    set {
        //        if (withEventsField_cmdClecoTest != null) {
        //            withEventsField_cmdClecoTest.Click -= cmdClecoTest_Click;
        //        }
        //        withEventsField_cmdClecoTest = value;
        //        if (withEventsField_cmdClecoTest != null) {
        //            withEventsField_cmdClecoTest.Click += cmdClecoTest_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.TextBox txtOutput;
		public System.Windows.Forms.Timer tmrKeepAlive;
		//private AxMSCommLib.AxMSComm withEventsField_sigmadata;
		//public AxMSCommLib.AxMSComm sigmadata {
		//	get { return withEventsField_sigmadata; }
		//	set {
		//		if (withEventsField_sigmadata != null) {
		//			withEventsField_sigmadata.OnComm -= sigmadata_OnComm;
		//		}
		//		withEventsField_sigmadata = value;
		//		if (withEventsField_sigmadata != null) {
		//			withEventsField_sigmadata.OnComm += sigmadata_OnComm;
		//		}
		//	}
		//}
		private System.Windows.Forms.Timer StatusTimer;
        //public System.Windows.Forms.Timer StatusTimer {
        //    get { return withEventsField_StatusTimer; }
        //    set {
        //        if (withEventsField_StatusTimer != null) {
        //            withEventsField_StatusTimer.Tick -= StatusTimer_Tick;
        //        }
        //        withEventsField_StatusTimer = value;
        //        if (withEventsField_StatusTimer != null) {
        //            withEventsField_StatusTimer.Tick += StatusTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer ChgAuxPBTimer;
        //public System.Windows.Forms.Timer ChgAuxPBTimer {
        //    get { return withEventsField_ChgAuxPBTimer; }
        //    set {
        //        if (withEventsField_ChgAuxPBTimer != null) {
        //            withEventsField_ChgAuxPBTimer.Tick -= ChgAuxPBTimer_Tick;
        //        }
        //        withEventsField_ChgAuxPBTimer = value;
        //        if (withEventsField_ChgAuxPBTimer != null) {
        //            withEventsField_ChgAuxPBTimer.Tick += ChgAuxPBTimer_Tick;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label lbl110;
		public System.Windows.Forms.Label lblSerialNum1;
		public System.Windows.Forms.Label lbl21;
		public System.Windows.Forms.Label lblModelNum1;
		//public System.Windows.Forms.Label lbl11;

		private System.Windows.Forms.Timer BarcodeTimer;
		private System.Windows.Forms.Label lBuildLabel;
		private System.Windows.Forms.Timer DataCollMsgTimer;
        //public System.Windows.Forms.Timer DataCollMsgTimer {
        //    get { return withEventsField_DataCollMsgTimer; }
        //    set {
        //        if (withEventsField_DataCollMsgTimer != null) {
        //            withEventsField_DataCollMsgTimer.Tick -= DataCollMsgTimer_Tick;
        //        }
        //        withEventsField_DataCollMsgTimer = value;
        //        if (withEventsField_DataCollMsgTimer != null) {
        //            withEventsField_DataCollMsgTimer.Tick += DataCollMsgTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer ReadStepEnableTimer;
		private System.Windows.Forms.Timer ChgInCycTimer;
        //public System.Windows.Forms.Timer ChgInCycTimer {
        //    get { return withEventsField_ChgInCycTimer; }
        //    set {
        //        if (withEventsField_ChgInCycTimer != null) {
        //            withEventsField_ChgInCycTimer.Tick -= ChgInCycTimer_Tick;
        //        }
        //        withEventsField_ChgInCycTimer = value;
        //        if (withEventsField_ChgInCycTimer != null) {
        //            withEventsField_ChgInCycTimer.Tick += ChgInCycTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer ChgCycCtTimer;
        //public System.Windows.Forms.Timer ChgCycCtTimer {
        //    get { return withEventsField_ChgCycCtTimer; }
        //    set {
        //        if (withEventsField_ChgCycCtTimer != null) {
        //            withEventsField_ChgCycCtTimer.Tick -= ChgCycCtTimer_Tick;
        //        }
        //        withEventsField_ChgCycCtTimer = value;
        //        if (withEventsField_ChgCycCtTimer != null) {
        //            withEventsField_ChgCycCtTimer.Tick += ChgCycCtTimer_Tick;
        //        }
        //    }
        //}
		//private System.Windows.Forms.Timer AuditMsgTimer;
        //public System.Windows.Forms.Timer AuditMsgTimer {
        //    get { return withEventsField_AuditMsgTimer; }
        //    set {
        //        if (withEventsField_AuditMsgTimer != null) {
        //            withEventsField_AuditMsgTimer.Tick -= AuditMsgTimer_Tick;
        //        }
        //        withEventsField_AuditMsgTimer = value;
        //        if (withEventsField_AuditMsgTimer != null) {
        //            withEventsField_AuditMsgTimer.Tick += AuditMsgTimer_Tick;
        //        }
        //    }
        //}
		//private System.Windows.Forms.Timer GraphMsgTimer;
        //public System.Windows.Forms.Timer GraphMsgTimer {
        //    get { return withEventsField_GraphMsgTimer; }
        //    set {
        //        if (withEventsField_GraphMsgTimer != null) {
        //            withEventsField_GraphMsgTimer.Tick -= GraphMsgTimer_Tick;
        //        }
        //        withEventsField_GraphMsgTimer = value;
        //        if (withEventsField_GraphMsgTimer != null) {
        //            withEventsField_GraphMsgTimer.Tick += GraphMsgTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer ToolCheckTimer;
        //public System.Windows.Forms.Timer ToolCheckTimer {
        //    get { return withEventsField_ToolCheckTimer; }
        //    set {
        //        if (withEventsField_ToolCheckTimer != null) {
        //            withEventsField_ToolCheckTimer.Tick -= ToolCheckTimer_Tick;
        //        }
        //        withEventsField_ToolCheckTimer = value;
        //        if (withEventsField_ToolCheckTimer != null) {
        //            withEventsField_ToolCheckTimer.Tick += ToolCheckTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer PostBuildTimer;
        //public System.Windows.Forms.Timer PostBuildTimer {
        //    get { return withEventsField_PostBuildTimer; }
        //    set {
        //        if (withEventsField_PostBuildTimer != null) {
        //            withEventsField_PostBuildTimer.Tick -= PostBuildTimer_Tick;
        //        }
        //        withEventsField_PostBuildTimer = value;
        //        if (withEventsField_PostBuildTimer != null) {
        //            withEventsField_PostBuildTimer.Tick += PostBuildTimer_Tick;
        //        }
        //    }
        //}
		private System.Windows.Forms.Timer BeepTimer;
		public System.Windows.Forms.Button _cmdToolBarBtn_9;
		private System.Windows.Forms.Timer DelayTimer;
		public System.Windows.Forms.Button _cmdToolBarBtn_10;
		public System.Windows.Forms.Button _cmdToolBarBtn_12;
		public System.Windows.Forms.Button _cmdToolBarBtn_0;
		public System.Windows.Forms.Button _cmdToolBarBtn_4;
		public System.Windows.Forms.ImageList ImageList1;
        //private AxTrueOleDBGrid60.AxTDBGrid withEventsField_FastTable;
        //public AxTrueOleDBGrid60.AxTDBGrid FastTable {
        //    get { return withEventsField_FastTable; }
        //    set {
        //        if (withEventsField_FastTable != null) {
        //            withEventsField_FastTable.BeforeRowColChange -= FastTable_BeforeRowColChange;
        //            withEventsField_FastTable.RowColChange -= FastTable_RowColChange;
        //            withEventsField_FastTable.UnboundGetRelativeBookmark -= FastTable_UnboundGetRelativeBookmark;
        //            withEventsField_FastTable.ClassicRead -= FastTable_ClassicRead;
        //        }
        //        withEventsField_FastTable = value;
        //        if (withEventsField_FastTable != null) {
        //            withEventsField_FastTable.BeforeRowColChange += FastTable_BeforeRowColChange;
        //            withEventsField_FastTable.RowColChange += FastTable_RowColChange;
        //            withEventsField_FastTable.UnboundGetRelativeBookmark += FastTable_UnboundGetRelativeBookmark;
        //            withEventsField_FastTable.ClassicRead += FastTable_ClassicRead;
        //        }
        //    }
        //}
        //private AxTrueOleDBGrid60.AxTDBGrid withEventsField_StepTable;
        //public AxTrueOleDBGrid60.AxTDBGrid StepTable {
        //    get { return withEventsField_StepTable; }
        //    set {
        //        if (withEventsField_StepTable != null) {
        //            withEventsField_StepTable.BeforeRowColChange -= StepTable_BeforeRowColChange;
        //            withEventsField_StepTable.RowColChange -= StepTable_RowColChange;
        //            withEventsField_StepTable.UnboundColumnFetch -= StepTable_UnboundColumnFetch;
        //            withEventsField_StepTable.Enter -= StepTable_Enter;
        //            withEventsField_StepTable.Leave -= StepTable_Leave;
        //        }
        //        withEventsField_StepTable = value;
        //        if (withEventsField_StepTable != null) {
        //            withEventsField_StepTable.BeforeRowColChange += StepTable_BeforeRowColChange;
        //            withEventsField_StepTable.RowColChange += StepTable_RowColChange;
        //            withEventsField_StepTable.UnboundColumnFetch += StepTable_UnboundColumnFetch;
        //            withEventsField_StepTable.Enter += StepTable_Enter;
        //            withEventsField_StepTable.Leave += StepTable_Leave;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label lblClecoTestOutput;
		public System.Windows.Forms.Label lblRunClecoDownData;
		public System.Windows.Forms.Label lblTqUnits;
		public System.Windows.Forms.Label InstructionsBox;
		public System.Windows.Forms.Label StatusBox;
		public System.Windows.Forms.Label LastRundownPeakTorque;
		public System.Windows.Forms.Label LastRundownFinalAngle;
		public System.Windows.Forms.Label Label3;
		public System.Windows.Forms.Label Label2;
		public System.Windows.Forms.Label StepLabel;
		public System.Windows.Forms.Label FastLabel;
		public System.Windows.Forms.Label LastRundownStep;
		public System.Windows.Forms.Label LastRundownFast;
		public System.Windows.Forms.Label LastRundownStatusFrame;
		private Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdToolBarBtn;
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		//[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRunSeq));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this._cmdToolBarBtn_9 = new System.Windows.Forms.Button();
            this._cmdToolBarBtn_10 = new System.Windows.Forms.Button();
            this._cmdToolBarBtn_12 = new System.Windows.Forms.Button();
            this._cmdToolBarBtn_4 = new System.Windows.Forms.Button();
            this._cmdToolBarBtn_0 = new System.Windows.Forms.Button();
            this._cmdToolBarBtn_14 = new System.Windows.Forms.Button();
            this.tmrClecoParamDownLoadComplete = new System.Windows.Forms.Timer(this.components);
            this.DelayTimer = new System.Windows.Forms.Timer(this.components);
            this.BeepTimer = new System.Windows.Forms.Timer(this.components);
            this.PostBuildTimer = new System.Windows.Forms.Timer(this.components);
            this.ToolCheckTimer = new System.Windows.Forms.Timer(this.components);
            this.ChgCycCtTimer = new System.Windows.Forms.Timer(this.components);
            this.ChgInCycTimer = new System.Windows.Forms.Timer(this.components);
            this.ReadStepEnableTimer = new System.Windows.Forms.Timer(this.components);
            this.DataCollMsgTimer = new System.Windows.Forms.Timer(this.components);
            this.ChgAuxPBTimer = new System.Windows.Forms.Timer(this.components);
            this.StatusTimer = new System.Windows.Forms.Timer(this.components);
            this.BarcodeTimer = new System.Windows.Forms.Timer(this.components);
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.tmrKeepAlive = new System.Windows.Forms.Timer(this.components);
            this.lbl110 = new System.Windows.Forms.Label();
            this.lblSerialNum1 = new System.Windows.Forms.Label();
            this.lbl21 = new System.Windows.Forms.Label();
            this.lblModelNum1 = new System.Windows.Forms.Label();
            this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblClecoTestOutput = new System.Windows.Forms.Label();
            this.lblRunClecoDownData = new System.Windows.Forms.Label();
            this.lblTqUnits = new System.Windows.Forms.Label();
            this.InstructionsBox = new System.Windows.Forms.Label();
            this.StatusBox = new System.Windows.Forms.Label();
            this.LastRundownPeakTorque = new System.Windows.Forms.Label();
            this.LastRundownFinalAngle = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.StepLabel = new System.Windows.Forms.Label();
            this.FastLabel = new System.Windows.Forms.Label();
            this.LastRundownStep = new System.Windows.Forms.Label();
            this.LastRundownFast = new System.Windows.Forms.Label();
            this.LastRundownStatusFrame = new System.Windows.Forms.Label();
            this.StepTableGrid = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Label1 = new System.Windows.Forms.Label();
            this.cboBuildNames = new System.Windows.Forms.ComboBox();
            this.cboSequences = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboStations = new System.Windows.Forms.ComboBox();
            this.SeqRunningIndicator = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.Status = new System.Windows.Forms.DataGridViewImageColumn();
            this.IPAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTAY = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.StepTableGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // _cmdToolBarBtn_9
            // 
            this._cmdToolBarBtn_9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_9.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_9.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_9.Image = ((System.Drawing.Image)(resources.GetObject("_cmdToolBarBtn_9.Image")));
            this._cmdToolBarBtn_9.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this._cmdToolBarBtn_9.Location = new System.Drawing.Point(1123, 0);
            this._cmdToolBarBtn_9.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_9.Name = "_cmdToolBarBtn_9";
            this._cmdToolBarBtn_9.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_9.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_9.TabIndex = 28;
            this._cmdToolBarBtn_9.TabStop = false;
            this._cmdToolBarBtn_9.Tag = "1204";
            this._cmdToolBarBtn_9.Text = "E&xit";
            this._cmdToolBarBtn_9.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_9.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_9, "Exit");
            this._cmdToolBarBtn_9.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_9.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // _cmdToolBarBtn_10
            // 
            this._cmdToolBarBtn_10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cmdToolBarBtn_10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_10.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_10.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_10.Image = ((System.Drawing.Image)(resources.GetObject("_cmdToolBarBtn_10.Image")));
            this._cmdToolBarBtn_10.Location = new System.Drawing.Point(1123, 71);
            this._cmdToolBarBtn_10.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_10.Name = "_cmdToolBarBtn_10";
            this._cmdToolBarBtn_10.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_10.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_10.TabIndex = 21;
            this._cmdToolBarBtn_10.TabStop = false;
            this._cmdToolBarBtn_10.Tag = "1801";
            this._cmdToolBarBtn_10.Text = "Sho&w Rundowns";
            this._cmdToolBarBtn_10.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_10.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_10, "Show Rundowns");
            this._cmdToolBarBtn_10.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_10.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // _cmdToolBarBtn_12
            // 
            this._cmdToolBarBtn_12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cmdToolBarBtn_12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_12.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_12.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_12.Image = ((System.Drawing.Image)(resources.GetObject("_cmdToolBarBtn_12.Image")));
            this._cmdToolBarBtn_12.Location = new System.Drawing.Point(952, 0);
            this._cmdToolBarBtn_12.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_12.Name = "_cmdToolBarBtn_12";
            this._cmdToolBarBtn_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_12.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_12.TabIndex = 20;
            this._cmdToolBarBtn_12.TabStop = false;
            this._cmdToolBarBtn_12.Tag = "1803";
            this._cmdToolBarBtn_12.Text = "Se&quence Options";
            this._cmdToolBarBtn_12.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_12.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_12, "Sequence Options");
            this._cmdToolBarBtn_12.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_12.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // _cmdToolBarBtn_4
            // 
            this._cmdToolBarBtn_4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cmdToolBarBtn_4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_4.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_4.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_4.Image = ((System.Drawing.Image)(resources.GetObject("_cmdToolBarBtn_4.Image")));
            this._cmdToolBarBtn_4.Location = new System.Drawing.Point(872, 0);
            this._cmdToolBarBtn_4.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_4.Name = "_cmdToolBarBtn_4";
            this._cmdToolBarBtn_4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_4.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_4.TabIndex = 15;
            this._cmdToolBarBtn_4.TabStop = false;
            this._cmdToolBarBtn_4.Tag = "1208";
            this._cmdToolBarBtn_4.Text = "&Rerun";
            this._cmdToolBarBtn_4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_4, "Rerun");
            this._cmdToolBarBtn_4.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_4.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // _cmdToolBarBtn_0
            // 
            this._cmdToolBarBtn_0.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cmdToolBarBtn_0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_0.Location = new System.Drawing.Point(9, 3);
            this._cmdToolBarBtn_0.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_0.Name = "_cmdToolBarBtn_0";
            this._cmdToolBarBtn_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_0.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_0.TabIndex = 12;
            this._cmdToolBarBtn_0.TabStop = false;
            this._cmdToolBarBtn_0.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_0, "Start");
            this._cmdToolBarBtn_0.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_0.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // _cmdToolBarBtn_14
            // 
            this._cmdToolBarBtn_14.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cmdToolBarBtn_14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this._cmdToolBarBtn_14.Cursor = System.Windows.Forms.Cursors.Default;
            this._cmdToolBarBtn_14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cmdToolBarBtn_14.ForeColor = System.Drawing.SystemColors.ControlText;
            this._cmdToolBarBtn_14.Image = ((System.Drawing.Image)(resources.GetObject("_cmdToolBarBtn_14.Image")));
            this._cmdToolBarBtn_14.Location = new System.Drawing.Point(1032, 0);
            this._cmdToolBarBtn_14.Margin = new System.Windows.Forms.Padding(2);
            this._cmdToolBarBtn_14.Name = "_cmdToolBarBtn_14";
            this._cmdToolBarBtn_14.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cmdToolBarBtn_14.Size = new System.Drawing.Size(76, 64);
            this._cmdToolBarBtn_14.TabIndex = 79;
            this._cmdToolBarBtn_14.TabStop = false;
            this._cmdToolBarBtn_14.Tag = "1816";
            this._cmdToolBarBtn_14.Text = "&Permanent Changes";
            this._cmdToolBarBtn_14.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this._cmdToolBarBtn_14.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolTip1.SetToolTip(this._cmdToolBarBtn_14, "Make permanent changes to Sequence Library");
            this._cmdToolBarBtn_14.UseVisualStyleBackColor = false;
            this._cmdToolBarBtn_14.Click += new System.EventHandler(this.cmdToolBarBtn_Click);
            // 
            // DelayTimer
            // 
            this.DelayTimer.Tick += new System.EventHandler(this.DelayTimer_Tick);
            // 
            // BeepTimer
            // 
            this.BeepTimer.Tick += new System.EventHandler(this.BeepTimer_Tick);
            // 
            // PostBuildTimer
            // 
            this.PostBuildTimer.Tick += new System.EventHandler(this.PostBuildTimer_Tick);
            // 
            // ToolCheckTimer
            // 
            this.ToolCheckTimer.Tick += new System.EventHandler(this.ToolCheckTimer_Tick);
            // 
            // StatusTimer
            // 
            this.StatusTimer.Tick += new System.EventHandler(this.StatusTimer_Tick);
            // 
            // txtOutput
            // 
            this.txtOutput.AcceptsReturn = true;
            this.txtOutput.BackColor = System.Drawing.SystemColors.Window;
            this.txtOutput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOutput.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtOutput.Location = new System.Drawing.Point(160, 438);
            this.txtOutput.Margin = new System.Windows.Forms.Padding(2);
            this.txtOutput.MaxLength = 0;
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(507, 32);
            this.txtOutput.TabIndex = 59;
            this.txtOutput.Visible = false;
            // 
            // tmrKeepAlive
            // 
            this.tmrKeepAlive.Interval = 10000;
            // 
            // lbl110
            // 
            this.lbl110.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.lbl110.Cursor = System.Windows.Forms.Cursors.Default;
            this.lbl110.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl110.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lbl110.Location = new System.Drawing.Point(504, 48);
            this.lbl110.Name = "lbl110";
            this.lbl110.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lbl110.Size = new System.Drawing.Size(65, 28);
            this.lbl110.TabIndex = 54;
            this.lbl110.Text = "Serial #";
            this.lbl110.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSerialNum1
            // 
            this.lblSerialNum1.BackColor = System.Drawing.Color.White;
            this.lblSerialNum1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSerialNum1.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSerialNum1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSerialNum1.ForeColor = System.Drawing.Color.Blue;
            this.lblSerialNum1.Location = new System.Drawing.Point(575, 48);
            this.lblSerialNum1.Name = "lblSerialNum1";
            this.lblSerialNum1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSerialNum1.Size = new System.Drawing.Size(321, 28);
            this.lblSerialNum1.TabIndex = 53;
            // 
            // lbl21
            // 
            this.lbl21.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.lbl21.Cursor = System.Windows.Forms.Cursors.Default;
            this.lbl21.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl21.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lbl21.Location = new System.Drawing.Point(96, 48);
            this.lbl21.Name = "lbl21";
            this.lbl21.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lbl21.Size = new System.Drawing.Size(73, 28);
            this.lbl21.TabIndex = 52;
            this.lbl21.Text = "Model #";
            this.lbl21.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblModelNum1
            // 
            this.lblModelNum1.BackColor = System.Drawing.Color.White;
            this.lblModelNum1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblModelNum1.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblModelNum1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelNum1.ForeColor = System.Drawing.Color.Blue;
            this.lblModelNum1.Location = new System.Drawing.Point(175, 48);
            this.lblModelNum1.Name = "lblModelNum1";
            this.lblModelNum1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblModelNum1.Size = new System.Drawing.Size(321, 28);
            this.lblModelNum1.TabIndex = 51;
            // 
            // ImageList1
            // 
            this.ImageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageList1.ImageStream")));
            this.ImageList1.TransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ImageList1.Images.SetKeyName(0, "");
            this.ImageList1.Images.SetKeyName(1, "");
            // 
            // lblClecoTestOutput
            // 
            this.lblClecoTestOutput.AutoSize = true;
            this.lblClecoTestOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblClecoTestOutput.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblClecoTestOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClecoTestOutput.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblClecoTestOutput.Location = new System.Drawing.Point(825, 202);
            this.lblClecoTestOutput.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClecoTestOutput.Name = "lblClecoTestOutput";
            this.lblClecoTestOutput.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblClecoTestOutput.Size = new System.Drawing.Size(162, 20);
            this.lblClecoTestOutput.TabIndex = 61;
            this.lblClecoTestOutput.Text = "lblClecoTestOutput";
            this.lblClecoTestOutput.Visible = false;
            // 
            // lblRunClecoDownData
            // 
            this.lblRunClecoDownData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblRunClecoDownData.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblRunClecoDownData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRunClecoDownData.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRunClecoDownData.Location = new System.Drawing.Point(825, 163);
            this.lblRunClecoDownData.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRunClecoDownData.Name = "lblRunClecoDownData";
            this.lblRunClecoDownData.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblRunClecoDownData.Size = new System.Drawing.Size(374, 39);
            this.lblRunClecoDownData.TabIndex = 62;
            this.lblRunClecoDownData.Visible = false;
            // 
            // lblTqUnits
            // 
            this.lblTqUnits.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTqUnits.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTqUnits.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTqUnits.ForeColor = System.Drawing.Color.Black;
            this.lblTqUnits.Location = new System.Drawing.Point(566, 209);
            this.lblTqUnits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTqUnits.Name = "lblTqUnits";
            this.lblTqUnits.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTqUnits.Size = new System.Drawing.Size(44, 17);
            this.lblTqUnits.TabIndex = 0;
            this.lblTqUnits.Text = "lblTqUnits";
            // 
            // InstructionsBox
            // 
            this.InstructionsBox.AutoSize = true;
            this.InstructionsBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.InstructionsBox.Cursor = System.Windows.Forms.Cursors.Default;
            this.InstructionsBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InstructionsBox.ForeColor = System.Drawing.Color.Blue;
            this.InstructionsBox.Location = new System.Drawing.Point(4, 192);
            this.InstructionsBox.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.InstructionsBox.Name = "InstructionsBox";
            this.InstructionsBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.InstructionsBox.Size = new System.Drawing.Size(282, 29);
            this.InstructionsBox.TabIndex = 10;
            this.InstructionsBox.Text = "Hit Start button to activate";
            // 
            // StatusBox
            // 
            this.StatusBox.AutoSize = true;
            this.StatusBox.BackColor = System.Drawing.Color.White;
            this.StatusBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.StatusBox.Cursor = System.Windows.Forms.Cursors.Default;
            this.StatusBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StatusBox.ForeColor = System.Drawing.Color.Blue;
            this.StatusBox.Location = new System.Drawing.Point(46, 104);
            this.StatusBox.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StatusBox.Size = new System.Drawing.Size(123, 31);
            this.StatusBox.TabIndex = 11;
            this.StatusBox.Text = "Not Active";
            // 
            // LastRundownPeakTorque
            // 
            this.LastRundownPeakTorque.AutoSize = true;
            this.LastRundownPeakTorque.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LastRundownPeakTorque.Cursor = System.Windows.Forms.Cursors.Default;
            this.LastRundownPeakTorque.Font = new System.Drawing.Font("Times New Roman", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastRundownPeakTorque.ForeColor = System.Drawing.Color.Black;
            this.LastRundownPeakTorque.Location = new System.Drawing.Point(597, 164);
            this.LastRundownPeakTorque.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LastRundownPeakTorque.Name = "LastRundownPeakTorque";
            this.LastRundownPeakTorque.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LastRundownPeakTorque.Size = new System.Drawing.Size(127, 65);
            this.LastRundownPeakTorque.TabIndex = 5;
            this.LastRundownPeakTorque.Text = "99.9";
            this.LastRundownPeakTorque.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LastRundownFinalAngle
            // 
            this.LastRundownFinalAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LastRundownFinalAngle.AutoSize = true;
            this.LastRundownFinalAngle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.LastRundownFinalAngle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LastRundownFinalAngle.Cursor = System.Windows.Forms.Cursors.Default;
            this.LastRundownFinalAngle.Font = new System.Drawing.Font("Times New Roman", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastRundownFinalAngle.ForeColor = System.Drawing.Color.Black;
            this.LastRundownFinalAngle.Location = new System.Drawing.Point(726, 164);
            this.LastRundownFinalAngle.Margin = new System.Windows.Forms.Padding(0);
            this.LastRundownFinalAngle.Name = "LastRundownFinalAngle";
            this.LastRundownFinalAngle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LastRundownFinalAngle.Size = new System.Drawing.Size(113, 65);
            this.LastRundownFinalAngle.TabIndex = 1;
            this.LastRundownFinalAngle.Text = "000";
            this.LastRundownFinalAngle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Label3
            // 
            this.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.Black;
            this.Label3.Location = new System.Drawing.Point(689, 139);
            this.Label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(113, 23);
            this.Label3.TabIndex = 2;
            this.Label3.Text = "Label3";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Label2
            // 
            this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.Black;
            this.Label2.Location = new System.Drawing.Point(516, 139);
            this.Label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(113, 23);
            this.Label2.TabIndex = 4;
            this.Label2.Text = "Label2";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // StepLabel
            // 
            this.StepLabel.AutoSize = true;
            this.StepLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.StepLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.StepLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StepLabel.ForeColor = System.Drawing.Color.Black;
            this.StepLabel.Location = new System.Drawing.Point(438, 183);
            this.StepLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.StepLabel.Name = "StepLabel";
            this.StepLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StepLabel.Size = new System.Drawing.Size(66, 15);
            this.StepLabel.TabIndex = 9;
            this.StepLabel.Text = "StepLabel";
            this.StepLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // FastLabel
            // 
            this.FastLabel.AutoSize = true;
            this.FastLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.FastLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.FastLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FastLabel.ForeColor = System.Drawing.Color.Black;
            this.FastLabel.Location = new System.Drawing.Point(438, 207);
            this.FastLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.FastLabel.Name = "FastLabel";
            this.FastLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.FastLabel.Size = new System.Drawing.Size(64, 15);
            this.FastLabel.TabIndex = 8;
            this.FastLabel.Text = "FastLabel";
            this.FastLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LastRundownStep
            // 
            this.LastRundownStep.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LastRundownStep.Cursor = System.Windows.Forms.Cursors.Default;
            this.LastRundownStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastRundownStep.ForeColor = System.Drawing.Color.Black;
            this.LastRundownStep.Location = new System.Drawing.Point(461, 177);
            this.LastRundownStep.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LastRundownStep.Name = "LastRundownStep";
            this.LastRundownStep.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LastRundownStep.Size = new System.Drawing.Size(49, 23);
            this.LastRundownStep.TabIndex = 7;
            this.LastRundownStep.Text = "LastRundownStep";
            this.LastRundownStep.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LastRundownFast
            // 
            this.LastRundownFast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.LastRundownFast.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LastRundownFast.Cursor = System.Windows.Forms.Cursors.Default;
            this.LastRundownFast.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastRundownFast.ForeColor = System.Drawing.Color.Black;
            this.LastRundownFast.Location = new System.Drawing.Point(461, 202);
            this.LastRundownFast.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LastRundownFast.Name = "LastRundownFast";
            this.LastRundownFast.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LastRundownFast.Size = new System.Drawing.Size(49, 23);
            this.LastRundownFast.TabIndex = 6;
            this.LastRundownFast.Text = "LastRundownFast";
            this.LastRundownFast.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LastRundownStatusFrame
            // 
            this.LastRundownStatusFrame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.LastRundownStatusFrame.Cursor = System.Windows.Forms.Cursors.Default;
            this.LastRundownStatusFrame.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastRundownStatusFrame.ForeColor = System.Drawing.Color.Black;
            this.LastRundownStatusFrame.Location = new System.Drawing.Point(427, 135);
            this.LastRundownStatusFrame.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LastRundownStatusFrame.Name = "LastRundownStatusFrame";
            this.LastRundownStatusFrame.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LastRundownStatusFrame.Size = new System.Drawing.Size(394, 99);
            this.LastRundownStatusFrame.TabIndex = 3;
            this.LastRundownStatusFrame.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // StepTableGrid
            // 
            this.StepTableGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.StepTableGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.LemonChiffon;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.StepTableGrid.DefaultCellStyle = dataGridViewCellStyle5;
            this.StepTableGrid.Location = new System.Drawing.Point(0, 236);
            this.StepTableGrid.Margin = new System.Windows.Forms.Padding(2);
            this.StepTableGrid.Name = "StepTableGrid";
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.StepTableGrid.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.StepTableGrid.RowTemplate.Height = 40;
            this.StepTableGrid.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.StepTableGrid.Size = new System.Drawing.Size(676, 560);
            this.StepTableGrid.TabIndex = 67;
            this.StepTableGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StepTableGrid_CellClick);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.LemonChiffon;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.Location = new System.Drawing.Point(680, 236);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Transparent;
            this.dataGridView1.RowTemplate.Height = 60;
            this.dataGridView1.Size = new System.Drawing.Size(530, 560);
            this.dataGridView1.TabIndex = 70;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(87, 10);
            this.Label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(148, 20);
            this.Label1.TabIndex = 71;
            this.Label1.Text = "Property Number:";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cboBuildNames
            // 
            this.cboBuildNames.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuildNames.FormattingEnabled = true;
            this.cboBuildNames.Location = new System.Drawing.Point(240, 7);
            this.cboBuildNames.Name = "cboBuildNames";
            this.cboBuildNames.Size = new System.Drawing.Size(217, 28);
            this.cboBuildNames.TabIndex = 73;
            this.cboBuildNames.Text = "cboBuildNames";
            this.cboBuildNames.SelectedIndexChanged += new System.EventHandler(this.cboBuildNames_SelectedIndexChanged);
            this.cboBuildNames.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboBuildNames_KeyDown);
            this.cboBuildNames.Leave += new System.EventHandler(this.cboBuildNames_Leave);
            this.cboBuildNames.Validating += new System.ComponentModel.CancelEventHandler(this.cboBuildNames_Validating);
            this.cboBuildNames.Validated += new System.EventHandler(this.cboBuildNames_Validated);
            // 
            // cboSequences
            // 
            this.cboSequences.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSequences.FormattingEnabled = true;
            this.cboSequences.Location = new System.Drawing.Point(173, 36);
            this.cboSequences.Name = "cboSequences";
            this.cboSequences.Size = new System.Drawing.Size(284, 28);
            this.cboSequences.TabIndex = 74;
            this.cboSequences.Text = "cboSequences";
            this.cboSequences.SelectedIndexChanged += new System.EventHandler(this.cboSequences_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(87, 39);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 75;
            this.label4.Text = "Program:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(89, 67);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label5.Size = new System.Drawing.Size(153, 20);
            this.label5.TabIndex = 76;
            this.label5.Text = "Assembly Station:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cboStations
            // 
            this.cboStations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStations.FormattingEnabled = true;
            this.cboStations.Location = new System.Drawing.Point(240, 64);
            this.cboStations.Name = "cboStations";
            this.cboStations.Size = new System.Drawing.Size(216, 28);
            this.cboStations.TabIndex = 77;
            this.cboStations.Text = "cboStations";
            this.cboStations.SelectedIndexChanged += new System.EventHandler(this.cboStations_SelectedIndexChanged);
            // 
            // SeqRunningIndicator
            // 
            this.SeqRunningIndicator.BackColor = System.Drawing.Color.Red;
            this.SeqRunningIndicator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SeqRunningIndicator.ForeColor = System.Drawing.Color.Black;
            this.SeqRunningIndicator.Location = new System.Drawing.Point(11, 104);
            this.SeqRunningIndicator.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SeqRunningIndicator.Name = "SeqRunningIndicator";
            this.SeqRunningIndicator.Size = new System.Drawing.Size(31, 36);
            this.SeqRunningIndicator.TabIndex = 78;
            this.SeqRunningIndicator.Text = "SeqRunningIndicator";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView2.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.dataGridView2.CausesValidation = false;
            this.dataGridView2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.ColumnHeadersVisible = false;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Status,
            this.IPAddress});
            this.dataGridView2.Location = new System.Drawing.Point(516, 3);
            this.dataGridView2.MultiSelect = false;
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(138, 91);
            this.dataGridView2.TabIndex = 80;
            // 
            // Status
            // 
            this.Status.HeaderText = "";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.Width = 5;
            // 
            // IPAddress
            // 
            this.IPAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.IPAddress.HeaderText = "";
            this.IPAddress.Name = "IPAddress";
            this.IPAddress.ReadOnly = true;
            this.IPAddress.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.IPAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.IPAddress.Width = 5;
            // 
            // lblTAY
            // 
            this.lblTAY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTAY.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTAY.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTAY.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTAY.Location = new System.Drawing.Point(46, 135);
            this.lblTAY.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTAY.Name = "lblTAY";
            this.lblTAY.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTAY.Size = new System.Drawing.Size(110, 18);
            this.lblTAY.TabIndex = 81;
            this.lblTAY.Text = "TAY";
            this.lblTAY.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblTAY.Visible = false;
            // 
            // frmRunSeq
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1221, 523);
            this.ControlBox = false;
            this.Controls.Add(this.lblTAY);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this._cmdToolBarBtn_14);
            this.Controls.Add(this.SeqRunningIndicator);
            this.Controls.Add(this.cboStations);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboSequences);
            this.Controls.Add(this.cboBuildNames);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.StepTableGrid);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this._cmdToolBarBtn_9);
            this.Controls.Add(this._cmdToolBarBtn_10);
            this.Controls.Add(this._cmdToolBarBtn_12);
            this.Controls.Add(this._cmdToolBarBtn_0);
            this.Controls.Add(this._cmdToolBarBtn_4);
            this.Controls.Add(this.lblClecoTestOutput);
            this.Controls.Add(this.lblRunClecoDownData);
            this.Controls.Add(this.lblTqUnits);
            this.Controls.Add(this.InstructionsBox);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.LastRundownPeakTorque);
            this.Controls.Add(this.LastRundownFinalAngle);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.StepLabel);
            this.Controls.Add(this.FastLabel);
            this.Controls.Add(this.LastRundownStep);
            this.Controls.Add(this.LastRundownFast);
            this.Controls.Add(this.LastRundownStatusFrame);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Location = new System.Drawing.Point(3, 22);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRunSeq";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Build";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRunSeq_FormClosed);
            this.Load += new System.EventHandler(this.frmRunSeq_Load);
            this.Shown += new System.EventHandler(this.frmRunSeq_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.StepTableGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}       

       
		#endregion

        //private Label lbl111;
        private DataGridView StepTableGrid;
        private DataGridView dataGridView1;
        public Label Label1;
        private ComboBox cboBuildNames;
        private ComboBox cboSequences;
        public Label label4;
        public Label label5;
        private ComboBox cboStations;
        public Label SeqRunningIndicator;
        public Button _cmdToolBarBtn_14;
        private DataGridView dataGridView2;
        private DataGridViewImageColumn Status;
        private DataGridViewTextBoxColumn IPAddress;
        public Label lblTAY;

        //private Button cmdSockOK;
    }
}
