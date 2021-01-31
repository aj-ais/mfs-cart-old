using DS7Cart;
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
    /// Interaction logic for EnterNewBuildAndSeqControl.xaml
    /// </summary>
    public partial class EnterNewBuildAndSeqControl : UserControl
    {
        public event CloseControlEventHandler OnCloseControl;

        NewBuildAndSeqModel model = NewBuildAndSeqModel.GetInstance();

        public EnterNewBuildAndSeqControl()
        {
            InitializeComponent();
            
            DataContext = model;
        }


 
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }
    }
}
