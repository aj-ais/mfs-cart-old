/*
 * interface for unmanaged code. 
 * declares managed functions that can be called from unmanaged code. 
 * 
 * Author: alex bourakov
 */

struct FPMessageLastPowerFocusResultData998; 

void __stdcall OnEvent_LogEvent(int connector, int subscriber_index, const std::string& msg); 

void __stdcall OnEvent_ChangeTcpStatus(int connector, int subscriber_index, int status/*0 - disconnected, 1 - connected*/); 

bool __stdcall OnEvent_StartCommunications(int connector, int connection_index); // return defines ACK/NACK to send. 
bool __stdcall OnEvent_StopCommunications(int connector, int connection_index); // return defines ACK/NACK to send. 

bool __stdcall OnEvent_FasteningDataSubscribe(int connector, int connection_index, int request);
bool __stdcall OnEvent_UploadApplicationParameters(int connector, int connection_index, std::string& xml);

bool __stdcall OnEvent_ApplicationAlarm(int connector, int connection_index, int spindle, int ctrl_status, int tool_status, const std::string& error);
bool __stdcall OnEvent_ApplicationAlarmStatus(int connector, int connection_index, int spindle, int status, int ctrl_status, int tool_status, const std::string& error);

bool __stdcall OnEvent_VehicleIDNumber(int connector, int connection_index, int spindle, const std::string& vin, const std::string& ident2, const std::string& ident3, const std::string& ident4);

bool __stdcall OnEvent_IdentifierDownload(int connector, int connection_index, const std::string& id);

bool __stdcall OnEvent_EnableTool(int connector, int connection_index, int tool_index = 0 /*for open protocol it is zero*/);
bool __stdcall OnEvent_DisableTool(int connector, int connection_index, int tool_index = 0 /*for open protocol it is zero*/);

bool __stdcall OnEvent_LastPowerFocusResultSubscribe(int connector, int connection_index, int request);
bool __stdcall OnEvent_SelectPSet(int connector, int connection_index, int pset);
bool __stdcall OnEvent_Request2SendPSetNumbers(int connector, int subscriber_index, std::vector<short>& psets); 
bool __stdcall OnEvent_Request2SendXMLDocumentData(int connector, int subscriber_index, std::string& xml);

bool __stdcall GetDbData(FPMessageLastPowerFocusResultData998& result, double oleDateFrom); 

