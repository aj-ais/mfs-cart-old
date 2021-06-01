/*
 * interface for managed code. 
 * declares unmanaged functions that can be called from managed code. 
 * 
 * Author: alex bourakov
 */


extern int g_ds7remoting_success;
extern bool g_shutdown; 


#include "UnmanagedCommon.h"


int _stdcall XStart(const char *szconfig = 0); 
int _stdcall XStop(); 
int _stdcall XChange_IpAddress(const std::string& group_name, const std::string& ipaddress, int index, bool shutdown_if_same = true);
int _stdcall XSend_RundownResults(FPMessageLastPowerFocusResultData998& result, int connector_index, int subscriber_index);

void _stdcall Start_ToolsNet(); 


// Various helper functions. 

std::string __stdcall trim2stdstring(const std::string& str); 
std::string __stdcall split2stdstrings(const std::string& inp_str, char splitter, std::string& out_left); // returns right from splitter. 
BOOL __stdcall check_ipaddress(const std::string& address, int *pport = 0, std::string *paddress = 0, std::string *pstrport = 0); 

SYSTEMTIME __stdcall GetSystemtimeFromYYMMDDHHMMSS(const char* str); 

