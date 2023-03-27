using DS7Cart;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static System.Environment;

namespace DS7TrqCartWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static MainWindow MainWindow { get; set; }
        public static RunSeqControl RunSeqCtrl { get; set; }
        public static IpAddressListControl iPAddressListCtrl { get; set; }
        public static ShowRundownsControl ShowRundownCtrl { get; set; }
        public static SequenceOptionsControl SequenceOptionsCtrl { get; set; }
        public static EditSequenceControl EditSequenceCtrl { get; set; }
        public static EnterNewBuildAndSeqControl EnterNewBuildAndSeqCtrl { get; set; }
        public static ProgramNamesControl ProgramNamesCtrl { get; set; }
        public static BuildNamesControl BuildNamesCtrl { get; set; }
        public static StationNamesControl StationNamesCtrl { get; set; }

        public static DS7TrqCartDataModel RunSeqModel { get; set; }

        public static string ModulePath;

        public static int CurrEdit_SeqId = 1;
        public static int CurrEdit_Step = 1;

        public static Mutex mutex;

        public static void AppInit()
        {

            try
            {
                mutex = Mutex.OpenExisting("DS7Cart");
                if (mutex != null)
                {
                    Application.Current.Shutdown(); 
                    return;
                }
            }
            catch (WaitHandleCannotBeOpenedException)
            {
                mutex = new Mutex(true, "DS7Cart");
            }

            ModulePath = Directory.GetParent(Assembly.GetExecutingAssembly().Location) + "\\"; 

        }
    }
}
