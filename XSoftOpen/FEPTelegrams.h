

#ifndef FEPTelegramsH
#define FEPTelegramsH


#ifdef WSI_NAMESPACE
#undef WSI_NAMESPACE
#endif
#ifdef autocreateserialization_not_necessaryH
#undef autocreateserialization_not_necessaryH
#endif

#define WSI_NAMESPACE XFep


#ifndef EXPQDAS 
#define EXPQDAS 
#endif

#ifndef EXPVARS 
#define EXPVARS 
#endif





#include "WSIClassFactory.h"
#include "FepParser.h"




extern BOOL _g_fepheader_is_open_protocol;



struct FPMessageConnect {
};

BEGIN_WSI_SERIALIZATION_OBJECT(FPMessageConnect)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageConnect)



struct FPMessageHeader {
	int _length;
	int _mid;
	int _spindle;
	int _revision;
	int _noack;
	std::string _reserved;

	void SetSpindleAndRevision(int spindle = 0, int revision = 1, int noack = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol, int station = 0) {
		if(!fepheader_is_open_protocol) {
			_spindle = spindle;
			_revision = revision % 1000;
			_noack = noack? 1: 0; 
		}
		else {
			_spindle = revision / 10;
			_revision = (revision % 10) * 100 + (noack? 10: 0) + (station % 100) / 10;
			_noack = station % 10;
			if (spindle) {
				_reserved = "00";
				_reserved.reserve(8); 
				sprintf((char*)_reserved.data(), "%02d", spindle);
			}
		}
	}

	FPMessageHeader(int spindle = 0, int revision = 1, int noack = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol, int station = 0) {
		_length = 0;
		_mid = 0;
		SetSpindleAndRevision(spindle, revision, noack, fepheader_is_open_protocol, station);
	}

	int Noack() {
		if (_g_fepheader_is_open_protocol) {
			return Get_OP_Noack();
		}
		return _noack;
	}

	int Revision() {
		if (_g_fepheader_is_open_protocol) {
			return Get_OP_Revision();
		}
		return _revision;
	}

	int Station() {
		if (!_g_fepheader_is_open_protocol) {
			return 0; 
		}
		return (_revision % 10) * 10 + _noack % 10; 
	}

	void GetSpindleAndRevision(int& spindle, int& revision, int& noack) {
		if(!_g_fepheader_is_open_protocol) {
			spindle = _spindle;
			revision = _revision;
			noack = _noack;
		}
		else {
			noack = Get_OP_Noack();
			revision = Get_OP_Revision();
			spindle = atoi(_reserved.substr(0, 2).c_str());
		}
	}
private: 
	inline int Get_OP_Revision() {
		return _revision / 100 + _spindle * 10; 
	}
	inline int Get_OP_Noack() {
		return (_revision - (_revision / 100) * 100) / 10;;
	}
};

BEGIN_WSI_SERIALIZATION_OBJECT(FPMessageHeader)
CONTAINS_FLAT_MEMBER(_length, F1)
CONTAINS_FLAT_MEMBER(_mid, F2)
CONTAINS_FLAT_MEMBER(_spindle, F3)
CONTAINS_FLAT_MEMBER(_revision, F4)
CONTAINS_FLAT_MEMBER(_noack, F5)
CONTAINS_FLAT_MEMBER(_reserved, F6)
END_WSI_SERIALIZATION_OBJECT()



struct FPMessageStartCommunication: FPMessageHeader {
	FPMessageStartCommunication(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol): FPMessageHeader(spindle, 1, 0, fepheader_is_open_protocol) {
		_mid = 1;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageStartCommunication)
SET_OBJECT_IDENTIFICATION(M001)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageStartCommunication)



struct FPMessageStartAcknowledge: FPMessageHeader {
	int _cell_id;
	int _channel_id;
	std::string _controller_name;
	std::string _supplier_code;
	std::string _protocol_version;
	std::string _software_version_1;
	std::string _software_version_2;

	FPMessageStartAcknowledge() {
		_cell_id = 0;
		_channel_id = 0;
		if(!_g_fepheader_is_open_protocol) {
			_revision = 1;
		}
		_mid = 2;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageStartAcknowledge)
SET_OBJECT_IDENTIFICATION(M002)
CONTAINS_FLAT_MEMBER(_cell_id, F7)
CONTAINS_FLAT_MEMBER(_channel_id, F8)
CONTAINS_FLAT_MEMBER(_controller_name, F9)
CONTAINS_FLAT_MEMBER(_supplier_code, F10)
CONTAINS_FLAT_MEMBER(_protocol_version, F11)
CONTAINS_FLAT_MEMBER(_software_version_1, F12)
CONTAINS_FLAT_MEMBER(_software_version_2, F13)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageStartAcknowledge)





struct FPMessageStopCommunication: FPMessageHeader {
	FPMessageStopCommunication(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, 1, 0, fepheader_is_open_protocol) {
		_mid = 3;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageStopCommunication)
SET_OBJECT_IDENTIFICATION(M003)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageStopCommunication)



struct FPMessageError: FPMessageHeader {
	int _error_mid;
	int _error;
	FPMessageError(int spindle = 0, int err_mid = 0, int error = 0): FPMessageHeader(spindle), _error(error), _error_mid(err_mid) {
		_mid = 4;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageError)
SET_OBJECT_IDENTIFICATION(M004)
CONTAINS_FLAT_MEMBER(_error_mid, F7)
CONTAINS_FLAT_MEMBER(_error, F8)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageError)






struct FPMessageCommandAccepted: FPMessageHeader {
	int _cmd_mid;
	FPMessageCommandAccepted(int cmd_mid = 0): _cmd_mid(cmd_mid) {
		_mid = 5;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageCommandAccepted)
SET_OBJECT_IDENTIFICATION(M005)
CONTAINS_FLAT_MEMBER(_cmd_mid, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageCommandAccepted)



struct FPMessageRequestData: FPMessageHeader {
	int _requested_mid = 0; 
	int _wanted_revision = 0; 
	int _extra_data_length = 0; 
	std::string _extra_data; 
	FPMessageRequestData() : FPMessageHeader() {
		_mid = 6;
	}
	FPMessageRequestData(int mid, int rev, int pset) : FPMessageHeader() {
		_mid = 6;
		_requested_mid = mid; 
		_wanted_revision = rev; 
		_extra_data.resize(7); 
		sprintf(&_extra_data[0], "%04d001", pset); 
		_extra_data_length = _extra_data.size(); 
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageRequestData)
SET_OBJECT_IDENTIFICATION(M006)
CONTAINS_FLAT_MEMBER(_requested_mid, F7)
CONTAINS_FLAT_MEMBER(_wanted_revision, F8)
CONTAINS_FLAT_MEMBER(_extra_data_length, F9)
CONTAINS_FLAT_MEMBER(_extra_data, F10)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageRequestData)



struct FPMessageSubscribeData : FPMessageHeader {
	int _requested_mid = 0;
	int _wanted_revision = 0;
	int _extra_data_length = 0;
	std::string _extra_data;
	FPMessageSubscribeData() : FPMessageHeader() {
		_mid = 8;
	}
	FPMessageSubscribeData(int mid, int spindleNumber, int rev, const std::string& extra_data = "") : FPMessageHeader(spindleNumber) {
		_mid = 8;
		_requested_mid = mid;
		_wanted_revision = rev;
		_extra_data = extra_data;
		_extra_data_length = _extra_data.size();
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageSubscribeData)
SET_OBJECT_IDENTIFICATION(M008)
CONTAINS_FLAT_MEMBER(_requested_mid, SMID)
CONTAINS_FLAT_MEMBER(_wanted_revision, SREV)
CONTAINS_FLAT_MEMBER(_extra_data_length, EXLEN)
CONTAINS_FLAT_MEMBER(_extra_data, EXDATA)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageSubscribeData)



struct FPMessageParameterSetsUploadRequest: FPMessageHeader{
	FPMessageParameterSetsUploadRequest(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 10;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageParameterSetsUploadRequest)
SET_OBJECT_IDENTIFICATION(M010)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageParameterSetsUploadRequest)



struct FPMessageParameterSetsUploadResponse: FPMessageHeader {
	int _number; 
	std::string _parameter_sets; 
	FPMessageParameterSetsUploadResponse(int spindle = 0) : FPMessageHeader(spindle) {
		_mid = 11;
		_number = 0; 
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageParameterSetsUploadResponse)
SET_OBJECT_IDENTIFICATION(M011)
CONTAINS_FLAT_MEMBER(_number, F7)
CONTAINS_FLAT_MEMBER(_parameter_sets, F8)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageParameterSetsUploadResponse)


struct FPMessageApplicationParameterUpload : FPMessageHeader {
	int _app_number;
	FPMessageApplicationParameterUpload() : FPMessageHeader() {
		_mid = 12;
		_app_number = 1;
	}
	FPMessageApplicationParameterUpload(int mid, int spindle, int revision, int app_number) : FPMessageHeader(spindle, revision) {
		_mid = 12;
		_app_number = app_number;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageApplicationParameterUpload)
SET_OBJECT_IDENTIFICATION(M012)
CONTAINS_FLAT_MEMBER(_app_number, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationParameterUpload)


struct FPMessageApplicationParameterUploadResponse : FPMessageHeader {
	std::string _xml_document_data;

	FPMessageApplicationParameterUploadResponse(int spindle = 0, int revision = 4) : FPMessageHeader(spindle, revision) {
		_mid = 13;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageApplicationParameterUploadResponse)
SET_OBJECT_IDENTIFICATION(M013R04)
CONTAINS_FLAT_MEMBER(_xml_document_data, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationParameterUploadResponse)


struct FPMessageSelectPSet: FPMessageHeader {
	int _PSet = 0;
	FPMessageSelectPSet() {
		_mid = 18;
	}
	FPMessageSelectPSet(int spindleNumber, int pset) : FPMessageHeader(spindleNumber) {
		_PSet = pset;
		_mid = 18;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageSelectPSet)
SET_OBJECT_IDENTIFICATION(M018)
CONTAINS_FLAT_MEMBER(_PSet, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageSelectPSet)

struct FPMessageLockAtBatchDoneSubscribe : FPMessageHeader {
	FPMessageLockAtBatchDoneSubscribe(int spindle = 0, int revision = 1) : FPMessageHeader(spindle, (_g_fepheader_is_open_protocol ? revision : 1)) {
		_mid = 21;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLockAtBatchDoneSubscribe)
SET_OBJECT_IDENTIFICATION(M021)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLockAtBatchDoneSubscribe)


struct FPMessageApplicationParameterDownload : FPMessageHeader {
	int _app_number;
	std::string _xml_document_data;
	FPMessageApplicationParameterDownload(int mid = 25, int spindleNumber = 0, int rev = 1, int app_number = 1, const std::string& xml_document_data = "") : FPMessageHeader(spindleNumber) {
		_mid = 25;
		_app_number = app_number;
		_xml_document_data = xml_document_data;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageApplicationParameterDownload)
SET_OBJECT_IDENTIFICATION(M025)
CONTAINS_FLAT_MEMBER(_app_number, F7)
CONTAINS_FLAT_MEMBER(_xml_document_data, F8)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationParameterDownload)


struct FPMessageToolDataRequest: FPMessageHeader {
	FPMessageToolDataRequest(int spindle = 0, int revision = 3): FPMessageHeader(spindle, revision) {
		_mid = 40;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageToolDataRequest)
SET_OBJECT_IDENTIFICATION(M040)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageToolDataRequest)




struct FPMessageToolDataResponse: FPMessageHeader {
	std::string _tool_serialnumber;
	int _total_cycles;
	std::string _calibration_date;
	std::string _controller_serialnumber;
	int _calvalue100;
	std::string _lastservice_date;
	int _cycles_sinceservice;
	int _tool_type;
	int _motor_size;
	int _openend_data;
	std::string _software_version;

	int _tool_max_torque; 
	int _gear_ratio; 
	int _tool_full_speed; 
	int _primary_tool; 
	std::string _tool_model; 

	FPMessageToolDataResponse(int spindle = 0): FPMessageHeader(spindle, 2) {
		_mid = 41;
	}
};


BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageToolDataResponse)
SET_OBJECT_IDENTIFICATION(M041)
CONTAINS_FLAT_MEMBER(_tool_serialnumber, F7)
CONTAINS_FLAT_MEMBER(_total_cycles, F8)
CONTAINS_FLAT_MEMBER(_calibration_date, F9)
CONTAINS_FLAT_MEMBER(_controller_serialnumber, F10)
CONTAINS_FLAT_MEMBER(_calvalue100, F11)
CONTAINS_FLAT_MEMBER(_lastservice_date, F12)
CONTAINS_FLAT_MEMBER(_cycles_sinceservice, F13)
CONTAINS_FLAT_MEMBER(_tool_type, F14)
CONTAINS_FLAT_MEMBER(_motor_size, F15)
CONTAINS_FLAT_MEMBER(_openend_data, F16)
CONTAINS_FLAT_MEMBER(_software_version, F17)
CONTAINS_FLAT_MEMBER(_tool_max_torque, F18)
CONTAINS_FLAT_MEMBER(_gear_ratio, F19)
CONTAINS_FLAT_MEMBER(_tool_full_speed, F20)
CONTAINS_FLAT_MEMBER(_primary_tool, F21)
CONTAINS_FLAT_MEMBER(_tool_model, F22)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageToolDataResponse)





struct FPMessageDisableTool: FPMessageHeader {
	FPMessageDisableTool(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 42;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageDisableTool)
SET_OBJECT_IDENTIFICATION(M042)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDisableTool)





struct FPMessageEnableTool: FPMessageHeader {
	FPMessageEnableTool(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 43;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageEnableTool)
SET_OBJECT_IDENTIFICATION(M043)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageEnableTool)








struct FPMessageLastPowerFocusResultSubscribe: FPMessageHeader {
	FPMessageLastPowerFocusResultSubscribe(int spindle = 0, int revision = 998, int noack = 1): FPMessageHeader(spindle, (_g_fepheader_is_open_protocol? revision: 1), noack) {
		_mid = 60;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerFocusResultSubscribe)
SET_OBJECT_IDENTIFICATION(M060)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultSubscribe)



struct FPMessageLastPowerFocusResultData: FPMessageHeader {
	int _CellID; 
	int _ChannelID;
	std::string _TorqueControllerName;
	std::string _VINNumber; 
	std::string _JobID;
	int _ParameterSetNumber;
	int _BatchSize; 
	int _BatchCounter; 
	int _TighteningStatus; 
	int _TorqueStatus; 
	int _AngleStatus; 
	int _TorqueMinLimit; 
	int _TorqueMaxLimit;
	int _TorqueFinaltarget; 
	int _Torque; 
	int _AngleMin;
	int _AngleMax;
	int _FinalAngleTarget; 
	int _Angle; 
	std::string _Timestamp;
	std::string _DateTimeOfLastChange;
	int _BatchStatus; 
	int _TighteningID;

	FPMessageLastPowerFocusResultData(int spindle = 0, int revision = 1, int noack = 1): FPMessageHeader(spindle, revision, noack) {
		_mid = 61;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerFocusResultData)
SET_OBJECT_IDENTIFICATION(M061)
CONTAINS_FLAT_MEMBER(_CellID, 01)
CONTAINS_FLAT_MEMBER(_ChannelID, 02)
CONTAINS_FLAT_MEMBER(_TorqueControllerName, 03)
CONTAINS_FLAT_MEMBER(_VINNumber, 04)
CONTAINS_FLAT_MEMBER(_JobID, 05)
CONTAINS_FLAT_MEMBER(_ParameterSetNumber, 06)
CONTAINS_FLAT_MEMBER(_BatchSize, 07)
CONTAINS_FLAT_MEMBER(_BatchCounter, 08)
CONTAINS_FLAT_MEMBER(_TighteningStatus, 09)
CONTAINS_FLAT_MEMBER(_TorqueStatus, 10)
CONTAINS_FLAT_MEMBER(_AngleStatus, 11)
CONTAINS_FLAT_MEMBER(_TorqueMinLimit, 12)
CONTAINS_FLAT_MEMBER(_TorqueMaxLimit, 13)
CONTAINS_FLAT_MEMBER(_TorqueFinaltarget, 14)
CONTAINS_FLAT_MEMBER(_Torque, 15)
CONTAINS_FLAT_MEMBER(_AngleMin, 16)
CONTAINS_FLAT_MEMBER(_AngleMax, 17)
CONTAINS_FLAT_MEMBER(_FinalAngleTarget, 18)
CONTAINS_FLAT_MEMBER(_Angle, 19)
CONTAINS_FLAT_MEMBER(_Timestamp, 20)
CONTAINS_FLAT_MEMBER(_DateTimeOfLastChange, 21)
CONTAINS_FLAT_MEMBER(_BatchStatus, 22)
CONTAINS_FLAT_MEMBER(_TighteningID, 23)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData)


struct FPMessageLastPowerFocusResultData02: FPMessageLastPowerFocusResultData {
	//int _CellID;
	//int _ChannelID;
	//std::string _TorqueControllerName;
	//std::string _VINNumber;
	//std::string _JobID;
	//int _ParameterSetNumber;

	int _Strategy; //Rev.2
	int _StrategyOptions; //Rev.2 

	//int _BatchSize;
	//int _BatchCounter;
	//int _TighteningStatus;

	//int _BatchStatus; 

	//int _TorqueStatus;
	//int _AngleStatus;

	int _RundownAngleStatus; //Rev.2 
	int _CurrentMonitoringStatus; //Rev.2 
	int _SelftapStatus; //Rev.2 
	int _PrevailTorqueMonitoringStatus; //Rev.2 
	int _PrevailTorqueCompensateStatus; //Rev.2
	int _TighteningErrorStatus; //Rev.2 

	//int _TorqueMinLimit;
	//int _TorqueMaxLimit;
	//int _TorqueFinaltarget;
	//int _Torque;
	//int _AngleMin;
	//int _AngleMax;
	//int _FinalAngleTarget;
	//int _Angle;

	int _RundownAngleMin; //Rev.2 
	int _RundownAngleMax; //Rev.2 
	int _RundownAngle; //Rev.2  
	int _CurrentMonitoringMin; //Rev.2 
	int _CurrentMonitoringMax; //Rev.2 
	int _CurrentMonitoringValue; //Rev.2 
	int _SelftapMin; //Rev.2  
	int _SelftapMax; //Rev.2 
	int _SelftapTorque; //Rev.2  
	int _PrevailTorqueMonitoringMin; //Rev.2 
	int _PrevailTorqueMonitoringMax; //Rev.2 
	int _PrevailTorque; //Rev.2 
						//int _TighteningID;   
	int _JobSequenceNumber; //Rev.2  
	int _SyncTighteningID; //Rev.2 
	std::string _ToolSerialNumber; //Rev.2 

	//std::string _Timestamp; 
	//std::string _DateTimeOfLastChange; 

	FPMessageLastPowerFocusResultData02(int spindle = 0, int revision = 2) : FPMessageLastPowerFocusResultData(spindle, revision, 1) {
		_mid = 61;
	}
};




BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerFocusResultData02)
SET_OBJECT_IDENTIFICATION(M06102)
CONTAINS_FLAT_MEMBER(_CellID, 01)
CONTAINS_FLAT_MEMBER(_ChannelID, 02)
CONTAINS_FLAT_MEMBER(_TorqueControllerName, 03)
CONTAINS_FLAT_MEMBER(_VINNumber, 04)
CONTAINS_FLAT_MEMBER(_JobID, 05)

CONTAINS_FLAT_MEMBER(_ParameterSetNumber, 06)

CONTAINS_FLAT_MEMBER(_Strategy, 07) //Rev.2
CONTAINS_FLAT_MEMBER(_StrategyOptions, 08) //Rev.2 

CONTAINS_FLAT_MEMBER(_BatchSize, 09)
CONTAINS_FLAT_MEMBER(_BatchCounter, 10)
CONTAINS_FLAT_MEMBER(_TighteningStatus, 11)

CONTAINS_FLAT_MEMBER(_BatchStatus, 12)

CONTAINS_FLAT_MEMBER(_TorqueStatus, 13)
CONTAINS_FLAT_MEMBER(_AngleStatus, 14)

CONTAINS_FLAT_MEMBER(_RundownAngleStatus, 15) //Rev.2 
CONTAINS_FLAT_MEMBER(_CurrentMonitoringStatus, 16) //Rev.2 
CONTAINS_FLAT_MEMBER(_SelftapStatus, 17) //Rev.2 
CONTAINS_FLAT_MEMBER(_PrevailTorqueMonitoringStatus, 18) //Rev.2 
CONTAINS_FLAT_MEMBER(_PrevailTorqueCompensateStatus, 19) //Rev.2
CONTAINS_FLAT_MEMBER(_TighteningErrorStatus, 20) //Rev.2 

CONTAINS_FLAT_MEMBER(_TorqueMinLimit, 21)
CONTAINS_FLAT_MEMBER(_TorqueMaxLimit, 22)
CONTAINS_FLAT_MEMBER(_TorqueFinaltarget, 23)
CONTAINS_FLAT_MEMBER(_Torque, 24)
CONTAINS_FLAT_MEMBER(_AngleMin, 25)
CONTAINS_FLAT_MEMBER(_AngleMax, 26)
CONTAINS_FLAT_MEMBER(_FinalAngleTarget, 27)
CONTAINS_FLAT_MEMBER(_Angle, 28)

CONTAINS_FLAT_MEMBER(_RundownAngleMin, 29) //Rev.2 
CONTAINS_FLAT_MEMBER(_RundownAngleMax, 30) //Rev.2 
CONTAINS_FLAT_MEMBER(_RundownAngle, 31) //Rev.2  
CONTAINS_FLAT_MEMBER(_CurrentMonitoringMin, 32) //Rev.2 
CONTAINS_FLAT_MEMBER(_CurrentMonitoringMax, 33) //Rev.2 
CONTAINS_FLAT_MEMBER(_CurrentMonitoringValue, 34) //Rev.2 
CONTAINS_FLAT_MEMBER(_SelftapMin, 35) //Rev.2  
CONTAINS_FLAT_MEMBER(_SelftapMax, 36) //Rev.2 
CONTAINS_FLAT_MEMBER(_SelftapTorque, 37) //Rev.2  
CONTAINS_FLAT_MEMBER(_PrevailTorqueMonitoringMin, 38) //Rev.2 
CONTAINS_FLAT_MEMBER(_PrevailTorqueMonitoringMax, 39) //Rev.2 
CONTAINS_FLAT_MEMBER(_PrevailTorque, 40) //Rev.2 
CONTAINS_FLAT_MEMBER(_TighteningID, 41)
CONTAINS_FLAT_MEMBER(_JobSequenceNumber, 42) //Rev.2  
CONTAINS_FLAT_MEMBER(_SyncTighteningID, 43) //Rev.2 
CONTAINS_FLAT_MEMBER(_ToolSerialNumber, 44) //Rev.2 

CONTAINS_FLAT_MEMBER(_Timestamp, 45)
CONTAINS_FLAT_MEMBER(_DateTimeOfLastChange, 46)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData02)








struct FPMessageLastPowerFocusResultData03: FPMessageLastPowerFocusResultData02 {

	std::string _ParameterSetName; //Rev.3
	int _TorqueValuesUnit; //Rev.3
	int _ResultType; //Rev.3

	FPMessageLastPowerFocusResultData03(int spindle = 0, int revision = 3) : FPMessageLastPowerFocusResultData02(spindle, revision) {
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData02, FPMessageLastPowerFocusResultData03)
SET_OBJECT_IDENTIFICATION(M061R03)

CONTAINS_FLAT_MEMBER(_ParameterSetName, 47) //Rev.3
CONTAINS_FLAT_MEMBER(_TorqueValuesUnit, 48) //Rev.3
CONTAINS_FLAT_MEMBER(_ResultType, 49) //Rev.3

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData03)








struct FPMessageLastPowerFocusResultData04: FPMessageLastPowerFocusResultData03 {
	std::string _IdentifierResultPart2; //Rev.4
	std::string _IdentifierResultPart3; //Rev.4
	std::string _IdentifierResultPart4; //Rev.4

	FPMessageLastPowerFocusResultData04(int spindle = 0, int revision = 4) : FPMessageLastPowerFocusResultData03(spindle, _g_fepheader_is_open_protocol ? revision : 3) {
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData03, FPMessageLastPowerFocusResultData04)
SET_OBJECT_IDENTIFICATION(M061R04)

CONTAINS_FLAT_MEMBER(_IdentifierResultPart2, 50) //Rev.4
CONTAINS_FLAT_MEMBER(_IdentifierResultPart3, 51) //Rev.4
CONTAINS_FLAT_MEMBER(_IdentifierResultPart4, 52) //Rev.4

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData04)









struct FPMessageLastPowerFocusResultData05: FPMessageLastPowerFocusResultData04 {

	std::string _CustomerTighteningError; //Rev.5

	FPMessageLastPowerFocusResultData05(int spindle = 0, int revision = 5) : FPMessageLastPowerFocusResultData04(spindle, _g_fepheader_is_open_protocol ? revision : 3) {
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData04, FPMessageLastPowerFocusResultData05)
SET_OBJECT_IDENTIFICATION(M061R05)

CONTAINS_FLAT_MEMBER(_CustomerTighteningError, 53) //Rev.5

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData05)








struct FPMessageLastPowerFocusResultData06: FPMessageLastPowerFocusResultData05 {

	int _PrevailTorqueCompensateValue; //Rev.6
	int _TighteningErrorStatus2; //Rev.6

	FPMessageLastPowerFocusResultData06(int spindle = 0, int revision = 6) : FPMessageLastPowerFocusResultData05(spindle, _g_fepheader_is_open_protocol ? revision : 3) {
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData05, FPMessageLastPowerFocusResultData06)
SET_OBJECT_IDENTIFICATION(M061R06)

CONTAINS_FLAT_MEMBER(_PrevailTorqueCompensateValue, 54) //Rev.6
CONTAINS_FLAT_MEMBER(_TighteningErrorStatus2, 55) //Rev.6

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData06)






struct FPPowerFocusStageResult {
	int _TorqueValue; 
	int _AngleValue; 
	FPPowerFocusStageResult(): _TorqueValue(0), _AngleValue(0) {
	}
};


struct FPMessageLastPowerFocusResultData998: FPMessageLastPowerFocusResultData06 {

	int _NumberOfStagesInMultistage; //Rev.998
	int _NumberOfStageResults; //Rev.998

	std::string _StageResults; //Rev.998
	std::vector<FPPowerFocusStageResult> _StageResultsObj;

	int _resultSequenceNumber; // from control structure; for ToolsNet

	static size_t ParseStringOfStageResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerFocusStageResult>& parsed_objects/*out*/);

	FPMessageLastPowerFocusResultData998(int spindle = 0, int revision = 998): FPMessageLastPowerFocusResultData06(spindle, _g_fepheader_is_open_protocol? revision: 3) {
		_resultSequenceNumber = 0; 
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData06, FPMessageLastPowerFocusResultData998)
SET_OBJECT_IDENTIFICATION(M061R998)

CONTAINS_FLAT_MEMBER(_NumberOfStagesInMultistage, 56) //Rev.998
CONTAINS_FLAT_MEMBER(_NumberOfStageResults, 57) //Rev.998
CONTAINS_FLAT_MEMBER(_StageResults, 58) //Rev.998
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultData998)





struct FPMessageLastPowerFocusResultAcknowledge: FPMessageHeader {
	FPMessageLastPowerFocusResultAcknowledge(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 62;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerFocusResultAcknowledge)
SET_OBJECT_IDENTIFICATION(M062)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultAcknowledge)






struct FPMessageLastPowerFocusResultUnSubscribe: FPMessageHeader {
	FPMessageLastPowerFocusResultUnSubscribe(int spindle = 0, int revision = 998, int noack = 1) : FPMessageHeader(spindle, (_g_fepheader_is_open_protocol ? revision : 1), noack) {
		_mid = 63;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerFocusResultUnSubscribe)
SET_OBJECT_IDENTIFICATION(M063)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerFocusResultUnSubscribe)







struct FPMessageOldPowerFocusResultUploadRequest: FPMessageHeader {
	DWORD _TighteningID;
	FPMessageOldPowerFocusResultUploadRequest(int spindle = 0, int revision = 6, int tighteningID = 0): FPMessageHeader(spindle, revision), _TighteningID(tighteningID) {
		_mid = 64;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageOldPowerFocusResultUploadRequest)
SET_OBJECT_IDENTIFICATION(M064)
CONTAINS_FLAT_MEMBER(_TighteningID, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageOldPowerFocusResultUploadRequest)




struct FPMessageOldPowerFocusResultRev1: FPMessageHeader {
	int _TighteningID;
	std::string _VINNumber;
	int _ParameterSetID;
	int _BatchCounter;
	int _TighteningStatus;
	int _TorqueStatus;
	int _AngleStatus;
	int _Torque;
	int _Angle;
	std::string _Timestamp;
	int _BatchStatus;

	FPMessageOldPowerFocusResultRev1(int spindle = 0, int revision = 1): FPMessageHeader(spindle, revision) {
		_mid = 65;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageOldPowerFocusResultRev1)
SET_OBJECT_IDENTIFICATION(M065)
CONTAINS_FLAT_MEMBER(_TighteningID, 01)
CONTAINS_FLAT_MEMBER(_VINNumber, 02)
CONTAINS_FLAT_MEMBER(_ParameterSetID, 04)
CONTAINS_FLAT_MEMBER(_BatchCounter, 08)
CONTAINS_FLAT_MEMBER(_TighteningStatus, 09)
CONTAINS_FLAT_MEMBER(_TorqueStatus, 11)
CONTAINS_FLAT_MEMBER(_AngleStatus, 12)
CONTAINS_FLAT_MEMBER(_Torque, 19)
CONTAINS_FLAT_MEMBER(_Angle, 20)
CONTAINS_FLAT_MEMBER(_Timestamp, 28)
CONTAINS_FLAT_MEMBER(_BatchStatus, 10)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageOldPowerFocusResultRev1)




struct FPMessageOldPowerFocusResultRev6: FPMessageOldPowerFocusResultRev1 {
	//int _TighteningID; 
	//std::string _VINNumber;
	int _JobID; 
	//int _ParameterSetID; 
	int _Strategy; 
	std::string _StrategyOptions;
	int _BatchSize;
	//int _BatchCounter;
	//int _TighteningStatus;
	//int _BatchStatus; 
	//int _TorqueStatus;
	//int _AngleStatus;
	int _RundownAngleStatus; 
	int _CurrentMonitoringStatus; 
	int _SelftapStatus; 
	int _PrevailTorqueMonitoringStatus; 
	int _PrevailTorqueCompensateStatus; 
	int _TighteningErrorStatus; 
	//int _Torque;
	//int _Angle;
	int _RundownAngle; 
	int _CurrentMonitoringValue; 
	int _SelftapTorque; 
	int _PrevailTorque; 

	int _JobSequenceNumber; 
	int _SyncTighteningID; 
	std::string _ToolSerialNumber; 
	//std::string _Timestamp;

	int _TorqueValuesUnit; 
	int _ResultType; 

	std::string _IdentifierResultPart2; 
	std::string _IdentifierResultPart3; 
	std::string _IdentifierResultPart4; 

	std::string _CustomerTighteningError; 

	int _PrevailTorqueCompensateValue; 
	int _TighteningErrorStatus2; 

	FPMessageOldPowerFocusResultRev6(int spindle = 0, int revision = 6): FPMessageOldPowerFocusResultRev1(spindle, revision) {
		_mid = 65;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageOldPowerFocusResultRev1, FPMessageOldPowerFocusResultRev6)
SET_OBJECT_IDENTIFICATION(M065R6)
CONTAINS_FLAT_MEMBER(_TighteningID, 01)
CONTAINS_FLAT_MEMBER(_VINNumber, 02)
CONTAINS_FLAT_MEMBER(_JobID, 03)
CONTAINS_FLAT_MEMBER(_ParameterSetID, 04)
CONTAINS_FLAT_MEMBER(_Strategy, 05)
CONTAINS_FLAT_MEMBER(_StrategyOptions, 06)
CONTAINS_FLAT_MEMBER(_BatchSize, 07)
CONTAINS_FLAT_MEMBER(_BatchCounter, 08)
CONTAINS_FLAT_MEMBER(_TighteningStatus, 09)
CONTAINS_FLAT_MEMBER(_BatchStatus, 10)
CONTAINS_FLAT_MEMBER(_TorqueStatus, 11)
CONTAINS_FLAT_MEMBER(_AngleStatus, 12)
CONTAINS_FLAT_MEMBER(_RundownAngleStatus, 13)
CONTAINS_FLAT_MEMBER(_CurrentMonitoringStatus, 14)
CONTAINS_FLAT_MEMBER(_SelftapStatus, 15)
CONTAINS_FLAT_MEMBER(_PrevailTorqueMonitoringStatus, 16)
CONTAINS_FLAT_MEMBER(_PrevailTorqueCompensateStatus, 17)
CONTAINS_FLAT_MEMBER(_TighteningErrorStatus, 18)
CONTAINS_FLAT_MEMBER(_Torque, 19)
CONTAINS_FLAT_MEMBER(_Angle, 20)
CONTAINS_FLAT_MEMBER(_RundownAngle, 21)
CONTAINS_FLAT_MEMBER(_CurrentMonitoringValue, 22)
CONTAINS_FLAT_MEMBER(_SelftapTorque, 23)
CONTAINS_FLAT_MEMBER(_PrevailTorque, 24)
CONTAINS_FLAT_MEMBER(_JobSequenceNumber, 25)
CONTAINS_FLAT_MEMBER(_SyncTighteningID, 26)
CONTAINS_FLAT_MEMBER(_ToolSerialNumber, 27)
CONTAINS_FLAT_MEMBER(_Timestamp, 28)
CONTAINS_FLAT_MEMBER(_TorqueValuesUnit, 48)
CONTAINS_FLAT_MEMBER(_ResultType, 49)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart2, 50)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart3, 51)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart4, 52)
CONTAINS_FLAT_MEMBER(_CustomerTighteningError, 53)
CONTAINS_FLAT_MEMBER(_PrevailTorqueCompensateValue, 54)
CONTAINS_FLAT_MEMBER(_TighteningErrorStatus2, 55)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageOldPowerFocusResultRev6)






struct FPMessageMID051 : FPMessageHeader {
	FPMessageMID051(int spindle = 0) : FPMessageHeader(spindle) {
		_mid = 51;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID051)
SET_OBJECT_IDENTIFICATION(M051)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID051)


struct FPMessageMID052 : FPMessageHeader {
	FPMessageMID052(int spindle = 0, int revision = 1, int noack = 0, int station = 0) :
		FPMessageHeader(spindle, revision, noack, _g_fepheader_is_open_protocol, station) {
		_mid = 52;
	}
	std::string _VINnumber; 
	std::string _IdentifierResultPart2;
	std::string _IdentifierResultPart3;
	std::string _IdentifierResultPart4;
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID052)
SET_OBJECT_IDENTIFICATION(M052)
CONTAINS_FLAT_MEMBER(_VINnumber, F7)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart2, F8)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart3, F9)
CONTAINS_FLAT_MEMBER(_IdentifierResultPart4, F10)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID052)


struct FPMessageMID053 : FPMessageHeader {
	FPMessageMID053(int spindle = 0, int revision = 0, int noack = 0, int station = 0) :
		FPMessageHeader(spindle, revision, noack, _g_fepheader_is_open_protocol, station) {
		_mid = 53;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID053)
SET_OBJECT_IDENTIFICATION(M053)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID053)


struct FPMessageMID054 : FPMessageHeader {
	FPMessageMID054(int spindle = 0) : FPMessageHeader(spindle) {
		_mid = 54;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID054)
SET_OBJECT_IDENTIFICATION(M054)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID054)









struct FPMessageMID070 : FPMessageHeader {
	FPMessageMID070(int spindle = 0) : FPMessageHeader(spindle) {
		_mid = 70;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID070)
SET_OBJECT_IDENTIFICATION(M070)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID070)


struct FPMessageApplicationAlarm : FPMessageHeader {
	FPMessageApplicationAlarm(int spindle = 0) : FPMessageHeader(spindle, 0) { // incoming object is checked to have rev > 0.
		_mid = 71;
	}
	std::string _errorCode; 
	int _controllerReadyStatus = 0; 
	int _toolReadyStatus = 0;
	std::string _time;
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageApplicationAlarm)
SET_OBJECT_IDENTIFICATION(M071)
CONTAINS_FLAT_MEMBER(_errorCode, 01)
CONTAINS_FLAT_MEMBER(_controllerReadyStatus, 02)
CONTAINS_FLAT_MEMBER(_toolReadyStatus, 03)
CONTAINS_FLAT_MEMBER(_time, 04)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationAlarm)

struct FPMessageMID072 : FPMessageHeader {
	FPMessageMID072(int spindle = 0, int revision = 0, int noack = 0, int station = 0) :
		FPMessageHeader(spindle, revision, noack, _g_fepheader_is_open_protocol, station) {
		_mid = 72;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID072)
SET_OBJECT_IDENTIFICATION(M072)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID072)


struct FPMessageMID073 : FPMessageHeader {
	FPMessageMID073(int spindle = 0) : FPMessageHeader(spindle) {
		_mid = 73;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID073)
SET_OBJECT_IDENTIFICATION(M073)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID073)


struct FPMessageApplicationAlarmAcknowledged : FPMessageHeader {
	FPMessageApplicationAlarmAcknowledged(int spindle = 0) : FPMessageHeader(spindle, 0) { // incoming object is checked to have rev > 0.
		_mid = 74;
	}
	std::string _errorCode;
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageApplicationAlarmAcknowledged)
SET_OBJECT_IDENTIFICATION(M074)
CONTAINS_FLAT_MEMBER(_errorCode, 01)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationAlarmAcknowledged)



struct FPMessageMID075 : FPMessageHeader {
	FPMessageMID075(int spindle = 0, int revision = 0, int noack = 0, int station = 0) :
		FPMessageHeader(spindle, revision, noack, _g_fepheader_is_open_protocol, station) {
		_mid = 75;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID075)
SET_OBJECT_IDENTIFICATION(M075)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID075)






struct FPMessageApplicationAlarmStatus : FPMessageApplicationAlarm {
	FPMessageApplicationAlarmStatus(int spindle = 0) : FPMessageApplicationAlarm(spindle) {
		_mid = 76;
	}
	int _alarmIsActive = 0; 
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageApplicationAlarm, FPMessageApplicationAlarmStatus)
SET_OBJECT_IDENTIFICATION(M076)
CONTAINS_FLAT_MEMBER(_alarmIsActive, 01)
CONTAINS_FLAT_MEMBER(_errorCode, 02)
CONTAINS_FLAT_MEMBER(_controllerReadyStatus, 03)
CONTAINS_FLAT_MEMBER(_toolReadyStatus, 04)
CONTAINS_FLAT_MEMBER(_time, 05)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageApplicationAlarmStatus)


struct FPMessageMID077 : FPMessageHeader {
	FPMessageMID077(int spindle = 0, int revision = 1, int noack = 0, int station = 0) : 
		FPMessageHeader(spindle, revision, noack, _g_fepheader_is_open_protocol, station) {
		_mid = 77;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageMID077)
SET_OBJECT_IDENTIFICATION(M077)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageMID077)







struct FPMessageLastPowerMACSResultSubscribe: FPMessageHeader {
	__int64 _dataNoSystem;

	FPMessageLastPowerMACSResultSubscribe(int spindle = 0, int dataNoSystem = 0): FPMessageHeader(spindle, 2), _dataNoSystem(dataNoSystem) {
		_mid = 105;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerMACSResultSubscribe)
SET_OBJECT_IDENTIFICATION(M105)
CONTAINS_FLAT_MEMBER(_dataNoSystem, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerMACSResultSubscribe)






struct FPPowerMACSVariable {
	std::string _Name;
	std::string _Type;
	std::string _Value;

	unsigned int _ValueInt; 
	double _ValueFloat;

	FPPowerMACSVariable(): _ValueInt(0), _ValueFloat(0) {
	}
};

struct FPPowerMACSBoltVariable: FPPowerMACSVariable {
	bool _isvalid;
	FPPowerMACSBoltVariable(): _isvalid(false) {
	}
};

struct FPPowerMACSStepVariable: FPPowerMACSVariable {
	int _StepNumber;
	FPPowerMACSStepVariable(): _StepNumber(0) {
	}
};

struct FPPowerMACSSpecialStepVariable: FPPowerMACSStepVariable {
	bool _isvalid;
	FPPowerMACSSpecialStepVariable(): _isvalid(false) {
	}
};





struct FPPowerMACSSingleResult {
	int _OrdinalBoltNumber;
	int _SimpleBoltStatus;
	int _TorqueStatus;
	int _AngleStatus;
	double _BoltT;
	double _BoltA;
	double _BoltTHighLimit;
	double _BoltTLowLimit;
	double _BoltAHighLimit; 
	double _BoltALowLimit;

	FPPowerMACSSingleResult() {
	}
};

BEGIN_WSI_SERIALIZATION_OBJECT(FPPowerMACSSingleResult)
SET_OBJECT_IDENTIFICATION(13)
CONTAINS_FLAT_MEMBER(_OrdinalBoltNumber, 13)
CONTAINS_FLAT_MEMBER(_SimpleBoltStatus, 14)
CONTAINS_FLAT_MEMBER(_TorqueStatus, 15)
CONTAINS_FLAT_MEMBER(_AngleStatus, 16)
CONTAINS_FLAT_MEMBER(_BoltT, 17)
CONTAINS_FLAT_MEMBER(_BoltA, 18)
CONTAINS_FLAT_MEMBER(_BoltTHighLimit, 19)
CONTAINS_FLAT_MEMBER(_BoltTLowLimit, 20)
CONTAINS_FLAT_MEMBER(_BoltAHighLimit, 21)
CONTAINS_FLAT_MEMBER(_BoltALowLimit, 22)
END_WSI_SERIALIZATION_OBJECT()





struct FPMessageLastPowerMACSResultStationData: FPMessageHeader {
	int _TotalNoOfMessages; 
	int _MessageNumber; 
	__int64 _DataNoSystem;
	int _StationNo; 
	std::string _StationName;
	std::string _Time; 
	int _ModeNo; 
	std::string _ModeName;
	int _SimpleStatus;
	int _PMStatus;
	std::string _WpId;
	int _NumberOfBolts; 

	std::vector<FPPowerMACSSingleResult> _BoltResults; 

	std::string _SpecialValues; /*first 2 chars represent the number of special values*/
	std::vector<FPPowerMACSVariable> _SpecialValuesObj; /*to produce from _SpecialValues string*/

	FPMessageLastPowerMACSResultStationData(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 106;
	}

	// returns the number stored in first 2 bytes of input string.
	static size_t ParseStringOfSpecialValues(const char* begin/*in*/, const char* end/*in*/, size_t& number_of_values/*out*/, std::vector<FPPowerMACSVariable>& parsed_objects/*out*/);
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerMACSResultStationData)
SET_OBJECT_IDENTIFICATION(M106)
CONTAINS_FLAT_MEMBER(_TotalNoOfMessages, 01)
CONTAINS_FLAT_MEMBER(_MessageNumber, 02)
CONTAINS_FLAT_MEMBER(_DataNoSystem, 03)
CONTAINS_FLAT_MEMBER(_StationNo, 04)
CONTAINS_FLAT_MEMBER(_StationName, 05)
CONTAINS_FLAT_MEMBER(_Time, 06)
CONTAINS_FLAT_MEMBER(_ModeNo, 07)
CONTAINS_FLAT_MEMBER(_ModeName, 08)
CONTAINS_FLAT_MEMBER(_SimpleStatus, 09)
CONTAINS_FLAT_MEMBER(_PMStatus, 10)
CONTAINS_FLAT_MEMBER(_WpId, 11)
CONTAINS_FLAT_MEMBER(_NumberOfBolts, 12)
CONTAINS_FLAT_MEMBER(_SpecialValues, 23)
CONTAINS_OBJECT_MEMBER(_BoltResults, 13)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerMACSResultStationData)






struct FPMessageLastPowerMACSResultBoltData: FPMessageHeader {
	int _TotalNoOfMessages;
	int _MessageNumber;
	__int64 _DataNoSystem;
	int _StationNo;
	std::string _Time;
	int _BoltNumber;
	std::string _BoltName;
	std::string _ProgramName;
	int _PMstatus;
	std::string _Errors;
	std::string _CustomerErrorCode; 

	int _NumberOfBoltResults; 
	std::string _BoltResults; 

	int _NumberOfStepResults;
	int _AllStepDataSent; 
	std::string _StepResults;

	std::string _SpecialValues; /*first 2 chars represent the number of special values*/


	std::vector<FPPowerMACSBoltVariable> _BoltResultsObj;
	std::vector<FPPowerMACSStepVariable> _StepResultsObj;
	std::vector<FPPowerMACSSpecialStepVariable> _SpecialValuesObj;


	FPMessageLastPowerMACSResultBoltData(int spindle = 0): FPMessageHeader(spindle) {
		_mid = 106;
	}

	// returns the number of actually processed objects.
	static size_t ParseStringOfBoltResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerMACSBoltVariable>& parsed_objects/*out*/);

	// returns the number of actually processed objects.
	static size_t ParseStringOfStepResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerMACSStepVariable>& parsed_objects/*out*/);

	// returns the number stored in first 2 bytes of input string.
	static size_t ParseStringOfSpecialValues(const char* begin/*in*/, const char* end/*in*/, size_t& number_of_values/*out*/, std::vector<FPPowerMACSSpecialStepVariable>& parsed_objects/*out*/);
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerMACSResultBoltData)
SET_OBJECT_IDENTIFICATION(M107)
CONTAINS_FLAT_MEMBER(_TotalNoOfMessages, 01)
CONTAINS_FLAT_MEMBER(_MessageNumber, 02)
CONTAINS_FLAT_MEMBER(_DataNoSystem, 03)
CONTAINS_FLAT_MEMBER(_StationNo, 04)
CONTAINS_FLAT_MEMBER(_Time, 05)
CONTAINS_FLAT_MEMBER(_BoltNumber, 06)
CONTAINS_FLAT_MEMBER(_BoltName, 07)
CONTAINS_FLAT_MEMBER(_ProgramName, 08)
CONTAINS_FLAT_MEMBER(_PMstatus, 09)
CONTAINS_FLAT_MEMBER(_Errors, 10)
CONTAINS_FLAT_MEMBER(_CustomerErrorCode, 11)
CONTAINS_FLAT_MEMBER(_NumberOfBoltResults, 12)
CONTAINS_FLAT_MEMBER(_BoltResults, BoltResults)
CONTAINS_FLAT_MEMBER(_NumberOfStepResults, 13)
CONTAINS_FLAT_MEMBER(_AllStepDataSent, 14)
CONTAINS_FLAT_MEMBER(_StepResults, StepResults)
CONTAINS_FLAT_MEMBER(_SpecialValues, 15)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerMACSResultBoltData)





struct FPMessageLastPowerMACSResultAcknowledge: FPMessageHeader {
	int _BoltDataIsRequested;
	FPMessageLastPowerMACSResultAcknowledge(int boltDataIsRequested = 1): _BoltDataIsRequested(boltDataIsRequested) {
		_mid = 108;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageLastPowerMACSResultAcknowledge)
SET_OBJECT_IDENTIFICATION(M108)
CONTAINS_FLAT_MEMBER(_BoltDataIsRequested, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageLastPowerMACSResultAcknowledge)





struct FPMessageIdentificationData: FPMessageHeader {
	std::string _Identification;
	FPMessageIdentificationData() {
		_mid = 150;
	}
	FPMessageIdentificationData(const std::string& id) : FPMessageIdentificationData() {
		_Identification = id;
	}
	FPMessageIdentificationData(std::string&& id) : FPMessageIdentificationData() {
		_Identification.swap(id);
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageIdentificationData)
SET_OBJECT_IDENTIFICATION(M150)
CONTAINS_FLAT_MEMBER(_Identification, F7)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageIdentificationData)





struct FPMessageKeepAlive: FPMessageHeader {
	FPMessageKeepAlive(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, 0, 0, fepheader_is_open_protocol) {
		_mid = 9999;
		_revision = 1; 
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageKeepAlive)
SET_OBJECT_IDENTIFICATION(M9999)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageKeepAlive)





struct FPMessageGeneric: FPMessageHeader {
	FPMessageGeneric(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, 0, 0, fepheader_is_open_protocol) {
		_mid = -1;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageGeneric)
SET_OBJECT_IDENTIFICATION(M0)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageGeneric)





struct FPMessageDSTRPhaseResult : FPMessageHeader {
	int _Spindlenumber; // 01, etc.
	int _Cyclenumber; // 001, 002, etc.
	int _Phasenumber; // 01, 02, etc.
	std::string _Phasename; //
	std::string _Methodname; //
	int _Mint ; // xxxxxx value * 100 min. torque (lower limit)
	int _Maxt ; // xxxxxx value * 100 max. torque (upper limit)
	int _MOt; // xxxxxx value * 100 torque safety limit
	int _MSa; // xxxxxx value * 100 angle threshold
	int _MAt; // xxxxxx value * 100 target torque
	int _MIt; // xxxxxx value * 100 measured torque
	int _Wmina; // xxxxxx value * 10 min. angle (lower limit)
	int _Wmaxa; // xxxxxx value * 10 max. angle (upper limit)
	int _WOa; // xxxxxx value * 10 safety angle
	int _WAa; // xxxxxx value * 10 target angle
	int _WIa; // xxxxxx value * 10 measured angle (phase)
	std::string _tmin; // Reserved
	std::string _tmax; // Reserved
	std::string _tA; // Reserved
	std::string _tI; // Reserved
	std::string _ns; // xxxxxx Speed in %
	std::string _1; // Reserved
	std::string _2; // Reserved
	std::string _3; // Reserved
	std::string _4; // Reserved
	std::string _5; // Reserved
	int _CurveIndex1; //
	int _CurveIndex2; //
	std::string _6; // Reserved
	std::string _7; // Reserved
	std::string _8; // Reserved
	std::string _9; // Reserved
	std::string _10; // Reserved
	std::string _11; // Reserved
	char _Report[10]; // status

	FPMessageDSTRPhaseResult(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, 0, 0, fepheader_is_open_protocol) {
		_mid = 7404;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageDSTRPhaseResult)
SET_OBJECT_IDENTIFICATION(M7404)
CONTAINS_FLAT_MEMBER(_Spindlenumber, 01)
CONTAINS_FLAT_MEMBER(_Cyclenumber, 02)
CONTAINS_FLAT_MEMBER(_Phasenumber, 03)
CONTAINS_FLAT_MEMBER(_Phasename, 04)
CONTAINS_FLAT_MEMBER(_Methodname, 05)
CONTAINS_FLAT_MEMBER(_Mint, 06)
CONTAINS_FLAT_MEMBER(_Maxt, 07)
CONTAINS_FLAT_MEMBER(_MOt, 08)
CONTAINS_FLAT_MEMBER(_MSa, 09)
CONTAINS_FLAT_MEMBER(_MAt, 10)
CONTAINS_FLAT_MEMBER(_MIt, 11)
CONTAINS_FLAT_MEMBER(_Wmina, 12)
CONTAINS_FLAT_MEMBER(_Wmaxa, 13)
CONTAINS_FLAT_MEMBER(_WOa, 14)
CONTAINS_FLAT_MEMBER(_WAa, 15)
CONTAINS_FLAT_MEMBER(_WIa, 16)
CONTAINS_FLAT_MEMBER(_tmin, 17)
CONTAINS_FLAT_MEMBER(_tmax, 18)
CONTAINS_FLAT_MEMBER(_tA, 19)
CONTAINS_FLAT_MEMBER(_tI, 20)
CONTAINS_FLAT_MEMBER(_ns, 21)
CONTAINS_FLAT_MEMBER(_1, 22)
CONTAINS_FLAT_MEMBER(_2, 23)
CONTAINS_FLAT_MEMBER(_3, 24)
CONTAINS_FLAT_MEMBER(_4, 25)
CONTAINS_FLAT_MEMBER(_5, 26)
CONTAINS_FLAT_MEMBER(_CurveIndex1, 27)
CONTAINS_FLAT_MEMBER(_CurveIndex2, 28)
CONTAINS_FLAT_MEMBER(_6, 29)
CONTAINS_FLAT_MEMBER(_7, 30)
CONTAINS_FLAT_MEMBER(_8, 31)
CONTAINS_FLAT_MEMBER(_9, 32)
CONTAINS_FLAT_MEMBER(_10, 33)
CONTAINS_FLAT_MEMBER(_11, 34)
CONTAINS_FLAT_MEMBER(_Report, 35)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDSTRPhaseResult)




struct FPMessageDSTRCycleResult : FPMessageHeader {
	int _Spindlenumber; // 01, etc.
	int _Cyclenumber; // 001, 002, etc.
	std::string _Vinnumber; //
	std::string _Timestamp; //
	std::string _Spindlename; 
	std::string _Spindleserialnumber; 
	int _Tooltotalcount; 
	int _Toolpartialcount; 
	int _Batchsize; 
	int _Batchcount; 

	FPMessageDSTRCycleResult(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, 0, 0, fepheader_is_open_protocol) {
		_mid = 7406;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageDSTRCycleResult)
SET_OBJECT_IDENTIFICATION(M7406)
CONTAINS_FLAT_MEMBER(_Spindlenumber, 01)
CONTAINS_FLAT_MEMBER(_Cyclenumber, 02)
CONTAINS_FLAT_MEMBER(_Vinnumber, 03)
CONTAINS_FLAT_MEMBER(_Timestamp, 04)
CONTAINS_FLAT_MEMBER(_Spindlename, 05)
CONTAINS_FLAT_MEMBER(_Spindleserialnumber, 06)
CONTAINS_FLAT_MEMBER(_Tooltotalcount, 07)
CONTAINS_FLAT_MEMBER(_Toolpartialcount, 08)
CONTAINS_FLAT_MEMBER(_Batchsize, 09)
CONTAINS_FLAT_MEMBER(_Batchcount, 10)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDSTRCycleResult)




struct FPMessageDSTRParametersRequest : FPMessageHeader {
	int _CyclePsetnumber; // Cycle/Pset number 3 ASCII digits. Max 999
	int _PhaseStepnumber; // Phase/Step number 2 ASCII digits. Max 99

	FPMessageDSTRParametersRequest(int spindle = 0, int CyclePsetnumber = 1, int PhaseStepnumber = 1, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : 
		FPMessageHeader(spindle, 0, 0, fepheader_is_open_protocol) {
		_mid = 7412;
		_CyclePsetnumber = CyclePsetnumber;
		_PhaseStepnumber = PhaseStepnumber; 
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageDSTRParametersRequest)
SET_OBJECT_IDENTIFICATION(M7412)
CONTAINS_FLAT_MEMBER(_CyclePsetnumber, 01)
CONTAINS_FLAT_MEMBER(_PhaseStepnumber, 02)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDSTRParametersRequest)








struct FPMessageDSTRParameterSetDataChange : FPMessageHeader {
	int _SpindleToolnumber = 0; //from 01 to 99
	int _CyclePsetnumber = 0; //001, 002, … to 250
	int _PhaseStepnumber = 0; //01, 02, … to 40
	std::string _PhaseSteptype;
	std::string _Tighteningstrategytype;
	int _Mintorque = 0; //Min. torque (value * 100)
	int _Maxtorque = 0; //Max. torque (value * 100)
	int _SafetyAborttorque = 0; //Safety/Abort torque (value * 100)
	int _Anglethreshold = 0; //Angle threshold (value * 100)
	int _Targettorque = 0; //Target torque (value * 100)
	int _0 = 0; //Reserved
	int _Minangle = 0; //Min. angle (value * 10)
	int _Maxangle = 0; //Max. angle (value * 10)
	int _SafetyAbortangle = 0; //Safety/Abort angle (value * 10)
	int _Targetangle = 0; //Target angle (value * 10)
	int _1 = 0; //Reserved
	int _2 = 0; //Reserved
	int _3 = 0; //Reserved
	int _Interphasetime = 0; //Interphase time/Post step delay (in milliseconds)
	int _4 = 0; //reserved
	int _Speed = 0; //Speed/Downshift speed in %
	int _Targettorquerate = 0; //Rev.2
	int _Angledelay = 0; //Rev.2
	int _NbrofsamplesforTorquerateCalc = 0; //Rev.2
	int _Gradienttroque = 0; //Rev.2
	int _Gradientangle = 0; //Rev.2
	int _CurveIndex1 = 0; //Curve index start of phase point
	int _CurveIndex2 = 0; //Curve index end of phase point
	int _10 = 0; //Reserved
	int _11 = 0; //Reserved
	int _12 = 0; //Reserved
	std::string _Rotationdirection;
	std::string _Rotationtype; //(CVIxII search sequence, Action on nok and Prevailing only)
	int _Rotationtimeangle = 0; //Time or angle depending on parameter 33
	int _Numberofrotations = 0; //search sequence number of rotations

	FPMessageDSTRParameterSetDataChange(int spindle = 0, int revision = 2, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageHeader(spindle, revision, 0, fepheader_is_open_protocol) {
		_mid = 7414;
	}
};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageDSTRParameterSetDataChange)
SET_OBJECT_IDENTIFICATION(M7414)
CONTAINS_FLAT_MEMBER(_SpindleToolnumber, 01)
CONTAINS_FLAT_MEMBER(_CyclePsetnumber, 02)
CONTAINS_FLAT_MEMBER(_PhaseStepnumber, 03)
CONTAINS_FLAT_MEMBER(_PhaseSteptype, 04)
CONTAINS_FLAT_MEMBER(_Tighteningstrategytype, 05)
CONTAINS_FLAT_MEMBER(_Mintorque, 06)
CONTAINS_FLAT_MEMBER(_Maxtorque, 07)
CONTAINS_FLAT_MEMBER(_SafetyAborttorque, 08)
CONTAINS_FLAT_MEMBER(_Anglethreshold, 09)
CONTAINS_FLAT_MEMBER(_Targettorque, 10)
CONTAINS_FLAT_MEMBER(_0, 11)
CONTAINS_FLAT_MEMBER(_Minangle, 12)
CONTAINS_FLAT_MEMBER(_Maxangle, 13)
CONTAINS_FLAT_MEMBER(_SafetyAbortangle, 14)
CONTAINS_FLAT_MEMBER(_Targetangle, 15)
CONTAINS_FLAT_MEMBER(_1, 16)
CONTAINS_FLAT_MEMBER(_2, 17)
CONTAINS_FLAT_MEMBER(_3, 18)
CONTAINS_FLAT_MEMBER(_Interphasetime, 19)
CONTAINS_FLAT_MEMBER(_4, 20)
CONTAINS_FLAT_MEMBER(_Speed, 21)
CONTAINS_FLAT_MEMBER(_Targettorquerate, 22)
CONTAINS_FLAT_MEMBER(_Angledelay, 23)
CONTAINS_FLAT_MEMBER(_NbrofsamplesforTorquerateCalc, 24)
CONTAINS_FLAT_MEMBER(_Gradienttroque, 25)
CONTAINS_FLAT_MEMBER(_Gradientangle, 26)
CONTAINS_FLAT_MEMBER(_CurveIndex1, 27)
CONTAINS_FLAT_MEMBER(_CurveIndex2, 28)
CONTAINS_FLAT_MEMBER(_10, 29)
CONTAINS_FLAT_MEMBER(_11, 30)
CONTAINS_FLAT_MEMBER(_12, 31)
CONTAINS_FLAT_MEMBER(_Rotationdirection, 32)
CONTAINS_FLAT_MEMBER(_Rotationtype, 33)
CONTAINS_FLAT_MEMBER(_Rotationtimeangle, 34)
CONTAINS_FLAT_MEMBER(_Numberofrotations, 35)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDSTRParameterSetDataChange)








struct FPMessageDSTRParameterSetData : FPMessageDSTRParameterSetDataChange {
	std::string _TorqueUnit;
	std::string _lastmodificationdate; //YYYY-MM-DD:HH:MM:SS

	FPMessageDSTRParameterSetData(int spindle = 0, int revision = 2, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) : FPMessageDSTRParameterSetDataChange(spindle, revision, fepheader_is_open_protocol) {
		_mid = 7413;
		_isLoaded = false; 
	}

	bool _isLoaded;
	static void check(FPMessageDSTRParameterSetData* obj) {
		obj->_isLoaded = true;
	}
	void loadTorqueControl() {
		const char* initstr = "02837413001   51    015102001030104F 051 0600059607000779080000000900030510000677110000001200000013099990141009891500000016000000170000001800000019000000200000002100000722000000230000002400250000002600000027000028000029000000300000003100000032CW33 3400035036Nm  372021-04-09:23:16:34";
		loadTemplate(initstr);
	}
	void loadTemplate(const char* initstr) {
		CWsiSerializer<FPMessageDSTRParameterSetData> serializer(this, "M7413");
		IWsiConsumerBase* callback = CreateAPICallback(check);
		_isLoaded = false;
		_gate.lock();
		CFepParser::test(initstr, callback, &serializer);
		_gate.unlock();
		delete callback;
	}



	wsi_reenterantgate _gate;

};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageDSTRParameterSetDataChange, FPMessageDSTRParameterSetData)
SET_OBJECT_IDENTIFICATION(M7413)
CONTAINS_FLAT_MEMBER(_TorqueUnit, 36)
CONTAINS_FLAT_MEMBER(_lastmodificationdate, 37)

END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageDSTRParameterSetData)








struct MID2500NDataField {
	int parameterId;
	int length;
	int dataType; // 01-unsigned int; 02-int; 03-float; 04-string; 05-time(YYYY-MM-DD:HH:MM:SS); 06-bool(0,1); 07-hex; 50-float array;51-uint array; 52-int array
	int unit;
	int step;
	std::string value;

	template<typename t>
	void setType() { }
	template<> void setType<unsigned int>() { dataType = 1; }
	template<> void setType<int>() { dataType = 2; }
	template<> void setType<float>() { dataType = 3; }
	template<> void setType<std::string>() { dataType = 4; }
	template<> void setType<unsigned short>() { dataType = 6; }

	template<typename T> void setValue(const T& val) {
		std::ostringstream ostr; 
		ostr << val; 
		value.swap(ostr.str());
		length = (int)value.size(); 
		setType<T>();
	}
	template<typename T> T getValue() {
		std::istringstream istr(value); 
		T rv; 
		istr >> rv; 
		return rv; 
	}

	void Erase() {
		parameterId = 0; 
		length = 0; 
		dataType = 0; 
		unit = 0; 
		step = 0; 
		value.resize(0); 
	}
};

BEGIN_WSI_SERIALIZATION_OBJECT(MID2500NDataField)
SET_OUTFORMAT_PARAMS(M2500F)
CONTAINS_FLAT_MEMBER(parameterId, 03)
CONTAINS_FLAT_MEMBER(length, 04)
CONTAINS_FLAT_MEMBER(dataType, 05)
CONTAINS_FLAT_MEMBER(unit, 06)
CONTAINS_FLAT_MEMBER(step, 07)
CONTAINS_FLAT_MEMBER(value, 08)
END_WSI_SERIALIZATION_OBJECT()



struct MID2500NDataNode {
	int nodeType;
	int numberOfParams;

	MID2500NDataField Tightening_Status; // 00001 The overall status of all the tools in the tightening. 0=NOK 1=OK
										 // 00000 Identifiers
	MID2500NDataField VIN_Number; // 00010 The VIN number for the tightening
	MID2500NDataField Identifier_1; // 00011 Identifier 1 used for the tightening. Could for example be a pallet number, identity of the operator, identification for the part, etc-
	MID2500NDataField Identifier_2; // 00012 -
	MID2500NDataField Identifier_3; // 00013 -
	MID2500NDataField Identifier_4; // 00014 -
	MID2500NDataField Identifier_5; // 00015 -
	MID2500NDataField Identifier_6; // 00016 -
	MID2500NDataField Identifier_7; // 00017 -
	MID2500NDataField Identifier_8; // 00018 -
	MID2500NDataField Identifier_9; // 00019 -
	MID2500NDataField Identifier_10; // 00020 Identifier 10 used for the tightening. Could for example be a pallet number, identity of the operator, identification for the part, etc-
	MID2500NDataField Tightening_Identifier; // 00030 Identifier for tightening 10 figures long.
	MID2500NDataField Identifier_handling; // 00031 Types of handling can be: 1 = Reset the latest identifier 2 = Reset all identifiers 3 = Bypass to next  identifier in a list of identifiers to be used for next tightening
	MID2500NDataField Oldest_result_Id; // 00050 Oldest result Id in a controller result database. 32 bit
	MID2500NDataField Latest_result_Id; // 00051 Latest result Id in a controller result database. 32 bit
	MID2500NDataField Oldest_result_Time; // 00052 Oldest result Time in a controller result database. Unix time
	MID2500NDataField Latest_result_Time; // 00053 Latest result Time in a controller result database. Unix time
										  // 00000 Event parameter 
	MID2500NDataField Events_System_common; // 00040 But content unique for each system. Batch parameters  
	MID2500NDataField Batch_size; // 00100 This parameter gives the total number of tightenings in the batch. Only used if this tightening was a part of a batch.
	MID2500NDataField Batch_counter; // 00101 The number for this tightening in the batch. Only used if this tightening was a part of a batch.
	MID2500NDataField Batch_status; // 00102 The current status of the batch. Only used if this tightening was a part of a batch. 0=Batch not completed 1=Batch completed 2=No bath
	MID2500NDataField Batch_count; // 00103 0 = Off, 1 = Pset, 2 = Fieldbus, 3 = Ethernet/Serial Tightening program information
	MID2500NDataField Tightening_program_Number; // 01000 The number or index of the tightening program or Pset that made the tightening
	MID2500NDataField Tightening_program_Name; // 01001 The name of The tightening program or Pset that made the tightening 
	MID2500NDataField Control_Tightening_program_Strategy; // 01002 The overall strategy used in the tightening program. Possible strategies are: 01=Torque control 02=Torque control / angle monitoring 03=Torque control / angle control AND 04=Angle control / torque monitoring 05=DS control 06=DS control torque monitoring 07=Reverse angle 08=Reverse torque 09=Click wrench 10=Rotate spindle forward 11=Torque control angle control OR 12=Rotate spindle reverse 13=Home position forward 14=EP Monitoring 15=Yield 16=EP Fixed 17=EP Control 18=EP Angle shutoff 19=Yield / torque control OR 20=Snug gradient 21=Residual torque / Time 22=Residual torque / Angle 23=Breakaway peak 24=Loose and tightening 25=Home position reverse 26=PVT comp with Snug 27 =Batch 28 = PVT Monitoring 29 = PVT Compensate 30 = Self-tap 31 = Rundown 32 = CM 33 = Four Stage tightening torque 34 = Four Stage tightening angle 35 = STW Loosening 
	MID2500NDataField Time_of_last_change_in_tightening_program; // 01003 Date and time of last change in tightening program  settings
	MID2500NDataField Number_of_steps; // 01004 The number of steps in the tightening program
	MID2500NDataField Tightening_Strategy; // 01005 One stage = 0, Two stage = 1, Quick step = 2, Ergo ramp = 3 
	MID2500NDataField Trace_Tool_Start; // 01006 Start trace from Start = 0 or Cycle Start = 1
	MID2500NDataField Cycle_Tool_Start; // 01007 Torque value from where the tightening cycle is considered as started.
	MID2500NDataField Remove_fastener_limit; // 01008 Torque value for the limit at which the fastener shall be removed.
	MID2500NDataField Measure_Torque_at; // 01009 Torque result measured at Torque peak = 0, Angle peak = 1 or Shut off angle = 2
	MID2500NDataField Monitor_Angle_High_limit; // 01010 High limit for monitor Angle High Limit 
	MID2500NDataField Measure_Angle_to; // 01011 Torque peak = 0, Angle peak = 1, Cycle complete = 2, Shut off = 3 or Not used = 4
	MID2500NDataField Rehit_Angle; // 01012 Degree value for re-hit detection
	MID2500NDataField Zoom_Step_Speed; // 01013 Can be in percent or RPM of tool maximal speed
	MID2500NDataField Ergo_Ramp; // 01014 Can be in percent or RPM of tool maximal speed
	MID2500NDataField Reserved; // 01015 Reserved
	MID2500NDataField Tool_Idle_time; // 01016 Time after rundown done until result is sent, especially used when Multistage tightening is used
	MID2500NDataField End_Time; // 01017 Time for slip off detection
	MID2500NDataField Monitor_End; // 01018 Time from When starting detection of End time. Cycle Start = 0 or Rundown Complete = 1
	MID2500NDataField Tight_time_out_sec; // 01019 Time out value in second before not finished Job is aborted.
	MID2500NDataField Max_Coherent_NOK; // 01020 Max number of coherent NOK results allowed
	MID2500NDataField High_Speed_Rundown_Used; // 01021 Not used = 0, Used = 1
	MID2500NDataField High_Speed_Rundown_Speed; // 01022 Speed in percent of tool max
	MID2500NDataField High_Speed_Rundown_Interval; // 01023 Value in degrees for the interval of the first part of the rundown before snag
	MID2500NDataField High_Speed_Rundown_Ramp_at; // 01024 High Speed Acceleration factor in percent
	MID2500NDataField High_Speed_Rundown_Disable_High_Speed_at_NOK; // 01025 No = 0, Yes = 1
	MID2500NDataField Options_Used; // 01026 No = 0, Yes = 1
	MID2500NDataField Options_Soft_Stop; // 01027 Yes = 0, No = 1
	MID2500NDataField Options_Rehit_Detect; // 01028 No = 0, Yes = 1
	MID2500NDataField Options_Torque_less_Target_Detect; // 01029 No = 0, Yes = 1
	MID2500NDataField Options_Lost_trigger_detect; // 01030 No = 0, Yes = 1
	MID2500NDataField Options_Socket_Release_Detect; // 01031 No = 0, Yes = 1
	MID2500NDataField SelfTap_Monitoring_Speed; // 01032 Rpm
	MID2500NDataField Measured_Delay; // 01033 Time
	MID2500NDataField Ds_Tuning_value; // 01034 value
	MID2500NDataField Options_Timeout_detect; // 01035 No = 0, Yes = 1
	MID2500NDataField Used_strategies; // 01036 Used strategies as a bit field. Measured value
	MID2500NDataField Tightening_error_bits_1; // 01037 errors1
	MID2500NDataField Tightening_error_bits_2; // 01038 errors2
	MID2500NDataField Result_type; // 01039 TIGHTENING_RES = 1   LOOSENING_RES =  2 SYNC_TIGHTENING_RES = 3 SYNC_LOOSENING_RES = 4 CLICK_WRENCH_RES = 5   INCREMENT_RES =  6  DECREMENT_RES =   7 RESET_BATCH_R9S = 8   BYPASS_RES =  9  ABORT_JOB_RES = 10 EP_AUTOPROG_RES = 11 SYNC_NO_TIGHTENING_RES = 12 POSITIONING_RES = 13 EP_UNTUNED_RES = 14 LATE_RES = 15  TQ_WITH_NO_PSET_RES 16 RADIO_WORK_ORDER_ABORT 17 STW_LOOSENING_RES 18
								   // 00000 Torque controller information
	MID2500NDataField Torque_controller_Name; // 01100 The name of the torque controller that made the tightening
	MID2500NDataField Torque_controller_Number; // 01101 The number of the torque controller that made the tightening. Could for example be the drive index in a PF6000 system.
	MID2500NDataField Torque_controller_type_name; // 01102 The type name of the controller that made the tightening. 
	MID2500NDataField Torque_controller_article_number; // 01103 The article number of the torque controller that made the tightening. Will be sent as a string
	MID2500NDataField Torque_controller_serial_number; // 01104 The serial number of the torque controller that made the tightening. Will be sent as a string
													   // 00000 Tool information
	MID2500NDataField Tool_type_name; // 01200 The type name of the tool that made the tightening. Could for example be “QST50-150CTT”
	MID2500NDataField Tool_article_number; // 01201 The article number of the tool that made the tightening. Will be sent as a string
	MID2500NDataField Tool_serial_number; // 01202 The serial number of the tool that made the tightening. Will be sent as a string
	MID2500NDataField Tool_type; // 01203 00=No Tool, 01=S-tool, 02=DS-tool, 03=Ref. transducer, 04=ST-tool, 05=EP-tool, 06=ETX-tool, 07=SL-tool, 08=DL-tool, 09=IRC Offline, 10=STB-tool, 11=QST-tool, 12=STT-tool, 13=STwrench, 14 = EStool, 15 = ESB, 16 = SB
	MID2500NDataField Speed_Factor; // 01204 factor
	MID2500NDataField Tool_total_number_of_tightenings; // 01210 The total number of tightenings made with the tool
	MID2500NDataField Tool_total_number_of_tightenings_since_service; // 01211 The total number of tightenings made with the tool since last service
	MID2500NDataField Tool_total_number_of_tightenings_to_service; // 01212 The total number of tightenings before the tool need to be serviced Bolt information
	MID2500NDataField Bolt_Name; // 01300 The name of the bolt that was tightened
	MID2500NDataField Bolt_Number; // 01301 The number of the bolt that was tightened
	MID2500NDataField Bolt_Status; // 01302 The status of the bolt that was tightened
								   // 00000 Error and status codes
	MID2500NDataField Tightening_Status_Total; // 01400 The total status of the tightening 0 = Tightening NOK 1 = Tightening OK
	MID2500NDataField Tightening_error_codes; // 01401 Error codes from the tightening. Is defined by a bit field and sent as a hexadecimal value, i.e. Data Type will be set to H in the telegram.  The number of bits and their definition vary between the different systems. 
	MID2500NDataField Torque_status; // 01402 The status of the Torque in the tightening Based on the parameter
	MID2500NDataField Angle_status; // 01403 The status of the Angle in the tightening Based on the parameter
	MID2500NDataField Rundown_Monitor_status; // 01404 The status of the Rundown monitoring in the tightening Based on the parameters 02016-2018 0=Low, 1=OK, 2=High
	MID2500NDataField Current_Monitor_status; // 01405 The status of the Current monitoring in the tightening Based on the parameters 02020-02023 0=Low, 1=OK, 2=High
	MID2500NDataField Self_Tap_Status; // 01406 The status of the Self tap monitoring in the tightening Based on the parameters 02070-02071 0=Low, 1=OK, 2=High
	MID2500NDataField PVT_Monitor_status; // 01407 The status of the PVT monitoring in the tightening Based on the parameter
	MID2500NDataField PVT_Comp_status; // 01408 The status of the PVT Comp monitoring in the tightening. Based on the parameters 02072-02073 0=Low, 1=OK, 2=High
									   // Sync parameters
	MID2500NDataField Job_ID; // 01500 ID of a Job 
	MID2500NDataField Job_sequence_number; // 01501 Job result sequence  
	MID2500NDataField Job_stage_number; // 01502 Stage within an Job 
	MID2500NDataField Job_time_stamp; // 01503 The last time the Job configuration was changed 
	MID2500NDataField Sync_Group_ID; // 01504 Id of a sync group or station.
	MID2500NDataField Sync_Group_Name; // 01505 Name of a sync group or station.
	MID2500NDataField Sync_Group_Status; // 01506 Status of a sync group or station
	MID2500NDataField Sync_Tightening_Id; // 01507 The Id of a result from an sync tightening
										  // 00000 Tightening values
	MID2500NDataField Torque_final_target; // 02000 The target torque for the whole tightening program
	MID2500NDataField Torque_measured_value; // 02001 The measured torque for the whole tightening. 
	MID2500NDataField Torque_final_upper_limit; // 02002 The upper limit for the measured torque of the whole program.
	MID2500NDataField Torque_final_lower_limit; // 02003 The lower limit for the measured torque of the whole program.
	MID2500NDataField Torque_first_target; // 02004 The first target in a two step
	MID2500NDataField Torque_cycle_start; // 02005 Torque value where the tightening measurement starts after tightening start
	MID2500NDataField Torque_cycle_complete; // 02006 Torque value where the tightening measurement starts before complete
	MID2500NDataField Angle_target; // 02010 The target angle for the whole tightening program
	MID2500NDataField Angle_measured_value; // 02011 The measured angle for the whole tightening. 
	MID2500NDataField Angle_upper_limit; // 02012 The upper limit for the measured angle, for the whole tightening
	MID2500NDataField Angle_lower_limit; // 02013 The lower limit for the measured angle, for the whole tightening
	MID2500NDataField Angle_target_threshold_torque_cycle_start; // 02014 The torque value at which the angle measurement start at the cycle start
	MID2500NDataField Angle_target_threshold_torque_cycle_end; // 02015 The torque value at which the angle measurement start at the cycle end 
	MID2500NDataField Angle_Max_Rundown; // 02016 The max allowed angle value target measured according to parameter 2043
	MID2500NDataField Angle_Min_Rundown; // 02017 The min angle allowed value target measured according to parameter 2043
	MID2500NDataField Angle_max_to_monitor; // 02018 The max value of the angle to measure
	MID2500NDataField Torque_Rundown_complete_torque; // 02019 Rundown complete torque
	MID2500NDataField Current_target; // 02020 The target current for the whole tightening program
	MID2500NDataField Current_measured_value; // 02021 The measured current for the whole tightening.  
	MID2500NDataField Current_upper_limit; // 02022 The upper limit for the measured current
	MID2500NDataField Current_lower_limit; // 02023 The lower limit for the measured current   
	MID2500NDataField Torque_2nd_measured_value; // 02030 The measured torque for the whole tightening. Measured with a secondary torque transducer. 
	MID2500NDataField Torque_2nd_upper_limit; // 02031 The upper limit for the measured torque 2nd.
	MID2500NDataField Torque_2nd_lower_limit; // 02032 The lower limit for the measured torque 2nd.
	MID2500NDataField Angle_2nd_measured_value; // 02040 The measured angle for the whole tightening.  Measured with a secondary angle transducer.
	MID2500NDataField Angle_2nd_upper_limit; // 02041 The upper limit for the measured angle 2nd
	MID2500NDataField Angle_2nd_lower_limit; // 02042 The lower limit for the measured angle 2nd 
	MID2500NDataField Rundown_Angle; // 02043 The rundown angle selection is = 0 (No), 1 (From start) and 2 (From cycle start)
	MID2500NDataField Rundown_Angle_measured_value; // 02044 Rundown Angle measured value
	MID2500NDataField Speed_target; // 02050 The target speed for the whole tightening program
	MID2500NDataField Speed_measured; // 02051 The measured speed for the whole tightening program
	MID2500NDataField Step_Speed[2]; // 02052 The target speed for the each step
	MID2500NDataField Reserved2; // 02053 Reserved
	MID2500NDataField Soft_start_time; // 02054 The time duration for the soft start in a tightening
	MID2500NDataField Soft_start_speed; // 02055 The tightening speed during the soft start time duration either in ratio or percent of the tool max speed. 
	MID2500NDataField Step_Ramp[2]; // 02056 The tightening speed increase per time unit during the step. 
	MID2500NDataField Reserved3; // 02057 Reserved
	MID2500NDataField Lock_at_batch_done; // 02058 0 = No, 1 = Yes
	MID2500NDataField Necking_shut_off; // 02059 Antinecking detection for angle control strategies. 0 = No, 1= Yes
	MID2500NDataField Rotate_Direction; // 02060 CW = 1, CCW = 2 
	MID2500NDataField Selftap; // 02061 Self-tap on or off 0 = off, 1= on
	MID2500NDataField Number_of_selftap_windows; // 02062 At least 1
	MID2500NDataField Necking_drop_torque_from_peak; // 02064 Necking drop torque from peak
	MID2500NDataField Selftap_Max_Torque; // 02070 The max tightening torque value for the self-tap measurement validation.
	MID2500NDataField Selftap_Min_Torque; // 02071 The min tightening torque value for the self-tap measurement validation.
	MID2500NDataField Prevail_Torque_Max; // 02072 The max tightening torque value for the prevail measurement validation.
	MID2500NDataField Prevail_Torque_Min; // 02073 The min tightening torque value for the prevail measurement validation.
	MID2500NDataField Yield_Max; // 02074 yield
	MID2500NDataField Yield_Min; // 02075 yield
	MID2500NDataField Prevail; // 02076 Prevail on or off 0 = off, 1= on
	MID2500NDataField Prevail_Comp; // 02077 Prevail Comp on or off 0 = off, 1= on
	MID2500NDataField Prevail_comp_point_angle; // 02078 Angle value
	MID2500NDataField Number_of_prevail_windows; // 02079 At least 1 is required   
	MID2500NDataField Post_View_Torque_Min; // 02080 Limit Torque float value for the low limit in Torque trace
	MID2500NDataField Post_View_Torque_Max; // 02081 Limit Torque float value for the high limit inn Torque trace
	MID2500NDataField Prevail_Comp_Measured_Torque; // 02082 torque
	MID2500NDataField Selftap_monitor_interval; // 02084 The interval duration in degrees for self-tap measurements according to parameters
	MID2500NDataField Prevail_Torque_Delay; // 02085 Interval Delay from cycle start to the start of Prevail Torque Monitor Interval
	MID2500NDataField Prevail_Torque_Monitor_Interval; // 02086 The interval duration in degrees for prevail measurements according to parameters
	MID2500NDataField Post_View_Torque_Monitor_Min_Start; // 02087 Post View Torque in Angle trace
	MID2500NDataField Post_View_Torque_Monitor_Min_Interval; // 02088 Post View Torque in Angle trace
	MID2500NDataField Post_View_Torque_Monitor_Max_Start; // 02089 Post View Torque in Angle trace
	MID2500NDataField Post_View_Torque_Monitor_Max_Interval; // 02090 Post View Torque in Angle trace
	MID2500NDataField Post_View_Torque; // 02091 Post View Torque monitoring on or off 0 = off, 1= on
	MID2500NDataField Selftap_Torque_measured_value; // 02092 measured value
	MID2500NDataField Prevail_Torque_measured_value; // 02093 measured value
	MID2500NDataField Attachment_Gear_ratio; // 02094 ration
	MID2500NDataField Attachment_tuning; // 02095 Efficiency tuning
	MID2500NDataField Loosening_limit_torque; // 02100 Torque threshold for loosening detection
	MID2500NDataField Loosening_speed; // 02101 Speed according to parameter
	MID2500NDataField Loosening_ramp; // 02102 Ramp according to parameter
	MID2500NDataField Speed_unit; // 02103 Unit for speed in percent = 0 or rpm = 1
	MID2500NDataField Force_final_target; // 02110 The target force for the whole program
	MID2500NDataField Force_measured_value; // 02111 The measured force for the whole press. 
	MID2500NDataField Force_final_upper_limit; // 02112 The upper limit for the measured force, for the whole program
	MID2500NDataField Force_final_lower_limit; // 02113 The lower limit for the measured force. for the whole program   
	MID2500NDataField Stroke_target; // 02120 The target stroke for the whole program 
	MID2500NDataField Stroke_measured_value; // 02121 The measured stroke for the whole program. 
	MID2500NDataField Stroke_upper_limit; // 02122 The upper limit for the measured stroke, for the whole program
	MID2500NDataField Stroke_lower_limit; // 02123 The lower limit for the measured stroke, for the whole program
	MID2500NDataField Free_Event_Text; // 02124 User defined event text   
	MID2500NDataField Four_stage_soft_start_angle; // 02130 Starting value in degrees for an four stage tightening 
	MID2500NDataField Four_stage_soft_start_angle_torque_max; // 02131 Max value for soft start torque in Nm during soft start
	MID2500NDataField Four_stage_first_target_angle_min; // 02132 Min value in degrees for first target in an four stage tightening
	MID2500NDataField Four_stage_first_target_angle_max; // 02133 Max value in degrees for first target in an four stage tightening
	MID2500NDataField Four_stage_torque_measured_value; // 02134 The measured torque for one stage of a four stage tightening
	MID2500NDataField Four_stage_angle_measured_value; // 02135 The measured angle for one stage of a four stage tightening
	MID2500NDataField Four_stage_status_angle_measured_value; // 02136 The status for one stage angle of a four stage tightening. Value = 0 = NOK. Value = 1 = OK.
	MID2500NDataField Four_stage_status_torque_measured_value; // 02129 The status for one stage torque of a four stage tightening. Value = 0 = NOK. Value = 1 = OK.
	MID2500NDataField Gradient_monitoring; // 02137 Gradient monitoring on or off 0 = off, 1= on
	MID2500NDataField Gradient_torque_min; // 02138 Torque Value in Nm
	MID2500NDataField Gradient_torque_max; // 02139 Torque Value in Nm
	MID2500NDataField Gradient_Joint_hardness; // 02140 Angle value in degrees
	MID2500NDataField Gradient_Start_torque; // 02141 Torque value in Nm
	MID2500NDataField Gradient_Angle_offset; // 02142 Angle value in degrees
	MID2500NDataField Yield_control_Start_torque; // 02143 Torque value in Nm
	MID2500NDataField Yield_control_Step_angle; // 02144 Angle value in degrees for one step
	MID2500NDataField Yield_control_window_angle; // 02145 Angle value in degrees
	MID2500NDataField Yield_slope_ratio; // 02146 In percent
	MID2500NDataField Yield_control_Extra_Angle_step; // 02147 Angle extra value for one step
	MID2500NDataField Positioning_Adjustable_limit; // 02150 Adjustable limit on or off.  0 = off, 1= on
	MID2500NDataField Positioning_limit; // 02151 Value in Nm
	MID2500NDataField Snug_gradient_delta_angle; // 02152 Value in degrees
	MID2500NDataField Snug_gradient_delta_torque; // 02153 Value in torque Nm
	MID2500NDataField Snug_gradient_Torque_limit; // 02154 Value in torque Nm
	MID2500NDataField Snug_gradient_PVT_distance; // 02155 Value in degrees
	MID2500NDataField Snug_gradient_PVT_interval; // 02156 Value in degrees
	MID2500NDataField Snug_gradient_Compensate; // 02157 Value in degrees
	MID2500NDataField Snug_PVT_Monitoring_min; // 02158 Value in torque Nm 
	MID2500NDataField Snug_PVT_Monitoring_max; // 02159 Value in torque Nm 
	MID2500NDataField Delay_monitoring_after_cycle_start; // 02160 Value in degrees
														  // 00000 Tightening values for trace
	MID2500NDataField Trace_type; // 02201 Type of the trace curve 1 = Angle trace 2 = Torque trace 3 = Current trace 4 = Gradient trace 5 = Stroke trace 6 = Force
	MID2500NDataField Coefficient1; // 02213 Coefficient to convert 2 byte binary data to real physical values.  Physical value = Binary value / Coefficient
	MID2500NDataField Coefficient2; // 02214 Coefficient to convert 2 byte binary data to real physical values.  Physical value = Binary value * Coefficient
	MID2500NDataField Stage_one_number_of_samples; // 02215 Number of samples for stage one at four stage tightening
	MID2500NDataField Stage_two_number_of_samples; // 02216 Number of samples for stage two at four stage tightening
	MID2500NDataField Stage_three_number_of_samples; // 02217 Number of samples for stage three at four stage tightening 
	MID2500NDataField Stage_four_number_of_samples; // 02218 Number of samples for stage four at four stage tightening
													// 00000 General download data status for Radio Connected Tools
	MID2500NDataField Tool_latest_Pset_status; // 04000 A Boolean = 0 Latest Pset failed to tool. 1 = Latest Pset success to tool 
	MID2500NDataField Tool_latest_Identifier_status; // 04001 A Boolean 0 = Latest Identifiers failed  to tool, 1= Success to tool
	MID2500NDataField Tool_lock_unlock_status; // 04002 A Boolean = 0 = Tool unsuccessfully locked/unlocked   1 = Tool successfully locked/unlocked
											   // 00000 Step information 
	MID2500NDataField Tightening_step_strategy; // 05000 The overall strategy used in the tightening program step Possible strategies are: 01=Torque control 02=Angle control 03=Backlash correction 04=Diagnostic 05=DynaTork 06=Engage 07=JOG 08=Run to position 09=Run until snug 10=Socket release 11=Time control 12=Wait 13=Yield point
	MID2500NDataField Step_error_codes; // 05001 Error codes from the tightening program step. Is defined by a bit field and sent as a hexadecimal value, i.e. Data Type will be set to H in the telegram.  The number of bits and their definition vary between the different systems. 
	MID2500NDataField Step_name; // 05002 Name of the tightening program step
								 // 00000 Step Tightening values
	MID2500NDataField Step_Torque_target; // 05100 The target torque for the tightening program step
	MID2500NDataField Step_Torque_measured_value; // 05101 The measured torque for the tightening program step 
	MID2500NDataField Step_Torque_upper_limit; // 05102 The upper limit for the measured step torque.
	MID2500NDataField Step_Torque_lower_limit; // 05103 The lower limit for the measured step torque.
	MID2500NDataField Step_Angle_target; // 05110 The target angle for the tightening program step
	MID2500NDataField Step_Angle_target_threshold_torque; // 05111 The torque value there the angle measurement start
	MID2500NDataField Step_Angle_measured_value; // 05112 The measured angle for tightening program step
	MID2500NDataField Step_Angle_upper_limit; // 05113 The upper limit for the measured step angle
	MID2500NDataField Step_Angle_lower_limit; // 05114 The lower limit for the measured step angle   
	MID2500NDataField Step_Current_target; // 05120 The target current for the tightening program step
	MID2500NDataField Step_Current_measured_value; // 05121 The measured current for tightening program step
	MID2500NDataField Step_Current_upper_limit; // 05122 The upper limit for the measured step current
	MID2500NDataField Step_Current_lower_limit; // 05123 The lower limit for the measured step current   
	MID2500NDataField Step_Force_target; // 05130 The target force for the tightening program step
	MID2500NDataField Step_Force_measured_value; // 05131 The measured force for the tightening program step 
	MID2500NDataField Step_Force_upper_limit; // 05132 The upper limit for the measured step force.
	MID2500NDataField Step_Force_lower_limit; // 05133 The lower limit for the measured step force.
	MID2500NDataField Step_Stroke_target; // 05140 The target stroke for the tightening program step
	MID2500NDataField Step_Stroke_target_threshold_force; // 05141 The force value there the stroke measurement start 
	MID2500NDataField Step_Stroke_measured_value; // 05142 The measured stroke for tightening program step
	MID2500NDataField Step_Stroke_upper_limit; // 05143 The upper limit for the measured step stroke
	MID2500NDataField Step_Stroke_lower_limit; // 05144 The lower limit for the measured step stroke   
	MID2500NDataField Step_Start; // 05150 Calculated from the Time Stamp
	MID2500NDataField Step_Stop; // 05151 Calculated from the Time Stamp 

	int numberOfChildren;

	std::vector<MID2500NDataNode> someChildren;
};

BEGIN_WSI_SERIALIZATION_OBJECT_EX(MID2500NDataNode, true)
//SET_OBJECT_IDENTIFICATION(M2500N)
CONTAINS_FLAT_MEMBER(nodeType, 01)
CONTAINS_FLAT_MEMBER(numberOfParams, 02)

CONTAINS_OBJECT_MEMBER(Tightening_Status, 00001)
CONTAINS_OBJECT_MEMBER(VIN_Number, 00010)
CONTAINS_OBJECT_MEMBER(Identifier_1, 00011)
CONTAINS_OBJECT_MEMBER(Identifier_2, 00012)
CONTAINS_OBJECT_MEMBER(Identifier_3, 00013)
CONTAINS_OBJECT_MEMBER(Identifier_4, 00014)
CONTAINS_OBJECT_MEMBER(Identifier_5, 00015)
CONTAINS_OBJECT_MEMBER(Identifier_6, 00016)
CONTAINS_OBJECT_MEMBER(Identifier_7, 00017)
CONTAINS_OBJECT_MEMBER(Identifier_8, 00018)
CONTAINS_OBJECT_MEMBER(Identifier_9, 00019)
CONTAINS_OBJECT_MEMBER(Identifier_10, 00020)
CONTAINS_OBJECT_MEMBER(Tightening_Identifier, 00030)
CONTAINS_OBJECT_MEMBER(Identifier_handling, 00031)
CONTAINS_OBJECT_MEMBER(Oldest_result_Id, 00050)
CONTAINS_OBJECT_MEMBER(Latest_result_Id, 00051)
CONTAINS_OBJECT_MEMBER(Oldest_result_Time, 00052)
CONTAINS_OBJECT_MEMBER(Latest_result_Time, 00053)
CONTAINS_OBJECT_MEMBER(Events_System_common, 00040)
CONTAINS_OBJECT_MEMBER(Batch_size, 00100)
CONTAINS_OBJECT_MEMBER(Batch_counter, 00101)
CONTAINS_OBJECT_MEMBER(Batch_status, 00102)
CONTAINS_OBJECT_MEMBER(Batch_count, 00103)
CONTAINS_OBJECT_MEMBER(Tightening_program_Number, 01000)
CONTAINS_OBJECT_MEMBER(Tightening_program_Name, 01001)
CONTAINS_OBJECT_MEMBER(Control_Tightening_program_Strategy, 01002)
CONTAINS_OBJECT_MEMBER(Time_of_last_change_in_tightening_program, 01003)
CONTAINS_OBJECT_MEMBER(Number_of_steps, 01004)
CONTAINS_OBJECT_MEMBER(Tightening_Strategy, 01005)
CONTAINS_OBJECT_MEMBER(Trace_Tool_Start, 01006)
CONTAINS_OBJECT_MEMBER(Cycle_Tool_Start, 01007)
CONTAINS_OBJECT_MEMBER(Remove_fastener_limit, 01008)
CONTAINS_OBJECT_MEMBER(Measure_Torque_at, 01009)
CONTAINS_OBJECT_MEMBER(Monitor_Angle_High_limit, 01010)
CONTAINS_OBJECT_MEMBER(Measure_Angle_to, 01011)
CONTAINS_OBJECT_MEMBER(Rehit_Angle, 01012)
CONTAINS_OBJECT_MEMBER(Zoom_Step_Speed, 01013)
CONTAINS_OBJECT_MEMBER(Ergo_Ramp, 01014)
CONTAINS_OBJECT_MEMBER(Reserved, 01015)
CONTAINS_OBJECT_MEMBER(Tool_Idle_time, 01016)
CONTAINS_OBJECT_MEMBER(End_Time, 01017)
CONTAINS_OBJECT_MEMBER(Monitor_End, 01018)
CONTAINS_OBJECT_MEMBER(Tight_time_out_sec, 01019)
CONTAINS_OBJECT_MEMBER(Max_Coherent_NOK, 01020)
CONTAINS_OBJECT_MEMBER(High_Speed_Rundown_Used, 01021)
CONTAINS_OBJECT_MEMBER(High_Speed_Rundown_Speed, 01022)
CONTAINS_OBJECT_MEMBER(High_Speed_Rundown_Interval, 01023)
CONTAINS_OBJECT_MEMBER(High_Speed_Rundown_Ramp_at, 01024)
CONTAINS_OBJECT_MEMBER(High_Speed_Rundown_Disable_High_Speed_at_NOK, 01025)
CONTAINS_OBJECT_MEMBER(Options_Used, 01026)
CONTAINS_OBJECT_MEMBER(Options_Soft_Stop, 01027)
CONTAINS_OBJECT_MEMBER(Options_Rehit_Detect, 01028)
CONTAINS_OBJECT_MEMBER(Options_Torque_less_Target_Detect, 01029)
CONTAINS_OBJECT_MEMBER(Options_Lost_trigger_detect, 01030)
CONTAINS_OBJECT_MEMBER(Options_Socket_Release_Detect, 01031)
CONTAINS_OBJECT_MEMBER(SelfTap_Monitoring_Speed, 01032)
CONTAINS_OBJECT_MEMBER(Measured_Delay, 01033)
CONTAINS_OBJECT_MEMBER(Ds_Tuning_value, 01034)
CONTAINS_OBJECT_MEMBER(Options_Timeout_detect, 01035)
CONTAINS_OBJECT_MEMBER(Used_strategies, 01036)
CONTAINS_OBJECT_MEMBER(Tightening_error_bits_1, 01037)
CONTAINS_OBJECT_MEMBER(Tightening_error_bits_2, 01038)
CONTAINS_OBJECT_MEMBER(Result_type, 01039)
CONTAINS_OBJECT_MEMBER(Torque_controller_Name, 01100)
CONTAINS_OBJECT_MEMBER(Torque_controller_Number, 01101)
CONTAINS_OBJECT_MEMBER(Torque_controller_type_name, 01102)
CONTAINS_OBJECT_MEMBER(Torque_controller_article_number, 01103)
CONTAINS_OBJECT_MEMBER(Torque_controller_serial_number, 01104)
CONTAINS_OBJECT_MEMBER(Tool_type_name, 01200)
CONTAINS_OBJECT_MEMBER(Tool_article_number, 01201)
CONTAINS_OBJECT_MEMBER(Tool_serial_number, 01202)
CONTAINS_OBJECT_MEMBER(Tool_type, 01203)
CONTAINS_OBJECT_MEMBER(Speed_Factor, 01204)
CONTAINS_OBJECT_MEMBER(Tool_total_number_of_tightenings, 01210)
CONTAINS_OBJECT_MEMBER(Tool_total_number_of_tightenings_since_service, 01211)
CONTAINS_OBJECT_MEMBER(Tool_total_number_of_tightenings_to_service, 01212)
CONTAINS_OBJECT_MEMBER(Bolt_Name, 01300)
CONTAINS_OBJECT_MEMBER(Bolt_Number, 01301)
CONTAINS_OBJECT_MEMBER(Bolt_Status, 01302)
CONTAINS_OBJECT_MEMBER(Tightening_Status_Total, 01400)
CONTAINS_OBJECT_MEMBER(Tightening_error_codes, 01401)
CONTAINS_OBJECT_MEMBER(Torque_status, 01402)
CONTAINS_OBJECT_MEMBER(Angle_status, 01403)
CONTAINS_OBJECT_MEMBER(Rundown_Monitor_status, 01404)
CONTAINS_OBJECT_MEMBER(Current_Monitor_status, 01405)
CONTAINS_OBJECT_MEMBER(Self_Tap_Status, 01406)
CONTAINS_OBJECT_MEMBER(PVT_Monitor_status, 01407)
CONTAINS_OBJECT_MEMBER(PVT_Comp_status, 01408)
CONTAINS_OBJECT_MEMBER(Job_ID, 01500)
CONTAINS_OBJECT_MEMBER(Job_sequence_number, 01501)
CONTAINS_OBJECT_MEMBER(Job_stage_number, 01502)
CONTAINS_OBJECT_MEMBER(Job_time_stamp, 01503)
CONTAINS_OBJECT_MEMBER(Sync_Group_ID, 01504)
CONTAINS_OBJECT_MEMBER(Sync_Group_Name, 01505)
CONTAINS_OBJECT_MEMBER(Sync_Group_Status, 01506)
CONTAINS_OBJECT_MEMBER(Sync_Tightening_Id, 01507)
CONTAINS_OBJECT_MEMBER(Torque_final_target, 02000)
CONTAINS_OBJECT_MEMBER(Torque_measured_value, 02001)
CONTAINS_OBJECT_MEMBER(Torque_final_upper_limit, 02002)
CONTAINS_OBJECT_MEMBER(Torque_final_lower_limit, 02003)
CONTAINS_OBJECT_MEMBER(Torque_first_target, 02004)
CONTAINS_OBJECT_MEMBER(Torque_cycle_start, 02005)
CONTAINS_OBJECT_MEMBER(Torque_cycle_complete, 02006)
CONTAINS_OBJECT_MEMBER(Angle_target, 02010)
CONTAINS_OBJECT_MEMBER(Angle_measured_value, 02011)
CONTAINS_OBJECT_MEMBER(Angle_upper_limit, 02012)
CONTAINS_OBJECT_MEMBER(Angle_lower_limit, 02013)
CONTAINS_OBJECT_MEMBER(Angle_target_threshold_torque_cycle_start, 02014)
CONTAINS_OBJECT_MEMBER(Angle_target_threshold_torque_cycle_end, 02015)
CONTAINS_OBJECT_MEMBER(Angle_Max_Rundown, 02016)
CONTAINS_OBJECT_MEMBER(Angle_Min_Rundown, 02017)
CONTAINS_OBJECT_MEMBER(Angle_max_to_monitor, 02018)
CONTAINS_OBJECT_MEMBER(Torque_Rundown_complete_torque, 02019)
CONTAINS_OBJECT_MEMBER(Current_target, 02020)
CONTAINS_OBJECT_MEMBER(Current_measured_value, 02021)
CONTAINS_OBJECT_MEMBER(Current_upper_limit, 02022)
CONTAINS_OBJECT_MEMBER(Current_lower_limit, 02023)
CONTAINS_OBJECT_MEMBER(Torque_2nd_measured_value, 02030)
CONTAINS_OBJECT_MEMBER(Torque_2nd_upper_limit, 02031)
CONTAINS_OBJECT_MEMBER(Torque_2nd_lower_limit, 02032)
CONTAINS_OBJECT_MEMBER(Angle_2nd_measured_value, 02040)
CONTAINS_OBJECT_MEMBER(Angle_2nd_upper_limit, 02041)
CONTAINS_OBJECT_MEMBER(Angle_2nd_lower_limit, 02042)
CONTAINS_OBJECT_MEMBER(Rundown_Angle, 02043)
CONTAINS_OBJECT_MEMBER(Rundown_Angle_measured_value, 02044)
CONTAINS_OBJECT_MEMBER(Speed_target, 02050)
CONTAINS_OBJECT_MEMBER(Speed_measured, 02051)
CONTAINS_OBJECT_MEMBER(Step_Speed, 02052)
CONTAINS_OBJECT_MEMBER(Reserved2, 02053)
CONTAINS_OBJECT_MEMBER(Soft_start_time, 02054)
CONTAINS_OBJECT_MEMBER(Soft_start_speed, 02055)
CONTAINS_OBJECT_MEMBER(Step_Ramp, 02056)
CONTAINS_OBJECT_MEMBER(Reserved3, 02057)
CONTAINS_OBJECT_MEMBER(Lock_at_batch_done, 02058)
CONTAINS_OBJECT_MEMBER(Necking_shut_off, 02059)
CONTAINS_OBJECT_MEMBER(Rotate_Direction, 02060)
CONTAINS_OBJECT_MEMBER(Selftap, 02061)
CONTAINS_OBJECT_MEMBER(Number_of_selftap_windows, 02062)
CONTAINS_OBJECT_MEMBER(Necking_drop_torque_from_peak, 02064)
CONTAINS_OBJECT_MEMBER(Selftap_Max_Torque, 02070)
CONTAINS_OBJECT_MEMBER(Selftap_Min_Torque, 02071)
CONTAINS_OBJECT_MEMBER(Prevail_Torque_Max, 02072)
CONTAINS_OBJECT_MEMBER(Prevail_Torque_Min, 02073)
CONTAINS_OBJECT_MEMBER(Yield_Max, 02074)
CONTAINS_OBJECT_MEMBER(Yield_Min, 02075)
CONTAINS_OBJECT_MEMBER(Prevail, 02076)
CONTAINS_OBJECT_MEMBER(Prevail_Comp, 02077)
CONTAINS_OBJECT_MEMBER(Prevail_comp_point_angle, 02078)
CONTAINS_OBJECT_MEMBER(Number_of_prevail_windows, 02079)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Min, 02080)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Max, 02081)
CONTAINS_OBJECT_MEMBER(Prevail_Comp_Measured_Torque, 02082)
CONTAINS_OBJECT_MEMBER(Selftap_monitor_interval, 02084)
CONTAINS_OBJECT_MEMBER(Prevail_Torque_Delay, 02085)
CONTAINS_OBJECT_MEMBER(Prevail_Torque_Monitor_Interval, 02086)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Monitor_Min_Start, 02087)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Monitor_Min_Interval, 02088)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Monitor_Max_Start, 02089)
CONTAINS_OBJECT_MEMBER(Post_View_Torque_Monitor_Max_Interval, 02090)
CONTAINS_OBJECT_MEMBER(Post_View_Torque, 02091)
CONTAINS_OBJECT_MEMBER(Selftap_Torque_measured_value, 02092)
CONTAINS_OBJECT_MEMBER(Prevail_Torque_measured_value, 02093)
CONTAINS_OBJECT_MEMBER(Attachment_Gear_ratio, 02094)
CONTAINS_OBJECT_MEMBER(Attachment_tuning, 02095)
CONTAINS_OBJECT_MEMBER(Loosening_limit_torque, 02100)
CONTAINS_OBJECT_MEMBER(Loosening_speed, 02101)
CONTAINS_OBJECT_MEMBER(Loosening_ramp, 02102)
CONTAINS_OBJECT_MEMBER(Speed_unit, 02103)
CONTAINS_OBJECT_MEMBER(Force_final_target, 02110)
CONTAINS_OBJECT_MEMBER(Force_measured_value, 02111)
CONTAINS_OBJECT_MEMBER(Force_final_upper_limit, 02112)
CONTAINS_OBJECT_MEMBER(Force_final_lower_limit, 02113)
CONTAINS_OBJECT_MEMBER(Stroke_target, 02120)
CONTAINS_OBJECT_MEMBER(Stroke_measured_value, 02121)
CONTAINS_OBJECT_MEMBER(Stroke_upper_limit, 02122)
CONTAINS_OBJECT_MEMBER(Stroke_lower_limit, 02123)
CONTAINS_OBJECT_MEMBER(Free_Event_Text, 02124)
CONTAINS_OBJECT_MEMBER(Four_stage_soft_start_angle, 02130)
CONTAINS_OBJECT_MEMBER(Four_stage_soft_start_angle_torque_max, 02131)
CONTAINS_OBJECT_MEMBER(Four_stage_first_target_angle_min, 02132)
CONTAINS_OBJECT_MEMBER(Four_stage_first_target_angle_max, 02133)
CONTAINS_OBJECT_MEMBER(Four_stage_torque_measured_value, 02134)
CONTAINS_OBJECT_MEMBER(Four_stage_angle_measured_value, 02135)
CONTAINS_OBJECT_MEMBER(Four_stage_status_angle_measured_value, 02136)
CONTAINS_OBJECT_MEMBER(Four_stage_status_torque_measured_value, 02129)
CONTAINS_OBJECT_MEMBER(Gradient_monitoring, 02137)
CONTAINS_OBJECT_MEMBER(Gradient_torque_min, 02138)
CONTAINS_OBJECT_MEMBER(Gradient_torque_max, 02139)
CONTAINS_OBJECT_MEMBER(Gradient_Joint_hardness, 02140)
CONTAINS_OBJECT_MEMBER(Gradient_Start_torque, 02141)
CONTAINS_OBJECT_MEMBER(Gradient_Angle_offset, 02142)
CONTAINS_OBJECT_MEMBER(Yield_control_Start_torque, 02143)
CONTAINS_OBJECT_MEMBER(Yield_control_Step_angle, 02144)
CONTAINS_OBJECT_MEMBER(Yield_control_window_angle, 02145)
CONTAINS_OBJECT_MEMBER(Yield_slope_ratio, 02146)
CONTAINS_OBJECT_MEMBER(Yield_control_Extra_Angle_step, 02147)
CONTAINS_OBJECT_MEMBER(Positioning_Adjustable_limit, 02150)
CONTAINS_OBJECT_MEMBER(Positioning_limit, 02151)
CONTAINS_OBJECT_MEMBER(Snug_gradient_delta_angle, 02152)
CONTAINS_OBJECT_MEMBER(Snug_gradient_delta_torque, 02153)
CONTAINS_OBJECT_MEMBER(Snug_gradient_Torque_limit, 02154)
CONTAINS_OBJECT_MEMBER(Snug_gradient_PVT_distance, 02155)
CONTAINS_OBJECT_MEMBER(Snug_gradient_PVT_interval, 02156)
CONTAINS_OBJECT_MEMBER(Snug_gradient_Compensate, 02157)
CONTAINS_OBJECT_MEMBER(Snug_PVT_Monitoring_min, 02158)
CONTAINS_OBJECT_MEMBER(Snug_PVT_Monitoring_max, 02159)
CONTAINS_OBJECT_MEMBER(Delay_monitoring_after_cycle_start, 02160)
CONTAINS_OBJECT_MEMBER(Trace_type, 02201)
CONTAINS_OBJECT_MEMBER(Coefficient1, 02213)
CONTAINS_OBJECT_MEMBER(Coefficient2, 02214)
CONTAINS_OBJECT_MEMBER(Stage_one_number_of_samples, 02215)
CONTAINS_OBJECT_MEMBER(Stage_two_number_of_samples, 02216)
CONTAINS_OBJECT_MEMBER(Stage_three_number_of_samples, 02217)
CONTAINS_OBJECT_MEMBER(Stage_four_number_of_samples, 02218)
CONTAINS_OBJECT_MEMBER(Tool_latest_Pset_status, 04000)
CONTAINS_OBJECT_MEMBER(Tool_latest_Identifier_status, 04001)
CONTAINS_OBJECT_MEMBER(Tool_lock_unlock_status, 04002)
CONTAINS_OBJECT_MEMBER(Tightening_step_strategy, 05000)
CONTAINS_OBJECT_MEMBER(Step_error_codes, 05001)
CONTAINS_OBJECT_MEMBER(Step_name, 05002)
CONTAINS_OBJECT_MEMBER(Step_Torque_target, 05100)
CONTAINS_OBJECT_MEMBER(Step_Torque_measured_value, 05101)
CONTAINS_OBJECT_MEMBER(Step_Torque_upper_limit, 05102)
CONTAINS_OBJECT_MEMBER(Step_Torque_lower_limit, 05103)
CONTAINS_OBJECT_MEMBER(Step_Angle_target, 05110)
CONTAINS_OBJECT_MEMBER(Step_Angle_target_threshold_torque, 05111)
CONTAINS_OBJECT_MEMBER(Step_Angle_measured_value, 05112)
CONTAINS_OBJECT_MEMBER(Step_Angle_upper_limit, 05113)
CONTAINS_OBJECT_MEMBER(Step_Angle_lower_limit, 05114)
CONTAINS_OBJECT_MEMBER(Step_Current_target, 05120)
CONTAINS_OBJECT_MEMBER(Step_Current_measured_value, 05121)
CONTAINS_OBJECT_MEMBER(Step_Current_upper_limit, 05122)
CONTAINS_OBJECT_MEMBER(Step_Current_lower_limit, 05123)
CONTAINS_OBJECT_MEMBER(Step_Force_target, 05130)
CONTAINS_OBJECT_MEMBER(Step_Force_measured_value, 05131)
CONTAINS_OBJECT_MEMBER(Step_Force_upper_limit, 05132)
CONTAINS_OBJECT_MEMBER(Step_Force_lower_limit, 05133)
CONTAINS_OBJECT_MEMBER(Step_Stroke_target, 05140)
CONTAINS_OBJECT_MEMBER(Step_Stroke_target_threshold_force, 05141)
CONTAINS_OBJECT_MEMBER(Step_Stroke_measured_value, 05142)
CONTAINS_OBJECT_MEMBER(Step_Stroke_upper_limit, 05143)
CONTAINS_OBJECT_MEMBER(Step_Stroke_lower_limit, 05144)
CONTAINS_OBJECT_MEMBER(Step_Start, 05150)
CONTAINS_OBJECT_MEMBER(Step_Stop, 05151)

//CONTAINS_FLAT_MEMBER(numberOfChildren, 09)

CONTAINS_OBJECT_MEMBER(someChildren, M2500N)
END_WSI_SERIALIZATION_OBJECT()



struct FPMessageN2500: FPMessageHeader {
	MID2500NDataNode root;
	FPMessageN2500(int spindle = 0, BOOL fepheader_is_open_protocol = _g_fepheader_is_open_protocol) {
		_mid = 2500;
		_isLoaded = false; 
	}

	bool _isLoaded; 
	static void check(FPMessageN2500 *obj) {
		obj->_isLoaded = true;
	}

	wsi_reenterantgate _gate;

	void loadTorqueControl() {
		const char* initstr = "2221250000100000000000110801001006040000000DS7TRQ010000010100000001012030010100000002010020010100000001010050010100000000010060010100000001010180010100000000020430010100000000010330080320000000.000000010170080320000000.200000010160080320000000.0000000101900903200000030.000000010070080300100004.400000010080110300100009999.000000010090010100000000020030020300100003502002002030010000450200000203001000040020050010300100008020060010300100004020040080300100000.250000020190080300100004.400000010110010100000004010120010100000000010100040100000009999020120040105000009999020130010105000000020100010105000000020150010300100008020160040105000009999020170010105000000021030010100000001020520030110100011850205200101101000200205500201101000037010130040110100001000020560020180000012002056002018000002200210100401101000092.50210200201800000020021000080300100008.000000020540080320000000.2000000101400201000000040020610010600000000020620010100000001020840010105000001020700110300100009999.000000020710080300100002.400000001030010100000001020580010600000001001000010100000002010200010100000000020760010600000000020850010105000000020860010105000001020790010100000001020730080300100002.4000000207200903001000016.000000020770010600000000020780020105000001002060001010000000102059001060000000001027001060000000101028001060000000001029001060000000001030001060000000001035001060000000001031001060000000001034010030010000100.0000000206400101800000050213000201050000045021310080300100000.000000021320010105000000021330040105000009999020910010600000000020800080300100004.0000000208700401050000099990208800101050000010208100903001000016.0000000208900101050000010209000101050000010102100106000000000102500106000000000102300401050000099990102200401101000011920102400201800000010021500010600000000021510080300100000.000000021370010600000000021380080300100000.000000021390110300100009999.0000000214000201050000010021410080300100003.750000021420010105000000021430080300100000.00000002144001010500000002145001010500000002146002018000000500214700101050000000215200201050000020021530080300100000.000000021540080300100000.000000021550010105000000021560010105000000021570010105000000021600010105000000021580080300100000.000000021590080300100000.000000";
		loadTemplate(initstr); 
	}

	void loadTorqueControlAngleMonitoring() {
		const char* initstr = "23672500        000000111201001006040000000DS7TRQ010000010100000001010030190500000002018-12-26:01:17:3801203001010000000201204010030000000351.000000010020010100000002010050010100000001010060010100000001010180010100000000020430010100000001010330080320000000.000000010170080320000000.200000010160080320000000.0000000101900903200000030.000000010070080300100001.000000010080110300100009999.000000010090010100000000020030080300100007.500000020020080300100008.800000020000080300100008.400000020050080300100001.000000020060080300100001.000000020040080300100001.000000020190080300100001.000000010110010100000003010120010100000000010100040100000009999020120040105000009999020130010105000000020100010105000000020150080300100001.68000002016004010500000999902017001010500000002103001010000000102052003011010001100020520010110100020020550020110100003701013002011010000290205600201800000120020560020180000022002101002011010000920210200201800000020021000080300100008.000000020540080320000000.2000000101400201000000040020610010600000000020620010100000001020840010105000001020700110300100009999.000000020710080300100001.000000001030010100000000020580010600000000001000010100000000010200010100000000020760010600000000020850010105000000020860010105000001020790010100000001020730080300100001.000000020720080300100003.360000020770010600000000020780020105000001002060001010000000102059001060000000001027001060000000101028001060000000001029001060000000001030001060000000001035001060000000001031001060000000001034010030010000100.0000000206400101800000010213000201050000045021310080300100000.000000021320010105000000021330040105000009999020910010600000000020800080300100001.000000020870040105000009999020880010105000001020810080300100003.3600000208900101050000010209000101050000010102100106000000000102500106000000000102300401050000099990102200401101000011920102400201800000010021500010600000000021510080300100000.000000021370010600000000021380080300100000.000000021390110300100009999.0000000214000201050000010021410080300100001.000000021420010105000000021430080300100000.0000000214400101050000000214500101050000000214600201800000050021470010105000000020940080300100001.000000020950080300100001.0000000215200201050000020021530080300100000.000000021540080300100000.000000021550010105000000021560010105000000021570010105000000021600010105000000021580080300100000.000000021590080300100000.000000";
		//const char* initstr = "23732500        000000111201001000040000000010000010100000002010030190500000002018-10-10:02:16:4301203001010000000201204010030000000351.000000010020010100000002010050010100000001010060010100000001010180010100000000020430010100000000010330080320000000.000000010170080320000000.200000010160080320000000.2000000101900903200000030.000000010070080300100005.000000010080110300100009999.0000000100900101000000000200300903001000030.0000020200200903001000050.0000000200000903001000040.000000020050080300100005.000000020060080300100003.0000000200400903001000025.000000020190080300100005.000000010110010100000001010120010100000000010100040100000009999020120030105000005000201300101050000010201000101050000000201500903001000025.0000000201600401050000099990201700101050000000210300101000000010205200301101000135102052003011010002140020550020110100003501013002011010000350205600101800000100205600201800000220021010030110100003510210200101800000000210000903001000010.000000020540080320000000.2000000101400201000000040020610010600000000020620010100000001020840010105000001020700110300100009999.000000020710080300100003.000000001030010100000000020580010600000000001000010100000001010200010100000000020760010600000000020850010105000000020860010105000001020790010100000001020730080300100003.0000000207200903001000020.000000020770010600000000020780020105000001002060001010000000102059001060000000001027001060000000101028001060000000001029001060000000001030001060000000001035001060000000001031001060000000001034010030010000100.00000002064001018000000502130002010500000450213100903001000050.000000021320010105000000021330040105000009999020910010600000000020800080300100005.0000000208700401050000099990208800101050000010208100903001000020.0000000208900101050000010209000101050000010102100106000000000102500106000000000102300401050000099990102200301101000035101024002018000000100215000106000000000215100903001000011.076667021370010600000000021380080300100000.000000021390110300100009999.00000002140002010500000100214100903001000025.000000021420010105000000021430080300100000.0000000214400101050000000214500101050000000214600201800000050021470010105000000020940080300100001.000000020950080300100001.0000000215200201050000020021530080300100005.0000000215400903001000050.000000021550010105000000021560010105000000021570010105000000021600010105000000021580080300100005.0000000215900903001000050.000000";
		loadTemplate(initstr);
	}

	void loadAngleControlTorqueMonitoring() {
		const char* initstr = "23732500        000000111201001006040000000DS7TRQ010000010100000001010030190500000002018-12-26:16:50:2501203001010000000201204010030000000351.000000010020010100000004010050010100000000010060010100000001010180010100000000020430010100000000010330080320000000.000000010170080320000000.200000010160080320000000.0000000101900903200000030.000000010070080300100004.200000010080110300100009999.0000000100900101000000000200300903001000040.0000000200200903001000044.0000000200000903001000042.000000020050080300100004.200000020060080300100004.200000020040080300100004.200000020190080300100004.200000010110010100000004010120010100000000010100040100000009999020120040105000009999020130010105000001020100010105000003020150080300100008.400000020160040105000009999020170010105000000021030010100000001020520020110100015002052001011010002002055002011010000370101300401101000010000205600201800000120020560020180000022002101002011010000920210200201800000020021000080300100008.000000020540080320000000.2000000101400201000000040020610010600000000020620010100000001020840010105000001020700110300100009999.000000020710080300100002.520000001030010100000000020580010600000000001000010100000000010200010100000000020760010600000000020850010105000000020860010105000001020790010100000001020730080300100002.5200000207200903001000016.799999020770010600000000020780020105000001002060001010000000102059001060000000001027001060000000101028001060000000001029001060000000001030001060000000001035001060000000001031001060000000001034010030010000100.0000000206400101800000050213000201050000045021310080300100000.000000021320010105000000021330040105000009999020910010600000000020800080300100004.2000000208700401050000099990208800101050000010208100903001000016.7999990208900101050000010209000101050000010102100106000000000102500106000000000102300401050000099990102200401101000011920102400201800000010021500010600000000021510080300100000.000000021370010600000000021380080300100000.000000021390110300100009999.0000000214000201050000010021410080300100003.937500021420010105000000021430080300100000.0000000214400101050000000214500101050000000214600201800000050021470010105000000020940080300100001.000000020950080300100001.0000000215200201050000020021530080300100000.000000021540080300100000.000000021550010105000000021560010105000000021570010105000000021600010105000000021580080300100000.000000021590080300100000.000000";
		loadTemplate(initstr);
	}
	void loadTemplate(const char* initstr) {
		CWsiSerializer<FPMessageN2500> serializer(this, "MN2500");
		IWsiConsumerBase *callback = CreateAPICallback(check);
		_isLoaded = false;
		_gate.lock();
		CFepParser::test(initstr, callback, &serializer);
		_gate.unlock();
		delete callback;
	}

};

BEGIN_WSI_INHERITED_SERIALIZATION_OBJECT(FPMessageHeader, FPMessageN2500)
SET_OBJECT_IDENTIFICATION(MN2500)
CONTAINS_OBJECT_MEMBER(root, M2500N)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(FPMessageN2500)





struct MID2500NTorqueControl: MID2500NDataNode {
	void setBatch_size(unsigned int v) { Batch_size.setValue(v); } unsigned int getBatch_size() { return Batch_size.getValue<unsigned int>(); }
	void setBatch_count(unsigned int v) { Batch_count.setValue(v); } unsigned int getBatch_count() { return Batch_count.getValue<unsigned int>(); }
	void setTightening_program_Number(unsigned int v) { Tightening_program_Number.setValue(v); } unsigned int getTightening_program_Number() { return Tightening_program_Number.getValue<unsigned int>(); }
	void setControl_Tightening_program_Strategy(unsigned int v) { Control_Tightening_program_Strategy.setValue(v); } unsigned int getControl_Tightening_program_Strategy() { return Control_Tightening_program_Strategy.getValue<unsigned int>(); }
	void setTightening_Strategy(unsigned int v) { Tightening_Strategy.setValue(v); } unsigned int getTightening_Strategy() { return Tightening_Strategy.getValue<unsigned int>(); }
	void setTrace_Tool_Start(unsigned int v) { Trace_Tool_Start.setValue(v); } unsigned int getTrace_Tool_Start() { return Trace_Tool_Start.getValue<unsigned int>(); }
	void setMeasure_Torque_at(unsigned int v) { Measure_Torque_at.setValue(v); } unsigned int getMeasure_Torque_at() { return Measure_Torque_at.getValue<unsigned int>(); }
	void setMonitor_Angle_High_limit(unsigned int v) { Monitor_Angle_High_limit.setValue(v); } unsigned int getMonitor_Angle_High_limit() { return Monitor_Angle_High_limit.getValue<unsigned int>(); }
	void setMeasure_Angle_to(unsigned int v) { Measure_Angle_to.setValue(v); } unsigned int getMeasure_Angle_to() { return Measure_Angle_to.getValue<unsigned int>(); }
	void setRehit_Angle(unsigned int v) { Rehit_Angle.setValue(v); } unsigned int getRehit_Angle() { return Rehit_Angle.getValue<unsigned int>(); }
	void setZoom_Step_Speed(unsigned int v) { Zoom_Step_Speed.setValue(v); Zoom_Step_Speed.unit = 101; } unsigned int getZoom_Step_Speed() { return Zoom_Step_Speed.getValue<unsigned int>(); }
	void setErgo_Ramp(unsigned int v) { Ergo_Ramp.setValue(v); } unsigned int getErgo_Ramp() { return Ergo_Ramp.getValue<unsigned int>(); }
	void setMonitor_End(unsigned int v) { Monitor_End.setValue(v); } unsigned int getMonitor_End() { return Monitor_End.getValue<unsigned int>(); }
	void setMax_Coherent_NOK(unsigned int v) { Max_Coherent_NOK.setValue(v); } unsigned int getMax_Coherent_NOK() { return Max_Coherent_NOK.getValue<unsigned int>(); }
	void setHigh_Speed_Rundown_Speed(unsigned int v) { High_Speed_Rundown_Speed.setValue(v); } unsigned int getHigh_Speed_Rundown_Speed() { return High_Speed_Rundown_Speed.getValue<unsigned int>(); }
	void setHigh_Speed_Rundown_Interval(unsigned int v) { High_Speed_Rundown_Interval.setValue(v); } unsigned int getHigh_Speed_Rundown_Interval() { return High_Speed_Rundown_Interval.getValue<unsigned int>(); }
	void setHigh_Speed_Rundown_Ramp_at(unsigned int v) { High_Speed_Rundown_Ramp_at.setValue(v); } unsigned int getHigh_Speed_Rundown_Ramp_at() { return High_Speed_Rundown_Ramp_at.getValue<unsigned int>(); }
	void setTool_type(unsigned int v) { Tool_type.setValue(v); } unsigned int getTool_type() { return Tool_type.getValue<unsigned int>(); }
	void setAngle_target(unsigned int v) { Angle_target.setValue(v); } unsigned int getAngle_target() { return Angle_target.getValue<unsigned int>(); }
	void setAngle_upper_limit(unsigned int v) { Angle_upper_limit.setValue(v); } unsigned int getAngle_upper_limit() { return Angle_upper_limit.getValue<unsigned int>(); }
	void setAngle_lower_limit(unsigned int v) { Angle_lower_limit.setValue(v); } unsigned int getAngle_lower_limit() { return Angle_lower_limit.getValue<unsigned int>(); }
	void setAngle_Max_Rundown(unsigned int v) { Angle_Max_Rundown.setValue(v); } unsigned int getAngle_Max_Rundown() { return Angle_Max_Rundown.getValue<unsigned int>(); }
	void setAngle_Min_Rundown(unsigned int v) { Angle_Min_Rundown.setValue(v); } unsigned int getAngle_Min_Rundown() { return Angle_Min_Rundown.getValue<unsigned int>(); }
	void setRundown_Angle(unsigned int v) { Rundown_Angle.setValue(v); } unsigned int getRundown_Angle() { return Rundown_Angle.getValue<unsigned int>(); }
	void setStep_Speed(unsigned int v, int step) { Step_Speed[step].setValue(v); Step_Speed[step].unit = 101; Step_Speed[step].step = step + 1; } unsigned int getStep_Speed(int step) { return Step_Speed[step].getValue<unsigned int>(); }
	void setSoft_start_speed(unsigned int v) { Soft_start_speed.setValue(v); } unsigned int getSoft_start_speed() { return Soft_start_speed.getValue<unsigned int>(); }
	void setStep_Ramp(unsigned int v, int step) { Step_Ramp[step].setValue(v); Step_Ramp[step].step = step + 1; } unsigned int getStep_Ramp(int step) { return Step_Ramp[step].getValue<unsigned int>(); }
	void setRotate_Direction(unsigned int v) { Rotate_Direction.setValue(v); } unsigned int getRotate_Direction() { return Rotate_Direction.getValue<unsigned int>(); }
	void setNumber_of_selftap_windows(unsigned int v) { Number_of_selftap_windows.setValue(v); } unsigned int getNumber_of_selftap_windows() { return Number_of_selftap_windows.getValue<unsigned int>(); }
	void setNecking_drop_torque_from_peak(float v) { Necking_drop_torque_from_peak.setValue(v); } float getNecking_drop_torque_from_peak() { return Necking_drop_torque_from_peak.getValue<float>(); }
	void setPrevail_comp_point_angle(unsigned int v) { Prevail_comp_point_angle.setValue(v); } unsigned int getPrevail_comp_point_angle() { return Prevail_comp_point_angle.getValue<unsigned int>(); }
	void setNumber_of_prevail_windows(unsigned int v) { Number_of_prevail_windows.setValue(v); } unsigned int getNumber_of_prevail_windows() { return Number_of_prevail_windows.getValue<unsigned int>(); }
	void setSelftap_monitor_interval(unsigned int v) { Selftap_monitor_interval.setValue(v); } unsigned int getSelftap_monitor_interval() { return Selftap_monitor_interval.getValue<unsigned int>(); }
	void setPrevail_Torque_Delay(unsigned int v) { Prevail_Torque_Delay.setValue(v); } unsigned int getPrevail_Torque_Delay() { return Prevail_Torque_Delay.getValue<unsigned int>(); }
	void setPrevail_Torque_Monitor_Interval(unsigned int v) { Prevail_Torque_Monitor_Interval.setValue(v); } unsigned int getPrevail_Torque_Monitor_Interval() { return Prevail_Torque_Monitor_Interval.getValue<unsigned int>(); }
	void setPost_View_Torque_Monitor_Min_Start(unsigned int v) { Post_View_Torque_Monitor_Min_Start.setValue(v); } unsigned int getPost_View_Torque_Monitor_Min_Start() { return Post_View_Torque_Monitor_Min_Start.getValue<unsigned int>(); }
	void setPost_View_Torque_Monitor_Min_Interval(unsigned int v) { Post_View_Torque_Monitor_Min_Interval.setValue(v); } unsigned int getPost_View_Torque_Monitor_Min_Interval() { return Post_View_Torque_Monitor_Min_Interval.getValue<unsigned int>(); }
	void setPost_View_Torque_Monitor_Max_Start(unsigned int v) { Post_View_Torque_Monitor_Max_Start.setValue(v); } unsigned int getPost_View_Torque_Monitor_Max_Start() { return Post_View_Torque_Monitor_Max_Start.getValue<unsigned int>(); }
	void setPost_View_Torque_Monitor_Max_Interval(unsigned int v) { Post_View_Torque_Monitor_Max_Interval.setValue(v); } unsigned int getPost_View_Torque_Monitor_Max_Interval() { return Post_View_Torque_Monitor_Max_Interval.getValue<unsigned int>(); }
	void setLoosening_speed(unsigned int v) { Loosening_speed.setValue(v); } unsigned int getLoosening_speed() { return Loosening_speed.getValue<unsigned int>(); }
	void setLoosening_ramp(unsigned int v) { Loosening_ramp.setValue(v); } unsigned int getLoosening_ramp() { return Loosening_ramp.getValue<unsigned int>(); }
	void setSpeed_unit(unsigned int v) { Speed_unit.setValue(v); } unsigned int getSpeed_unit() { return Speed_unit.getValue<unsigned int>(); }
	void setFour_stage_soft_start_angle(unsigned int v) { Four_stage_soft_start_angle.setValue(v); } unsigned int getFour_stage_soft_start_angle() { return Four_stage_soft_start_angle.getValue<unsigned int>(); }
	void setFour_stage_first_target_angle_min(unsigned int v) { Four_stage_first_target_angle_min.setValue(v); } unsigned int getFour_stage_first_target_angle_min() { return Four_stage_first_target_angle_min.getValue<unsigned int>(); }
	void setFour_stage_first_target_angle_max(unsigned int v) { Four_stage_first_target_angle_max.setValue(v); } unsigned int getFour_stage_first_target_angle_max() { return Four_stage_first_target_angle_max.getValue<unsigned int>(); }
	void setGradient_Joint_hardness(unsigned int v) { Gradient_Joint_hardness.setValue(v); } unsigned int getGradient_Joint_hardness() { return Gradient_Joint_hardness.getValue<unsigned int>(); }
	void setGradient_Angle_offset(unsigned int v) { Gradient_Angle_offset.setValue(v); } unsigned int getGradient_Angle_offset() { return Gradient_Angle_offset.getValue<unsigned int>(); }
	void setYield_control_Step_angle(unsigned int v) { Yield_control_Step_angle.setValue(v); } unsigned int getYield_control_Step_angle() { return Yield_control_Step_angle.getValue<unsigned int>(); }
	void setYield_control_window_angle(unsigned int v) { Yield_control_window_angle.setValue(v); } unsigned int getYield_control_window_angle() { return Yield_control_window_angle.getValue<unsigned int>(); }
	void setYield_slope_ratio(unsigned int v) { Yield_slope_ratio.setValue(v); } unsigned int getYield_slope_ratio() { return Yield_slope_ratio.getValue<unsigned int>(); }
	void setYield_control_Extra_Angle_step(unsigned int v) { Yield_control_Extra_Angle_step.setValue(v); } unsigned int getYield_control_Extra_Angle_step() { return Yield_control_Extra_Angle_step.getValue<unsigned int>(); }
	void setSnug_gradient_delta_angle(unsigned int v) { Snug_gradient_delta_angle.setValue(v); } unsigned int getSnug_gradient_delta_angle() { return Snug_gradient_delta_angle.getValue<unsigned int>(); }
	void setSnug_gradient_PVT_distance(unsigned int v) { Snug_gradient_PVT_distance.setValue(v); } unsigned int getSnug_gradient_PVT_distance() { return Snug_gradient_PVT_distance.getValue<unsigned int>(); }
	void setSnug_gradient_PVT_interval(unsigned int v) { Snug_gradient_PVT_interval.setValue(v); } unsigned int getSnug_gradient_PVT_interval() { return Snug_gradient_PVT_interval.getValue<unsigned int>(); }
	void setSnug_gradient_Compensate(unsigned int v) { Snug_gradient_Compensate.setValue(v); } unsigned int getSnug_gradient_Compensate() { return Snug_gradient_Compensate.getValue<unsigned int>(); }
	void setDelay_monitoring_after_cycle_start(unsigned int v) { Delay_monitoring_after_cycle_start.setValue(v); } unsigned int getDelay_monitoring_after_cycle_start() { return Delay_monitoring_after_cycle_start.getValue<unsigned int>(); }

	void setCycle_Tool_Start(float v) { Cycle_Tool_Start.setValue(v); } float getCycle_Tool_Start() { return Cycle_Tool_Start.getValue<float>(); }
	void setRemove_fastener_limit(float v) { Remove_fastener_limit.setValue(v); } float getRemove_fastener_limit() { return Remove_fastener_limit.getValue<float>(); }
	void setTool_Idle_time(float v) { Tool_Idle_time.setValue(v); } float getTool_Idle_time() { return Tool_Idle_time.getValue<float>(); }
	void setEnd_Time(float v) { End_Time.setValue(v); } float getEnd_Time() { return End_Time.getValue<float>(); }
	void setTight_time_out_sec(float v) { Tight_time_out_sec.setValue(v); } float getTight_time_out_sec() { return Tight_time_out_sec.getValue<float>(); }
	void setMeasured_Delay(float v) { Measured_Delay.setValue(v); } float getMeasured_Delay() { return Measured_Delay.getValue<float>(); }
	void setDs_Tuning_value(float v) { Ds_Tuning_value.setValue(v); } float getDs_Tuning_value() { return Ds_Tuning_value.getValue<float>(); }
	void setTorque_final_target(float v) { Torque_final_target.setValue(v); } float getTorque_final_target() { return Torque_final_target.getValue<float>(); }
	void setTorque_final_upper_limit(float v) { Torque_final_upper_limit.setValue(v); } float getTorque_final_upper_limit() { return Torque_final_upper_limit.getValue<float>(); }
	void setTorque_final_lower_limit(float v) { Torque_final_lower_limit.setValue(v); } float getTorque_final_lower_limit() { return Torque_final_lower_limit.getValue<float>(); }
	void setTorque_first_target(float v) { Torque_first_target.setValue(v); } float getTorque_first_target() { return Torque_first_target.getValue<float>(); }
	void setTorque_cycle_start(float v) { Torque_cycle_start.setValue(v); } float getTorque_cycle_start() { return Torque_cycle_start.getValue<float>(); }
	void setTorque_cycle_complete(float v) { Torque_cycle_complete.setValue(v); } float getTorque_cycle_complete() { return Torque_cycle_complete.getValue<float>(); }
	void setAngle_target_threshold_torque_cycle_end(float v) { Angle_target_threshold_torque_cycle_end.setValue(v); } float getAngle_target_threshold_torque_cycle_end() { return Angle_target_threshold_torque_cycle_end.getValue<float>(); }
	void setTorque_Rundown_complete_torque(float v) { Torque_Rundown_complete_torque.setValue(v); } float getTorque_Rundown_complete_torque() { return Torque_Rundown_complete_torque.getValue<float>(); }
	void setSoft_start_time(float v) { Soft_start_time.setValue(v); } float getSoft_start_time() { return Soft_start_time.getValue<float>(); }
	void setSelftap_Max_Torque(float v) { Selftap_Max_Torque.setValue(v); } float getSelftap_Max_Torque() { return Selftap_Max_Torque.getValue<float>(); }
	void setSelftap_Min_Torque(float v) { Selftap_Min_Torque.setValue(v); } float getSelftap_Min_Torque() { return Selftap_Min_Torque.getValue<float>(); }
	void setPrevail_Torque_Max(float v) { Prevail_Torque_Max.setValue(v); } float getPrevail_Torque_Max() { return Prevail_Torque_Max.getValue<float>(); }
	void setPrevail_Torque_Min(float v) { Prevail_Torque_Min.setValue(v); } float getPrevail_Torque_Min() { return Prevail_Torque_Min.getValue<float>(); }
	void setPost_View_Torque_Min(float v) { Post_View_Torque_Min.setValue(v); } float getPost_View_Torque_Min() { return Post_View_Torque_Min.getValue<float>(); }
	void setPost_View_Torque_Max(float v) { Post_View_Torque_Max.setValue(v); } float getPost_View_Torque_Max() { return Post_View_Torque_Max.getValue<float>(); }
	void setLoosening_limit_torque(float v) { Loosening_limit_torque.setValue(v); } float getLoosening_limit_torque() { return Loosening_limit_torque.getValue<float>(); }
	void setFour_stage_soft_start_angle_torque_max(float v) { Four_stage_soft_start_angle_torque_max.setValue(v); } float getFour_stage_soft_start_angle_torque_max() { return Four_stage_soft_start_angle_torque_max.getValue<float>(); }
	void setGradient_torque_min(float v) { Gradient_torque_min.setValue(v); } float getGradient_torque_min() { return Gradient_torque_min.getValue<float>(); }
	void setGradient_torque_max(float v) { Gradient_torque_max.setValue(v); } float getGradient_torque_max() { return Gradient_torque_max.getValue<float>(); }
	void setGradient_Start_torque(float v) { Gradient_Start_torque.setValue(v); } float getGradient_Start_torque() { return Gradient_Start_torque.getValue<float>(); }
	void setYield_control_Start_torque(float v) { Yield_control_Start_torque.setValue(v); } float getYield_control_Start_torque() { return Yield_control_Start_torque.getValue<float>(); }
	void setPositioning_limit(float v) { Positioning_limit.setValue(v); } float getPositioning_limit() { return Positioning_limit.getValue<float>(); }
	void setSnug_gradient_delta_torque(float v) { Snug_gradient_delta_torque.setValue(v); } float getSnug_gradient_delta_torque() { return Snug_gradient_delta_torque.getValue<float>(); }
	void setSnug_gradient_Torque_limit(float v) { Snug_gradient_Torque_limit.setValue(v); } float getSnug_gradient_Torque_limit() { return Snug_gradient_Torque_limit.getValue<float>(); }
	void setSnug_PVT_Monitoring_min(float v) { Snug_PVT_Monitoring_min.setValue(v); } float getSnug_PVT_Monitoring_min() { return Snug_PVT_Monitoring_min.getValue<float>(); }
	void setSnug_PVT_Monitoring_max(float v) { Snug_PVT_Monitoring_max.setValue(v); } float getSnug_PVT_Monitoring_max() { return Snug_PVT_Monitoring_max.getValue<float>(); }

	void setTightening_program_Name(const std::string& v) { Tightening_program_Name.setValue<std::string>(v); } std::string getTightening_program_Name() { return Tightening_program_Name.getValue<std::string>(); }

	void setHigh_Speed_Rundown_Used(bool v) { High_Speed_Rundown_Used.setValue<unsigned short>(v ? 1 : 0); } bool getHigh_Speed_Rundown_Used() { return High_Speed_Rundown_Used.getValue<unsigned short>(); }
	void setHigh_Speed_Rundown_Disable_High_Speed_at_NOK(bool v) { High_Speed_Rundown_Disable_High_Speed_at_NOK.setValue<unsigned short>(v ? 1 : 0); } bool getHigh_Speed_Rundown_Disable_High_Speed_at_NOK() { return High_Speed_Rundown_Disable_High_Speed_at_NOK.getValue<unsigned short>(); }
	void setOptions_Soft_Stop(bool v) { Options_Soft_Stop.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Soft_Stop() { return Options_Soft_Stop.getValue<unsigned short>(); }
	void setOptions_Rehit_Detect(bool v) { Options_Rehit_Detect.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Rehit_Detect() { return Options_Rehit_Detect.getValue<unsigned short>(); }
	void setOptions_Torque_less_Target_Detect(bool v) { Options_Torque_less_Target_Detect.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Torque_less_Target_Detect() { return Options_Torque_less_Target_Detect.getValue<unsigned short>(); }
	void setOptions_Lost_trigger_detect(bool v) { Options_Lost_trigger_detect.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Lost_trigger_detect() { return Options_Lost_trigger_detect.getValue<unsigned short>(); }
	void setOptions_Socket_Release_Detect(bool v) { Options_Socket_Release_Detect.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Socket_Release_Detect() { return Options_Socket_Release_Detect.getValue<unsigned short>(); }
	void setOptions_Timeout_detect(bool v) { Options_Timeout_detect.setValue<unsigned short>(v ? 1 : 0); } bool getOptions_Timeout_detect() { return Options_Timeout_detect.getValue<unsigned short>(); }
	void setLock_at_batch_done(bool v) { Lock_at_batch_done.setValue<unsigned short>(v ? 1 : 0); } bool getLock_at_batch_done() { return Lock_at_batch_done.getValue<unsigned short>(); }
	void setNecking_shut_off(bool v) { Necking_shut_off.setValue<unsigned short>(v ? 1 : 0); } bool getNecking_shut_off() { return Necking_shut_off.getValue<unsigned short>(); }
	void setSelftap(bool v) { Selftap.setValue<unsigned short>(v ? 1 : 0); } bool getSelftap() { return Selftap.getValue<unsigned short>(); }
	void setPrevail(bool v) { Prevail.setValue<unsigned short>(v ? 1 : 0); } bool getPrevail() { return Prevail.getValue<unsigned short>(); }
	void setPrevail_Comp(bool v) { Prevail_Comp.setValue<unsigned short>(v ? 1 : 0); } bool getPrevail_Comp() { return Prevail_Comp.getValue<unsigned short>(); }
	void setPost_View_Torque(bool v) { Post_View_Torque.setValue<unsigned short>(v ? 1 : 0); } bool getPost_View_Torque() { return Post_View_Torque.getValue<unsigned short>(); }
	void setGradient_monitoring(bool v) { Gradient_monitoring.setValue<unsigned short>(v ? 1 : 0); } bool getGradient_monitoring() { return Gradient_monitoring.getValue<unsigned short>(); }
	void setPositioning_Adjustable_limit(bool v) { Positioning_Adjustable_limit.setValue<unsigned short>(v ? 1 : 0); } bool getPositioning_Adjustable_limit() { return Positioning_Adjustable_limit.getValue<unsigned short>(); }

	void SetTorqueLimits(float lowerlimit, float threshold, float first_targ, float trqmin, float trq, float trqmax) {
		threshold = std::max(lowerlimit, std::min(threshold, (float)(8.0 / 40.0)*trq));
		setTorque_final_target(trq); 
		setTorque_final_upper_limit(std::max(trqmax, trq + 0.01f));
		setTorque_final_lower_limit(std::max(lowerlimit, trqmin));
		setAngle_target_threshold_torque_cycle_end(threshold);
		float x = std::max(lowerlimit, std::min(threshold, (float)(4.4 / 40.0)*trq));
		setTorque_Rundown_complete_torque(x);
		first_targ = std::max(x, std::min(first_targ, (float)(0.25 / 40.0)*trq));;
		setTorque_first_target(first_targ);
		setTorque_cycle_start(std::min(first_targ, std::max(lowerlimit, std::min(threshold, (float)(4.0 / 40.0)*trq))));
		setTorque_cycle_complete(std::max(lowerlimit, std::min(threshold, (float)(4.0 / 40.0)*trq)));
		setNecking_drop_torque_from_peak(std::max(lowerlimit, (float)(5.0 / 40.0)*trq));
		setSelftap_Min_Torque(std::max(lowerlimit, (float)(2.4 / 40.0)*trq));
		setPrevail_Torque_Max(std::max(lowerlimit, (float)(16.0 / 40.0)*trq));
		setPrevail_Torque_Min(std::max(lowerlimit, (float)(2.4 / 40.0)*trq));
		setPost_View_Torque_Min(std::max(lowerlimit, (float)(4.0 / 40.0)*trq));
		setPost_View_Torque_Max(std::max(lowerlimit, (float)(16.0 / 40.0)*trq));
		setGradient_Start_torque(std::max(lowerlimit, (float)(3.75 / 40.0)*trq));
	}

	void SetBatch(unsigned int batchSize) {
		setBatch_size(batchSize);
		setBatch_count(0);
		setLock_at_batch_done(false); 
	}
};






#endif //FEPTelegramsH


