using DS7Cart;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for SequenceOptionsControl.xaml
    /// </summary>
    public partial class SequenceOptionsControl : UserControl
    {
        DS7TrqCartDataModel model;

        public event CloseControlEventHandler OnCloseControl;

        public SequenceOptionsControl()
        {
            InitializeComponent();

            model = App.RunSeqModel;
            DataContext = model;
        }

        public void Initialize()
        {
            btnApply.IsEnabled = false;

            model.SeqOptions.IsAutoStep = CartConfig.SeqOpt.AutoStep;

            model.SeqOptions.IsAllowreruns = CartConfig.SeqOpt.bAllowReruns;
            model.SeqOptions.IsAllowAutoRun = CartConfig.SeqOpt.bAutoRerun;
            UpdateForRerunParams();

            model.DSTRControllerCollection.Clear();

            foreach (var addr in CartConfig.listDSTR_IPAddresses)
            {
                var addrDSTR = (CartConfig.OPAddress)addr;
                model.DSTRControllerCollection.Add(new DSTRControllers { IpAddress = addr.IPAddress, Port = addrDSTR.Port.ToString(), Options = addrDSTR.Options });
            }

            model.OPControllerCollection.Clear();
            foreach (var addr in CartConfig.listOPIPAddresses)
            {
                var addrOP = (CartConfig.OPAddress)addr;
                model.OPControllerCollection.Add(new OPControllers { IpAddress = addr.IPAddress, Port = addrOP.Port.ToString() });
            }

            model.SeqOptions.ISMultipleToolsSelect = ToolLib.pBoolMultiToolsEnabled;

            model.SeqOptions.IsDoLogTraces = CartConfig.CurrCfg.DoLogTraces; 

            if (Convert.ToBoolean(CartConfig.SeqOpt.RerunOption))
            {
                model.SeqOptions.IsAllowRerun1Faster = false;
                model.SeqOptions.IsAllowRerunAllInSteps = true;
            }
            else
            {
                model.SeqOptions.IsAllowRerun1Faster = true;
                model.SeqOptions.IsAllowRerunAllInSteps = false;
            }

            model.SeqOptions = model.SeqOptions;
        }

        private void UpdateForRerunParams()
        {
            model.SeqOptions.CanEnableAllowAutoRerun = model.SeqOptions.IsAllowreruns;
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            btnApply.IsEnabled = false;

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

            string settingsKey = CartConfig.GetSettingsKey();

            CartConfig.SeqOpt.AutoStep = model.SeqOptions.IsAutoStep;//Convert.ToBoolean(_chkSeqOpt_0.CheckState);


            //short chkallowrerun =  (short)chkAllowReruns11.CheckState;
            CartConfig.SeqOpt.bAllowReruns = model.SeqOptions.IsAllowreruns; //Util.CheckboxToBoolean(ref chkallowrerun);


            //short chkautorerun1 = (short)chkAutoRerun11.CheckState;
            CartConfig.SeqOpt.bAutoRerun = model.SeqOptions.IsAllowAutoRun;//Util.CheckboxToBoolean(ref chkautorerun1);


            string autoRerun = Convert.ToString(model.SeqOptions.IsAllowreruns);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoRerun, autoRerun);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoRerun, "", autoRerun);


            string allowReruns = Convert.ToString(model.SeqOptions.IsAllowRerun1Faster);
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

            if (model.SeqOptions.IsAllowRerun1Faster)
            {
                CartConfig.SeqOpt.RerunOption = (short)CartConfig.RerunOptions.RERUN1FASTENER;
            }
            else
            {
                CartConfig.SeqOpt.RerunOption = (short)CartConfig.RerunOptions.RERUNALLFASTENER;
            }

            string rerun_Option = Convert.ToString(CartConfig.SeqOpt.RerunOption);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.Rerun_Option, rerun_Option);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.Rerun_Option, "", rerun_Option);


            //bool chkalt=Convert.ToBoolean(chkAltRundownAudit11.CheckState);
            //CartConfig.SeqOpt.AlternateRundownAudit = Convert.ToBoolean(Util.BooleanToCheckbox(ref chkalt));



            string autoStep = Convert.ToString(model.SeqOptions.IsAutoStep);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoStep, autoStep);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoStep, "", autoStep);

            CartConfig.CurrCfg.DoLogTraces = model.SeqOptions.IsDoLogTraces;
            CartConfig.GenCfg.DoLogTraces = Convert.ToString(CartConfig.CurrCfg.DoLogTraces); 
            CartConfig.INI.WriteEntryKeyValue(CartConfig.DO_LOG_TRACES, "", CartConfig.GenCfg.DoLogTraces);


            ToolLib.pBoolMultiToolsEnabled = Convert.ToBoolean(model.SeqOptions.ISMultipleToolsSelect);

            string multiToolsSelect = Convert.ToString(model.SeqOptions.ISMultipleToolsSelect);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.MultiToolsSelectName, multiToolsSelect);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.MultiToolsSelectName, "", multiToolsSelect);

            StringBuilder addresses = new StringBuilder();
            CartConfig.listDSTR_IPAddresses.Clear();
            CartConfig.listOPIPAddresses.Clear();

            foreach (var arow in model.DSTRControllerCollection)
            {
                if (arow.IpAddress != null)
                {
                    string addr = Parse_IPAddress(arow.IpAddress);
                    if (!string.IsNullOrEmpty(addr))
                    {
                        arow.IpAddress = addr;
                    }

                    string sport = arow.Port?.ToString();
                    int port = 0;
                    if (!string.IsNullOrEmpty(sport))
                    {
                        int.TryParse(sport, out port);
                        if (port <= 0)
                        {
                            port = 4545;
                        }
                        arow.Port = port.ToString();
                    }

                    if (!string.IsNullOrEmpty(addr))
                    {
                        CartConfig.listDSTR_IPAddresses.Add(new CartConfig.OPAddress() { IPAddress = addr, Port = port, Options = arow.Options });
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

            string strDSTR_IP_ADDRESSES = addresses.ToString();
            Interaction.SaveSetting(settingsKey, CartConfig.ConfigSECTION, CartConfig.DSTR_IP_ADDRESSES, addresses.ToString());
            CartConfig.INI.WriteEntryKeyValue(CartConfig.DSTR_IP_ADDRESSES, "", strDSTR_IP_ADDRESSES);

            addresses.Clear();
            foreach (var arow in model.OPControllerCollection)
            {
                if (arow.IpAddress != null)
                {
                    string addr = Parse_IPAddress(arow.IpAddress);
                    if (!string.IsNullOrEmpty(addr))
                    {
                        arow.IpAddress = addr;
                    }

                    string sport = arow.Port?.ToString();
                    int port = 0;
                    if (!string.IsNullOrEmpty(sport))
                    {
                        int.TryParse(sport, out port);
                        if (port <= 0)
                        {
                            port = 4545;
                        }
                        arow.Port = port.ToString();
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

            App.RunSeqCtrl.SetSequenceOptions();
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


        private void Clicked(object sender, RoutedEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }

        private void GrdDSTRControllers_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }
    }
}
