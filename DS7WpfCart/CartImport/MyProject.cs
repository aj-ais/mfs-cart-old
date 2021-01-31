using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;

namespace DS7Cart
{
    sealed partial class MyProject
    {
        [ThreadStatic] static MyApplication application;

        public static MyApplication Application
        {
            [DebuggerStepThrough]
            get
            {
                if (application == null)
                    application = new MyApplication();
                return application;
            }
        }

        [ThreadStatic] static MyComputer computer;

        public static MyComputer Computer
        {
            [DebuggerStepThrough]
            get
            {
                if (computer == null)
                    computer = new MyComputer();
                return computer;
            }
        }

        [ThreadStatic] static User user;

        public static User User
        {
            [DebuggerStepThrough]
            get
            {
                if (user == null)
                    user = new User();
                return user;
            }
        }

        public partial class MyApplication : WindowsFormsApplicationBase
        {
            [STAThread]
            public static void Main(string[] args)
            {
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(UseCompatibleTextRendering);
                MyProject.Application.Run(args);
            }
        }

        public partial class MyComputer : Computer
        {
        }
    }
}
