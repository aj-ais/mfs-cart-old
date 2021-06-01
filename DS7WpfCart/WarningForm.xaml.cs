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
using System.Windows.Shapes;

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for WarningForm.xaml
    /// </summary>
    public partial class WarningForm : Window
    {
        public string WarningText { get; set; }
        public WarningForm()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BoxPassword_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    btnClose.Focus();
                    e.Handled = true; 
                    Task.Delay(10).ContinueWith(p =>
                    {
                        App.Current.Dispatcher.Invoke(() => this.Close());
                    });
                    return; 
            }
            e.Handled = false; 
        }
    }
}
