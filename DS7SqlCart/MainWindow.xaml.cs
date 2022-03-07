using DS7Cart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        RunSeqControl runSeqCtrl;
        static MainWindow me;
        internal ATimerTracker tracker;
        internal AQRCodeWindowTracker qRCodeWindowTracker;
        internal TabItem lastSelectedTabItem = null;
        internal bool isScanning = false;
        public MainWindow()
        {
            App.AppInit(); 
            InitializeComponent();
            //imgLogo.Source = new BitmapImage(new Uri(@"Images\Ashes_(1895).bmp", UriKind.Relative)); ; 
            me = this; 
        }

        private void btnExitApplication_Click(object sender, RoutedEventArgs e)
        {
            App.RunSeqCtrl.CloseDbFiles(); 
            modDatabase.CloseLogFile();
            this.Close();
        }

        //private void btnCollapseSideMenu_Click(object sender, RoutedEventArgs e)
        //{
        //    CollapseSideMenu();
        //}

        //private void CollapseSideMenu()
        //{
        //    leftMenuPlaceholder.Width = new GridLength(40);
        //    btnExpandSideMenu.Visibility = Visibility.Visible;
        //    imgLogo.Visibility = Visibility.Collapsed;
        //    btnCollapseSideMenu.Visibility = Visibility.Collapsed;
        //    title.Visibility = Visibility.Collapsed;
        //}

        //private void btnExpandSideMenu_Click(object sender, RoutedEventArgs e)
        //{
        //    ExpandSideMenu();
        //}

        //private void ExpandSideMenu()
        //{
        //    leftMenuPlaceholder.Width = new GridLength(180);
        //    btnExpandSideMenu.Visibility = Visibility.Collapsed;
        //    imgLogo.Visibility = Visibility.Visible;
        //    btnCollapseSideMenu.Visibility = Visibility.Visible;
        //    title.Visibility = Visibility.Visible;
        //}

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                //System.Drawing.Image theImage = System.Drawing.Image.FromFile("galaxy.png");
                //System.Drawing.Bitmap theBitmap = new System.Drawing.Bitmap(theImage);
                //theBitmap.Save("galaxy.ico", System.Drawing.Imaging.ImageFormat.Icon);


                App.RunSeqModel = DS7TrqCartDataModel.GetInstance();
                DataContext = App.RunSeqModel;

                tracker = (ATimerTracker)FindResource("timerTracker");
                tracker.PropertyChanged += ActivateTimer_PropertyChanged;

                qRCodeWindowTracker = (AQRCodeWindowTracker)FindResource("qrCodeWindowTracker");
                qRCodeWindowTracker.PropertyChanged += ActivateQRCodeWindow_PropertyChanged;

                mnuOptions.Visibility = Visibility.Collapsed; 

                InitializeControls();

                runSeqCtrl = App.RunSeqCtrl;

                placeholder.Children.Clear();

                placeholder.Children.Add(runSeqCtrl);

                runSeqCtrl.Initialize();

                tabItemSequences.Content = App.SequenceOptionsCtrl;

                App.SequenceOptionsCtrl.DataContext = App.RunSeqModel;

                tabItemPermanentSequences.Content = App.EditSequenceCtrl;
                tabItemShowRundowns.Content = App.ShowRundownCtrl;
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    if (inner.Message != null)
                    {
                        err += "\r\n" + inner.Message;
                    }
                    inner = inner.InnerException;
                }
                Util.DisplayErrorMessage(ref err);
            }
        }

        private void InitializeControls()
        {
            App.MainWindow = this;

            App.RunSeqCtrl = new RunSeqControl
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.iPAddressListCtrl = new IpAddressListControl
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.ShowRundownCtrl = new ShowRundownsControl
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.SequenceOptionsCtrl = new SequenceOptionsControl
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.EditSequenceCtrl = new EditSequenceControl
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.EnterNewBuildAndSeqCtrl = new EnterNewBuildAndSeqControl()
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.ProgramNamesCtrl = new ProgramNamesControl()
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.BuildNamesCtrl = new BuildNamesControl()
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.StationNamesCtrl = new StationNamesControl()
            {
                Margin = new Thickness(10, 10, 10, 5)
            };

            App.RunSeqModel.SplashHint = "Reading Config"; //System.Windows.Forms.Application.DoEvents();

            CartConfig.CartConfigInit(App.RunSeqCtrl.SeqExInit);

            ToolLib.ToolLib_Init();

            CartConfig.SetCurrentBuildAndSeq(ref App.RunSeqCtrl.CurrSeq, ref App.RunSeqCtrl.CurrSeqId, ref App.RunSeqCtrl.CurrBuild);


            App.RunSeqModel.InitializeRunOptions();


            App.RunSeqCtrl.ClearRundownInfo();

        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            //If A or S is pressed
            /*if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                shiftPressed = true;
            }
            if (shiftPressed && e.Key == Key.D5)
            {
                shiftPressed = false;
                qRCodeWindowTracker.IsTriggered = false;
                qRCodeWindowTracker.IsTriggered = true;
                e.Handled = true;
            }*/
            bool shouldOpenQRCodeWindow = Keyboard.FocusedElement != App.RunSeqCtrl.qrCodeScanTextBox && ((!qRCodeWindowTracker.IsTriggered && Keyboard.FocusedElement.GetType().Name != "TextBox") || (qRCodeWindowTracker.IsTriggered && (Keyboard.FocusedElement == App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox || Keyboard.FocusedElement.GetType().Name != "TextBox")));
            if (shouldOpenQRCodeWindow)
            {
                if (!isScanning)
                {
                    isScanning = true;
                }
                tracker.IsTriggered = false;
                var currentFocusedElement = Keyboard.FocusedElement;
                currentFocusedElement.Focusable = false;
                Keyboard.ClearFocus();
                App.RunSeqCtrl.qrCodeScanTextBox.Focus();
                if (qRCodeWindowTracker.IsTriggered)
                {
                    qRCodeWindowTracker.IsTriggered = false;
                }
                qRCodeWindowTracker.IsTriggered = true;
                App.RunSeqCtrl.qrCodeGeneratorControlWindow.Activate();
                App.RunSeqCtrl.qrCodeGeneratorControlWindow.Focus();
                App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Focus();
                currentFocusedElement.Focusable = true;
            } else if (Keyboard.FocusedElement != this)
            {
                /*if (e.Key == Key.Enter)
                {
                    if (qRCodeWindowTracker.IsTriggered && Keyboard.FocusedElement == App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox)
                    {
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.SetupQRCodeScan();
                        var vin = App.RunSeqCtrl.qrCodeScanTextBox.Text;
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.ShowQRCode(vin, QRCoder.QRCodeGenerator.ECCLevel.Q, vin);
                        App.RunSeqCtrl.resetQRCodeText();
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Text = "";
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.SetupQRCodeScan();
                        scanningQRCode = false;
                    }
                    else
                    {
                        var currentFocusedElement = Keyboard.FocusedElement;
                        currentFocusedElement.Focusable = false;
                        Keyboard.ClearFocus();
                        Activate();
                        Focus();
                        currentFocusedElement.Focusable = true;
                    }
                } else */if (shouldOpenQRCodeWindow)
                {
                    if (!isScanning)
                    {
                        isScanning = true;
                    }
                    tracker.IsTriggered = false;
                    var currentFocusedElement = Keyboard.FocusedElement;
                    currentFocusedElement.Focusable = false;
                    Keyboard.ClearFocus();
                    App.RunSeqCtrl.qrCodeScanTextBox.Focus();
                    if (qRCodeWindowTracker.IsTriggered)
                    {
                        qRCodeWindowTracker.IsTriggered = false;
                    }
                    qRCodeWindowTracker.IsTriggered = true;
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.Activate();
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.Focus();
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Focus();
                    currentFocusedElement.Focusable = true;
                }
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            App.RunSeqCtrl.DisableTool();
            App.RunSeqCtrl.CloseDbFiles();
            modDatabase.CloseLogFile(); 
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }
        

        private void OnCloseWorkspaceControl(object sender, CloseEventArgs e)
        {
            placeholder.Children.Clear();
        }

        private void mnuSequences_Click(object sender, RoutedEventArgs e)
        {
            placeholder.Children.Clear();
            App.SequenceOptionsCtrl.Initialize();
            //placeholder.Children.Add(App.SequenceOptionsCtrl);

            tabPlaceholder.Visibility = Visibility.Visible;
            placeholder.Visibility = Visibility.Collapsed;
            tabItemSequences.Visibility = Visibility.Visible;
            tabItemSequences.IsSelected = true;

            tabItemRunSeqControlPlaceholder.Content = App.RunSeqCtrl;

            App.SequenceOptionsCtrl.OnCloseControl -= OnCloseWorkspaceControl;
            App.SequenceOptionsCtrl.OnCloseControl += OnCloseWorkspaceControl;
        }

        private void StationMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if(e.OriginalSource != null)
            {
                App.RunSeqModel.SelectedAssemblyStationName = ((MenuItem)e.OriginalSource).Header.ToString();
            }
        }

        private void ProgramsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource != null)
            {
                App.RunSeqModel.SelectedProgramName = ((MenuItem)e.OriginalSource).Header.ToString();
            }
        }


        private void BuildMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource != null)
            {
                App.RunSeqModel.SelectedBuildName = ((MenuItem)e.OriginalSource).Header.ToString();
            }
        }

        private void mnuParameterChanges_Click(object sender, RoutedEventArgs e)
        {
            placeholder.Children.Clear();

            App.CurrEdit_SeqId = App.RunSeqCtrl.CurrSeqId;
            App.CurrEdit_Step = App.RunSeqCtrl.Seq.Step_Renamed;

            App.EditSequenceCtrl.Initialize();

            tabPlaceholder.Visibility = Visibility.Visible;
            placeholder.Visibility = Visibility.Collapsed;
            tabItemPermanentSequences.Visibility = Visibility.Visible;
            tabItemRunSeqControlPlaceholder.Content = App.RunSeqCtrl;
            tabItemPermanentSequences.IsSelected = true;

            //App.EditSequenceCtrl.OnCloseControl -= App.EditSequenceCtrl.OnCloseEditSequenceControl;
            //App.EditSequenceCtrl.OnCloseControl += App.EditSequenceCtrl.OnCloseEditSequenceControl;
            //App.EditSequenceCtrl.OnCloseControl -= OnCloseWorkspaceControl;
            //App.EditSequenceCtrl.OnCloseControl += OnCloseWorkspaceControl;
        }

        private void mnuShowRundowns_Click(object sender, RoutedEventArgs e)
        {
            placeholder.Children.Clear();

            App.ShowRundownCtrl.UpdateRundowns();

            tabPlaceholder.Visibility = Visibility.Visible;
            placeholder.Visibility = Visibility.Collapsed;
            tabItemShowRundowns.Visibility = Visibility.Visible;
            tabItemRunSeqControlPlaceholder.Content = App.RunSeqCtrl;
            tabItemShowRundowns.IsSelected = true;

            App.ShowRundownCtrl.OnCloseControl -= OnCloseWorkspaceControl;
            App.ShowRundownCtrl.OnCloseControl += OnCloseWorkspaceControl;
        }

        private void TabItemUpdateFocus()
        {
            if (tabItemPermanentSequences.Visibility == Visibility.Visible)
            {
                tabItemPermanentSequences.Focus();
            }
            if (tabItemShowRundowns.Visibility == Visibility.Visible)
            {
                tabItemShowRundowns.Focus();
            }
            if (tabItemSequences.Visibility == Visibility.Visible)
            {
                tabItemSequences.Focus();
            }
        }

        private void ReopenRunSeqCtrl(bool resetStepNumber = false)
        {
            if (resetStepNumber)
            {
                var obj = Task.Run(async () =>
                {
                    await Task.Delay(100);
                    App.RunSeqCtrl.Seq.Step_Renamed = 1;
                    await Dispatcher.BeginInvoke((Action)delegate ()
                    {
                        App.RunSeqCtrl.stepTable.SelectedIndex = App.RunSeqCtrl.Seq.Step_Renamed - 1;
                        App.RunSeqCtrl.stepTable.Focus();
                    });
                });
            }
            if (App.EditSequenceCtrl?.UpdatedStepNumber != null)
            {
                App.RunSeqCtrl.UpdateStatusAndInstr("", "Downloading parameters for step", "Yellow"); 
                var obj = Task.Run(async () =>
                {
                    await Task.Delay(100);
                    await Dispatcher.BeginInvoke((Action)delegate ()
                    {
                        short step = Convert.ToInt16(App.EditSequenceCtrl.UpdatedStepNumber);
                        App.EditSequenceCtrl.UpdatedStepNumber = null;
                        App.RunSeqCtrl.ReopenCurrBuildAndSeq(step);
                        if (App.RunSeqCtrl.Seq.State == (short)States.STATE_STOPPED)
                        {
                            App.RunSeqCtrl.SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM);
                        }
                        if (App.RunSeqCtrl.stepTable.SelectedIndex != step - 1)
                        {
                            App.RunSeqCtrl.SetCurrFastFromProgram(1, step);

                            App.RunSeqCtrl.Seq.Step_Renamed = -1;
                            App.RunSeqCtrl.stepTable.SelectedIndex = step - 1;
                            App.RunSeqCtrl.Seq.Step_Renamed = step;
                        }
                        App.RunSeqCtrl.UpdateDisplayForCurrentState();
                    });
                });
            }
        }

        private void tabPlaceholder_SelectionChanged(object sender, RoutedEventArgs e)
        {
            // Select first step here if RunSeqControl
            if((sender as TabControl).SelectedItem == null)
            {
                return;
            } 
            TabItem tabItem = (sender as TabControl).SelectedItem as TabItem;
            if(tabItemRunSeqControlPlaceholder == tabItem)
            {
                ReopenRunSeqCtrl(tabItemRunSeqControlPlaceholder != lastSelectedTabItem);
                lastSelectedTabItem = tabItem;
            } else
            {
                lastSelectedTabItem = null;
            }
        }


        private void btnSequencesClose_Click(object sender, RoutedEventArgs e)
        {
            tabItemSequences.Visibility = Visibility.Collapsed;

            if(tabItemPermanentSequences.Visibility != Visibility.Visible && tabItemShowRundowns.Visibility != Visibility.Visible)
            {
                tabItemRunSeqControlPlaceholder.Content = null;
                placeholder.Children.Add(App.RunSeqCtrl);

                tabPlaceholder.Visibility = Visibility.Collapsed;
                placeholder.Visibility = Visibility.Visible;
            }
            TabItemUpdateFocus();
        }

        private void btnParameterSequencesClose_Click(object sender, RoutedEventArgs e)
        {
            App.EditSequenceCtrl.btnClose_Click(null, null); 

            tabItemPermanentSequences.Visibility = Visibility.Collapsed;

            if (tabItemSequences.Visibility != Visibility.Visible && tabItemShowRundowns.Visibility != Visibility.Visible)
            {
                tabItemRunSeqControlPlaceholder.Content = null;
                placeholder.Children.Add(App.RunSeqCtrl);
                tabPlaceholder.Visibility = Visibility.Collapsed;
                placeholder.Visibility = Visibility.Visible;

                ReopenRunSeqCtrl(true); 
            }
            TabItemUpdateFocus();
        }

        private void btnShowRundownsClose_Click(object sender, RoutedEventArgs e)
        {
            tabItemShowRundowns.Visibility = Visibility.Collapsed;

            if (tabItemPermanentSequences.Visibility != Visibility.Visible && tabItemSequences.Visibility != Visibility.Visible)
            {
                tabItemRunSeqControlPlaceholder.Content = null;
                placeholder.Children.Add(App.RunSeqCtrl);

                tabPlaceholder.Visibility = Visibility.Collapsed;
                placeholder.Visibility = Visibility.Visible;
            }
            TabItemUpdateFocus();
        }

        public static void UpdateSecurityTimer()
        {
            ATimerTracker tracker = (ATimerTracker)me.FindResource("timerTracker");
            if (tracker != null)
            {
                tracker.IsTriggered = true;
            }
        }

        private static void ActivateQRCodeWindow_PropertyChanged(Object sender, PropertyChangedEventArgs args)
        {
            AQRCodeWindowTracker aQRCodeWindowTracker = (AQRCodeWindowTracker)sender;
            if (args.PropertyName == "IsTriggered")
            {
                if (!aQRCodeWindowTracker.IsTriggered && RunSeqControl.IsWindowOpen<DS7TrqCartSql.QRCodeGeneratorControl>())
                {
                    if (!App.RunSeqCtrl.qrCodeGeneratorControlWindow.isClosing)
                    {
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.Close();
                    }
                    /*App.RunSeqCtrl.stepTable.Focusable = true;
                    App.RunSeqCtrl.stepTable.Focus();*/
                } else if (aQRCodeWindowTracker.IsTriggered && !RunSeqControl.IsWindowOpen<DS7TrqCartSql.QRCodeGeneratorControl>())
                {
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow = new DS7TrqCartSql.QRCodeGeneratorControl();
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.Show();
                    var vin = App.RunSeqCtrl.qrCodeScanTextBox.Text;
                    var qrCodeFilename = App.RunSeqCtrl.qrCodeScanTextBox.Text;
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.ShowQRCode(vin, QRCoder.QRCodeGenerator.ECCLevel.Q, qrCodeFilename);
                    App.RunSeqCtrl.resetQRCodeText();
                    App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Text = "";
                }
            }
        }

        private static void ActivateTimer_PropertyChanged(Object sender, PropertyChangedEventArgs args)
            {
                if (args.PropertyName == "IsTriggered")
                {
                    ATimerTracker item = (ATimerTracker)sender;
                    if (item.IsTriggered)
                    {
                        if(item.ATimer != null)
                        {
                            item.ATimer.Change(5 * 60000, 0); 
                        }
                        else
                        {
                            try
                            {
                                WarningForm warning = new DS7TrqCartWpf.WarningForm()
                                {
                                    Title = "Security: Enter Password",
                                    WarningText = "",
                                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                                };
                                warning.txtCaution.Visibility = Visibility.Collapsed;
                                warning.boxPassword.Visibility = Visibility.Visible;
                                warning.boxPassword.Width = warning.Width * 0.95;
                                warning.boxPassword.Focus(); 
                                warning.ShowDialog();

                                string passw = warning.boxPassword.Password;

                                int j = (from aPassw in CartConfig.GenCfgType.Passw where aPassw == passw select aPassw).Count();
                                if(j > 0)
                                {
                                    item.ATimer = new Timer((object state) =>
                                    {
                                        ATimerTracker tracker = (ATimerTracker)me.FindResource("timerTracker");
                                        tracker.IsTriggered = false;

                                    }, null, 5 * 60000, 0);

                                    Task.Delay(10).ContinueWith(p =>
                                    {
                                        App.Current.Dispatcher.Invoke(() => {
                                            me.mnuOptions.Visibility = Visibility.Visible;
                                            App.RunSeqCtrl.cmbBuildNames.IsEditable = true;
                                            App.RunSeqCtrl.cmbBuildNames.IsEnabled = true;
                                        });
                                    });
                                }
                                else
                                {
                                    item.IsTriggered = false; 
                                }
                            }
                            catch (Exception)
                            {
                                item.IsTriggered = false;
                            }
                        }
                    }
                    else
                    {
                        item.ATimer = null;
                        Task.Delay(10).ContinueWith(p =>
                        {
                            App.Current.Dispatcher.Invoke(() => {
                                if (me.tabItemPermanentSequences.Visibility == Visibility.Visible)
                                {
                                    me.btnParameterSequencesClose_Click(null, null);
                                }
                                if (me.tabItemSequences.Visibility == Visibility.Visible)
                                {
                                    me.btnSequencesClose_Click(null, null);
                                }
                                me.mnuOptions.Visibility = Visibility.Collapsed;
                                App.RunSeqCtrl.cmbBuildNames.IsEditable = false;
                                App.RunSeqCtrl.cmbBuildNames.IsEnabled = false;
                            });
                        });
                    }
                }
            }

        }
}
