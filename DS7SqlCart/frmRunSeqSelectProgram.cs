using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;

using VB = Microsoft.VisualBasic;
using System.Threading;
using System.IO;
using XCoreNet;
using XSoftOpen;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using DS7Cart;
using System.Collections.ObjectModel;

namespace DS7TrqCartWpf
{
    public enum RunSequenceDropdownType
    {
        AssemblyStations,
        EquipmentType,
        Equipment
    }

    public partial class RunSeqControl : UserControl
    {
        private string SelBuild = null;
        private string SelProgram = null;
        private string SelStation = null;
        private string SelEquipmentType = null;
        private string SelEquipment = null;

        private void UpdateBuildList()
        {
            modDatabase.AppendLogString("enter: UpdateBuildList()");
            SelBuild = CurrBuild;

            string sFileMask = CartConfig.GenCfg.BuildDataPath + "*.DS7BuildData.accdb";
            string sFileName = FileSystem.Dir(sFileMask);

            _ds7TrqCartDataModel.BuildNames.Clear();
            while (!string.IsNullOrEmpty(sFileName))
            {
                string sBuild = Util.TrimPathAndExtensionsFromFilename(sFileName); 
                if(!string.IsNullOrEmpty(sBuild))
                {
                    _ds7TrqCartDataModel.BuildNames.Add(Util.TrimPathAndExtensionsFromFilename(sBuild));
                }
                try
                {
                    sFileName = FileSystem.Dir();
                }
                catch { sFileName = null; }
            }

            for (short i = 0; i < _ds7TrqCartDataModel.BuildNames.Count; ++i)
            {
                if (_ds7TrqCartDataModel.BuildNames[i] == SelBuild)
                {
                    _ds7TrqCartDataModel.SelectedBuildName = SelBuild;
                    return;
                }
            }

            if (_ds7TrqCartDataModel.BuildNames.Count > 0)
            {
                _ds7TrqCartDataModel.SelectedBuildName = _ds7TrqCartDataModel.BuildNames[0];
            }
            modDatabase.AppendLogString("exit: UpdateBuildList()");
        }

        public string GetRundownsConnectionString()
        {
            string rundownsFilePath = CartConfig.GenCfg.BuildDataPath + SelBuild + ".DS7BuildData.accdb";
            return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rundownsFilePath + ";Persist Security Info=False;";
        }

        public string GetSequencesConnectionString()
        {
            return CartConfig.GenCfg.SeqLibRemoteconnectString;
        }

        private void SetFormForSelectedBuild()
        {
            modDatabase.AppendLogString("enter: SetFormForSelectedBuild()");
            if (_ds7TrqCartDataModel.RunButtonText == "Stop") // stop if running
            {
                btnStart_Click(null, null);
            }

            try
            {
                CurrBuild = SelBuild; 

                string sBuildDataFile = CartConfig.GenCfg.BuildDataPath + SelBuild + ".DS7BuildData.accdb";

                if (string.IsNullOrEmpty(FileSystem.Dir(sBuildDataFile)))
                {
                    CurrStrategy = (short)CartConfig.StategyEnums.STRATEGY_NOMINAL;
                }

                ReopenCurrBuildAndSeq();
            }
            catch (Exception)
            {
            }
            modDatabase.AppendLogString("exit: SetFormForSelectedBuild()");
        }

        private bool cboBuildNamesValidating()
        {
            modDatabase.AppendLogString("enter: cboBuildNamesValidating()");
            bool isValid = true;

            if (string.IsNullOrEmpty(_ds7TrqCartDataModel.NewBuildName) == false && Strings.Len(_ds7TrqCartDataModel.NewBuildName) > 50)
            {
                Interaction.MsgBox("**** Invalid build number length.  Build number must be 1..50 characters", MsgBoxStyle.ApplicationModal);
                isValid = false;
            }
            else
            if (_ds7TrqCartDataModel.NewBuildName != null && !Util.CheckForValidBuildName(_ds7TrqCartDataModel.NewBuildName))
            {
                Interaction.MsgBox("**** Invalid characters in build number");
                isValid = false;
            }
            if (!isValid)
            {
                _ds7TrqCartDataModel.NewBuildName = SelBuild;
            }

            modDatabase.AppendLogString("exit: cboBuildNamesValidating()");
            return isValid;
        }

        private void cboBuildNamesLeave()
        {
            modDatabase.AppendLogString("enter: cboBuildNamesLeave()");

            if (_ds7TrqCartDataModel.SelectedBuildName == null && _ds7TrqCartDataModel.NewBuildName != null)
            {
                if (_ds7TrqCartDataModel.NewBuildName != SelBuild)
                {
                    SelBuild = _ds7TrqCartDataModel.NewBuildName;
                    SetFormForSelectedBuild();
                }
            }
            else if (_ds7TrqCartDataModel.SelectedBuildName != null)
            {
                if (_ds7TrqCartDataModel.SelectedBuildName != SelBuild)
                {
                    SelBuild = _ds7TrqCartDataModel.SelectedBuildName;
                    SetFormForSelectedBuild();
                }
            }
            modDatabase.AppendLogString("exit: cboBuildNamesLeave()");
        }

        private void cboBuildNamesSelectedIndexChanged()
        {
            modDatabase.AppendLogString("enter: cboBuildNamesSelectedIndexChanged()");

            if (_ds7TrqCartDataModel.SelectedBuildName == null && _ds7TrqCartDataModel.NewBuildName != null)
            {
                if(_ds7TrqCartDataModel.NewBuildName != SelBuild)
                {
                    SelBuild = _ds7TrqCartDataModel.NewBuildName;
                    SetFormForSelectedBuild();
                }
            }
            else if(_ds7TrqCartDataModel.SelectedBuildName != null)
            {
                if (_ds7TrqCartDataModel.SelectedBuildName != SelBuild)
                {
                    SelBuild = _ds7TrqCartDataModel.SelectedBuildName;
                    SetFormForSelectedBuild();
                }
            }
            Dispatcher.Invoke((Action)delegate () {
                List<string> program_list = ExtractProgramsFromSequences();
                List<string> assembly_list = ExtractStationsFromSequences();
                if (CurrBuild != SelBuild || program_list.Count() == 0 || assembly_list.Count() == 0)
                {
                    InvokeSelectSequenceByMID150(RunSequenceDropdownType.AssemblyStations); // it should make CurrSeqCat1 = SelProgram
                }
            });
            modDatabase.AppendLogString("exit: cboBuildNamesSelectedIndexChanged()");
        }

        private void UpdateProgramsList()
        {
            modDatabase.AppendLogString("enter: UpdateProgramsList()");

            var programNames = new ObservableCollection<string>();
            List<string> aList = ExtractProgramsFromSequences();

            foreach (var str in aList)
            {
                if (string.IsNullOrEmpty(str))
                {
                    continue;
                }
                programNames.Add(str);
            }

            _ds7TrqCartDataModel.ProgramNames = programNames;

            if (_ds7TrqCartDataModel.ProgramNames.Count == 0)
            {
                // SetCurrSeqCat("", "", "", "");
                CurrSeqCat1 = "";
            }

            SelProgram = CurrSeqCat1;

            if (SelProgram == "" && _ds7TrqCartDataModel.ProgramNames.Count > 0)
            {
                SelProgram = _ds7TrqCartDataModel.ProgramNames[0];
            }

            for (short i = 0; i < _ds7TrqCartDataModel.ProgramNames.Count; ++i)
            {
                if (_ds7TrqCartDataModel.ProgramNames[i] == SelProgram)
                {
                    _ds7TrqCartDataModel.SelectedProgramName = SelProgram;
                    return;
                }
            }

            if (_ds7TrqCartDataModel.ProgramNames.Count > 0)
            {
                _ds7TrqCartDataModel.SelectedProgramName = _ds7TrqCartDataModel.ProgramNames[0];
                SelProgram = _ds7TrqCartDataModel.SelectedProgramName;
            }
            CurrSeqCat1 = SelProgram;
            UpdateStationsList();
            modDatabase.AppendLogString("exit: UpdateProgramsList()");
        }

        private void UpdateStationsList()
        {
            modDatabase.AppendLogString("enter: UpdateStationsList()");

            var assemblyStationNames = new ObservableCollection<string>();

            List<string> aList = ExtractStationsFromSequences();

            foreach (var str in aList)
            {
                if (string.IsNullOrEmpty(str))
                {
                    continue;
                }
                assemblyStationNames.Add(str);
            }

            _ds7TrqCartDataModel.AssemblyStations = assemblyStationNames;

            if (_ds7TrqCartDataModel.AssemblyStations.Count == 0)
            {
                CurrSeqCat4 = "";
                _ds7TrqCartDataModel.FastTable.Clear();
            }

            SelStation = CurrSeqCat4;

            if (SelStation == "" && _ds7TrqCartDataModel.AssemblyStations.Count > 0)
            {
                SelStation = _ds7TrqCartDataModel.AssemblyStations[0];
            }

            for (short i = 0; i < _ds7TrqCartDataModel.AssemblyStations.Count; ++i)
            {
                if (_ds7TrqCartDataModel.AssemblyStations[i] == SelStation)
                {
                    _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                    return;
                }
            }

            if (_ds7TrqCartDataModel.AssemblyStations.Count > 0)
            {
                _ds7TrqCartDataModel.SelectedAssemblyStationName = _ds7TrqCartDataModel.AssemblyStations[0];
                SelStation = _ds7TrqCartDataModel.SelectedAssemblyStationName;
            }
            CurrSeqCat4 = SelStation;
            modDatabase.AppendLogString("exit: UpdateStationsList()");
        }

        public void OnSequencesSelectedIndexChanged(string aNewSelection = "")
        {
            modDatabase.AppendLogString("enter: OnSequencesSelectedIndexChanged()");
            if(String.IsNullOrEmpty(aNewSelection))
            {
                SelProgram = _ds7TrqCartDataModel.SelectedProgramName;
            }
            else
            {
                SelProgram = aNewSelection; 
            }

            if ((SelProgram != null && SelProgram != CurrSeqCat1) || SelStation == null || SelStation != CurrSeqCat4 || !String.IsNullOrEmpty(aNewSelection))
            {
                SelStation = CurrSeqCat4;
                SelEquipmentType = CurrEquipmentType;
                SelEquipment = CurrEquipment;

                _ds7TrqCartDataModel.SelectedProgramName = SelProgram;
                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                cmbAssemblyStations_RebuildInProgress = true;
                cmbEquipmentType_RebuildInProgress = true;
                cmbEquipment_RebuildInProgress = true;


                var AssemblyStations = new ObservableCollection<string>();
                var EquipmentTypes = new ObservableCollection<string>();
                var Equipments = new ObservableCollection<string>();

                List<string> aList = ExtractAreasFromSequences(SelProgram);
                List<string> equipmentList = new List<string>();

                foreach (var str in aList)
                {
                    if (string.IsNullOrEmpty(str))
                    {
                        continue;
                    }

                    AssemblyStations.Add(str);
                    var assemblyStationArray = str.Contains("-") ? str.Split('-') : new string[0];
                    if (assemblyStationArray.Length > 0)
                    {
                        EquipmentTypes.Add(assemblyStationArray[0]);
                    }
                }

                _ds7TrqCartDataModel.SelectedEquipmentTypeName = null;
                _ds7TrqCartDataModel.SelectedEquipmentName = null;

                int i;

                for(i = 0; i < AssemblyStations.Count; ++i)
                {
                    if (AssemblyStations[i] == SelStation)
                    {
                        break;
                    }
                }

                if (i > 0 && i == AssemblyStations.Count)
                {
                    SelStation = AssemblyStations[0];
                    var assemblyStationArray = SelStation.Split('-');
                    SelEquipmentType = assemblyStationArray[0];
                    SelEquipment = string.Join("-", assemblyStationArray.Skip(1));
                }

                foreach (var str in aList)
                {
                    if (string.IsNullOrEmpty(str))
                    {
                        continue;
                    }

                    var assemblyStationArray = str.Contains("-") ? str.Split('-') : new string[0];
                    if (assemblyStationArray.Length > 0)
                    {
                        if (assemblyStationArray[0] == SelEquipmentType)
                        {
                            Equipments.Add(string.Join("-", assemblyStationArray.Skip(1)));
                        }
                    }
                }

                if (Equipments.Count > 0)
                {
                    SelEquipment = Equipments[0];
                }

                // The selected bindings need to be set before any data bindings if the data has changed
                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                _ds7TrqCartDataModel.AssemblyStations = AssemblyStations;
                _ds7TrqCartDataModel.EquipmentTypes = EquipmentTypes;
                _ds7TrqCartDataModel.Equipments = Equipments;

                cmbAssemblyStations_RebuildInProgress = false;
                cmbEquipmentType_RebuildInProgress = false;
                cmbEquipment_RebuildInProgress = false;

                Dispatcher.Invoke((Action)delegate () {
                    if (CurrSeqCat1 != SelProgram || !String.IsNullOrEmpty(aNewSelection))
                    {
                        InvokeSelectSequenceByMID150(RunSequenceDropdownType.AssemblyStations); // it should make CurrSeqCat1 = SelProgram
                    }
                });

            }

            modDatabase.AppendLogString("exit: OnSequencesSelectedIndexChanged()");
        }

        public void OnEquipmentTypesSelectedIndexChanged(string aNewSelection="")
        {
            modDatabase.AppendLogString("enter: OnEquipmentTypesSelectedIndexChanged()");
            if (String.IsNullOrEmpty(aNewSelection))
            {
                SelEquipmentType = _ds7TrqCartDataModel.SelectedEquipmentTypeName;
            }
            else
            {
                SelEquipmentType = aNewSelection;
            }

            if (SelEquipmentType == null || SelEquipmentType != CurrEquipmentType || !String.IsNullOrEmpty(aNewSelection))
            {
                SelEquipment = CurrEquipment;

                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                cmbAssemblyStations_RebuildInProgress = true;
                cmbEquipmentType_RebuildInProgress = true;
                cmbEquipment_RebuildInProgress = true;


                var AssemblyStations = new ObservableCollection<string>();
                var EquipmentTypes = new ObservableCollection<string>();
                var Equipments = new ObservableCollection<string>();

                List<string> aList = ExtractAreasFromSequences(SelProgram);

                foreach (var str in aList)
                {
                    if (string.IsNullOrEmpty(str))
                    {
                        continue;
                    }

                    AssemblyStations.Add(str);
                    var assemblyStationArray = str.Contains("-") ? str.Split('-') : new string[0];
                    if (assemblyStationArray.Length > 0)
                    {
                        EquipmentTypes.Add(assemblyStationArray[0]);
                        if (assemblyStationArray[0] == SelEquipmentType)
                        {
                            Equipments.Add(string.Join("-", assemblyStationArray.Skip(1)));
                        }
                    }
                }

                if (Equipments.Count > 0)
                {
                    SelStation = $"{SelEquipmentType}-{Equipments[0]}";
                    SelEquipment = Equipments[0];

                    _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                    _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                    _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;
                } else
                {
                    _ds7TrqCartDataModel.SelectedAssemblyStationName = null;
                    _ds7TrqCartDataModel.SelectedEquipmentTypeName = null;
                    _ds7TrqCartDataModel.SelectedEquipmentName = null;
                }

                int i;

                for (i = 0; i < AssemblyStations.Count; ++i)
                {
                    if (AssemblyStations[i] == SelStation)
                    {
                        break;
                    }
                }

                if (i > 0 && i == AssemblyStations.Count)
                {
                    SelStation = AssemblyStations[0];
                    var assemblyStationArray = SelStation.Split('-');
                    SelEquipmentType = assemblyStationArray[0];
                    SelEquipment = string.Join("-", assemblyStationArray.Skip(1));
                }


                // The selected bindings need to be set before any data bindings if the data has changed
                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                _ds7TrqCartDataModel.AssemblyStations = AssemblyStations;
                _ds7TrqCartDataModel.EquipmentTypes = EquipmentTypes;
                _ds7TrqCartDataModel.Equipments = Equipments;

                cmbAssemblyStations_RebuildInProgress = false;
                cmbEquipmentType_RebuildInProgress = false;
                cmbEquipment_RebuildInProgress = false;

                Dispatcher.Invoke((Action)delegate () {
                    if (SelEquipmentType != CurrEquipmentType || !String.IsNullOrEmpty(aNewSelection))
                    {
                        InvokeSelectSequenceByMID150(RunSequenceDropdownType.EquipmentType); // it should make CurrSeqCat1 = SelProgram
                    }

                    if (SelEquipment != CurrEquipment || !String.IsNullOrEmpty(aNewSelection))
                    {
                        InvokeSelectSequenceByMID150(RunSequenceDropdownType.Equipment); // it should make CurrSeqCat1 = SelProgram
                    }
                });

            }

            modDatabase.AppendLogString("exit: OnEquipmentTypesSelectedIndexChanged()");
        }

        public void OnEquipmentsSelectedIndexChanged(string aNewSelection ="")
        {
            modDatabase.AppendLogString("enter: OnEquipmentsSelectedIndexChanged()");
            if (String.IsNullOrEmpty(aNewSelection))
            {
                SelEquipment = _ds7TrqCartDataModel.SelectedEquipmentName;
            }
            else
            {
                SelEquipment = aNewSelection;
            }

            if (SelEquipment == null || SelEquipment != CurrEquipment || !String.IsNullOrEmpty(aNewSelection))
            {
                SelStation = $"{SelEquipmentType}-{SelEquipment}";

                cmbAssemblyStations_RebuildInProgress = true;
                cmbEquipmentType_RebuildInProgress = true;
                cmbEquipment_RebuildInProgress = true;

                // The selected bindings need to be set before any data bindings if the data has changed
                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                cmbAssemblyStations_RebuildInProgress = false;
                cmbEquipmentType_RebuildInProgress = false;
                cmbEquipment_RebuildInProgress = false;

                Dispatcher.Invoke((Action)delegate () {
                    if (SelEquipment != CurrEquipment || !String.IsNullOrEmpty(aNewSelection))
                    {
                        InvokeSelectSequenceByMID150(RunSequenceDropdownType.Equipment); // it should make CurrSeqCat1 = SelProgram
                    }
                });

            }
            modDatabase.AppendLogString("exit: OnEquipmentsSelectedIndexChanged()");
        }

        public void OnStationsSelectedIndexChanged(string aNewSelection ="")
        {
            modDatabase.AppendLogString("enter: OnStationsSelectedIndexChanged()");
            if (String.IsNullOrEmpty(aNewSelection))
            {
                SelStation = _ds7TrqCartDataModel.SelectedAssemblyStationName;
            }
            else
            {
                SelStation = aNewSelection;
            }

            if (SelStation == null || SelStation != CurrSeqCat4 || !String.IsNullOrEmpty(aNewSelection))
            {
                string[] selStationArray = new string[0];
                if (SelStation != null)
                {
                    selStationArray = SelStation.Contains("-") ? SelStation.Split('-') : new string[0];
                }

                if (selStationArray.Length > 0)
                {
                    SelEquipmentType = selStationArray[0];
                    if (selStationArray.Length > 1)
                    {
                        SelEquipment = string.Join("-", selStationArray.Skip(1));
                    }
                }

                cmbAssemblyStations_RebuildInProgress = true;
                cmbEquipmentType_RebuildInProgress = true;
                cmbEquipment_RebuildInProgress = true;

                var AssemblyStations = new ObservableCollection<string>();
                var EquipmentTypes = new ObservableCollection<string>();
                var Equipments = new ObservableCollection<string>();

                List<string> aList = ExtractAreasFromSequences(SelProgram);
                List<string> equipmentList = new List<string>();

                foreach (var str in aList)
                {
                    if (string.IsNullOrEmpty(str))
                    {
                        continue;
                    }

                    AssemblyStations.Add(str);
                    var assemblyStationArray = str.Contains("-") ? str.Split('-') : new string[0];
                    if (assemblyStationArray.Length > 0)
                    {
                        EquipmentTypes.Add(assemblyStationArray[0]);
                    }
                }

                _ds7TrqCartDataModel.SelectedEquipmentTypeName = null;
                _ds7TrqCartDataModel.SelectedEquipmentName = null;

                int i;

                for (i = 0; i < AssemblyStations.Count; ++i)
                {
                    if (AssemblyStations[i] == SelStation)
                    {
                        var assemblyStationArray = SelStation.Split('-');
                        SelEquipmentType = assemblyStationArray[0];
                        SelEquipment = string.Join("-", assemblyStationArray.Skip(1));
                        break;
                    }
                }

                if (i > 0 && i == AssemblyStations.Count)
                {
                    var assemblyStationArray = SelStation.Split('-');
                    SelEquipmentType = assemblyStationArray[0];
                    SelEquipment = string.Join("-", assemblyStationArray.Skip(1));
                }

                foreach (var str in aList)
                {
                    if (string.IsNullOrEmpty(str))
                    {
                        continue;
                    }

                    var assemblyStationArray = str.Contains("-") ? str.Split('-') : new string[0];
                    if (assemblyStationArray.Length > 0)
                    {
                        if (assemblyStationArray[0] == SelEquipmentType)
                        {
                            Equipments.Add(string.Join("-", assemblyStationArray.Skip(1)));
                        }
                    }
                }

                // The selected bindings need to be set before any data bindings if the data has changed
                _ds7TrqCartDataModel.SelectedAssemblyStationName = SelStation;
                _ds7TrqCartDataModel.SelectedEquipmentTypeName = SelEquipmentType;
                _ds7TrqCartDataModel.SelectedEquipmentName = SelEquipment;

                _ds7TrqCartDataModel.EquipmentTypes = EquipmentTypes;
                _ds7TrqCartDataModel.Equipments = Equipments;

                cmbAssemblyStations_RebuildInProgress = false;
                cmbEquipmentType_RebuildInProgress = false;
                cmbEquipment_RebuildInProgress = false;

                Dispatcher.Invoke((Action)delegate () {
                    if (SelStation != CurrSeqCat4 || !String.IsNullOrEmpty(aNewSelection))
                    {
                        InvokeSelectSequenceByMID150(RunSequenceDropdownType.AssemblyStations); // it should make CurrSeqCat1 = SelProgram
                    }
                });

            }
            modDatabase.AppendLogString("exit: OnStationsSelectedIndexChanged()");
        }

        private void InvokeSelectSequenceByMID150(RunSequenceDropdownType dropdownType)
        {
            modDatabase.AppendLogString("enter: InvokeSelectSequenceByMID150()"); 
            
            if (dropdownType == RunSequenceDropdownType.AssemblyStations)
            {
                SelectSequenceByMID150(String.Format("%{0}%{1}%{2}", SelProgram, SelEquipmentType, SelEquipment));
            }
            else
            {
                if (dropdownType == RunSequenceDropdownType.EquipmentType)
                {
                    SelectSequenceByEquipmentTypeOrEquipment(SelEquipmentType, RunSequenceDropdownType.EquipmentType);
                }
                else
                {
                    SelectSequenceByEquipmentTypeOrEquipment(SelEquipment, RunSequenceDropdownType.Equipment);
                }
            }

            Seq.Step_Renamed = 1;
            for (int x = 1; x < ToolLib.ToolInfo.Length; ++x)
            {
                ToolLib.ToolInfo[x].intCurrentStepNumber = -1;
            }

            bool oldOPToolEnabled = modCommunicationStatus.pboolOPToolEnabled;
            modCommunicationStatus.pboolOPToolEnabled = true;

            LinqShowStepsData();

            SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM);

            modCommunicationStatus.pboolOPToolEnabled = oldOPToolEnabled;

            Dispatcher.Invoke((Action)delegate () {
                App.RunSeqCtrl.stepTable.SelectedIndex = Seq.Step_Renamed - 1;
                App.RunSeqCtrl.stepTable.Focus();
            });

            modDatabase.AppendLogString("exit: InvokeSelectSequenceByMID150()");

            //if(CurrSeqCat3 != "ABC")
            //{
            //    new Thread((delegate ()
            //    {
            //        Thread.Sleep(3000);
            //        int seqId = myComm.SeqIdFromCategory3Label("ABC");
            //    })).Start();
            //}
        }
    }
}
