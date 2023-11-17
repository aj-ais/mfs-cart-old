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
using System.Text.RegularExpressions;
using Microsoft.Win32;
using System.IO;
using DS7TrqCartSql;

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for EditSequenceControl.xaml
    /// </summary>
    public partial class EditSequenceControl : UserControl
    {
        public string UpdatedStepNumber; 
        bool bSeqOpen;
        bool bSeqHasSteps;

        EditSequenceDataModel model = EditSequenceDataModel.GetInstance();
        ClipBoardType ClipBoard;

        const string defaultSeqDescription = "Special Type";

        // Base string for form's caption
        const string sTitle = "Edit Sequence";

        int maxStepNumber;

        private string torqueUnitsComboBoxValue = "";

        string _previousSelectedUnit = "lb-ft";

        public EditSequenceControl()
        {
            InitializeComponent();

            model.PropertyChanged += OnModelChanges;
            DataContext = model;
        }

        private void LoadTorqueUnits(ref string Units)
        {
            short i = 0;

            cmbTorqueUnits.SelectedIndex = 0;
            for (i = 0; i <= cmbTorqueUnits.Items.Count - 1; i++)
            {
                if (cmbTorqueUnits.Items[i].ToString().ToLower() == Units.ToLower())
                {
                    cmbTorqueUnits.SelectedIndex = i;
                    return;
                }
            }
            // If we get here, record contained invalid string.
            // We default to "Nm"
            cmbTorqueUnits.SelectedIndex = 0;

        }

        public void OnCloseEditSequenceControl(object sender, CloseEventArgs e)
        {
            btnClose_Click(sender, null);
            model.PropertyChanged -= OnModelChanges;
        }

        public void Initialize()
        {
            bSeqOpen = false;
            bSeqHasSteps = false;

            model.PropertyChanged -= OnModelChanges;

            try
            {
                ClipBoard.bLoaded = false;
                ClipBoard.bStepWasCut = false;

                model.DescriptionLabel = CartConfig.STR_DESCRIPTION;

                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var seqIds =
                        from sequence in ctx.Sequences
                        where sequence.SeqID == App.CurrEdit_SeqId
                        orderby sequence.SeqID
                        select
                        new
                        {
                            sequence.SeqID,
                            sequence.Category1Label,
                            sequence.Category2Label,
                            sequence.Category3Label,
                            sequence.Category4Label,
                            sequence.Description
                        };

                    var recSequence = seqIds.SingleOrDefault();

                    model.Vehicle = recSequence.Category1Label;
                    model.ModelYear = recSequence.Category2Label;
                    model.BuildType = recSequence.Category3Label;
                    var category4LabelArray = recSequence.Category4Label.Contains('-') ? recSequence.Category4Label.Split('-') : new string[0];
                    model.Area = category4LabelArray.Length > 0 ? category4LabelArray[0] : "";
                    model.Equipment = category4LabelArray.Length > 1 ? string.Join("-",category4LabelArray.Skip(1)) : "";
                    model.Description = Regex.Replace(recSequence.Description, "[\r\n]+", "", RegexOptions.Compiled); 


                    var aStep =
                        from step in ctx.Steps
                        where step.Step_ == App.CurrEdit_Step && step.SeqID == App.CurrEdit_SeqId
                        select step;

                    bSeqHasSteps = aStep.Count() > 0;

                    LoadStep(aStep.SingleOrDefault());

                    var steps =
                        from step in ctx.Steps
                        where step.Step_ > 0 && step.SeqID == App.CurrEdit_SeqId
                        orderby step.Step_
                        select step;

                    LoadData(steps.DefaultIfEmpty());
                }

                if (model.CurrentStep?.Length > 0)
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
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

            model.PropertyChanged += OnModelChanges;
            bSeqOpen = true;
        }

        private void OnModelChanges(object sender, PropertyChangedEventArgs e)
        {
           if(sender != null)
            {
                INotifyPropertyChanged aModel = null;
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
                        UserControl subCtrl = sender as UserControl;
                    }
                    catch (Exception)
                    {
                    }
                }
                else
                {
                    model.HasChanged = true;
                    UpdateEditButtons(); 
                }
            }
        }

        void LoadData()
        {
            using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
            {
                ctx.Log = Console.Out;
                var steps =
                    from step in ctx.Steps
                    where step.Step_ > 0 && step.SeqID == App.CurrEdit_SeqId
                    orderby step.Step_
                    select step;

                LoadData(steps.DefaultIfEmpty());
            }

        }

        void LoadData(System.Linq.IQueryable<Step> steps)
        {
            maxStepNumber = 0; 
            //model.PropertyChanged -= OnModelChanges;
            try
            {
                model.EditStepTable.Clear(); 

                foreach (var step in steps)
                {
                    model.EditStepTable.Add(new DS7TrqCartWpf.TableModel
                    {
                        Step = step.Step_.ToString(),
                        StepId = step.StepID.ToString(), 
                        Fastener = step.FastenerPartNum.ToString(),
                        Description = Regex.Replace(step.Description.ToString(), "[\r\n]+", "", RegexOptions.Compiled)
                    });

                    maxStepNumber = Math.Max(maxStepNumber, step.Step_); 
                }
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
            //model.PropertyChanged += OnModelChanges;

            model.HasChanged = false;
        }

        private void LoadStep(Step aStep)
        {
            RunSeqControl fRunSeqForm = App.RunSeqCtrl;

            //fRunSeqForm.fastTable.SelectedIndex = 0;

            //model.PropertyChanged -= OnModelChanges;

            if (bSeqHasSteps)
            {
                model.CtldStepDescription = Regex.Replace(aStep.Description.ToString(), "[\r\n]+", "", RegexOptions.Compiled);

                model.CurrentStep = aStep.Step_.ToString();

                model.NumFastenersRequired = aStep.NumberOfFasteners.ToString();
                model.FastPartNumber = aStep.FastenerPartNum.ToString();
                model.UPC = aStep.UPC.ToString();
                model.FNA = aStep.FNA.ToString();
                model.ImageFilePath = aStep.ImageFilePath == null ? "" : aStep.ImageFilePath.ToString();
                double HighTqLim = Convert.ToDouble(aStep.HighTqLim);
                model.HighTorque = fRunSeqForm.FmtTorque(HighTqLim);
                double TargetTorque = Convert.ToDouble(aStep.TargetTorque);
                model.TargetTorque = fRunSeqForm.FmtTorque(TargetTorque);
                double LowTqLim = Convert.ToDouble(aStep.LowTqLim);
                model.LowTorque = fRunSeqForm.FmtTorque(LowTqLim);
                double ThresholdTk = Convert.ToDouble(aStep.ThresholdTk);
                model.ThreshholdTorque = fRunSeqForm.FmtTorque(ThresholdTk);
                double CtlRefTq = Convert.ToDouble(aStep.CtlRefTq);
                model.CtrlRefTorque = fRunSeqForm.FmtTorque(CtlRefTq);
                model.DownShiftSpeed = Conversion.Str(aStep.DownShiftSpd.ToString());
                double DownShiftTk = Convert.ToDouble(aStep.DownShiftTk);
                model.DownShiftTorque = fRunSeqForm.FmtTorque(DownShiftTk);
                model.RundownSpeed = Conversion.Str(aStep.RunDownSpd.ToString());
                bool ccw = Convert.ToBoolean(aStep.CCW);
                model.LeftHandTightening = ccw;
                bool AngleEnable = Convert.ToBoolean(aStep.AngleEnable);
                model.AngleEnabled = AngleEnable;

                model.HighAngle = aStep.Ang_H.ToString();
                model.TargetAngle = aStep.TargetAng.ToString();
                model.LowAngle = aStep.Ang_L.ToString();
                double PreFasThres = Convert.ToDouble(aStep.PreFasThres);
                model.PreFastThresholdTq = fRunSeqForm.FmtTorque(PreFasThres);

                string TorqueUnits = aStep.TorqueUnits.ToString();
                model.TorqueUnit = TorqueUnits;
                LoadTorqueUnits(ref TorqueUnits);

                App.CurrEdit_Step = aStep.Step_; 
            }
            else
            {
                model.CtldStepDescription = string.Empty;

                model.CurrentStep = string.Empty;

                model.NumFastenersRequired = string.Empty;
                model.UPC = string.Empty;
                model.FNA = string.Empty;
                model.ImageFilePath = string.Empty;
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
                
                string lb_ft = "lb-ft";
                model.TorqueUnit = lb_ft;
                LoadTorqueUnits(ref lb_ft);

            }

            //model.PropertyChanged += OnModelChanges;

            model.HasChanged = false;
        }

        private void adjustRundownsStepNumber(short threshold)
        {
            ADODB.Connection DbaseConnection = default(ADODB.Connection);
            DbaseConnection = new ADODB.Connection();
            string sConnect = CartConfig.CONN_STR_PART1 + CartConfig.GenCfg.BuildDataPath + App.RunSeqCtrl.CurrBuild + ".DS7BuildData.accdb" + CartConfig.CONN_STR_PART2;
            DbaseConnection.Open(sConnect);

            foreach(var aStep in model.EditStepTable)
            {
                if(Convert.ToInt32(aStep.Step) >= threshold)
                {
                    string commandtext = "UPDATE [Rundowns] SET [Step#] = " + aStep.Step + " WHERE [StepID] = " + aStep.StepId + ";";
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
            }
            DbaseConnection.Close();
        }


        private void stepTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;

                    if (stepTable.SelectedIndex >= 0)
                    {
                        if (model.HasChanged)
                        {
                            WriteStepToRecord();
                        }

                        int selectedStep_ = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);

                        var aStep =
                            from step in ctx.Steps
                            where step.Step_ == selectedStep_ && step.SeqID == App.CurrEdit_SeqId
                            select step;

                        LoadStep(aStep.SingleOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }


        public void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (bSeqOpen)
            {
                if (bSeqHasSteps && stepTable.SelectedIndex != -1)
                {
                    App.CurrEdit_Step = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);
                }
                else
                {
                    App.CurrEdit_Step = 1;
                }
            }
            else
            {
                App.CurrEdit_Step = 1;
            }

            try
            {
                // If we current have a "Cut" Step (i.e. a Step record with Step# = -1),
                // we delete its record before exiting
                //
                if (ClipBoard.bLoaded && ClipBoard.bStepWasCut)
                {
                    DeleteCutStep();
                }

                btnClose.IsEnabled = false; 
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

            model.HasChanged = false;
        }

        private void DeleteCutStep()
        {
            try
            {
                Cursor = Cursors.Wait;

                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var step =
                        from s in ctx.Steps
                        where s.Step_ < 0 && s.SeqID == App.CurrEdit_SeqId
                        select s;

                    ctx.Steps.DeleteOnSubmit(step.SingleOrDefault());
                    ctx.SubmitChanges(); 
                }
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

            Cursor = Cursors.Arrow;
            ClipBoard.bLoaded = false;
            ClipBoard.bStepWasCut = false;
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            if (!bSeqHasSteps)
                return;

            try
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var aCont =
                        from sequence in ctx.Sequences
                        where sequence.SeqID == App.CurrEdit_SeqId
                        orderby sequence.SeqID
                        select sequence;

                    Sequence aSequence = aCont.SingleOrDefault();

                    aSequence.Category3Label = model.BuildType; 
                    ctx.SubmitChanges();
                }

                if(model.HasChanged)
                {
                    WriteStepToRecord();
                }


                btnApply.IsEnabled = false;
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }
        private void WriteStepToRecord()
        {
            using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
            {
                ctx.Log = Console.Out;
                var aStep =
                    from step in ctx.Steps
                    where step.Step_ == App.CurrEdit_Step && step.SeqID == App.CurrEdit_SeqId
                    select step;

                WriteStepToRecord(aStep.SingleOrDefault());
                ctx.SubmitChanges();
            }
        }
        private void WriteStepToRecord(Step aStep)
        {
            try
            {
                if (this.tabCtrl.SelectedIndex == (short)TabEnums.TAB_SPECIAL_STEP_TYPE)
                {
                    aStep.Description = defaultSeqDescription;
                }
                else
                {
                    aStep.Description = model.CtldStepDescription;
                }

                aStep.NumberOfFasteners = Convert.ToInt16(model.NumFastenersRequired);
                aStep.FastenerPartNum = model.FastPartNumber;
                aStep.UPC = model.UPC;
                aStep.FNA = model.FNA;
                aStep.ImageFilePath = model.ImageFilePath;
                aStep.HighTqLim = (float)Convert.ToDouble(model.HighTorque);
                aStep.TargetTorque = (float)Convert.ToDouble(model.TargetTorque);
                aStep.LowTqLim = (float)Convert.ToDouble(model.LowTorque);
                aStep.ThresholdTk = (float)Convert.ToDouble(model.ThreshholdTorque);
                aStep.DownShiftTk = (float)Convert.ToDouble(model.DownShiftTorque);
                aStep.CtlRefTq = (float)Convert.ToDouble(model.CtrlRefTorque);
                aStep.DownShiftSpd = Convert.ToInt16(model.DownShiftSpeed);
                aStep.RunDownSpd = Convert.ToInt16(model.RundownSpeed);
                aStep.Torque_Filter = 3;
                short chkCCW = Convert.ToInt16(model.LeftHandTightening);
                aStep.CCW = Util.CheckboxToBoolean(ref chkCCW);
                short chkAngleEna = Convert.ToInt16(model.AngleEnabled);
                aStep.AngleEnable = Util.CheckboxToBoolean(ref chkAngleEna);
                aStep.Ang_H = Convert.ToInt16(model.HighAngle);
                aStep.TargetAng = Convert.ToInt16(model.TargetAngle);
                aStep.Ang_L = Convert.ToInt16(model.LowAngle);
                aStep.PreFasThres = (float)Convert.ToDouble(model.PreFastThresholdTq);
                aStep.TorqueUnits = cmbTorqueUnits.Text;

                UpdatedStepNumber = aStep.Step_.ToString(); 

                model.HasChanged = false; 
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

        }
        private void PasteStepThatWasCut()
        {
            // If we're pasting in a record that has been "Cut",
            // we never deleted the record so we don't need to insert.
            try
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    int curEditStep = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);

                    ctx.Log = Console.Out;
                    var steps =
                        from s in ctx.Steps
                        where s.SeqID == App.CurrEdit_SeqId
                        select s;

                    foreach (var s in steps)
                    {
                        if(s.Step_ >= curEditStep)
                        {
                            s.Step_ += 1;
                        }
                        if (s.Step_ == -1)
                        {
                            s.Step_ = curEditStep;
                        }
                    }

                    ctx.SubmitChanges();

                    steps =
                        from s in ctx.Steps
                        where s.Step_ > 0 && s.SeqID == App.CurrEdit_SeqId
                        select s;

                    LoadData(steps.DefaultIfEmpty());

                    adjustRundownsStepNumber((short)(curEditStep));
                }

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
            //model.PropertyChanged -= OnModelChanges;

            model.NumFastenersRequired = "1";
            if(string.IsNullOrEmpty(model.FastPartNumber)) {
                model.FastPartNumber = "1";
            }
            model.UPC = "";
            model.FNA = "";
            model.ImageFilePath = "";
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
            model.TorqueUnit = "lb-ft";

            //model.PropertyChanged += OnModelChanges;

            model.HasChanged = false;
        }

        private void InsertStepAndReload(DS7CartSequencesDataContext ctx, Step aStep)
        {
            ctx.Steps.InsertOnSubmit(aStep);
            ctx.SubmitChanges();

            bSeqHasSteps = true;

            var steps =
                from s in ctx.Steps
                where s.SeqID == App.CurrEdit_SeqId
                orderby s.Step_
                select s;

            LoadData(steps.DefaultIfEmpty());

            stepTable.SelectedIndex = maxStepNumber - 1;

            LoadStep(aStep);
        }

        private void BtnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            /*OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                if (openFileDialog.FileName == null || openFileDialog.FileName.Length == 0)
                {
                    model.ImageFilePath = null;
                    txtImageFilePath.Text = null;
                } else
                {
                    model.ImageFilePath = openFileDialog.FileName;
                    txtImageFilePath.Text = openFileDialog.FileName;
                }
            }*/
            using (var fbd = new System.Windows.Forms.FolderBrowserDialog())
            {
                if (model.ImageFilePath != null && model.ImageFilePath.Length > 0)
                {
                    fbd.SelectedPath = model.ImageFilePath;
                }
                System.Windows.Forms.DialogResult result = fbd.ShowDialog();

                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    model.ImageFilePath = fbd.SelectedPath;
                    txtImageFilePath.Text = fbd.SelectedPath;
                    //string[] files = Directory.GetFiles(fbd.SelectedPath);
                }
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            int NewStepNum = ++maxStepNumber;
            try
            {
                if (model.HasChanged)
                {
                    WriteStepToRecord();
                }

                Step aStep = new Step
                {
                    Step_ = NewStepNum
                };

                WriteStepToRecord(aStep);

                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;

                    InsertStepAndReload(ctx, aStep); 

                    UpdateEditButtons();
                }
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }
        }

        private void BtnInsert_Click(object sender, RoutedEventArgs e)
        {
            if (!bSeqHasSteps)
            {
                BtnAdd_Click(sender, e);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to insert the step?",
                "Confirm Insert",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                if (model.HasChanged)
                {
                    WriteStepToRecord();
                }

                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;

                    int curEditStep = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);

                    var steps =
                        from s in ctx.Steps
                        where s.SeqID == App.CurrEdit_SeqId
                        select s;

                    foreach (var s in steps)
                    {
                        if (s.Step_ >= curEditStep)
                        {
                            s.Step_ += 1;
                        }
                    }

                    ctx.SubmitChanges();

                    Step aStep = new Step
                    {
                        Step_ = curEditStep,
                        SeqID = App.CurrEdit_SeqId
                    };

                    WriteStepToRecord(aStep);

                    InsertStepAndReload(ctx, aStep);

                    adjustRundownsStepNumber((short)(curEditStep));
                }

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
            ClipBoard.ImageFilePath = model.ImageFilePath;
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
            //model.PropertyChanged -= OnModelChanges;

            model.CtldStepDescription = ClipBoard.Desc.ToString();
            model.NumFastenersRequired = ClipBoard.NumFastReqd.ToString();
            model.FastPartNumber = ClipBoard.FastPartNum.ToString();
            model.UPC = ClipBoard.UPC.ToString();
            model.FNA = ClipBoard.FNA.ToString();
            model.ImageFilePath = ClipBoard.ImageFilePath.ToString();
            model.HighTorque = ClipBoard.HighTqLim.ToString();
            model.TargetTorque = ClipBoard.TargetTq.ToString();
            model.LowTorque = ClipBoard.LowTqLim.ToString();
            model.ThreshholdTorque = ClipBoard.ThresholdTq.ToString();
            model.CtrlRefTorque = ClipBoard.ControlRefTq.ToString();

            cmbTorqueUnits.Text = ClipBoard.TqUnits.ToString();
            model.TorqueUnit = ClipBoard.TqUnits.ToString();

            model.DownShiftSpeed = ClipBoard.DownshiftSpeed.ToString();
            model.DownShiftTorque = ClipBoard.DownshiftTq.ToString();
            model.RundownSpeed = ClipBoard.RundownSpeed.ToString();
            model.LeftHandTightening = (ClipBoard.CCW as IConvertible).ToBoolean(null); 
            model.AngleEnabled = (ClipBoard.AngleEna as IConvertible).ToBoolean(null); 
            model.HighAngle = ClipBoard.HighAngLim.ToString();
            model.TargetAngle = ClipBoard.TargetAng.ToString();
            model.LowAngle = ClipBoard.LowAngLim.ToString();

            //model.PropertyChanged += OnModelChanges;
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

            try
            {
                if (!bSeqHasSteps)
                    return;

                MessageBoxResult dialogResult = MessageBox.Show("Are you sure you want to cut this Step?", "Edit Sequence Steps", MessageBoxButton.YesNo);
                if (dialogResult == MessageBoxResult.No)
                {
                    return;
                }

                if (model.HasChanged)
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

                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    int curEditStep = Convert.ToInt32(model.EditStepTable[stepTable.SelectedIndex].Step);
                    ctx.Log = Console.Out;
                    var step =
                        from s in ctx.Steps
                        where s.Step_ == curEditStep && s.SeqID == App.CurrEdit_SeqId
                        select s;

                    step.SingleOrDefault().Step_ = -1; 
                    ctx.SubmitChanges();

                    var steps =
                        from s in ctx.Steps
                        where s.Step_ > curEditStep && s.SeqID == App.CurrEdit_SeqId
                        select s;

                    foreach(var s in steps)
                    {
                        s.Step_ -= 1; 
                    }

                    ctx.SubmitChanges();

                    steps =
                        from s in ctx.Steps
                        where s.Step_ > 0 && s.SeqID == App.CurrEdit_SeqId
                        select s;

                    LoadData(steps.DefaultIfEmpty());
                }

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
                }
                else 
                if(ClipBoard.bLoaded)
                {
                    // If record wasn't "Cut", we insert a new one for pasting into
                    //
                    if (model.HasChanged)
                    {
                        WriteStepToRecord();
                    }

                    CopyStepFromClipboard();

                    BtnInsert_Click(null, new RoutedEventArgs()); 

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

            if (Interaction.MsgBox("Are you sure you want to restore this step's parameters from the database?", MsgBoxStyle.YesNo, sTitle) != MsgBoxResult.Yes)
            {
                return;
            }


            try
            {
                using (var ctx = new DS7CartSequencesDataContext(CartConfig.CurrCfg.SeqLibSQLfile))
                {
                    ctx.Log = Console.Out;
                    var aStep =
                        from step in ctx.Steps
                        where step.Step_ == App.CurrEdit_Step && step.SeqID == App.CurrEdit_SeqId
                        select step;

                    LoadStep(aStep.SingleOrDefault());
                }
                btnApply.IsEnabled = false;
                btnRestore.IsEnabled = false; 
            }
            catch (Exception ex)
            {
                App.RunSeqCtrl.DisplayException(ex);
            }

        }

        private void txtUPC_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void cmbTorqueUnits_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            convertTorqueWidgetUnits();
        }

        private void convertTorqueWidgetUnits()
        {
            string currentSelectedUnit = cmbTorqueUnits.SelectedItem as string;

            double highTorque = Convert.ToDouble(txtHighTorque.Text);
            double targetTorque = Convert.ToDouble(txtTargetTorque.Text);
            double lowTorque = Convert.ToDouble(txtLowTorque.Text);
            double thresholdTorque = Convert.ToDouble(txtThresholdTorque.Text);

            // Convert all the values to Nm using the previous selected unit
            highTorque = ConvertToLbft(highTorque, _previousSelectedUnit);
            targetTorque = ConvertToLbft(targetTorque, _previousSelectedUnit);
            lowTorque = ConvertToLbft(lowTorque, _previousSelectedUnit);
            thresholdTorque = ConvertToLbft(thresholdTorque, _previousSelectedUnit);

            // Convert Nm values to the newly selected unit
            txtHighTorque.Text = ConvertFromLbft(highTorque, currentSelectedUnit).ToString();
            txtTargetTorque.Text = ConvertFromLbft(targetTorque, currentSelectedUnit).ToString();
            txtLowTorque.Text = ConvertFromLbft(lowTorque, currentSelectedUnit).ToString();
            txtThresholdTorque.Text = ConvertFromLbft(thresholdTorque, currentSelectedUnit).ToString();

            // Update the previous selected unit
            _previousSelectedUnit = currentSelectedUnit;
        }

        private double ConvertToLbft(double value, string unit)
        {
            switch (unit.ToLower())
            {
                case "nm":
                    return value / 1.3558179483314;
                case "kgm":
                    return value / 0.138254954376;
                case "kgcm":
                    return value / 13.8254954376;
                case "lb-ft":
                    return value;
                case "lb-in":
                    return value / 12;
                case "oz-in":
                    return value / 192;
                default:
                    throw new ArgumentException("Invalid unit");
            }
        }

        private double ConvertFromLbft(double value, string unit)
        {
            switch (unit.ToLower())
            {
                case "nm":
                    return value * 1.3558179483314;
                case "kgm":
                    return value * 0.138254954376;
                case "kgcm":
                    return value * 13.8254954376;
                case "lb-ft":
                    return value;
                case "lb-in":
                    return value * 12;
                case "oz-in":
                    return value * 192;
                default:
                    throw new ArgumentException("Invalid unit");
            }
        }
    }
}
