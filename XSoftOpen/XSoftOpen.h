/*
* XSoftOpen.h; Author: alex bourakov
*
*/

#pragma once 

using namespace System;

namespace XCoreNet {

	public ref struct XCOREAPI_ARCHIVE_INDEX {
	public:
		String^ data;

		XCOREAPI_ARCHIVE_INDEX() {
			data = gcnew String("00000000");
		}

		bool IsEmpty() {
			for (int x = 0; x < 8; ++x) {
				if (data[x]) {
					return true;
				}
			}
			return false;
		}
	};

	public ref struct XCOREAPI_ERROR_MESSAGE {
	public:
		int errorcode; // output value (on return from rpc).
		String^ errorstr; // out

		void Clear() {
			errorcode = 0;
			errorstr = nullptr;
		}

		XCOREAPI_ERROR_MESSAGE() : errorcode(0), errorstr(nullptr) {
		}
	};

	public ref struct XCOREAPI_RDRESULTKEY {
	public:
		int SPINDLE; // on input to the "get function" it is a part of search criteria if not zero
		String^ Vehicle; // on input to the "get function" it is a part of search criteria if not empty
		String^ Carrier; // on input to the "get function" it is a part of search criteria if not empty
		int BOLT; // on input to the "get function" it is a part of search criteria if not zero
		int Application; // it is uidApplicationNumber; on input to the "get function" it is a part of search criteria if not zero

		// in general it defines a set of rundowns; the software mainly takes the most recent one.

		XCOREAPI_RDRESULTKEY() {
			SPINDLE = BOLT = Application = 0;
			Vehicle = Carrier = nullptr;
		}
	};

	public ref struct XCOREAPI_SPINDLE_BASIC_RDRESULT : public XCOREAPI_RDRESULTKEY {
	public:
		String^ Controller;
		int SPGROUP;
		String^ Serialnumber;
		int BatchPos;

		int ENDSTAGE_NUMBER;
		int ENDSTAGE_SEQUENCE;

		int ENDResultBits;
		int AbschaltUrsache;
		int BatchStatus;

		double FINALTRQ;
		int FINALANGLE;
		double FINALGRADIENT;

		String^ CREATIONTIME;
		int millitime;

		XCOREAPI_ARCHIVE_INDEX^ GCINDEX;

		String^ REMARKS;


		int torque_type; // 0 - unknown, 1 - dynamic, 2 - residual, 3 - adjusted residual.

		XCOREAPI_SPINDLE_BASIC_RDRESULT() : XCOREAPI_RDRESULTKEY() {
			SPGROUP = BatchPos = ENDSTAGE_NUMBER = ENDSTAGE_SEQUENCE = AbschaltUrsache = BatchStatus = 0;
			torque_type = 0;
			ENDResultBits = 0;
			FINALTRQ = 0;
			FINALANGLE = 0;
			FINALGRADIENT = 0;
			millitime = 0;

			Controller = Serialnumber = CREATIONTIME = nullptr;

			GCINDEX = gcnew XCOREAPI_ARCHIVE_INDEX();
		}
	};

	public ref struct XCOREAPI_ALTERNATIVE_RDRESULT {
	public:
		int ALTERNATIVEResultBits;

		double ALTERNATIVETRQ; // the value that comes from joining.
		int ALTERNATIVEANGLE;
		double ALTERNATIVEGRADIENT;
		String^ ALTERNATIVETIME;

		XCOREAPI_ALTERNATIVE_RDRESULT() {
			ALTERNATIVEResultBits = ALTERNATIVEANGLE = 0;
			ALTERNATIVETRQ = ALTERNATIVEGRADIENT = 0;
			ALTERNATIVETIME = nullptr;
		}
	};

	public ref struct XCOREAPI_RDApplicationSummary {
	public:
		String^ Controller;
		int SPINDLE;
		int Application;
		long int uidApplication;

		String^ Name;

		int crc;

		int torque_type;
		int sequence_number;
		String^ sequence_description;

		int safety_class;

		int BatchSize;

		double ENGAGEShutoffTRQ;

		int TARGETSTAGE_NUMBER;
		int TARGETSTAGE_SEQUENCE;
		int TARGETSTAGE_SPEED;

		double TARGETTriggerTRQ;
		double TARGETThresholdTRQ;
		double TARGETShutoffTRQ;
		double TARGETMinTRQ;
		double TARGETMaxTRQ;
		int TARGETShutoffANGLE;
		int TARGETMinANGLE;
		int TARGETMaxANGLE;
		double TARGETShutoffGRADIENT;
		double TARGETMinGRADIENT;
		double TARGETMaxGRADIENT;

		int HIGH_SPEED;
		int BACKOFF_SPEED;

		int Units; // Display units; data is assumed to be in Nm always.

		String^ CREATIONTIME;
	};



	public ref struct XCOREAPI_BASIC_APPLICATION_SETTINGS {
	public:
		int eStrategy;   /**< Used strategy */

		float flRemFastTorqueLimit;         /**< Remove Fastener Torque limit condition */
		float flTqHighLimit;                /**< High torque limit for stage 2 */
		float flTqTurnOffStage2;            /**< Turnoff torque for stage 2 */
		float flTqLowLimit;                 /**< Low torque limit for stage 2 */

		float flTqThreshold;                /**< Threshhold torque for stage 2 */
		float flTqTurnOffStage1;            /**< Turnoff torque for stage 1 */
		float flTqTrigger;                  /**< Trigger torque for stage 1 */

		int iAngleLowLimit;       /**< Angle low limit used at 2nd stage*/
		int iShutOffAngle;        /**< Shutoff angle for 2nd stage */
		int iAngleHighLimit;      /**< Angle high limit used at 2nd state */

		int iStage1Speed;         /**< Speed for 1st stage [rpm] */
		int iStage2Speed;         /**< Speed for 2nd stage  [rpm] */

		int iBackoffSpeed;        /**< Backoff speed [rpm] */
		int iStartingBackOffSpeed; /**< Starting Backoff speed [rpm] */
		int iBackOffMaxTorque;     /**< max. torque in backoff as percentage of cal. torque */

		XCOREAPI_BASIC_APPLICATION_SETTINGS() {
			eStrategy = iAngleLowLimit = iShutOffAngle = iAngleHighLimit = iBackoffSpeed = iStartingBackOffSpeed = iBackOffMaxTorque = 0;
			flRemFastTorqueLimit = flTqHighLimit = flTqTurnOffStage2 = flTqLowLimit = flTqThreshold = flTqTurnOffStage1 = flTqTrigger = 0;
			iStage1Speed = iStage2Speed = 0;
		}

	};

	public ref struct XCOREAPI_RUNDOWN_PROCESS {
	public:
		int buildArea;
		int partInstantiation;

		String^ buildAreaDescription;
		String^ partInstantiationDescription;
		String^ partDescription;
		String^ partNumber;

		int isValid;

		XCOREAPI_RUNDOWN_PROCESS() {
			buildArea = partInstantiation = isValid = 0;
			buildAreaDescription = partInstantiationDescription = partDescription = partNumber = nullptr;
		}
	};

	public ref struct XCOREAPI_SPINDLE_BASIC_APP : public XCOREAPI_ERROR_MESSAGE {
	public:
		int spindle;
		int uid; // application uid; if on input to a "get" function it and _spindle are > 0, then they take precedence over _fcext, i.e. _spindle and _uid define search criteria.
		String^ name;
		String^ timestamp; // YYMMDDHHMMSS

		XCOREAPI_BASIC_APPLICATION_SETTINGS^ basic_appl;
		int torque_type;
		int sequence_number;
		String^ sequence_description;
		int safety_class;

		int units; // Display units; data is assumed to be in Nm always.

		XCOREAPI_RUNDOWN_PROCESS^ fcext; // on input to "get functions" it specifies the search criteria - a conjuction of non zero and non empty fields.

		XCOREAPI_SPINDLE_BASIC_APP() {
			spindle = uid = torque_type = sequence_number = 0;
			safety_class = 0;
			name = timestamp = sequence_description = nullptr;
			fcext = nullptr;
			basic_appl = nullptr;
		}
	};

	public ref struct XCOREAPI_SELECT_APP : public XCOREAPI_ERROR_MESSAGE {
	public:
		int group;
		int uidApplication;

		String^ vin;

		String^ rdremarks;

		int wasmodified;

		float sp_maxtorque;

		int sp_maxspeed;

		String^ sp_type;

		XCOREAPI_SELECT_APP() {
			Init(0);
		}
		XCOREAPI_SELECT_APP(int gr) {
			Init(gr);
		}

	internal:
		void Init(int gr) {
			group = gr;
			uidApplication = 0;
			rdremarks = vin = nullptr;
			wasmodified = 0;
			sp_maxtorque = 0;
			sp_maxspeed = 0;
		}
	};

	public ref struct XCOREAPI_RDRESULT {
	public:
		XCOREAPI_SPINDLE_BASIC_RDRESULT^ rdresult;
		XCOREAPI_RDApplicationSummary^ appl;
		XCOREAPI_RUNDOWN_PROCESS^ rdprocess;

		XCOREAPI_RDRESULT() {
			rdresult = nullptr;
			rdprocess = nullptr;
			appl = nullptr;
		}
	};




	// Requests follow below. 




	public ref struct XCOREAPI_GET_RDRESULTS : public XCOREAPI_ERROR_MESSAGE { // _errorcode == 101 (i.e. SQLITE_DONE) means no more records to read.
	public:
		int max2read; // in; 100 - default.

		int last_apseq_id; // main; in/out; last record's ApplicationRef; when >= 0 then start with records that greater than.
		int last_rdseq_id; // main when used alone; otherwise secondary; in/out; last record's seq_id; when >= 0 then start with records that greater than.
			// the above fields are for finding the first record in the dataset, or for concatenating the subsequent requests.
			// the GetXCoreRDResults() returns number of records about 100. When it is about 100, it reads until ApplicationRef changes. In any case, when it is 200, it stops reading.
			// therefore, the last record's ApplicationRef alone is sufficient except for cases when previous request was cut short because of 200 records.
			// therefore, the last record's seq_id is necessary only for exceptions.
			// therefore, when both >= 0 then _last_rdseq_id is active only for those with ApplicationRef=_last_apseq_id.

		String^ datetime_greaterthan; // in
		String^ datetime_lessthan; // in

		array<XCOREAPI_RDRESULT^>^ rdresults; // out 

		XCOREAPI_GET_RDRESULTS() : XCOREAPI_ERROR_MESSAGE() {
			last_rdseq_id = last_apseq_id = -1;
			max2read = 100;

			datetime_greaterthan = datetime_lessthan = nullptr;
			rdresults = nullptr;
		}
	};



	public ref class XCOREAPI_SELECT_APPLICATIONS {
	public:
		array<XCOREAPI_SELECT_APP^>^ appsel;

		XCOREAPI_SELECT_APPLICATIONS() {
			appsel = nullptr;
		}
	};



	public ref struct XCOREAPI_CREATE_BASIC_APPLICATIONS {
	public:
		int no_duplicates;
		array<XCOREAPI_SPINDLE_BASIC_APP^>^ appls;

		XCOREAPI_CREATE_BASIC_APPLICATIONS() : no_duplicates(0) {
			appls = nullptr;
		}
	};





	public ref struct XCOREAPI_SPINDLE_FCRDRESULT : public XCOREAPI_ERROR_MESSAGE {
	public:
		XCOREAPI_SPINDLE_BASIC_RDRESULT^ rdresult; // in/out; on input the key fields specify the search criteria.
		XCOREAPI_ALTERNATIVE_RDRESULT^ rdalternative; // out
		XCOREAPI_BASIC_APPLICATION_SETTINGS^ appl; // out

		XCOREAPI_SPINDLE_FCRDRESULT() : XCOREAPI_ERROR_MESSAGE() {
			rdresult = nullptr;
			rdalternative = nullptr;
			appl = nullptr;
		}
	};


	public ref class XCOREAPI_SELECT_APPLICATION {
	public:
		XCOREAPI_SELECT_APP^ appsel;

		int multitools_mode;

		XCOREAPI_SELECT_APPLICATION() {
			appsel = nullptr;
			multitools_mode = 0;
		}
	};


	public ref struct XCOREAPI_CREATE_BASIC_APPLICATION {
	public:
		int no_duplicates;
		XCOREAPI_SPINDLE_BASIC_APP^ appl;

		XCOREAPI_CREATE_BASIC_APPLICATION() : no_duplicates(0) {
			appl = nullptr;
		}
	};

}
using namespace XCoreNet;



namespace XSoftOpen {

	public delegate bool OnLogEventDelegate(int connector_index, int subscriber_index, String^ msg);

	public delegate void OnChangeTcpStatusDelegate(int connector_index, int subscriber_index, int status);

	public delegate bool OnStartCommunicationsDelegate(int connector_index, int subscriber_index); // return defines ACK/NACK to send. 
	public delegate bool OnStopCommunicationsDelegate(int connector_index, int subscriber_index); // return defines ACK/NACK to send. 

	public delegate bool OnFasteningDataSubscribeDelegate(int connector_index, int subscriber_index, int request);

	public delegate bool OnUploadApplicationParametersDelegate(int connector_index, int subscriber_index, String^ xml);
	public delegate bool OnDownloadApplicationParametersDelegate(int connector_index, int subscriber_index, int request);

	public delegate bool OnApplicationAlarmDelegate(int connector, int connection_index, int spindle, int ctrl_status, int tool_status, String^ error);
	public delegate bool OnApplicationAlarmStatusDelegate(int connector, int connection_index, int spindle, int status, int ctrl_status, int tool_status, String^ error);

	public delegate bool OnVehicleIDNumberDelegate(int connector, int connection_index, int spindle, String^ vin, String^ ident2, String^ ident3, String^ ident4);

	public delegate bool OnIdentifierDownloadDelegate(int connector_index, int subscriber_index, String^ id);

	public delegate bool OnEnableToolDelegate(int connector_index, int subscriber_index, int tool_index /*for open protocol it is zero*/);
	public delegate bool OnDisableToolDelegate(int connector_index, int subscriber_index, int tool_index /*for open protocol it is zero*/);

	public delegate bool OnSelectPSetDelegate(int connector_index, int subscriber_index, int pset);

	public delegate bool OnRequest2SendPSetNumbersDelegate(int connector_index, int subscriber_index, array<short>^% psets);

	public delegate bool OnRequest2SendXMLDocumentDataDelegate(int connector_index, int subscriber_index, String^ xml);

	public delegate bool OnRundownResultsDelegate(int connector_index, int subscriber_index, XCOREAPI_SPINDLE_FCRDRESULT^ result);

	public delegate bool OnGetDbDataDelegate(XCOREAPI_SPINDLE_FCRDRESULT^% result, double oleAutomationDate);

	public ref struct SoftOpenProducerAddress {
	public:
		int index;
		String^ address;
		String^ options; 

		SoftOpenProducerAddress() {
			index = 0;
			address = nullptr;
			options = nullptr; 
		}
	};

	public ref struct SoftOpenApplicationParameterData {
	public:
		bool isValid;
		int error;

		int app_number;
		String^ xml_application_string;

		SoftOpenApplicationParameterData() {
		}

		SoftOpenApplicationParameterData(int _app_number, String^ _xml_application_string) {
			app_number = _app_number;
			xml_application_string = _xml_application_string;
		}
	};

	public ref struct SoftOpenToolData {
	public:
		bool isValid; 
		int error; 

		String^ tool_serialnumber;
		int total_cycles;
		String^ calibration_date;
		String^ controller_serialnumber;
		int calvalue100;
		String^ lastservice_date;
		int cycles_sinceservice;
		int tool_type;
		int motor_size;
		int openend_data;
		String^ software_version;

		int tool_max_torque;
		int gear_ratio;
		int tool_full_speed;
		int primary_tool;
		String^ tool_model;

		SoftOpenToolData() {
		}
	};

	public interface class IXSoftOpen {
		void Start();
		void Stop();

		int Send_SpindleFCRundownResult([In]XCOREAPI_SPINDLE_FCRDRESULT^ request, int connector_index, int subscriber_index);
		void Set_ControllerName(String^ name, String^ dataFolderPath);
	};


	public ref class SoftOpen: public IXSoftOpen {
	public:
		SoftOpen();

		~SoftOpen();
		!SoftOpen();

		virtual void Start();
		virtual void Stop();

		virtual int Send_SpindleFCRundownResult([In]XCOREAPI_SPINDLE_FCRDRESULT^ request, int connector_index, int subscriber_index);
		virtual void Set_ControllerName(String^ name, String^ dataFolderPath);
		virtual void Set_Producers(array<SoftOpenProducerAddress^>^ producers);

		void Set_OnChangeTcpStatusDelegate(OnChangeTcpStatusDelegate^ onChangeConnectionStatus);
		void Set_OnStartCommunicationsDelegate(OnStartCommunicationsDelegate^ onStartCommunications);
		void Set_OnStopCommunicationsDelegate(OnStopCommunicationsDelegate^ onStopCommunications);
		void Set_OnFasteningDataSubscribeDelegate(OnFasteningDataSubscribeDelegate^ onFasteningDataSubscribe);
		void Set_OnUploadApplicationParametersDelegate(OnUploadApplicationParametersDelegate^ onUploadApplicationParameters);
		void Set_OnDownloadApplicationParametersDelegate(OnDownloadApplicationParametersDelegate^ onDownloadApplicationParameters);
		void Set_OnIdentifierDownloadDelegate(OnIdentifierDownloadDelegate^ onIdentifierDownload);
		void Set_OnEnableToolDelegate(OnEnableToolDelegate^ onEnableTool);
		void Set_OnDisableToolDelegate(OnDisableToolDelegate^ onDisableTool);
		void Set_OnSelectPSetDelegate(OnSelectPSetDelegate^ onSelectPSet);
		void Set_OnRequest2SendPSetNumbersDelegate(OnRequest2SendPSetNumbersDelegate^ onRequest2SendPSetNumbers);
		void Set_OnRequest2SendXMLDocumentDataDelegate(OnRequest2SendXMLDocumentDataDelegate^ onRequest2SendXMLDocumentData);
		void Set_OnLogEventDelegate(OnLogEventDelegate^ onSelectPSet);
		void Set_OnRundownResults(OnRundownResultsDelegate^ onRundownResults);
		void Set_OnGetDbDataDelegate(OnGetDbDataDelegate^ onGetDbData); 

		void Set_OnApplicationAlarmDelegate(OnApplicationAlarmDelegate^ onApplicationAlarm);
		void Set_OnApplicationAlarmStatusDelegate(OnApplicationAlarmStatusDelegate^ onApplicationAlarmStatus);

		void Set_OnVehicleIDNumberDelegate(OnVehicleIDNumberDelegate^ onVehicleIDNumber);

		void Connect_ToolsNet(String^ addr);

		void QueryToolDataMID40(int producer_index, int spindleNumber, SoftOpenToolData^ tool_data);
		void SelectPSet(int producer_index, int spindleNumber, int pset, int% error);
		void UploadApplicationParameters(int producer_index, int spindleNumber, SoftOpenApplicationParameterData^ app_data);
		void DownloadApplicationParameters(int producer_index, int spindleNumber, SoftOpenApplicationParameterData^ app_data);
		void SendPSetLimits(int producer_index, int spindleNumber, XCOREAPI_BASIC_APPLICATION_SETTINGS^ appl, int% error);

		void EnableTool(int producer_index, int spindleNumber, int% error);
		void DisableTool(int producer_index, int spindleNumber, int% error);

		void SubscribeLockBatchDone(int producer_index, int spindleNumber, int revision, int% error);
		void SubscribeResults(int producer_index, int spindleNumber, int revision, int% error);
		void SubscribeApplicationAlarm(bool doSubsribe, int producer, int spindleNumber, int% error);
		void SubscribeVehicleIDNumber(bool doSubsribe, int producer, int spindleNumber, int% error);

		void SignalRundownStored2Db();

	internal:
		static SoftOpen^ g_softopen_object = nullptr;

		OnChangeTcpStatusDelegate^ onChangeTcpStatus;
		OnStartCommunicationsDelegate^ onStartCommunications;
		OnStopCommunicationsDelegate^ onStopCommunications;
		OnFasteningDataSubscribeDelegate^ onFasteningDataSubscribe;
		OnUploadApplicationParametersDelegate^ onUploadApplicationParameters;
		OnDownloadApplicationParametersDelegate^ onDownloadApplicationParameters;
		OnIdentifierDownloadDelegate^ onIdentifierDownload;
		OnEnableToolDelegate^ onEnableTool;
		OnDisableToolDelegate^ onDisableTool;
		OnSelectPSetDelegate^ onSelectPSet;
		OnRequest2SendPSetNumbersDelegate^ onRequest2SendPSetNumbers; 
		OnRequest2SendXMLDocumentDataDelegate^ onRequest2SendXMLDocumentData;

		OnApplicationAlarmDelegate^ onApplicationAlarm;
		OnApplicationAlarmStatusDelegate^ onApplicationAlarmStatus;

		OnVehicleIDNumberDelegate^ onVehicleIDNumber;

		OnLogEventDelegate^ onLogEvent; 

		OnRundownResultsDelegate^ onRundownResults = nullptr;
		OnGetDbDataDelegate^ onGetDbData = nullptr;

		System::IO::Ports::SerialPort^ barCodePort = nullptr; 
		void OnSerialDataReceived(System::Object^ sender, System::IO::Ports::SerialDataReceivedEventArgs^ e);
		void Try2OpenPort(Object^ obj); 
	};
};


