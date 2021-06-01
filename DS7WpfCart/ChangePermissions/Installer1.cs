using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading.Tasks;
using static System.Environment;

namespace ChangePermissions
{
    [RunInstaller(true)]
    public partial class Installer1 : System.Configuration.Install.Installer
    {
        public Installer1() : base()
        {
            InitializeComponent();

            // Attach the 'Committing' event.
            this.Committing += new InstallEventHandler(MyInstaller_Committing);
        }
        // Event handler for 'Committing' event.
        private void MyInstaller_Committing(object sender, InstallEventArgs e)
        {
            void changeaACL(string aFile)
            {
                try
                {
                    DirectoryInfo dInfo = new DirectoryInfo(aFile);
                    DirectorySecurity dSecurity = dInfo.GetAccessControl();
                    dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.InheritOnly, AccessControlType.Allow));
                    dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.InheritOnly, AccessControlType.Allow));
                    dInfo.SetAccessControl(dSecurity);
                }
                catch (Exception)
                {

                }
            }

            string commonpath = GetFolderPath(SpecialFolder.CommonApplicationData) + @"\DS7Cart\Sequence\";
            string assemblypath = System.IO.Directory.GetParent(this.Context.Parameters["assemblypath"]) + @"\";

            //System.Windows.MessageBox.Show("ProgramData: " + commonpath);
            string[] fileNames = { commonpath + "Default.DS7SeqLib.accdb", commonpath + "PPO.DS7SeqLib.accdb", assemblypath + "DS7BuildData Template.accdb" }; 
            foreach(var aFile in fileNames)
            {
                if (File.Exists(aFile))
                {
                    changeaACL(aFile);
                }
            }
            commonpath = GetFolderPath(SpecialFolder.CommonApplicationData); 
            string[] otherNames = { commonpath, commonpath + @"\MyRundownStorage", commonpath + @"\MyRundownStorage\Config", commonpath + @"\MyRundownStorage\Config\ToolsNet.txt", commonpath + @"\Log", commonpath + @"\History" };
            foreach (var aFileObject in otherNames)
            {
                if (File.Exists(aFileObject))
                {
                    changeaACL(aFileObject);
                }
            }
        }
        // Override the 'Install' method.
        public override void Install(IDictionary savedState)
        {
            base.Install(savedState);
        }
        // Override the 'Commit' method.
        public override void Commit(IDictionary savedState)
        {
            base.Commit(savedState);
        }
        // Override the 'Rollback' method.
        public override void Rollback(IDictionary savedState)
        {
            base.Rollback(savedState);
        }
    }
}
