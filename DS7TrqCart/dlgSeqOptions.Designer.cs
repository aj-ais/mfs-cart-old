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
	partial class dlgSeqOptions
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public dlgSeqOptions() : base()
		{
			Load += dlgSeqOptions_Load;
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
		private System.Windows.Forms.CheckBox withEventsField_chkAltRundownAudit1;
		public System.Windows.Forms.CheckBox chkAltRundownAudit1 {
			get { return withEventsField_chkAltRundownAudit1; }
			set {
				if (withEventsField_chkAltRundownAudit1 != null) {
					withEventsField_chkAltRundownAudit1.CheckStateChanged -= chkAltRundownAudit1_CheckStateChanged;
				}
				withEventsField_chkAltRundownAudit1 = value;
				if (withEventsField_chkAltRundownAudit1 != null) {
					withEventsField_chkAltRundownAudit1.CheckStateChanged += chkAltRundownAudit1_CheckStateChanged;
				}
			}
        }
		public System.Windows.Forms.RadioButton _optRerunOption_1;
		public System.Windows.Forms.RadioButton _optRerunOption_0;
		private System.Windows.Forms.CheckBox withEventsField_chkAutoRerun1;
		public System.Windows.Forms.CheckBox chkAutoRerun1 {
			get { return withEventsField_chkAutoRerun1; }
			set {
				if (withEventsField_chkAutoRerun1 != null) {
					withEventsField_chkAutoRerun1.CheckStateChanged -= chkAutoRerun1_CheckStateChanged;
				}
				withEventsField_chkAutoRerun1 = value;
				if (withEventsField_chkAutoRerun1 != null) {
					withEventsField_chkAutoRerun1.CheckStateChanged += chkAutoRerun1_CheckStateChanged;
				}
			}
		}
		private System.Windows.Forms.CheckBox withEventsField_chkAllowReruns1;
		public System.Windows.Forms.CheckBox chkAllowReruns1 {
			get { return withEventsField_chkAllowReruns1; }
			set {
				if (withEventsField_chkAllowReruns1 != null) {
					withEventsField_chkAllowReruns1.CheckStateChanged -= chkAllowReruns1_CheckStateChanged;
				}
				withEventsField_chkAllowReruns1 = value;
				if (withEventsField_chkAllowReruns1 != null) {
					withEventsField_chkAllowReruns1.CheckStateChanged += chkAllowReruns1_CheckStateChanged;
				}
			}
		}
		public System.Windows.Forms.CheckBox _chkSeqOpt_0;
		public System.Windows.Forms.GroupBox Frame2;
		private System.Windows.Forms.ComboBox withEventsField_cboCollectGraphs1;
		public System.Windows.Forms.ComboBox cboCollectGraphs1 {
			get { return withEventsField_cboCollectGraphs1; }
			set {
				if (withEventsField_cboCollectGraphs1 != null) {
					withEventsField_cboCollectGraphs1.SelectedIndexChanged -= cboCollectGraphs1_SelectedIndexChanged;
				}
				withEventsField_cboCollectGraphs1 = value;
				if (withEventsField_cboCollectGraphs1 != null) {
					withEventsField_cboCollectGraphs1.SelectedIndexChanged += cboCollectGraphs1_SelectedIndexChanged;
				}
			}
		}
		public System.Windows.Forms.GroupBox Frame1;
		private System.Windows.Forms.Button withEventsField_cmdApply1;
		public System.Windows.Forms.Button cmdApply1 {
			get { return withEventsField_cmdApply1; }
			set {
				if (withEventsField_cmdApply1 != null) {
					withEventsField_cmdApply1.Click -= cmdApply1_Click;
				}
				withEventsField_cmdApply1 = value;
				if (withEventsField_cmdApply1 != null) {
					withEventsField_cmdApply1.Click += cmdApply1_Click;
				}
			}
		}
		private System.Windows.Forms.Button withEventsField_cmdDone1;
		public System.Windows.Forms.Button cmdDone1 {
			get { return withEventsField_cmdDone1; }
			set {
				if (withEventsField_cmdDone1 != null) {
					withEventsField_cmdDone1.Click -= cmdDone1_Click;
				}
				withEventsField_cmdDone1 = value;
				if (withEventsField_cmdDone1 != null) {
					withEventsField_cmdDone1.Click += cmdDone1_Click;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray withEventsField_AuditMethodOption;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray AuditMethodOption {
			get { return withEventsField_AuditMethodOption; }
			set {
				if (withEventsField_AuditMethodOption != null) {
					withEventsField_AuditMethodOption.CheckedChanged -= AuditMethodOption_CheckedChanged;
				}
				withEventsField_AuditMethodOption = value;
				if (withEventsField_AuditMethodOption != null) {
					withEventsField_AuditMethodOption.CheckedChanged += AuditMethodOption_CheckedChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray withEventsField_AuditOption;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray AuditOption {
			get { return withEventsField_AuditOption; }
			set {
				if (withEventsField_AuditOption != null) {
					withEventsField_AuditOption.CheckedChanged -= AuditOption_CheckedChanged;
				}
				withEventsField_AuditOption = value;
				if (withEventsField_AuditOption != null) {
					withEventsField_AuditOption.CheckedChanged += AuditOption_CheckedChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray withEventsField_chkSeqOpt;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkSeqOpt {
			get { return withEventsField_chkSeqOpt; }
			set {
				if (withEventsField_chkSeqOpt != null) {
					withEventsField_chkSeqOpt.CheckStateChanged -= chkSeqOpt_CheckStateChanged;
				}
				withEventsField_chkSeqOpt = value;
				if (withEventsField_chkSeqOpt != null) {
					withEventsField_chkSeqOpt.CheckStateChanged += chkSeqOpt_CheckStateChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray withEventsField_optRerunOption;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optRerunOption {
			get { return withEventsField_optRerunOption; }
			set {
				if (withEventsField_optRerunOption != null) {
					withEventsField_optRerunOption.CheckedChanged -= optRerunOption_CheckedChanged;
				}
				withEventsField_optRerunOption = value;
				if (withEventsField_optRerunOption != null) {
					withEventsField_optRerunOption.CheckedChanged += optRerunOption_CheckedChanged;
				}
			}
		}
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dlgSeqOptions));
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Frame2 = new System.Windows.Forms.GroupBox();
            this.chkAutoRerun11 = new System.Windows.Forms.CheckBox();
            this.chkAllowReruns11 = new System.Windows.Forms.CheckBox();
            this._optRerunOption_1 = new System.Windows.Forms.RadioButton();
            this._optRerunOption_0 = new System.Windows.Forms.RadioButton();
            this._chkSeqOpt_0 = new System.Windows.Forms.CheckBox();
            this._chkSeqOpt_6 = new System.Windows.Forms.CheckBox();
            this.Frame1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.IPAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TheOptions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.xCoreAddressBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cmdApply11 = new System.Windows.Forms.Button();
            this.cmdDone11 = new System.Windows.Forms.Button();
            this.xCoreAddressBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.txtCartName = new System.Windows.Forms.TextBox();
            this.labelCartName = new System.Windows.Forms.Label();
            this.Frame2.SuspendLayout();
            this.Frame1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xCoreAddressBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xCoreAddressBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // Frame2
            // 
            this.Frame2.BackColor = System.Drawing.SystemColors.Control;
            this.Frame2.Controls.Add(this.chkAutoRerun11);
            this.Frame2.Controls.Add(this.chkAllowReruns11);
            this.Frame2.Controls.Add(this._optRerunOption_1);
            this.Frame2.Controls.Add(this._optRerunOption_0);
            this.Frame2.Controls.Add(this._chkSeqOpt_0);
            this.Frame2.Controls.Add(this._chkSeqOpt_6);
            this.Frame2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame2.Location = new System.Drawing.Point(8, 8);
            this.Frame2.Name = "Frame2";
            this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame2.Size = new System.Drawing.Size(585, 199);
            this.Frame2.TabIndex = 8;
            this.Frame2.TabStop = false;
            // 
            // chkAutoRerun11
            // 
            this.chkAutoRerun11.BackColor = System.Drawing.SystemColors.Control;
            this.chkAutoRerun11.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkAutoRerun11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkAutoRerun11.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkAutoRerun11.Location = new System.Drawing.Point(260, 54);
            this.chkAutoRerun11.Name = "chkAutoRerun11";
            this.chkAutoRerun11.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkAutoRerun11.Size = new System.Drawing.Size(235, 29);
            this.chkAutoRerun11.TabIndex = 32;
            this.chkAutoRerun11.Text = "Auto Rerun";
            this.chkAutoRerun11.UseVisualStyleBackColor = false;
            this.chkAutoRerun11.CheckStateChanged += new System.EventHandler(this.chkAutoRerun1_CheckStateChanged);
            // 
            // chkAllowReruns11
            // 
            this.chkAllowReruns11.BackColor = System.Drawing.SystemColors.Control;
            this.chkAllowReruns11.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkAllowReruns11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chkAllowReruns11.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkAllowReruns11.Location = new System.Drawing.Point(260, 19);
            this.chkAllowReruns11.Name = "chkAllowReruns11";
            this.chkAllowReruns11.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkAllowReruns11.Size = new System.Drawing.Size(235, 29);
            this.chkAllowReruns11.TabIndex = 31;
            this.chkAllowReruns11.Text = "Allow Reruns";
            this.chkAllowReruns11.UseVisualStyleBackColor = false;
            this.chkAllowReruns11.CheckStateChanged += new System.EventHandler(this.chkAllowReruns1_CheckStateChanged);
            // 
            // _optRerunOption_1
            // 
            this._optRerunOption_1.BackColor = System.Drawing.SystemColors.Control;
            this._optRerunOption_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._optRerunOption_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._optRerunOption_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this._optRerunOption_1.Location = new System.Drawing.Point(260, 130);
            this._optRerunOption_1.Name = "_optRerunOption_1";
            this._optRerunOption_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optRerunOption_1.Size = new System.Drawing.Size(317, 47);
            this._optRerunOption_1.TabIndex = 30;
            this._optRerunOption_1.TabStop = true;
            this._optRerunOption_1.Text = "Rerun button reruns all in step";
            this._optRerunOption_1.UseVisualStyleBackColor = false;
            this._optRerunOption_1.CheckedChanged += new System.EventHandler(this.optRerunOption_CheckedChanged);
            // 
            // _optRerunOption_0
            // 
            this._optRerunOption_0.BackColor = System.Drawing.SystemColors.Control;
            this._optRerunOption_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._optRerunOption_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._optRerunOption_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._optRerunOption_0.Location = new System.Drawing.Point(260, 91);
            this._optRerunOption_0.Name = "_optRerunOption_0";
            this._optRerunOption_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optRerunOption_0.Size = new System.Drawing.Size(319, 45);
            this._optRerunOption_0.TabIndex = 29;
            this._optRerunOption_0.TabStop = true;
            this._optRerunOption_0.Text = "Rerun button reruns 1 fastener";
            this._optRerunOption_0.UseVisualStyleBackColor = false;
            this._optRerunOption_0.CheckedChanged += new System.EventHandler(this.optRerunOption_CheckedChanged);
            // 
            // _chkSeqOpt_0
            // 
            this._chkSeqOpt_0.BackColor = System.Drawing.SystemColors.Control;
            this._chkSeqOpt_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkSeqOpt_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkSeqOpt_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkSeqOpt_0.Location = new System.Drawing.Point(8, 18);
            this._chkSeqOpt_0.Name = "_chkSeqOpt_0";
            this._chkSeqOpt_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkSeqOpt_0.Size = new System.Drawing.Size(235, 29);
            this._chkSeqOpt_0.TabIndex = 1;
            this._chkSeqOpt_0.Text = "Auto Step";
            this._chkSeqOpt_0.UseVisualStyleBackColor = false;
            this._chkSeqOpt_0.CheckStateChanged += new System.EventHandler(this.chkSeqOpt_CheckStateChanged);
            // 
            // _chkSeqOpt_6
            // 
            this._chkSeqOpt_6.BackColor = System.Drawing.SystemColors.Control;
            this._chkSeqOpt_6.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkSeqOpt_6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkSeqOpt_6.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkSeqOpt_6.Location = new System.Drawing.Point(8, 50);
            this._chkSeqOpt_6.Name = "_chkSeqOpt_6";
            this._chkSeqOpt_6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkSeqOpt_6.Size = new System.Drawing.Size(235, 29);
            this._chkSeqOpt_6.TabIndex = 10;
            this._chkSeqOpt_6.Text = "Multiple Tools Select";
            this._chkSeqOpt_6.UseVisualStyleBackColor = false;
            this._chkSeqOpt_6.CheckStateChanged += new System.EventHandler(this.chkSeqOpt_CheckStateChanged);
            // 
            // Frame1
            // 
            this.Frame1.BackColor = System.Drawing.SystemColors.Control;
            this.Frame1.Controls.Add(this.label2);
            this.Frame1.Controls.Add(this.dataGridView2);
            this.Frame1.Controls.Add(this.label1);
            this.Frame1.Controls.Add(this.dataGridView1);
            this.Frame1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame1.Location = new System.Drawing.Point(8, 224);
            this.Frame1.Name = "Frame1";
            this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame1.Size = new System.Drawing.Size(585, 280);
            this.Frame1.TabIndex = 3;
            this.Frame1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(334, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "OP Controllers";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dataGridView2.Location = new System.Drawing.Point(338, 47);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(235, 150);
            this.dataGridView2.TabIndex = 2;
            this.dataGridView2.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellEndEdit);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "IP Address";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Port (Optional, 4545 def.)";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "ATG Controllers";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IPAddress,
            this.TheOptions});
            this.dataGridView1.Location = new System.Drawing.Point(8, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(235, 150);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            // 
            // IPAddress
            // 
            this.IPAddress.HeaderText = "IP Address";
            this.IPAddress.Name = "IPAddress";
            // 
            // TheOptions
            // 
            this.TheOptions.HeaderText = "Options";
            this.TheOptions.Name = "TheOptions";
            // 
            // xCoreAddressBindingSource
            // 
            this.xCoreAddressBindingSource.DataSource = typeof(DS7Cart.CartConfig.XCoreAddress);
            // 
            // cmdApply11
            // 
            this.cmdApply11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdApply11.Location = new System.Drawing.Point(377, 575);
            this.cmdApply11.Name = "cmdApply11";
            this.cmdApply11.Size = new System.Drawing.Size(83, 36);
            this.cmdApply11.TabIndex = 16;
            this.cmdApply11.Text = "Apply";
            this.cmdApply11.UseVisualStyleBackColor = true;
            this.cmdApply11.Click += new System.EventHandler(this.cmdApply1_Click);
            // 
            // cmdDone11
            // 
            this.cmdDone11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDone11.Location = new System.Drawing.Point(504, 575);
            this.cmdDone11.Name = "cmdDone11";
            this.cmdDone11.Size = new System.Drawing.Size(83, 36);
            this.cmdDone11.TabIndex = 17;
            this.cmdDone11.Text = "Done";
            this.cmdDone11.UseVisualStyleBackColor = true;
            this.cmdDone11.Click += new System.EventHandler(this.cmdDone1_Click);
            // 
            // xCoreAddressBindingSource1
            // 
            this.xCoreAddressBindingSource1.DataSource = typeof(DS7Cart.CartConfig.XCoreAddress);
            // 
            // txtCartName
            // 
            this.txtCartName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCartName.Location = new System.Drawing.Point(18, 575);
            this.txtCartName.Name = "txtCartName";
            this.txtCartName.Size = new System.Drawing.Size(233, 26);
            this.txtCartName.TabIndex = 18;
            this.txtCartName.TextChanged += new System.EventHandler(this.txtCartName_TextChanged);
            // 
            // labelCartName
            // 
            this.labelCartName.AutoSize = true;
            this.labelCartName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCartName.Location = new System.Drawing.Point(14, 552);
            this.labelCartName.Name = "labelCartName";
            this.labelCartName.Size = new System.Drawing.Size(96, 20);
            this.labelCartName.TabIndex = 19;
            this.labelCartName.Text = "Cart\'s Name";
            // 
            // dlgSeqOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(593, 632);
            this.Controls.Add(this.labelCartName);
            this.Controls.Add(this.txtCartName);
            this.Controls.Add(this.cmdDone11);
            this.Controls.Add(this.cmdApply11);
            this.Controls.Add(this.Frame2);
            this.Controls.Add(this.Frame1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(242, 67);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgSeqOptions";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sequence Options";
            this.Frame2.ResumeLayout(false);
            this.Frame1.ResumeLayout(false);
            this.Frame1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xCoreAddressBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xCoreAddressBindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

        public CheckBox chkAutoRerun11;
        public CheckBox chkAllowReruns11;
        private Button cmdApply11;
        private Button cmdDone11;
        public CheckBox _chkSeqOpt_6;
        private BindingSource xCoreAddressBindingSource;
        private DataGridView dataGridView1;
        private BindingSource xCoreAddressBindingSource1;
        private Label label1;
        private DataGridViewTextBoxColumn IPAddress;
        private DataGridViewTextBoxColumn TheOptions;
        private Label label2;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private TextBox txtCartName;
        private Label labelCartName;
        //private TextBox txtDelayBetRunDwns;
    }
}
