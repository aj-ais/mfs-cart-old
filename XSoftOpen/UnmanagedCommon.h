#pragma once

/*
* Author: alex bourakov
*/

#include "stdafx_crt.h" 

#include "FEPTelegrams.h"


extern int g_ds7remoting_success;

extern bool g_shutdown;



extern XRemotingSettings g_remoting_settings;
extern std::unordered_map<std::string, XChangeableAddress> g_producer_settings;


extern std::vector<api_handle> g_api_handles;

extern XFunctionType<XIPCObjectException, int> g_xipcexception_handler;

extern std::string g_controller_name; 
extern std::string g_dataFolder_path;


int Handle_XIPCObjectException(XIPCObjectException& excpt);
int Handle_LogEvent(const std::string& msg);


DWORD WINAPI Check_KeepAlive(LPVOID lpvoid); 
DWORD WINAPI Send_KeepAlive(LPVOID lpvoid);


bool Send_RundownResults(FPMessageLastPowerFocusResultData998& result, int connector, int subscriber); 


void Process_FPMessageStartCommunication(FPMessageStartCommunication *obj); //0001

void Process_FPMessageStopCommunication(FPMessageStopCommunication *obj); //0003

void Process_FPMessageStartAcknowledge(FPMessageStartAcknowledge *obj); //0002

void Process_FPMessageError(FPMessageError *obj); //0004

void Process_FPMessageCommandAccepted(FPMessageCommandAccepted *obj); //0005

void Process_FPMessageParameterSetsUploadRequest(FPMessageParameterSetsUploadRequest *obj); //0010

void Process_FPMessageApplicationParameterUpload(FPMessageApplicationParameterUpload* obj); //0012

void Process_FPMessageApplicationParameterUploadResponse(FPMessageApplicationParameterUploadResponse* obj); //0013

void Process_FPMessageSelectPSet(FPMessageSelectPSet *obj); // 0018

void Process_FPMessageLockAtBatchDoneSubscribe(FPMessageLockAtBatchDoneSubscribe* obj); //0021

void Process_FPMessageApplicationParameterDownload(FPMessageApplicationParameterDownload* obj); // 0025

void Process_FPMessageToolDataRequest(FPMessageToolDataRequest *obj); //0040

void Process_FPMessageToolDataResponse(FPMessageToolDataResponse *obj); //0041

void Process_FPMessageDisableTool(FPMessageDisableTool *obj); //0042

void Process_FPMessageEnableTool(FPMessageEnableTool *obj); //0043

void Process_FPMessageLastPowerFocusResultSubscribe(FPMessageLastPowerFocusResultSubscribe *obj); //0060

void Process_FPMessageLastPowerFocusResultData(FPMessageLastPowerFocusResultData *obj); //0061

void Process_FPMessageApplicationAlarm(FPMessageApplicationAlarm* obj); // 0071 r1

void Process_FPMessageApplicationAlarmAcknowledged(FPMessageApplicationAlarmAcknowledged* obj); // 0074 r1

void Process_FPMessageApplicationAlarmStatus(FPMessageApplicationAlarmStatus* obj); // 0076 r1

void Process_FPMessageLastPowerFocusResultData998(FPMessageLastPowerFocusResultData998 *obj); //0061 r998

void Process_FPMessageLastPowerFocusResultAcknowledge(FPMessageLastPowerFocusResultAcknowledge *obj); //0062

void Process_FPMessageLastPowerFocusResultUnSubscribe(FPMessageLastPowerFocusResultUnSubscribe *obj); //0063

void Process_FPMessageOldPowerFocusResultUploadRequest(FPMessageOldPowerFocusResultUploadRequest *obj); //0064

void Process_FPMessageOldPowerFocusResultRev1(FPMessageOldPowerFocusResultRev1 *obj); // 0065

void Process_FPMessageOldPowerFocusResultRev6(FPMessageOldPowerFocusResultRev6 *obj); // 0065 r6

void Process_FPMessageLastPowerMACSResultSubscribe(FPMessageLastPowerMACSResultSubscribe *obj); // 0105

void Process_FPMessageLastPowerMACSResultStationData(FPMessageLastPowerMACSResultStationData *obj); // 0106

void Process_FPMessageLastPowerMACSResultBoltData(FPMessageLastPowerMACSResultBoltData *obj); //0107

void Process_FPMessageLastPowerMACSResultAcknowledge(FPMessageLastPowerMACSResultAcknowledge *obj); // 0108

void Process_FPMessageIdentificationData(FPMessageIdentificationData *obj); //0150

void Process_FPMessageKeepAlive(FPMessageKeepAlive *obj); //9999

void Process_FPMessageGeneric(FPMessageGeneric *obj); 

bool Process_UploadApplicationParameters(int producer, int spindleNumber, FPMessageApplicationParameterUploadResponse& obj, FPMessageError& err); //0012, 0013

bool Process_DownloadApplicationParameters(int producer, int spindleNumber, int appNumber, std::string xml, FPMessageError& err); // 0025

void Process_DisableTool(int producer, int spindleNumber, FPMessageError& err);
void Process_EnableTool(int producer, int spindleNumber, FPMessageError& err);

void Process_SubscribeLockBatchDone(int producer, int spindleNumber, int revision, FPMessageError& err);
void Process_SubscribeResults(int producer, int spindleNumber, int revision, FPMessageError& err);
void Process_SubscribeApplicationAlarm(bool doSubsribe, int producer, int spindleNumber, FPMessageError& err);
void Process_SubscribeVehicleIDNumber(bool doSubsribe, int producer, int spindleNumber, FPMessageError& err);


void Process_QueryToolData(int producer, int spindleNumber, FPMessageToolDataResponse& obj, FPMessageError& err); //0040, 0041
void Process_SelectPSet(int producer, int spindleNumber, int pset, FPMessageError& err); // 0018



void Process_FPMessage2500(FPMessageN2500 *obj); // 2500






typedef enum _EN_CORE_BASIC_STRATEGY {
	CORE_BASIC_STRATEGY_UNKNOWN = 0,/**< Unknown basic strategy */
	CORE_BASIC_STRATEGY_11_30,      /**< Torque control / angle monitor basic strategy is used */
	CORE_BASIC_STRATEGY_11_50,      /**< Angle control / torque monitor basic strategy is used */
	CORE_BASIC_STRATEGY_LAST
} EN_CORE_BASIC_STRATEGY;

typedef struct _ST_CORE_BASIC_APPLICATION_SETTINGS {
	unsigned long ulSize;

	EN_CORE_BASIC_STRATEGY eStrategy;   /**< Used strategy */

	float flRemFastTorqueLimit;         /**<Remove Fastener Torque limit condition*/
	float flTqHighLimit;                /**< High torque limit for stage 2 */
	float flTqTurnOffStage2;            /**< Turnoff torque for stage 2 */
	float flTqLowLimit;                 /**< Low torque limit for stage 2 */

	float flTqThreshold;                /**< Threshhold torque for stage 2 */
	float flTqTurnOffStage1;            /**< Turnoff torque for stage 1 */
	float flTqTrigger;                  /**< Trigger torque for stage 1 */

	int iAngleLowLimit;       /**< Angle low limit used at 2nd stage*/
	int iShutOffAngle;        /**< Shutoff angle for 2nd stage */
	int iAngleHighLimit;      /**< Angle high limit used at 2nd state */

	signed int iStage1Speed;         /**< Speed for 1st stage [rpm] */
	signed int iStage2Speed;         /**< Speed for 2nd stage  [rpm] */

	int iBackoffSpeed;        /**< Backoff speed [rpm] */
	int iStartingBackOffSpeed; /**< Starting Backoff speed [rpm] */
	int iBackOffMaxTorque;     /**< max. torque in backoff as percentage of cal. torque */
} ST_CORE_BASIC_APPLICATION_SETTINGS;


struct ST_XCORE_BASIC_APPLICATION_SETTINGS: public ST_CORE_BASIC_APPLICATION_SETTINGS {
	ST_XCORE_BASIC_APPLICATION_SETTINGS() {
		memset(this, 0, sizeof(ST_XCORE_BASIC_APPLICATION_SETTINGS));
	}
	ST_XCORE_BASIC_APPLICATION_SETTINGS& operator=(const ST_CORE_BASIC_APPLICATION_SETTINGS& other) {
		(*this) = *(reinterpret_cast<const ST_XCORE_BASIC_APPLICATION_SETTINGS*>(&other));
		return *this;
	}
};

extern FPMessageN2500 g_mid2500rootObj; // template object to set default values at startup time. 
extern FPMessageDSTRParameterSetData g_mid7413rootObj;


void Process_SendPSetLimits(int producer, int spindleNumber, ST_XCORE_BASIC_APPLICATION_SETTINGS& appl, FPMessageError& err);

