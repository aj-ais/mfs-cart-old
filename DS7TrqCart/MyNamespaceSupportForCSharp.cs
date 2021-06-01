using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;

// This file was created by the VB to C# converter (SharpDevelop 4.4.2.9749).
// It contains classes for supporting the VB "My" namespace in C#.
// If the VB application does not use the "My" namespace, or if you removed the usage
// after the conversion to C#, you can delete this file.

namespace DS7Cart
{
	sealed partial class MyProject
	{
		[ThreadStatic] static MyApplication application;
		
		public static MyApplication Application {
			[DebuggerStepThrough]
			get {
				if (application == null)
					application = new MyApplication();
				return application;
			}
		}
		
		[ThreadStatic] static MyComputer computer;
		
		public static MyComputer Computer {
			[DebuggerStepThrough]
			get {
				if (computer == null)
					computer = new MyComputer();
				return computer;
			}
		}
		
		[ThreadStatic] static User user;
		
		public static User User {
			[DebuggerStepThrough]
			get {
				if (user == null)
					user = new User();
				return user;
			}
		}
		
		[ThreadStatic] static MyForms forms;
		
		public static MyForms Forms {
			[DebuggerStepThrough]
			get {
				if (forms == null)
					forms = new MyForms();
				return forms;
			}
		}
		
		internal sealed class MyForms
		{
			
			global::DS7Cart.dlgRerun dlgRerun_instance;
			bool dlgRerun_isCreating;
			public global::DS7Cart.dlgRerun dlgRerun {
				[DebuggerStepThrough] get { return GetForm(ref dlgRerun_instance, ref dlgRerun_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref dlgRerun_instance, value); }
			}
			
			
			global::DS7Cart.frmBrowseForFolder frmBrowseForFolder_instance;
			bool frmBrowseForFolder_isCreating;
			public global::DS7Cart.frmBrowseForFolder frmBrowseForFolder {
				[DebuggerStepThrough] get { return GetForm(ref frmBrowseForFolder_instance, ref frmBrowseForFolder_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmBrowseForFolder_instance, value); }
			}
			
			global::DS7Cart.frmBrowseWindowContainer frmBrowseWindowContainer_instance;
			bool frmBrowseWindowContainer_isCreating;
			public global::DS7Cart.frmBrowseWindowContainer frmBrowseWindowContainer {
				[DebuggerStepThrough] get { return GetForm(ref frmBrowseWindowContainer_instance, ref frmBrowseWindowContainer_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmBrowseWindowContainer_instance, value); }
			}
			
			global::DS7Cart.dlgSeqOptions dlgSeqOptions_instance;
			bool dlgSeqOptions_isCreating;
			public global::DS7Cart.dlgSeqOptions dlgSeqOptions {
				[DebuggerStepThrough] get { return GetForm(ref dlgSeqOptions_instance, ref dlgSeqOptions_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref dlgSeqOptions_instance, value); }
			}
			
			
			global::DS7Cart.frmShowRundowns frmShowRundowns_instance;
			bool frmShowRundowns_isCreating;
			public global::DS7Cart.frmShowRundowns frmShowRundowns {
				[DebuggerStepThrough] get { return GetForm(ref frmShowRundowns_instance, ref frmShowRundowns_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmShowRundowns_instance, value); }
			}
			
			
			global::DS7Cart.frmSplash frmSplash_instance;
			bool frmSplash_isCreating;
			public global::DS7Cart.frmSplash frmSplash {
				[DebuggerStepThrough] get { return GetForm(ref frmSplash_instance, ref frmSplash_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmSplash_instance, value); }
			}
			
			
			global::DS7Cart.dlgWarning dlgWarning_instance;
			bool dlgWarning_isCreating;
			public global::DS7Cart.dlgWarning DlgWarning {
				[DebuggerStepThrough] get { return GetForm(ref dlgWarning_instance, ref dlgWarning_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref dlgWarning_instance, value); }
			}
			
			global::DS7Cart.fAdo fAdo_instance;
			bool fAdo_isCreating;
			public global::DS7Cart.fAdo fAdo {
				[DebuggerStepThrough] get { return GetForm(ref fAdo_instance, ref fAdo_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref fAdo_instance, value); }
			}


            global::DS7Cart.frmEditSeq frmEditSeq_instance;
            bool frmEditSeq_isCreating;
            public global::DS7Cart.frmEditSeq frmEditSeq
            {
                [DebuggerStepThrough]
                get { return GetForm(ref frmEditSeq_instance, ref frmEditSeq_isCreating); }
                [DebuggerStepThrough]
                set { SetForm(ref frmEditSeq_instance, value); }
            }


            global::DS7Cart.frmAbout frmAbout_instance;
			bool frmAbout_isCreating;
			public global::DS7Cart.frmAbout frmAbout {
				[DebuggerStepThrough] get { return GetForm(ref frmAbout_instance, ref frmAbout_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmAbout_instance, value); }
			}
			
			global::DS7Cart.dlgEnterNewBuildAndSeq dlgEnterNewBuildAndSeq_instance;
			bool dlgEnterNewBuildAndSeq_isCreating;
			public global::DS7Cart.dlgEnterNewBuildAndSeq dlgEnterNewBuildAndSeq {
				[DebuggerStepThrough] get { return GetForm(ref dlgEnterNewBuildAndSeq_instance, ref dlgEnterNewBuildAndSeq_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref dlgEnterNewBuildAndSeq_instance, value); }
			}
			
			
			global::DS7Cart.frmRunSeq frmRunSeq_instance;
			bool frmRunSeq_isCreating;
			public global::DS7Cart.frmRunSeq frmRunSeq {
				[DebuggerStepThrough] get { return GetForm(ref frmRunSeq_instance, ref frmRunSeq_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref frmRunSeq_instance, value); }
			}
			
			
			global::DS7Cart.DlgHaspCheck DlgHaspCheck_instance;
			bool DlgHaspCheck_isCreating;
			public global::DS7Cart.DlgHaspCheck DlgHaspCheck {
				[DebuggerStepThrough] get { return GetForm(ref DlgHaspCheck_instance, ref DlgHaspCheck_isCreating); }
				[DebuggerStepThrough] set { SetForm(ref DlgHaspCheck_instance, value); }
			}
			
			
			[DebuggerStepThrough]
			static T GetForm<T>(ref T instance, ref bool isCreating) where T : Form, new()
			{
				if (instance == null || instance.IsDisposed) {
					if (isCreating) {
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
					}
					isCreating = true;
					try {
						instance = new T();
					} catch (System.Reflection.TargetInvocationException ex) {
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", new string[] { ex.InnerException.Message }), ex.InnerException);
					} finally {
						isCreating = false;
					}
				}
				return instance;
			}
			
			[DebuggerStepThrough]
			static void SetForm<T>(ref T instance, T value) where T : Form
			{
				if (instance != value) {
					if (value == null) {
						instance.Dispose();
						instance = null;
					} else {
						throw new ArgumentException("Property can only be set to null");
					}
				}
			}
		}
	}
	
	partial class MyApplication : WindowsFormsApplicationBase
	{
		[STAThread]
		public static void Main(string[] args)
		{
			Application.SetCompatibleTextRenderingDefault(UseCompatibleTextRendering);
			MyProject.Application.Run(args);
		}
	}
	
	partial class MyComputer : Computer
	{
	}
}
