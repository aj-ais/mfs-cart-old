using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
 
namespace DS7Cart
{
	static class modDatabase
	{
        public static System.IO.StreamWriter logFile = null;
        public static Action<Delegate> doBeginInvoke;

        public static void CreateNewLogFile(string eventName = "")
        {
            if(logFile != null)
            {
                logFile.Close();
                logFile.Dispose();
                logFile = null; 
            }

            if(CartConfig.CurrCfg.DoLogTraces == false)
            {
                return; 
            }

            DateTime dt = DateTime.Now;

            System.Text.StringBuilder str = new System.Text.StringBuilder(CartConfig.GenCfg.ConfigDataPath);

            str.Append("Log\\DS7CartLog_");

            str.Append($"{dt:yyyyMMddHHmmss}");
            if(eventName.Length > 0)
            {
                str.Append(eventName); 
            }

            str.Append(".txt"); 

            logFile = new System.IO.StreamWriter(str.ToString());

            logFileLastAccess = DateTime.Now; 
        }

        public static void AppendLogString(string str)
        {
            if(doBeginInvoke != null)
            {
                doBeginInvoke((Action)delegate ()
                {
                    Console.WriteLine($"++app++{DateTime.Now.Minute}:{DateTime.Now.Second}:{DateTime.Now.Millisecond}:{str}");
                });
            }

            if (CartConfig.CurrCfg.DoLogTraces == false)
            {
                return;
            }

            lock (logFileLock)
            {
                if (logFile == null)
                {
                    CreateNewLogFile();
                }

                DateTime dt = DateTime.Now;
                System.Text.StringBuilder outStr = new System.Text.StringBuilder($"{dt:HHmmss.fff}");
                outStr.Append(": ");
                outStr.Append(str);

                logFile.WriteLine(outStr.ToString());

                logFileLastAccess = dt;
            }
        }

        public static void CloseLogFile()
        {
            lock (logFileLock)
            {
                if (logFile != null)
                {
                    logFile.Flush();
                    logFile.Close();
                    logFile.Dispose();
                    logFile = null;
                }
            }
        }

        public static void FlushLogFile()
        {
            lock (logFileLock)
            {
                if (logFile != null)
                {
                    logFile.Flush();
                }
            }
        }

        private static readonly object logFileLock = new object();
        private static DateTime logFileLastAccess;

    }
}
