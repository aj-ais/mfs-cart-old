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
    /// Interaction logic for ProgramNamesControl.xaml
    /// </summary>
    public partial class ProgramNamesControl : UserControl, IEditor
    {
        public event CloseControlEventHandler OnCloseControl;
        public ProgramNamesControl()
        {
            InitializeComponent();
            DataContext = App.RunSeqModel;
        }

        private void lstProgramNames_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedProgramName = lstProgramNames.SelectedItem as String;
            if(string.IsNullOrEmpty(selectedProgramName) == false)
            {
                App.RunSeqModel.SelectedProgramName = selectedProgramName;
            }
        }

        private void btnCollapseSideMenu_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }
    }
}
