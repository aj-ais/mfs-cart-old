/*
 * Author: alex bourakov
 *
 */

#include "stdafx.h"

#include "managedFromUnmanaged.h" 
#include "XSoftOpen.h"

#include "UnmanagedCommon.h"


using namespace XCoreNet; 
using namespace XSoftOpen;


void AssignManaged2Unmanaged(XCOREAPI_SPINDLE_FCRDRESULT^ requestm, FPMessageLastPowerFocusResultData998& requestu); 


void __stdcall OnEvent_LogEvent(int connector, int subscriber_index, const std::string& msg) {
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ msg_m = nullptr;
		CopyUnmanagedString2Managed(msg, msg_m); 
		SoftOpen::g_softopen_object->onLogEvent(connector, subscriber_index, msg_m);
	}
}

void __stdcall OnEvent_ChangeTcpStatus(int connector, int subscriber_index, int status/*0 - disconnected, 1 - connected*/) {
	if(SoftOpen::g_softopen_object != nullptr) {
		SoftOpen::g_softopen_object->onChangeTcpStatus(connector, subscriber_index, status);
	} 
} 

bool __stdcall OnEvent_StartCommunications(int connector, int subscriber_index) {
	bool rc = false; 
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onStartCommunications(connector, subscriber_index);
	}
	return rc; 
}

bool __stdcall OnEvent_StopCommunications(int connector, int subscriber_index) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onStopCommunications(connector, subscriber_index);
	}
	return rc;
}

bool __stdcall OnEvent_FasteningDataSubscribe(int connector, int subscriber_index, int request) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onFasteningDataSubscribe(connector, subscriber_index, request);
	}
	return rc;
}

bool __stdcall OnEvent_UploadApplicationParameters(int connector, int subscriber_index, std::string& xml) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ xml_m = nullptr;
		CopyUnmanagedString2Managed(xml, xml_m);
		rc = SoftOpen::g_softopen_object->onUploadApplicationParameters(connector, subscriber_index, xml_m);
	}
	return rc;
}

bool __stdcall OnEvent_DownloadApplicationParameters(int connector, int subscriber_index, int request) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onDownloadApplicationParameters(connector, subscriber_index, request);
	}
	return rc;
}

bool __stdcall OnEvent_ApplicationAlarm(int connector, int connection_index, int spindle, int ctrl_status, int tool_status, const std::string& error) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ error_m = nullptr;
		CopyUnmanagedString2Managed(error, error_m);
		rc = SoftOpen::g_softopen_object->onApplicationAlarm(connector, connection_index, spindle, ctrl_status, tool_status, error_m);
	}
	return rc;
}
bool __stdcall OnEvent_ApplicationAlarmStatus(int connector, int connection_index, int spindle, int status, int ctrl_status, int tool_status, const std::string& error) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ error_m = nullptr;
		CopyUnmanagedString2Managed(error, error_m);
		rc = SoftOpen::g_softopen_object->onApplicationAlarmStatus(connector, connection_index, spindle, status, ctrl_status, tool_status, error_m);
	}
	return rc;
}
bool __stdcall OnEvent_VehicleIDNumber(int connector, int connection_index, int spindle, const std::string& vin, const std::string& ident2, const std::string& ident3, const std::string& ident4) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ vin_m = nullptr;
		String^ ident2_m = nullptr;
		String^ ident3_m = nullptr;
		String^ ident4_m = nullptr;
		CopyUnmanagedString2Managed(vin, vin_m);
		CopyUnmanagedString2Managed(ident2, ident2_m);
		CopyUnmanagedString2Managed(ident3, ident3_m);
		CopyUnmanagedString2Managed(ident4, ident4_m);
		rc = SoftOpen::g_softopen_object->onVehicleIDNumber(connector, connection_index, spindle, vin_m, ident2_m, ident3_m, ident4_m);
	}
	return rc;
}


bool __stdcall OnEvent_IdentifierDownload(int connector, int subscriber_index, const std::string& id) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ id_m = nullptr; 
		CopyUnmanagedString2Managed(id, id_m); 
		rc = SoftOpen::g_softopen_object->onIdentifierDownload(connector, subscriber_index, id_m);
	}
	return rc;
}

bool __stdcall OnEvent_EnableTool(int connector, int subscriber_index, int tool_index) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onEnableTool(connector, subscriber_index, tool_index);
	}
	return rc;
}

bool __stdcall OnEvent_DisableTool(int connector, int subscriber_index, int tool_index) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onDisableTool(connector, subscriber_index, tool_index);
	}
	return rc;
}

bool __stdcall OnEvent_LastPowerFocusResultSubscribe(int connector, int subscriber_index, int request) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onFasteningDataSubscribe(connector, subscriber_index, request == 0? 2: 3);
	}
	return rc;
}

bool __stdcall OnEvent_SelectPSet(int connector, int subscriber_index, int pset) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		rc = SoftOpen::g_softopen_object->onSelectPSet(connector, subscriber_index, pset);
	}
	return rc;
}

bool __stdcall OnEvent_Request2SendPSetNumbers(int connector, int subscriber_index, std::vector<short>& psets) {
	bool rc = false;
	if(SoftOpen::g_softopen_object != nullptr) {
		array<short>^ psets_m = nullptr;
		rc = SoftOpen::g_softopen_object->onRequest2SendPSetNumbers(connector, subscriber_index, psets_m);
		psets.resize(0); 
		if(psets_m != nullptr) {
			psets.reserve(psets_m->Length);
			for(int j = 0; j < psets_m->Length; ++j) {
				psets.push_back((short)(psets_m[j])); 
			}
		}
	}
	return rc;
}

bool __stdcall OnEvent_Request2SendXMLDocumentData(int connector, int subscriber_index, std::string& xml) {
	bool rc = false;
	if (SoftOpen::g_softopen_object != nullptr) {
		String^ xml_m = nullptr;
		rc = SoftOpen::g_softopen_object->onRequest2SendXMLDocumentData(connector, subscriber_index, xml_m);
		xml.resize(0);
		if (xml_m != nullptr) {
			xml.reserve(xml_m->Length);
			for (int j = 0; j < xml_m->Length; ++j) {
				xml.push_back((char)(xml_m[j]));
			}
		}
	}
	return rc;
}

bool __stdcall GetDbData(FPMessageLastPowerFocusResultData998& result, double oleDateFrom) {
	bool rc = false;
	if(SoftOpen::g_softopen_object != nullptr) {
		if(SoftOpen::g_softopen_object->onGetDbData != nullptr) {
			XCOREAPI_SPINDLE_FCRDRESULT^ requestm = nullptr;
			rc = SoftOpen::g_softopen_object->onGetDbData(requestm, oleDateFrom);
			if(requestm != nullptr) {
				AssignManaged2Unmanaged(requestm, result);
			}
		}
	}
	return rc;
}


