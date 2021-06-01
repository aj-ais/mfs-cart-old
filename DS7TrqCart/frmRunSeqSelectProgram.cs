using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Text;

using VB = Microsoft.VisualBasic;
using System.Threading;
using System.IO;
using XCoreNet;
using XSoftOpen;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace DS7Cart
{

    internal partial class frmRunSeq : System.Windows.Forms.Form
    {
        private string SelBuild = null;
        private string SelProgram = null;
        private string SelStation = null;

        private void UpdateBuildList()
        {
            SelBuild = CurrBuild;

            string sFileMask = CartConfig.GenCfg.BuildDataPath + "*.DS7BuildData.accdb";
            string sFileName = FileSystem.Dir(sFileMask);

            cboBuildNames.Items.Clear();
            while (!string.IsNullOrEmpty(sFileName))
            {
                string sBuild = Util.TrimPathAndExtensionsFromFilename(sFileName); 
                if(!string.IsNullOrEmpty(sBuild))
                {
                    cboBuildNames.Items.Add(Util.TrimPathAndExtensionsFromFilename(sBuild));
                }
                sFileName = FileSystem.Dir();
            }

            for (short i = 0; i < cboBuildNames.Items.Count; ++i)
            {
                if (Microsoft.VisualBasic.Compatibility.VB6.Support.GetItemString(cboBuildNames, i) == SelBuild)
                {
                    cboBuildNames.SelectedIndex = i;
                    return;
                }
            }

            if (cboBuildNames.Items.Count > 0)
            {
                cboBuildNames.SelectedIndex = 0;
            }
        }

        private void SetFormForSelectedBuild()
        {
            if (_cmdToolBarBtn_0.Text == STOP_TEXT) // stop if running
            {
                _cmdToolBarBtn_0.PerformClick(); 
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
        }

        private bool cboBuildNamesValidating()
        {
            bool Cancel = false;

            if (Strings.Len(cboBuildNames.Text) > 50)
            {
                Interaction.MsgBox("**** Invalid build number length.  Build number must be 1..50 characters", MsgBoxStyle.ApplicationModal, sTitle);
                Cancel = true;
            }
            else
            if (!Util.CheckForValidBuildName(cboBuildNames.Text))
            {
                Interaction.MsgBox("**** Invalid characters in build number" + sTitle);
                Cancel = true;
            }
            if(Cancel)
            {
                cboBuildNames.Text = SelBuild; 
            }
            return Cancel;
        }

        private void cboBuildNamesLeave()
        {
            if (SelBuild != cboBuildNames.Text)
            {
                SelBuild = cboBuildNames.Text;
                SetFormForSelectedBuild();
            }
        }

        private void cboBuildNamesSelectedIndexChanged()
        {
            if(SelBuild != cboBuildNames.Text)
            {
                SelBuild = cboBuildNames.Text;
                SetFormForSelectedBuild();
            }
        }


        private void UpdateComboList(ComboBox aCombo, List<string> aList, string selectionText)
        {
            aCombo.Items.Clear();
            foreach (var str in aList)
            {
                if(string.IsNullOrEmpty(str))
                {
                    continue; 
                }
                aCombo.Items.Add(str);
                int w = TextRenderer.MeasureText(str, aCombo.Font).Width;
                if (w > aCombo.Width)
                {
                    aCombo.Width = w;
                }
            }

            for (short i = 0; i < aCombo.Items.Count; ++i)
            {
                if (Microsoft.VisualBasic.Compatibility.VB6.Support.GetItemString(aCombo, i) == selectionText)
                {
                    aCombo.SelectedIndex = i;
                    return;
                }
            }

            if (aCombo.Items.Count > 0)
            {
                aCombo.SelectedIndex = 0;
            }
        }


        private void UpdateProgramsList()
        {
            SelProgram = CurrSeqCat1;
            UpdateComboList(cboSequences, ExtractProgramsFromSequences(), SelProgram); 
        }

        private void cboSequencesSelectedIndexChanged()
        {
            SelProgram = cboSequences.Text;
            if(SelProgram != CurrSeqCat1 || SelStation is null)
            {
                SelStation = CurrSeqCat4;
                UpdateComboList(cboStations, ExtractAreasFromSequences(SelProgram), SelStation);
                if(CurrSeqCat1 != SelProgram)
                {
                    SelectSequenceByMID150(); // it should make CurrSeqCat1 = SelProgram
                }
            }

        }

        private void cboStationsSelectedIndexChanged()
        {
            SelStation = cboStations.Text; 
            if(SelStation != CurrSeqCat4)
            {
                SelectSequenceByMID150(); 
            }
        }

        private void SelectSequenceByMID150()
        {
            SelectSequenceByMID150(String.Format("%{0}%{1}", SelProgram, SelStation));

            ShowStepsData(DS7Cart.MyProject.Forms.fAdo.StepDataCtl.Recordset);
            Module1.fRunSeqForm.SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM);
        }
    }
}
