using DS7Cart;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.VisualBasic.Compatibility.VB6;
using System.ComponentModel;

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for EditSequenceControl.xaml
    /// </summary>
    public partial class EditSequenceControl : UserControl
    {
        string CurrSeqLibFile;

        public string sCurrConnect;
        string CurrSeqId;
        public string UpdatedStepNumber; 
        bool bSeqOpen;
        bool bSeqHasSteps;

        EditSequenceDataModel model = EditSequenceDataModel.GetInstance();
        ClipBoardType ClipBoard;

        const string copyOfSeqDecription = "Special Type";

        ADODB.PositionEnum selectedStepAbsPos = ADODB.PositionEnum.adPosUnknown;

        // Base string for form's caption
        const string sTitle = "Edit Sequence";

        // Array for validating params through ValidateTCMParams
        object[] SetupParams = new object[(int)VsCartParmIds.NBR_CART_PARMS + 1];


        bool bSuppressLoadStep;
        bool bChangesSaved;

        public EditSequenceControl()
        {
            InitializeComponent();

            DataContext = model;
        }

        public void OnCloseEditSequenceControl(object sender, CloseEventArgs e)
        {
            btnClose_Click(sender, null); 
        }

        public void Initialize()
        {
            InitComboBoxWithTorqueUnits();
            bSeqOpen = false;
            bSeqHasSteps = false;

            model.PropertyChanged -= OnModelChanges;

            try
            {
                CurrSeqLibFile = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";

                modDatabase.CheckForDatabaseUpdate();

                model.DescriptionLabel = CartConfig.STR_DESCRIPTION;


                // Open Sequences table in current Sequence Library
                //
                sCurrConnect = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + CurrSeqLibFile + ";Persist Security Info=False";
                if (!OpenSeqTable())
                {
                    Interaction.MsgBox("Cannot open Sequences table in Sequence Library \"" + CurrSeqLibFile + "\"" + "" + sTitle);
                }

                // Select Sequence for editing; If specified selection not found, select 1st Seq by default
                //
                if (SequencesCtl.Recordset.RecordCount > 0)
                {
                    SequencesCtl.Recordset.MoveFirst();
                    if (SequencesCtl.Recordset.RecordCount == 1)
                        goto FoundSeq;
                    int recordcount = 0;

                    while (recordcount <= SequencesCtl.Recordset.RecordCount)
                    {
                        if ((int)SequencesCtl.Recordset.Fields["SeqID"].Value == App.CurrEdit_SeqId)
                        {

                            goto FoundSeq;
                        }
                        SequencesCtl.Recordset.MoveNext();
                        ++recordcount; 
                    }
                    SequencesCtl.Recordset.MoveFirst();
                FoundSeq:
                    // Didn't find it.  Move to 1st seq
                    CurrSeqId = (string)SequencesCtl.Recordset.Fields["SeqID"].Value.ToString();
                    bSeqOpen = true;
                }
                // load values to seq tables textboxes
                model.Vehicle = SequencesCtl.Recordset.Fields["Category1Label"].Value.ToString();
                model.ModelYear = SequencesCtl.Recordset.Fields["Category2Label"].Value.ToString();
                model.BuildType = SequencesCtl.Recordset.Fields["Category3Label"].Value.ToString();
                model.Area = SequencesCtl.Recordset.Fields["Category4Label"].Value.ToString();
                model.Description = SequencesCtl.Recordset.Fields["Description"].Value.ToString();

                if (bSeqOpen)
                {
                    // Open steps for current sequence & load first step into form
                    //
                    if (OpenStepTable())
                    {
                        if (StepsCtl.Recordset.RecordCount > 0)
                        {
                            int recordsCount = 0;
                            StepsCtl.Recordset.MoveFirst();
                            while (recordsCount <= StepsCtl.Recordset.RecordCount)
                            {
                                if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) == App.CurrEdit_Step)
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
                    catch (Exception ex)
                    {
                        DisplayException(ex);
                    }


                }

                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;

                LoadData();

                if(model.CurrentStep?.Length > 0)
                {
                    int st = -1;
                    Int32.TryParse(model.CurrentStep, out st); 
                    if(st > 0)
                    {
                        try
                        {
                            stepTable.SelectedIndex = st - 1;
                            stepTable.Focus();
                        }
                        catch (Exception)
                        {
                        }
                    }
                }

                return;
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            model.PropertyChanged += OnModelChanges;
        }

        private void OnModelChanges(object sender, PropertyChangedEventArgs e)
        {
            if(sender != null)
            {
                INotifyPropertyChanged aModel = null;
                UserControl subCtrl = null;
                try
                {
                    aModel = sender as INotifyPropertyChanged;
                }
                catch(Exception) {
                }
                if(aModel == null)
                {
                    try
                    {
                        subCtrl = sender as UserControl;
                    }
                    catch (Exception)
                    {
                    }
                }
                else
                {
                    model.ChangedExternally = true;
                    UpdateEditButtons(); 
                }
            }
        }

        private void InitComboBoxWithTorqueUnits()
        {
            model.PropertyChanged -= OnModelChanges;
            model.TorqueUnits.Clear();
            model.TorqueUnits.Add("Nm");
            model.TorqueUnits.Add("kgm");
            model.TorqueUnits.Add("kgcm");
            model.TorqueUnits.Add("lb-ft");
            model.TorqueUnits.Add("lb-in");
            model.TorqueUnits.Add("oz-in");
            model.PropertyChanged += OnModelChanges;
        }

        void LoadData(ADODB.PositionEnum pos = ADODB.PositionEnum.adPosUnknown)
        {
            model.PropertyChanged -= OnModelChanges;
            try
            {
                System.Data.OleDb.OleDbDataAdapter oleAdapter = new System.Data.OleDb.OleDbDataAdapter();
                DataTable dataTable = new DataTable();
                oleAdapter.Fill(dataTable, StepsCtl.Recordset);

                model.EditStepTable.Clear();
                selectedStepAbsPos = pos;

                foreach(DataRow dr in dataTable.Rows)
                {
                    model.EditStepTable.Add(new DS7TrqCartWpf.TableModel
                    {
                        Step = dr["Step#"].ToString(),
                        Fastener = dr["fastenerpartnum"].ToString(),
                        Description = dr["Description"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
            model.PropertyChanged += OnModelChanges;

            model.ChangedExternally = false;
        }

        public ADODC SequencesCtl = new ADODC();
        public ADODC StepsCtl = new ADODC();


        public bool OpenSeqTable()
        {
            string sRecSrc = null;
            try
            {
                sRecSrc = "Select * from Sequences Order by Category1Label, Category2Label, Category3Label, Category4Label, Description;";
                SequencesCtl.CommandType = ADODB.CommandTypeEnum.adCmdText;
                SequencesCtl.ConnectionString = sCurrConnect;
                SequencesCtl.RecordSource = sRecSrc;
                SequencesCtl.Refresh();
            }
            catch (Exception ex)
            {
                DisplayException(ex);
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
                StepsCtl.CommandType = ADODB.CommandTypeEnum.adCmdText;
                StepsCtl.ConnectionString = sCurrConnect;
                StepsCtl.RecordSource = sRecSrc;
                StepsCtl.Refresh();
            }
            catch (Exception ex)
            {
                DisplayException(ex);
                return false;
            }
            return true;
        }

        private void LoadStep()
        {
            RunSeqControl fRunSeqForm = App.RunSeqCtrl;

            //fRunSeqForm.fastTable.SelectedIndex = 0;

            model.PropertyChanged -= OnModelChanges;

            if (bSeqHasSteps)
            {
                model.CtldStepDescription = StepsCtl.Recordset.Fields["Description"].Value.ToString();

                model.CurrentStep = StepsCtl.Recordset.Fields["Step#"].Value.ToString();

                model.NumFastenersRequired = StepsCtl.Recordset.Fields["NumberOfFasteners"].Value.ToString();
                model.FastPartNumber = StepsCtl.Recordset.Fields["FastenerPartNum"].Value.ToString();
                model.UPC = StepsCtl.Recordset.Fields["UPC"].Value.ToString();
                model.FNA = StepsCtl.Recordset.Fields["FNA"].Value.ToString();
                double HighTqLim = Convert.ToDouble(StepsCtl.Recordset.Fields["HighTqLim"].Value);
                model.HighTorque = fRunSeqForm.FmtTorque(HighTqLim);
                double TargetTorque = Convert.ToDouble(StepsCtl.Recordset.Fields["TargetTorque"].Value);
                model.TargetTorque = fRunSeqForm.FmtTorque(TargetTorque);
                double LowTqLim = Convert.ToDouble(StepsCtl.Recordset.Fields["LowTqLim"].Value);
                model.LowTorque = fRunSeqForm.FmtTorque(LowTqLim);
                double ThresholdTk = Convert.ToDouble(StepsCtl.Recordset.Fields["ThresholdTk"].Value);
                model.ThreshholdTorque = fRunSeqForm.FmtTorque(ThresholdTk);
                double CtlRefTq = Convert.ToDouble(StepsCtl.Recordset.Fields["CtlRefTq"].Value);
                model.CtrlRefTorque = fRunSeqForm.FmtTorque(CtlRefTq);
                model.DownShiftSpeed = Conversion.Str(StepsCtl.Recordset.Fields["DownShiftSpd"].Value.ToString());
                double DownShiftTk = Convert.ToDouble(StepsCtl.Recordset.Fields["DownShiftTk"].Value);
                model.DownShiftTorque = fRunSeqForm.FmtTorque(DownShiftTk);
                model.RundownSpeed = Conversion.Str(StepsCtl.Recordset.Fields["RunDownSpd"].Value.ToString());
                bool ccw = Convert.ToBoolean(StepsCtl.Recordset.Fields["CCW"].Value);
                model.LeftHandTightening = ccw;
                bool AngleEnable = Convert.ToBoolean(StepsCtl.Recordset.Fields["AngleEnable"].Value);
                model.AngleEnabled = AngleEnable;

                model.HighAngle = StepsCtl.Recordset.Fields["Ang_H"].Value.ToString();
                model.TargetAngle = StepsCtl.Recordset.Fields["TargetAng"].Value.ToString();
                model.LowAngle = StepsCtl.Recordset.Fields["Ang_L"].Value.ToString();
                double PreFasThres = Convert.ToDouble(StepsCtl.Recordset.Fields["PreFasThres"].Value);
                model.PreFastThresholdTq = fRunSeqForm.FmtTorque(PreFasThres);
                string TorqueUnits = StepsCtl.Recordset.Fields["TorqueUnits"].Value.ToString();
                LoadTorqueUnits(ref TorqueUnits);

                UpdateFormForStepType();

            }
            else
            {
                model.CtldStepDescription = string.Empty;



                model.CurrentStep = string.Empty;

                model.NumFastenersRequired = string.Empty;
                model.UPC = string.Empty;
                model.FNA = string.Empty;
                model.HighTorque = string.Empty;
                model.TargetTorque = string.Empty;
                model.LowTorque = string.Empty;
                model.ThreshholdTorque = string.Empty;
                model.CtrlRefTorque = string.Empty;
                model.DownShiftSpeed = string.Empty;
                model.DownShiftTorque = string.Empty;
                model.RundownSpeed = string.Empty;
                model.LeftHandTightening = false;
                model.AngleEnabled = false;

                model.HighAngle = string.Empty;
                model.TargetAngle = string.Empty;
                model.LowAngle = string.Empty;
                model.PreFastThresholdTq = string.Empty;
                
                string nm = "Nm";
                LoadTorqueUnits(ref nm);

            }

            model.PropertyChanged += OnModelChanges;

            model.ChangedExternally = false;
        }

        private void adjustRundownsStepNumber(short threshold)
        {
            ADODB.Connection DbaseConnection = default(ADODB.Connection);
            DbaseConnection = new ADODB.Connection();
            string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.BuildDataPath + App.RunSeqCtrl.CurrBuild + ".DS7BuildData.accdb" + CartConfig.CONN_STR_PART2;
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
                        App.RunSeqCtrl.DisplayException(ex);
                    }
                }
                StepsCtl.Recordset.MoveNext();
                recordCount--;
            }
            DbaseConnection.Close();
            DbaseConnection = null;
        }


        private void stepTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (stepTable.SelectedIndex >= 0)
                {
                    if (model.ChangedExternally)
                    {
                        WriteStepToRecord(); 
                    }
                    int selectionIndex = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);
                    StepsCtl.Recordset.MoveFirst();
                    StepsCtl.Recordset.Move(selectionIndex - 1);
                    if (bSuppressLoadStep)
                    {
                        bSuppressLoadStep = false;
                    }
                    else
                    {
                        LoadStep();
                        UpdateForAngleEnable();

                    }
                }
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
        }

        private void UpdateForAngleEnable()
        {
            try
            {
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
        }

        private void UpdateFormForStepType()
        {

        }

        private void LoadTorqueUnits(ref string Units)
        {
            short i = 0;

            cmbTorqueUnits.SelectedIndex = 0;
            for (i = 0; i <= cmbTorqueUnits.Items.Count - 1; i++)
            {
                if (cmbTorqueUnits.Items[i].ToString() == Units)
                {
                    cmbTorqueUnits.SelectedIndex = i;
                    return;
                }
            }
            // If we get here, record contained invalid string.
            // We default to "Nm"
            cmbTorqueUnits.SelectedIndex = 0;

        }

        public void DisplayException(Exception ex)
        {
            string err = ex.Message;
            if (ex.StackTrace != null)
            {
                err += "\r\n" + ex.StackTrace.ToString();
            }
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                if (inner.Message != null)
                {
                    err += "\r\n" + inner.Message;
                }
                inner = inner.InnerException;
            }
            Util.DisplayErrorMessage(ref err);
        }

        public void btnClose_Click(object sender, RoutedEventArgs e)
        {
            // Save the last valid seq and step selected
            //
            if (bSeqOpen)
            {
                App.CurrEdit_SeqId = (int)SequencesCtl.Recordset.Fields["SeqID"].Value;
                if (bSeqHasSteps)
                {
                    App.CurrEdit_Step = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                }
                else
                {
                    App.CurrEdit_Step = 1;
                }
            }
            else
            {
                App.CurrEdit_SeqId = App.RunSeqCtrl.CurrSeqId;
                App.CurrEdit_Step = 1;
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

                //OnCloseControl?.Invoke(this, new CloseEventArgs());

                btnClose.IsEnabled = false; 
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

            model.ChangedExternally = false;
        }

        private void DeleteCutStep()
        {
            short CurrStepNum = 0;
            ADODB.Connection DbaseConnection = default(ADODB.Connection);

            try
            {
                Cursor = Cursors.Wait;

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
                    if (StepsCtl.Recordset.EOF)
                    {
                        StepsCtl.Recordset.MoveFirst();
                    }
                }

                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
                Cursor = Cursors.Arrow;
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
                DisplayException(ex);
                Cursor = Cursors.Arrow;
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
            }

        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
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

                    selectedStepAbsPos = ADODB.PositionEnum.adPosUnknown;

                    bChangesSaved = true;
                }
                else
                {
                    Interaction.MsgBox(ErrMsg, MsgBoxStyle.Exclamation, sTitle);
                }

                btnApply.IsEnabled = false;
                model.ChangedExternally = false;
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }
        }
        private void FinalyzeStepsRecord()
        {
            StepsCtl.Recordset.Update();
            StepsCtl.Update();

            SequencesCtl.Recordset.Fields["ModificationDate"].Value = DateTime.Now;
            SequencesCtl.Recordset.Update();

            StepsCtl.Recordset.Requery();
        }
        private void WriteStepToRecord()
        {
            try
            {
                if (this.tabCtrl.SelectedIndex == (short)TabEnums.TAB_SPECIAL_STEP_TYPE)
                {
                    StepsCtl.Recordset.Fields["Description"].Value = copyOfSeqDecription;
                }
                else
                {
                    StepsCtl.Recordset.Fields["Description"].Value = model.CtldStepDescription;
                }

                StepsCtl.Recordset.Fields["NumberOfFasteners"].Value = model.NumFastenersRequired;
                StepsCtl.Recordset.Fields["FastenerPartNum"].Value = model.FastPartNumber;
                StepsCtl.Recordset.Fields["UPC"].Value = model.UPC;
                StepsCtl.Recordset.Fields["FNA"].Value = model.FNA;
                StepsCtl.Recordset.Fields["HighTqLim"].Value = model.HighTorque;
                StepsCtl.Recordset.Fields["TargetTorque"].Value = model.TargetTorque;
                StepsCtl.Recordset.Fields["LowTqLim"].Value = model.LowTorque;
                StepsCtl.Recordset.Fields["ThresholdTk"].Value = model.ThreshholdTorque;
                StepsCtl.Recordset.Fields["CtlRefTq"].Value = model.CtrlRefTorque;
                StepsCtl.Recordset.Fields["DownShiftSpd"].Value = model.DownShiftSpeed;
                StepsCtl.Recordset.Fields["DownShiftTk"].Value = model.DownShiftTorque;
                StepsCtl.Recordset.Fields["RunDownSpd"].Value = model.RundownSpeed;
                StepsCtl.Recordset.Fields["Torque Filter"].Value = 3;
                short chkCCW = Convert.ToInt16(model.LeftHandTightening);
                StepsCtl.Recordset.Fields["CCW"].Value = Util.CheckboxToBoolean(ref chkCCW);
                short chkAngleEna = Convert.ToInt16(model.AngleEnabled);
                StepsCtl.Recordset.Fields["AngleEnable"].Value = Util.CheckboxToBoolean(ref chkAngleEna);
                StepsCtl.Recordset.Fields["Ang_H"].Value = model.HighAngle;
                StepsCtl.Recordset.Fields["TargetAng"].Value = model.TargetAngle;
                StepsCtl.Recordset.Fields["Ang_L"].Value = model.LowAngle;
                StepsCtl.Recordset.Fields["PreFasThres"].Value = model.PreFastThresholdTq;
                StepsCtl.Recordset.Fields["TorqueUnits"].Value = cmbTorqueUnits.Text;

                UpdatedStepNumber = StepsCtl.Recordset.Fields["Step#"].Value.ToString(); 

                FinalyzeStepsRecord();

                model.ChangedExternally = false; 
            }
            catch (Exception ex)
            {
                DisplayException(ex);
            }

        }
        private bool ValidateData(ref string ErrMsg)
        {
            short nFastReqd = 0;

            nFastReqd = Convert.ToInt16(model.NumFastenersRequired);

            if (nFastReqd <= 0)
            {
                ErrMsg = "# of Fasteners value is invalid.  Must be >0";
                return false;
            }

            ErrMsg = "";

            SetupParams[(int)VsCartParmIds.CARTID_SPINDLE_NAME] = "DS7 Cart Spindle";
            SetupParams[(int)VsCartParmIds.CARTID_PSET_NAME] = model.CtldStepDescription;
            SetupParams[(int)VsCartParmIds.CARTID_CYCLE_MODE] = 0;
            // 0 = Cycle start with trigger only
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_UNITS] = cmbTorqueUnits.Text;
            SetupParams[(int)VsCartParmIds.CARTID_TARGET_TORQUE] = Convert.ToSingle(model.TargetTorque);

            SetupParams[(int)VsCartParmIds.CARTID_THRESHOLD_TORQUE] = Convert.ToSingle(model.ThreshholdTorque);
            SetupParams[(int)VsCartParmIds.CARTID_CTL_REF_TORQUE] = Convert.ToSingle(model.CtrlRefTorque);
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_HIGH_LIM] = Convert.ToSingle(model.HighTorque);
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_LOW_LIM] = Convert.ToSingle(model.LowTorque);

            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_TORQUE] = Convert.ToSingle(model.DownShiftTorque);
            SetupParams[(int)VsCartParmIds.CARTID_DOWNSHIFT_SPEED] = Convert.ToInt32(model.DownShiftSpeed);
            SetupParams[(int)VsCartParmIds.CARTID_RUNDOWN_SPEED] = Convert.ToInt32(model.RundownSpeed);


            SetupParams[(int)VsCartParmIds.CARTID_DAS_ENABLE] = true;
            // Always turn on graphs
            SetupParams[(int)VsCartParmIds.CARTID_DAS_STOP_WHEN_FULL] = true;
            SetupParams[(int)VsCartParmIds.CARTID_TORQUE_FILTER] = 3;
            // Always default this to 2**3 = average 8 samples

            short chkAngleEna = Convert.ToInt16(model.AngleEnabled);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_ENABLE] = Util.CheckboxToBoolean(ref chkAngleEna);
            SetupParams[(int)VsCartParmIds.CARTID_TARGET_ANGLE] = Convert.ToInt32(model.TargetAngle);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_HIGH_LIMIT] = Convert.ToInt32(model.HighAngle);
            SetupParams[(int)VsCartParmIds.CARTID_ANGLE_LOW_LIMIT] = Convert.ToInt32(model.LowAngle);
            SetupParams[(int)VsCartParmIds.CARTID_PREFASTENING_THRESHOLD] = Convert.ToSingle(model.PreFastThresholdTq);

            short chkCCW = Convert.ToInt16(model.LeftHandTightening);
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
                App.RunSeqCtrl.DisplayException(ex);
            }
            return true;
        }

        private void PasteStepThatWasCut()
        {
            short NewStepNum = 0;
            object NewBookmark = null;

            // If we're pasting in a record that has been "Cut",
            // we never deleted the record so we don't need to insert.
            try
            {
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
                while (recordCount <= StepsCtl.Recordset.RecordCount)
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

                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;
                UpdateEditButtons();
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }

        private void ResetModelData()
        {
            model.PropertyChanged -= OnModelChanges;

            model.NumFastenersRequired = "1";
            if(string.IsNullOrEmpty(model.FastPartNumber)) {
                model.FastPartNumber = "1";
            }
            model.UPC = "";
            model.FNA = "";
            model.HighTorque = "6.0";
            model.TargetTorque = "5.0";
            model.LowTorque = "4.0";
            model.ThreshholdTorque = "2.0";
            model.CtrlRefTorque = "1.0";
            model.DownShiftSpeed = "20";
            model.DownShiftTorque = "2.0";
            model.RundownSpeed = "100";
            model.LeftHandTightening = false;
            model.AngleEnabled = false;
            model.HighAngle = "999";
            model.TargetAngle = "0";
            model.LowAngle = "0";
            model.PreFastThresholdTq = "0.5";

            model.PropertyChanged += OnModelChanges;

            model.ChangedExternally = false;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            short NewStepNum = 0;
            try
            {
                if (model.ChangedExternally)
                {
                    WriteStepToRecord();
                }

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
                StepsCtl.Recordset.Fields["SeqID"].Value = CurrSeqId;
                StepsCtl.Recordset.Fields["Step#"].Value = NewStepNum;

                //ResetModelData(); 
                //WriteStepToRecord();
                FinalyzeStepsRecord();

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
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }

        private void Position_StepsCtl(int NewStepNum)
        {
            StepsCtl.Recordset.MoveFirst();
            while (!StepsCtl.Recordset.EOF)
            {
                if (Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value) >= NewStepNum)
                    break;
                StepsCtl.Recordset.MoveNext();
            }
        }

        int newCopyStep;
        private void BtnInsert_Click(object sender, RoutedEventArgs e)
        {
            short NewStepNum = 0;

            if (!bSeqHasSteps)
            {
                BtnAdd_Click(sender, e);
                return;
            }

            try
            {
                if (model.ChangedExternally)
                {
                    WriteStepToRecord();
                }
                NewStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                newCopyStep = NewStepNum;
                // First increment all step #'s after the new step
                //
                StepsCtl.Recordset.MoveLast();
                int recordCount = StepsCtl.Recordset.RecordCount;
                while (recordCount > 0)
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
                StepsCtl.Recordset.AddNew();
                StepsCtl.Recordset.Fields["SeqID"].Value = CurrSeqId;
                StepsCtl.Recordset.Fields["Step#"].Value = NewStepNum;

                //ResetModelData();
                //WriteStepToRecord();
                FinalyzeStepsRecord();

                StepsCtl.Recordset.Requery();

                Position_StepsCtl(NewStepNum); 

                LoadData();
                UpdateEditButtons();
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

        }

        private void CopyStepToClipBoard()
        {
            ClipBoard.Desc = model.CtldStepDescription;
            ClipBoard.NumFastReqd = model.NumFastenersRequired;
            ClipBoard.FastPartNum = model.FastPartNumber;
            ClipBoard.UPC = model.UPC;
            ClipBoard.FNA = model.FNA;
            ClipBoard.HighTqLim = model.HighTorque;
            ClipBoard.TargetTq = model.TargetTorque;
            ClipBoard.LowTqLim = model.LowTorque;
            ClipBoard.ThresholdTq = model.ThreshholdTorque;
            ClipBoard.ControlRefTq = model.CtrlRefTorque;

            ClipBoard.TqUnits = cmbTorqueUnits.Text;

            ClipBoard.DownshiftSpeed = model.DownShiftSpeed;
            ClipBoard.DownshiftTq = model.DownShiftTorque;
            ClipBoard.RundownSpeed = model.RundownSpeed;
            ClipBoard.CCW = model.LeftHandTightening;
            ClipBoard.AngleEna = model.AngleEnabled;
            ClipBoard.HighAngLim = model.HighAngle;
            ClipBoard.TargetAng = model.TargetAngle;
            ClipBoard.LowAngLim = model.LowAngle;

            ClipBoard.bLoaded = true;
            ClipBoard.bStepWasCut = false;

        }

        private void CopyStepFromClipboard()
        {
            model.PropertyChanged -= OnModelChanges;

            model.CtldStepDescription = ClipBoard.Desc.ToString();
            model.NumFastenersRequired = ClipBoard.NumFastReqd.ToString();
            model.FastPartNumber = ClipBoard.FastPartNum.ToString();
            model.UPC = ClipBoard.UPC.ToString();
            model.FNA = ClipBoard.FNA.ToString();
            model.HighTorque = ClipBoard.HighTqLim.ToString();
            model.TargetTorque = ClipBoard.TargetTq.ToString();
            model.LowTorque = ClipBoard.LowTqLim.ToString();
            model.ThreshholdTorque = ClipBoard.ThresholdTq.ToString();
            model.CtrlRefTorque = ClipBoard.ControlRefTq.ToString();

            cmbTorqueUnits.Text = ClipBoard.TqUnits.ToString();

            model.DownShiftSpeed = ClipBoard.DownshiftSpeed.ToString();
            model.DownShiftTorque = ClipBoard.DownshiftTq.ToString();
            model.RundownSpeed = ClipBoard.RundownSpeed.ToString();
            model.LeftHandTightening = (ClipBoard.CCW as IConvertible).ToBoolean(null); 
            model.AngleEnabled = (ClipBoard.AngleEna as IConvertible).ToBoolean(null); 
            model.HighAngle = ClipBoard.HighAngLim.ToString();
            model.TargetAngle = ClipBoard.TargetAng.ToString();
            model.LowAngle = ClipBoard.LowAngLim.ToString();

            model.PropertyChanged += OnModelChanges;
        }

        private void UpdateEditButtons()
        {
            btnApply.IsEnabled = true;
            if (ClipBoard.bStepWasCut)
            {
                btnRestore.IsEnabled = true;
                btnPaste.IsEnabled = true;
            }
            MainWindow.UpdateSecurityTimer();
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // If we already have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before "Copy"ing another to the clipboard.
                //
                if (ClipBoard.bLoaded & ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                    UpdateEditButtons();
                }

                CopyStepToClipBoard();
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }

        private void BtnCut_Click(object sender, RoutedEventArgs e)
        {

            short CutStepNum = 0;
            object NewBookmark = null;

            try
            {
                if (!bSeqHasSteps)
                    return;

                MessageBoxResult dialogResult = MessageBox.Show("Are you sure you want to cut this Step?", "Edit Sequence Steps", MessageBoxButton.YesNo);
                if (dialogResult == MessageBoxResult.No)
                {
                    return;
                }

                if (model.ChangedExternally)
                {
                    WriteStepToRecord();
                }
                
                // If we already have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before "Cut"ting another one.
                //
                if (ClipBoard.bLoaded & ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }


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

                CutStepNum = Convert.ToInt16(StepsCtl.Recordset.Fields["Step#"].Value);
                StepsCtl.Recordset.Fields["Step#"].Value = -1;
                // Mark the record as being "Cut" by setting Step# to -1
                StepsCtl.Recordset.MoveNext();
                int recordCount = StepsCtl.Recordset.RecordCount - CutStepNum;
                NewBookmark = StepsCtl.Recordset.RecordCount;


                while (recordCount > 0)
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
                UpdateEditButtons();
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }

        private void BtnPaste_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClipBoard.bStepWasCut)
                {
                    PasteStepThatWasCut();
                    LoadData();
                }
                else 
                if(ClipBoard.bLoaded)
                {
                    // If record wasn't "Cut", we insert a new one for pasting into
                    //
                    BtnInsert_Click(null, new RoutedEventArgs()); 

                    CopyStepFromClipboard();

                    Position_StepsCtl(newCopyStep);
                    WriteStepToRecord();
                    LoadData();

                    Position_StepsCtl(newCopyStep);
                    LoadStep();

                    UpdateEditButtons();
                }
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

        }

        private void BtnRestore_Click(object sender, RoutedEventArgs e)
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
                btnApply.IsEnabled = false;
                btnRestore.IsEnabled = false; 
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

        }
    }
}
