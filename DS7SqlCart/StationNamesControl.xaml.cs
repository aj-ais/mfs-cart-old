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
    /// Interaction logic for StationNamesControl.xaml
    /// </summary>
    public partial class StationNamesControl : UserControl, IEditor
    {
        public event CloseControlEventHandler OnCloseControl;

        public StationNamesControl()
        {
            InitializeComponent();
            DataContext = App.RunSeqModel;
        }

        private void btnCollapseSideMenu_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }

        private void lstStationNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStationName = lstStationNames.SelectedItem as String;
            if (string.IsNullOrEmpty(selectedStationName) == false)
            {
                App.RunSeqModel.SelectedAssemblyStationName = selectedStationName;
            }
        }
    }
}
