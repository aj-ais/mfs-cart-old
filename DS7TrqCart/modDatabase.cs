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
		public static bool bUpdatingDatabase;

		public static void SaveMasterDatabase()
		{

			string source = null;
			string dest = null;
			string lockfile = null;

            try
            {
                source = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                // local file
                dest = CartConfig.GenCfg.SerLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                // server file
                lockfile = CartConfig.GenCfg.SerLibPath + "_" + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";

                // be sure local database is available

                if (!string.IsNullOrEmpty(FileSystem.Dir(source)))
                {
                    // be sure someone else is not using it
                    // wait for it to be free

                    while (!string.IsNullOrEmpty(FileSystem.Dir(lockfile)))
                    {
                        System.Windows.Forms.Application.DoEvents();
                    }


                    if (string.IsNullOrEmpty(FileSystem.Dir(lockfile)))
                    {
                        if (!bUpdatingDatabase)
                        {
                            bUpdatingDatabase = true;

                            // lock to indicate we are copying
                            TouchFile(lockfile);
                            // backup current master file
                            FileSystem.Rename(dest, dest + "." + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(DateAndTime.Now, "_yyyy_mm_dd_hh_nn_ss"));

                            // copy local
                            FileSystem.FileCopy(source, dest);
                            // unlock to indicate we are done
                            FileSystem.Kill(lockfile);

                            bUpdatingDatabase = false;

                            // delete old backup files
                            DeleteOldFiles(CartConfig.GenCfg.SerLibPath,
                                CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb._", CartConfig.GenCfg.DaysOfLibBackup);

                        }
                    }
                }

                return;
            }
            catch (Exception)
            {
                bUpdatingDatabase = false;
            }
			
		}

		public static void CheckForDatabaseUpdate()
		{
			// This routine will check for updated central database and copy local

			string source = null;
			string dest = null;
			string lockfile = null;

			// abort if we have an error while trying to update
			 
            try
            {
                source = CartConfig.GenCfg.SerLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                // server file
                dest = CartConfig.GenCfg.SeqLibPath + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                // local file
                lockfile = CartConfig.GenCfg.SerLibPath + "_" + CartConfig.GenCfg.CurrSeqLib + ".DS7SeqLib.accdb";
                // check to see if auto update is enabled
                if (CartConfig.GenCfg.AutoUpdateLib)
                {
                    // be sure master database is available and not in use
                    
                    if (!string.IsNullOrEmpty(FileSystem.Dir(source)))
                    {
                        // be sure someone else is not using it
                        
                        if (string.IsNullOrEmpty(FileSystem.Dir(lockfile)))
                        {
                            if (!bUpdatingDatabase)
                            {
                                bUpdatingDatabase = true;
                                // lock to indicate we are copying
                                TouchFile(lockfile);
                                // copy local
                                FileSystem.FileCopy(source, dest);
                                // unlock to indicate we are done
                                FileSystem.Kill(lockfile);
                                bUpdatingDatabase = false;
                            }
                        }
                    }
                }
                return;
            }
            catch (Exception)
            {
			    bUpdatingDatabase = false;
            }
		}

		public static void DeleteOldFiles(string strPath, string strPrefix, short days)
		{

			Scripting.FileSystemObject m_objFSO = null;
			Scripting.Folder objFolder = null;
			Scripting.File objFile = null;
			System.DateTime dDeleteDate = default(System.DateTime);

			

			dDeleteDate = DateAndTime.DateAdd(Microsoft.VisualBasic.DateInterval.Day, -days, DateAndTime.Now);
			m_objFSO = new Scripting.FileSystemObject();

			objFolder = m_objFSO.GetFolder(strPath);
			foreach (Scripting.File objFile_loopVariable in objFolder.Files) {
				objFile = objFile_loopVariable;
				if (Strings.Left(objFile.Name, Strings.Len(strPrefix)) == strPrefix) {
					if (Convert.ToInt32(Microsoft.VisualBasic.Compatibility.VB6.Support.Format(objFile.DateLastModified, "YYYYMMDD")) <= Convert.ToInt32(Microsoft.VisualBasic.Compatibility.VB6.Support.Format(dDeleteDate, "YYYYMMDD"))) {
						m_objFSO.DeleteFile((strPath + objFile.Name));
					}
				}
			}
			
			m_objFSO = null;
			return;
			
		}

		public static void TouchFile(string FileToCreate)
		{
			 

			short fno = 0;
			fno = Convert.ToInt16(FileSystem.FreeFile());
			FileSystem.FileOpen(fno, FileToCreate, OpenMode.Output);
			FileSystem.PrintLine(fno, "in use");
			FileSystem.FileClose(fno);
			return;
			
		}



        public static System.IO.StreamWriter logFile = null;
        private static readonly object logFileLock = new object();
        private static DateTime logFileLastAccess;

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
            if (CartConfig.CurrCfg.DoLogTraces == false)
            {
                return;
            }

            lock (logFileLock)
            {
                if(logFile == null)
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
    }
}
