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
        public event CloseControlEventHandler OnCloseControl;

        public SequenceOptionsControl()
        {
            InitializeComponent();
        }

        public void Initialize()
        {
            btnApply.IsEnabled = false;
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            DS7TrqCartDataModel model = App.RunSeqModel;

            btnApply.IsEnabled = false;

            string settingsKey = CartConfig.GetSettingsKey();

            CartConfig.SeqOpt.AutoStep = model.SeqOptions.IsAutoStep;
            CartConfig.SeqOpt.bAllowReruns = model.SeqOptions.IsAllowreruns;
            CartConfig.SeqOpt.bAutoRerun = model.SeqOptions.IsAllowAutoRun;


            string autoStep = Convert.ToString(model.SeqOptions.IsAutoStep);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoStep, autoStep);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoStep, "", autoStep);


            string autoRerun = Convert.ToString(model.SeqOptions.IsAllowAutoRun);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AutoRerun, autoRerun);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AutoRerun, "", autoRerun);


            string allowReruns = Convert.ToString(model.SeqOptions.IsAllowreruns);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.AllowReruns, allowReruns);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.AllowReruns, "", allowReruns);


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

            if (model.SeqOptions.IsAllowDefaultPattern)
            {
                CartConfig.SeqOpt.PatternOption = (short)CartConfig.PatternOptions.DEFAULT_PATTERN;
            }
            else if (model.SeqOptions.IsAllowStarPattern)
            {
                CartConfig.SeqOpt.PatternOption = (short)CartConfig.PatternOptions.STAR_PATTERN;
            }
            else
            {
                CartConfig.SeqOpt.PatternOption = (short)CartConfig.PatternOptions.CIRCLE_PATTERN;
            }

            string pattern_Option = Convert.ToString(CartConfig.SeqOpt.PatternOption);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.Pattern_Option, pattern_Option);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.Pattern_Option, "", pattern_Option);

            CartConfig.CurrCfg.DoLogTraces = model.SeqOptions.IsDoLogTraces;
            CartConfig.GenCfg.DoLogTraces = Convert.ToString(CartConfig.CurrCfg.DoLogTraces); 
            CartConfig.INI.WriteEntryKeyValue(CartConfig.DO_LOG_TRACES, "", CartConfig.GenCfg.DoLogTraces);


            ToolLib.pBoolMultiToolsEnabled = Convert.ToBoolean(model.SeqOptions.ISMultipleToolsSelect);

            string multiToolsSelect = Convert.ToString(model.SeqOptions.ISMultipleToolsSelect);
            Interaction.SaveSetting(settingsKey, CartConfig.SeqOpSECTION, CartConfig.MultiToolsSelectName, multiToolsSelect);
            CartConfig.INI.WriteEntryKeyValue(CartConfig.MultiToolsSelectName, "", multiToolsSelect);

            StringBuilder tools = new StringBuilder();
            StringBuilder addresses = new StringBuilder();
            CartConfig.listDSTR_Tools.Clear();
            CartConfig.listDSTR_IPAddresses.Clear();
            CartConfig.listOPIPAddresses.Clear();

            foreach (var arow in model.DSTRToolCollection)
            {
                if (arow.ToolSerial != null)
                {
                    string toolSerial = arow.ToolSerial;
                    if (!string.IsNullOrEmpty(toolSerial))
                    {
                        arow.ToolSerial = toolSerial;
                    }

                    string smax_torque = arow.MaxTorque.ToString();
                    double max_torque = 0;
                    if (!string.IsNullOrEmpty(smax_torque))
                    {
                        double.TryParse(smax_torque, out max_torque);
                        if (max_torque <= 0)
                        {
                            max_torque = -1;
                        }
                        arow.MaxTorque = max_torque;
                    }

                    if (!string.IsNullOrEmpty(toolSerial))
                    {
                        CartConfig.listDSTR_Tools.Add(new CartConfig.OPTool() { ToolSerial = toolSerial, MaxTorque = max_torque });
                        if (max_torque > 0)
                        {
                            toolSerial += ':' + max_torque.ToString();
                        }
                        tools.Append(tools.Length > 0 ? (',' + toolSerial) : toolSerial);
                    }
                }
            }
            if (tools.Length == 0)
            {
                tools.Append("NONE");
            }

            string strDSTR_TOOLS = tools.ToString();
            Interaction.SaveSetting(settingsKey, CartConfig.ConfigSECTION, CartConfig.DSTR_TOOLS, addresses.ToString());
            CartConfig.INI.WriteEntryKeyValue(CartConfig.DSTR_TOOLS, "", strDSTR_TOOLS);

            tools.Clear();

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

        private void Pattern_Clicked(object sender, RoutedEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }

        private void GrdDSTRTools_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }

        private void GrdDSTRControllers_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }

        private void grdOPControllers_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            btnApply.IsEnabled = true;
            MainWindow.UpdateSecurityTimer();
        }
    }
}
