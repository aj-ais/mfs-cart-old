/*
* Author: alex bourakov
*
*/

#pragma unmanaged

#include "stdafx_crt.h" 
#include "OleDate.h"

#pragma warning( disable:4996 )


#include "unmanagedFromManaged.h"
#include "managedFromUnmanaged.h"

#include "UnmanagedCommon.h"


bool __stdcall OnEvent_LastPowerFocusResult(int connector, int subscriber_index, FPMessageLastPowerFocusResultData& result);
bool __stdcall OnEvent_LastPowerFocusResult(int connector, int subscriber_index, FPMessageLastPowerFocusResultData998& result);



int g_ds7remoting_success;

bool g_shutdown;

std::string g_controller_name;
std::string g_dataFolder_path; 


XRemotingSettings g_remoting_settings;
std::unordered_map<std::string, XChangeableAddress> g_producer_settings;

FPMessageStartAcknowledge g_mid002rootObj;
FPMessageN2500 g_mid2500rootObj;
FPMessageDSTRParameterSetData g_mid7413rootObj;




std::vector<api_handle> g_api_handles;

XFunctionType<XIPCObjectException, int> g_xipcexception_handler(Handle_XIPCObjectException);


// Note: MID0002, 0013, 0016, 0062 are implemented as responses in DS7, so QueryObject is needed. 

struct ASubscriptionStatusToolData {
	ASubscriptionStatusToolData() {
		_tooltype = 0;
		_toolMaxTrq = 0;
		_toolMaxSpeed = 0;
		_gearRatio = 0;
		_lastUpdatedPset = -1;
	}

	unsigned int _tooltype;
	float _toolMaxTrq;
	size_t _toolMaxSpeed;
	float _gearRatio;
	int _lastUpdatedPset;

};

struct ASubscriptionStatus {
	bool _isvalid; 
	bool _communicationStarted;
	bool _lockAtBatchDoneSubscribed;
	bool _resultsSubscribed; 
	bool _connected; 
	bool _eventsActive; 
	int _subscriber;
	int _connector;
	std::string _host_name;
	std::string _name; 
	std::string _addr; 
	int _lockatbatchdonerevision;
	int _resultsrevision;
	int _tooldatarevision;
	int _tlssubscriber;
	int _tlsconnector;
	long long _lastactivitytime; 
	long long _lastsentkeepalivetime;
	std::string _tlsname; 
	ASubscriptionStatus(bool connected = false): _connected(connected), _toolsData(nullptr) {
		_isvalid = false; 
		_eventsActive = false; 
		_communicationStarted = false; 
		_lockAtBatchDoneSubscribed = false;
		_resultsSubscribed = false; 
		_subscriber = 0; 
		_connector = 0; 
		_lockatbatchdonerevision = 1;
		_resultsrevision = 1; 
		_tlssubscriber = 0;
		_tlsconnector = 0;
		_tooldatarevision = 5;
		_lastactivitytime = GetDayTimeInMilliseconds();
		_lastsentkeepalivetime = _lastactivitytime; 

		_toolsData = new std::map<int, ASubscriptionStatusToolData>();
	}
	~ASubscriptionStatus() {
		//delete _toolsData; 
	}

	ASubscriptionStatusToolData& getToolData(int toolnumber) {
		if (toolnumber <= 0) {
			toolnumber = 1; 
		}
		std::map<int, ASubscriptionStatusToolData>::iterator iter = _toolsData->find(toolnumber);
		if (iter != _toolsData->end()) {
			return iter->second;
		}
		else {
			_toolsData->insert(std::pair<int, ASubscriptionStatusToolData>(toolnumber, ASubscriptionStatusToolData()));
		}
		return (*_toolsData)[toolnumber];
	}

private: 
	std::map<int, ASubscriptionStatusToolData>* _toolsData;
};

wsi_gate g_mapGate; 
std::map<int, ASubscriptionStatus> g_connectedSubscribers; 


inline int Get_SubscriptionStatusKey(int connector, int subscriber) {
	int akey = connector * 500000 + subscriber * 100;
	return akey; 
}

int Get_SubscriptionStatus(int connector, int subscriber, ASubscriptionStatus& astatus) {
	int akey = Get_SubscriptionStatusKey(connector, subscriber);

	g_mapGate.lock();
	std::map<int, ASubscriptionStatus>::iterator iter = g_connectedSubscribers.find(akey); 
	if (iter != g_connectedSubscribers.end()) {
		astatus = iter->second;
		astatus._isvalid = (astatus._connector == connector && astatus._subscriber == subscriber);
	}
	else {
		astatus = ASubscriptionStatus();
	}
	g_mapGate.unlock();

	return akey;
}




int Get_TlsSubscriptionStatus(ASubscriptionStatus& astatus, bool do_check = false) {
	TLSObject* tlsobj = GetTLSObject2();
	if (tlsobj == 0) {
		astatus = ASubscriptionStatus(); 
		return false; 
	}
	int subscriber = tlsobj->_index;
	int connector = 0;

	std::string name = tlsobj->_connectorname; // it is zero terminated

	int t = 0; // for producers we have OPServer connector, so t will be zero. 
	int x = 0;
	if (sscanf_s(tlsobj->_connectorname, "Tool%d%n", &t, &x) == 1 && x < 7) {
		connector = t;
	} 

	int akey = Get_SubscriptionStatus(connector, subscriber, astatus);

	astatus._tlsconnector = connector; // so connector == 0 for producers, i.e. for Open Protocol servers. 
	astatus._tlssubscriber = subscriber; 
	astatus._tlsname = name; 

	if(do_check) {
		assert(astatus._connector == connector && astatus._subscriber == subscriber && astatus._host_name == name);
	}

	return akey;
}


void Put_Status(const ASubscriptionStatus& astatus) {
	g_mapGate.lock();
	g_connectedSubscribers[Get_SubscriptionStatusKey(astatus._connector, astatus._subscriber)] = astatus;
	g_mapGate.unlock();
}

void UpdateLastActivityTime(ASubscriptionStatus& astatus) {
	astatus._lastactivitytime = GetDayTimeInMilliseconds();
	Put_Status(astatus);
}

void SendNotImplemented(int err_mid, ASubscriptionStatus& astatus) {
	PostObject(FPMessageError(0, err_mid, 99), astatus._subscriber, astatus._host_name.c_str());
}


int Handle_XIPCObjectException(XIPCObjectException& excpt) {
	int not_done = 1;

	int connector = 0;
	if(excpt._index > 0 && !excpt._log_receiver) {
		int t, x;
		switch(excpt._type) {
			case 1: // subscriber.
				if(sscanf_s(excpt._host_name.c_str(), "Tool%d%n", &t, &x) == 1 && x < 7) {
					connector = t;
				}
				not_done = 0;
				break;
			case 2: // producer.
				not_done = 0;
				break;
		}
	}

	if(!not_done) {
		ASubscriptionStatus astatus;
		Get_SubscriptionStatus(connector, excpt._index, astatus);
		if(astatus._connected || excpt._is_connected) {
			astatus._connector = connector;
			astatus._subscriber = excpt._index;
			astatus._host_name = excpt._host_name;
			astatus._name = excpt._name;
			astatus._addr = excpt._addr;
			astatus._connected = excpt._is_connected ? true : false;
			if (!astatus._connected) {
				astatus._communicationStarted = false; 
			}

			Put_Status(astatus);

			OnEvent_ChangeTcpStatus(connector, excpt._index, excpt._is_connected ? 1 : 0);
		}
	}

	return not_done;
}

int Handle_LogEvent(const std::string& msg) {
	ASubscriptionStatus astatus;
	Get_TlsSubscriptionStatus(astatus);
	OnEvent_LogEvent(astatus._connector, astatus._subscriber, msg); 
	return 0;
}

DWORD WINAPI Check_KeepAlive(LPVOID lpvoid) {
	while (g_ds7remoting_success) {
		long long timestamp = GetDayTimeInMilliseconds() - 15000;
		std::vector<ASubscriptionStatus> expired;
		g_mapGate.lock();
		std::map<int, ASubscriptionStatus>::iterator iter = g_connectedSubscribers.begin();
		while (iter != g_connectedSubscribers.end()) {
			if ((*iter).second._lastactivitytime < timestamp) {
				ASubscriptionStatus& st = (*iter).second;
				expired.push_back(st);
				if (!st._connected) {
					g_connectedSubscribers.erase(iter++);
				}
				else {
					++iter; 
				}
			}
			else {
				++iter;
			}
		}
		g_mapGate.unlock();

		PIPCObjInterface ds7remoting = IPCObjectGetInterface();
		std::vector<ASubscriptionStatus>::iterator iter2 = expired.begin();
		while (iter2 != expired.end()) {
			ASubscriptionStatus& st = (*iter2);
			ds7remoting->ShutdownSubscriber(st._host_name, st._name, st._addr, st._subscriber);
			++iter2;
		}

		Sleep(100); 
	}
	return 0; 
}

DWORD WINAPI Send_KeepAlive(LPVOID lpvoid) {
	while(g_ds7remoting_success) {
		long long timestamp = GetDayTimeInMilliseconds() - 12000;
		std::vector<ASubscriptionStatus> expired;
		g_mapGate.lock();
		std::map<int, ASubscriptionStatus>::iterator iter = g_connectedSubscribers.begin();
		while(iter != g_connectedSubscribers.end()) {
			ASubscriptionStatus& st = (*iter).second;
			if(st._connector == 0) {
				if(st._connected) {
					if(st._communicationStarted && st._lastsentkeepalivetime < timestamp) {
						expired.push_back(st);
						st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
					}
					if(!st._communicationStarted) {
						expired.push_back(st);
					}
				}
			}
			++iter;
		}
		g_mapGate.unlock();

		std::vector<ASubscriptionStatus>::iterator iter2 = expired.begin();
		while(iter2 != expired.end()) {
			bool changeTime = false; 
			ASubscriptionStatus& st = (*iter2);
			Get_SubscriptionStatus(st._connector, st._subscriber, st); 
			if(!st._communicationStarted) {
				FPMessageStartCommunication obj; 
				obj.SetSpindleAndRevision(0, 3, 0, TRUE);
				FPMessageStartAcknowledge ack;
				FPMessageError err; 
				if(QueryObject(obj, ack, err, st._subscriber, st._host_name.c_str())) {
					if((err._error == 0 || err._error == 96) && OnEvent_StartCommunications(st._connector, st._subscriber)) {
						changeTime = true;
						g_mapGate.lock();
						g_connectedSubscribers[Get_SubscriptionStatusKey(st._connector, st._subscriber)]._communicationStarted = true;
						g_mapGate.unlock();
					}
				}
				else {
					int error = err._error;
				}
			}
			else {
				FPMessageKeepAlive obj;
				obj.SetSpindleAndRevision();
				if(QueryObject(obj, st._subscriber, st._host_name.c_str())) {
					changeTime = true;
				}
			}
			if(changeTime) {
				g_mapGate.lock();
				st = g_connectedSubscribers[Get_SubscriptionStatusKey(st._connector, st._subscriber)];
				st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
				st._lastactivitytime = st._lastsentkeepalivetime;
				g_connectedSubscribers[Get_SubscriptionStatusKey(st._connector, st._subscriber)] = st;
				g_mapGate.unlock();
			}
			++iter2;
		}

		Sleep(100);
	}
	return 0;
}




void Generic_Process_FPMessage(std::function<void(ASubscriptionStatus&)> proc) {
	ASubscriptionStatus astatus;
	Get_TlsSubscriptionStatus(astatus);
	if (astatus._communicationStarted) {
		proc(astatus);
		UpdateLastActivityTime(astatus);
	}
}




bool Send_RundownResults(FPMessageLastPowerFocusResultData998& result, int connector, int subscriber) {
	ASubscriptionStatus astatus;
	Get_SubscriptionStatus(connector, subscriber, astatus);
	FPMessageLastPowerFocusResultAcknowledge ack;
	bool data_sent = false; 
	if (astatus._communicationStarted) {
		if (astatus._resultsSubscribed) {
			result.SetSpindleAndRevision(0, astatus._resultsrevision);
			switch (astatus._resultsrevision) {
				case 1:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 2:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData02&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 3:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData03&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 4:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData04&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 5:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData05&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 6:
					data_sent = QueryObject((FPMessageLastPowerFocusResultData06&)result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				case 998:
					data_sent = QueryObject(result, ack, astatus._subscriber, astatus._host_name.c_str());
					break;
				default:
					break;
			}
			if (data_sent) {
				UpdateLastActivityTime(astatus);
			}
		}
	}
	return data_sent; 
}



void Process_QueryToolData(int producer, int spindleNumber, FPMessageToolDataResponse& obj, FPMessageError& err) {
	ASubscriptionStatus st; 
	Get_SubscriptionStatus(0, producer, st); 
	obj = *(FPMessageToolDataResponse*)GetRootSerializer((FPMessageToolDataResponse*)0).get_inner_ptr();
	err = FPMessageError(); 
	if(st._connected) {
		int tooldatarevision = st._tooldatarevision;
		FPMessageToolDataRequest req(spindleNumber, tooldatarevision);
		if(QueryObject(req, obj, err, st._subscriber, st._host_name.c_str())) {
			if ((err._error == 97 || err._error == 79) && tooldatarevision > 2) {
				tooldatarevision = 2;
				req.SetSpindleAndRevision(0, tooldatarevision);
				QueryObject(req, obj, err, st._subscriber, st._host_name.c_str()); 
			}
			Get_SubscriptionStatus(0, producer, st);
			st._tooldatarevision = tooldatarevision;
			st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
			ASubscriptionStatusToolData& td = st.getToolData(spindleNumber);
			if (tooldatarevision < 3) {
				td._tooltype = obj._tool_type; // Not AC tool
				switch (td._tooltype) {
				case 2: case 4: obj._tool_max_torque = (obj._calvalue100 * 9) / 10; break;
				case 6: case 8: obj._tool_max_torque = (obj._calvalue100 * 95) / 100; break;
				case 10: default: obj._tool_max_torque = (obj._calvalue100 * 98) / 100; break;
				}
			}
			else {
				td._tooltype = 0; // take tool type from MID 2500
			}
			td._toolMaxTrq = obj._tool_max_torque / 100.0f;
			td._gearRatio = obj._gear_ratio / 100.0f; 
			//double ratio = obj._gear_ratio / 6000.0; // 60 * 100
			//st._toolMaxSpeed = 600.0 / ratio; 
			td._toolMaxSpeed = -1.9408 * (obj._gear_ratio / 100.0) - 0.5617 * td._toolMaxTrq + 27.5829 * obj._tool_type + 495.1568;
			Put_Status(st);
		}
		else {
			err._error = 1;
		}
	}
	else {
		err._error = 1;
	}
}

template<typename T, typename R>
void Process_GenericRequest(int producer, T& req, R& resp, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	err = FPMessageError();
	if(st._connected) {
		if(QueryObject(req, resp, err, st._subscriber, st._host_name.c_str())) {
			Get_SubscriptionStatus(0, producer, st);
			st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
			Put_Status(st);
		}
		else {
			err._error = 1;
		}
	}
	else {
		err._error = 1;
	}
}

template<typename T>
void Process_GenericRequest(int producer, T& req, FPMessageError& err) {
	FPMessageCommandAccepted ok;
	Process_GenericRequest(producer, req, ok, err); 
	if(ok._cmd_mid != req._mid) {
		if(err._error == 0) {
			err._error = 1;
		}
	}
}

template<typename T, typename R>
void Process_SpecificRequest(ASubscriptionStatus& st, int spindleNumber, T& req, R& rsp, FPMessageError& err) {
	FPMessageApplicationAlarmAcknowledged m074;
	FPMessageApplicationAlarm m071;
	err = FPMessageError();
	if (st._connected) {
		if (QueryObject(req, m071, m074, rsp, err, st._subscriber, st._host_name.c_str())) {
			Get_SubscriptionStatus(0, st._subscriber, st);
			st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
			st._eventsActive = true;
			Put_Status(st);
		}
		else {
			err._error = 1;
		}
		int spn[2];
		int rev[2];
		int ack[2];
		m071.GetSpindleAndRevision(spn[0], rev[0], ack[0]);
		m074.GetSpindleAndRevision(spn[1], rev[1], ack[1]);
		int station[2];
		station[0] = m071.Station();
		station[1] = m074.Station();
		if (rev[0] > 0 || spn[0] == spindleNumber || station[0] > 0) {
			AlarmGroupResponse(st, m071);
			err._error = -1;
			OSSleep(200);
		}
		else
		if (rev[1] > 0 || spn[1] == spindleNumber || station[1] > 0) {
			AlarmGroupResponse(st, m074);
			err._error = -1;
			OSSleep(200);
		}
	}
	else {
		err._error = 1;
	}
}

template<typename T>
void Process_SpecificRequest(int producer, int spindleNumber, T& req, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	FPMessageCommandAccepted ok;
	Process_SpecificRequest(st, spindleNumber, req, ok, err);
	if (err._error == -1) {
		err._error = 0; 
	}
	else
	if (ok._cmd_mid && ok._cmd_mid != req._mid) {
		if (err._error == 0) {
			err._error = 1;
			std::ostringstream ostr; 
			ostr << "proto???expected: ACK for MID" << req._mid << ", received: ACK for MID" << ok._cmd_mid;
			OnEvent_LogEvent(st._connector, st._subscriber, ostr.str());
		}
	}
}

template<typename T, typename R>
void Process_SpecificRequest(int producer, int spindleNumber, T& req, R& rsp, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	Process_SpecificRequest(st, spindleNumber, req, rsp, err);
}

void AlarmGroupResponse(ASubscriptionStatus& st, FPMessageHeader& original) {
	int spn;
	int rev;
	int ack;
	original.GetSpindleAndRevision(spn, rev, ack);
	int station = original.Station();
	switch (original._mid) {
	case 71: {
		FPMessageMID072 response(spn, rev, ack, station);
		PostObject(response, st._subscriber, st._host_name.c_str());
		break;
	}
	case 74: {
		FPMessageMID075 response(spn, rev, ack, station);
		PostObject(response, st._subscriber, st._host_name.c_str());
		break;
	}
	case 76: {
		FPMessageMID077 response(spn, rev, ack, station);
		PostObject(response, st._subscriber, st._host_name.c_str());
		break;
	}
	}
	Get_SubscriptionStatus(0, st._subscriber, st);
	st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
	Put_Status(st);
}

void Process_SelectPSet(int producer, int spindleNumber, int pset, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	if (pset < 0) {
		pset = st.getToolData(spindleNumber)._lastUpdatedPset;
	}
	if (pset >= 0) {
		FPMessageSelectPSet req(spindleNumber, pset);
		Process_SpecificRequest(producer, spindleNumber, req, err);
		if (err._error == 0) {
			Get_SubscriptionStatus(0, producer, st);
			st.getToolData(spindleNumber)._lastUpdatedPset = pset;
			Put_Status(st);
		}
	}
	else {
		err._error = 1;
		OnEvent_LogEvent(0, producer, "an attempt to send a negative pset");
	}
}
bool Process_UploadApplicationParameters(int producer, int spindleNumber, FPMessageApplicationParameterUploadResponse& obj, FPMessageError& err) {
	ASubscriptionStatus astatus;
	Get_SubscriptionStatus(0, producer, astatus);
	obj = *(FPMessageApplicationParameterUploadResponse*)GetRootSerializer((FPMessageApplicationParameterUploadResponse*)0).get_inner_ptr();
	err = FPMessageError();
	bool data_sent = false;
	if (astatus._connected) {
		if (astatus._lockAtBatchDoneSubscribed) {
			int lockatbatchdonerevision = astatus._lockatbatchdonerevision;
			FPMessageApplicationParameterUpload req(12, spindleNumber, lockatbatchdonerevision, 1);
			data_sent = QueryObject(req, obj, err, astatus._subscriber, astatus._host_name.c_str());
			if (data_sent) {
				UpdateLastActivityTime(astatus);
			}
		}
		else {
			PostObject(FPMessageError(91, 12), astatus._subscriber, astatus._host_name.c_str());
		}
	}
	else {
		err._error = 1;
	}
	return data_sent;
}
bool Process_DownloadApplicationParameters(int producer, int spindleNumber, int appNumber, std::string xml, FPMessageError& err) {
	ASubscriptionStatus astatus;
	Get_SubscriptionStatus(0, producer, astatus);
	err = FPMessageError();
	bool data_sent = false;
	if (astatus._connected) {
		FPMessageApplicationParameterDownload req(25, spindleNumber, 1, appNumber, xml);
		data_sent = QueryObject(req, err, astatus._subscriber, astatus._host_name.c_str());
		if (data_sent) {
			UpdateLastActivityTime(astatus);
		}
	}
	else {
		err._error = 1;
	}
	return data_sent;
}
void Process_DisableTool(int producer, int spindleNumber, FPMessageError& err) {
	FPMessageDisableTool req(spindleNumber);
	Process_SpecificRequest(producer, spindleNumber, req, err);
}
void Process_EnableTool(int producer, int spindleNumber, FPMessageError& err) {
	FPMessageEnableTool req(spindleNumber);
	Process_SpecificRequest(producer, spindleNumber, req, err);
}
void Process_SubscribeLockBatchDone(int producer, int spindleNumber, int revision, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	FPMessageLockAtBatchDoneSubscribe req(spindleNumber, revision);
	Process_SpecificRequest(producer, spindleNumber, req, err);
	st._lockAtBatchDoneSubscribed = true;
	st._lockatbatchdonerevision = revision;
	Put_Status(st);
}
void Process_SubscribeResults(int producer, int spindleNumber, int revision, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	if (st._name == "DSTR" && st._tooldatarevision > 2 && st.getToolData(spindleNumber)._tooltype == 99) {
		FPMessageSubscribeData req(7402, spindleNumber, 2);
		Process_GenericRequest(producer, req, err);
	}
	else {
		FPMessageLastPowerFocusResultSubscribe req(spindleNumber, revision, 0);
		Process_GenericRequest(producer, req, err);
	}
}
void Process_SendPSetLimitsDSTR(ASubscriptionStatus& st, int producer, int spindleNumber, ST_XCORE_BASIC_APPLICATION_SETTINGS& appl, FPMessageError& err) {
	//Process_DisableTool(producer, err); 
	//if(err._error) {
	//	return; 
	//}

	ASubscriptionStatusToolData& td = st.getToolData(spindleNumber);

	unsigned int tool_type = td._tooltype;

	FPMessageDSTRParameterSetData* mid7413Obj = new FPMessageDSTRParameterSetData(spindleNumber);

	FPMessageDSTRParameterSetData& mid7413rootObj = *mid7413Obj;

	FPMessageDSTRParametersRequest req(spindleNumber);
	if (appl.eStrategy == CORE_BASIC_STRATEGY_11_50) {
		req._CyclePsetnumber = 2;
	}

	if(appl.iStage2Speed > 0 || tool_type != 0) {

		Process_SpecificRequest(producer, spindleNumber, req, *mid7413Obj, err);
		if (err._error == -1) {
			Process_SpecificRequest(producer, spindleNumber, req, *mid7413Obj, err);
		}
		if (!err._error) {
			Get_SubscriptionStatus(0, producer, st);
			Put_Status(st);
			g_mid7413rootObj._gate.lock();
			g_mid7413rootObj = mid7413rootObj;
			g_mid7413rootObj._gate.unlock();
		}
		else {
			g_mid7413rootObj._gate.lock();
			mid7413rootObj = g_mid7413rootObj;
			g_mid7413rootObj._gate.unlock();
		}

		g_mid7413rootObj._gate.lock();
		if (!err._error) {
			g_mid7413rootObj = mid7413rootObj;
		}
		else {
			mid7413rootObj = g_mid7413rootObj;
		}
		g_mid7413rootObj._gate.unlock();

		err._error = 0;


		FPMessageDSTRParameterSetDataChange* mid7414Obj = mid7413Obj;

		mid7414Obj->SetSpindleAndRevision(spindleNumber, 2);

		mid7414Obj->_SpindleToolnumber = spindleNumber;

		mid7414Obj->_Maxangle = appl.iAngleHighLimit * 10;
		mid7414Obj->_Minangle = appl.iAngleLowLimit * 10;

		switch (appl.eStrategy) {
		case CORE_BASIC_STRATEGY_UNKNOWN:
		case CORE_BASIC_STRATEGY_11_30:
			mid7414Obj->_Targettorque = appl.flTqTurnOffStage2 * 100;
			mid7414Obj->_Tighteningstrategytype = "1";
			mid7414Obj->_Maxtorque = std::min(appl.flTqHighLimit, appl.flTqTurnOffStage2 * 1.15f) * 100;
			mid7414Obj->_Mintorque = std::max(appl.flTqLowLimit, appl.flTqTurnOffStage2 * 0.88f) * 100;
			mid7414Obj->_SafetyAbortangle = (appl.iAngleHighLimit * 1.01f) * 10;
			mid7414Obj->_Anglethreshold = std::max(std::min(appl.flTqThreshold, appl.flTqTurnOffStage2 * 0.6f), appl.flTqTurnOffStage2 * 0.3f) * 100;
			break;
		case CORE_BASIC_STRATEGY_11_50:
			mid7414Obj->_Targetangle = appl.iShutOffAngle * 10;
			mid7414Obj->_Tighteningstrategytype = "3";
			mid7414Obj->_SafetyAborttorque = std::min(appl.flTqHighLimit * 1.01f, td._toolMaxTrq) * 100;
			mid7414Obj->_Maxtorque = appl.flTqHighLimit * 100;
			mid7414Obj->_Mintorque = appl.flTqLowLimit * 100;
			mid7414Obj->_Anglethreshold = std::max(std::min(appl.flTqThreshold, appl.flTqLowLimit * 0.45f), appl.flTqLowLimit * 0.075f) * 100;
			break;
		}

		float finalTrqMaxSpeed = 50.2632 - 0.2333 * td._toolMaxTrq + 1.5921 * appl.flTqTurnOffStage2;
		if (finalTrqMaxSpeed > appl.iStage2Speed) {
			finalTrqMaxSpeed = appl.iStage2Speed; 
		}
		if (finalTrqMaxSpeed < 10) {
			finalTrqMaxSpeed = 10;
		}

		if (td._toolMaxSpeed > 10) {
			mid7414Obj->_Speed = (finalTrqMaxSpeed / td._toolMaxSpeed) * 100;
			//if (mid7414Obj->_Speed < 10) {
			//	mid7414Obj->_Speed = 10;
			//}
		}

		mid7414Obj->_mid = 7414;
		Process_SpecificRequest(producer, spindleNumber, *mid7414Obj, err);
		mid7413Obj->_mid = 7413;
	}


	Get_SubscriptionStatus(0, producer, st);
	if (td._lastUpdatedPset != req._CyclePsetnumber) {
		td._lastUpdatedPset = req._CyclePsetnumber;
		Put_Status(st);
	}

	delete mid7413Obj;
}
void Process_SendPSetLimits(int producer, int spindleNumber, ST_XCORE_BASIC_APPLICATION_SETTINGS& appl, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st); 
	if(st._connected) {
		if (st._name == "DSTR") {
			Process_SendPSetLimitsDSTR(st, producer, spindleNumber, appl, err);
			return; 
		}
		//Process_DisableTool(producer, err); 
		//if(err._error) {
		//	return; 
		//}

		ASubscriptionStatusToolData& td = st.getToolData(spindleNumber);

		unsigned int tool_type = td._tooltype;

		FPMessageN2500* mid2500Obj = new FPMessageN2500();

		FPMessageN2500 &mid2500rootObj = *mid2500Obj;

		if(tool_type == 0) {
			FPMessageRequestData req(2501, 1, 2);
			Process_SpecificRequest(producer, spindleNumber, req, *mid2500Obj, err);
			if (err._error == -1) {
				Process_SpecificRequest(producer, spindleNumber, req, *mid2500Obj, err);
			}
			if(!err._error) {
				tool_type = ((MID2500NTorqueControl&)mid2500Obj->root).getTool_type();
				Get_SubscriptionStatus(0, producer, st);
				td._tooltype = tool_type;
				//st._toolMaxSpeed = -2.2374 * (st._gearRatio) - 0.3066 * st._toolMaxTrq + 13.6802 * st._tooltype + 583.0809;
				Put_Status(st);
			}
			else {
				tool_type = 2; 
			}
			err._error = 0;
		}

		g_mid2500rootObj._gate.lock();

		//appl.eStrategy = CORE_BASIC_STRATEGY_UNKNOWN; 

		if(appl.eStrategy == CORE_BASIC_STRATEGY_11_30) {
			if(((MID2500NTorqueControl*)&g_mid2500rootObj.root)->getControl_Tightening_program_Strategy() != 2) {
				g_mid2500rootObj.loadTorqueControlAngleMonitoring();
			}
		}
		else 
		if(appl.eStrategy == CORE_BASIC_STRATEGY_11_50) {
			if(((MID2500NTorqueControl*)&g_mid2500rootObj.root)->getControl_Tightening_program_Strategy() != 4) {
				g_mid2500rootObj.loadAngleControlTorqueMonitoring();
			}
		}
		else {
			if(((MID2500NTorqueControl*)&g_mid2500rootObj.root)->getControl_Tightening_program_Strategy() != 1) {
				g_mid2500rootObj.loadTorqueControl();
			}
		}

		g_mid2500rootObj._mid = 2500;

		mid2500rootObj = g_mid2500rootObj;

		g_mid2500rootObj._gate.unlock();

		MID2500NTorqueControl* trqObj = (MID2500NTorqueControl*)&mid2500rootObj.root;

		unsigned int tightening_strategy = trqObj->getTightening_Strategy();
		unsigned int control_strategy = trqObj->getControl_Tightening_program_Strategy(); 

		trqObj->SetTorqueLimits(td._toolMaxTrq * 0.01f, appl.flTqThreshold, appl.flTqTurnOffStage1, appl.flTqLowLimit, appl.flTqTurnOffStage2, std::min(td._toolMaxTrq, appl.flTqHighLimit));
		trqObj->SetBatch(0);

		unsigned int finalTrqMaxSpeed = 50.2632 - 0.2333 * td._toolMaxTrq + 1.5921 * appl.flTqTurnOffStage2;
		if(finalTrqMaxSpeed < 10) {
			finalTrqMaxSpeed = 10;
		}

		if(tightening_strategy == 0) { // 1 stage
			trqObj->setStep_Speed(std::min((unsigned int)appl.iStage2Speed, finalTrqMaxSpeed), 0);
			trqObj->setStep_Speed(0, 1);
		}
		else {
			if(td._toolMaxSpeed > 0) {
				int maxStage2Speed = (int)std::floor(0.35 * td._toolMaxSpeed);
				if(maxStage2Speed < appl.iStage2Speed) {
					appl.iStage2Speed = maxStage2Speed;
				}
			}
			trqObj->setStep_Speed(std::min((unsigned int)appl.iStage2Speed, finalTrqMaxSpeed), 1);
			trqObj->setStep_Speed(appl.iStage1Speed, 0);
		}

		if(control_strategy == 2) {
			trqObj->setAngle_upper_limit(appl.iAngleHighLimit);
			trqObj->setAngle_lower_limit(appl.iAngleLowLimit);

			trqObj->setTightening_program_Name("DS7TRQANG"); 
		}
		else
		if(control_strategy == 4) {
			trqObj->setAngle_upper_limit(appl.iAngleHighLimit);
			trqObj->setAngle_target(appl.iShutOffAngle); 
			trqObj->setAngle_lower_limit(appl.iAngleLowLimit);

			trqObj->setTightening_program_Name("DS7ANGTRQ");
		}
		else {
			trqObj->setTightening_program_Name("DS7TRQ"); 
		}

		trqObj->setZoom_Step_Speed((unsigned int)std::floor(0.05 * (double)td._toolMaxSpeed + 0.5));

		trqObj->setTool_type(tool_type);
		//trqObj->Time_of_last_change_in_tightening_program.Erase();
		trqObj->Time_of_last_change_in_tightening_program.setValue(GetDBDateStringFromOleDate(GetOleCurrentDate()));

		trqObj->setTightening_program_Number(1); 

		Process_SpecificRequest(producer, spindleNumber, mid2500rootObj, err);

		Get_SubscriptionStatus(0, producer, st);
		if (td._lastUpdatedPset != 1) {
			td._lastUpdatedPset = 1;
			Put_Status(st);
		}

		delete mid2500Obj;
	}
}

void Process_FPMessageStartCommunication(FPMessageStartCommunication *obj) { //0001
	ASubscriptionStatus astatus;
	Get_TlsSubscriptionStatus(astatus);
	if (astatus._communicationStarted) {
		PostObject(FPMessageError(71, 1), astatus._subscriber, astatus._host_name.c_str());
	}
	else
	if (OnEvent_StartCommunications(astatus._connector, astatus._subscriber)) {
		astatus._communicationStarted = true;

		Put_Status(astatus);

		FPMessageStartAcknowledge ack;
		ack._controller_name = g_controller_name;
		ack._cell_id = astatus._connector;
		ack._channel_id = astatus._subscriber;
		ack._supplier_code = "SXW";
		ack.SetSpindleAndRevision(0, 3);
		PostObject(ack, astatus._subscriber, astatus._host_name.c_str());
	}
}


void Process_FPMessageStartAcknowledge(FPMessageStartAcknowledge *obj) { //0002
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageStopCommunication(FPMessageStopCommunication *obj) { //0003
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		astatus._communicationStarted = false;
		astatus._resultsSubscribed = false;

		Put_Status(astatus);

		if (!obj->Noack()) PostObject(FPMessageCommandAccepted(3), astatus._subscriber, astatus._host_name.c_str());

		OnEvent_StopCommunications(astatus._connector, astatus._subscriber);
	});
}
void Process_FPMessageError(FPMessageError *obj) { //0004
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageCommandAccepted(FPMessageCommandAccepted *obj) { //0005
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageParameterSetsUploadRequest(FPMessageParameterSetsUploadRequest *obj) { //0010 
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		std::vector<short> psets;
		if(OnEvent_Request2SendPSetNumbers(astatus._connector, astatus._subscriber, psets)) { 
			if(psets.size()) {
				char *spsets = new char[psets.size() * 3 + 10];
				for(size_t j = 0, k = 0; j < psets.size(); ++j, k += 3) {
					sprintf(&spsets[k], "%03d", (int)psets[j]);
				}
				FPMessageParameterSetsUploadResponse resp; 
				resp._parameter_sets = spsets; 
				resp._number = psets.size(); 
				PostObject(resp, astatus._subscriber, astatus._host_name.c_str());
				delete[] spsets;
			}
			else {
				PostObject(FPMessageError(0, 10), astatus._subscriber, astatus._host_name.c_str());
			}
		}
		else {
			PostObject(FPMessageError(0, 10), astatus._subscriber, astatus._host_name.c_str());
		}	
	});
}
void Process_FPMessageApplicationParameterUpload(FPMessageApplicationParameterUpload* obj) { //0012
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
			if (!obj->Noack()) {
				PostObject(FPMessageCommandAccepted(12), astatus._subscriber, astatus._host_name.c_str());
			}
		});
}
void Process_FPMessageApplicationParameterUploadResponse(FPMessageApplicationParameterUploadResponse* obj) { //0013
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (OnEvent_UploadApplicationParameters(astatus._connector, astatus._subscriber, obj->_xml_document_data))
			if (!obj->Noack()) {
				PostObject(FPMessageCommandAccepted(13), astatus._subscriber, astatus._host_name.c_str());
			}
		});
}
/*void Process_FPMessageApplicationParameterUpload(FPMessageApplicationParameterUpload* obj) { //0012 
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		std::string xml_document_data;
		if (OnEvent_Request2SendXMLDocumentData(astatus._connector, astatus._subscriber, xml_document_data)) {
			if (xml_document_data.length()) {
				char* sxmldocumentdata = new char[xml_document_data.length()];
				for (size_t j = 0, k = 0; j < xml_document_data.size(); ++j, ++k) {
					sprintf(&sxmldocumentdata[k], "%c", (int)xml_document_data[j]);
				}
				FPMessageApplicationParameterUploadAcknowledge resp;
				resp._xml_document_data = sxmldocumentdata;
				PostObject(resp, astatus._subscriber, astatus._host_name.c_str());
				delete[] sxmldocumentdata;
			}
			else {
				PostObject(FPMessageError(0, 12), astatus._subscriber, astatus._host_name.c_str());
			}
		}
		else {
			PostObject(FPMessageError(0, 12), astatus._subscriber, astatus._host_name.c_str());
		}
		});
}*/
void Process_FPMessageSelectPSet(FPMessageSelectPSet *obj) { // 0018
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (OnEvent_SelectPSet(astatus._connector, astatus._subscriber, obj->_PSet)) {
			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(18), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			PostObject(FPMessageError(3, 18), astatus._subscriber, astatus._host_name.c_str());
		}
	});
}
void Process_FPMessageLockAtBatchDoneSubscribe(FPMessageLockAtBatchDoneSubscribe* obj) { //0021
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (astatus._lockAtBatchDoneSubscribed) {
			PostObject(FPMessageError(90, 21), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			astatus._lockAtBatchDoneSubscribed = true;
			astatus._lockatbatchdonerevision = obj->Revision();

			Put_Status(astatus);

			if (!obj->Noack()) {
				PostObject(FPMessageCommandAccepted(21), astatus._subscriber, astatus._host_name.c_str());
			}
		}
		});
}
void Process_FPMessageApplicationParameterDownload(FPMessageApplicationParameterDownload* obj) { // 0025
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		});
}
void Process_FPMessageToolDataRequest(FPMessageToolDataRequest *obj) { //0040
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		PostObject(FPMessageToolDataResponse(), astatus._subscriber, astatus._host_name.c_str());
	});
}
void Process_FPMessageToolDataResponse(FPMessageToolDataResponse *obj) { //0041
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		PostObject(FPMessageToolDataResponse(), astatus._subscriber, astatus._host_name.c_str());
	});
}
void Process_FPMessageDisableTool(FPMessageDisableTool *obj) { //0042
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (OnEvent_DisableTool(astatus._connector, astatus._subscriber)) {
			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(42), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			PostObject(FPMessageError(0, 42), astatus._subscriber, astatus._host_name.c_str());
		}
	});
}
void Process_FPMessageEnableTool(FPMessageEnableTool *obj) { //0043
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (OnEvent_EnableTool(astatus._connector, astatus._subscriber)) {
			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(43), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			PostObject(FPMessageError(3, 43), astatus._subscriber, astatus._host_name.c_str());
		}
	});
}
void Process_FPMessageLastPowerFocusResultSubscribe(FPMessageLastPowerFocusResultSubscribe *obj) { //0060
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (astatus._resultsSubscribed) {
			PostObject(FPMessageError(9, 60), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			astatus._resultsSubscribed = true;
			astatus._resultsrevision = obj->Revision();

			Put_Status(astatus);

			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(60), astatus._subscriber, astatus._host_name.c_str());

			OnEvent_FasteningDataSubscribe(astatus._connector, astatus._subscriber, 1);
		}
	});
}
void Process_FPMessageLastPowerFocusResultData(FPMessageLastPowerFocusResultData *obj) { //0061
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		OnEvent_LastPowerFocusResult(astatus._connector, astatus._subscriber, *obj);
		PostObject(FPMessageLastPowerFocusResultAcknowledge(), astatus._subscriber, astatus._host_name.c_str());
	});
}
void Process_FPMessageLastPowerFocusResultData998(FPMessageLastPowerFocusResultData998 *obj) { //0061 r998
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		OnEvent_LastPowerFocusResult(astatus._connector, astatus._subscriber, *obj);
		PostObject(FPMessageLastPowerFocusResultAcknowledge(), astatus._subscriber, astatus._host_name.c_str());
	});
}
void Process_FPMessageLastPowerFocusResultAcknowledge(FPMessageLastPowerFocusResultAcknowledge *obj) { //0062
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageLastPowerFocusResultUnSubscribe(FPMessageLastPowerFocusResultUnSubscribe *obj) { //0063
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (!astatus._resultsSubscribed) {
			PostObject(FPMessageError(9, 63), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			astatus._resultsSubscribed = false;
			astatus._resultsrevision = obj->Revision();

			Put_Status(astatus);

			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(63), astatus._subscriber, astatus._host_name.c_str());

			OnEvent_FasteningDataSubscribe(astatus._connector, astatus._subscriber, 0);
		}
	});
}
void Process_FPMessageOldPowerFocusResultUploadRequest(FPMessageOldPowerFocusResultUploadRequest *obj) { //0064
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (!obj->Noack()) {
			SendNotImplemented(105, astatus);
		}
	});
}
void Process_FPMessageOldPowerFocusResultRev1(FPMessageOldPowerFocusResultRev1 *obj) { // 0065
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageOldPowerFocusResultRev6(FPMessageOldPowerFocusResultRev6 *obj) { // 0065 r6
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}

void Process_SubscribeVehicleIDNumber(bool doSubsribe, int producer, int spindleNumber, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	if (doSubsribe) {
		FPMessageMID051 req(spindleNumber);
		FPMessageApplicationAlarmStatus m076;
		FPMessageCommandAccepted ok;
		err = FPMessageError();
		if (st._connected) {
			if (QueryObject(req, m076, ok, err, st._subscriber, st._host_name.c_str())) {
				Get_SubscriptionStatus(0, producer, st);
				st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
				st._eventsActive = true;
				Put_Status(st);
			}
			else {
				err._error = 1;
			}
			int spn;
			int rev;
			int ack;
			m076.GetSpindleAndRevision(spn, rev, ack);
			int station = m076.Station();
			if (rev > 0 || spn == spindleNumber || station > 0) {
				AlarmGroupResponse(st, m076);
			}
			else
			if (ok._cmd_mid != req._mid) {
				if (err._error == 0) {
					err._error = 1;
				}
			}
		}
		else {
			err._error = 1;
		}
	}
	else {
		FPMessageMID054 req(spindleNumber);
		Process_GenericRequest(producer, req, err);
		Get_SubscriptionStatus(0, producer, st);
		st._eventsActive = false;
		Put_Status(st);
	}
}

void Process_FPMessageVehicleIDNumber(FPMessageMID052* obj) { // 0052 r1
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		int spindle;
		int revision;
		int noack;
		obj->GetSpindleAndRevision(spindle, revision, noack);
		int station = obj->Station();
		if (!noack) {
			FPMessageMID053 response(spindle, revision, noack, station);
			PostObject(response, astatus._subscriber, astatus._host_name.c_str());
		}
		if (spindle == 0) {
			spindle = station;
		}
		OnEvent_VehicleIDNumber(astatus._connector, astatus._subscriber, spindle, obj->_VINnumber, obj->_IdentifierResultPart2, obj->_IdentifierResultPart3, obj->_IdentifierResultPart4);
	});
}



void Process_SubscribeApplicationAlarm(bool doSubsribe, int producer, int spindleNumber, FPMessageError& err) {
	ASubscriptionStatus st;
	Get_SubscriptionStatus(0, producer, st);
	if (doSubsribe) {
		FPMessageMID070 req(spindleNumber);
		FPMessageApplicationAlarmStatus m076; 
		FPMessageCommandAccepted ok;
		err = FPMessageError();
		if (st._connected) {
			if (QueryObject(req, m076, ok, err, st._subscriber, st._host_name.c_str())) {
				Get_SubscriptionStatus(0, producer, st);
				st._lastactivitytime = st._lastsentkeepalivetime = GetDayTimeInMilliseconds();
				st._eventsActive = true; 
				Put_Status(st);
			}
			else {
				err._error = 1;
			}
			int spn;
			int rev; 
			int ack; 
			m076.GetSpindleAndRevision(spn, rev, ack);
			int station = m076.Station();
			if (rev > 0 || spn == spindleNumber || station > 0) {
				AlarmGroupResponse(st, m076);
			}
			else
			if (ok._cmd_mid != req._mid) {
				if (err._error == 0) {
					err._error = 1;
				}
			}
		}
		else {
			err._error = 1;
		}
	}
	else {
		FPMessageMID073 req(spindleNumber);
		Process_GenericRequest(producer, req, err);
		Get_SubscriptionStatus(0, producer, st);
		st._eventsActive = false;
		Put_Status(st);
	}
}

void Process_FPMessageApplicationAlarm(FPMessageApplicationAlarm* obj) { // 0071 r1
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		int spindle;
		int revision;
		int noack;
		obj->GetSpindleAndRevision(spindle, revision, noack);
		int station = obj->Station(); 
		if (!noack) {
			AlarmGroupResponse(astatus, *obj);
		}
		if (spindle == 0) {
			spindle = station; 
		}
		OnEvent_ApplicationAlarm(astatus._connector, astatus._subscriber, spindle, obj->_controllerReadyStatus, obj->_toolReadyStatus, obj->_errorCode);
	});
}

void Process_FPMessageApplicationAlarmAcknowledged(FPMessageApplicationAlarmAcknowledged* obj) { // 0074 r1
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		int spindle;
		int revision;
		int noack;
		obj->GetSpindleAndRevision(spindle, revision, noack);
		if (!noack) {
			AlarmGroupResponse(astatus, *obj);
		}
	});
}

void Process_FPMessageApplicationAlarmStatus(FPMessageApplicationAlarmStatus* obj) { // 0076 r1
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		int spindle;
		int revision;
		int noack;
		obj->GetSpindleAndRevision(spindle, revision, noack);
		int station = obj->Station();
		if (!noack) {
			AlarmGroupResponse(astatus, *obj);
		}
		if (spindle == 0) {
			spindle = station;
		}
		OnEvent_ApplicationAlarmStatus(astatus._connector, astatus._subscriber, spindle, obj->_alarmIsActive, obj->_controllerReadyStatus, obj->_toolReadyStatus, obj->_errorCode);
	});
}



void Process_FPMessageLastPowerMACSResultSubscribe(FPMessageLastPowerMACSResultSubscribe *obj) { // 0105
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (!obj->Noack()) {
			SendNotImplemented(105, astatus);
		}
	});
}
void Process_FPMessageLastPowerMACSResultStationData(FPMessageLastPowerMACSResultStationData *obj) { // 0106
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageLastPowerMACSResultBoltData(FPMessageLastPowerMACSResultBoltData *obj) { //0107
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageLastPowerMACSResultAcknowledge(FPMessageLastPowerMACSResultAcknowledge *obj) { // 0108
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
	});
}
void Process_FPMessageIdentificationData(FPMessageIdentificationData *obj) { //0150
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if (OnEvent_IdentifierDownload(astatus._connector, astatus._subscriber, obj->_Identification)) {
			if (!obj->Noack()) PostObject(FPMessageCommandAccepted(150), astatus._subscriber, astatus._host_name.c_str());
		}
		else {
			PostObject(FPMessageError(0, 150), astatus._subscriber, astatus._host_name.c_str());
		}
	});
}
void Process_FPMessageKeepAlive(FPMessageKeepAlive *obj) { // 9999
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if(astatus._connector > 0) {
			PostObject(*obj, astatus._subscriber, astatus._host_name.c_str());
		}
	});
}
void Process_FPMessageGeneric(FPMessageGeneric *obj) { // Any
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		SendNotImplemented(obj->_mid, astatus);
	});
}
void Process_FPMessage2500(FPMessageN2500 *obj) { // 2500
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		if(!obj->Noack()) PostObject(FPMessageCommandAccepted(obj->_mid), astatus._subscriber, astatus._host_name.c_str());
	});
}
void Process_FPMessageRequestData(FPMessageRequestData *obj) { // 0006
	Generic_Process_FPMessage([obj](ASubscriptionStatus& astatus) {
		PostObject(FPMessageError(0, obj->_mid, 77), astatus._subscriber, astatus._host_name.c_str());
	});
}

