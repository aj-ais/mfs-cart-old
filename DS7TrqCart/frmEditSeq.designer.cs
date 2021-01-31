namespace DS7Cart
{
    partial class frmEditSeq
    {
        public frmEditSeq()
        {
            Activated += frmEditSeq_Activated;
            InitializeComponent();
        }
        private System.Windows.Forms.ToolTip toolTip1;
        public System.Windows.Forms.Button cmdPaste;
        public System.Windows.Forms.Button cmdDelete;
        public System.Windows.Forms.Button cmdCopy;
        public System.Windows.Forms.Button cmdInsert;
        public System.Windows.Forms.Button cmdCut;
        public System.Windows.Forms.Button cmdAdd;
        public System.Windows.Forms.Button cmdReset;
        public System.Windows.Forms.Label dlgCommonDialog;
        public System.Windows.Forms.Button cmdApply;
        public System.Windows.Forms.Button cmdDone;
        public System.Windows.Forms.Label MiscDataCtl;
        public System.Windows.Forms.Label Line5;
        public System.Windows.Forms.Label Line1;
        public Microsoft.VisualBasic.Compatibility.VB6.ADODC SequencesCtl;//Added by- Govardhan
        public Microsoft.VisualBasic.Compatibility.VB6.ADODC StepsCtl;//Added by- Govardhan
        public Microsoft.VisualBasic.Compatibility.VB6.ADODC FasteningOpsCtl;//Added by- Govardhan
        public System.Windows.Forms.OpenFileDialog dlgCommonDialogOpen;//Added by- Govardhan
        public Microsoft.VisualBasic.Compatibility.VB6.ADODC PrintStepsCtl;//Added by- Govardhan
        private Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray TxtBox;//Added by- Govardhan

        public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCurrStepNum;
        public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optDevNum;
        public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCategoryLabel;
        public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCategoryValue;
        protected override void Dispose( bool disposing )
        {
            if( disposing )
            {
                if(components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose( disposing);
        }

#region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditSeq));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.TxtBox = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(this.components);
            this.lblCurrStepNum = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(this.components);
            this.optDevNum = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(this.components);
            this.lblCategoryLabel = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(this.components);
            this.lblCategoryValue = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(this.components);
            this.cmdPaste = new System.Windows.Forms.Button();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdCopy = new System.Windows.Forms.Button();
            this.cmdInsert = new System.Windows.Forms.Button();
            this.cmdCut = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.cmdReset = new System.Windows.Forms.Button();
            this.dlgCommonDialog = new System.Windows.Forms.Label();
            this.cmdApply = new System.Windows.Forms.Button();
            this.cmdDone = new System.Windows.Forms.Button();
            this.MiscDataCtl = new System.Windows.Forms.Label();
            this.Line5 = new System.Windows.Forms.Label();
            this.Line1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmdNewEditSeq = new System.Windows.Forms.Button();
            this.lblCategoryValue_0 = new System.Windows.Forms.TextBox();
            this.Frame1 = new System.Windows.Forms.GroupBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.lblCategoryLabel_4 = new System.Windows.Forms.Label();
            this.lblCategoryLabel_3 = new System.Windows.Forms.Label();
            this.lblCategoryLabel_2 = new System.Windows.Forms.Label();
            this.lblCategoryLabel_1 = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.TextBox();
            this.lblCategoryValue_3 = new System.Windows.Forms.TextBox();
            this.lblCategoryValue_1 = new System.Windows.Forms.TextBox();
            this.lblCategoryValue_2 = new System.Windows.Forms.TextBox();
            this.PrintStepsCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
            this.FasteningOpsCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
            this.SequencesCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
            this.StepsCtl = new Microsoft.VisualBasic.Compatibility.VB6.ADODC();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.label12 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.TxtBox_43 = new System.Windows.Forms.TextBox();
            this.TxtBox_23 = new System.Windows.Forms.TextBox();
            this.TxtBox_26 = new System.Windows.Forms.TextBox();
            this.TxtBox_24 = new System.Windows.Forms.TextBox();
            this.TxtBox_25 = new System.Windows.Forms.TextBox();
            this.TxtBox_18 = new System.Windows.Forms.TextBox();
            this.TxtBox_17 = new System.Windows.Forms.TextBox();
            this.TxtBox_16 = new System.Windows.Forms.TextBox();
            this.TxtBox_15 = new System.Windows.Forms.TextBox();
            this.TxtBox_14 = new System.Windows.Forms.TextBox();
            this.TxtBox_13 = new System.Windows.Forms.TextBox();
            this.TxtBox_11 = new System.Windows.Forms.TextBox();
            this.TxtBox_12 = new System.Windows.Forms.TextBox();
            this.TxtBox_4 = new System.Windows.Forms.TextBox();
            this.TxtBox_3 = new System.Windows.Forms.TextBox();
            this.TxtBox_2 = new System.Windows.Forms.TextBox();
            this.TxtBox_1 = new System.Windows.Forms.TextBox();
            this.TxtBox_0 = new System.Windows.Forms.TextBox();
            this.cboUnitsList = new System.Windows.Forms.ComboBox();
            this.chkCCW = new System.Windows.Forms.CheckBox();
            this.chkAngleEna = new System.Windows.Forms.CheckBox();
            this.Label29 = new System.Windows.Forms.Label();
            this.Label45 = new System.Windows.Forms.Label();
            this.lblTargetAng = new System.Windows.Forms.Label();
            this.lblHighAngLim = new System.Windows.Forms.Label();
            this.lblLowAngLim = new System.Windows.Forms.Label();
            this.Label35 = new System.Windows.Forms.Label();
            this.lblCurrStepNum_0 = new System.Windows.Forms.Label();
            this.Label32 = new System.Windows.Forms.Label();
            this.Label31 = new System.Windows.Forms.Label();
            this.Label30 = new System.Windows.Forms.Label();
            this.Label28 = new System.Windows.Forms.Label();
            this.Label27 = new System.Windows.Forms.Label();
            this.Label26 = new System.Windows.Forms.Label();
            this.Label25 = new System.Windows.Forms.Label();
            this.Label24 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.lblMachId = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tabEditSeqSteps = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.TxtBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCurrStepNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.optDevNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCategoryLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCategoryValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.Frame1.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabEditSeqSteps.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmdPaste
            // 
            this.cmdPaste.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPaste.Location = new System.Drawing.Point(192, 144);
            this.cmdPaste.Name = "cmdPaste";
            this.cmdPaste.Size = new System.Drawing.Size(81, 33);
            this.cmdPaste.TabIndex = 36;
            this.cmdPaste.TabStop = false;
            this.cmdPaste.Text = "&Paste";
            this.cmdPaste.Click += new System.EventHandler(this.cmdPaste_Click);
            // 
            // cmdDelete
            // 
            this.cmdDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDelete.Location = new System.Drawing.Point(192, 104);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(81, 33);
            this.cmdDelete.TabIndex = 35;
            this.cmdDelete.TabStop = false;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdCopy
            // 
            this.cmdCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCopy.Location = new System.Drawing.Point(104, 144);
            this.cmdCopy.Name = "cmdCopy";
            this.cmdCopy.Size = new System.Drawing.Size(81, 33);
            this.cmdCopy.TabIndex = 34;
            this.cmdCopy.TabStop = false;
            this.cmdCopy.Text = "&Copy";
            this.cmdCopy.Click += new System.EventHandler(this.cmdCopy_Click);
            // 
            // cmdInsert
            // 
            this.cmdInsert.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdInsert.Location = new System.Drawing.Point(104, 104);
            this.cmdInsert.Name = "cmdInsert";
            this.cmdInsert.Size = new System.Drawing.Size(81, 33);
            this.cmdInsert.TabIndex = 33;
            this.cmdInsert.TabStop = false;
            this.cmdInsert.Text = "&Insert";
            this.cmdInsert.Click += new System.EventHandler(this.cmdInsert_Click);
            // 
            // cmdCut
            // 
            this.cmdCut.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCut.Location = new System.Drawing.Point(16, 144);
            this.cmdCut.Name = "cmdCut";
            this.cmdCut.Size = new System.Drawing.Size(81, 33);
            this.cmdCut.TabIndex = 32;
            this.cmdCut.TabStop = false;
            this.cmdCut.Text = "Cu&t";
            this.cmdCut.Click += new System.EventHandler(this.cmdCut_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAdd.Location = new System.Drawing.Point(16, 104);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(81, 33);
            this.cmdAdd.TabIndex = 31;
            this.cmdAdd.TabStop = false;
            this.cmdAdd.Text = "&Add";
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // cmdReset
            // 
            this.cmdReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdReset.Location = new System.Drawing.Point(280, 144);
            this.cmdReset.Name = "cmdReset";
            this.cmdReset.Size = new System.Drawing.Size(81, 33);
            this.cmdReset.TabIndex = 29;
            this.cmdReset.TabStop = false;
            this.cmdReset.Text = "&Restore";
            this.cmdReset.Click += new System.EventHandler(this.cmdReset_Click);
            // 
            // dlgCommonDialog
            // 
            this.dlgCommonDialog.BackColor = System.Drawing.SystemColors.Window;
            this.dlgCommonDialog.Location = new System.Drawing.Point(619, 664);
            this.dlgCommonDialog.Name = "dlgCommonDialog";
            this.dlgCommonDialog.Size = new System.Drawing.Size(0, 0);
            this.dlgCommonDialog.TabIndex = 149;
            // 
            // cmdApply
            // 
            this.cmdApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdApply.Location = new System.Drawing.Point(832, 664);
            this.cmdApply.Name = "cmdApply";
            this.cmdApply.Size = new System.Drawing.Size(81, 33);
            this.cmdApply.TabIndex = 28;
            this.cmdApply.TabStop = false;
            this.cmdApply.Text = "Appl&y";
            this.cmdApply.Click += new System.EventHandler(this.cmdApply_Click);
            // 
            // cmdDone
            // 
            this.cmdDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDone.Location = new System.Drawing.Point(920, 664);
            this.cmdDone.Name = "cmdDone";
            this.cmdDone.Size = new System.Drawing.Size(81, 33);
            this.cmdDone.TabIndex = 17;
            this.cmdDone.TabStop = false;
            this.cmdDone.Text = "Don&e";
            this.cmdDone.Click += new System.EventHandler(this.cmdDone_Click);
            // 
            // MiscDataCtl
            // 
            this.MiscDataCtl.BackColor = System.Drawing.SystemColors.Window;
            this.MiscDataCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MiscDataCtl.ForeColor = System.Drawing.SystemColors.WindowText;
            this.MiscDataCtl.Location = new System.Drawing.Point(104, 552);
            this.MiscDataCtl.Name = "MiscDataCtl";
            this.MiscDataCtl.Size = new System.Drawing.Size(169, 25);
            this.MiscDataCtl.TabIndex = 150;
            this.MiscDataCtl.Text = "MiscDataCtl";
            this.MiscDataCtl.Visible = false;
            // 
            // Line5
            // 
            this.Line5.Location = new System.Drawing.Point(0, 0);
            this.Line5.Name = "Line5";
            this.Line5.Size = new System.Drawing.Size(0, 0);
            this.Line5.TabIndex = 0;
            // 
            // Line1
            // 
            this.Line1.Location = new System.Drawing.Point(0, 0);
            this.Line1.Name = "Line1";
            this.Line1.Size = new System.Drawing.Size(0, 0);
            this.Line1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridView1.Location = new System.Drawing.Point(8, 183);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(370, 514);
            this.dataGridView1.TabIndex = 153;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // cmdNewEditSeq
            // 
            this.cmdNewEditSeq.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNewEditSeq.Location = new System.Drawing.Point(824, 28);
            this.cmdNewEditSeq.Name = "cmdNewEditSeq";
            this.cmdNewEditSeq.Size = new System.Drawing.Size(81, 33);
            this.cmdNewEditSeq.TabIndex = 15;
            this.cmdNewEditSeq.TabStop = false;
            this.cmdNewEditSeq.Text = "Re&set";
            this.cmdNewEditSeq.Click += new System.EventHandler(this.cmdNewEditSeq_Click);
            // 
            // lblCategoryValue_0
            // 
            this.lblCategoryValue_0.Location = new System.Drawing.Point(17, 41);
            this.lblCategoryValue_0.Name = "lblCategoryValue_0";
            this.lblCategoryValue_0.Size = new System.Drawing.Size(130, 20);
            this.lblCategoryValue_0.TabIndex = 155;
            // 
            // Frame1
            // 
            this.Frame1.Controls.Add(this.labelDescription);
            this.Frame1.Controls.Add(this.lblCategoryLabel_4);
            this.Frame1.Controls.Add(this.lblCategoryLabel_3);
            this.Frame1.Controls.Add(this.lblCategoryLabel_2);
            this.Frame1.Controls.Add(this.lblCategoryLabel_1);
            this.Frame1.Controls.Add(this.lblDesc);
            this.Frame1.Controls.Add(this.lblCategoryValue_3);
            this.Frame1.Controls.Add(this.lblCategoryValue_0);
            this.Frame1.Controls.Add(this.lblCategoryValue_1);
            this.Frame1.Controls.Add(this.lblCategoryValue_2);
            this.Frame1.Controls.Add(this.cmdNewEditSeq);
            this.Frame1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame1.Location = new System.Drawing.Point(10, 12);
            this.Frame1.Name = "Frame1";
            this.Frame1.Size = new System.Drawing.Size(1001, 73);
            this.Frame1.TabIndex = 13;
            this.Frame1.TabStop = false;
            this.Frame1.Text = "Current Sequence";
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(483, 20);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(71, 13);
            this.labelDescription.TabIndex = 171;
            this.labelDescription.Text = "Description";
            // 
            // lblCategoryLabel_4
            // 
            this.lblCategoryLabel_4.AutoSize = true;
            this.lblCategoryLabel_4.Location = new System.Drawing.Point(375, 19);
            this.lblCategoryLabel_4.Name = "lblCategoryLabel_4";
            this.lblCategoryLabel_4.Size = new System.Drawing.Size(33, 13);
            this.lblCategoryLabel_4.TabIndex = 170;
            this.lblCategoryLabel_4.Text = "Area";
            // 
            // lblCategoryLabel_3
            // 
            this.lblCategoryLabel_3.AutoSize = true;
            this.lblCategoryLabel_3.Location = new System.Drawing.Point(267, 19);
            this.lblCategoryLabel_3.Name = "lblCategoryLabel_3";
            this.lblCategoryLabel_3.Size = new System.Drawing.Size(67, 13);
            this.lblCategoryLabel_3.TabIndex = 169;
            this.lblCategoryLabel_3.Text = "Build Type";
            // 
            // lblCategoryLabel_2
            // 
            this.lblCategoryLabel_2.AutoSize = true;
            this.lblCategoryLabel_2.Location = new System.Drawing.Point(150, 19);
            this.lblCategoryLabel_2.Name = "lblCategoryLabel_2";
            this.lblCategoryLabel_2.Size = new System.Drawing.Size(71, 13);
            this.lblCategoryLabel_2.TabIndex = 168;
            this.lblCategoryLabel_2.Text = "Model Year";
            // 
            // lblCategoryLabel_1
            // 
            this.lblCategoryLabel_1.AutoSize = true;
            this.lblCategoryLabel_1.Location = new System.Drawing.Point(17, 20);
            this.lblCategoryLabel_1.Name = "lblCategoryLabel_1";
            this.lblCategoryLabel_1.Size = new System.Drawing.Size(49, 13);
            this.lblCategoryLabel_1.TabIndex = 167;
            this.lblCategoryLabel_1.Text = "Vehicle";
            // 
            // lblDesc
            // 
            this.lblDesc.Location = new System.Drawing.Point(485, 41);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(245, 20);
            this.lblDesc.TabIndex = 166;
            // 
            // lblCategoryValue_3
            // 
            this.lblCategoryValue_3.Location = new System.Drawing.Point(378, 41);
            this.lblCategoryValue_3.Name = "lblCategoryValue_3";
            this.lblCategoryValue_3.Size = new System.Drawing.Size(100, 20);
            this.lblCategoryValue_3.TabIndex = 165;
            // 
            // lblCategoryValue_1
            // 
            this.lblCategoryValue_1.Location = new System.Drawing.Point(153, 41);
            this.lblCategoryValue_1.Name = "lblCategoryValue_1";
            this.lblCategoryValue_1.Size = new System.Drawing.Size(110, 20);
            this.lblCategoryValue_1.TabIndex = 157;
            // 
            // lblCategoryValue_2
            // 
            this.lblCategoryValue_2.Location = new System.Drawing.Point(270, 41);
            this.lblCategoryValue_2.Name = "lblCategoryValue_2";
            this.lblCategoryValue_2.Size = new System.Drawing.Size(98, 20);
            this.lblCategoryValue_2.TabIndex = 158;
            // 
            // PrintStepsCtl
            // 
            this.PrintStepsCtl.BackColor = System.Drawing.SystemColors.Window;
            this.PrintStepsCtl.CommandTimeout = 0;
            this.PrintStepsCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
            this.PrintStepsCtl.ConnectionString = null;
            this.PrintStepsCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
            this.PrintStepsCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PrintStepsCtl.ForeColor = System.Drawing.SystemColors.WindowText;
            this.PrintStepsCtl.Location = new System.Drawing.Point(104, 616);
            this.PrintStepsCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
            this.PrintStepsCtl.Name = "PrintStepsCtl";
            this.PrintStepsCtl.Size = new System.Drawing.Size(169, 25);
            this.PrintStepsCtl.TabIndex = 147;
            this.PrintStepsCtl.Text = "PrintStepsCtl";
            this.PrintStepsCtl.Visible = false;
            // 
            // FasteningOpsCtl
            // 
            this.FasteningOpsCtl.BackColor = System.Drawing.SystemColors.Window;
            this.FasteningOpsCtl.CommandTimeout = 0;
            this.FasteningOpsCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
            this.FasteningOpsCtl.ConnectionString = null;
            this.FasteningOpsCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
            this.FasteningOpsCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FasteningOpsCtl.ForeColor = System.Drawing.SystemColors.WindowText;
            this.FasteningOpsCtl.Location = new System.Drawing.Point(104, 584);
            this.FasteningOpsCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
            this.FasteningOpsCtl.Name = "FasteningOpsCtl";
            this.FasteningOpsCtl.Size = new System.Drawing.Size(169, 25);
            this.FasteningOpsCtl.TabIndex = 148;
            this.FasteningOpsCtl.Text = "FasteningOpsCtl";
            this.FasteningOpsCtl.Visible = false;
            // 
            // SequencesCtl
            // 
            this.SequencesCtl.BackColor = System.Drawing.SystemColors.Window;
            this.SequencesCtl.CommandTimeout = 0;
            this.SequencesCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
            this.SequencesCtl.ConnectionString = null;
            this.SequencesCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
            this.SequencesCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SequencesCtl.ForeColor = System.Drawing.SystemColors.WindowText;
            this.SequencesCtl.Location = new System.Drawing.Point(104, 488);
            this.SequencesCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
            this.SequencesCtl.Name = "SequencesCtl";
            this.SequencesCtl.Size = new System.Drawing.Size(169, 25);
            this.SequencesCtl.TabIndex = 151;
            this.SequencesCtl.Text = "SequencesCtl";
            this.SequencesCtl.Visible = false;
            // 
            // StepsCtl
            // 
            this.StepsCtl.BackColor = System.Drawing.SystemColors.Window;
            this.StepsCtl.CommandTimeout = 0;
            this.StepsCtl.CommandType = ADODB.CommandTypeEnum.adCmdUnknown;
            this.StepsCtl.ConnectionString = null;
            this.StepsCtl.CursorType = ADODB.CursorTypeEnum.adOpenStatic;
            this.StepsCtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StepsCtl.ForeColor = System.Drawing.SystemColors.WindowText;
            this.StepsCtl.Location = new System.Drawing.Point(104, 520);
            this.StepsCtl.LockType = ADODB.LockTypeEnum.adLockOptimistic;
            this.StepsCtl.Name = "StepsCtl";
            this.StepsCtl.Size = new System.Drawing.Size(169, 25);
            this.StepsCtl.TabIndex = 152;
            this.StepsCtl.Text = "StepsCtl";
            this.StepsCtl.Visible = false;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.label12);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(617, 531);
            this.tabPage5.TabIndex = 1;
            this.tabPage5.Text = "Extra";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(144, 46);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(319, 24);
            this.label12.TabIndex = 0;
            this.label12.Text = "No Extra Data is available at this point";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.TxtBox_43);
            this.tabPage4.Controls.Add(this.TxtBox_23);
            this.tabPage4.Controls.Add(this.TxtBox_26);
            this.tabPage4.Controls.Add(this.TxtBox_24);
            this.tabPage4.Controls.Add(this.TxtBox_25);
            this.tabPage4.Controls.Add(this.TxtBox_18);
            this.tabPage4.Controls.Add(this.TxtBox_17);
            this.tabPage4.Controls.Add(this.TxtBox_16);
            this.tabPage4.Controls.Add(this.TxtBox_15);
            this.tabPage4.Controls.Add(this.TxtBox_14);
            this.tabPage4.Controls.Add(this.TxtBox_13);
            this.tabPage4.Controls.Add(this.TxtBox_11);
            this.tabPage4.Controls.Add(this.TxtBox_12);
            this.tabPage4.Controls.Add(this.TxtBox_4);
            this.tabPage4.Controls.Add(this.TxtBox_3);
            this.tabPage4.Controls.Add(this.TxtBox_2);
            this.tabPage4.Controls.Add(this.TxtBox_1);
            this.tabPage4.Controls.Add(this.TxtBox_0);
            this.tabPage4.Controls.Add(this.cboUnitsList);
            this.tabPage4.Controls.Add(this.chkCCW);
            this.tabPage4.Controls.Add(this.chkAngleEna);
            this.tabPage4.Controls.Add(this.Label29);
            this.tabPage4.Controls.Add(this.Label45);
            this.tabPage4.Controls.Add(this.lblTargetAng);
            this.tabPage4.Controls.Add(this.lblHighAngLim);
            this.tabPage4.Controls.Add(this.lblLowAngLim);
            this.tabPage4.Controls.Add(this.Label35);
            this.tabPage4.Controls.Add(this.lblCurrStepNum_0);
            this.tabPage4.Controls.Add(this.Label32);
            this.tabPage4.Controls.Add(this.Label31);
            this.tabPage4.Controls.Add(this.Label30);
            this.tabPage4.Controls.Add(this.Label28);
            this.tabPage4.Controls.Add(this.Label27);
            this.tabPage4.Controls.Add(this.Label26);
            this.tabPage4.Controls.Add(this.Label25);
            this.tabPage4.Controls.Add(this.Label24);
            this.tabPage4.Controls.Add(this.Label5);
            this.tabPage4.Controls.Add(this.Label4);
            this.tabPage4.Controls.Add(this.Label3);
            this.tabPage4.Controls.Add(this.Label2);
            this.tabPage4.Controls.Add(this.lblMachId);
            this.tabPage4.Controls.Add(this.lblDescription);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(617, 531);
            this.tabPage4.TabIndex = 0;
            this.tabPage4.Text = "General";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // TxtBox_43
            // 
            this.TxtBox_43.Location = new System.Drawing.Point(54, 6);
            this.TxtBox_43.MaxLength = 7;
            this.TxtBox_43.Name = "TxtBox_43";
            this.TxtBox_43.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_43.TabIndex = 143;
            this.TxtBox_43.Text = "999";
            this.TxtBox_43.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_43.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_23
            // 
            this.TxtBox_23.Location = new System.Drawing.Point(105, 298);
            this.TxtBox_23.MaxLength = 7;
            this.TxtBox_23.Name = "TxtBox_23";
            this.TxtBox_23.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_23.TabIndex = 98;
            this.TxtBox_23.Text = "999";
            this.TxtBox_23.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_23.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_26
            // 
            this.TxtBox_26.Location = new System.Drawing.Point(308, 202);
            this.TxtBox_26.MaxLength = 7;
            this.TxtBox_26.Name = "TxtBox_26";
            this.TxtBox_26.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_26.TabIndex = 95;
            this.TxtBox_26.Text = "999";
            this.TxtBox_26.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_26.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_24
            // 
            this.TxtBox_24.Location = new System.Drawing.Point(105, 322);
            this.TxtBox_24.MaxLength = 7;
            this.TxtBox_24.Name = "TxtBox_24";
            this.TxtBox_24.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_24.TabIndex = 87;
            this.TxtBox_24.Text = "999";
            this.TxtBox_24.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_24.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_25
            // 
            this.TxtBox_25.Location = new System.Drawing.Point(105, 346);
            this.TxtBox_25.MaxLength = 7;
            this.TxtBox_25.Name = "TxtBox_25";
            this.TxtBox_25.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_25.TabIndex = 86;
            this.TxtBox_25.Text = "999";
            this.TxtBox_25.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_25.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_18
            // 
            this.TxtBox_18.Location = new System.Drawing.Point(308, 177);
            this.TxtBox_18.MaxLength = 7;
            this.TxtBox_18.Name = "TxtBox_18";
            this.TxtBox_18.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_18.TabIndex = 82;
            this.TxtBox_18.Text = "999";
            this.TxtBox_18.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_18.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_17
            // 
            this.TxtBox_17.Location = new System.Drawing.Point(308, 153);
            this.TxtBox_17.MaxLength = 7;
            this.TxtBox_17.Name = "TxtBox_17";
            this.TxtBox_17.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_17.TabIndex = 81;
            this.TxtBox_17.Text = "999";
            this.TxtBox_17.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_17.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_16
            // 
            this.TxtBox_16.Location = new System.Drawing.Point(308, 129);
            this.TxtBox_16.MaxLength = 7;
            this.TxtBox_16.Name = "TxtBox_16";
            this.TxtBox_16.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_16.TabIndex = 80;
            this.TxtBox_16.Text = "999";
            this.TxtBox_16.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_16.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_15
            // 
            this.TxtBox_15.Location = new System.Drawing.Point(105, 227);
            this.TxtBox_15.MaxLength = 7;
            this.TxtBox_15.Name = "TxtBox_15";
            this.TxtBox_15.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_15.TabIndex = 79;
            this.TxtBox_15.Text = "999";
            this.TxtBox_15.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_15.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_14
            // 
            this.TxtBox_14.Location = new System.Drawing.Point(105, 203);
            this.TxtBox_14.MaxLength = 7;
            this.TxtBox_14.Name = "TxtBox_14";
            this.TxtBox_14.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_14.TabIndex = 78;
            this.TxtBox_14.Text = "999";
            this.TxtBox_14.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_14.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_13
            // 
            this.TxtBox_13.Location = new System.Drawing.Point(105, 179);
            this.TxtBox_13.MaxLength = 7;
            this.TxtBox_13.Name = "TxtBox_13";
            this.TxtBox_13.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_13.TabIndex = 77;
            this.TxtBox_13.Text = "999";
            this.TxtBox_13.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_13.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_11
            // 
            this.TxtBox_11.Location = new System.Drawing.Point(105, 131);
            this.TxtBox_11.MaxLength = 7;
            this.TxtBox_11.Name = "TxtBox_11";
            this.TxtBox_11.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_11.TabIndex = 76;
            this.TxtBox_11.Text = "999";
            this.TxtBox_11.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_11.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_12
            // 
            this.TxtBox_12.Location = new System.Drawing.Point(105, 155);
            this.TxtBox_12.MaxLength = 7;
            this.TxtBox_12.Name = "TxtBox_12";
            this.TxtBox_12.Size = new System.Drawing.Size(43, 20);
            this.TxtBox_12.TabIndex = 75;
            this.TxtBox_12.Text = "999";
            this.TxtBox_12.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_12.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_4
            // 
            this.TxtBox_4.Location = new System.Drawing.Point(440, 84);
            this.TxtBox_4.MaxLength = 50;
            this.TxtBox_4.Name = "TxtBox_4";
            this.TxtBox_4.Size = new System.Drawing.Size(115, 20);
            this.TxtBox_4.TabIndex = 63;
            this.TxtBox_4.Text = "999";
            this.TxtBox_4.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_4.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_3
            // 
            this.TxtBox_3.Location = new System.Drawing.Point(271, 84);
            this.TxtBox_3.MaxLength = 50;
            this.TxtBox_3.Name = "TxtBox_3";
            this.TxtBox_3.Size = new System.Drawing.Size(115, 20);
            this.TxtBox_3.TabIndex = 62;
            this.TxtBox_3.Text = "999";
            this.TxtBox_3.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_3.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_2
            // 
            this.TxtBox_2.Location = new System.Drawing.Point(102, 84);
            this.TxtBox_2.MaxLength = 50;
            this.TxtBox_2.Name = "TxtBox_2";
            this.TxtBox_2.Size = new System.Drawing.Size(115, 20);
            this.TxtBox_2.TabIndex = 61;
            this.TxtBox_2.Text = "999";
            this.TxtBox_2.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_2.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_1
            // 
            this.TxtBox_1.Location = new System.Drawing.Point(102, 60);
            this.TxtBox_1.MaxLength = 4;
            this.TxtBox_1.Name = "TxtBox_1";
            this.TxtBox_1.Size = new System.Drawing.Size(35, 20);
            this.TxtBox_1.TabIndex = 60;
            this.TxtBox_1.Text = "999";
            this.TxtBox_1.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_1.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // TxtBox_0
            // 
            this.TxtBox_0.Location = new System.Drawing.Point(102, 28);
            this.TxtBox_0.MaxLength = 50;
            this.TxtBox_0.Name = "TxtBox_0";
            this.TxtBox_0.Size = new System.Drawing.Size(499, 20);
            this.TxtBox_0.TabIndex = 59;
            this.TxtBox_0.TextChanged += new System.EventHandler(this.TxtBox_TextChanged);
            this.TxtBox_0.Validating += new System.ComponentModel.CancelEventHandler(this.TxtBox_Validating);
            // 
            // cboUnitsList
            // 
            this.cboUnitsList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnitsList.Location = new System.Drawing.Point(473, 128);
            this.cboUnitsList.Name = "cboUnitsList";
            this.cboUnitsList.Size = new System.Drawing.Size(81, 21);
            this.cboUnitsList.TabIndex = 100;
            this.cboUnitsList.SelectedIndexChanged += new System.EventHandler(this.cboUnitsList_SelectedIndexChanged);
            // 
            // chkCCW
            // 
            this.chkCCW.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkCCW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCCW.Location = new System.Drawing.Point(409, 155);
            this.chkCCW.Name = "chkCCW";
            this.chkCCW.Size = new System.Drawing.Size(145, 15);
            this.chkCCW.TabIndex = 94;
            this.chkCCW.Text = "Left-hand tightening";
            this.chkCCW.CheckStateChanged += new System.EventHandler(this.chkCCW_CheckStateChanged);
            // 
            // chkAngleEna
            // 
            this.chkAngleEna.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkAngleEna.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAngleEna.Location = new System.Drawing.Point(41, 272);
            this.chkAngleEna.Name = "chkAngleEna";
            this.chkAngleEna.Size = new System.Drawing.Size(105, 15);
            this.chkAngleEna.TabIndex = 71;
            this.chkAngleEna.Text = "Angle Enabled";
            this.chkAngleEna.CheckStateChanged += new System.EventHandler(this.chkAngleEna_CheckStateChanged);
            // 
            // Label29
            // 
            this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label29.Location = new System.Drawing.Point(376, 131);
            this.Label29.Name = "Label29";
            this.Label29.Size = new System.Drawing.Size(80, 18);
            this.Label29.TabIndex = 140;
            this.Label29.Text = "Torque Units";
            this.Label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label45
            // 
            this.Label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label45.Location = new System.Drawing.Point(172, 204);
            this.Label45.Name = "Label45";
            this.Label45.Size = new System.Drawing.Size(128, 18);
            this.Label45.TabIndex = 137;
            this.Label45.Text = "Prefast Threshold Tq";
            this.Label45.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTargetAng
            // 
            this.lblTargetAng.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTargetAng.Location = new System.Drawing.Point(17, 324);
            this.lblTargetAng.Name = "lblTargetAng";
            this.lblTargetAng.Size = new System.Drawing.Size(80, 18);
            this.lblTargetAng.TabIndex = 129;
            this.lblTargetAng.Text = "Target Angle";
            this.lblTargetAng.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHighAngLim
            // 
            this.lblHighAngLim.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighAngLim.Location = new System.Drawing.Point(17, 298);
            this.lblHighAngLim.Name = "lblHighAngLim";
            this.lblHighAngLim.Size = new System.Drawing.Size(80, 18);
            this.lblHighAngLim.TabIndex = 128;
            this.lblHighAngLim.Text = "High Angle";
            this.lblHighAngLim.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLowAngLim
            // 
            this.lblLowAngLim.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowAngLim.Location = new System.Drawing.Point(17, 348);
            this.lblLowAngLim.Name = "lblLowAngLim";
            this.lblLowAngLim.Size = new System.Drawing.Size(80, 18);
            this.lblLowAngLim.TabIndex = 127;
            this.lblLowAngLim.Text = "Low Angle";
            this.lblLowAngLim.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label35
            // 
            this.Label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label35.Location = new System.Drawing.Point(6, 30);
            this.Label35.Name = "Label35";
            this.Label35.Size = new System.Drawing.Size(40, 18);
            this.Label35.TabIndex = 126;
            this.Label35.Text = "Step#";
            this.Label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrStepNum_0
            // 
            this.lblCurrStepNum_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCurrStepNum_0.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrStepNum_0.Location = new System.Drawing.Point(54, 28);
            this.lblCurrStepNum_0.Name = "lblCurrStepNum_0";
            this.lblCurrStepNum_0.Size = new System.Drawing.Size(43, 20);
            this.lblCurrStepNum_0.TabIndex = 125;
            this.lblCurrStepNum_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCurrStepNum_0.Click += new System.EventHandler(this.tabEditSeqSteps_ClickEvent);
            // 
            // Label32
            // 
            this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label32.Location = new System.Drawing.Point(196, 179);
            this.Label32.Name = "Label32";
            this.Label32.Size = new System.Drawing.Size(104, 18);
            this.Label32.TabIndex = 122;
            this.Label32.Text = "Rundown Speed";
            this.Label32.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label31
            // 
            this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label31.Location = new System.Drawing.Point(196, 155);
            this.Label31.Name = "Label31";
            this.Label31.Size = new System.Drawing.Size(104, 18);
            this.Label31.TabIndex = 121;
            this.Label31.Text = "DownShift Torque";
            this.Label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label30
            // 
            this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label30.Location = new System.Drawing.Point(196, 131);
            this.Label30.Name = "Label30";
            this.Label30.Size = new System.Drawing.Size(104, 18);
            this.Label30.TabIndex = 120;
            this.Label30.Text = "DownShift Speed";
            this.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label28
            // 
            this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label28.Location = new System.Drawing.Point(9, 229);
            this.Label28.Name = "Label28";
            this.Label28.Size = new System.Drawing.Size(88, 18);
            this.Label28.TabIndex = 119;
            this.Label28.Text = "Control Ref Tq";
            this.Label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label27
            // 
            this.Label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label27.Location = new System.Drawing.Point(9, 205);
            this.Label27.Name = "Label27";
            this.Label27.Size = new System.Drawing.Size(88, 18);
            this.Label27.TabIndex = 118;
            this.Label27.Text = "Threshold Tq";
            this.Label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label26
            // 
            this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label26.Location = new System.Drawing.Point(9, 179);
            this.Label26.Name = "Label26";
            this.Label26.Size = new System.Drawing.Size(88, 18);
            this.Label26.TabIndex = 117;
            this.Label26.Text = "Low Torque";
            this.Label26.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label25
            // 
            this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label25.Location = new System.Drawing.Point(9, 131);
            this.Label25.Name = "Label25";
            this.Label25.Size = new System.Drawing.Size(88, 18);
            this.Label25.TabIndex = 116;
            this.Label25.Text = "High Torque";
            this.Label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label24
            // 
            this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label24.Location = new System.Drawing.Point(9, 155);
            this.Label24.Name = "Label24";
            this.Label24.Size = new System.Drawing.Size(88, 18);
            this.Label24.TabIndex = 115;
            this.Label24.Text = "Target Torque";
            this.Label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label5
            // 
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.Location = new System.Drawing.Point(392, 86);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(40, 18);
            this.Label5.TabIndex = 107;
            this.Label5.Text = "FNA";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label4
            // 
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.Location = new System.Drawing.Point(223, 86);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(40, 18);
            this.Label4.TabIndex = 106;
            this.Label4.Text = "UPC";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label3
            // 
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.Location = new System.Drawing.Point(6, 86);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(88, 18);
            this.Label3.TabIndex = 105;
            this.Label3.Text = "Fast Part Num";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label2
            // 
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.Location = new System.Drawing.Point(6, 62);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(88, 18);
            this.Label2.TabIndex = 104;
            this.Label2.Text = "# of Fasteners";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMachId
            // 
            this.lblMachId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMachId.Location = new System.Drawing.Point(9, 132);
            this.lblMachId.Name = "lblMachId";
            this.lblMachId.Size = new System.Drawing.Size(88, 18);
            this.lblMachId.TabIndex = 103;
            this.lblMachId.Text = "Machine ID";
            this.lblMachId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.Location = new System.Drawing.Point(9, 155);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(89, 17);
            this.lblDescription.TabIndex = 102;
            this.lblDescription.Text = "Description";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabEditSeqSteps
            // 
            this.tabEditSeqSteps.Controls.Add(this.tabPage4);
            this.tabEditSeqSteps.Controls.Add(this.tabPage5);
            this.tabEditSeqSteps.Location = new System.Drawing.Point(396, 104);
            this.tabEditSeqSteps.Name = "tabEditSeqSteps";
            this.tabEditSeqSteps.SelectedIndex = 0;
            this.tabEditSeqSteps.Size = new System.Drawing.Size(625, 557);
            this.tabEditSeqSteps.TabIndex = 154;
            // 
            // frmEditSeq
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(1021, 750);
            this.ControlBox = false;
            this.Controls.Add(this.Frame1);
            this.Controls.Add(this.tabEditSeqSteps);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.PrintStepsCtl);
            this.Controls.Add(this.FasteningOpsCtl);
            this.Controls.Add(this.cmdPaste);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdCopy);
            this.Controls.Add(this.cmdInsert);
            this.Controls.Add(this.cmdCut);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.cmdReset);
            this.Controls.Add(this.dlgCommonDialog);
            this.Controls.Add(this.cmdApply);
            this.Controls.Add(this.cmdDone);
            this.Controls.Add(this.MiscDataCtl);
            this.Controls.Add(this.SequencesCtl);
            this.Controls.Add(this.StepsCtl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(10, 29);
            this.Name = "frmEditSeq";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Sequence Steps";
            this.Load += new System.EventHandler(this.frmEditSeq_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TxtBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCurrStepNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.optDevNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCategoryLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblCategoryValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.Frame1.ResumeLayout(false);
            this.Frame1.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabEditSeqSteps.ResumeLayout(false);
            this.ResumeLayout(false);

        }
            

       

     
#endregion

        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.DataGridView dataGridView1;
        public System.Windows.Forms.Button cmdNewEditSeq;
        private System.Windows.Forms.TextBox lblCategoryValue_0;
        public System.Windows.Forms.GroupBox Frame1;
        private System.Windows.Forms.TextBox lblCategoryValue_2;
        private System.Windows.Forms.TextBox lblCategoryValue_1;
        private System.Windows.Forms.TextBox lblCategoryValue_3;
        private System.Windows.Forms.TextBox lblDesc;
        private System.Windows.Forms.Label lblCategoryLabel_1;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label lblCategoryLabel_4;
        private System.Windows.Forms.Label lblCategoryLabel_3;
        private System.Windows.Forms.Label lblCategoryLabel_2;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TabPage tabPage4;
        public System.Windows.Forms.TextBox TxtBox_43;
        public System.Windows.Forms.TextBox TxtBox_23;
        public System.Windows.Forms.TextBox TxtBox_26;
        public System.Windows.Forms.TextBox TxtBox_24;
        public System.Windows.Forms.TextBox TxtBox_25;
        public System.Windows.Forms.TextBox TxtBox_18;
        public System.Windows.Forms.TextBox TxtBox_17;
        public System.Windows.Forms.TextBox TxtBox_16;
        public System.Windows.Forms.TextBox TxtBox_15;
        public System.Windows.Forms.TextBox TxtBox_14;
        public System.Windows.Forms.TextBox TxtBox_13;
        public System.Windows.Forms.TextBox TxtBox_11;
        public System.Windows.Forms.TextBox TxtBox_12;
        public System.Windows.Forms.TextBox TxtBox_4;
        public System.Windows.Forms.TextBox TxtBox_3;
        public System.Windows.Forms.TextBox TxtBox_2;
        public System.Windows.Forms.TextBox TxtBox_1;
        public System.Windows.Forms.TextBox TxtBox_0;
        public System.Windows.Forms.ComboBox cboUnitsList;
        public System.Windows.Forms.CheckBox chkCCW;
        public System.Windows.Forms.CheckBox chkAngleEna;
        public System.Windows.Forms.Label Label29;
        public System.Windows.Forms.Label Label45;
        public System.Windows.Forms.Label lblTargetAng;
        public System.Windows.Forms.Label lblHighAngLim;
        public System.Windows.Forms.Label lblLowAngLim;
        public System.Windows.Forms.Label Label35;
        public System.Windows.Forms.Label lblCurrStepNum_0;
        public System.Windows.Forms.Label Label32;
        public System.Windows.Forms.Label Label31;
        public System.Windows.Forms.Label Label30;
        public System.Windows.Forms.Label Label28;
        public System.Windows.Forms.Label Label27;
        public System.Windows.Forms.Label Label26;
        public System.Windows.Forms.Label Label25;
        public System.Windows.Forms.Label Label24;
        public System.Windows.Forms.Label Label5;
        public System.Windows.Forms.Label Label4;
        public System.Windows.Forms.Label Label3;
        public System.Windows.Forms.Label Label2;
        public System.Windows.Forms.Label lblMachId;
        public System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TabControl tabEditSeqSteps;
    }
}
