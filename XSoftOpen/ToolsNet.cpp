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

#include "ToolsNet.h"

#include <winsock2.h>
#include <MSWSOCK.H>

#include <iostream>
#include <fstream>


IWsiStorage *g_pstRundownQueue; // The permanent queue for rundown results.
CToolsNetCyclesCtl g_stRundownQueue_Control;
wsi_gate g_stRundownQueue_Gate; 


std::string g_defaultIpaddress; // set from the host application. 


int  g_iPortNumber;
char g_ipAddress[32]; // Server IP address
int  g_SystemType;
int  g_SystemNum;
int  g_StationNum;


int  g_iPortNumberIni;
char g_ipAddressIni[32];
DATE g_dtLastRundownDateIni = GetOleCurrentDate();


//MessageStationHeader
bool g_SendStationInfo = false;
bool g_AllocateConsole = false;
char g_szComputerName[MAX_COMPUTERNAME_LENGTH * 2 + 1];
char g_ipAddressCtrl[32]; // Controller IP address
AnsiString g_SpindleCollection = "00011234567890123456789012345000100011234567890123456789012345";
int g_SpindleCount = 1;



DWORD g_dwWaittime = 24000;


std::function<void(FPMessageLastPowerFocusResultData998& result)> g_signalNewRundownAvailable = [](FPMessageLastPowerFocusResultData998& result) {};






//  Conversion factors for units from Nm
#define TORQUEUNITS_NM   1
#define TORQUEUNITS_FTLB 0.737562149
#define TORQUEUNITS_INLB 8.85074579
#define TORQUEUNITS_KGCM 10.1971621
#define TORQUEUNITS_DNM  0.1
#define TORQUEUNITS_KNM  0.001
#define TORQUEUNITS_INOZ 141.611933
#define TORQUEUNITS_KGM  0.101971621

//  Index for which torque is currently being used in system 
#define TORQUEUNITS_USING_NM   0   
#define TORQUEUNITS_USING_FTLB 1
#define TORQUEUNITS_USING_INLB 2
#define TORQUEUNITS_USING_KGCM 3
#define TORQUEUNITS_USING_DNM  4
#define TORQUEUNITS_USING_KNM  5
#define TORQUEUNITS_USING_INOZ 6
#define TORQUEUNITS_USING_KGM  7

// 
//  Convert torque value from N*m to another unit
// 
FLOAT ConvertTorqueValueBack(FLOAT fValue, int iSystemUnits) {
	switch(iSystemUnits) {
		case TORQUEUNITS_USING_NM: break;
		case TORQUEUNITS_USING_FTLB: fValue = (float)((double)fValue / TORQUEUNITS_FTLB); break;
		case TORQUEUNITS_USING_INLB: fValue = (float)((double)fValue / TORQUEUNITS_INLB); break;
		case TORQUEUNITS_USING_KGCM: fValue = (float)((double)fValue / TORQUEUNITS_KGCM); break;
		case TORQUEUNITS_USING_DNM: fValue = (float)((double)fValue / TORQUEUNITS_DNM); break;
		case TORQUEUNITS_USING_KNM: fValue = (float)((double)fValue / TORQUEUNITS_KNM); break;
		case TORQUEUNITS_USING_INOZ: fValue = (float)((double)fValue / TORQUEUNITS_INOZ); break;
		case TORQUEUNITS_USING_KGM: fValue = (float)((double)fValue / TORQUEUNITS_KGM); break;
	}

	return fValue;
}





AnsiString CheckBufferText(const char * aInputString, const int aSize, bool aInFront) {
	char szOutputString[512];
	int iLen = strlen(aInputString);
	int diff = aSize - iLen;
	if(diff > 0) {
		if(aInFront) {
			memset(szOutputString, ' ', diff);
			memcpy(szOutputString + diff, aInputString, iLen);
		}
		else {   // put spaces at the end of the string.
			memcpy(szOutputString, aInputString, iLen);
			memset(szOutputString + iLen, ' ', diff);
		}

		szOutputString[aSize] = 0;
	}
	else {
		// return original string if Length >= Size needed.
		// may need to deal with the Length > the size needed.
		strcpy(szOutputString, aInputString);
	}


	return AnsiString(szOutputString);
}




struct TNDataMessageHeader {
	unsigned short byteOrderMark; // 0xACDC = Little Endian
	unsigned int messageFormat; // 100 = Protocol Buffer (proto2). 200 = JSON. 
	unsigned int messageId; // 1000 = Controller Information. 1100 = Subscribe. 1200 = Unsubscribe. 2000 = Acknowledge. 3000 = KeepAlive. 4000 = Program Tightening. 4100 = Program Press. 4200 = Program Fluid. 4300 = Program Other Data. 4400 = Batch Sequence Program 5000 = Result Tightening. 5100 = Result Press. 5200 = Result Fluid. 5300 = Result Other Data. 5400 = Batch Sequence Result 6000 = Event. 7000 = Tool.
	unsigned int protocolVersionMajor;
	unsigned int protocolVersionMinor;
	unsigned int protocolVersionPatch;
	unsigned int dynamicHeaderSize;
	unsigned int messageSize;


	TNDataMessageHeader() {
		Init(); 
	}

	TNDataMessageHeader(int aLength, int aMID) {
		Init(); 
		messageId = aMID; 
		messageSize = aLength; 
	}

	int Init() {
		memset(this, 0, (char*)&messageSize - (char*)&byteOrderMark + sizeof(messageSize));
		byteOrderMark = 0xACDC;
		messageFormat = 100;
	}
};

struct TNDataControllerInformation {
	unsigned int systemType; 
	unsigned int identifier; 
	std::string name;
	std::string softwareVersion; 
	unsigned int keepaliveInterval; 
};



struct MessageHeader {
	char mLength[4];
	char mMID[2];

	MessageHeader() {
		mLength[0] = 0; 
		mMID[0] = 0;
	}

	MessageHeader(int aLength, int aMID) {
		sprintf(mLength, "%04d", aLength);
		sprintf(mMID, "%02d", aMID);

	}
	int Length2Send() {
		AnsiString szTemp(mLength, 4);
		int ilen = atoi(szTemp.c_str()) + 4;

		assert(strlen((char*)this) == ilen);

		return ilen;
	}
};

struct MessageHeaderExtended: public MessageHeader {
	char mIdentifier[5];
	MessageHeaderExtended() {
		mIdentifier[0] = 0;
	}
};


struct MessageEnd {
	char mNull;
	MessageEnd() : mNull(0) {
	}
	void reset() { 
		mNull = 0; 
	}
};

struct MessageKeepAlive: public MessageHeader {
	char mIdentifier[5];
	MessageEnd mEnd;
	MessageKeepAlive(int aIDnum) : MessageHeader(7, 6) {
		sprintf(mIdentifier, "%05d", aIDnum);

		mEnd.reset();
	}
};


struct MessageAcknowledge {
	MessageHeader mHeader;
	char mIdentifier[5];
	char mCurrrentTime[14];
	char mErrorCode[3];
	MessageEnd mEnd;

	MessageAcknowledge() {
		memset(this, 0, sizeof(MessageAcknowledge));
	}

	MessageAcknowledge(int aIDnum, const char * aCurrrentTime, int aError) : mHeader(24, 5) {
		sprintf(mIdentifier, "%05d", aIDnum);
		memcpy(mCurrrentTime, aCurrrentTime, sizeof(mCurrrentTime));
		sprintf(mErrorCode, "%03d", aError);

		mEnd.reset();  // overwritten by sprintf
	}
	MessageAcknowledge(char aIDnum[5], const char* aCurrrentTime, int aError) : mHeader(24, 5) {
		memcpy(mIdentifier, aIDnum, sizeof(mIdentifier));
		if (strlen(aCurrrentTime) == 12) {
			memcpy(mCurrrentTime + 2, aCurrrentTime, 12);
			mCurrrentTime[0] = '2';
			mCurrrentTime[1] = '0';
		}
		else {
			memcpy(mCurrrentTime, aCurrrentTime, sizeof(mCurrrentTime));
		}
		sprintf(mErrorCode, "%03d", aError);

		mEnd.reset();  // overwritten by sprintf
	}


};



struct MessagePIMRequest {
	MessageHeader mHeader;
	char mIdentifier[5];
	char mSytemType[4];    	// default = 4121   (Cooper's Address)
	char mSytemNum[4];
	char mStationNum[4];
	MessageEnd mEnd;

	MessagePIMRequest() { 
	}

	MessagePIMRequest(int aIDnum, int iSysType, int iSysNum, int iStationNum) : mHeader(19, 7) {
		sprintf(mIdentifier, "%05d", aIDnum);
		sprintf(mSytemType, "%04d", iSysType);
		sprintf(mSytemNum, "%04d", iSysNum);
		sprintf(mStationNum, "%04d", iStationNum);

		mEnd.reset();  // overwritten by sprintf
	}

};



struct MessagePIMInfoTele {
	MessageHeader mHeader;
	char mIdentifier[5];
	char mResultSeq[5];
	char mEventSeq[5];
	char mIPAddress[15];
	char mPortNum[5];
	MessageEnd mEnd;

	MessagePIMInfoTele() { 
	}


	MessagePIMInfoTele(int aIDnum, int aResultSeq, int aEventSeq, char * aIPAddress, int aPortNum) : mHeader(37, 8) {
		sprintf(mIdentifier, "%05d", aIDnum);
		sprintf(mResultSeq, "%05d", aResultSeq);
		sprintf(mEventSeq, "%05d", aEventSeq);
		memset(mIPAddress, ' ', sizeof(mIPAddress));
		AnsiString addr(aIPAddress);
		memcpy(mIPAddress + sizeof(mIPAddress) - addr.GetLength(), aIPAddress, addr.GetLength());
		sprintf(mPortNum, "%05d", aPortNum);

		mEnd.reset();  // overwritten by sprintf
	}

};

struct MessageSystemHeader {
	MessageHeader mHeader;
	char mIdentifier[5];
	char mSystemType[4];
	char mSystemNum[4];
	char mIPAddress[15];
	char mSystemName[25];
	char mSpare[2];
	MessageEnd mEnd;

	MessageSystemHeader() { 
	}


	MessageSystemHeader(int aIDnum, int aSysType, int aSysNum, char * aIPAddress, char * aSystemName) : mHeader(57, 1) {
		sprintf(mIdentifier, "%05d", aIDnum);
		sprintf(mSystemType, "%04d", aSysType);
		sprintf(mSystemNum, "%04d", aSysNum);

		AnsiString szIPAddess = CheckBufferText(aIPAddress, 15, true);
		memcpy(mIPAddress, szIPAddess.c_str(), 15);

		AnsiString szSystemName = CheckBufferText(aSystemName, 25, true);
		memcpy(mSystemName, szSystemName.c_str(), 25);

		memcpy(mSpare, "  ", 2);  // (2 spaces)

		mEnd.reset();  
	}


};

struct MessageStationHeader {
	MessageHeader mHeader;
	char mIdentifier[5];
	char mSystemType[4];
	char mSystemNum[4];
	char mStationNum[4];
	char mIPAddress[15];
	char mStationName[25];
	char mNumSpindles[4];
	char mSpindleParams[4096];

	MessageEnd mEnd;

	MessageStationHeader() { 
		memset(this, 0, (char*)&mEnd - (char*)&mHeader + 1); 
	}


	MessageStationHeader(int aIDnum, int aSysType, int aSysNum, int aStationNum, char * aIPAddress, char * aStationName, int aNumOfSpindles, const char * aSpindleParams) : mHeader(63 + strlen(aSpindleParams), 2) {
		sprintf(mIdentifier, "%05d", aIDnum);
		sprintf(mSystemType, "%04d", aSysType);
		sprintf(mSystemNum, "%04d", aSysNum);
		sprintf(mStationNum, "%04d", aStationNum);

		AnsiString szIPAddess = CheckBufferText(aIPAddress, 15, true);
		memcpy(mIPAddress, szIPAddess.c_str(), 15);

		AnsiString szStationName = CheckBufferText(aStationName, 25, true);
		memcpy(mStationName, szStationName.c_str(), 25);

		sprintf(mNumSpindles, "%04d", aNumOfSpindles);

		memset(mSpindleParams, 0, sizeof(mSpindleParams));
		memcpy(mSpindleParams, aSpindleParams, strlen(aSpindleParams));

		mEnd.reset();  
	}


};



struct MessageStationSpindleData {
	char mSpindleNum[4];
	char mSpindleName[25];
	char mNumOfProg[4];

	MessageEnd mEnd;

	MessageStationSpindleData() { 
	}

	MessageStationSpindleData(int aSpindleNum, char * aSpindleName, int aNumOfProg) {
		Init(aSpindleNum, aSpindleName, aNumOfProg);
	}

	void Init(int aSpindleNum, char * aSpindleName, int aNumOfProg) {
		sprintf(mSpindleNum, "%04d", aSpindleNum);

		memcpy(mSpindleName, CheckBufferText(aSpindleName, sizeof(mSpindleName), true).c_str(), sizeof(mSpindleName));

		sprintf(mNumOfProg, "%04d", aNumOfProg);

		mEnd.reset();
	}
};

struct MessageStationProgramData {
	char mProgramNum[4];
	char mProgramName[25];


	MessageStationProgramData() { 
		mProgramNum[0] = 0;
		mProgramName[0] = 0;
	}

	MessageStationProgramData(int aProgramNum, char * aProgramName) {
		Init(aProgramNum, aProgramName);
	}

	void Init(int aProgramNum, char * aProgramName) {

sprintf(mProgramNum, "%04d", aProgramNum);

memcpy(mProgramName, CheckBufferText(aProgramName, 25, true).c_str(), sizeof(mProgramName));
	}
};





struct MessageMultiSpindleHeader {
	char mIdentifier[5];         // perhaps use the seq_id value.
	char mLenGeneralInfo[2];     // should always be 58   for version 3.0
	char mSystemType[4];    	  //  for v3.0 and greater
	char mSystemNumber[4];	  // 4  when using v3.0 or >
	char mStationNum[4];          // 4 when using v3.0 or >
	char mCurrrentTime[14];       // char mCurrrentTime[19];
	char mSeqID[5];		  // rundown seq number
	char mVIN[25];

	char mNumberOfSpindles[4];
	char mLenOfSpindleInfo[2];    // should always be 70 (v3.0), or 79 (v3.5)

	char mNumberOfAdditionalVINnumbers[2];
	char mLengthOfVINfield[2];    // 29 = 4 + 25
	char mNumberOfAdditionalParameters[3];
	char mLengthOfParameterField[2]; // 72


	MessageMultiSpindleHeader(void) {
		Init();
	}

	MessageMultiSpindleHeader(
		int aIDnum, // seq_id from rundown data
		int aSystemType,
		int aSystemNum,
		int aStationNum,

		const char* aCurrrentTime,
		int aSeqID,

		const char* aVIN,
		const char* aVIN2,
		int aNumberOfSpindles

	)
	{
		Init(
			aIDnum,
			aSystemType,
			aSystemNum,
			aStationNum,
			aCurrrentTime,
			aSeqID,
			aVIN,
			aVIN2,
			aNumberOfSpindles
		);
	}

	void Init(
		int aIDnum = 0,
		int aSystemType = 0,
		int aSystemNum = 0,
		int aStationNum = 0,
		const char* aCurrrentTime = 0,
		int aSeqID = 0,
		const char* aVIN = 0,
		const char* aVIN2 = 0,
		int aNumberOfSpindles = 0

	) {

		sprintf(mIdentifier, "%05d", aIDnum);
		memcpy(mLenGeneralInfo, "80", 2);
		sprintf(mSystemType, "%04d", aSystemType);
		sprintf(mSystemNumber, "%04d", aSystemNum);
		sprintf(mStationNum, "%04d", aStationNum);
		if (aCurrrentTime) {
			memcpy(mCurrrentTime, aCurrrentTime, sizeof(mCurrrentTime));
		}
		else {
			memset(mCurrrentTime, '0', sizeof(mCurrrentTime));
		}

		sprintf(mSeqID, "%05d", aSeqID);

		if (aVIN) {
			memcpy(mVIN, aVIN, sizeof(mVIN));
		}
		else {
			memset(mVIN, ' ', sizeof(mVIN)); // atlas used blanks
		}

		sprintf(mNumberOfSpindles, "%04d", aNumberOfSpindles);

		memcpy(mLenOfSpindleInfo, "79", 2); // v3.5

		memset(mNumberOfAdditionalVINnumbers, '0', sizeof(mNumberOfAdditionalVINnumbers));
		if (aVIN2 && strlen(aVIN2)) {
			mNumberOfAdditionalVINnumbers[sizeof(mNumberOfAdditionalVINnumbers) - 1] = '1';
		}
		memcpy(mLengthOfVINfield, "29", 2); // v3.5

		memset(mNumberOfAdditionalParameters, '0', sizeof(mNumberOfAdditionalParameters));
		memcpy(mLengthOfParameterField, "72", 2); // v3.5
	}
};

struct MessageSpindleData {
	char mSpindleNum[4];
	char mSpindleSerialNum[10];
	char mPSetNumber[4];
	char mOverAllStatus[1];
	char mMinTorque[8];     	// xxxxx.xx
	char mTorque[8];
	char mTorqueStatus[1];
	char mMaxTorque[8];
	char mMinAngle[8];   	// xxxxxx.x
	char mAngle[8];
	char mAngleStatus[1];
	char mMaxAngle[8];
	char mTimeStatus[1];	// 0 - ok, 1 - NOK, 2 - Low, 3 - High

	char mBatchSize[4]; 
	char mBatchCount[4];
	char mBatchStatus[1]; 


	MessageSpindleData() { 
		Init();
	}

	MessageSpindleData(int aSpindleNum,
		char * aSpindleSerialNum,
		int aPSetNumber,
		char aOverallStatus,
		double aMinTorque,
		double aTorque,
		int aTorqueStatus,
		double aMaxTorque,

		double aMinAngle,
		double aAngle,
		int aAngleStatus,
		double aMaxAngle,
		int aTimeStatus
	) 
	{
		Init(aSpindleNum,
			aSpindleSerialNum,
			aPSetNumber,
			aOverallStatus,
			aMinTorque,
			aTorque,
			aTorqueStatus,
			aMaxTorque,

			aMinAngle,
			aAngle,
			aAngleStatus,
			aMaxAngle,
			aTimeStatus
		);
	}

	void Init(int aSpindleNum = 0,
		const char * aSpindleSerialNum = 0,
		int aPSetNumber = 0,
		char aOverallStatus = 0,
		double aMinTorque = 0,
		double aTorque = 0,
		int aTorqueStatus = 0,
		double aMaxTorque = 0,

		double aMinAngle = 0,
		double aAngle = 0,
		int aAngleStatus = 0,
		double aMaxAngle = 0,
		int aTimeStatus = 0
	) {

		int temp;

		sprintf(mSpindleNum, "%04d", aSpindleNum);

		if(aSpindleSerialNum) {
			memcpy(mSpindleSerialNum, aSpindleSerialNum, sizeof(mSpindleSerialNum));
		}
		else {
			memset(mSpindleSerialNum, ' ', sizeof(mSpindleSerialNum)); // atlas used blanks
		}

		sprintf(mPSetNumber, "%04d", aPSetNumber);

		mOverAllStatus[0] = aOverallStatus ? '1' : '0';

		sprintf(mMinTorque, "%08.2f", aMinTorque);
		sprintf(mTorque, "%08.2f", aTorque);

		temp = aTorqueStatus ? 1 : 0;
		if(aTorque <  aMinTorque) temp = 2;   // low
		if(aTorque >  aMaxTorque) temp = 3;

		sprintf(mTorqueStatus, "%01d", temp);
		sprintf(mMaxTorque, "%08.2f", aMaxTorque);

		sprintf(mMinAngle, "%08.1f", aMinAngle);
		sprintf(mAngle, "%08.1f", aAngle);

		temp = aAngleStatus ? 1 : 0;
		if(aAngle <  aMinAngle) temp = 2;   // low
		if(aAngle >  aMaxAngle) temp = 3;

		sprintf(mAngleStatus, "%01d", temp);
		sprintf(mMaxAngle, "%08.1f", aMaxAngle);

		mTimeStatus[0] = aTimeStatus ? '1' : '0';

		memset(mBatchSize, '0', sizeof(mBatchSize));
		memset(mBatchCount, '0', sizeof(mBatchCount));
		mBatchStatus[0] = '0';
	}

};

struct AdditionalVinInfo {
	char cVINidentifier[4];
	char cVINnumber[25];

	AdditionalVinInfo(int aVINid = 0, const char *aVIN = 0) {
		if (aVINid > 0 && aVIN != 0) {
			memset(this, ' ', sizeof(*this));
			sprintf(cVINidentifier, "%04d", aVINid);
			memcpy(cVINnumber, aVIN, std::min(strlen(aVIN), sizeof(cVINnumber)));
		}
		else {
			memset(this, 0, sizeof(*this));
		}
	}
};



struct MessageMultiSpindleResult {
	MessageHeader mHeader;
	MessageMultiSpindleHeader mSpindleHeader;
	MessageSpindleData mSpindleData[32];  // 32 max spindles
	MessageEnd mEnd;  // zero fill entire structure for short data areas

	MessageMultiSpindleResult() { }

	MessageMultiSpindleResult(MessageMultiSpindleHeader aSpindleHeader, MessageSpindleData * aData, int size, AdditionalVinInfo* additionalVIN)
		: mHeader(sizeof(aSpindleHeader) + (sizeof(MessageSpindleData) * size) + 2 + (additionalVIN? sizeof(AdditionalVinInfo): 0), 4)

	{
		mEnd.reset(); 

		assert(79 == sizeof(MessageSpindleData));

		memcpy(&mSpindleHeader, &aSpindleHeader, sizeof(mSpindleHeader));
		memcpy(mSpindleData, aData, sizeof(MessageSpindleData) * (size < 32 ? size : 32));

		char* endPtr = (char*)&mSpindleData[size]; 

		if (additionalVIN != 0) {
			memcpy(endPtr, additionalVIN, sizeof(AdditionalVinInfo)); 
			endPtr += sizeof(AdditionalVinInfo); 
		}

		*endPtr = 0;
	}
};


struct Message {
	char lBuffer[8 * 1024];
};

// message state variables.


struct ClientState {
	ClientState() {
		memset(this, 0, sizeof(ClientState));
		miNextMessage = 1;
	}

	int IncrementMessageCount() {
		int rc = miLastMessage = miNextMessage;
		if(++miNextMessage > 99999) {
			miNextMessage = 1;	// reset back to 1.
		}
		return rc;
	}

	int miNextMessage;

	int miLastMessage;
	int miAckMessage;
	int miAckErrorCode;

	bool mbLoadArrived;

	bool mbDisconnect;
};


class MessageHandler {
public:
	int Dispatch(Message& aMessage);
	int Dispatch(Message& aMessage, ClientState& State);
};

int MessageHandler::Dispatch(Message& aMessage) {
	ClientState State;
	return Dispatch(aMessage, State);
}

int MessageHandler::Dispatch(Message& aMessage, ClientState& State) {
	if(aMessage.lBuffer[0] == 0) {
		State.mbDisconnect = true;
		return 0;
	}

	MessageHeader *pHeader = (MessageHeader*)&aMessage;

	int nScanfFields; 

	int lMID = 0;
	nScanfFields = sscanf(pHeader->mMID, "%02d", &lMID);

	switch(lMID) {
		case  0:
			State.mbDisconnect = true;
			break;
		case  5: // Acknowledge Telegram
		{
			MessageAcknowledge *pData = (MessageAcknowledge*)pHeader;

			nScanfFields = sscanf(pData->mIdentifier, "%05d", &State.miAckMessage);

			State.miAckErrorCode = 0;
			nScanfFields = sscanf(pData->mErrorCode, "%03d", &State.miAckErrorCode);

			std::cout << "ACK " << State.miAckMessage << " with Error code " << State.miAckErrorCode;

			if(State.miAckMessage == State.miLastMessage) { // 99999
				std::cout << " matches last message id " << State.miLastMessage;
			}

			std::cout << std::endl;
			break;
		}
		case 8: // PIM information Telegram
		{
			std::cout << "PIM Info message arrived...." << aMessage.lBuffer << std::endl;
			break;
		}
		case 12: // PIM verification.
		{
			std::cout << "PIM Verification message arrived...." << aMessage.lBuffer << std::endl;
			break;
		}
		default:
		{
			std::cout << "Odd message arrived...." << aMessage.lBuffer << std::endl;
			break;
		}
	}

	return lMID;
}





void ConvertMessageResult(FPMessageLastPowerFocusResultData998 &result, MessageMultiSpindleResult &message) {
	int aPSetNumber = 0;
	int aSequenceNum = 0;

	int lActualCount = 0;
	int lStatus = 0;

	int aStationNum = g_StationNum;   	// = 1;
	int aSystemNum = g_SystemNum;	   	// = 1;

	int aSeqID = 0;

	double aDateTime = 0;

	AnsiString aVIN;
	AnsiString aVIN2; 

	aVIN = CheckBufferText(result._VINNumber.c_str(), 25, false);
	if (result._TorqueControllerName.size()) {
		aVIN2 = CheckBufferText(result._TorqueControllerName.c_str(), 25, true);
	}
	aPSetNumber = result._ParameterSetNumber;
	aSequenceNum = result._Strategy;
	aSeqID = result._resultSequenceNumber;


	AnsiString lTime = "20" + GetYYMMDDHHMMSSfromOPDate(result._Timestamp.c_str());


	lActualCount = 1;


	MessageMultiSpindleHeader lSpindleHeader(
		(int)0, // telegram identification number - zero for now
		(int)g_SystemType, // System Type
		aSystemNum,
		aStationNum,
		lTime.c_str(),
		aSeqID,
		aVIN.c_str(), 
		aVIN2.c_str(),
		lActualCount // NumberOfSpindles
	);


	MessageSpindleData lSpindleData[32];



	for(int i = 0; i < lActualCount; i++) {
		float FINALTRQ = (float)(((double)result._Torque) / 100.0);
		float TorqueMaxLimit = (float)(((double)result._TorqueMaxLimit) / 100.0);
		float TorqueMinLimit = (float)(((double)result._TorqueMinLimit) / 100.0);

		int iTorqueStatus = result._TorqueStatus;
		int iAngleStatus = result._AngleStatus;
		int iTighteningStatus = result._TighteningStatus;

		//iTorqueStatus = 3;// High
		//iTorqueStatus = 2;// Low
		//iTorqueStatus = 1;// NOK

		//iAngleStatus = 3;	// High
		//iAngleStatus = 2; // Low
		//iAngleStatus = 1;	// NOK

		float aTorqueResults = ConvertTorqueValueBack(FINALTRQ, result._TorqueValuesUnit);
		float aTorqueMax = ConvertTorqueValueBack(TorqueMaxLimit, result._TorqueValuesUnit);
		float aTorqueMin = ConvertTorqueValueBack(TorqueMinLimit, result._TorqueValuesUnit);

		float aAngleResults = (float)result._Angle;
		float aAngleMax = (float)result._AngleMax;
		float aAngleMin = (float)result._AngleMin;

		int afSpindleNum = result._spindle;

		AnsiString aSerialNum = CheckBufferText(result._ToolSerialNumber.c_str(), 10, true);

		// data that gets sent back to the server

		lSpindleData[i].Init(
			afSpindleNum,
			result._ToolSerialNumber.c_str(),
			aPSetNumber, // prog. number

			iTighteningStatus, //iTorqueStatus + iAngleStatus,   // 0 is OK & 1 is NOK

			aTorqueMin,
			aTorqueResults, // float aTorqueResults,
			iTorqueStatus, // int aTorqueStatus,
			aTorqueMax,
			aAngleMin,
			aAngleResults, //float aAngleResults
			iAngleStatus, //int aAngleStatus,
			aAngleMax,
			0 // aTimeStatus 0 - ok , 1 -nok, 2 -low, 3 high
		);
	}

	AdditionalVinInfo additionalVINInfo; 
	AdditionalVinInfo *aVINptr = 0; 

	if (aVIN2.size()) {
		additionalVINInfo = AdditionalVinInfo(1, aVIN2.c_str());
		aVINptr = &additionalVINInfo; 
	}

	message = MessageMultiSpindleResult(lSpindleHeader, lSpindleData, lActualCount, aVINptr);
}




class SocketComm {
public:
	SocketComm() : mHandle(INVALID_SOCKET), mPortNumber(0) {
	}
	virtual ~SocketComm() {
		close(); 
	}

	bool SocketComm::read(char * aData, DWORD aLength, OVERLAPPED * aOverlapped = 0, const HANDLE event = 0);

	bool SocketComm::write(const char * aData, DWORD aLength, OVERLAPPED * aOverlapped = 0);

	virtual int open(const unsigned int aPort);

	static void initializeDLL(void);

	static int cleanupDLL(void);

	void close(void) { 
		if (mHandle != INVALID_SOCKET) {
			closesocket(mHandle);
		}
		mHandle = INVALID_SOCKET;
	}

	SOCKET mHandle;
	unsigned int mPortNumber;


};

class ServerSocketComm: public SocketComm {
public:
	ServerSocketComm() : SocketComm() {
	}

	SOCKET accept(void);

	int open(const unsigned int aPort);
};




bool SocketComm::write(const char* aData, DWORD aLength, OVERLAPPED* aOverlapped) {
	SetLastError(0);
	int lSuccess = send(mHandle, aData, aLength, 0);

	return lSuccess > 0;
}

bool SocketComm::read(char* aData, DWORD aLength, OVERLAPPED* aOverlapped, const HANDLE event) {
	SetLastError(0);

	bool rc = true;
	DWORD dwErr = 0;

	if (aOverlapped) {
		DWORD lActualRead = 0;

		aOverlapped->Internal = 0;
		aOverlapped->InternalHigh = 0;
		aOverlapped->Offset = 0;
		aOverlapped->OffsetHigh = 0;
		aOverlapped->hEvent = event;

		SetLastError(0);

		if (!ReadFile((HANDLE)mHandle, (void*)aData, aLength, &lActualRead, aOverlapped)) {
			dwErr = GetLastError();
			if (ERROR_IO_PENDING != dwErr) {
				rc = false;
			}
		}
		else {
			if (lActualRead > 0) {
				SetEvent(event);
				aOverlapped->hEvent = 0;
				aData[lActualRead] = 0;
			}
			else
				if (lActualRead == 0) {
					rc = false;
				}
				else {
					dwErr = GetLastError();
					rc = false;
				}
		}
	}
	else {
		int nLen = recv(mHandle, aData, aLength, 0);
		if (nLen == 0 || nLen == SOCKET_ERROR) {
			int nErr = errno;
			dwErr = GetLastError();

			if (nErr) {
				std::cout << std::string(strerror(nErr)) << std::endl;
			}

			rc = false;
		}
		else {
			if (nLen < (int)aLength) {
				aData[nLen] = 0;
			}
		}
	}

	if (!rc && dwErr) {
		char szErr[4096] = { 0 };
		FormatMessageA(FORMAT_MESSAGE_FROM_SYSTEM, NULL, dwErr, 0, szErr, sizeof(szErr), NULL);
		std::cout << "read Win error:" << ' ' << szErr << std::endl;
	}

	return rc;
}


SOCKET ServerSocketComm::accept(void) {
	SetLastError(0);

	std::cout << "Attempting to accept Client Socket " << std::endl;

	sockaddr saClient;
	int iClientSize = sizeof(saClient);
	SOCKET lClientSocket = WSAAccept(mHandle, &saClient, &iClientSize, NULL, NULL);

	std::cout << "Client Socket : " << (long)lClientSocket << std::endl;

	return lClientSocket;
}


int ServerSocketComm::open(const unsigned int aPort) {
	mPortNumber = aPort;

	SetLastError(0);
	mHandle = WSASocket(AF_INET, SOCK_STREAM, 0, 0, 0, 0); 

	SOCKADDR_IN lAddr;

	memset(&lAddr, 0, sizeof(lAddr));
	lAddr.sin_port = htons(aPort);
	lAddr.sin_family = AF_INET;

	lAddr.sin_addr.s_addr = inet_addr(g_ipAddress);

	std::cout << "Server Socket listening on : " << g_ipAddress << std::endl;

	if(bind(mHandle, (sockaddr*)&lAddr, sizeof(lAddr)) < 0) {
		std::cout << "Server Socket failed binding to : " << g_ipAddress << std::endl;
		closesocket(mHandle);
		mHandle = INVALID_SOCKET;
	}
	else
	if(listen(mHandle, 10) < 0) {
		std::cout << "Server Socket failed listening on : " << g_ipAddress << std::endl;
		closesocket(mHandle);
		mHandle = INVALID_SOCKET;
	}
	else {
	}

	return mHandle;
}

/////////////////////////////////////////////////////////////////////////
// initializeDLL
//	 Start up winsock with version number information.
//
void SocketComm::initializeDLL(void) {
	struct WSAData lWSAData;
	int lStatus = WSAStartup(MAKEWORD(2, 2), &lWSAData);

	if(lStatus) {
		std::cout << "Socket WSAStartup error : " << (long)lStatus << std::endl;
	}

	int optionValue = SO_SYNCHRONOUS_ALERT;// SO_SYNCHRONOUS_NONALERT;
	int err;

	err = setsockopt(INVALID_SOCKET, SOL_SOCKET, SO_OPENTYPE, (char *)&optionValue, sizeof(optionValue));
	if(err != NO_ERROR) {
	}

	return;
}

/////////////////////////////////////////////////////////////////////////
// cleanupDLL
//
int SocketComm::cleanupDLL(void) {
	int err;
	err = WSACleanup();

	if(err != NO_ERROR) {
		std::cout << "Socket WSACleanup error : " << (long)err << std::endl;
	}

	return err;
}


void GetIStringStreamLine(std::istream& istring, std::string& line, bool accept_empty_string) { // 02/05/09 ANB
	line.resize(0);
	while(istring.good() && line.size() == 0) {
		std::getline(istring, line);
		if(line.size()) {
			size_t nsize = line.find_last_not_of(" \r\n");
			if(nsize < (line.size() - 1)) {
				line = line.substr(0, nsize + 1);
			}
			else
				if(nsize > line.size()) {
					line.resize(0);
				}
		}
		if(accept_empty_string) {
			return;
		}
	}
}

bool ReadIniFile(const std::string& file_name) { 
	std::ifstream istring(file_name.c_str(), std::ifstream::in);
	if(!istring.good()) {
		return false;
	}

	std::string line;
	GetIStringStreamLine(istring, line, false/*do not accept_empty_string*/);
	while(line.size()) {
		if(line == "[SERVER_IP]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			int len = std::min(15, (int)line.size());
			memcpy(g_ipAddress, line.c_str(), len);
			g_ipAddress[len] = 0;
			memcpy(g_ipAddressIni, line.c_str(), len);
			g_ipAddressIni[len] = 0;
		}
		else
		if(line == "[CONTROLLER_IP]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			int len = std::min(15, (int)line.size());
			memcpy(g_ipAddressCtrl, line.c_str(), len);
			g_ipAddressCtrl[len] = 0;
		}
		else
		if(line == "[SERVER_PORT]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_iPortNumber = g_iPortNumberIni = atoi(line.c_str());
		}
		else
		if(line == "[SYSTEM_TYPE]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_SystemType = atoi(line.c_str());
		}
		else
		if(line == "[SYSTEM_NUM]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_SystemNum = atoi(line.c_str());
		}
		else
		if(line == "[STATION_NUM]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_StationNum = atoi(line.c_str());
		}
		else
		if(line == "[STATION_INFO]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_SendStationInfo = (line == "TRUE");
		}
		else
		if(line == "[CONSOLE]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			g_AllocateConsole = (line == "TRUE");
		}
		else
		if(line == "[LASTREC_YYYYMMDDHHMMSS]") {
			GetIStringStreamLine(istring, line, true/*do accept_empty_string*/);
			DATE dDate = GetOleDateFromYYMMDDHHMMSS(line.c_str());
			if(dDate != 0) {
				g_dtLastRundownDateIni = dDate;
			}
		}
		else
		if(line == "[EOF]") {
			break;
		}

		GetIStringStreamLine(istring, line, false/*not accept_empty_string*/);
	}

	return true;
}

bool WriteIniFile(const std::string& file_name) { 
	std::ofstream ostring(file_name.c_str(), std::ofstream::out);
	if(!ostring.good()) {
		return false;
	}
	ostring
		<< "[SERVER_IP]" << std::endl << g_ipAddressIni << std::endl
		<< "[CONTROLLER_IP]" << std::endl << g_ipAddressCtrl << std::endl
		<< "[SERVER_PORT]" << std::endl << g_iPortNumberIni << std::endl
		<< "[SYSTEM_TYPE]" << std::endl << g_SystemType << std::endl
		<< "[SYSTEM_NUM]" << std::endl << g_SystemNum << std::endl
		<< "[STATION_NUM]" << std::endl << g_StationNum << std::endl
		<< "[STATION_INFO]" << std::endl << (g_SendStationInfo ? "TRUE" : "FALSE") << std::endl
		<< "[CONSOLE]" << std::endl << (g_AllocateConsole ? "TRUE" : "FALSE") << std::endl
		<< "[LASTREC_YYYYMMDDHHMMSS]" << std::endl << GetYYYYMMDDHHMMSSFromOleDate(g_dtLastRundownDateIni) << std::endl
		<< "[EOF]" << std::endl << std::endl;
	return true;
}

bool GetRundownResult(FPMessageLastPowerFocusResultData998& result, std::function<bool(FPMessageLastPowerFocusResultData998& result)> callback) {

	std::string sEntry;

	g_stRundownQueue_Gate.lock();


	CCyclesControlStruct& ctl = g_stRundownQueue_Control.Root();
	if(ctl._currentfile.size() == 0) {
		g_pstRundownQueue->Rewind();
	}

	if(!g_pstRundownQueue->Read(sEntry)) {
		sEntry.resize(0);
		if(!ctl._isEmpty) {
			ctl._isEmpty = 1;

			g_stRundownQueue_Control.Save();
		}
	}
	else {
		size_t nSize = sEntry.size();
		if(nSize > 0) {
			IWSIMarshaller& marshaller = *CreateIWSIMarshaller();
			CWsiSerializer<FPMessageLastPowerFocusResultData998> serializer(&result);
			serializer.register_with(marshaller);

			marshaller(CWSIParser(), sEntry);

			DestroyIWSIMarshaller(&marshaller);

			result._resultSequenceNumber = ctl._resultSequenceNumber;
			if(callback(result)) {
				ctl._currentfile = g_pstRundownQueue->GetHandle();
				ctl._pcurrent = g_pstRundownQueue->GetCurrentPos();
				ctl._isEmpty = 0;
				if(ctl._resultSequenceNumber >= 99999) {
					ctl._resultSequenceNumber = 0;
				}
				else {
					ctl._resultSequenceNumber++;
				}

				g_stRundownQueue_Control.Save();
			}
			else {
				g_pstRundownQueue->SetPosition(ctl._currentfile, ctl._pcurrent);
			}
		}
	}

	g_stRundownQueue_Gate.unlock();

	return true; 
}


int SocketComm::open(const unsigned int aPort) {
	int lSuccess = -1;

	mPortNumber = 0;

	SetLastError(0);
	mHandle = WSASocket(AF_INET, SOCK_STREAM, 0, 0, 0, 0);    // don't set overlap flag on initial connection


	SOCKADDR_IN lAddr;

	memset(&lAddr, 0, sizeof(lAddr));
	lAddr.sin_port = htons(aPort);
	lAddr.sin_family = AF_INET;

	lAddr.sin_addr.s_addr = inet_addr(g_ipAddress);

	std::cout << "Client Socket connecting IP Address: " << g_ipAddress << std::endl;

	SetLastError(0);
	if (connect((SOCKET)mHandle, (LPSOCKADDR)&lAddr, sizeof(lAddr)) == SOCKET_ERROR) {
		int nErr = errno;
		DWORD dwErr = GetLastError();

		if (nErr) {
			std::cout << std::string(strerror(nErr)) << std::endl;
		}

		char szErr[4096] = { 0 };
		FormatMessageA(FORMAT_MESSAGE_FROM_SYSTEM, NULL, dwErr, 0, szErr, sizeof(szErr), NULL);
		std::cout << "Win error:" << ' ' << szErr << std::endl;

		std::cout << "Socket Connecting error: " << dwErr << std::endl;
		std::cout << std::endl;
	}
	else {
		std::cout << "Client Socket connected." << std::endl;
		mPortNumber = aPort;
		lSuccess = 1;
	}

	int ident = 0;

	static Message lMessage;

	if (lSuccess > 0) { // reads PIM verification.  sends Acknowledge back.
		lSuccess = -1;

		memset(&lMessage, 0, sizeof(lMessage));

		if (read((char*)&lMessage, sizeof(lMessage), 0, 0)) {
			std::cout << "Client Socket Received PIM Verification data: " << lMessage.lBuffer << std::endl;
			lSuccess = 1;

			AnsiString szIdent = lMessage.lBuffer;
			if (szIdent.Length() > 10)
				szIdent = szIdent.SubString((szIdent.Length() - 5) + 1, 5);
			else {
				szIdent = "00001";
			}

			ident = atoi(szIdent.c_str());


			std::string lTime = GetYYMMDDHHMMSSFromOleDate(GetOleCurrentDate());

			// Send Acknowledge.

			std::cout << "Client sending Ack: Time String: " << lTime.c_str() << ", Identification: " << ident << std::endl;

			MessageAcknowledge lMsgAck(ident, lTime.c_str(), 0);

			AnsiString szTemp(lMsgAck.mHeader.mLength, 4);
			int ilen = atoi(szTemp.c_str()) + 4;

			write((char*)&lMsgAck, ilen);
			Sleep(500);

			std::cout << "  " << std::endl;
		}
	}


	if (lSuccess > 0) { //sends PIM info request. reads PIM info data.
		lSuccess = -1;

		MessagePIMRequest lMsgRequest(ident, g_SystemType, g_SystemNum, g_StationNum);	// ident was 17777

		std::cout << "Client sending Request for PIM data: " << (char*)&lMsgRequest << std::endl;

		write((char*)&lMsgRequest, lMsgRequest.mHeader.Length2Send());

		memset(&lMessage, 0, sizeof(lMessage));

		if (read((char*)&lMessage, sizeof(lMessage), 0, 0)) {

			std::cout << "Client received PIM Info data: " << lMessage.lBuffer << std::endl;

			MessagePIMInfoTele* lData = (MessagePIMInfoTele*)lMessage.lBuffer;

			AnsiString sPortNum(lData->mPortNum, 5);
			g_iPortNumber = atoi(sPortNum.c_str()); // set new port that was given by PIM
			std::cout << "Client received Data Port Num: " << g_iPortNumber << std::endl;

			// check validity of IP address.
			std::vector<char> vIPAddress(16);
			memcpy(&vIPAddress[0], lData->mIPAddress, 15);
			vIPAddress[15] = '\0';
			vIPAddress.erase(std::remove_if(vIPAddress.begin(), vIPAddress.end(), isspace), vIPAddress.end());

			if (inet_addr(&vIPAddress[0]) == INADDR_NONE) {
				std::cout << "Client received invalid ip address " << &vIPAddress[0] << std::endl;
			}
			else {
				memcpy(g_ipAddress, &vIPAddress[0], vIPAddress.size());
				g_ipAddress[vIPAddress.size()] = 0;
				std::cout << "Client received Data IP Address: " << g_ipAddress << std::endl;

			}

			std::cout << "Client received Data Ident: " << atoi(AnsiString(lData->mIdentifier, 5).c_str()) << std::endl;

			lSuccess = 1;
		}
	}

	// need to disconnect from initial socket & reconnect with new socket from PIM.
	close();

	std::cout << "Closed current sockets handler." << std::endl;


	if (lSuccess > 0) {
		lSuccess = -1;

		SetLastError(0);
		mHandle = WSASocket(AF_INET, SOCK_STREAM, 0, 0, 0, WSA_FLAG_OVERLAPPED);

		memset(&lAddr, 0, sizeof(lAddr));
		lAddr.sin_port = htons(g_iPortNumber);
		lAddr.sin_family = AF_INET;

		lAddr.sin_addr.s_addr = inet_addr(g_ipAddress);

		std::cout << "Server Socket IP Address connecting : " << g_ipAddress << " Using Port: " << g_iPortNumber << std::endl;

		if (connect((SOCKET)mHandle, (LPSOCKADDR)&lAddr, sizeof(lAddr)) == SOCKET_ERROR) {
			std::cout << "Server Socket Connecting error : " << (long)GetLastError() << std::endl;
			close();
			std::cout << "Closed current sockets handler." << std::endl;
		}
		else {
			std::cout << "Connected." << std::endl;
			mPortNumber = g_iPortNumber;
			lSuccess = 1;
		}
	}

	if (lSuccess > 0) {
		if (g_SendStationInfo) {
			lSuccess = -1;

			MessageSystemHeader& lMsgSystemInfo = (*(MessageSystemHeader*)(char*)&lMessage);
			lMsgSystemInfo = MessageSystemHeader(1, g_SystemType, g_SystemNum, g_ipAddressCtrl, "DS7TrqCart");

			std::cout << "Client sending MessageSystemHeader: " << (char*)&lMsgSystemInfo << std::endl;
			write((char*)&lMsgSystemInfo, lMsgSystemInfo.mHeader.Length2Send());

			memset(&lMessage, 0, sizeof(lMessage));
			if (read((char*)&lMessage, sizeof(lMessage), 0, 0)) { // Read ACK.
				MessageHandler().Dispatch(lMessage);
			}

			MessageStationHeader& lMsgStationInfo = (*(MessageStationHeader*)(char*)&lMessage);
			lMsgStationInfo = MessageStationHeader(1, g_SystemType, g_SystemNum, g_StationNum, g_ipAddressCtrl, g_szComputerName, g_SpindleCount, g_SpindleCollection.c_str());

			std::cout << "Client sending MessageStationHeader: " << (char*)&lMsgStationInfo << std::endl;
			write((char*)&lMsgStationInfo, lMsgStationInfo.mHeader.Length2Send());

			if (read((char*)&lMessage, sizeof(lMessage), 0, 0)) { // Read ACK.
				MessageHandler().Dispatch(lMessage);
				lSuccess = 1;
			}
		}
	}


	return lSuccess;
}



DWORD _stdcall ToolsNetServerMain(LPVOID) {
	ServerSocketComm lServerSocket;
	lServerSocket.open(g_iPortNumber);

	SOCKET aHandle = lServerSocket.accept();
	if (aHandle == INVALID_SOCKET) {
		std::cout << "1st accept error...exit" << std::endl;
		return 1;
	}

	SocketComm lClientSocket;
	lClientSocket.mHandle = aHandle;

	static Message lMessage;
	memset(&lMessage, 0, sizeof(lMessage));

	std::cout << "Server received accept. Sending Verification..." << std::endl;

	lClientSocket.write("101010101010101", 15);

	std::cout << "Server reading ACK... " << std::endl;

	MessageAcknowledge lMsgAck;
	if (!lClientSocket.read((char*)&lMsgAck, sizeof(lMsgAck))) {
		std::cout << "Server bad read...exiting" << std::endl;
		return 1;
	}
	else {
		lMsgAck.mEnd.mNull = 0;
		std::cout << "Server received..." << (char*)&lMsgAck << std::endl;
	}

	std::cout << "Server reading MessagePIMRequest... " << std::endl;

	MessagePIMRequest lMsgRequest;
	if (!lClientSocket.read((char*)&lMsgRequest, sizeof(lMsgRequest))) {
		std::cout << "Server bad read...exiting" << std::endl;
		return 1;
	}
	else {
		std::cout << "Server received..." << (char*)&lMsgRequest << std::endl;
	}

	MessagePIMInfoTele lMsgPimInfo(12345, 11, 22, "127.0.0.1", 6575);
	std::cout << "Server sends PIM information. " << (char*)&lMsgPimInfo << std::endl;

	lClientSocket.write((char*)&lMsgPimInfo, lMsgPimInfo.mHeader.Length2Send());

	lClientSocket.close();

	aHandle = lServerSocket.accept();
	if (aHandle == INVALID_SOCKET) {
		std::cout << "2nd accept error...exit" << std::endl;
		return 1;
	}

	lClientSocket.mHandle = aHandle;

	if (g_SendStationInfo) {
		std::cout << "Server reading MessageSystemHeader... " << std::endl;

		if (!lClientSocket.read((char*)&lMessage, sizeof(MessageSystemHeader))) {
			std::cout << "Server bad read...exiting" << std::endl;
			return 1;
		}
		else {
			std::cout << "Server received..." << (char*)&lMessage << std::endl;
		}

		lMsgAck = MessageAcknowledge(((MessageSystemHeader*)&lMessage)->mIdentifier, GetYYMMDDHHMMSSFromOleDate(GetOleCurrentDate()).c_str(), 0);

		std::cout << "Server sends ACK. " << (char*)&lMsgAck << std::endl;

		lClientSocket.write((char*)&lMsgAck, lMsgAck.mHeader.Length2Send());


		if (!lClientSocket.read((char*)&lMessage, sizeof(MessageStationHeader))) {
			std::cout << "Server bad read...exiting" << std::endl;
			return 1;
		}
		else {
			std::cout << "Server received..." << (char*)&lMessage << std::endl;
		}

		lMsgAck = MessageAcknowledge(((MessageStationHeader*)&lMessage)->mIdentifier, GetYYMMDDHHMMSSFromOleDate(GetOleCurrentDate()).c_str(), 0);

		std::cout << "Server sends ACK. " << (char*)&lMsgAck << std::endl;

		lClientSocket.write((char*)&lMsgAck, lMsgAck.mHeader.Length2Send());
	}

	bool bDone = false; 
	while (!bDone) {
		if (lClientSocket.read((char*)&lMessage, sizeof(lMessage), 0, 0)) {
			std::cout << "Server received..." << (char*)&lMessage << std::endl;

			lMsgAck = MessageAcknowledge(((MessageHeaderExtended&)lMessage).mIdentifier, GetYYMMDDHHMMSSFromOleDate(GetOleCurrentDate()).c_str(), 0);

			std::cout << "Server sends ACK. " << (char*)&lMsgAck << std::endl;

			lClientSocket.write((char*)&lMsgAck, lMsgAck.mHeader.Length2Send());
		}
		else {
			bDone = true;
		}

	}

	std::cout << "Server exits. " << std::endl;

	return 0;
}



DWORD _stdcall ToolsNetMain(LPVOID) {
	DWORD m_nComputerNameLength = sizeof(g_szComputerName);
	GetComputerNameA(g_szComputerName, &m_nComputerNameLength);
	g_szComputerName[m_nComputerNameLength] = 0;

	if(g_controller_name.size() > 0) {
		strcpy_s(g_szComputerName, g_controller_name.c_str()); 
	}


	CHAR szDataFolder[_MAX_PATH];
	strcpy(szDataFolder, g_dataFolder_path.c_str());
	strcat(szDataFolder, "\\MyRundownStorage");

	try {
		HANDLE hDir = CreateFileA(szDataFolder, FILE_LIST_DIRECTORY, FILE_SHARE_READ | FILE_SHARE_DELETE, NULL, OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS, NULL);
		if(hDir == INVALID_HANDLE_VALUE) {
			if(!CreateDirectoryA(szDataFolder, NULL)) {
				return -1; 
			}
		}
		else {
			CloseHandle(hDir);
		}
	}
	catch(...) {
	}

	std::string strIniFileName = szDataFolder + std::string("\\Config");

	try {
		HANDLE hDir = CreateFileA(strIniFileName.c_str(), FILE_LIST_DIRECTORY, FILE_SHARE_READ | FILE_SHARE_DELETE, NULL, OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS, NULL);
		if(hDir == INVALID_HANDLE_VALUE) {
			if(!CreateDirectoryA(strIniFileName.c_str(), NULL)) {
				return -1;
			}
		}
		else {
			CloseHandle(hDir);
		}
	}
	catch(...) {
	}

	strIniFileName += std::string("\\ToolsNet.txt");
	if(!ReadIniFile(strIniFileName)) {
		WriteIniFile(strIniFileName);
	}

	if (!g_AllocateConsole) {
		FreeConsole();
	}


	if(g_iPortNumber == 0) {
		g_iPortNumber = 6575; 
	}

	if(strlen(g_ipAddress) < 9) {
		strcpy_s(g_ipAddress, g_defaultIpaddress.c_str());
	}

	bool arg_error = false;

	if(strlen(g_ipAddress) < 9) {
		arg_error = true;
	}

	if(strlen(g_ipAddressCtrl) < 9) {
		GetLocalMachineIPAddress(g_ipAddressCtrl); 
	}
	if(strlen(g_ipAddressCtrl) < 9) {
		arg_error = true;
	}

	if(arg_error) {
		return true;
	}

	if(g_SystemType == 0) {
		g_SystemType = 3; 
	}


	g_stRundownQueue_Control.Init(szDataFolder);
	g_stRundownQueue_Control.Load();

	CCyclesControlStruct& stRundownQueue_Control = g_stRundownQueue_Control.Root(); 

	std::string aRundown;

	g_pstRundownQueue = CREATEIWsiStorageObject(); 
	g_pstRundownQueue->Init(szDataFolder, "MyRundownFile*.dat");

	if(stRundownQueue_Control._currentfile.size() == 0) {
		stRundownQueue_Control._currentfile = g_pstRundownQueue->GetHandle();
		stRundownQueue_Control._pcurrent = -1;
		g_stRundownQueue_Control.Save();
	}

	stRundownQueue_Control._isEmpty = 0; 

	g_pstRundownQueue->SetPosition(stRundownQueue_Control._currentfile, stRundownQueue_Control._pcurrent);



	HANDLE hEvent_SocketRead = CreateEvent(0, FALSE, FALSE, 0); // Read event.

	HANDLE hEvent_GetRundown = CreateEvent(0, FALSE, FALSE, 0);  

	ClientState lState;

	/////////////////////////////////////////////////////////////////////
	//	Loop control variables:

	int restart_count = 0;
	bool restart = false;
	bool bDone = false;

	/////////////////////////////////////////////////////////////////////

	SocketComm::initializeDLL();

	g_signalNewRundownAvailable = [&hEvent_GetRundown](FPMessageLastPowerFocusResultData998& result) {
		IWsiSerializerBase& serializer = GetRootSerializer(&result);
		CWSIWriter writer;
		std::string wsi;
		serializer(writer, &result, wsi);

		g_pstRundownQueue->Append(wsi);

		if(g_stRundownQueue_Control.Root()._isEmpty) {
			SetEvent(hEvent_GetRundown);
		}
	};

	QueueWorkItem(ToolsNetServerMain);

	do {
		ReadIniFile(strIniFileName);

		restart = true;
		bDone = false;


		std::cout << std::endl;

		SocketComm lClientSocket;

		if(lClientSocket.open(g_iPortNumber) < 1) // default port is 6575 
		{
			SleepEx(10000, TRUE); 
			continue; 
		}


		FPMessageLastPowerFocusResultData998 result;

		//if(GetDbData(result, g_dtLastRundownDateIni)) {
		//	SetEvent(hEvent_GetRundown);
		//}

		MessageHandler lHandler;
		Message lMessage;
		OVERLAPPED lOverlapped;


		memset(&lMessage, 0, sizeof(lMessage));

		DWORD dwWaittime = g_dwWaittime;

		if(lClientSocket.read((char*)&lMessage, sizeof(lMessage), &lOverlapped, hEvent_SocketRead)) {
			SetEvent(hEvent_GetRundown);

			do {
				restart = false;

				HANDLE lEvents[2] = {hEvent_SocketRead, hEvent_GetRundown};

				DWORD projected_timeout = GetTimeInMilliseconds() + dwWaittime;
				DWORD lObject = WaitForMultipleObjects(2, lEvents, FALSE, dwWaittime);
				dwWaittime = g_dwWaittime;

				if(lObject == WAIT_TIMEOUT) {
					if(lState.miLastMessage != lState.miAckMessage) {
						std::cout << "Last Message " << lState.miLastMessage << " is out of sync with Acked Message" << lState.miAckMessage << std::endl;
					}
					else {
						int iMessage = lState.IncrementMessageCount();
						MessageKeepAlive tKeepAlive(iMessage);
						lClientSocket.write((char*)&tKeepAlive, tKeepAlive.Length2Send());
					}

					SetEvent(hEvent_GetRundown);
				}
				else
				if(lObject == WAIT_OBJECT_0) {
					if(lOverlapped.hEvent) {
						DWORD numberOfBytesTransferred;
						if(GetOverlappedResult((HANDLE)lClientSocket.mHandle, &lOverlapped, &numberOfBytesTransferred, FALSE)) {
							std::cout << "overlapped number of bytes " << numberOfBytesTransferred << std::endl;
							((char*)&lMessage)[numberOfBytesTransferred] = 0;
						}
					}

					bDone = !lHandler.Dispatch(lMessage, lState);

					std::cout << "completed dispatching" << std::endl << std::endl;

					memset(&lMessage, 0, sizeof(lMessage));
					if(lState.mbDisconnect) {
						bDone = false;
					}
					else
					if(!lClientSocket.read((char*)&lMessage, sizeof(lMessage), &lOverlapped, hEvent_SocketRead)) {
						restart = true;
					}
					else {
						std::cout << "reading... " << std::endl;
					}

					if(lState.miLastMessage == lState.miAckMessage) {
						SetEvent(hEvent_GetRundown);
					}
				}
				else
				if(lObject == WAIT_OBJECT_0 + 1) {
					auto sendResult = [&lState, &lClientSocket](FPMessageLastPowerFocusResultData998& result) -> bool {
						MessageMultiSpindleResult tSpindleResults;

						ConvertMessageResult(result, tSpindleResults);

						char temp[8];
						memcpy(temp, tSpindleResults.mSpindleHeader.mNumberOfSpindles, 4);
						temp[4] = 0;
						int tActualCount = atoi(temp);

						int iMessage = lState.IncrementMessageCount();
						sprintf(temp, "%05d", iMessage);
						memcpy(tSpindleResults.mSpindleHeader.mIdentifier, temp, 5);

						std::cout << "Sending " << tActualCount << " Spindles" << std::endl;

						bool rc = false; 

						/*sizeof(MessageHeader) + sizeof(MessageMultiSpindleHeader) + (sizeof(MessageSpindleData) * tActualCount)*/

						if(lClientSocket.write((char*)&tSpindleResults, strlen((char*)&tSpindleResults))) {
							g_dtLastRundownDateIni = GetOleDateFromYYYYMMDDHHMMSS(tSpindleResults.mSpindleHeader.mCurrrentTime);
							WriteIniFile("TN3000.ini");
							rc = true; 
						}

						return rc; 
					};

					GetRundownResult(result, sendResult);

				}
				else {
					std::cout << "WaitForMultipleObjects returned unexpected status " << std::endl;
				}

				if(lState.mbDisconnect) {
					std::cout << "Disconnecting... Restarting..." << std::endl;
					restart = true;
					lState.mbDisconnect = false;
				}
			} while(!bDone && !restart);

			stRundownQueue_Control._isEmpty = 0;

			ResetEvent(hEvent_SocketRead);

			try {
				lClientSocket.close();
			}
			catch(...) {
				std::cout << "Client Socket close exception" << std::endl;
				restart_count = 500;
			}

			if(restart) {
				if(++restart_count > 500) {
					restart = false;
				}
				else {
					std::cout << "Restarting in 10 seconds " << std::endl;
					Sleep(10000);

					ReadIniFile("TN3000.ini");
				}
			}
		}
	} while(restart);


	g_signalNewRundownAvailable = [](FPMessageLastPowerFocusResultData998& result) {};


	CloseHandle(hEvent_SocketRead);
	CloseHandle(hEvent_GetRundown); 

	delete g_pstRundownQueue; 

	return bDone;
}

