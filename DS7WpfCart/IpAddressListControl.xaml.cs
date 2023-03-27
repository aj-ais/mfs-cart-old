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
    /// Interaction logic for IpAddressListControl.xaml
    /// </summary>
    public partial class IpAddressListControl : UserControl, IEditor
    {
        public event CloseControlEventHandler OnCloseControl;
        public IpAddressListControl()
        {
            InitializeComponent();
            DataContext = App.RunSeqModel;
        }

        private void btnCollapseSideMenu_Click(object sender, RoutedEventArgs e)
        {
            OnCloseControl?.Invoke(this, new CloseEventArgs());
        }
    }
}
