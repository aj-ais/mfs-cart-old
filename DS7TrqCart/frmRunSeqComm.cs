using System;
using System.Windows.Forms;
using System.Threading;

namespace DS7Cart
{

    internal partial class frmRunSeq : System.Windows.Forms.Form
    {
        public RunSeqComm myComm = new RunSeqComm(); 


        private string SendCartStepParameters()
        {
            return myComm.SendCartStepParameters(); 
        }

        private string EnableTool()
        {
            return myComm.EnableTool();
        }

        public string DisableTool()
        {
            return myComm.DisableTool();
        }



        public bool SelectSequenceByMID150(string identificator)
        {
            return myComm.SelectSequenceByMID150(identificator);
        }








        public void InitializeMyComm()
        {
            myComm.onGet_Steps = () => { return Module1.fRunSeqForm.Steps; };
            myComm.onGet_Seq = () => { return Module1.fRunSeqForm.Seq; };
            myComm.onGet_pstrToolSerial = () => { return Module1.fRunSeqForm.pstrToolSerial; };
            myComm.onSet_pstrToolSerial = delegate (string str)
            {
                Module1.fRunSeqForm.pstrToolSerial = str;
            };
            myComm.onGet_StepDataCtl = () => { return MyProject.Forms.fAdo.StepDataCtl;  }; 


            DS7Cart.RunSeqComm.onSplashHint = delegate (string str)
            {
                MyProject.Forms.frmSplash.lblLog.Text = str; System.Windows.Forms.Application.DoEvents();
            };

            myComm.onMyAPI_evChangeConnectionStatus = delegate (bool start)
            {
                BeginInvoke((Action)delegate ()
                {
                    Module1.fRunSeqForm.LoadConnectivityStatusView();
                });
            };


            myComm.onUpdateControls_evNewRundown = delegate (float sngTorque, float sngAngle, string strTimeStamp)
            {
                BeginInvoke((Action)delegate
                {
                    Module1.fRunSeqForm.UpdateControls_evNewRundown(sngTorque, sngAngle, strTimeStamp);
                });
            };

            myComm.onChangeTcpStatus = delegate (string text, string color)
            {
                BeginInvoke((Action)delegate ()
                {
                    var frm = Module1.fRunSeqForm;
                    frm.lblClecoTestOutput.Visible = true;
                    frm.lblClecoTestOutput.Text = text;
                    frm.lblClecoTestOutput.BackColor = color == "Green"? System.Drawing.Color.Green: System.Drawing.Color.Yellow;
                });
            };

            myComm.onStartCommunicationsCallback = delegate (string text)
            {
                BeginInvoke((Action)delegate () {
                    var frm = Module1.fRunSeqForm;

                    frm.lblClecoTestOutput.Text = text;

                    frm.lblClecoTestOutput.Visible = true;

                    frm.lblClecoTestOutput.BackColor = System.Drawing.Color.Green;
                });
            };

            myComm.onStopCommunicationsCallback = delegate (bool lock_GUI, int connector, int subscriber)
            {
                BeginInvoke((Action)delegate () {
                    var frm = Module1.fRunSeqForm;
                    if (lock_GUI)
                    {
                        frm.SeqEx_Main((short)EventCodes.EVCODE_STOP_PRESSED);
                    }
                    frm.lblClecoTestOutput.Visible = true;
                    frm.lblClecoTestOutput.Text = "Subscriber " + connector.ToString() + "," + subscriber.ToString() + " " + "stopped communication";
                    frm.lblClecoTestOutput.BackColor = System.Drawing.Color.Yellow;

                    Interlocked.Decrement(ref modApexAPI.pintBackgroundCommunications);
                });

            };

            myComm.onIdentifierDownloadCallback = delegate ()
            {
                BeginInvoke((Action)delegate ()
                {
                    CartConfig.GenCfg.HighTorqueWarnLimit = 0; // Disable high torque warning dialog. 

                    Module1.fRunSeqForm.ShowStepsData(DS7Cart.MyProject.Forms.fAdo.StepDataCtl.Recordset);
                    Module1.fRunSeqForm.SeqEx_Main((short)EventCodes.EVCODE_START_FROM_PROGRAM);

                    Interlocked.Decrement(ref modApexAPI.pintBackgroundCommunications);
                });
            };

            myComm.onSendCartStepParameters = delegate ()
            {
                BeginInvoke((Action)delegate ()
                {
                    Module1.fRunSeqForm.lblTAY.Visible = Steps[Seq.Step_Renamed].bAngleEnabled;
                });
            };

            myComm.onSelectPsetByMID18 = delegate (short pset)
            {
                BeginInvoke((Action)delegate () {
                    if (pset != Seq.Step_Renamed)
                    {
                        Module1.fRunSeqForm.ParamDownLoadComplete(null, null);
                        Seq.Step_Renamed = pset;
                        Module1.fRunSeqForm.SeqEx_Main((short)EventCodes.EVCODE_NEW_STEP_SELECTED);
                    }
                    else
                    {
                        Module1.fRunSeqForm.LoadFastTable();
                    }
                });
            };

            myComm.synchrLoadCartProgramWithClecoResults = delegate (float sngTorque, float sngAngle, string strTimeStamp, string pstrToolModel_Spindle)
            {
                Invoke((Action)delegate () {
                    Module1.fRunSeqForm.LoadCartProgramWithClecoResults(sngTorque, sngAngle, strTimeStamp, pstrToolModel_Spindle);

                });
            };

            myComm.onActivateSeqId = delegate (string seqId, string cat1Label, string cat4Label)
            {
                if (seqId.Length > 0)
                {
                    Module1.fRunSeqForm.ActivateSeqID(seqId, cat1Label, cat4Label);
                }
            };


            myComm.doBeginInvoke = delegate (Delegate func)
            {
                BeginInvoke(func);
            };

            myComm.doInvoke = delegate (Delegate func)
            {
                Invoke(func);
            };

            myComm.doRunIdle = delegate (Delegate func)
            {
                if (InvokeRequired)
                {
                    if (func == null)
                    {
                        Thread.Sleep(10);
                    }
                    else
                    {
                        func.DynamicInvoke(null);
                    }
                }
                else
                {
                    Application.DoEvents();
                }
            };


            myComm.InitializeConnections();

        }

    }


}
