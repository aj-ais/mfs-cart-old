using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DS7Cart;
using Microsoft.VisualBasic.PowerPacks.Printing.Compatibility.VB6;


namespace DS7Cart
{

    internal partial class frmEditSeq : System.Windows.Forms.Form
    {

        string CurrSeqLibFile;
        // Current complete connection string
        public string sCurrConnect;
        string CurrSeq;
        string CurrSeqId;

        public const short vbPRORLandscape = 0;// Added by Govardhan

        bool bSeqOpen;
        bool bSeqHasSteps;
        bool bFastLibAvailable;
        bool bSuppressEvents;
        bool bSuppressLoadStep;

        short NonFasteningStartingNbr;
        short NonFasteningNbrSteps;
        private bool bChangesSaved;

        public enum CtlIDs
        {
            // Indices for control arrays
            CTLID_Desc = 0,
            CTLID_NumFastReqd = 1,
            CTLID_FastPartNum = 2,
            CTLID_UPC = 3,
            CTLID_FNA = 4,
            CTLID_Sheet = 5,
            CTLID_Option1 = 6,
            CTLID_Option2 = 7,
            CTLID_Part1 = 8,
            CTLID_Part2 = 9,
            CTLID_PicFile = 10,
            CTLID_HighTqLim = 11,
            CTLID_TargetTq = 12,
            CTLID_LowTqLim = 13,
            CTLID_ThresholdTq = 14,
            CTLID_ControlRefTq = 15,
            CTLID_DownshiftSpeed = 16,
            CTLID_DownshiftTq = 17,
            CTLID_RundownSpeed = 18,
            CTLID_JogSpeed = 19,
            CTLID_JogTime = 20,
            CTLID_DASThreshold = 21,
            CTLID_DASInterval = 22,
            CTLID_HighAngLim = 23,
            CTLID_TargetAng = 24,
            CTLID_LowAngLim = 25,
            CTLID_PreFastThresh = 26,
            CTLID_SelfTapHigh = 27,
            CTLID_SelfTapLow = 28,
            CTLID_SelfTapEndAng = 29,
            CTLID_PrevTqHigh = 30,
            CTLID_PrevTqLow = 31,
            CTLID_PrevTqAng1 = 32,
            CTLID_PrevTqAng2 = 33,
            CTLID_CPSC = 34,
            CTLID_SockPartNum = 35,
            CTLID_SockLoc = 36,
            CTLID_Spec = 37,
            CTLID_Tolerance = 38,
            CTLID_DeviceNum = 39,
            CTLID_DescCopy1 = 40,
            CTLID_NF_DESC = 41,
            CTLID_StartingStepNbr = 42,
            CTLID_NbrSteps = 43
        }

        public enum OptEnums
        {
            CTLID_optDevNumAny = 0,
            CTLID_optDevNumSpecific = 1
        }

        private struct ClipBoardType
        {
            public bool bLoaded;
            public bool bStepWasCut;
            public object Desc;
            public object NumFastReqd;
            public object Tool;
            public object FastPartNum;
            public object CPSC;
            public object UPC;
            public object FNA;
            public object Sheet;
            public object Option1;
            public object Option2;
            public object Part1;
            public object Part2;
            public object PicFile;
            public object HighTqLim;
            public object TargetTq;
            public object LowTqLim;
            public object ThresholdTq;
            public object ControlRefTq;
            public object TqUnits;
            public object DownshiftSpeed;
            public object DownshiftTq;
            public object RundownSpeed;
            public object JogEna;
            public object RevJogEna;
            public object JogSpeed;
            public object JogTime;
            public object CCW;
            public object AngleEna;
            public object HighAngLim;
            public object TargetAng;
            public object LowAngLim;
            public object SelfTapEna;
            public object PreFastThresh;
            public object SelfTapHigh;
            public object SelfTapLow;
            public object SelfTapEndAng;
            public object PrevTqEna;
            public object PrevTqHigh;
            public object PrevTqLow;
            public object PrevTqAng1;
            public object PrevTqAng2;
            public object StepEnableReqd;
            public object SockPrptEna;
            public object SockPartNum;
            public object SockLoc;
            public object SockColorIdx;
            public object StepType;
            public object Spec;
            public object Tolerance;
            public object DeviceNum;
        }

        ClipBoardType ClipBoard;

        string copyOfSeqDecription;

        ADODB.PositionEnum selectedStepAbsPos = ADODB.PositionEnum.adPosUnknown; 

        // Base string for form's caption
        string sTitle;

        // Array for validating params through ValidateTCMParams
        object[] SetupParams = new object[(int)VsCartParmIds.NBR_CART_PARMS + 1];
        // Will point to array of errors ret'd by ValidateTCMParams
        //object SetupErrs;

        public enum TabEnums
        {
            TAB_GENERAL = 1,
            TAB_EXTRA = 2,
            TAB_SPECIAL_STEP_TYPE = 3
        }

        private const short SPACES_27 = 27;


        // ************************************************************
        //
        // Subroutine: chkSockPrptEna_GotFocus
        //
        // Description:
        // If Socket Prompt Enable checkbox gets focus but
        // General tab is on top, then redirect focus to Step
        // Description textbox.  This scenario occurs when user
        // toggles the tab key when focus is on Part#2 textbox, and
        // program will send focus to this control because this control
        // is next in line in tab order.
        //
        //**************************************************************

        private void chkSockPrptEna_Enter(System.Object eventSender, System.EventArgs eventArgs)
        {

            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            if (tabEditSeqSteps.SelectedIndex == 1)
                    txtctldesc[0].Focus();
        }

        private void frmEditSeq_Activated(System.Object eventSender, System.EventArgs eventArgs)
        {
            // jmoehlma GM Mod #3
            //If frmRunSeq.sbBuildRunning Then
            //    cmdDelete.Visible = False
            //End If
        }

        public  int TwipsToPixelsX(double twips)
        {
            const float TWIPS_PER_INCH = 1440f;
            Form _form = new Form();
            Graphics _graphics = _form.CreateGraphics();
            float dpix = _graphics.DpiX;
            return Convert.ToInt32(twips * dpix / TWIPS_PER_INCH);
        }


        private void frmEditSeq_Load(System.Object eventSender, System.EventArgs eventArgs)
        {
            short i = 0;

            InitComboBoxWithTorqueUnits(); 

            // Set form to proper size, not including storage area for tab frames
            //
            Height = (int)Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(10890);

            tabPage4.BringToFront();
            bSeqOpen = false;
            bSeqHasSteps = false;

            // Display the current Sequence Library File in the title bar
            //
            sTitle = Text;
            Text = Text + Module1.Spaces50 + Module1.Spaces50 + Module1.Spaces50 + "[Current File = \"" + CartConfig.GenCfg.CurrSeqLib + "\"]";

            // First check that current sequence lib and tool lib are accessible

            try
            {
                CurrSeqLibFile = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";

                modDatabase.CheckForDatabaseUpdate();

                // Set up boxes for displaying current sequence with its categories

                short LabelWidth = (short)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsX(this.lblCategoryLabel_1.Width);
                for (i = 1; i <= (short)CartConfig.Misc.TOTALOPTFIELDS; i++)
                {
                    short val = (short)(i);
                    string controlName = "lblCategoryLabel_" + val;
                    if (CartConfig.OptFieldInfo[i].Enabled)
                    {
                        Control[] found = this.Controls.Find(controlName, true);
                        if(found != null)
                        {
                            if(found.Length > 0)
                            {
                                found[0].Text = CartConfig.OptFieldInfo[i].FieldAlias;
                            }
                        }
                    }
                }

                // If Model Number scanning for Sequence is enabled, we substitute
                // "Model Number" label for sequence "Description" label
                //
                if (CartConfig.GenCfg.BarcodeCfg.Model_Ena)
                {
                    labelDescription.Text = CartConfig.STR_MODEL_NUMBER;
                }
                else
                {
                    labelDescription.Text = CartConfig.STR_DESCRIPTION;
                }


                // Display or hide certain items based on App Type
                //

                Label4.Visible = false;
                string ctlUpc = "TxtBox_" + (int)CtlIDs.CTLID_UPC;
                this.Controls.Find(ctlUpc, true)[0].Enabled = false;
                this.Controls.Find(ctlUpc, true)[0].Visible = false;
                Label5.Visible = false;
                string ctlFna = "TxtBox_" + (int)CtlIDs.CTLID_FNA;
                this.Controls.Find(ctlFna, true)[0].Enabled = false;
                this.Controls.Find(ctlFna, true)[0].Visible = false;


                Label4.Visible = true;


                int ctlupc = (int)CtlIDs.CTLID_UPC;
                Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);
                txtctlupc[0].Enabled = true;
                txtctlupc[0].Visible = true;

                int ctlfna = (int)CtlIDs.CTLID_FNA;
                Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);
                txtctlfna[0].Enabled = true;
                txtctlfna[0].Visible = true;


                // Open Sequences table in current Sequence Library
                //
                sCurrConnect = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + CurrSeqLibFile + ";Persist Security Info=False";
                if (!OpenSeqTable())
                {
                    Interaction.MsgBox("Cannot open Sequences table in Sequence Library \"" + CurrSeqLibFile + "\"" + "" + sTitle);
                }

                // Select Sequence for editing; If specified selection not found, select 1st Seq by default
                //
                var _with2 = SequencesCtl;
                if (SequencesCtl.Recordset.RecordCount > 0)
                {
                    SequencesCtl.Recordset.MoveFirst();
                    if (SequencesCtl.Recordset.RecordCount == 1)
                        goto FoundSeq;
                    int recordcount = 0;

                    while (recordcount <= SequencesCtl.Recordset.RecordCount)
                    {
                        if ((int)SequencesCtl.Recordset.Fields["SeqID"].Value == Module1.CurrEdit_SeqId)
                        {
                           
                            goto FoundSeq;
                        }
                        SequencesCtl.Recordset.MoveNext();
                    }
                    SequencesCtl.Recordset.MoveFirst();
                FoundSeq:
                    // Didn't find it.  Move to 1st seq
                    CurrSeq = (string)SequencesCtl.Recordset.Fields["Description"].Value;
                    CurrSeqId = (string)SequencesCtl.Recordset.Fields["SeqID"].Value.ToString();
                    bSeqOpen = true;
                }
                // load values to seq tables textboxes--Govardhan
                lblCategoryValue_0.Text = SequencesCtl.Recordset.Fields["Category1Label"].Value.ToString();
                lblCategoryValue_1.Text = SequencesCtl.Recordset.Fields["Category2Label"].Value.ToString();
                lblCategoryValue_2.Text = SequencesCtl.Recordset.Fields["Category3Label"].Value.ToString();
                lblCategoryValue_3.Text = SequencesCtl.Recordset.Fields["Category4Label"].Value.ToString();
                lblDesc.Text = SequencesCtl.Recordset.Fields["Description"].Value.ToString();

                if (bSeqOpen)
                {
                    // Open steps for current sequence & load first step into form
                    //
                    if (OpenStepTable())
                    {
                        var _with3 = StepsCtl;
                        if (StepsCtl.Recordset.RecordCount > 0)
                        {
                            int recordsCount = 0;
                            StepsCtl.Recordset.MoveFirst();
                            while (recordsCount <= StepsCtl.Recordset.RecordCount)
                            {
                                if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) == Module1.CurrEdit_Step)
                                    goto FoundStep;
                                StepsCtl.Recordset.MoveNext();
                                recordsCount++;
                            }
                            StepsCtl.Recordset.MoveFirst();
                        FoundStep: 
                            // Didn't find it. Move to 1st step
                            bSeqHasSteps = true;
                        }
                    }

                    try
                    {
                        LoadStep();
                    }
                    catch(Exception ex)
                    {
                        Module1.fRunSeqForm.DisplayException(ex);
                    }


                }

                // Update available functions
                //
                UpdateEditButtons();

                UpdateForAngleEnable();
                // Other misc. initializations
                //
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;

                this.dataGridView1.RowsDefaultCellStyle.BackColor = Color.DarkGray;
                this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.SeaShell;

                LoadData();

                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                this.Close();
            }

        }

        void LoadData(ADODB.PositionEnum pos = ADODB.PositionEnum.adPosUnknown)
        {
            try
            {
                System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
                DataTable dataTable = new DataTable();
                oleAdapter.Fill(dataTable, StepsCtl.Recordset);

                if (this.dataGridView1.DataSource != null)
                {
                    DataTable x = (DataTable)this.dataGridView1.DataSource;
                    x.Clear();
                }

                this.dataGridView1.AutoGenerateColumns = false;
                if (this.dataGridView1.ColumnCount != 3)
                {
                    this.dataGridView1.ColumnCount = 3;
                }

                this.dataGridView1.Columns[0].Name = "Step#";
                this.dataGridView1.Columns[0].HeaderText = "Step#";
                this.dataGridView1.Columns[0].Width = 50;
                this.dataGridView1.Columns[0].DataPropertyName = "Step#";

                this.dataGridView1.Columns[1].HeaderText = "Fastener Part#";
                this.dataGridView1.Columns[1].Name = "NumberOfFasteners";
                this.dataGridView1.Columns[1].Width = 60; 
                this.dataGridView1.Columns[1].DataPropertyName = "NumberOfFasteners";

                this.dataGridView1.Columns[2].Name = "Description";
                this.dataGridView1.Columns[2].HeaderText = "Description";
                this.dataGridView1.Columns[2].DataPropertyName = "Description";

                selectedStepAbsPos = pos; 

                this.dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }
        }



        private void UpdateFormForStepType()
        {
            // Disable/Enable fields for Standard Fastening Step

            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
            Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctljogspeed = (int)CtlIDs.CTLID_JogSpeed;
            Control[] txtctljogspeed = this.Controls.Find("TxtBox_" + ctljogspeed, true);

            int ctljogtime = (int)CtlIDs.CTLID_JogTime;
            Control[] txtctljogtime = this.Controls.Find("TxtBox_" + ctljogtime, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true);
            
        }


        private void tabEditSeqSteps_ClickEvent(System.Object eventSender, System.EventArgs eventArgs)
        {

            try
            {
 
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex); 
            }
            
        }


        private void InitComboBoxWithTorqueUnits()
        {

            cboUnitsList.Items.Clear();
            cboUnitsList.Items.Add("Nm");
            cboUnitsList.Items.Add("kgm");
            cboUnitsList.Items.Add("kgcm");
            cboUnitsList.Items.Add("lb-ft");
            cboUnitsList.Items.Add("lb-in");
            cboUnitsList.Items.Add("oz-in");
            cboUnitsList.SelectedIndex = 0;

        }


        private void cmdDone_Click(System.Object eventSender, System.EventArgs eventArgs)
        {

            // Save the last valid seq and step selected
            //
            if (bSeqOpen)
            {
                Module1.CurrEdit_SeqId = (int)SequencesCtl.Recordset.Fields["SeqID"].Value;
                if (bSeqHasSteps)
                {
                    Module1.CurrEdit_Step = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                }
                else
                {
                    Module1.CurrEdit_Step = 1;
                }
            }
            else
            {
                Module1.CurrEdit_SeqId = 1;
                Module1.CurrEdit_Step = 1;
            }

            // If user has un-applied changes, warn him that exiting will lose them
            //
            if (cmdApply.Enabled && bSeqHasSteps)
            {

                DialogResult dialogResult = MessageBox.Show("You have made changes which you have not applied. Are you sure you want to exit and lose the changes?", sTitle, MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }
            }

            // Close open recordsets
            try
            {
                // If we current have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before exiting
                //
                if (ClipBoard.bLoaded && ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }

                if (bChangesSaved)
                {
                    modDatabase.SaveMasterDatabase();
                }

                if ((SequencesCtl.Recordset != null))
                    SequencesCtl.Recordset.Close();
                if ((StepsCtl.Recordset != null))
                    StepsCtl.Recordset.Close();

                this.Close();               
                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }


        public bool OpenSeqTable()
        {
            string sRecSrc = null;
            try
            {
                sRecSrc = "Select * from Sequences Order by Category1Label, Category2Label, Category3Label, Category4Label, Description;";
                var _with4 = SequencesCtl;
                SequencesCtl.CommandType = ADODB.CommandTypeEnum.adCmdText;
                SequencesCtl.ConnectionString = sCurrConnect;
                SequencesCtl.RecordSource = sRecSrc;
                SequencesCtl.Refresh();
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                return false;
            }
            return true; 
        }


        private bool OpenStepTable()
        {
            string sRecSrc = null;

            try
            {
                // Select only steps with Step#'s > 0.
                // A Step# of -1 signifies a Step record which has been "Cut" but not yet pasted.
                //
                sRecSrc = "Select * from Steps WHERE [SeqID] = " + Conversion.Str(Convert.ToDouble(CurrSeqId)) + " AND [Step#] > 0 ORDER BY [Step#] Asc";
                var _with5 = StepsCtl;
                StepsCtl.CommandType = ADODB.CommandTypeEnum.adCmdText;
                StepsCtl.ConnectionString = sCurrConnect;
                StepsCtl.RecordSource = sRecSrc;
                StepsCtl.Refresh();
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                return false;
            }
            return true; 
        }


        private bool OpenStepTableWithAllSteps()
        {
            string sRecSrc = null;
            try
            {
                // This routine selects all Step records, including those which have been "Cut"
                //
                sRecSrc = "Select * from Steps WHERE [SeqID] = " + Conversion.Str(Convert.ToDouble(CurrSeqId)) + " ORDER BY [Step#] Asc";
                var _with6 = StepsCtl;
                StepsCtl.CommandType = ADODB.CommandTypeEnum.adCmdText;
                StepsCtl.ConnectionString = sCurrConnect;
                StepsCtl.RecordSource = sRecSrc;
                StepsCtl.Refresh();
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                return false;
            }
            return true; 
        }


        private void cmdNewEditSeq_Click(System.Object eventSender, System.EventArgs eventArgs)
        {

            try
            {

                // If we already have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before changing Sequences.
                //
                if (ClipBoard.bLoaded & ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }


                bSeqOpen = false;
                bSeqHasSteps = false;
                // Switch to newly-selected sequence
                //
                if (SequencesCtl.Recordset.RecordCount > 0)
                {
                    CurrSeq = SequencesCtl.Recordset.Fields["Description"].Value.ToString();
                    CurrSeqId = SequencesCtl.Recordset.Fields["SeqID"].Value.ToString();
                    lblCategoryValue_0.Text = SequencesCtl.Recordset.Fields["Category1Label"].Value.ToString();
                    lblCategoryValue_1.Text = SequencesCtl.Recordset.Fields["Category2Label"].Value.ToString();
                    lblCategoryValue_2.Text = SequencesCtl.Recordset.Fields["Category3Label"].Value.ToString();
                    lblCategoryValue_3.Text = SequencesCtl.Recordset.Fields["Category4Label"].Value.ToString();
                    lblDesc.Text = SequencesCtl.Recordset.Fields["Description"].Value.ToString();
                    bSeqOpen = true;
                }

                // Open steps for current sequence
                //
                if (bSeqOpen)
                {
                    if (OpenStepTable())
                    {
                        LoadData();

                        if (StepsCtl.Recordset.RecordCount > 0)
                        {
                            StepsCtl.Recordset.MoveFirst();
                            bSeqHasSteps = true;
                        }
                    }
                    LoadStep();
                }

                UpdateEditButtons();

            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }
            

        }


        private void LoadTorqueUnits(ref string Units)
        {
            short i = 0;

            cboUnitsList.SelectedIndex = 0;
            for (i = 0; i <= cboUnitsList.Items.Count - 1; i++)
            {
                if (Microsoft.VisualBasic.Compatibility.VB6.Support.GetItemString(cboUnitsList, i) == Units)
                {
                    cboUnitsList.SelectedIndex = i;
                    return;
                }
            }
            // If we get here, record contained invalid string.
            // We default to "Nm"
            cboUnitsList.SelectedIndex = 0;

        }


        private void LoadStep()
        {
            short DevNum = 0;
            bool bVal = false;

            frmRunSeq fRunSeqForm = Module1.fRunSeqForm;

            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlfastpartnum= (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim =this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed =this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctljogspeed = (int)CtlIDs.CTLID_JogSpeed;
            Control[] txtctljogspeed = this.Controls.Find("TxtBox_" + ctljogspeed, true);

            int ctljogtime = (int)CtlIDs.CTLID_JogTime;
            Control[] txtctljogtime = this.Controls.Find("TxtBox_" + ctljogtime, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true);

            if (bSeqHasSteps)
            {   
                txtctldesc[0].Text = StepsCtl.Recordset.Fields["Description"].Value.ToString();
                
                int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
                Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

                txtctlnumfastreqd[0].Text = Conversion.Str(StepsCtl.Recordset.Fields["NumberOfFasteners"].Value);

                lblCurrStepNum_0.Text = StepsCtl.Recordset.Fields["Step#"].Value.ToString();// Added by Govardhan

                txtctlfastpartnum[0].Text = StepsCtl.Recordset.Fields["FastenerPartNum"].Value.ToString();
                txtctlupc[0].Text = StepsCtl.Recordset.Fields["UPC"].Value.ToString();
                txtctlfna[0].Text = StepsCtl.Recordset.Fields["FNA"].Value.ToString();
                double HighTqLim= Convert.ToInt64(StepsCtl.Recordset.Fields["HighTqLim"].Value);
                txtctlhightqlim[0].Text = fRunSeqForm.FmtTorque(ref HighTqLim);
                double TargetTorque=Convert.ToInt64(StepsCtl.Recordset.Fields["TargetTorque"].Value);
                txtctltargettq[0].Text = fRunSeqForm.FmtTorque(ref TargetTorque);
                double LowTqLim=Convert.ToInt64(StepsCtl.Recordset.Fields["LowTqLim"].Value);
                txtctllowtqlim[0].Text = fRunSeqForm.FmtTorque(ref LowTqLim);
                double ThresholdTk=Convert.ToInt64(StepsCtl.Recordset.Fields["ThresholdTk"].Value);
                txtctlthresholdtq[0].Text = fRunSeqForm.FmtTorque(ref ThresholdTk);
                double CtlRefTq=Convert.ToInt64(StepsCtl.Recordset.Fields["CtlRefTq"].Value);
                txtctlcontrolreftq[0].Text = fRunSeqForm.FmtTorque(ref CtlRefTq);
                txtctldownshiftspeed[0].Text = Conversion.Str(StepsCtl.Recordset.Fields["DownShiftSpd"].Value.ToString());
                double DownShiftTk=Convert.ToInt64(StepsCtl.Recordset.Fields["DownShiftTk"].Value);
                txtctldownshifttq[0].Text = fRunSeqForm.FmtTorque(ref DownShiftTk);
                txtctlrundownspeed[0].Text = Conversion.Str(StepsCtl.Recordset.Fields["RunDownSpd"].Value.ToString());
                bool ccw=Convert.ToBoolean(StepsCtl.Recordset.Fields["CCW"].Value);
                this.chkCCW.CheckState = (CheckState)Util.BooleanToCheckbox(ref ccw);
                bool AngleEnable=Convert.ToBoolean(StepsCtl.Recordset.Fields["AngleEnable"].Value);
                this.chkAngleEna.CheckState = (CheckState)Util.BooleanToCheckbox(ref AngleEnable);
                txtctlhighanglim[0].Text = StepsCtl.Recordset.Fields["Ang_H"].Value.ToString();
                txtctltargetang[0].Text = StepsCtl.Recordset.Fields["TargetAng"].Value.ToString();
                txtctllowanglim[0].Text = StepsCtl.Recordset.Fields["Ang_L"].Value.ToString();
                double PreFasThres = Convert.ToDouble(StepsCtl.Recordset.Fields["PreFasThres"].Value);
                txtctlprefastthresh[0].Text = fRunSeqForm.FmtTorque(ref PreFasThres);
                string TorqueUnits =StepsCtl.Recordset.Fields["TorqueUnits"].Value.ToString();
                LoadTorqueUnits(ref TorqueUnits);

                UpdateFormForStepType();

            }
            else
            {
                txtctldesc[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_Desc].Text = "";
                int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
                Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);
                txtctlnumfastreqd[0].Text = "";
                txtctlfastpartnum[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_FastPartNum].Text = "";
                txtctlupc[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_UPC].Text = "";
                txtctlfna[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_FNA].Text = "";
                txtctlhightqlim[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_HighTqLim].Text = "";
                txtctltargettq[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_TargetTq].Text = "";
                txtctllowtqlim[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_LowTqLim].Text = "";
                txtctlthresholdtq[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_ThresholdTq].Text = "";
                txtctlcontrolreftq[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_ControlRefTq].Text = "";
                txtctldownshiftspeed[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_DownshiftSpeed].Text = "";
                txtctldownshifttq[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_DownshiftTq].Text = "";
                txtctlrundownspeed[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_RundownSpeed].Text = "";
                this.chkCCW.CheckState = System.Windows.Forms.CheckState.Unchecked;
                this.chkAngleEna.CheckState = System.Windows.Forms.CheckState.Unchecked;
                txtctlhighanglim[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_HighAngLim].Text = "";
                txtctltargetang[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_TargetAng].Text = "";
                txtctllowanglim[0].Text = "";//TxtBox[(short)CtlIDs.CTLID_LowAngLim].Text = "";
                string nm = "Nm";
                LoadTorqueUnits(ref nm);

            }

            cmdApply.Enabled = false;
            cmdReset.Enabled = false;

        }


        private void LoadStepDefaults()
        {
            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctljogspeed = (int)CtlIDs.CTLID_JogSpeed;
            Control[] txtctljogspeed = this.Controls.Find("TxtBox_" + ctljogspeed, true);

            int ctljogtime = (int)CtlIDs.CTLID_JogTime;
            Control[] txtctljogtime = this.Controls.Find("TxtBox_" + ctljogtime, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true); 


            txtctldesc[0].Text = "Uninitialized Step";
            copyOfSeqDecription = "Uninitialized Step";

            int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
            Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);
            txtctlnumfastreqd[0].Text = Convert.ToString(1);
            txtctlfastpartnum[0].Text = "";
            txtctlupc[0].Text = "";
            txtctlfna[0].Text = "";
            if ((CartConfig.GenCfg.AppType == CartConfig.APPTYPE_GM))
            {
                txtctlhightqlim[0].Text = Convert.ToString(12);
                txtctltargettq[0].Text = Convert.ToString(10);
                txtctllowtqlim[0].Text = Convert.ToString(8);
                txtctlthresholdtq[0].Text = Convert.ToString(0);
                txtctlcontrolreftq[0].Text = Convert.ToString(0);
                txtctldownshiftspeed[0].Text = Convert.ToString(100);
                txtctldownshifttq[0].Text = Convert.ToString(5);
                txtctlrundownspeed[0].Text = Convert.ToString(200);
            }
            else
            {
                txtctlhightqlim[0].Text = Convert.ToString(11);
                txtctltargettq[0].Text = Convert.ToString(10);
                txtctllowtqlim[0].Text = Convert.ToString(9);
                txtctlthresholdtq[0].Text = Convert.ToString(0);
                txtctlcontrolreftq[0].Text = Convert.ToString(0);
                txtctldownshiftspeed[0].Text = Convert.ToString(200);
                txtctldownshifttq[0].Text = Convert.ToString(5);
                txtctlrundownspeed[0].Text = Convert.ToString(400);
            }
            this.chkCCW.CheckState = System.Windows.Forms.CheckState.Unchecked;
            this.chkAngleEna.CheckState = System.Windows.Forms.CheckState.Unchecked;
            txtctlhighanglim[0].Text = Convert.ToString(0);
            txtctltargetang[0].Text = Convert.ToString(0);
            txtctllowanglim[0].Text = Convert.ToString(0);

            string nm = "Nm";
            LoadTorqueUnits(ref nm);

            cmdApply.Enabled = true;
            cmdReset.Enabled = true;

        }


        private bool ValidateData(ref string ErrMsg)
        {
            short nFastReqd = 0;
            short StepType = 0;
            ToolLib.ToolInfoType ToolParams = default(ToolLib.ToolInfoType);
            // First validate MFSCart-specific item(s)

            int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
            Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);
            nFastReqd = Convert.ToInt16(txtctlnumfastreqd[0].Text);

            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true); 

            if (nFastReqd <= 0)
            {
                ErrMsg = "# of Fasteners value is invalid.  Must be >0";
                return false;
            }



            // Now validate the parameters that will go to the TCM
            //
            ErrMsg = "";

            SetupParams[(int)VsCartParmIds.CARTID_SPINDLE_NAME] = "MFS II Cart Spindle";
            SetupParams[(int)VsCartParmIds.CARTID_PSET_NAME] = txtctldesc[0].Text;
            SetupParams[(int)VsCartParmIds.CARTID_CYCLE_MODE] = 0;
            // 0 = Cycle start with trigger only
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_UNITS] = cboUnitsList.Text;
            SetupParams[(int)VsCartParmIds.CARTID_TARGET_TORQUE] = Convert.ToSingle(txtctltargettq[0].Text);

            SetupParams[(int)VsCartParmIds.CARTID_THRESHOLD_TORQUE] = Convert.ToSingle(txtctlthresholdtq[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_CTL_REF_TORQUE] = Convert.ToSingle(txtctlcontrolreftq[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_HIGH_LIM] = Convert.ToSingle(txtctlhightqlim[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_LOW_LIM] = Convert.ToSingle(txtctllowtqlim[0].Text);

            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_TORQUE] = Convert.ToSingle(txtctldownshifttq[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_SPEED] = Convert.ToInt32(txtctldownshiftspeed[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_RUNDOWN_SPEED] = Convert.ToInt32(txtctlrundownspeed[0].Text);


            SetupParams[(int)VsCartParmIds.CARTID_DAS_ENABLE] = true;
            // Always turn on graphs
            SetupParams[(int)VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL] = true;
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_FILTER] = 3;
            // Always default this to 2**3 = average 8 samples

            short chkAngleEna = Convert.ToInt16(this.chkAngleEna.CheckState);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ENABLE] = Util.CheckboxToBoolean(ref chkAngleEna);
            SetupParams[(int)VsCartParmIds.CARTID_TARGET_ANGLE] = Convert.ToInt32(txtctltargetang[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT] = Convert.ToInt32(txtctlhighanglim[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_LOW_LIMIT] = Convert.ToInt32(txtctllowanglim[0].Text);
            SetupParams[(int)VsCartParmIds.CARTID_PREFASTENING_THRESHOLD] = Convert.ToSingle(txtctlprefastthresh[0].Text);

            short chkCCW = Convert.ToInt16(this.chkCCW.CheckState);
            SetupParams[(int)VsCartParmIds.CARTID_COUNTER_CLOCKWISE_ENABLE] = Util.CheckboxToBoolean(ref chkCCW);

            SetupParams[(int)VsCartParmIds.CARTID_COMMENT] = "MFS II Cart Downloaded these parameters";
            SetupParams[(int)VsCartParmIds.CARTID_INCOMPLETE_IS_REJECT] = false;
            // Default to incomplete cycle is not reject
            SetupParams[(int)VsCartParmIds.CARTID_DISABLE_CONTROL] = false;
            // Default to control enabled

            SetupParams[(int)VsCartParmIds.CARTID_PREVAILING_TORQUE_ADJUST] = false;
            SetupParams[(int)VsCartParmIds.CARTID_IOMAP_SEL] = eInterfaceEnums.CARTID_IOMAP_DEFAULT;
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_ADJUSTMENT] = 0.0;
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ADJUSTMENT] = 0.0;
            SetupParams[(int)VsCartParmIds.CARTID_DISABLE_PUSH_TO_START] = CartConfig.GenCfg.bDisablePushToStart;
            SetupParams[(int)VsCartParmIds.CARTID_HEADLIGHT_OPTION] = eInterfaceEnums.CARTID_HEADLIGHT_OPTION_DEFAULT;

            return true; 

        }


        private void cmdApply_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            string ErrMsg = null;

            if (!bSeqHasSteps)
                return;

            try
            {
                if (ValidateData(ref ErrMsg))
                {
                    var pos = StepsCtl.Recordset.AbsolutePosition;
                    WriteStepToRecord();
                    LoadData(pos);

                    //if (pos != ADODB.PositionEnum.adPosUnknown)
                    //{
                    //    dataGridView1.MultiSelect = false; 
                    //    dataGridView1.Rows[((int)pos) - 1].Selected = true;
                    //}

                    selectedStepAbsPos = ADODB.PositionEnum.adPosUnknown;

                    bChangesSaved = true;
                }
                else
                {
                    Interaction.MsgBox(ErrMsg, MsgBoxStyle.Exclamation, sTitle);
                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }

        private void cmdReset_Click(System.Object eventSender, System.EventArgs eventArgs)
        {

            if (!(StepsCtl.Recordset.RecordCount > 0))
                return;

            if (Interaction.MsgBox("Are you sure you want to restore this step's parameters from the database?", MsgBoxStyle.YesNo, sTitle) != MsgBoxResult.Yes)
            {
                return;
            }


            try
            {
                LoadStep();
                cmdApply.Enabled = false;
                cmdReset.Enabled = false;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }


        private void WriteStepToRecord()
        {
            bool bVal = false;

            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true); 

            try
            {
                if (this.tabEditSeqSteps.SelectedIndex == (short)TabEnums.TAB_SPECIAL_STEP_TYPE)
                {
                    StepsCtl.Recordset.Fields["Description"].Value = copyOfSeqDecription;
                }
                else
                {
                    StepsCtl.Recordset.Fields["Description"].Value = txtctldesc[0].Text;
                }

                int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
                Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

                StepsCtl.Recordset.Fields["NumberOfFasteners"].Value = txtctlnumfastreqd[0].Text;
                StepsCtl.Recordset.Fields["FastenerPartNum"].Value = txtctlfastpartnum[0].Text;
                StepsCtl.Recordset.Fields["UPC"].Value = txtctlupc[0].Text;
                StepsCtl.Recordset.Fields["FNA"].Value = txtctlfna[0].Text;
                StepsCtl.Recordset.Fields["HighTqLim"].Value = txtctlhightqlim[0].Text;
                StepsCtl.Recordset.Fields["TargetTorque"].Value = txtctltargettq[0].Text;
                StepsCtl.Recordset.Fields["LowTqLim"].Value = txtctllowtqlim[0].Text;
                StepsCtl.Recordset.Fields["ThresholdTk"].Value = txtctlthresholdtq[0].Text;
                StepsCtl.Recordset.Fields["CtlRefTq"].Value = txtctlcontrolreftq[0].Text;
                StepsCtl.Recordset.Fields["DownShiftSpd"].Value = txtctldownshiftspeed[0].Text;
                StepsCtl.Recordset.Fields["DownShiftTk"].Value = txtctldownshifttq[0].Text;
                StepsCtl.Recordset.Fields["RunDownSpd"].Value = txtctlrundownspeed[0].Text;
                StepsCtl.Recordset.Fields["Torque Filter"].Value = 3;
                short chkCCW = Convert.ToInt16(this.chkCCW.CheckState);
                StepsCtl.Recordset.Fields["CCW"].Value = Util.CheckboxToBoolean(ref chkCCW);
                short chkAngleEna = Convert.ToInt16(this.chkAngleEna.CheckState);
                StepsCtl.Recordset.Fields["AngleEnable"].Value = Util.CheckboxToBoolean(ref chkAngleEna);
                StepsCtl.Recordset.Fields["Ang_H"].Value = txtctlhighanglim[0].Text;
                StepsCtl.Recordset.Fields["TargetAng"].Value = txtctltargetang[0].Text;
                StepsCtl.Recordset.Fields["Ang_L"].Value = txtctllowanglim[0].Text;
                StepsCtl.Recordset.Fields["PreFasThres"].Value = txtctlprefastthresh[0].Text;
                StepsCtl.Recordset.Fields["TorqueUnits"].Value = cboUnitsList.Text;

                StepsCtl.Recordset.Update();
                StepsCtl.Update();
                
                SequencesCtl.Recordset.Fields["ModificationDate"].Value = DateTime.Now;
                SequencesCtl.Recordset.Update();

                cmdApply.Enabled = false;
                cmdReset.Enabled = false;
                StepsCtl.Recordset.Requery();
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }


        void dataGridView1_SelectionChanged(object sender, System.EventArgs e)
        {
            try
            {
                if (((DataGridView)sender).CurrentRow != null)
                {
                    int selectionIndex = Convert.ToInt32(((DataGridView)sender).CurrentRow.Cells[0].Value);
                    StepsCtl.Recordset.MoveFirst();
                    StepsCtl.Recordset.Move(selectionIndex - 1);
                    if (bSuppressLoadStep)
                    {
                        bSuppressLoadStep = false;
                        return;
                    }
                    LoadStep();
                    UpdateForAngleEnable();
                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }

        private void cmdAdd_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            short NewStepNum = 0;
            try
            {
                var _with8 = StepsCtl;

                if (bSeqHasSteps)
                {
                    StepsCtl.Recordset.MoveLast();
                    NewStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                    NewStepNum = Convert.ToInt16((NewStepNum + 1));
                }
                else
                {
                    NewStepNum = 1;
                }

                StepsCtl.Recordset.AddNew();
                LoadStepDefaults();
                StepsCtl.Recordset.Fields["SeqID"].Value = CurrSeqId;
                StepsCtl.Recordset.Fields["Step#"].Value = NewStepNum;
                WriteStepToRecord();

                // Now do a requery and move to the new record
                // **** Note: the requery appears to be necessary to
                //      ensure that the record is actually written;
                //      without the requery, updates to this record fail.
                //
                StepsCtl.Recordset.Requery();
                StepsCtl.Recordset.MoveFirst();
                while (!StepsCtl.Recordset.EOF)
                {
                    if (Convert.ToUInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= NewStepNum)
                        goto RefreshGrid;
                    StepsCtl.Recordset.MoveNext();
                }
                RefreshGrid:

                bSeqHasSteps = true;
                LoadData();
                UpdateEditButtons();
                return;
            }
            catch (Exception ex)
            {
                UpdateEditButtons();
                Module1.fRunSeqForm.DisplayException(ex);
            }
        }


        private void cmdInsert_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            short NewStepNum = 0;

            // If no steps exist, do an "Add"
            //
            if (!bSeqHasSteps)
            {
                cmdAdd_Click(cmdAdd, new System.EventArgs());
                return;
            }

            
            try
            {
                Cursor = System.Windows.Forms.Cursors.WaitCursor;

                var _with9 = StepsCtl;
                NewStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                newCopyStep = NewStepNum;
                // First increment all step #'s after the new step
                //
                StepsCtl.Recordset.MoveLast();
                int recordCount = StepsCtl.Recordset.RecordCount;
                while(recordCount > 0)
                {
                    if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) < NewStepNum)
                    {
                        goto IncrDone;
                    }
                    else
                    {
                        StepsCtl.Recordset.Fields["Step#"].Value = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) + 1;
                        StepsCtl.Recordset.MovePrevious();
                    }
                    recordCount--;
                }
                adjustRundownsStepNumber(1); 
            IncrDone:
                // Now add the new step, requery the recordset,
                // and move the bookmark to the new step
                //
                StepsCtl.Recordset.AddNew();
                LoadStepDefaults();
                StepsCtl.Recordset.Fields["SeqID"].Value = CurrSeqId;
                StepsCtl.Recordset.Fields["Step#"].Value = NewStepNum;
                WriteStepToRecord();
                StepsCtl.Recordset.Requery();
                StepsCtl.Recordset.MoveFirst();
                while (!StepsCtl.Recordset.EOF)
                {
                    if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= NewStepNum)
                        goto RefreshGrid;
                    StepsCtl.Recordset.MoveNext();
                }
            RefreshGrid:

                LoadData();
                UpdateEditButtons();
                Cursor = System.Windows.Forms.Cursors.Default;
                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                UpdateEditButtons();
                Cursor = System.Windows.Forms.Cursors.Default;
            }
            
        }


        private void cmdDelete_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            short DelStepNum = 0;
            object NewBookmark = null;
            try
            {
                if (!bSeqHasSteps)
                    return;

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this Step?", "Edit Sequence Steps", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }

                NewBookmark = System.DBNull.Value;

                Cursor = System.Windows.Forms.Cursors.WaitCursor;

                // Save step # of step we're deleting, and delete step
                //

                DelStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);

                var _with10 = StepsCtl;
                StepsCtl.Recordset.Delete();
                StepsCtl.Recordset.Requery();
                int recordCount = 1;
                while (StepsCtl.Recordset.RecordCount >= recordCount)
                {
                    if (Convert.ToUInt16(StepsCtl.Recordset.Fields["Step#"].Value) > DelStepNum)
                        StepsCtl.Recordset.Fields["Step#"].Value = Convert.ToUInt16(StepsCtl.Recordset.Fields["Step#"].Value) - 1;
                    StepsCtl.Recordset.MoveNext();
                    recordCount++;
                }
                adjustRundownsStepNumber(DelStepNum);

                if (StepsCtl.Recordset.RecordCount > 0)
                {
                    StepsCtl.Recordset.MoveFirst();
                    recordCount = 1;
                    while(recordCount <= StepsCtl.Recordset.RecordCount)
                    {
                        if (Convert.ToUInt16(StepsCtl.Recordset.Fields["Step#"].Value) > DelStepNum)
                        {
                            NewBookmark = StepsCtl.Recordset.Bookmark;
                            goto RefreshGrid;
                        }
                        StepsCtl.Recordset.MoveNext();
                        recordCount++;
                    }
                    StepsCtl.Recordset.MoveLast();
                    NewBookmark = StepsCtl.Recordset.Bookmark;
                }
            RefreshGrid:


                bSeqHasSteps = (StepsCtl.Recordset.RecordCount > 0);
                if (bSeqHasSteps)
                    StepsCtl.Recordset.Bookmark = NewBookmark;

                Cursor = System.Windows.Forms.Cursors.Default;
                UpdateEditButtons();
                LoadData();
                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                Cursor = System.Windows.Forms.Cursors.Default;
                UpdateEditButtons();
            }

        }


        private void CopyStepToClipBoard()
        {
            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
            Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true); 

            if (this.tabEditSeqSteps.SelectedIndex == (short)TabEnums.TAB_SPECIAL_STEP_TYPE)
            {
                ClipBoard.Desc = copyOfSeqDecription;
            }
            else
            {
                ClipBoard.Desc = txtctldesc[0].Text;
            }
            ClipBoard.NumFastReqd = Convert.ToInt32(txtctlnumfastreqd[0].Text);
            ClipBoard.FastPartNum = txtctlfastpartnum[0].Text;
            ClipBoard.UPC = txtctlupc[0].Text;
            ClipBoard.FNA = txtctlfna[0].Text;
            ClipBoard.HighTqLim = Convert.ToSingle(txtctlhightqlim[0].Text);
            ClipBoard.TargetTq = Convert.ToSingle(txtctltargettq[0].Text);
            ClipBoard.LowTqLim = Convert.ToSingle(txtctllowtqlim[0].Text);
            ClipBoard.ThresholdTq = Convert.ToSingle(txtctlthresholdtq[0].Text);
            ClipBoard.ControlRefTq = Convert.ToSingle(txtctlcontrolreftq[0].Text);
            ClipBoard.TqUnits = cboUnitsList.Text;
            ClipBoard.DownshiftSpeed = Convert.ToInt32(txtctldownshiftspeed[0].Text);
            ClipBoard.DownshiftTq = Convert.ToSingle(txtctldownshifttq[0].Text);
            ClipBoard.RundownSpeed = Convert.ToInt32(txtctlrundownspeed[0].Text);
            short chkCCW = Convert.ToInt16(this.chkCCW.CheckState);
            ClipBoard.CCW = Util.CheckboxToBoolean(ref chkCCW);
            short chkAngleEna = Convert.ToInt16(this.chkAngleEna.CheckState);
            ClipBoard.AngleEna = Util.CheckboxToBoolean(ref chkAngleEna);
            ClipBoard.HighAngLim = Convert.ToInt32(txtctlhighanglim[0].Text);
            ClipBoard.TargetAng = Convert.ToInt32(txtctltargetang[0].Text);
            ClipBoard.LowAngLim = Convert.ToInt32(txtctllowanglim[0].Text);

            ClipBoard.bLoaded = true;
            ClipBoard.bStepWasCut = false;

        }


        public void GetStepParamsFromFastLib()
        {
            int ctldesc = (int)CtlIDs.CTLID_Desc;
            Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

            int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
            Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

            int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
            Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

            int ctlcpsc = (int)CtlIDs.CTLID_CPSC;
            Control[] txtctlcpsc = this.Controls.Find("TxtBox_" + ctlcpsc, true);

            int ctlupc = (int)CtlIDs.CTLID_UPC;
            Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

            int ctlfna = (int)CtlIDs.CTLID_FNA;
            Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

            int ctlsheet = (int)CtlIDs.CTLID_Sheet;
            Control[] txtctlsheet = this.Controls.Find("TxtBox_" + ctlsheet, true);

            int ctloption1 = (int)CtlIDs.CTLID_Option1;
            Control[] txtctloption1 = this.Controls.Find("TxtBox_" + ctloption1, true);

            int ctloption2 = (int)CtlIDs.CTLID_Option2;
            Control[] txtctloption2 = this.Controls.Find("TxtBox_" + ctloption2, true);

            int ctlpart1 = (int)CtlIDs.CTLID_Part1;
            Control[] txtctlpart1 = this.Controls.Find("TxtBox_" + ctlpart1, true);

            int ctlpart2 = (int)CtlIDs.CTLID_Part2;
            Control[] txtctlpart2 = this.Controls.Find("TxtBox_" + ctlpart2, true);

            int ctlpicfile = (int)CtlIDs.CTLID_PicFile;
            Control[] txtctlpicfile = this.Controls.Find("TxtBox_" + ctlpicfile, true);

            int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
            Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

            int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
            Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

            int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
            Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

            int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
            Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

            int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
            Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

            int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
            Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

            int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
            Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

            int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
            Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

            int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
            Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

            int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
            Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

            int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
            Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

            int ctlprefastthresh = (int)CtlIDs.CTLID_PreFastThresh;
            Control[] txtctlprefastthresh = this.Controls.Find("TxtBox_" + ctlprefastthresh, true);

            int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
            Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

            int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
            Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

            int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
            Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

            int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
            Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

            int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
            Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

            int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
            Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

            int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
            Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

            int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
            Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

            int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
            Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

            int ctlspec = (int)CtlIDs.CTLID_Spec;
            Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

            int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
            Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);

            int ctldevicenum = (int)CtlIDs.CTLID_DeviceNum;
            Control[] txtctldevicenum = this.Controls.Find("TxtBox_" + ctldevicenum, true); 

            bool bVal = false;
            frmRunSeq fRunSeqForm=new frmRunSeq();
            var _with11 = this.FasteningOpsCtl;
            txtctldesc[0].Text = _with11.Recordset.Fields["Description"].Value.ToString();
            txtctlfastpartnum[0].Text = _with11.Recordset.Fields["FastenerPartNum"].Value.ToString();
            txtctlcpsc[0].Text = _with11.Recordset.Fields["CPSC"].Value.ToString();
            txtctlupc[0].Text = _with11.Recordset.Fields["UPC"].Value.ToString();
            txtctlfna[0].Text = _with11.Recordset.Fields["FNA"].Value.ToString();
            txtctlsheet[0].Text = _with11.Recordset.Fields["Sheet#"].Value.ToString();
            txtctloption1[0].Text = _with11.Recordset.Fields["Option1"].Value.ToString();
            txtctloption2[0].Text = _with11.Recordset.Fields["Option2"].Value.ToString();
            txtctlpart1[0].Text = _with11.Recordset.Fields["Part#1"].Value.ToString();
            txtctlpart2[0].Text = _with11.Recordset.Fields["Part#2"].Value.ToString();
            double HighTqLim=Convert.ToInt64(_with11.Recordset.Fields["HighTqLim"].Value);
            txtctlhightqlim[0].Text = fRunSeqForm.FmtTorque(ref HighTqLim);
            double TargetTorque=Convert.ToInt64(_with11.Recordset.Fields["TargetTorque"].Value);
            txtctltargettq[0].Text = fRunSeqForm.FmtTorque(ref TargetTorque);
            double LowTqLim=Convert.ToInt64(_with11.Recordset.Fields["LowTqLim"].Value);
            txtctllowtqlim[0].Text = fRunSeqForm.FmtTorque(ref LowTqLim);
            double ThresholdTk=Convert.ToInt64(_with11.Recordset.Fields["ThresholdTk"].Value);
            txtctlthresholdtq[0].Text = fRunSeqForm.FmtTorque(ref ThresholdTk);
            double CtlRefTq=Convert.ToInt64(_with11.Recordset.Fields["CtlRefTq"].Value);
            txtctlcontrolreftq[0].Text = fRunSeqForm.FmtTorque(ref CtlRefTq);
            txtctldownshiftspeed[0].Text = Conversion.Str(_with11.Recordset.Fields["DownShiftSpd"].Value);
            double DownShiftTk=Convert.ToInt64(_with11.Recordset.Fields["DownShiftTk"].Value);
            txtctldownshifttq[0].Text = fRunSeqForm.FmtTorque(ref DownShiftTk);
            txtctlrundownspeed[0].Text = Conversion.Str(_with11.Recordset.Fields["RunDownSpd"].Value);
            bool ccw=Convert.ToBoolean(_with11.Recordset.Fields["CCW"].Value);
            this.chkCCW.CheckState = (CheckState)Util.BooleanToCheckbox(ref ccw);
            bool AngleEnable=Convert.ToBoolean(_with11.Recordset.Fields["AngleEnable"].Value);
            this.chkAngleEna.CheckState = (CheckState)Util.BooleanToCheckbox(ref AngleEnable);
            txtctlhighanglim[0].Text = _with11.Recordset.Fields["Ang_H"].Value.ToString();
            txtctltargetang[0].Text = _with11.Recordset.Fields["TargetAng"].Value.ToString();
            txtctllowanglim[0].Text = _with11.Recordset.Fields["Ang_L"].Value.ToString();
            double PreFasThres=Convert.ToDouble(_with11.Recordset.Fields["PreFasThres"].Value);
            txtctlprefastthresh[0].Text = fRunSeqForm.FmtTorque(ref PreFasThres);
            string TorqueUnits=_with11.Recordset.Fields["TorqueUnits"].Value.ToString();
            LoadTorqueUnits(ref TorqueUnits);

            cmdApply.Enabled = true;
            cmdReset.Enabled = true;
            UpdateForAngleEnable();

        }


        private void adjustRundownsStepNumber(short threshold)
        {
            ADODB.Connection DbaseConnection = default(ADODB.Connection);
            DbaseConnection = new ADODB.Connection();
            string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.BuildDataPath + Module1.fRunSeqForm.CurrBuild + ".DS7BuildData.accdb" + CartConfig.CONN_STR_PART2;
            DbaseConnection.Open(sConnect);
            int recordCount = StepsCtl.Recordset.RecordCount;
            StepsCtl.Recordset.MoveFirst();
            while (recordCount > 0)
            {
                if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= threshold)
                {
                    string commandtext = "UPDATE [Rundowns] SET [Step#] = " + StepsCtl.Recordset.Fields["Step#"].Value.ToString() + " WHERE [StepID] = " + StepsCtl.Recordset.Fields["StepID"].Value.ToString() + ";";
                    object recordaffected = new object();
                    int options = -1;
                    try
                    {
                        DbaseConnection.Execute(commandtext, out recordaffected, options);
                    }
                    catch (Exception ex)
                    {
                        Module1.fRunSeqForm.DisplayException(ex);
                    }
                }
                StepsCtl.Recordset.MoveNext();
                recordCount--;
            }
            DbaseConnection.Close();
            DbaseConnection = null;
        }

        private void cmdCut_Click(System.Object eventSender, System.EventArgs eventArgs)
        {

            short CutStepNum = 0;
            object NewBookmark = null;

            try
            {
                if (!bSeqHasSteps)
                    return;

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to cut this Step?", "Edit Sequence Steps", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }

                // If we already have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before "Cut"ting another one.
                //
                if (ClipBoard.bLoaded & ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }


                Cursor = System.Windows.Forms.Cursors.WaitCursor;
                // Show hourglass while we're working
                //StepsGrid.Close();
                // Close grid while we're deleting

                // To do a "Cut", we simply set the Step# in the record to -1 so it
                // it won't be displayed in the grid.  We do not actually copy the
                // Step to the ClipBoard.
                //
                // ** We do not delete the record for the "Cut" Step, because we need
                //    to preserve its StepId to reuse if we paste the record into a new Step#.
                //
                // Decrement Step#'s of all following steps
                //
                //
                ClipBoard.bLoaded = true;
                ClipBoard.bStepWasCut = true;
                NewBookmark = System.DBNull.Value;
                var fChangeParamsDlg = StepsCtl;
                CutStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                StepsCtl.Recordset.Fields["Step#"].Value = -1;
                // Mark the record as being "Cut" by setting Step# to -1
                StepsCtl.Recordset.MoveNext();
                int recordCount = StepsCtl.Recordset.RecordCount - CutStepNum;
                NewBookmark = StepsCtl.Recordset.RecordCount;

                
                while(recordCount  > 0)
                {
                    if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) > CutStepNum)
                        StepsCtl.Recordset.Fields["Step#"].Value = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) - 1;
                    StepsCtl.Recordset.MoveNext();
                    recordCount--;
                }

                adjustRundownsStepNumber(CutStepNum);

                StepsCtl.Recordset.Requery();
                if (CutStepNum > StepsCtl.Recordset.RecordCount)
                {
                    CutStepNum = (short)StepsCtl.Recordset.RecordCount;
                }

                if (StepsCtl.Recordset.RecordCount > 0)
                {
                    StepsCtl.Recordset.MoveFirst();
                    while (!StepsCtl.Recordset.EOF)
                    {
                        if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= CutStepNum)
                        {
                            NewBookmark = StepsCtl.Recordset.Bookmark;
                            goto RefreshGrid;
                        }
                        StepsCtl.Recordset.MoveNext();
                    }
                    StepsCtl.Recordset.MoveLast();
                    NewBookmark = StepsCtl.Recordset.Bookmark;
                }
            RefreshGrid:


                bSeqHasSteps = (StepsCtl.Recordset.RecordCount > 0);
                if (bSeqHasSteps)
                    StepsCtl.Recordset.Bookmark = NewBookmark;
                LoadData();
                Cursor = System.Windows.Forms.Cursors.Default;
                UpdateEditButtons();

                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                Cursor = System.Windows.Forms.Cursors.Default;
                UpdateEditButtons();
            }


        }


        private void cmdCopy_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            try
            {
                // If we already have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before "Copy"ing another to the clipboard.
                //
                if (ClipBoard.bLoaded & ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }

                CopyStepToClipBoard();
                UpdateEditButtons();
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                Cursor = System.Windows.Forms.Cursors.Default;
                UpdateEditButtons();
            }
        }


        private void DeleteCutStep()
        {
            short CurrStepNum = 0;
            ADODB.Connection DbaseConnection = default(ADODB.Connection);


            try
            {
                Cursor = System.Windows.Forms.Cursors.WaitCursor;
                // Show hourglass while we're working
                //StepsGrid.Close();
                // Close grid while we're deleting

                if (StepsCtl.Recordset.RecordCount > 0)
                {
                    CurrStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                }

                // Delete "Cut" Step by deleting record with Step# = -1
                //
                DbaseConnection = new ADODB.Connection();
                DbaseConnection.Open(sCurrConnect);
                string commandtext = "DELETE FROM Steps WHERE [Step#] < 0";
                object recordaffected = new object();
                int options = -1;
                DbaseConnection.Execute(commandtext, out recordaffected, options);
                DbaseConnection.Close();
                DbaseConnection = null;

                // Reopen Step recordset and move to pasted record.
                //
                OpenStepTable();
                var _with13 = StepsCtl;
                bSeqHasSteps = (StepsCtl.Recordset.RecordCount > 0);
                if (bSeqHasSteps)
                {
                    StepsCtl.Recordset.MoveFirst();
                    while (!StepsCtl.Recordset.EOF)
                    {
                        if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) == CurrStepNum)
                            break;
                        StepsCtl.Recordset.MoveNext();
                    }
                    if(StepsCtl.Recordset.EOF)
                    {
                        StepsCtl.Recordset.MoveFirst();
                    }
                }

                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
                Cursor = System.Windows.Forms.Cursors.Default;
                return;
            }
            catch (Exception ex)
            {
                if ((DbaseConnection != null))
                {
                    if (DbaseConnection.State == (int)ADODB.ObjectStateEnum.adStateOpen)
                    {
                        DbaseConnection.Close();
                    }
                    DbaseConnection = null;
                }
                Module1.fRunSeqForm.DisplayException(ex);
                Cursor = System.Windows.Forms.Cursors.Default;
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
            }

        }


        private void PasteStepThatWasCut()
        {
            short NewStepNum = 0;
            object NewBookmark = null;

            // If we're pasting in a record that has been "Cut",
            // we never deleted the record so we don't need to insert.
            try
            {
                Cursor = System.Windows.Forms.Cursors.WaitCursor;

                var _with14 = StepsCtl;
                // Save the Current Step#
                //
                NewStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                StepsCtl.Recordset.Requery();
                System.Data.OleDb.OleDbDataAdapter oleAdapter1 = new System.Data.OleDb.OleDbDataAdapter();
                DataTable dataTable1 = new DataTable();
                oleAdapter1.Fill(dataTable1, StepsCtl.Recordset);
                // Increment the Step# of the current Step and all following Steps
                //
                int recordCount = 1;
                while(recordCount <= StepsCtl.Recordset.RecordCount)
                {
                    if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= NewStepNum)
                        StepsCtl.Recordset.Fields["Step#"].Value = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) + 1;
                    StepsCtl.Recordset.MoveNext();
                    recordCount++;
                }

                StepsCtl.Recordset.Requery();


                System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
                DataTable dataTable = new DataTable();
                oleAdapter.Fill(dataTable, StepsCtl.Recordset);

                // Now Reopen the Recordset with all steps, including the "Cut" step.
                //
                OpenStepTableWithAllSteps();

                // Now "Paste" in the "Cut" record by setting its Step# to the new Step#
                //
                StepsCtl.Recordset.MoveFirst();
                while (!StepsCtl.Recordset.EOF)
                {
                    if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) < 0)
                    {
                        StepsCtl.Recordset.Fields["Step#"].Value = NewStepNum;
                        goto StepNumSet;
                    }
                    StepsCtl.Recordset.MoveNext();
                }
            StepNumSet:

                adjustRundownsStepNumber((short)(NewStepNum));

                StepsCtl.Recordset.Resync();
                // Now open the Recordset again, with the normal filter for Step#s < 0
                //
                OpenStepTable();

                // Now move to the newly-pasted Step record
                //
                if (StepsCtl.Recordset.RecordCount > 0)
                {
                    StepsCtl.Recordset.MoveFirst();
                    while (!StepsCtl.Recordset.EOF)
                    {
                        if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= NewStepNum)
                        {
                            NewBookmark = StepsCtl.Recordset.Bookmark;
                            goto RefreshGrid;
                        }
                        StepsCtl.Recordset.MoveNext();
                    }
                    StepsCtl.Recordset.MoveLast();
                    NewBookmark = StepsCtl.Recordset.Bookmark;
                }
            RefreshGrid:


                bSeqHasSteps = (StepsCtl.Recordset.RecordCount > 0);
                if (bSeqHasSteps)
                    StepsCtl.Recordset.Bookmark = NewBookmark;

                Cursor = System.Windows.Forms.Cursors.Default;
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
                UpdateEditButtons();
                return;
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
                Cursor = System.Windows.Forms.Cursors.Default;
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
                UpdateEditButtons();
                return;
            }
        }

        int newCopyStep;
        private void cmdPaste_Click(System.Object eventSender, System.EventArgs eventArgs)
        {
            try
            {
                NonFasteningStep Op = default(NonFasteningStep);

                Op = new NonFasteningStep();

                // If we're pasting in a record that has been "Cut",
                // we never deleted the record so we don't need to insert.

                int ctldesc = (int)CtlIDs.CTLID_Desc;
                Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

                int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
                Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);

                int ctlfastpartnum = (int)CtlIDs.CTLID_FastPartNum;
                Control[] txtctlfastpartnum = this.Controls.Find("TxtBox_" + ctlfastpartnum, true);

                int ctlupc = (int)CtlIDs.CTLID_UPC;
                Control[] txtctlupc = this.Controls.Find("TxtBox_" + ctlupc, true);

                int ctlfna = (int)CtlIDs.CTLID_FNA;
                Control[] txtctlfna = this.Controls.Find("TxtBox_" + ctlfna, true);

                int ctlhightqlim = (int)CtlIDs.CTLID_HighTqLim;
                Control[] txtctlhightqlim = this.Controls.Find("TxtBox_" + ctlhightqlim, true);

                int ctltargettq = (int)CtlIDs.CTLID_TargetTq;
                Control[] txtctltargettq = this.Controls.Find("TxtBox_" + ctltargettq, true);

                int ctllowtqlim = (int)CtlIDs.CTLID_LowTqLim;
                Control[] txtctllowtqlim = this.Controls.Find("TxtBox_" + ctllowtqlim, true);

                int ctlthresholdtq = (int)CtlIDs.CTLID_ThresholdTq;
                Control[] txtctlthresholdtq = this.Controls.Find("TxtBox_" + ctlthresholdtq, true);

                int ctlcontrolreftq = (int)CtlIDs.CTLID_ControlRefTq;
                Control[] txtctlcontrolreftq = this.Controls.Find("TxtBox_" + ctlcontrolreftq, true);

                int ctldownshiftspeed = (int)CtlIDs.CTLID_DownshiftSpeed;
                Control[] txtctldownshiftspeed = this.Controls.Find("TxtBox_" + ctldownshiftspeed, true);

                int ctldownshifttq = (int)CtlIDs.CTLID_DownshiftTq;
                Control[] txtctldownshifttq = this.Controls.Find("TxtBox_" + ctldownshifttq, true);

                int ctlrundownspeed = (int)CtlIDs.CTLID_RundownSpeed;
                Control[] txtctlrundownspeed = this.Controls.Find("TxtBox_" + ctlrundownspeed, true);

                int ctlhighanglim = (int)CtlIDs.CTLID_HighAngLim;
                Control[] txtctlhighanglim = this.Controls.Find("TxtBox_" + ctlhighanglim, true);

                int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
                Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

                int ctllowanglim = (int)CtlIDs.CTLID_LowAngLim;
                Control[] txtctllowanglim = this.Controls.Find("TxtBox_" + ctllowanglim, true);

                int ctlselftaphigh = (int)CtlIDs.CTLID_SelfTapHigh;
                Control[] txtctlselftaphigh = this.Controls.Find("TxtBox_" + ctlselftaphigh, true);

                int ctlselftaplow = (int)CtlIDs.CTLID_SelfTapLow;
                Control[] txtctlselftaplow = this.Controls.Find("TxtBox_" + ctlselftaplow, true);

                int ctlselftapendang = (int)CtlIDs.CTLID_SelfTapEndAng;
                Control[] txtctlselftapendang = this.Controls.Find("TxtBox_" + ctlselftapendang, true);

                int ctlprevtqhigh = (int)CtlIDs.CTLID_PrevTqHigh;
                Control[] txtctlprevtqhigh = this.Controls.Find("TxtBox_" + ctlprevtqhigh, true);

                int ctlprevtqlow = (int)CtlIDs.CTLID_PrevTqLow;
                Control[] txtctlprevtqlow = this.Controls.Find("TxtBox_" + ctlprevtqlow, true);

                int ctlprevtqang1 = (int)CtlIDs.CTLID_PrevTqAng1;
                Control[] txtctlprevtqang1 = this.Controls.Find("TxtBox_" + ctlprevtqang1, true);

                int ctlprevtqang2 = (int)CtlIDs.CTLID_PrevTqAng2;
                Control[] txtctlprevtqang2 = this.Controls.Find("TxtBox_" + ctlprevtqang2, true);

                int ctlsockpartnum = (int)CtlIDs.CTLID_SockPartNum;
                Control[] txtctlsockpartnum = this.Controls.Find("TxtBox_" + ctlsockpartnum, true);

                int ctlsockloc = (int)CtlIDs.CTLID_SockLoc;
                Control[] txtctlsockloc = this.Controls.Find("TxtBox_" + ctlsockloc, true);

                int ctlspec = (int)CtlIDs.CTLID_Spec;
                Control[] txtctlspec = this.Controls.Find("TxtBox_" + ctlspec, true);

                int ctltolerance = (int)CtlIDs.CTLID_Tolerance;
                Control[] txtctltolerance = this.Controls.Find("TxtBox_" + ctltolerance, true);


                if (ClipBoard.bStepWasCut)
                {
                    PasteStepThatWasCut();
                    LoadData();
                    return;
                }


                // If record wasn't "Cut", we insert a new one for pasting into
                //
                cmdInsert_Click(cmdInsert, new System.EventArgs());

                StepsCtl.Recordset.Move(newCopyStep - 1);

                frmRunSeq fRunSeqForm = Module1.fRunSeqForm;

                txtctldesc[0].Text = "Copy of " + ClipBoard.Desc.ToString();
                copyOfSeqDecription = txtctldesc[0].Text;

                txtctlnumfastreqd[0].Text = Conversion.Str(ClipBoard.NumFastReqd);
                txtctlfastpartnum[0].Text = ClipBoard.FastPartNum.ToString();
                txtctlupc[0].Text = ClipBoard.UPC.ToString();
                txtctlfna[0].Text = ClipBoard.FNA.ToString();
                double HighTqLim = Convert.ToInt64(ClipBoard.HighTqLim);
                txtctlhightqlim[0].Text = fRunSeqForm.FmtTorque(ref HighTqLim);
                double TargetTq = Convert.ToInt64(ClipBoard.TargetTq);
                txtctltargettq[0].Text = fRunSeqForm.FmtTorque(ref TargetTq);
                double LowTqLim = Convert.ToInt64(ClipBoard.LowTqLim);
                txtctllowtqlim[0].Text = fRunSeqForm.FmtTorque(ref LowTqLim);
                double ThresholdTq = Convert.ToInt64(ClipBoard.ThresholdTq);
                txtctlthresholdtq[0].Text = fRunSeqForm.FmtTorque(ref ThresholdTq);
                double ControlRefTq = Convert.ToInt64(ClipBoard.ControlRefTq);
                txtctlcontrolreftq[0].Text = fRunSeqForm.FmtTorque(ref ControlRefTq);
                string TqUnits = (string)(ClipBoard.TqUnits);
                LoadTorqueUnits(ref TqUnits);
                txtctldownshiftspeed[0].Text = Conversion.Str(ClipBoard.DownshiftSpeed);
                double DownshiftTq = Convert.ToInt64(ClipBoard.DownshiftTq);
                txtctldownshifttq[0].Text = fRunSeqForm.FmtTorque(ref DownshiftTq);
                txtctlrundownspeed[0].Text = Conversion.Str(ClipBoard.RundownSpeed);
                bool CCW = Convert.ToBoolean(ClipBoard.CCW);
                this.chkCCW.CheckState = (CheckState)Util.BooleanToCheckbox(ref CCW);
                bool AngleEna = Convert.ToBoolean(ClipBoard.AngleEna);
                this.chkAngleEna.CheckState = (CheckState)Util.BooleanToCheckbox(ref AngleEna);
                txtctlhighanglim[0].Text = ClipBoard.HighAngLim.ToString();
                txtctltargetang[0].Text = ClipBoard.TargetAng.ToString();
                txtctllowanglim[0].Text = ClipBoard.LowAngLim.ToString();

                WriteStepToRecord();
                LoadData();
                UpdateEditButtons();

            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }



        private void UpdateEditButtons()
        {

            if (bSeqOpen)
            {
                this.cmdAdd.Enabled = true;
            }
            else
            {
                this.cmdAdd.Enabled = false;
            }

            if (bSeqHasSteps)
            {
                this.cmdInsert.Enabled = true;
                this.cmdDelete.Enabled = true;

                this.cmdCut.Enabled = true;
                this.cmdCopy.Enabled = true;
                if (ClipBoard.bLoaded)
                {
                    this.cmdPaste.Enabled = true;
                }
                else
                {
                    this.cmdPaste.Enabled = false;
                }
                if (cmdApply.Enabled)
                {
                    cmdReset.Enabled = true;
                }
                else
                {
                    cmdReset.Enabled = false;
                }
            }
            else
            {
                this.cmdInsert.Enabled = false;
                this.cmdDelete.Enabled = false;
                this.cmdCut.Enabled = false;
                this.cmdCopy.Enabled = false;
                this.cmdPaste.Enabled = false;
                cmdReset.Enabled = false;
            }

        }


        private void UpdateForAngleEnable()
        {
            try
            {
                int ctltargetang = (int)CtlIDs.CTLID_TargetAng;
                Control[] txtctltargetang = this.Controls.Find("TxtBox_" + ctltargetang, true);

                int ctlHighAnglim = (int)CtlIDs.CTLID_HighAngLim;
                Control[] txtCtlhighanglim = this.Controls.Find("TxtBox_" + ctlHighAnglim, true);

                int ctlLowAngLim = (int)CtlIDs.CTLID_LowAngLim;
                Control[] txtCtllowlim = this.Controls.Find("TxtBox_" + ctlLowAngLim, true);

                if (chkAngleEna.CheckState == (CheckState)1)
                {
                    this.lblHighAngLim.Visible = true;
                    this.lblTargetAng.Visible = true;
                    this.lblLowAngLim.Visible = true;
                    txtctltargetang[0].Visible = true;
                    txtCtlhighanglim[0].Visible = true;
                    txtCtllowlim[0].Visible = true;
                }
                else
                {
                    this.lblHighAngLim.Visible = false;
                    this.lblTargetAng.Visible = false;
                    this.lblLowAngLim.Visible = false;
                    txtctltargetang[0].Visible = false;
                    txtCtlhighanglim[0].Visible = false;
                    txtCtllowlim[0].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }
        }


        private void TxtBox_TextChanged(System.Object eventSender, System.EventArgs eventArgs)
        {
            try
            {
                int ctldesc = (int)CtlIDs.CTLID_Desc;
                Control[] txtctldesc = this.Controls.Find("TxtBox_" + ctldesc, true);

                int ctlnfdesc = (int)CtlIDs.CTLID_NF_DESC;
                Control[] txtctlnfdesc = this.Controls.Find("TxtBox_" + ctlnfdesc, true);

                int ctlstartingstepnbr = (int)CtlIDs.CTLID_StartingStepNbr;
                Control[] txtctlstartingstepnbr = this.Controls.Find("TxtBox_" + ctlstartingstepnbr, true);

                int ctlnbrsteps = (int)CtlIDs.CTLID_NbrSteps;
                Control[] txtctlnbrsteps = this.Controls.Find("TxtBox_" + ctlnbrsteps, true);
                string txtname = ((TextBox)eventSender).Name;

                if (txtname == "TxtBox_39")
                {
                    int a = 0;
                }
                short Index = Convert.ToInt16(txtname.Substring(txtname.IndexOf('_') + 1));

                if (bSuppressEvents)
                    return;
                if (Index == (short)CtlIDs.CTLID_StartingStepNbr)
                {

                    try
                    {
                        NonFasteningStartingNbr = Convert.ToInt16(txtctlstartingstepnbr[0].Text);
                        if (NonFasteningStartingNbr < 1)
                        {
                            NonFasteningStartingNbr = 1;
                        }
                    }
                    catch (Exception)
                    {
                        NonFasteningStartingNbr = 1;
                    }


                }
                if (Index == (short)CtlIDs.CTLID_NbrSteps)
                {
                    try
                    {
                        NonFasteningNbrSteps = Convert.ToInt16(txtctlnbrsteps[0].Text);
                        if (NonFasteningNbrSteps < 1)
                        {
                            NonFasteningNbrSteps = 1;
                        }
                    }
                    catch (Exception)
                    {
                        NonFasteningNbrSteps = 25;
                    }


                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

            if (cmdApply.Enabled)
                return;
            cmdApply.Enabled = true;
            cmdReset.Enabled = true;
        }

        private void cboToolList_SelectedIndexChanged(System.Object eventSender, System.EventArgs eventArgs)
        {
            if (cmdApply.Enabled)
                return;
            cmdApply.Enabled = true;
            cmdReset.Enabled = true;
        }


        private void cboUnitsList_SelectedIndexChanged(System.Object eventSender, System.EventArgs eventArgs)
        {
            if (cmdApply.Enabled)
                return;
            cmdApply.Enabled = true;
            cmdReset.Enabled = true;
        }


        private void chkCCW_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
        {
            if (cmdApply.Enabled)
                return;
            cmdApply.Enabled = true;
            cmdReset.Enabled = true;
        }

        private void chkAngleEna_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
        {
            cmdApply.Enabled = true;
            cmdReset.Enabled = true;

            UpdateForAngleEnable();
        }



        private void TxtBox_Validating(System.Object eventSender, System.ComponentModel.CancelEventArgs eventArgs)
        {
            bool Cancel = eventArgs.Cancel;
            try
            {
                short Index = Convert.ToInt16(((TextBox)eventSender).Name.Substring(((TextBox)eventSender).Name.IndexOf('_') + 1));
                switch (Index)
                {

                    // These parameters are character strings
                    //
                    case (short)CtlIDs.CTLID_Desc:
                    case (short)CtlIDs.CTLID_DescCopy1:
                    case (short)CtlIDs.CTLID_FastPartNum:
                    case (short)CtlIDs.CTLID_CPSC:
                    case (short)CtlIDs.CTLID_UPC:
                    case (short)CtlIDs.CTLID_FNA:
                    case (short)CtlIDs.CTLID_Sheet:
                    case (short)CtlIDs.CTLID_Option1:
                    case (short)CtlIDs.CTLID_Option2:
                    case (short)CtlIDs.CTLID_Part1:
                    case (short)CtlIDs.CTLID_Part2:
                    case (short)CtlIDs.CTLID_PicFile:
                    case (short)CtlIDs.CTLID_SockPartNum:
                    case (short)CtlIDs.CTLID_SockLoc:
                    case (short)CtlIDs.CTLID_NF_DESC:

                        Cancel = false;
                        break;

                    case (short)CtlIDs.CTLID_DeviceNum:
                        string controlName = "TxtBox_" + Index;
                        if (!Information.IsNumeric(this.Controls.Find(controlName, true)[0].Text))
                        {
                            Interaction.MsgBox("This parameter must be numeric" + "" + sTitle);
                            Cancel = true;
                        }
                        else
                        {
                            Cancel = false;
                        }

                        if (Util.CheckForTab())
                            TxtBox[(short)CtlIDs.CTLID_DescCopy1].Focus();
                        break;

                    // All other parameters must be numeric
                    //
                    default:
                        string controlName1 = "TxtBox_" + Index;
                        if (!Information.IsNumeric(this.Controls.Find(controlName1, true)[0].Text))
                        {
                            Interaction.MsgBox("This parameter must be numeric" + "" + sTitle);
                            Cancel = true;
                        }
                        else
                        {
                            Cancel = false;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

            eventArgs.Cancel = Cancel;
        }


        public void ShowFasteningSettings(ref bool bOn)
        {
            short i = 0;

            try
            {
                Label2.Visible = bOn;
                Label24.Visible = bOn;
                Label25.Visible = bOn;
                Label26.Visible = bOn;
                Label27.Visible = bOn;
                Label28.Visible = bOn;
                Label29.Visible = bOn;
                Label30.Visible = bOn;
                Label31.Visible = bOn;
                Label32.Visible = bOn;
                Label45.Visible = bOn;
                lblHighAngLim.Visible = bOn;
                lblTargetAng.Visible = bOn;
                lblLowAngLim.Visible = bOn;

                chkCCW.Visible = bOn;
                chkAngleEna.Visible = bOn;

                cboUnitsList.Visible = bOn;

                int ctlnfdesc = (int)CtlIDs.CTLID_NF_DESC;
                Control[] txtctlnfdesc = this.Controls.Find("TxtBox_" + ctlnfdesc, true);
                txtctlnfdesc[0].Enabled = bOn;

                int ctlnumfastreqd = (int)CtlIDs.CTLID_NumFastReqd;
                Control[] txtctlnumfastreqd = this.Controls.Find("TxtBox_" + ctlnumfastreqd, true);
                txtctlnumfastreqd[0].Visible = bOn;
                for (i = 11; i <= 33; i++)
                {
                    Control[] txtbox = this.Controls.Find("TxtBox_" + i, true);
                    txtbox[0].Visible = bOn;
                }
            }
            catch (Exception ex)
            {
                Module1.fRunSeqForm.DisplayException(ex);
            }

        }
    }
}
