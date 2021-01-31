using System;
using System.Collections.Generic;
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

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for BuildNamesControl.xaml
    /// </summary>
    public partial class BuildNamesControl : UserControl, IEditor
    {
        public event CloseControlEventHandler OnCloseControl;
        public BuildNamesControl()
        {
            InitializeComponent();
            DataContext = App.RunSeqModel;
        }

        private void lstBuildNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedBuildName = lstBuildNames.SelectedItem as String;
            if (string.IsNullOrEmpty(selectedBuildName) == false)
            {
                App.RunSeqModel.SelectedBuildName = selectedBuildName;
            }
        }

        private void btnCollapseSideMenu_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }
    }
}
