using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
namespace TACart
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	partial class frmConfig
	{
		#region "Windows Form Designer generated code "
		[System.Diagnostics.DebuggerNonUserCode()]
		public frmConfig() : base()
		{
			Load += frmConfig_Load;
			//This call is required by the Windows Form Designer.
			InitializeComponent();
			VB6_AddADODataBinding();
		}
//Form overrides dispose to clean up the component list.
		[System.Diagnostics.DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing) {
				VB6_RemoveADODataBinding();
				if ((components != null)) {
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}
//Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;
		public System.Windows.Forms.ToolTip ToolTip1;
        private Microsoft.VisualBasic.Compatibility.VB6.MBindingCollection ADOBind_5640;
        //public System.Windows.Forms.Button cmdClose {
        //    get { return withEventsField_cmdClose; }
        //    set {
        //        if (withEventsField_cmdClose != null) {
        //            withEventsField_cmdClose.Click -= cmdClose_Click;
        //        }
        //        withEventsField_cmdClose = value;
        //        if (withEventsField_cmdClose != null) {
        //            withEventsField_cmdClose.Click += cmdClose_Click;
        //        }
        //    }
        //}
        //public System.Windows.Forms.Button cmdApply {
        //    get { return withEventsField_cmdApply; }
        //    set {
        //        if (withEventsField_cmdApply != null) {
        //            withEventsField_cmdApply.Click -= cmdApply_Click;
        //        }
        //        withEventsField_cmdApply = value;
        //        if (withEventsField_cmdApply != null) {
        //            withEventsField_cmdApply.Click += cmdApply_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.CheckBox chkScrollWAuxButton;
        //public System.Windows.Forms.CheckBox chkScrollWAuxButton {
        //    get { return withEventsField_chkScrollWAuxButton; }
        //    set {
        //        if (withEventsField_chkScrollWAuxButton != null) {
        //            withEventsField_chkScrollWAuxButton.CheckStateChanged -= chkScrollWAuxButton_CheckStateChanged;
        //        }
        //        withEventsField_chkScrollWAuxButton = value;
        //        if (withEventsField_chkScrollWAuxButton != null) {
        //            withEventsField_chkScrollWAuxButton.CheckStateChanged += chkScrollWAuxButton_CheckStateChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.GroupBox Frame12;
		private System.Windows.Forms.TextBox txtCalWarningLimit;
        //public System.Windows.Forms.TextBox txtCalWarningLimit {
        //    get { return withEventsField_txtCalWarningLimit; }
        //    set {
        //        if (withEventsField_txtCalWarningLimit != null) {
        //            withEventsField_txtCalWarningLimit.TextChanged -= txtCalWarningLimit_TextChanged;
        //        }
        //        withEventsField_txtCalWarningLimit = value;
        //        if (withEventsField_txtCalWarningLimit != null) {
        //            withEventsField_txtCalWarningLimit.TextChanged += txtCalWarningLimit_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.CheckBox chkCalNeededWarningEna;
        //public System.Windows.Forms.CheckBox chkCalNeededWarningEna {
        //    get { return withEventsField_chkCalNeededWarningEna; }
        //    set {
        //        if (withEventsField_chkCalNeededWarningEna != null) {
        //            withEventsField_chkCalNeededWarningEna.CheckStateChanged -= chkCalNeededWarningEna_CheckStateChanged;
        //        }
        //        withEventsField_chkCalNeededWarningEna = value;
        //        if (withEventsField_chkCalNeededWarningEna != null) {
        //            withEventsField_chkCalNeededWarningEna.CheckStateChanged += chkCalNeededWarningEna_CheckStateChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.CheckBox chkCalNeededShutdownEna;
        //public System.Windows.Forms.CheckBox chkCalNeededShutdownEna {
        //    get { return withEventsField_chkCalNeededShutdownEna; }
        //    set {
        //        if (withEventsField_chkCalNeededShutdownEna != null) {
        //            withEventsField_chkCalNeededShutdownEna.CheckStateChanged -= chkCalNeededShutdownEna_CheckStateChanged;
        //        }
        //        withEventsField_chkCalNeededShutdownEna = value;
        //        if (withEventsField_chkCalNeededShutdownEna != null) {
        //            withEventsField_chkCalNeededShutdownEna.CheckStateChanged += chkCalNeededShutdownEna_CheckStateChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label7;
		public System.Windows.Forms.Label Label8;
		public System.Windows.Forms.GroupBox Frame11;
		private System.Windows.Forms.CheckBox chkDisablePushToStart;
        //public System.Windows.Forms.CheckBox chkDisablePushToStart {
        //    get { return withEventsField_chkDisablePushToStart; }
        //    set {
        //        if (withEventsField_chkDisablePushToStart != null) {
        //            withEventsField_chkDisablePushToStart.CheckStateChanged -= chkDisablePushToStart_CheckStateChanged;
        //        }
        //        withEventsField_chkDisablePushToStart = value;
        //        if (withEventsField_chkDisablePushToStart != null) {
        //            withEventsField_chkDisablePushToStart.CheckStateChanged += chkDisablePushToStart_CheckStateChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.GroupBox Frame10;
		public System.Windows.Forms.CheckBox _chkFieldInfo_4;
		public System.Windows.Forms.CheckBox _chkFieldInfo_5;
		public System.Windows.Forms.GroupBox Frame9;
		public System.Windows.Forms.CheckBox _chkCommFuncEna_2;
		public System.Windows.Forms.CheckBox _chkCommFuncEna_1;
		public System.Windows.Forms.CheckBox _chkCommFuncEna_0;
		public System.Windows.Forms.ComboBox _cboComPorts_0;
		public System.Windows.Forms.ComboBox _cboComPorts_1;
		public System.Windows.Forms.ComboBox _cboComPorts_2;
		public System.Windows.Forms.ComboBox _cboBAUDs_0;
		public System.Windows.Forms.ComboBox _cboBAUDs_1;
		public System.Windows.Forms.ComboBox _cboBAUDs_2;
		public System.Windows.Forms.Label Label21;
		public System.Windows.Forms.Label Label5;
		public System.Windows.Forms.GroupBox Frame8;
		private System.Windows.Forms.TextBox txtHighTorqueWarnLimit;
        //public System.Windows.Forms.TextBox txtHighTorqueWarnLimit {
        //    get { return withEventsField_txtHighTorqueWarnLimit; }
        //    set {
        //        if (withEventsField_txtHighTorqueWarnLimit != null) {
        //            withEventsField_txtHighTorqueWarnLimit.TextChanged -= txtHighTorqueWarnLimit_TextChanged;
        //        }
        //        withEventsField_txtHighTorqueWarnLimit = value;
        //        if (withEventsField_txtHighTorqueWarnLimit != null) {
        //            withEventsField_txtHighTorqueWarnLimit.TextChanged += txtHighTorqueWarnLimit_TextChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label3;
		public System.Windows.Forms.Label Label2;
		public System.Windows.Forms.GroupBox Frame5;
		public System.Windows.Forms.RadioButton _Option1_0;
		public System.Windows.Forms.RadioButton _Option1_1;
		public System.Windows.Forms.Label Label1;
		public System.Windows.Forms.GroupBox Frame4;
		private System.Windows.Forms.ComboBox cboAppType;
        //private TextBox txtHighTorqueWarnLimit;
        //public System.Windows.Forms.ComboBox cboAppType {
        //    get { return withEventsField_cboAppType; }
        //    set {
        //        if (withEventsField_cboAppType != null) {
        //            withEventsField_cboAppType.SelectedIndexChanged -= cboAppType_SelectedIndexChanged;
        //        }
        //        withEventsField_cboAppType = value;
        //        if (withEventsField_cboAppType != null) {
        //            withEventsField_cboAppType.SelectedIndexChanged += cboAppType_SelectedIndexChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label lblAppType;
		public System.Windows.Forms.GroupBox frmAppType;
		public System.Windows.Forms.TextBox _txtCategoryName_3;
		public System.Windows.Forms.TextBox _txtCategoryName_2;
		public System.Windows.Forms.TextBox _txtCategoryName_1;
		public System.Windows.Forms.TextBox _txtCategoryName_0;
		public System.Windows.Forms.CheckBox _chkFieldInfo_3;
		public System.Windows.Forms.CheckBox _chkFieldInfo_2;
		public System.Windows.Forms.CheckBox _chkFieldInfo_1;
		public System.Windows.Forms.CheckBox _chkFieldInfo_0;
		public System.Windows.Forms.Label lblEnterCartName;
		public System.Windows.Forms.GroupBox Frame2;
		private System.Windows.Forms.TextBox txtCartName;
        //public System.Windows.Forms.TextBox txtCartName {
        //    get { return withEventsField_txtCartName; }
        //    set {
        //        if (withEventsField_txtCartName != null) {
        //            withEventsField_txtCartName.TextChanged -= txtCartName_TextChanged;
        //        }
        //        withEventsField_txtCartName = value;
        //        if (withEventsField_txtCartName != null) {
        //            withEventsField_txtCartName.TextChanged += txtCartName_TextChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label lblCartName;
		public System.Windows.Forms.GroupBox Frame1;
		private System.Windows.Forms.RadioButton UseTrigForNonFastening;
        //public System.Windows.Forms.RadioButton UseTrigForNonFastening {
        //    get { return withEventsField_UseTrigForNonFastening; }
        //    set {
        //        if (withEventsField_UseTrigForNonFastening != null) {
        //            withEventsField_UseTrigForNonFastening.CheckedChanged -= UseTrigForNonFastening_CheckedChanged;
        //        }
        //        withEventsField_UseTrigForNonFastening = value;
        //        if (withEventsField_UseTrigForNonFastening != null) {
        //            withEventsField_UseTrigForNonFastening.CheckedChanged += UseTrigForNonFastening_CheckedChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.RadioButton UseAuxForNonFastening;
        //public System.Windows.Forms.RadioButton UseAuxForNonFastening {
        //    get { return withEventsField_UseAuxForNonFastening; }
        //    set {
        //        if (withEventsField_UseAuxForNonFastening != null) {
        //            withEventsField_UseAuxForNonFastening.CheckedChanged -= UseAuxForNonFastening_CheckedChanged;
        //        }
        //        withEventsField_UseAuxForNonFastening = value;
        //        if (withEventsField_UseAuxForNonFastening != null) {
        //            withEventsField_UseAuxForNonFastening.CheckedChanged += UseAuxForNonFastening_CheckedChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label22;
		public System.Windows.Forms.GroupBox Frame16;
		private System.Windows.Forms.TextBox txtBackupDays;
        //public System.Windows.Forms.TextBox txtBackupDays {
        //    get { return withEventsField_txtBackupDays; }
        //    set {
        //        if (withEventsField_txtBackupDays != null) {
        //            withEventsField_txtBackupDays.TextChanged -= txtBackupDays_TextChanged;
        //        }
        //        withEventsField_txtBackupDays = value;
        //        if (withEventsField_txtBackupDays != null) {
        //            withEventsField_txtBackupDays.TextChanged += txtBackupDays_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.CheckBox chkAutoUpdate;
        //public System.Windows.Forms.CheckBox chkAutoUpdate {
        //    get { return withEventsField_chkAutoUpdate; }
        //    set {
        //        if (withEventsField_chkAutoUpdate != null) {
        //            withEventsField_chkAutoUpdate.CheckStateChanged -= chkAutoUpdate_CheckStateChanged;
        //        }
        //        withEventsField_chkAutoUpdate = value;
        //        if (withEventsField_chkAutoUpdate != null) {
        //            withEventsField_chkAutoUpdate.CheckStateChanged += chkAutoUpdate_CheckStateChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.TextBox txtSerLibFolder;
        //public System.Windows.Forms.TextBox txtSerLibFolder {
        //    get { return withEventsField_txtSerLibFolder; }
        //    set {
        //        if (withEventsField_txtSerLibFolder != null) {
        //            withEventsField_txtSerLibFolder.TextChanged -= txtSerLibFolder_TextChanged;
        //        }
        //        withEventsField_txtSerLibFolder = value;
        //        if (withEventsField_txtSerLibFolder != null) {
        //            withEventsField_txtSerLibFolder.TextChanged += txtSerLibFolder_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdBrowseSerLibFolder;
        //public System.Windows.Forms.Button cmdBrowseSerLibFolder {
        //    get { return withEventsField_cmdBrowseSerLibFolder; }
        //    set {
        //        if (withEventsField_cmdBrowseSerLibFolder != null) {
        //            withEventsField_cmdBrowseSerLibFolder.Click -= cmdBrowseSerLibFolder_Click;
        //        }
        //        withEventsField_cmdBrowseSerLibFolder = value;
        //        if (withEventsField_cmdBrowseSerLibFolder != null) {
        //            withEventsField_cmdBrowseSerLibFolder.Click += cmdBrowseSerLibFolder_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdBrowseToolLibFolder;
        //public System.Windows.Forms.Button cmdBrowseToolLibFolder {
        //    get { return withEventsField_cmdBrowseToolLibFolder; }
        //    set {
        //        if (withEventsField_cmdBrowseToolLibFolder != null) {
        //            withEventsField_cmdBrowseToolLibFolder.Click -= cmdBrowseToolLibFolder_Click;
        //        }
        //        withEventsField_cmdBrowseToolLibFolder = value;
        //        if (withEventsField_cmdBrowseToolLibFolder != null) {
        //            withEventsField_cmdBrowseToolLibFolder.Click += cmdBrowseToolLibFolder_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.TextBox txtToolLibFolder;
        //public System.Windows.Forms.TextBox txtToolLibFolder {
        //    get { return withEventsField_txtToolLibFolder; }
        //    set {
        //        if (withEventsField_txtToolLibFolder != null) {
        //            withEventsField_txtToolLibFolder.TextChanged -= txtToolLibFolder_TextChanged;
        //        }
        //        withEventsField_txtToolLibFolder = value;
        //        if (withEventsField_txtToolLibFolder != null) {
        //            withEventsField_txtToolLibFolder.TextChanged += txtToolLibFolder_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.TextBox txtBuildDataFolder;
        //public System.Windows.Forms.TextBox txtBuildDataFolder {
        //    get { return withEventsField_txtBuildDataFolder; }
        //    set {
        //        if (withEventsField_txtBuildDataFolder != null) {
        //            withEventsField_txtBuildDataFolder.TextChanged -= txtBuildDataFolder_TextChanged;
        //        }
        //        withEventsField_txtBuildDataFolder = value;
        //        if (withEventsField_txtBuildDataFolder != null) {
        //            withEventsField_txtBuildDataFolder.TextChanged += txtBuildDataFolder_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdBrowseBuildDataFolder;
        //public System.Windows.Forms.Button cmdBrowseBuildDataFolder {
        //    get { return withEventsField_cmdBrowseBuildDataFolder; }
        //    set {
        //        if (withEventsField_cmdBrowseBuildDataFolder != null) {
        //            withEventsField_cmdBrowseBuildDataFolder.Click -= cmdBrowseBuildDataFolder_Click;
        //        }
        //        withEventsField_cmdBrowseBuildDataFolder = value;
        //        if (withEventsField_cmdBrowseBuildDataFolder != null) {
        //            withEventsField_cmdBrowseBuildDataFolder.Click += cmdBrowseBuildDataFolder_Click;
        //        }
        //    }
        //}
		private System.Windows.Forms.TextBox txtSeqLibFolder;
        //public System.Windows.Forms.TextBox txtSeqLibFolder {
        //    get { return withEventsField_txtSeqLibFolder; }
        //    set {
        //        if (withEventsField_txtSeqLibFolder != null) {
        //            withEventsField_txtSeqLibFolder.TextChanged -= txtSeqLibFolder_TextChanged;
        //        }
        //        withEventsField_txtSeqLibFolder = value;
        //        if (withEventsField_txtSeqLibFolder != null) {
        //            withEventsField_txtSeqLibFolder.TextChanged += txtSeqLibFolder_TextChanged;
        //        }
        //    }
        //}
		private System.Windows.Forms.Button cmdBrowseSeqLibFolder;
        //public System.Windows.Forms.Button cmdBrowseSeqLibFolder {
        //    get { return withEventsField_cmdBrowseSeqLibFolder; }
        //    set {
        //        if (withEventsField_cmdBrowseSeqLibFolder != null) {
        //            withEventsField_cmdBrowseSeqLibFolder.Click -= cmdBrowseSeqLibFolder_Click;
        //        }
        //        withEventsField_cmdBrowseSeqLibFolder = value;
        //        if (withEventsField_cmdBrowseSeqLibFolder != null) {
        //            withEventsField_cmdBrowseSeqLibFolder.Click += cmdBrowseSeqLibFolder_Click;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label25;
		public System.Windows.Forms.Label Label24;
		public System.Windows.Forms.Label Label23;
		public System.Windows.Forms.Label Label9;
		public System.Windows.Forms.Label Label4;
		public System.Windows.Forms.Label Label6;
		public System.Windows.Forms.GroupBox Frame17;
		public System.Windows.Forms.TabPage _tabCfg_TabPage0;
		private System.Windows.Forms.CheckBox withEventsField_chkAutoAcceptBarcode;
		public System.Windows.Forms.CheckBox chkAutoAcceptBarcode {
			get { return withEventsField_chkAutoAcceptBarcode; }
			set {
				if (withEventsField_chkAutoAcceptBarcode != null) {
					withEventsField_chkAutoAcceptBarcode.CheckStateChanged -= chkAutoAcceptBarcode_CheckStateChanged;
				}
				withEventsField_chkAutoAcceptBarcode = value;
				if (withEventsField_chkAutoAcceptBarcode != null) {
					withEventsField_chkAutoAcceptBarcode.CheckStateChanged += chkAutoAcceptBarcode_CheckStateChanged;
				}
			}
		}
		public System.Windows.Forms.RadioButton _optValidateOrder_1;
		public System.Windows.Forms.RadioButton _optValidateOrder_0;
		public System.Windows.Forms.Label Label20;
		public System.Windows.Forms.GroupBox Frame15;
		private System.Windows.Forms.CheckBox chkModelEna;
        //public System.Windows.Forms.CheckBox chkModelEna {
        //    get { return withEventsField_chkModelEna; }
        //    set {
        //        if (withEventsField_chkModelEna != null) {
        //            withEventsField_chkModelEna.CheckStateChanged -= chkModelEna_CheckStateChanged;
        //        }
        //        withEventsField_chkModelEna = value;
        //        if (withEventsField_chkModelEna != null) {
        //            withEventsField_chkModelEna.CheckStateChanged += chkModelEna_CheckStateChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.TextBox _txtMinLen_1;
        //private AxTrueOleDBGrid60.AxTDBGrid withEventsField_ModelGrid;
        //public AxTrueOleDBGrid60.AxTDBGrid ModelGrid {
        //    get { return withEventsField_ModelGrid; }
        //    set {
        //        if (withEventsField_ModelGrid != null) {
        //            withEventsField_ModelGrid.Change -= ModelGrid_Change;
        //            withEventsField_ModelGrid.AfterColEdit -= ModelGrid_AfterColEdit;
        //            withEventsField_ModelGrid.KeyPressEvent -= ModelGrid_KeyPressEvent;
        //        }
        //        withEventsField_ModelGrid = value;
        //        if (withEventsField_ModelGrid != null) {
        //            withEventsField_ModelGrid.Change += ModelGrid_Change;
        //            withEventsField_ModelGrid.AfterColEdit += ModelGrid_AfterColEdit;
        //            withEventsField_ModelGrid.KeyPressEvent += ModelGrid_KeyPressEvent;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label19;
		public System.Windows.Forms.Label Label18;
		public System.Windows.Forms.Label Label17;
		public System.Windows.Forms.Label Label11;
		public System.Windows.Forms.Label Label10;
		public System.Windows.Forms.GroupBox Frame14;
		public System.Windows.Forms.TextBox _txtMinLen_0;
		//private AxTrueOleDBGrid60.AxTDBGrid PartIdGrid;
        //public AxTrueOleDBGrid60.AxTDBGrid PartIdGrid {
        //    get { return withEventsField_PartIdGrid; }
        //    set {
        //        if (withEventsField_PartIdGrid != null) {
        //            withEventsField_PartIdGrid.Change -= PartIdGrid_Change;
        //            withEventsField_PartIdGrid.AfterColEdit -= PartIdGrid_AfterColEdit;
        //            withEventsField_PartIdGrid.KeyPressEvent -= PartIdGrid_KeyPressEvent;
        //        }
        //        withEventsField_PartIdGrid = value;
        //        if (withEventsField_PartIdGrid != null) {
        //            withEventsField_PartIdGrid.Change += PartIdGrid_Change;
        //            withEventsField_PartIdGrid.AfterColEdit += PartIdGrid_AfterColEdit;
        //            withEventsField_PartIdGrid.KeyPressEvent += PartIdGrid_KeyPressEvent;
        //        }
        //    }
        //}
		private System.Windows.Forms.CheckBox chkPartIdEna;
        //public System.Windows.Forms.CheckBox chkPartIdEna {
        //    get { return withEventsField_chkPartIdEna; }
        //    set {
        //        if (withEventsField_chkPartIdEna != null) {
        //            withEventsField_chkPartIdEna.CheckStateChanged -= chkPartIdEna_CheckStateChanged;
        //        }
        //        withEventsField_chkPartIdEna = value;
        //        if (withEventsField_chkPartIdEna != null) {
        //            withEventsField_chkPartIdEna.CheckStateChanged += chkPartIdEna_CheckStateChanged;
        //        }
        //    }
        //}
		public System.Windows.Forms.Label Label16;
		public System.Windows.Forms.Label Label15;
		public System.Windows.Forms.Label Label14;
		public System.Windows.Forms.Label Label13;
		public System.Windows.Forms.Label Label12;
		public System.Windows.Forms.GroupBox Frame13;
		public System.Windows.Forms.TabPage _tabCfg_TabPage1;
		public System.Windows.Forms.TabControl tabCfg;
		private Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray withEventsField_Option1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray Option1 {
			get { return withEventsField_Option1; }
			set {
				if (withEventsField_Option1 != null) {
					withEventsField_Option1.CheckedChanged -= Option1_CheckedChanged;
				}
				withEventsField_Option1 = value;
				if (withEventsField_Option1 != null) {
					withEventsField_Option1.CheckedChanged += Option1_CheckedChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray withEventsField_cboBAUDs;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cboBAUDs {
			get { return withEventsField_cboBAUDs; }
			set {
				if (withEventsField_cboBAUDs != null) {
					withEventsField_cboBAUDs.SelectedIndexChanged -= cboBAUDs_SelectedIndexChanged;
				}
				withEventsField_cboBAUDs = value;
				if (withEventsField_cboBAUDs != null) {
					withEventsField_cboBAUDs.SelectedIndexChanged += cboBAUDs_SelectedIndexChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cboComPorts;
        //public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cboComPorts {
        //    get { return withEventsField_cboComPorts; }
        //    set {
        //        if (withEventsField_cboComPorts != null) {
        //            withEventsField_cboComPorts.SelectedIndexChanged -= cboComPorts_SelectedIndexChanged;
        //        }
        //        withEventsField_cboComPorts = value;
        //        if (withEventsField_cboComPorts != null) {
        //            withEventsField_cboComPorts.SelectedIndexChanged += cboComPorts_SelectedIndexChanged;
        //        }
        //    }
        //}
		private Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray withEventsField_chkCommFuncEna;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkCommFuncEna {
			get { return withEventsField_chkCommFuncEna; }
			set {
				if (withEventsField_chkCommFuncEna != null) {
					withEventsField_chkCommFuncEna.CheckStateChanged -= chkCommFuncEna_CheckStateChanged;
				}
				withEventsField_chkCommFuncEna = value;
				if (withEventsField_chkCommFuncEna != null) {
					withEventsField_chkCommFuncEna.CheckStateChanged += chkCommFuncEna_CheckStateChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkFieldInfo;
        //public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkFieldInfo {
        //    get { return withEventsField_chkFieldInfo; }
        //    set {
        //        if (withEventsField_chkFieldInfo != null) {
        //            withEventsField_chkFieldInfo.CheckStateChanged -= chkFieldInfo_CheckStateChanged;
        //        }
        //        withEventsField_chkFieldInfo = value;
        //        if (withEventsField_chkFieldInfo != null) {
        //            withEventsField_chkFieldInfo.CheckStateChanged += chkFieldInfo_CheckStateChanged;
        //        }
        //    }
        //}
		private Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray withEventsField_optValidateOrder;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optValidateOrder {
			get { return withEventsField_optValidateOrder; }
			set {
				if (withEventsField_optValidateOrder != null) {
					withEventsField_optValidateOrder.CheckedChanged -= optValidateOrder_CheckedChanged;
				}
				withEventsField_optValidateOrder = value;
				if (withEventsField_optValidateOrder != null) {
					withEventsField_optValidateOrder.CheckedChanged += optValidateOrder_CheckedChanged;
				}
			}
		}
		private Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtCategoryName;
        //public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtCategoryName {
        //    get { return withEventsField_txtCategoryName; }
        //    set {
        //        if (withEventsField_txtCategoryName != null) {
        //            withEventsField_txtCategoryName.TextChanged -= txtCategoryName_TextChanged;
        //        }
        //        withEventsField_txtCategoryName = value;
        //        if (withEventsField_txtCategoryName != null) {
        //            withEventsField_txtCategoryName.TextChanged += txtCategoryName_TextChanged;
        //        }
        //    }
        //}
		private Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray withEventsField_txtMinLen;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtMinLen {
			get { return withEventsField_txtMinLen; }
			set {
				if (withEventsField_txtMinLen != null) {
					withEventsField_txtMinLen.Validating -= txtMinLen_Validating;
					withEventsField_txtMinLen.TextChanged -= txtMinLen_TextChanged;
				}
				withEventsField_txtMinLen = value;
				if (withEventsField_txtMinLen != null) {
					withEventsField_txtMinLen.Validating += txtMinLen_Validating;
					withEventsField_txtMinLen.TextChanged += txtMinLen_TextChanged;
				}
			}
		}
//NOTE: The following procedure is required by the Windows Form Designer
//It can be modified using the Windows Form Designer.
//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
		private void InitializeComponent()
		{          
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfig));
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.tabCfg = new System.Windows.Forms.TabControl();
            this._tabCfg_TabPage0 = new System.Windows.Forms.TabPage();
            this.Frame12 = new System.Windows.Forms.GroupBox();
            this.chkScrollWAuxButton = new System.Windows.Forms.CheckBox();
            this.Frame11 = new System.Windows.Forms.GroupBox();
            this.chkCalNeededShutdownEna = new System.Windows.Forms.CheckBox();
            this.txtCalWarningLimit = new System.Windows.Forms.TextBox();
            this.chkCalNeededWarningEna = new System.Windows.Forms.CheckBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.Frame10 = new System.Windows.Forms.GroupBox();
            this.chkDisablePushToStart = new System.Windows.Forms.CheckBox();
            this.Frame9 = new System.Windows.Forms.GroupBox();
            this._chkFieldInfo_4 = new System.Windows.Forms.CheckBox();
            this._chkFieldInfo_5 = new System.Windows.Forms.CheckBox();
            this.Frame8 = new System.Windows.Forms.GroupBox();
            this._chkCommFuncEna_2 = new System.Windows.Forms.CheckBox();
            this._chkCommFuncEna_1 = new System.Windows.Forms.CheckBox();
            this._chkCommFuncEna_0 = new System.Windows.Forms.CheckBox();
            this._cboComPorts_0 = new System.Windows.Forms.ComboBox();
            this._cboComPorts_1 = new System.Windows.Forms.ComboBox();
            this._cboComPorts_2 = new System.Windows.Forms.ComboBox();
            this._cboBAUDs_0 = new System.Windows.Forms.ComboBox();
            this._cboBAUDs_1 = new System.Windows.Forms.ComboBox();
            this._cboBAUDs_2 = new System.Windows.Forms.ComboBox();
            this.Label21 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Frame5 = new System.Windows.Forms.GroupBox();
            this.txtHighTorqueWarnLimit = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Frame4 = new System.Windows.Forms.GroupBox();
            this._Option1_0 = new System.Windows.Forms.RadioButton();
            this._Option1_1 = new System.Windows.Forms.RadioButton();
            this.Label1 = new System.Windows.Forms.Label();
            this.frmAppType = new System.Windows.Forms.GroupBox();
            this.cboAppType = new System.Windows.Forms.ComboBox();
            this.lblAppType = new System.Windows.Forms.Label();
            this.Frame2 = new System.Windows.Forms.GroupBox();
            this._txtCategoryName_3 = new System.Windows.Forms.TextBox();
            this._txtCategoryName_2 = new System.Windows.Forms.TextBox();
            this._txtCategoryName_1 = new System.Windows.Forms.TextBox();
            this._txtCategoryName_0 = new System.Windows.Forms.TextBox();
            this._chkFieldInfo_3 = new System.Windows.Forms.CheckBox();
            this._chkFieldInfo_2 = new System.Windows.Forms.CheckBox();
            this._chkFieldInfo_1 = new System.Windows.Forms.CheckBox();
            this._chkFieldInfo_0 = new System.Windows.Forms.CheckBox();
            this.lblEnterCartName = new System.Windows.Forms.Label();
            this.Frame1 = new System.Windows.Forms.GroupBox();
            this.txtCartName = new System.Windows.Forms.TextBox();
            this.lblCartName = new System.Windows.Forms.Label();
            this.Frame16 = new System.Windows.Forms.GroupBox();
            this.UseTrigForNonFastening = new System.Windows.Forms.RadioButton();
            this.UseAuxForNonFastening = new System.Windows.Forms.RadioButton();
            this.Label22 = new System.Windows.Forms.Label();
            this.Frame17 = new System.Windows.Forms.GroupBox();
            this.txtBackupDays = new System.Windows.Forms.TextBox();
            this.cmdBrowseToolLibFolder = new System.Windows.Forms.Button();
            this.cmdBrowseBuildDataFolder = new System.Windows.Forms.Button();
            this.txtToolLibFolder = new System.Windows.Forms.TextBox();
            this.txtBuildDataFolder = new System.Windows.Forms.TextBox();
            this.chkAutoUpdate = new System.Windows.Forms.CheckBox();
            this.cmdBrowseSerLibFolder = new System.Windows.Forms.Button();
            this.cmdBrowseSeqLibFolder = new System.Windows.Forms.Button();
            this.txtSerLibFolder = new System.Windows.Forms.TextBox();
            this.txtSeqLibFolder = new System.Windows.Forms.TextBox();
            this.Label25 = new System.Windows.Forms.Label();
            this.Label24 = new System.Windows.Forms.Label();
            this.Label23 = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this._tabCfg_TabPage1 = new System.Windows.Forms.TabPage();
            this.Frame15 = new System.Windows.Forms.GroupBox();
            this._optValidateOrder_1 = new System.Windows.Forms.RadioButton();
            this._optValidateOrder_0 = new System.Windows.Forms.RadioButton();
            this.Label20 = new System.Windows.Forms.Label();
            this.Frame14 = new System.Windows.Forms.GroupBox();
            this.chkModelEna = new System.Windows.Forms.CheckBox();
            this._txtMinLen_1 = new System.Windows.Forms.TextBox();
            this.Label19 = new System.Windows.Forms.Label();
            this.Label18 = new System.Windows.Forms.Label();
            this.Label17 = new System.Windows.Forms.Label();
            this.Label11 = new System.Windows.Forms.Label();
            this.Label10 = new System.Windows.Forms.Label();
            this.Frame13 = new System.Windows.Forms.GroupBox();
            this.chkPartIdEna = new System.Windows.Forms.CheckBox();
            this._txtMinLen_0 = new System.Windows.Forms.TextBox();
            this.Label16 = new System.Windows.Forms.Label();
            this.Label15 = new System.Windows.Forms.Label();
            this.Label14 = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label12 = new System.Windows.Forms.Label();
            this.cboComPorts = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(this.components);
            this.cmdApply = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();           
            this.tabCfg.SuspendLayout();
            this._tabCfg_TabPage0.SuspendLayout();
            this.Frame12.SuspendLayout();
            this.Frame11.SuspendLayout();
            this.Frame10.SuspendLayout();
            this.Frame9.SuspendLayout();
            this.Frame8.SuspendLayout();
            this.Frame5.SuspendLayout();
            this.Frame4.SuspendLayout();
            this.frmAppType.SuspendLayout();
            this.Frame2.SuspendLayout();
            this.Frame1.SuspendLayout();
            this.Frame16.SuspendLayout();
            this.Frame17.SuspendLayout();
            this._tabCfg_TabPage1.SuspendLayout();
            this.Frame15.SuspendLayout();
            this.Frame14.SuspendLayout();
            this.Frame13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboComPorts)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCfg
            // 
            this.tabCfg.Controls.Add(this._tabCfg_TabPage0);
            this.tabCfg.Controls.Add(this._tabCfg_TabPage1);
            this.tabCfg.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabCfg.ItemSize = new System.Drawing.Size(42, 18);
            this.tabCfg.Location = new System.Drawing.Point(8, 8);
            this.tabCfg.Name = "tabCfg";
            this.tabCfg.SelectedIndex = 0;
            this.tabCfg.Size = new System.Drawing.Size(939, 585);
            this.tabCfg.TabIndex = 4;
            // 
            // _tabCfg_TabPage0
            // 
            this._tabCfg_TabPage0.Controls.Add(this.Frame12);
            this._tabCfg_TabPage0.Controls.Add(this.Frame11);
            this._tabCfg_TabPage0.Controls.Add(this.Frame10);
            this._tabCfg_TabPage0.Controls.Add(this.Frame9);
            this._tabCfg_TabPage0.Controls.Add(this.Frame8);
            this._tabCfg_TabPage0.Controls.Add(this.Frame5);
            this._tabCfg_TabPage0.Controls.Add(this.Frame4);
            this._tabCfg_TabPage0.Controls.Add(this.frmAppType);
            this._tabCfg_TabPage0.Controls.Add(this.Frame2);
            this._tabCfg_TabPage0.Controls.Add(this.Frame1);
            this._tabCfg_TabPage0.Controls.Add(this.Frame16);
            this._tabCfg_TabPage0.Controls.Add(this.Frame17);
            this._tabCfg_TabPage0.Location = new System.Drawing.Point(4, 22);
            this._tabCfg_TabPage0.Name = "_tabCfg_TabPage0";
            this._tabCfg_TabPage0.Size = new System.Drawing.Size(931, 559);
            this._tabCfg_TabPage0.TabIndex = 0;
            this._tabCfg_TabPage0.Text = "&General";
            // 
            // Frame12
            // 
            this.Frame12.BackColor = System.Drawing.SystemColors.Control;
            this.Frame12.Controls.Add(this.chkScrollWAuxButton);
            this.Frame12.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame12.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame12.Location = new System.Drawing.Point(16, 465);
            this.Frame12.Name = "Frame12";
            this.Frame12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame12.Size = new System.Drawing.Size(222, 65);
            this.Frame12.TabIndex = 0;
            this.Frame12.TabStop = false;
            // 
            // chkScrollWAuxButton
            // 
            this.chkScrollWAuxButton.BackColor = System.Drawing.SystemColors.Control;
            this.chkScrollWAuxButton.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkScrollWAuxButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkScrollWAuxButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkScrollWAuxButton.Location = new System.Drawing.Point(8, 14);
            this.chkScrollWAuxButton.Name = "chkScrollWAuxButton";
            this.chkScrollWAuxButton.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkScrollWAuxButton.Size = new System.Drawing.Size(201, 45);
            this.chkScrollWAuxButton.TabIndex = 47;
            this.chkScrollWAuxButton.Tag = "1707";
            this.chkScrollWAuxButton.Text = "Use tool aux button to scroll thru steps";
            this.chkScrollWAuxButton.UseVisualStyleBackColor = false;
            // 
            // Frame11
            // 
            this.Frame11.BackColor = System.Drawing.SystemColors.Control;
            this.Frame11.Controls.Add(this.chkCalNeededShutdownEna);
            this.Frame11.Controls.Add(this.txtCalWarningLimit);
            this.Frame11.Controls.Add(this.chkCalNeededWarningEna);
            this.Frame11.Controls.Add(this.Label7);
            this.Frame11.Controls.Add(this.Label8);
            this.Frame11.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame11.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame11.Location = new System.Drawing.Point(476, 431);
            this.Frame11.Name = "Frame11";
            this.Frame11.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame11.Size = new System.Drawing.Size(446, 97);
            this.Frame11.TabIndex = 1;
            this.Frame11.TabStop = false;
            // 
            // chkCalNeededShutdownEna
            // 
            this.chkCalNeededShutdownEna.BackColor = System.Drawing.SystemColors.Control;
            this.chkCalNeededShutdownEna.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkCalNeededShutdownEna.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCalNeededShutdownEna.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkCalNeededShutdownEna.Location = new System.Drawing.Point(16, 65);
            this.chkCalNeededShutdownEna.Name = "chkCalNeededShutdownEna";
            this.chkCalNeededShutdownEna.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkCalNeededShutdownEna.Size = new System.Drawing.Size(381, 32);
            this.chkCalNeededShutdownEna.TabIndex = 104;
            this.chkCalNeededShutdownEna.Tag = "1707";
            this.chkCalNeededShutdownEna.Text = "Enable \"Calibration required\"  shutdown";
            this.chkCalNeededShutdownEna.UseVisualStyleBackColor = false;
            // 
            // txtCalWarningLimit
            // 
            this.txtCalWarningLimit.Location = new System.Drawing.Point(142, 45);
            this.txtCalWarningLimit.Name = "txtCalWarningLimit";
            this.txtCalWarningLimit.Size = new System.Drawing.Size(53, 23);
            this.txtCalWarningLimit.TabIndex = 103;
            // 
            // chkCalNeededWarningEna
            // 
            this.chkCalNeededWarningEna.BackColor = System.Drawing.SystemColors.Control;
            this.chkCalNeededWarningEna.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkCalNeededWarningEna.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCalNeededWarningEna.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkCalNeededWarningEna.Location = new System.Drawing.Point(16, 9);
            this.chkCalNeededWarningEna.Name = "chkCalNeededWarningEna";
            this.chkCalNeededWarningEna.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkCalNeededWarningEna.Size = new System.Drawing.Size(381, 32);
            this.chkCalNeededWarningEna.TabIndex = 47;
            this.chkCalNeededWarningEna.Tag = "1707";
            this.chkCalNeededWarningEna.Text = "Enable \"Calibration required soon\" warning";
            this.chkCalNeededWarningEna.UseVisualStyleBackColor = false;
            // 
            // Label7
            // 
            this.Label7.BackColor = System.Drawing.SystemColors.Control;
            this.Label7.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label7.Location = new System.Drawing.Point(40, 44);
            this.Label7.Name = "Label7";
            this.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label7.Size = new System.Drawing.Size(96, 21);
            this.Label7.TabIndex = 30;
            this.Label7.Text = "Warn when";
            // 
            // Label8
            // 
            this.Label8.BackColor = System.Drawing.SystemColors.Control;
            this.Label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label8.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label8.Location = new System.Drawing.Point(208, 44);
            this.Label8.Name = "Label8";
            this.Label8.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label8.Size = new System.Drawing.Size(232, 21);
            this.Label8.TabIndex = 28;
            this.Label8.Text = "cycles left until Cal req\'d";
            // 
            // Frame10
            // 
            this.Frame10.BackColor = System.Drawing.SystemColors.Control;
            this.Frame10.Controls.Add(this.chkDisablePushToStart);
            this.Frame10.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame10.Location = new System.Drawing.Point(16, 402);
            this.Frame10.Name = "Frame10";
            this.Frame10.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame10.Size = new System.Drawing.Size(222, 65);
            this.Frame10.TabIndex = 32;
            this.Frame10.TabStop = false;
            // 
            // chkDisablePushToStart
            // 
            this.chkDisablePushToStart.BackColor = System.Drawing.SystemColors.Control;
            this.chkDisablePushToStart.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkDisablePushToStart.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDisablePushToStart.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkDisablePushToStart.Location = new System.Drawing.Point(8, 20);
            this.chkDisablePushToStart.Name = "chkDisablePushToStart";
            this.chkDisablePushToStart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkDisablePushToStart.Size = new System.Drawing.Size(201, 45);
            this.chkDisablePushToStart.TabIndex = 46;
            this.chkDisablePushToStart.Tag = "1707";
            this.chkDisablePushToStart.Text = "Disable push-to-start  (Screwdriver only)";
            this.chkDisablePushToStart.UseVisualStyleBackColor = false;
            // 
            // Frame9
            // 
            this.Frame9.BackColor = System.Drawing.SystemColors.Control;
            this.Frame9.Controls.Add(this._chkFieldInfo_4);
            this.Frame9.Controls.Add(this._chkFieldInfo_5);
            this.Frame9.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame9.Location = new System.Drawing.Point(245, 323);
            this.Frame9.Name = "Frame9";
            this.Frame9.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame9.Size = new System.Drawing.Size(222, 81);
            this.Frame9.TabIndex = 34;
            this.Frame9.TabStop = false;
            // 
            // _chkFieldInfo_4
            // 
            this._chkFieldInfo_4.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_4.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_4.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_4.Location = new System.Drawing.Point(9, 9);
            this._chkFieldInfo_4.Name = "_chkFieldInfo_4";
            this._chkFieldInfo_4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_4.Size = new System.Drawing.Size(144, 20);
            this._chkFieldInfo_4.TabIndex = 18;
            this._chkFieldInfo_4.Text = "Beep on reject";
            this._chkFieldInfo_4.UseVisualStyleBackColor = false;
            // 
            // _chkFieldInfo_5
            // 
            this._chkFieldInfo_5.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_5.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_5.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_5.Location = new System.Drawing.Point(8, 24);
            this._chkFieldInfo_5.Name = "_chkFieldInfo_5";
            this._chkFieldInfo_5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_5.Size = new System.Drawing.Size(199, 51);
            this._chkFieldInfo_5.TabIndex = 19;
            this._chkFieldInfo_5.Text = "Display only good rundowns in Reports";
            this._chkFieldInfo_5.UseVisualStyleBackColor = false;
            // 
            // Frame8
            // 
            this.Frame8.BackColor = System.Drawing.SystemColors.Control;
            this.Frame8.Controls.Add(this._chkCommFuncEna_2);
            this.Frame8.Controls.Add(this._chkCommFuncEna_1);
            this.Frame8.Controls.Add(this._chkCommFuncEna_0);
            this.Frame8.Controls.Add(this._cboComPorts_0);
            this.Frame8.Controls.Add(this._cboComPorts_1);
            this.Frame8.Controls.Add(this._cboComPorts_2);
            this.Frame8.Controls.Add(this._cboBAUDs_0);
            this.Frame8.Controls.Add(this._cboBAUDs_1);
            this.Frame8.Controls.Add(this._cboBAUDs_2);
            this.Frame8.Controls.Add(this.Label21);
            this.Frame8.Controls.Add(this.Label5);
            this.Frame8.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame8.Location = new System.Drawing.Point(476, 1);
            this.Frame8.Name = "Frame8";
            this.Frame8.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame8.Size = new System.Drawing.Size(446, 153);
            this.Frame8.TabIndex = 35;
            this.Frame8.TabStop = false;
            // 
            // _chkCommFuncEna_2
            // 
            this._chkCommFuncEna_2.BackColor = System.Drawing.SystemColors.Control;
            this._chkCommFuncEna_2.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkCommFuncEna_2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkCommFuncEna_2.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkCommFuncEna_2.Location = new System.Drawing.Point(8, 116);
            this._chkCommFuncEna_2.Name = "_chkCommFuncEna_2";
            this._chkCommFuncEna_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkCommFuncEna_2.Size = new System.Drawing.Size(145, 20);
            this._chkCommFuncEna_2.TabIndex = 74;
            this._chkCommFuncEna_2.Text = "Barcode Reader";
            this._chkCommFuncEna_2.UseVisualStyleBackColor = false;
            // 
            // _chkCommFuncEna_1
            // 
            this._chkCommFuncEna_1.BackColor = System.Drawing.SystemColors.Control;
            this._chkCommFuncEna_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkCommFuncEna_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkCommFuncEna_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkCommFuncEna_1.Location = new System.Drawing.Point(8, 76);
            this._chkCommFuncEna_1.Name = "_chkCommFuncEna_1";
            this._chkCommFuncEna_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkCommFuncEna_1.Size = new System.Drawing.Size(145, 20);
            this._chkCommFuncEna_1.TabIndex = 73;
            this._chkCommFuncEna_1.Text = "Data Collection";
            this._chkCommFuncEna_1.UseVisualStyleBackColor = false;
            // 
            // _chkCommFuncEna_0
            // 
            this._chkCommFuncEna_0.BackColor = System.Drawing.SystemColors.Control;
            this._chkCommFuncEna_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkCommFuncEna_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkCommFuncEna_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkCommFuncEna_0.Location = new System.Drawing.Point(8, 36);
            this._chkCommFuncEna_0.Name = "_chkCommFuncEna_0";
            this._chkCommFuncEna_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkCommFuncEna_0.Size = new System.Drawing.Size(145, 20);
            this._chkCommFuncEna_0.TabIndex = 72;
            this._chkCommFuncEna_0.Text = "Audit Device";
            this._chkCommFuncEna_0.UseVisualStyleBackColor = false;
            // 
            // _cboComPorts_0
            // 
            this._cboComPorts_0.BackColor = System.Drawing.SystemColors.Window;
            this._cboComPorts_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboComPorts_0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboComPorts_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboComPorts_0.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboComPorts_0.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4"});
            this._cboComPorts_0.Location = new System.Drawing.Point(160, 36);
            this._cboComPorts_0.Name = "_cboComPorts_0";
            this._cboComPorts_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboComPorts_0.Size = new System.Drawing.Size(136, 31);
            this._cboComPorts_0.TabIndex = 22;
            // 
            // _cboComPorts_1
            // 
            this._cboComPorts_1.BackColor = System.Drawing.SystemColors.Window;
            this._cboComPorts_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboComPorts_1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboComPorts_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboComPorts_1.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboComPorts_1.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4"});
            this._cboComPorts_1.Location = new System.Drawing.Point(160, 76);
            this._cboComPorts_1.Name = "_cboComPorts_1";
            this._cboComPorts_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboComPorts_1.Size = new System.Drawing.Size(136, 31);
            this._cboComPorts_1.TabIndex = 24;
            // 
            // _cboComPorts_2
            // 
            this._cboComPorts_2.BackColor = System.Drawing.SystemColors.Window;
            this._cboComPorts_2.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboComPorts_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboComPorts_2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboComPorts_2.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboComPorts_2.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4"});
            this._cboComPorts_2.Location = new System.Drawing.Point(160, 116);
            this._cboComPorts_2.Name = "_cboComPorts_2";
            this._cboComPorts_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboComPorts_2.Size = new System.Drawing.Size(136, 31);
            this._cboComPorts_2.TabIndex = 26;
            // 
            // _cboBAUDs_0
            // 
            this._cboBAUDs_0.BackColor = System.Drawing.SystemColors.Window;
            this._cboBAUDs_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboBAUDs_0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboBAUDs_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboBAUDs_0.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboBAUDs_0.Items.AddRange(new object[] {
            "110",
            "300",
            "1200",
            "2400",
            "4800",
            "9600",
            "14400",
            "19200",
            "28800",
            "38400",
            "57600",
            "115200"});
            this._cboBAUDs_0.Location = new System.Drawing.Point(304, 36);
            this._cboBAUDs_0.Name = "_cboBAUDs_0";
            this._cboBAUDs_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboBAUDs_0.Size = new System.Drawing.Size(136, 31);
            this._cboBAUDs_0.TabIndex = 23;
            // 
            // _cboBAUDs_1
            // 
            this._cboBAUDs_1.BackColor = System.Drawing.SystemColors.Window;
            this._cboBAUDs_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboBAUDs_1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboBAUDs_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboBAUDs_1.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboBAUDs_1.Items.AddRange(new object[] {
            "110",
            "300",
            "1200",
            "2400",
            "4800",
            "9600",
            "14400",
            "19200",
            "28800",
            "38400",
            "57600",
            "115200"});
            this._cboBAUDs_1.Location = new System.Drawing.Point(304, 76);
            this._cboBAUDs_1.Name = "_cboBAUDs_1";
            this._cboBAUDs_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboBAUDs_1.Size = new System.Drawing.Size(136, 31);
            this._cboBAUDs_1.TabIndex = 25;
            // 
            // _cboBAUDs_2
            // 
            this._cboBAUDs_2.BackColor = System.Drawing.SystemColors.Window;
            this._cboBAUDs_2.Cursor = System.Windows.Forms.Cursors.Default;
            this._cboBAUDs_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboBAUDs_2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cboBAUDs_2.ForeColor = System.Drawing.SystemColors.WindowText;
            this._cboBAUDs_2.Items.AddRange(new object[] {
            "110",
            "300",
            "1200",
            "2400",
            "4800",
            "9600",
            "14400",
            "19200",
            "28800",
            "38400",
            "57600",
            "115200"});
            this._cboBAUDs_2.Location = new System.Drawing.Point(304, 116);
            this._cboBAUDs_2.Name = "_cboBAUDs_2";
            this._cboBAUDs_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._cboBAUDs_2.Size = new System.Drawing.Size(136, 31);
            this._cboBAUDs_2.TabIndex = 27;
            // 
            // Label21
            // 
            this.Label21.BackColor = System.Drawing.SystemColors.Control;
            this.Label21.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label21.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label21.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label21.Location = new System.Drawing.Point(40, 56);
            this.Label21.Name = "Label21";
            this.Label21.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label21.Size = new System.Drawing.Size(121, 17);
            this.Label21.TabIndex = 71;
            this.Label21.Text = "M290/Sigma/Delta";
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.SystemColors.Control;
            this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label5.Location = new System.Drawing.Point(8, 16);
            this.Label5.Name = "Label5";
            this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label5.Size = new System.Drawing.Size(176, 21);
            this.Label5.TabIndex = 36;
            this.Label5.Text = "Comm Port Functions";
            // 
            // Frame5
            // 
            this.Frame5.BackColor = System.Drawing.SystemColors.Control;
            this.Frame5.Controls.Add(this.txtHighTorqueWarnLimit);
            this.Frame5.Controls.Add(this.Label3);
            this.Frame5.Controls.Add(this.Label2);
            this.Frame5.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame5.Location = new System.Drawing.Point(16, 105);
            this.Frame5.Name = "Frame5";
            this.Frame5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame5.Size = new System.Drawing.Size(451, 49);
            this.Frame5.TabIndex = 37;
            this.Frame5.TabStop = false;
            // 
            // txtHighTorqueWarnLimit
            // 
            this.txtHighTorqueWarnLimit.Location = new System.Drawing.Point(326, 19);
            this.txtHighTorqueWarnLimit.Name = "txtHighTorqueWarnLimit";
            this.txtHighTorqueWarnLimit.Size = new System.Drawing.Size(65, 23);
            this.txtHighTorqueWarnLimit.TabIndex = 49;
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.SystemColors.Control;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label3.Location = new System.Drawing.Point(400, 20);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(45, 21);
            this.Label3.TabIndex = 39;
            this.Label3.Text = "Nm";
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label2.Location = new System.Drawing.Point(8, 20);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(312, 21);
            this.Label2.TabIndex = 38;
            this.Label2.Text = "High torque warning limit (0 to disable)";
            // 
            // Frame4
            // 
            this.Frame4.BackColor = System.Drawing.SystemColors.Control;
            this.Frame4.Controls.Add(this._Option1_0);
            this.Frame4.Controls.Add(this._Option1_1);
            this.Frame4.Controls.Add(this.Label1);
            this.Frame4.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame4.Location = new System.Drawing.Point(16, 324);
            this.Frame4.Name = "Frame4";
            this.Frame4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame4.Size = new System.Drawing.Size(222, 81);
            this.Frame4.TabIndex = 40;
            this.Frame4.TabStop = false;
            // 
            // _Option1_0
            // 
            this._Option1_0.BackColor = System.Drawing.SystemColors.Control;
            this._Option1_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._Option1_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._Option1_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._Option1_0.Location = new System.Drawing.Point(24, 32);
            this._Option1_0.Name = "_Option1_0";
            this._Option1_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._Option1_0.Size = new System.Drawing.Size(121, 23);
            this._Option1_0.TabIndex = 16;
            this._Option1_0.TabStop = true;
            this._Option1_0.Text = "Trigger";
            this._Option1_0.UseVisualStyleBackColor = false;
            // 
            // _Option1_1
            // 
            this._Option1_1.BackColor = System.Drawing.SystemColors.Control;
            this._Option1_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._Option1_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._Option1_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this._Option1_1.Location = new System.Drawing.Point(24, 53);
            this._Option1_1.Name = "_Option1_1";
            this._Option1_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._Option1_1.Size = new System.Drawing.Size(185, 23);
            this._Option1_1.TabIndex = 17;
            this._Option1_1.TabStop = true;
            this._Option1_1.Text = "Trigger + Threshold Tq";
            this._Option1_1.UseVisualStyleBackColor = false;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(8, 8);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(144, 18);
            this.Label1.TabIndex = 41;
            this.Label1.Text = "Cycle Start Mode";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // frmAppType
            // 
            this.frmAppType.BackColor = System.Drawing.SystemColors.Control;
            this.frmAppType.Controls.Add(this.cboAppType);
            this.frmAppType.Controls.Add(this.lblAppType);
            this.frmAppType.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmAppType.ForeColor = System.Drawing.SystemColors.ControlText;
            this.frmAppType.Location = new System.Drawing.Point(16, 55);
            this.frmAppType.Name = "frmAppType";
            this.frmAppType.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.frmAppType.Size = new System.Drawing.Size(451, 51);
            this.frmAppType.TabIndex = 42;
            this.frmAppType.TabStop = false;
            // 
            // cboAppType
            // 
            this.cboAppType.FormattingEnabled = true;
            this.cboAppType.Location = new System.Drawing.Point(180, 15);
            this.cboAppType.Name = "cboAppType";
            this.cboAppType.Size = new System.Drawing.Size(172, 24);
            this.cboAppType.TabIndex = 44;
            this.cboAppType.Text = "cboAppType";
            this.cboAppType.SelectedIndexChanged += new System.EventHandler(this.cboAppType_SelectedIndexChanged);
            // 
            // lblAppType
            // 
            this.lblAppType.BackColor = System.Drawing.SystemColors.Control;
            this.lblAppType.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblAppType.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppType.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblAppType.Location = new System.Drawing.Point(7, 15);
            this.lblAppType.Name = "lblAppType";
            this.lblAppType.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblAppType.Size = new System.Drawing.Size(144, 27);
            this.lblAppType.TabIndex = 43;
            this.lblAppType.Text = "Application Type:";
            // 
            // Frame2
            // 
            this.Frame2.BackColor = System.Drawing.SystemColors.Control;
            this.Frame2.Controls.Add(this._txtCategoryName_3);
            this.Frame2.Controls.Add(this._txtCategoryName_2);
            this.Frame2.Controls.Add(this._txtCategoryName_1);
            this.Frame2.Controls.Add(this._txtCategoryName_0);
            this.Frame2.Controls.Add(this._chkFieldInfo_3);
            this.Frame2.Controls.Add(this._chkFieldInfo_2);
            this.Frame2.Controls.Add(this._chkFieldInfo_1);
            this.Frame2.Controls.Add(this._chkFieldInfo_0);
            this.Frame2.Controls.Add(this.lblEnterCartName);
            this.Frame2.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame2.Location = new System.Drawing.Point(16, 150);
            this.Frame2.Name = "Frame2";
            this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame2.Size = new System.Drawing.Size(451, 178);
            this.Frame2.TabIndex = 44;
            this.Frame2.TabStop = false;
            // 
            // _txtCategoryName_3
            // 
            this._txtCategoryName_3.AcceptsReturn = true;
            this._txtCategoryName_3.BackColor = System.Drawing.SystemColors.Window;
            this._txtCategoryName_3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtCategoryName_3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtCategoryName_3.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtCategoryName_3.Location = new System.Drawing.Point(180, 146);
            this._txtCategoryName_3.MaxLength = 50;
            this._txtCategoryName_3.Name = "_txtCategoryName_3";
            this._txtCategoryName_3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtCategoryName_3.Size = new System.Drawing.Size(256, 30);
            this._txtCategoryName_3.TabIndex = 15;
            // 
            // _txtCategoryName_2
            // 
            this._txtCategoryName_2.AcceptsReturn = true;
            this._txtCategoryName_2.BackColor = System.Drawing.SystemColors.Window;
            this._txtCategoryName_2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtCategoryName_2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtCategoryName_2.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtCategoryName_2.Location = new System.Drawing.Point(180, 110);
            this._txtCategoryName_2.MaxLength = 50;
            this._txtCategoryName_2.Name = "_txtCategoryName_2";
            this._txtCategoryName_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtCategoryName_2.Size = new System.Drawing.Size(256, 30);
            this._txtCategoryName_2.TabIndex = 13;
            // 
            // _txtCategoryName_1
            // 
            this._txtCategoryName_1.AcceptsReturn = true;
            this._txtCategoryName_1.BackColor = System.Drawing.SystemColors.Window;
            this._txtCategoryName_1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtCategoryName_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtCategoryName_1.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtCategoryName_1.Location = new System.Drawing.Point(180, 72);
            this._txtCategoryName_1.MaxLength = 50;
            this._txtCategoryName_1.Name = "_txtCategoryName_1";
            this._txtCategoryName_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtCategoryName_1.Size = new System.Drawing.Size(256, 30);
            this._txtCategoryName_1.TabIndex = 11;
            // 
            // _txtCategoryName_0
            // 
            this._txtCategoryName_0.AcceptsReturn = true;
            this._txtCategoryName_0.BackColor = System.Drawing.SystemColors.Window;
            this._txtCategoryName_0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtCategoryName_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtCategoryName_0.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtCategoryName_0.Location = new System.Drawing.Point(180, 34);
            this._txtCategoryName_0.MaxLength = 50;
            this._txtCategoryName_0.Name = "_txtCategoryName_0";
            this._txtCategoryName_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtCategoryName_0.Size = new System.Drawing.Size(256, 30);
            this._txtCategoryName_0.TabIndex = 9;
            // 
            // _chkFieldInfo_3
            // 
            this._chkFieldInfo_3.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_3.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_3.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_3.Location = new System.Drawing.Point(6, 146);
            this._chkFieldInfo_3.Name = "_chkFieldInfo_3";
            this._chkFieldInfo_3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_3.Size = new System.Drawing.Size(152, 26);
            this._chkFieldInfo_3.TabIndex = 14;
            this._chkFieldInfo_3.Tag = "1707";
            this._chkFieldInfo_3.Text = "Category 4 Label";
            this._chkFieldInfo_3.UseVisualStyleBackColor = false;
            // 
            // _chkFieldInfo_2
            // 
            this._chkFieldInfo_2.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_2.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_2.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_2.Location = new System.Drawing.Point(8, 106);
            this._chkFieldInfo_2.Name = "_chkFieldInfo_2";
            this._chkFieldInfo_2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_2.Size = new System.Drawing.Size(152, 30);
            this._chkFieldInfo_2.TabIndex = 12;
            this._chkFieldInfo_2.Tag = "1706";
            this._chkFieldInfo_2.Text = "Category 3 Label";
            this._chkFieldInfo_2.UseVisualStyleBackColor = false;
            // 
            // _chkFieldInfo_1
            // 
            this._chkFieldInfo_1.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_1.Location = new System.Drawing.Point(6, 72);
            this._chkFieldInfo_1.Name = "_chkFieldInfo_1";
            this._chkFieldInfo_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_1.Size = new System.Drawing.Size(152, 26);
            this._chkFieldInfo_1.TabIndex = 10;
            this._chkFieldInfo_1.Tag = "1705";
            this._chkFieldInfo_1.Text = "Category 2 Label";
            this._chkFieldInfo_1.UseVisualStyleBackColor = false;
            // 
            // _chkFieldInfo_0
            // 
            this._chkFieldInfo_0.BackColor = System.Drawing.SystemColors.Control;
            this._chkFieldInfo_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._chkFieldInfo_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkFieldInfo_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._chkFieldInfo_0.Location = new System.Drawing.Point(6, 34);
            this._chkFieldInfo_0.Name = "_chkFieldInfo_0";
            this._chkFieldInfo_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._chkFieldInfo_0.Size = new System.Drawing.Size(152, 26);
            this._chkFieldInfo_0.TabIndex = 8;
            this._chkFieldInfo_0.Tag = "1704";
            this._chkFieldInfo_0.Text = "Category 1 Label";
            this._chkFieldInfo_0.UseVisualStyleBackColor = false;
            // 
            // lblEnterCartName
            // 
            this.lblEnterCartName.BackColor = System.Drawing.SystemColors.Control;
            this.lblEnterCartName.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEnterCartName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterCartName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblEnterCartName.Location = new System.Drawing.Point(7, 11);
            this.lblEnterCartName.Name = "lblEnterCartName";
            this.lblEnterCartName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblEnterCartName.Size = new System.Drawing.Size(189, 25);
            this.lblEnterCartName.TabIndex = 45;
            this.lblEnterCartName.Tag = "1703";
            this.lblEnterCartName.Text = "Sequence categories:";
            // 
            // Frame1
            // 
            this.Frame1.BackColor = System.Drawing.SystemColors.Control;
            this.Frame1.Controls.Add(this.txtCartName);
            this.Frame1.Controls.Add(this.lblCartName);
            this.Frame1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame1.Location = new System.Drawing.Point(16, 2);
            this.Frame1.Name = "Frame1";
            this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame1.Size = new System.Drawing.Size(449, 53);
            this.Frame1.TabIndex = 46;
            this.Frame1.TabStop = false;
            // 
            // txtCartName
            // 
            this.txtCartName.Location = new System.Drawing.Point(167, 23);
            this.txtCartName.Name = "txtCartName";
            this.txtCartName.Size = new System.Drawing.Size(224, 23);
            this.txtCartName.TabIndex = 48;
            // 
            // lblCartName
            // 
            this.lblCartName.BackColor = System.Drawing.SystemColors.Control;
            this.lblCartName.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblCartName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCartName.Location = new System.Drawing.Point(7, 22);
            this.lblCartName.Name = "lblCartName";
            this.lblCartName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCartName.Size = new System.Drawing.Size(120, 21);
            this.lblCartName.TabIndex = 47;
            this.lblCartName.Tag = "1702";
            this.lblCartName.Text = "Cart Name:";
            // 
            // Frame16
            // 
            this.Frame16.BackColor = System.Drawing.SystemColors.Control;
            this.Frame16.Controls.Add(this.UseTrigForNonFastening);
            this.Frame16.Controls.Add(this.UseAuxForNonFastening);
            this.Frame16.Controls.Add(this.Label22);
            this.Frame16.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame16.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame16.Location = new System.Drawing.Point(245, 401);
            this.Frame16.Name = "Frame16";
            this.Frame16.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame16.Size = new System.Drawing.Size(222, 129);
            this.Frame16.TabIndex = 75;
            this.Frame16.TabStop = false;
            // 
            // UseTrigForNonFastening
            // 
            this.UseTrigForNonFastening.BackColor = System.Drawing.SystemColors.Control;
            this.UseTrigForNonFastening.Cursor = System.Windows.Forms.Cursors.Default;
            this.UseTrigForNonFastening.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UseTrigForNonFastening.ForeColor = System.Drawing.SystemColors.ControlText;
            this.UseTrigForNonFastening.Location = new System.Drawing.Point(6, 79);
            this.UseTrigForNonFastening.Name = "UseTrigForNonFastening";
            this.UseTrigForNonFastening.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.UseTrigForNonFastening.Size = new System.Drawing.Size(195, 40);
            this.UseTrigForNonFastening.TabIndex = 77;
            this.UseTrigForNonFastening.TabStop = true;
            this.UseTrigForNonFastening.Text = "Use Trigger for buy-off";
            this.UseTrigForNonFastening.UseVisualStyleBackColor = false;
            // 
            // UseAuxForNonFastening
            // 
            this.UseAuxForNonFastening.BackColor = System.Drawing.SystemColors.Control;
            this.UseAuxForNonFastening.Cursor = System.Windows.Forms.Cursors.Default;
            this.UseAuxForNonFastening.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UseAuxForNonFastening.ForeColor = System.Drawing.SystemColors.ControlText;
            this.UseAuxForNonFastening.Location = new System.Drawing.Point(12, 44);
            this.UseAuxForNonFastening.Name = "UseAuxForNonFastening";
            this.UseAuxForNonFastening.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.UseAuxForNonFastening.Size = new System.Drawing.Size(204, 40);
            this.UseAuxForNonFastening.TabIndex = 42;
            this.UseAuxForNonFastening.TabStop = true;
            this.UseAuxForNonFastening.Text = "Use aux button for buy-off";
            this.UseAuxForNonFastening.UseVisualStyleBackColor = false;
            // 
            // Label22
            // 
            this.Label22.BackColor = System.Drawing.SystemColors.Control;
            this.Label22.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label22.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label22.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label22.Location = new System.Drawing.Point(8, 16);
            this.Label22.Name = "Label22";
            this.Label22.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label22.Size = new System.Drawing.Size(193, 25);
            this.Label22.TabIndex = 76;
            this.Label22.Text = "Non-Fastening Steps";
            // 
            // Frame17
            // 
            this.Frame17.BackColor = System.Drawing.SystemColors.Control;
            this.Frame17.Controls.Add(this.txtBackupDays);
            this.Frame17.Controls.Add(this.cmdBrowseToolLibFolder);
            this.Frame17.Controls.Add(this.cmdBrowseBuildDataFolder);
            this.Frame17.Controls.Add(this.txtToolLibFolder);
            this.Frame17.Controls.Add(this.txtBuildDataFolder);
            this.Frame17.Controls.Add(this.chkAutoUpdate);
            this.Frame17.Controls.Add(this.cmdBrowseSerLibFolder);
            this.Frame17.Controls.Add(this.cmdBrowseSeqLibFolder);
            this.Frame17.Controls.Add(this.txtSerLibFolder);
            this.Frame17.Controls.Add(this.txtSeqLibFolder);
            this.Frame17.Controls.Add(this.Label25);
            this.Frame17.Controls.Add(this.Label24);
            this.Frame17.Controls.Add(this.Label23);
            this.Frame17.Controls.Add(this.Label9);
            this.Frame17.Controls.Add(this.Label4);
            this.Frame17.Controls.Add(this.Label6);
            this.Frame17.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame17.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame17.Location = new System.Drawing.Point(476, 150);
            this.Frame17.Name = "Frame17";
            this.Frame17.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame17.Size = new System.Drawing.Size(446, 289);
            this.Frame17.TabIndex = 79;
            this.Frame17.TabStop = false;
            // 
            // txtBackupDays
            // 
            this.txtBackupDays.Location = new System.Drawing.Point(242, 145);
            this.txtBackupDays.Name = "txtBackupDays";
            this.txtBackupDays.Size = new System.Drawing.Size(53, 23);
            this.txtBackupDays.TabIndex = 50;
            this.txtBackupDays.Text = "5";
            // 
            // cmdBrowseToolLibFolder
            // 
            this.cmdBrowseToolLibFolder.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowseToolLibFolder.Location = new System.Drawing.Point(322, 245);
            this.cmdBrowseToolLibFolder.Name = "cmdBrowseToolLibFolder";
            this.cmdBrowseToolLibFolder.Size = new System.Drawing.Size(75, 23);
            this.cmdBrowseToolLibFolder.TabIndex = 102;
            this.cmdBrowseToolLibFolder.Text = "Browse";
            this.cmdBrowseToolLibFolder.UseVisualStyleBackColor = true;
            this.cmdBrowseToolLibFolder.Click += new System.EventHandler(this.cmdBrowseToolLibFolder_Click);
            // 
            // cmdBrowseBuildDataFolder
            // 
            this.cmdBrowseBuildDataFolder.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowseBuildDataFolder.Location = new System.Drawing.Point(322, 189);
            this.cmdBrowseBuildDataFolder.Name = "cmdBrowseBuildDataFolder";
            this.cmdBrowseBuildDataFolder.Size = new System.Drawing.Size(75, 23);
            this.cmdBrowseBuildDataFolder.TabIndex = 101;
            this.cmdBrowseBuildDataFolder.Text = "Browse";
            this.cmdBrowseBuildDataFolder.UseVisualStyleBackColor = true;
            this.cmdBrowseBuildDataFolder.Click += new System.EventHandler(this.cmdBrowseBuildDataFolder_Click);
            // 
            // txtToolLibFolder
            // 
            this.txtToolLibFolder.Location = new System.Drawing.Point(12, 248);
            this.txtToolLibFolder.Name = "txtToolLibFolder";
            this.txtToolLibFolder.Size = new System.Drawing.Size(288, 23);
            this.txtToolLibFolder.TabIndex = 100;
            // 
            // txtBuildDataFolder
            // 
            this.txtBuildDataFolder.Location = new System.Drawing.Point(11, 192);
            this.txtBuildDataFolder.Name = "txtBuildDataFolder";
            this.txtBuildDataFolder.Size = new System.Drawing.Size(288, 23);
            this.txtBuildDataFolder.TabIndex = 99;
            // 
            // chkAutoUpdate
            // 
            this.chkAutoUpdate.BackColor = System.Drawing.SystemColors.Control;
            this.chkAutoUpdate.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkAutoUpdate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAutoUpdate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkAutoUpdate.Location = new System.Drawing.Point(12, 121);
            this.chkAutoUpdate.Name = "chkAutoUpdate";
            this.chkAutoUpdate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkAutoUpdate.Size = new System.Drawing.Size(284, 20);
            this.chkAutoUpdate.TabIndex = 46;
            this.chkAutoUpdate.Tag = "1704";
            this.chkAutoUpdate.Text = "Auto Update Library from Server";
            this.chkAutoUpdate.UseVisualStyleBackColor = false;
            // 
            // cmdBrowseSerLibFolder
            // 
            this.cmdBrowseSerLibFolder.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowseSerLibFolder.Location = new System.Drawing.Point(322, 93);
            this.cmdBrowseSerLibFolder.Name = "cmdBrowseSerLibFolder";
            this.cmdBrowseSerLibFolder.Size = new System.Drawing.Size(75, 23);
            this.cmdBrowseSerLibFolder.TabIndex = 98;
            this.cmdBrowseSerLibFolder.Text = "Browse";
            this.cmdBrowseSerLibFolder.UseVisualStyleBackColor = true;
            this.cmdBrowseSerLibFolder.Click += new System.EventHandler(this.cmdBrowseSerLibFolder_Click);
            // 
            // cmdBrowseSeqLibFolder
            // 
            this.cmdBrowseSeqLibFolder.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBrowseSeqLibFolder.Location = new System.Drawing.Point(322, 30);
            this.cmdBrowseSeqLibFolder.Name = "cmdBrowseSeqLibFolder";
            this.cmdBrowseSeqLibFolder.Size = new System.Drawing.Size(75, 23);
            this.cmdBrowseSeqLibFolder.TabIndex = 97;
            this.cmdBrowseSeqLibFolder.Text = "Browse";
            this.cmdBrowseSeqLibFolder.UseVisualStyleBackColor = true;
            this.cmdBrowseSeqLibFolder.Click += new System.EventHandler(this.cmdBrowseSeqLibFolder_Click);
            // 
            // txtSerLibFolder
            // 
            this.txtSerLibFolder.Location = new System.Drawing.Point(16, 96);
            this.txtSerLibFolder.Name = "txtSerLibFolder";
            this.txtSerLibFolder.Size = new System.Drawing.Size(288, 23);
            this.txtSerLibFolder.TabIndex = 96;
            // 
            // txtSeqLibFolder
            // 
            this.txtSeqLibFolder.Location = new System.Drawing.Point(16, 33);
            this.txtSeqLibFolder.Name = "txtSeqLibFolder";
            this.txtSeqLibFolder.Size = new System.Drawing.Size(288, 23);
            this.txtSeqLibFolder.TabIndex = 49;
            // 
            // Label25
            // 
            this.Label25.BackColor = System.Drawing.SystemColors.Control;
            this.Label25.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label25.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label25.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label25.Location = new System.Drawing.Point(296, 144);
            this.Label25.Name = "Label25";
            this.Label25.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label25.Size = new System.Drawing.Size(145, 25);
            this.Label25.TabIndex = 95;
            this.Label25.Text = "days of data backup";
            // 
            // Label24
            // 
            this.Label24.BackColor = System.Drawing.SystemColors.Control;
            this.Label24.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label24.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label24.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label24.Location = new System.Drawing.Point(8, 144);
            this.Label24.Name = "Label24";
            this.Label24.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label24.Size = new System.Drawing.Size(273, 25);
            this.Label24.TabIndex = 94;
            this.Label24.Text = "When auto update occures keep";
            // 
            // Label23
            // 
            this.Label23.BackColor = System.Drawing.SystemColors.Control;
            this.Label23.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label23.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label23.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label23.Location = new System.Drawing.Point(8, 64);
            this.Label23.Name = "Label23";
            this.Label23.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label23.Size = new System.Drawing.Size(280, 21);
            this.Label23.TabIndex = 91;
            this.Label23.Text = "Server Library folder:";
            // 
            // Label9
            // 
            this.Label9.BackColor = System.Drawing.SystemColors.Control;
            this.Label9.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label9.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label9.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label9.Location = new System.Drawing.Point(8, 224);
            this.Label9.Name = "Label9";
            this.Label9.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label9.Size = new System.Drawing.Size(312, 21);
            this.Label9.TabIndex = 88;
            this.Label9.Text = "Tool Library folder:";
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.SystemColors.Control;
            this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label4.Location = new System.Drawing.Point(10, 168);
            this.Label4.Name = "Label4";
            this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label4.Size = new System.Drawing.Size(312, 21);
            this.Label4.TabIndex = 85;
            this.Label4.Text = "Build Data folder:";
            // 
            // Label6
            // 
            this.Label6.BackColor = System.Drawing.SystemColors.Control;
            this.Label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label6.Location = new System.Drawing.Point(8, 8);
            this.Label6.Name = "Label6";
            this.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label6.Size = new System.Drawing.Size(280, 21);
            this.Label6.TabIndex = 82;
            this.Label6.Text = "Sequence Library folder:";
            // 
            // _tabCfg_TabPage1
            // 
            this._tabCfg_TabPage1.Controls.Add(this.Frame15);
            this._tabCfg_TabPage1.Controls.Add(this.Frame14);
            this._tabCfg_TabPage1.Controls.Add(this.Frame13);
            this._tabCfg_TabPage1.Location = new System.Drawing.Point(4, 22);
            this._tabCfg_TabPage1.Name = "_tabCfg_TabPage1";
            this._tabCfg_TabPage1.Size = new System.Drawing.Size(931, 559);
            this._tabCfg_TabPage1.TabIndex = 1;
            this._tabCfg_TabPage1.Text = "&Barcode";
            // 
            // Frame15
            // 
            this.Frame15.BackColor = System.Drawing.SystemColors.Control;
            this.Frame15.Controls.Add(this._optValidateOrder_1);
            this.Frame15.Controls.Add(this._optValidateOrder_0);
            this.Frame15.Controls.Add(this.Label20);
            this.Frame15.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame15.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame15.Location = new System.Drawing.Point(8, 488);
            this.Frame15.Name = "Frame15";
            this.Frame15.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame15.Size = new System.Drawing.Size(921, 89);
            this.Frame15.TabIndex = 69;
            this.Frame15.TabStop = false;
            // 
            // _optValidateOrder_1
            // 
            this._optValidateOrder_1.BackColor = System.Drawing.SystemColors.Control;
            this._optValidateOrder_1.Cursor = System.Windows.Forms.Cursors.Default;
            this._optValidateOrder_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._optValidateOrder_1.ForeColor = System.Drawing.SystemColors.ControlText;
            this._optValidateOrder_1.Location = new System.Drawing.Point(160, 53);
            this._optValidateOrder_1.Name = "_optValidateOrder_1";
            this._optValidateOrder_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optValidateOrder_1.Size = new System.Drawing.Size(265, 23);
            this._optValidateOrder_1.TabIndex = 56;
            this._optValidateOrder_1.TabStop = true;
            this._optValidateOrder_1.Text = "Model Number, Part Number";
            this._optValidateOrder_1.UseVisualStyleBackColor = false;
            // 
            // _optValidateOrder_0
            // 
            this._optValidateOrder_0.BackColor = System.Drawing.SystemColors.Control;
            this._optValidateOrder_0.Cursor = System.Windows.Forms.Cursors.Default;
            this._optValidateOrder_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._optValidateOrder_0.ForeColor = System.Drawing.SystemColors.ControlText;
            this._optValidateOrder_0.Location = new System.Drawing.Point(160, 24);
            this._optValidateOrder_0.Name = "_optValidateOrder_0";
            this._optValidateOrder_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._optValidateOrder_0.Size = new System.Drawing.Size(265, 23);
            this._optValidateOrder_0.TabIndex = 55;
            this._optValidateOrder_0.TabStop = true;
            this._optValidateOrder_0.Text = "Part Number,    Model Number";
            this._optValidateOrder_0.UseVisualStyleBackColor = false;
            // 
            // Label20
            // 
            this.Label20.BackColor = System.Drawing.SystemColors.Control;
            this.Label20.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label20.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label20.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label20.Location = new System.Drawing.Point(16, 24);
            this.Label20.Name = "Label20";
            this.Label20.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label20.Size = new System.Drawing.Size(144, 21);
            this.Label20.TabIndex = 70;
            this.Label20.Text = "Validation order:";
            // 
            // Frame14
            // 
            this.Frame14.BackColor = System.Drawing.SystemColors.Control;
            this.Frame14.Controls.Add(this.chkModelEna);
            this.Frame14.Controls.Add(this._txtMinLen_1);
            this.Frame14.Controls.Add(this.Label19);
            this.Frame14.Controls.Add(this.Label18);
            this.Frame14.Controls.Add(this.Label17);
            this.Frame14.Controls.Add(this.Label11);
            this.Frame14.Controls.Add(this.Label10);
            this.Frame14.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame14.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame14.Location = new System.Drawing.Point(8, 264);
            this.Frame14.Name = "Frame14";
            this.Frame14.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame14.Size = new System.Drawing.Size(921, 225);
            this.Frame14.TabIndex = 63;
            this.Frame14.TabStop = false;
            this.Frame14.Text = "Model Number ";
            // 
            // chkModelEna
            // 
            this.chkModelEna.BackColor = System.Drawing.SystemColors.Control;
            this.chkModelEna.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkModelEna.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkModelEna.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkModelEna.Location = new System.Drawing.Point(6, 25);
            this.chkModelEna.Name = "chkModelEna";
            this.chkModelEna.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkModelEna.Size = new System.Drawing.Size(323, 51);
            this.chkModelEna.TabIndex = 64;
            this.chkModelEna.Text = "Model Number scan selects Sequence";
            this.chkModelEna.UseVisualStyleBackColor = false;
            // 
            // _txtMinLen_1
            // 
            this._txtMinLen_1.AcceptsReturn = true;
            this._txtMinLen_1.BackColor = System.Drawing.SystemColors.Window;
            this._txtMinLen_1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtMinLen_1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtMinLen_1.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtMinLen_1.Location = new System.Drawing.Point(160, 76);
            this._txtMinLen_1.MaxLength = 0;
            this._txtMinLen_1.Name = "_txtMinLen_1";
            this._txtMinLen_1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtMinLen_1.Size = new System.Drawing.Size(33, 30);
            this._txtMinLen_1.TabIndex = 53;
            // 
            // Label19
            // 
            this.Label19.BackColor = System.Drawing.SystemColors.Control;
            this.Label19.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label19.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Label19.Location = new System.Drawing.Point(380, 64);
            this.Label19.Name = "Label19";
            this.Label19.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label19.Size = new System.Drawing.Size(532, 25);
            this.Label19.TabIndex = 68;
            this.Label19.Text = "12345678901234567890123456789012345678901234567890";
            // 
            // Label18
            // 
            this.Label18.BackColor = System.Drawing.SystemColors.Control;
            this.Label18.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label18.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Label18.Location = new System.Drawing.Point(380, 48);
            this.Label18.Name = "Label18";
            this.Label18.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label18.Size = new System.Drawing.Size(532, 17);
            this.Label18.TabIndex = 67;
            this.Label18.Text = "         1         2         3         4         5";
            // 
            // Label17
            // 
            this.Label17.BackColor = System.Drawing.SystemColors.Control;
            this.Label17.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label17.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label17.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label17.Location = new System.Drawing.Point(24, 80);
            this.Label17.Name = "Label17";
            this.Label17.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label17.Size = new System.Drawing.Size(136, 21);
            this.Label17.TabIndex = 66;
            this.Label17.Text = "Minimum Length";
            // 
            // Label11
            // 
            this.Label11.BackColor = System.Drawing.SystemColors.Control;
            this.Label11.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label11.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label11.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label11.Location = new System.Drawing.Point(376, 32);
            this.Label11.Name = "Label11";
            this.Label11.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label11.Size = new System.Drawing.Size(144, 21);
            this.Label11.TabIndex = 65;
            this.Label11.Text = "Valid pattern(s):  ";
            // 
            // Label10
            // 
            this.Label10.BackColor = System.Drawing.SystemColors.Control;
            this.Label10.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label10.Location = new System.Drawing.Point(376, 200);
            this.Label10.Name = "Label10";
            this.Label10.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label10.Size = new System.Drawing.Size(512, 21);
            this.Label10.TabIndex = 64;
            this.Label10.Text = "( * = wildcard, a = alpha, n = numeric )   ";
            // 
            // Frame13
            // 
            this.Frame13.BackColor = System.Drawing.SystemColors.Control;
            this.Frame13.Controls.Add(this.chkPartIdEna);
            this.Frame13.Controls.Add(this._txtMinLen_0);
            this.Frame13.Controls.Add(this.Label16);
            this.Frame13.Controls.Add(this.Label15);
            this.Frame13.Controls.Add(this.Label14);
            this.Frame13.Controls.Add(this.Label13);
            this.Frame13.Controls.Add(this.Label12);
            this.Frame13.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame13.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame13.Location = new System.Drawing.Point(8, 32);
            this.Frame13.Name = "Frame13";
            this.Frame13.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame13.Size = new System.Drawing.Size(921, 225);
            this.Frame13.TabIndex = 48;
            this.Frame13.TabStop = false;
            this.Frame13.Text = "Part Number ";
            // 
            // chkPartIdEna
            // 
            this.chkPartIdEna.BackColor = System.Drawing.SystemColors.Control;
            this.chkPartIdEna.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkPartIdEna.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPartIdEna.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chkPartIdEna.Location = new System.Drawing.Point(6, 17);
            this.chkPartIdEna.Name = "chkPartIdEna";
            this.chkPartIdEna.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chkPartIdEna.Size = new System.Drawing.Size(323, 51);
            this.chkPartIdEna.TabIndex = 63;
            this.chkPartIdEna.Text = "Part Number scan selects Build ";
            this.chkPartIdEna.UseVisualStyleBackColor = false;
            // 
            // _txtMinLen_0
            // 
            this._txtMinLen_0.AcceptsReturn = true;
            this._txtMinLen_0.BackColor = System.Drawing.SystemColors.Window;
            this._txtMinLen_0.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtMinLen_0.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtMinLen_0.ForeColor = System.Drawing.SystemColors.WindowText;
            this._txtMinLen_0.Location = new System.Drawing.Point(160, 76);
            this._txtMinLen_0.MaxLength = 0;
            this._txtMinLen_0.Name = "_txtMinLen_0";
            this._txtMinLen_0.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this._txtMinLen_0.Size = new System.Drawing.Size(33, 30);
            this._txtMinLen_0.TabIndex = 50;
            // 
            // Label16
            // 
            this.Label16.BackColor = System.Drawing.SystemColors.Control;
            this.Label16.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label16.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label16.Location = new System.Drawing.Point(376, 200);
            this.Label16.Name = "Label16";
            this.Label16.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label16.Size = new System.Drawing.Size(512, 21);
            this.Label16.TabIndex = 62;
            this.Label16.Text = "( * = wildcard, a = alpha, n = numeric )   ";
            // 
            // Label15
            // 
            this.Label15.BackColor = System.Drawing.SystemColors.Control;
            this.Label15.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label15.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label15.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label15.Location = new System.Drawing.Point(376, 32);
            this.Label15.Name = "Label15";
            this.Label15.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label15.Size = new System.Drawing.Size(136, 21);
            this.Label15.TabIndex = 61;
            this.Label15.Text = "Valid pattern(s):  ";
            // 
            // Label14
            // 
            this.Label14.BackColor = System.Drawing.SystemColors.Control;
            this.Label14.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label14.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label14.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label14.Location = new System.Drawing.Point(24, 80);
            this.Label14.Name = "Label14";
            this.Label14.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label14.Size = new System.Drawing.Size(136, 21);
            this.Label14.TabIndex = 60;
            this.Label14.Text = "Minimum Length";
            // 
            // Label13
            // 
            this.Label13.BackColor = System.Drawing.SystemColors.Control;
            this.Label13.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label13.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Label13.Location = new System.Drawing.Point(380, 48);
            this.Label13.Name = "Label13";
            this.Label13.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label13.Size = new System.Drawing.Size(532, 17);
            this.Label13.TabIndex = 59;
            this.Label13.Text = "         1         2         3         4         5";
            // 
            // Label12
            // 
            this.Label12.BackColor = System.Drawing.SystemColors.Control;
            this.Label12.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label12.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.Label12.Location = new System.Drawing.Point(380, 64);
            this.Label12.Name = "Label12";
            this.Label12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label12.Size = new System.Drawing.Size(532, 25);
            this.Label12.TabIndex = 58;
            this.Label12.Text = "12345678901234567890123456789012345678901234567890";
            // 
            // cmdApply
            // 
            this.cmdApply.AutoSize = true;
            this.cmdApply.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdApply.Location = new System.Drawing.Point(664, 599);
            this.cmdApply.Name = "cmdApply";
            this.cmdApply.Size = new System.Drawing.Size(75, 26);
            this.cmdApply.TabIndex = 5;
            this.cmdApply.Text = "Apply";
            this.cmdApply.UseVisualStyleBackColor = true;
            this.cmdApply.Click+=new EventHandler(this.cmdApply_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.AutoSize = true;
            this.cmdClose.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(776, 599);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(75, 26);
            this.cmdClose.TabIndex = 6;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click+=new EventHandler(this.cmdClose_Click);
            // 
            // frmConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(952, 646);
            this.ControlBox = false;
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cmdApply);
            this.Controls.Add(this.tabCfg);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(45, 56);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfig";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Configuration";
            this.tabCfg.ResumeLayout(false);
            this._tabCfg_TabPage0.ResumeLayout(false);
            this.Frame12.ResumeLayout(false);
            this.Frame11.ResumeLayout(false);
            this.Frame11.PerformLayout();
            this.Frame10.ResumeLayout(false);
            this.Frame9.ResumeLayout(false);
            this.Frame8.ResumeLayout(false);
            this.Frame5.ResumeLayout(false);
            this.Frame5.PerformLayout();
            this.Frame4.ResumeLayout(false);
            this.frmAppType.ResumeLayout(false);
            this.Frame2.ResumeLayout(false);
            this.Frame2.PerformLayout();
            this.Frame1.ResumeLayout(false);
            this.Frame1.PerformLayout();
            this.Frame16.ResumeLayout(false);
            this.Frame17.ResumeLayout(false);
            this.Frame17.PerformLayout();
            this._tabCfg_TabPage1.ResumeLayout(false);
            this.Frame15.ResumeLayout(false);
            this.Frame14.ResumeLayout(false);
            this.Frame14.PerformLayout();
            this.Frame13.ResumeLayout(false);
            this.Frame13.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboComPorts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion
		#region "Upgrade Support"
		public void VB6_AddADODataBinding()
		{
			ADOBind_5640 = new Microsoft.VisualBasic.Compatibility.VB6.MBindingCollection();
			ADOBind_5640.UpdateMode = Microsoft.VisualBasic.Compatibility.VB6.UpdateMode.vbUpdateWhenPropertyChanges;
			ADOBind_5640.UpdateControls();
		}
		public void VB6_RemoveADODataBinding()
		{
			ADOBind_5640.Clear();
			ADOBind_5640.Dispose();
			ADOBind_5640 = null;
		}
		#endregion

        private Button cmdApply;
        private Button cmdClose;

        //private CheckBox chkModelEna;

        //public CheckBox chkPartIdEna;

        //private Button cmdClose;

        //private Button cmdApply;

        //private CheckBox chkCalNeededShutdownEna;

        //private TextBox txtCalWarningLimit;

        //private TextBox txtBackupDays;

        //private CheckBox chkCalNeededWarningEna;

        //public RadioButton UseAuxForNonFastening;

        //public RadioButton UseTrigForNonFastening;

        //public CheckBox chkDisablePushToStart;

        //public CheckBox chkScrollWAuxButton;

        //private Button cmdBrowseToolLibFolder;

        //private TextBox txtBuildDataFolder;

        //private TextBox txtToolLibFolder;

        //private Button cmdBrowseBuildDataFolder;

        //public CheckBox chkAutoUpdate;

        //private Button cmdBrowseSerLibFolder;

        //private TextBox txtSeqLibFolder;

        //private TextBox txtSerLibFolder;

        //private Button cmdBrowseSeqLibFolder;

        //private ComboBox cboAppType;

       

    }
}
