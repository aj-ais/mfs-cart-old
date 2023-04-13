using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

using DS7Cart; 

namespace DS7TrqCartWpf
{
    public partial class RunSeqControl : UserControl
    {
        internal RunSeqComm myComm = null;// = new RunSeqComm();

        private string SendCartStepParameters()
        {
            return myComm.SendCartStepParameters();
        }

        public string DisableTool()
        {
            return myComm.DisableTool();
        }

        public string EnableTool()
        {
            return myComm.EnableTool();
        }

        public bool SelectSequenceByMID150(string identificator)
        {
            return myComm.SelectSequenceByMID150(identificator);
        }








        public void InitializeMyComm()
        {
            if(myComm == null)
            {
                myComm = new RunSeqComm();
            }
            myComm.onGet_Steps = () => { return App.RunSeqCtrl.Steps; };
            myComm.onGet_Seq = () => { return App.RunSeqCtrl.Seq; };
            myComm.onGet_CurrentBuildNumber = () => { return App.RunSeqCtrl.CurrBuild; };
            myComm.onGet_CurrentStationName = () => { return App.RunSeqCtrl.CurrSeqCat4; };
     
            myComm.onGet_pstrToolSerial = () => { return App.RunSeqCtrl.pstrToolSerial; };
            myComm.onSet_pstrToolSerial = delegate (string str)
            {
                App.RunSeqCtrl.pstrToolSerial = str; 
            };

            RunSeqComm.onSplashHint = delegate (string str)
            {
                Dispatcher.BeginInvoke((Action)delegate ()
                {
                    App.RunSeqModel.SplashHint = str;
                });
            };

            myComm.onMyAPI_evChangeConnectionStatus = delegate (bool doStart)
            {
                Dispatcher.BeginInvoke((Action)delegate ()
                {
                    LoadConnectivityStatusView();
                    if(doStart)
                    {
                        Start_Programmatically();
                    }
                });
            };


            myComm.onUpdateControls_evNewRundown = delegate (float sngTorque, float sngAngle, string strTimeStamp)
            {
                Dispatcher.BeginInvoke((Action)delegate
                {
                    UpdateControls_evNewRundown(sngTorque, sngAngle, strTimeStamp);
                });
            };

            myComm.onChangeTcpStatus = delegate (string text, string color)
            {
                Dispatcher.BeginInvoke((Action)delegate ()
                {
                    DS7TrqCartDataModel.GetInstance().SystemErrorDetails = text;
                    DS7TrqCartDataModel.GetInstance().SystemErrorColor = color;
                });
            };

            myComm.onStartCommunicationsCallback = delegate (string text)
            {
                Dispatcher.BeginInvoke((Action)delegate () {
                    DS7TrqCartDataModel.GetInstance().SystemErrorDetails = text;
                    DS7TrqCartDataModel.GetInstance().SystemErrorColor = "Green";
                });
            };

            myComm.onStopCommunicationsCallback = delegate (bool lock_GUI, int connector, int subscriber)
            {
                Dispatcher.BeginInvoke((Action)delegate () {
                    if (lock_GUI)
                    {
                        SeqEx_Main((short)EventCodes.EVCODE_STOP_PRESSED);
                    }

                    modDatabase.AppendLogString(string.Format("releasing gate: onStopCommunicationsCallback() {0} {1} {2}", lock_GUI, connector, subscriber));
                    Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                });

            };

            myComm.onIdentifierDownloadCallback = delegate ()
            {
                Dispatcher.BeginInvoke((Action)delegate ()
                {
                    Seq.Step_Renamed = 1;
                    CartConfig.GenCfg.HighTorqueWarnLimit = 0; // Disable high torque warning dialog. 

                    LinqShowStepsData();

                    SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM);

                    Interlocked.Decrement(ref modCommunicationStatus.pintBackgroundCommunications);
                });
            };

            myComm.onSendCartStepParameters = delegate ()
            {
                Dispatcher.BeginInvoke((Action)delegate ()
                {
                    tbTay.Visibility = Steps[Seq.Step_Renamed].bAngleEnabled ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
                });
            };

            myComm.onSelectPsetByMID18 = delegate (short pset)
            {
                Dispatcher.BeginInvoke((Action)delegate () {
                    if (pset != Seq.Step_Renamed)
                    {
                        ParamDownLoadComplete(null, null);
                        Seq.Step_Renamed = pset;
                        SeqEx_Main((short)EventCodes.EVCODE_NEW_STEP_SELECTED);
                    }
                    else
                    {
                        LoadFastTableCrossThread();
                    }
                });
            };

            myComm.synchrStoreRundownResultsDebug = delegate (float sngTorque, float sngAngle, string strTimeStamp, string pstrToolModel_Spindle)
            {
                Dispatcher.Invoke((Action)delegate () {
                    InvokeToolRuntimeControls();

                    StoreRundownResult2FastDataDebug(sngTorque, sngAngle, strTimeStamp, pstrToolModel_Spindle);

                    SeqEx_Main((short)EventCodes.EVCODE_NEW_CYCLECOUNT, true);

                    LoadFastTableCrossThread();

                });
            };

            myComm.synchrStoreRundownResults = delegate (float sngTorque, float sngAngle, string strTimeStamp, int resBits, string pstrToolModel_Spindle)
            {
                Dispatcher.Invoke((Action)delegate () {
                    InvokeToolRuntimeControls();

                    StoreRundownResult2FastData(sngTorque, sngAngle, strTimeStamp, resBits, pstrToolModel_Spindle);

                    SeqEx_Main((short)EventCodes.EVCODE_NEW_CYCLECOUNT);

                    myComm.myOP.SignalRundownStored2Db();

                    LoadFastTableCrossThread();

                });
            };

            myComm.onActivateSeqId = delegate (string seqId, string cat1Label, string cat4Label)
            {
                LinqActivateSeqID(seqId, cat1Label, cat4Label);
            };

            myComm.onGet_SeqIdFromCategory3Label = (string cat3Label) => { 
                int seqId = LingGetSeqIdFromCategory3Label(cat3Label);
                if(seqId != -1)
                {
                    if (App.MainWindow.isScanning)
                    {
                        App.MainWindow.isScanning = false;
                    }
                    if (App.MainWindow.qRCodeWindowTracker.IsTriggered)
                    {
                        var vin = cat3Label;
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.ShowQRCode(vin, QRCoder.QRCodeGenerator.ECCLevel.Q, vin);
                        App.RunSeqCtrl.resetQRCodeText();
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.qrCodeTextBox.Text = "";
                        App.RunSeqCtrl.qrCodeGeneratorControlWindow.SetupQRCodeScan();
                    }
                    Dispatcher.BeginInvoke((Action)delegate () {
                        LinqOpenCurrBuildAndSeq(-1, seqId);
                    });
                }
                return seqId; 
            };

            myComm.onGuiBarCodeRead = (string barCode) => {
                Dispatcher.BeginInvoke((Action)delegate () {
                    if (DS7TrqCartWpf.RunSeqControl.IsWindowOpen<DS7TrqCartSql.QRCodeGeneratorControl>())
                    {
                        qrCodeGeneratorControlWindow.Close();
                    }
                    qrCodeGeneratorControlWindow = new DS7TrqCartSql.QRCodeGeneratorControl();
                    qrCodeGeneratorControlWindow.Show();
                    qrCodeGeneratorControlWindow.ShowQRCode(barCode, QRCoder.QRCodeGenerator.ECCLevel.Q, barCode);
                });
            };


            myComm.doBeginInvoke = delegate (Delegate func)
            {
                Dispatcher.BeginInvoke(func);
            };

            modDatabase.doBeginInvoke = delegate (Delegate func)
            {
                Dispatcher.BeginInvoke(func);
            };

            myComm.doInvoke = delegate (Delegate func)
            {
                Dispatcher.Invoke(func);
            };

            myComm.doRunIdle = delegate (Delegate func)
            {
                if (!Dispatcher.CheckAccess())
                {
                    if (func == null)
                    {
                        Task.Yield();
                    }
                    else
                    {
                        func.DynamicInvoke(null);
                    }
                }
                else
                {
                    System.Windows.Forms.Application.DoEvents();
                }
            };


            myComm.InitializeConnections();

        }
    }
}
