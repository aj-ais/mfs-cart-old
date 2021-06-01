using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
 
namespace DS7Cart
{
	internal partial class dlgSeqOptions : System.Windows.Forms.Form
	{

			// Section name for storing Sequence Options data in registry
		private const string SECTION = "SeqOptions";



		private void AuditMethodOption_CheckedChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			
				//short Index = AuditMethodOption.GetIndex((RadioButton)eventSender);
				cmdApply11.Enabled = true;
			
		}


		private void AuditOption_CheckedChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			                //short Index = AuditOption.GetIndex((RadioButton)eventSender);
				cmdApply11.Enabled = true;			
		}


		private void chkAltRundownAudit1_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
		}

		private void dlgSeqOptions_Load(System.Object eventSender, System.EventArgs eventArgs)
		{

            System.Windows.Forms.Form form = this;
            Module1.Language.LoadResStrings(ref form);

			// Init CollectGraphOptions combobox
			//
			//InitCollectGraphCombo();

			// Set the checkboxes to the values that have been read from the registry
			//
            
			_chkSeqOpt_0.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.AutoStep);
            
            this._chkSeqOpt_0.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.AutoStep);
            chkAllowReruns11.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.bAllowReruns);
            chkAutoRerun11.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.bAutoRerun);
			UpdateForRerunParams();

            //dataGridView1.Columns.Add("IPAddress", "IPAddress");
            //dataGridView1.Columns.Add("Name", "Name");

            //xCoreAddressBindingSource.DataSource = CartConfig.listATGIPAddresses;
            //dataGridView1.DataSource = xCoreAddressBindingSource; 

            //dataGridView1.AutoGenerateColumns = true;
            //dataGridView1.DataSource = xCoreAddressBindingSource; 

            //xCoreAddressBindingSource.Add((object)new CartConfig.XCoreAddress() { IPAddress = "192.168.0.0", Name = "Test" } );

            //dataGridView.Rows[4].Cells["Name"].Value.ToString();

            dataGridView1.Rows.Clear(); 

            foreach (var addr in CartConfig.listATGIPAddresses)
            {
                var addrXCore = (CartConfig.XCoreAddress)addr; 
                dataGridView1.Rows.Add(new string[] { addr.IPAddress, addrXCore.Options });
            }

            dataGridView2.Rows.Clear();

            foreach (var addr in CartConfig.listOPIPAddresses)
            {
                var addrOP = (CartConfig.OPAddress)addr;
                dataGridView2.Rows.Add(new string[] { addr.IPAddress, addrOP.Port.ToString() });
            }


            txtCartName.Text = CartConfig.GenCfg.CartName; 


            //_chkSeqOpt_1.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.bAllowTempChanges);
            //this._chkSeqOpt_1.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.bAllowTempChanges);

            //this._chkSeqOpt_2.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.PrintGraphIfReject);

            //this._chkSeqOpt_4.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.ProductionMode);
            //this._chkSeqOpt_3.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.ProdModeAutoBuildName);

            //this._chkSeqOpt_5.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.PromptForRejectReason);
            ////this._chkSeqOpt_6.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.ManualStepStart);

            //this._chkSeqOpt_7.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.bAutoPrintAfterStep);

            this._chkSeqOpt_6.CheckState = (CheckState)Util.BooleanToCheckbox(ref ToolLib.pBoolMultiToolsEnabled);

			//_AuditOption_0.Checked = false;
			// None
			//_AuditOption_1.Checked = false;
			// Optional
			//_AuditOption_2.Checked = false;
			// Required
            //if (CartConfig.SeqOpt.AuditOption == 0)
            //{
            //   _AuditOption_0.Checked = true;
            //}
            //else if (CartConfig.SeqOpt.AuditOption == 1)
            //{
            //    _AuditOption_1.Checked = true;
            //}
            //else if (CartConfig.SeqOpt.AuditOption == 2)
            //{
            //   _AuditOption_2.Checked = true;
            //}
           
            //string auditopt = "_AuditOption_" + CartConfig.SeqOpt.AuditOption;
            //((RadioButton)(this.Controls.Find(auditopt, true)[0])).Checked = true; // CheckState = CheckState.Checked;
            //string auditmethod = "_AuditMethodOption_" + CartConfig.SeqOpt.AuditMethod_Renamed;
            //((RadioButton)(this.Controls.Find(auditmethod, true)[0])).Checked = true; // CheckState = CheckState.Checked;
			if (Convert.ToBoolean(CartConfig.SeqOpt.RerunOption)) {
				_optRerunOption_0.Checked = false;
				_optRerunOption_1.Checked = true;
			} else {
				_optRerunOption_0.Checked = true;
				_optRerunOption_1.Checked = false;
			}
            bool val=CartConfig.SeqOpt.AlternateRundownAudit;
            //chkAltRundownAudit11.CheckState = (CheckState)Util.BooleanToCheckbox(ref CartConfig.SeqOpt.AlternateRundownAudit);

            //this.txtDelayBetRunDwns.Text = Convert.ToString(CartConfig.SeqOpt.DelayBetRunDwns);
			cmdApply11.Enabled = false;

            this.cmdApply11.Text = "Apply";
            this.cmdDone11.Text = "Done";
		}



		private void cboCollectGraphs1_SelectedIndexChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
		}



		private void chkSeqOpt_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
		}

        private string Parse_IPAddress(string addr)
        {
            if (!string.IsNullOrEmpty(addr))
            {
                var addrs = addr.Split(new char[] { ',' });
                addr = !string.IsNullOrEmpty(addrs[0].Trim()) ? addrs[0].Trim() : (addrs.Length > 1) ? addrs[1].Trim() : "";
            }
            if (!string.IsNullOrEmpty(addr))
            {
                Regex parseRegex = new Regex(@"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b");
                MatchCollection matches = parseRegex.Matches(addr);
                if (matches.Count != 1)
                {
                    addr = "";
                }

            }

            return addr; 
        }

		private void cmdApply1_Click(System.Object eventSender, System.EventArgs eventArgs)
		{

            // Set values in memory and save to registry
            //
            //CartConfig.SeqOpt.bAllowTempChanges = Convert.ToBoolean(_chkSeqOpt_1.CheckState);
            //CartConfig.SeqOpt.PrintGraphIfReject = Convert.ToBoolean(_chkSeqOpt_2.CheckState);
            //CartConfig.SeqOpt.ProductionMode = Convert.ToBoolean(_chkSeqOpt_4.CheckState);
            //CartConfig.SeqOpt.ProdModeAutoBuildName = Convert.ToBoolean(_chkSeqOpt_3.CheckState);
            //CartConfig.SeqOpt.PromptForRejectReason = Convert.ToBoolean(_chkSeqOpt_5.CheckState);
            //short chkseqopt = (short)_chkSeqOpt_7.CheckState;
            //CartConfig.SeqOpt.bAutoPrintAfterStep = Util.CheckboxToBoolean(ref chkseqopt);
            //CartConfig.SeqOpt.CollectGraphs = cboCollectGraphs11.Text;

            string settingsKey = DS7Cart.MyProject.Application.Info.AssemblyName;

            CartConfig.SeqOpt.AutoStep = Convert.ToBoolean(_chkSeqOpt_0.CheckState);


            short chkallowrerun = (short)chkAllowReruns11.CheckState;
            CartConfig.SeqOpt.bAllowReruns = Util.CheckboxToBoolean(ref chkallowrerun);


            short chkautorerun1 = (short)chkAutoRerun11.CheckState;
            CartConfig.SeqOpt.bAutoRerun = Util.CheckboxToBoolean(ref chkautorerun1);


            string autoRerun = Convert.ToString(chkAutoRerun11.CheckState);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoRerun, autoRerun);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoRerun, "", autoRerun);


            string allowReruns = Convert.ToString(chkAllowReruns11.CheckState);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AllowReruns, allowReruns);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AllowReruns, "", allowReruns);


            //CartConfig.SeqOpt.ManualStepStart = Convert.ToBoolean(_chkSeqOpt_6.CheckState);

            //CartConfig.SeqOpt.DelayBetRunDwns = Convert.ToInt16(txtDelayBetRunDwns.Text);

            //if (_AuditOption_0.Checked) {
            //	CartConfig.SeqOpt.AuditOption = (short)CartConfig.AuditOptions.AUDIT_NONE;
            //} else if (_AuditOption_1.Checked) {
            //             CartConfig.SeqOpt.AuditOption = (short)CartConfig.AuditOptions.AUDIT_OPTIONAL;
            //} else {
            //             CartConfig.SeqOpt.AuditOption = (short)CartConfig.AuditOptions.AUDIT_REQUIRED;
            //}

            //if (_AuditMethodOption_0.Checked) {
            //	//CartConfig.SeqOpt.AuditMethod = CartConfig.AuditMethod.AUDIT_USING_TCM;
            //             CartConfig.SeqOpt.AuditMethod_Renamed = (short)CartConfig.AuditMethod.AUDIT_USING_TCM;
            //} else {
            //	//CartConfig.SeqOpt.AuditMethod = CartConfig.AuditMethod.AUDIT_USING_290;
            //             CartConfig.SeqOpt.AuditMethod_Renamed = (short)CartConfig.AuditMethod.AUDIT_USING_290;
            //}

            if (_optRerunOption_0.Checked) {
                CartConfig.SeqOpt.RerunOption = (short)CartConfig.RerunOptions.RERUN1FASTENER;
			} else {
                CartConfig.SeqOpt.RerunOption = (short)CartConfig.RerunOptions.RERUNALLFASTENER;
			}

            string rerun_Option = Convert.ToString(CartConfig.SeqOpt.RerunOption);
            Interaction.SaveSetting(DS7Cart.MyProject.Application.Info.AssemblyName, CartConfig.SeqOpSECTION, CartConfig.Rerun_Option, rerun_Option);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.Rerun_Option, "", rerun_Option);


            //bool chkalt=Convert.ToBoolean(chkAltRundownAudit11.CheckState);
            //CartConfig.SeqOpt.AlternateRundownAudit = Convert.ToBoolean(Util.BooleanToCheckbox(ref chkalt));



            string autoStep = Convert.ToString(_chkSeqOpt_0.CheckState);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoStep, autoStep);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoStep, "", autoStep);



            ToolLib.pBoolMultiToolsEnabled = Convert.ToBoolean(_chkSeqOpt_6.CheckState);

            string multiToolsSelect = Convert.ToString(_chkSeqOpt_6.CheckState); 
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.MultiToolsSelectName, multiToolsSelect);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.MultiToolsSelectName, "", multiToolsSelect);



            StringBuilder addresses = new StringBuilder(); 
            CartConfig.listATGIPAddresses.Clear();
            CartConfig.listOPIPAddresses.Clear();

            foreach (DataGridViewRow arow in dataGridView1.Rows)
            {
                if(arow.Cells[0].Value != null)
                {
                    string addr = Parse_IPAddress(arow.Cells[0].Value.ToString());
                    if (!string.IsNullOrEmpty(addr))
                    {
                        arow.Cells[0].Value = addr;
                    }
                  
                    if (!string.IsNullOrEmpty(addr))
                    {
                        CartConfig.listATGIPAddresses.Add(new CartConfig.XCoreAddress() { IPAddress = addr });
                        addresses.Append(addresses.Length > 0 ? (',' + addr) : addr);
                    }
                }
            }
            if(addresses.Length == 0)
            {
                addresses.Append("NONE");
            }

            string strATG_IP_ADDRESSES = addresses.ToString();
            Interaction.SaveSetting(settingsKey, CartConfig.ConfigSECTION, CartConfig.ATG_IP_ADDRESSES, addresses.ToString());
            CartConfig.INI.WriteEntryKeyValue(CartConfig.ATG_IP_ADDRESSES, "", strATG_IP_ADDRESSES);

            addresses.Clear(); 
            foreach (DataGridViewRow arow in dataGridView2.Rows)
            {
                if (arow.Cells[0].Value != null)
                {
                    string addr = Parse_IPAddress(arow.Cells[0].Value.ToString());
                    if (!string.IsNullOrEmpty(addr))
                    {
                        arow.Cells[0].Value = addr;
                    }

                    string sport = arow.Cells[1].Value?.ToString();
                    int port = 0; 
                    if (!string.IsNullOrEmpty(sport))
                    {
                        int.TryParse(sport, out port); 
                        if(port <= 0)
                        {
                            port = 4545; 
                        }
                        arow.Cells[1].Value = port.ToString();
                    }

                    if (!string.IsNullOrEmpty(addr))
                    {
                        CartConfig.listOPIPAddresses.Add(new CartConfig.OPAddress() { IPAddress = addr, Port = port });
                        if (port > 0)
                        {
                            addr += ':' + port.ToString(); 
                        }
                        addresses.Append(addresses.Length > 0 ? (',' + addr) : addr);
                    }
                }
            }
            if (addresses.Length == 0)
            {
                addresses.Append("NONE");
            }

            string strOP_IP_ADDRESSES = addresses.ToString(); 
            Interaction.SaveSetting(settingsKey, CartConfig.ConfigSECTION, CartConfig.OP_IP_ADDRESSES, strOP_IP_ADDRESSES);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.OP_IP_ADDRESSES, "", strOP_IP_ADDRESSES);


            string strCartName = txtCartName.Text; 
            if(strCartName != CartConfig.GenCfg.CartName)
            {
                Interaction.SaveSetting(settingsKey, CartConfig.ConfigSECTION, CartConfig.CartName, strCartName);
                CartConfig.INI.WriteEntryKeyValue(CartConfig.CartName, "", strCartName);
                CartConfig.GenCfg.CartName = strCartName;
            }

            cmdApply11.Enabled = false;


        }

		private void cmdDone1_Click(System.Object eventSender, System.EventArgs eventArgs)
		{
			this.Close();
		}


		private void optRerunOption_CheckedChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			
				//short Index = optRerunOption.GetIndex((RadioButton)eventSender);
				cmdApply11.Enabled = true;
			
		}


		private void txtDelayBetRunDwns_TextChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
		}

        //private void InitCollectGraphCombo()
        //{

        //	string[] CollectGraphOptions = new string[4];
        //	//Array to hold Collect Graph Options
        //	short i = 0;
        //	short iCurr = 0;

        //	CollectGraphOptions[1] = "Never";
        //	CollectGraphOptions[2] = "RejectsOnly";
        //	CollectGraphOptions[3] = "All";

        //	iCurr = -1;
        //          cboCollectGraphs11.Items.Clear();
        //	for (i = Convert.ToInt16((Information.LBound(CollectGraphOptions) + 1)); i <= Information.UBound(CollectGraphOptions); i++) {
        //		this.cboCollectGraphs11.Items.Add(CollectGraphOptions[i]);
        //              if (CollectGraphOptions[i] == CartConfig.SeqOpt.CollectGraphs)
        //              {
        //                  iCurr = Convert.ToInt16(i - 1);
        //              }
        //	}

        //	this.cboCollectGraphs11.SelectedIndex = iCurr;

        //}



        private void chkAllowReruns1_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
			if (chkAllowReruns11.CheckState == 0)
				chkAutoRerun11.CheckState = System.Windows.Forms.CheckState.Unchecked;
			UpdateForRerunParams();
		}



		private void chkAutoRerun1_CheckStateChanged(System.Object eventSender, System.EventArgs eventArgs)
		{
			cmdApply11.Enabled = true;
			UpdateForRerunParams();
		}


		private void UpdateForRerunParams()
		{

			if (chkAllowReruns11.CheckState == (CheckState)1) {
				chkAutoRerun11.Enabled = true;
			} else {
				chkAutoRerun11.Enabled = false;
			}

		}

        private void _AuditOption_0_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void _AuditOption_1_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void _AuditOption_2_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void _AuditMethodOption_0_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void _AuditMethodOption_1_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void chkAltRundownAudit11_CheckedChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            cmdApply11.Enabled = true;
        }

        private void txtCartName_TextChanged(object sender, EventArgs e)
        {
            cmdApply11.Enabled = true;
        }
    }
}
