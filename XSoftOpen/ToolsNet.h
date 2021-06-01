#pragma once

#include "WSISerializableStruct.h"

extern std::function<void(FPMessageLastPowerFocusResultData998& result)> g_signalNewRundownAvailable;

extern DWORD _stdcall ToolsNetMain(LPVOID); 

extern std::string g_defaultIpaddress;


struct CCyclesControlStruct {

	std::string _currentfile;
	int _pcurrent;

	int _resultSequenceNumber; 

	int _isEmpty; 
};
BEGIN_WSI_SERIALIZATION_OBJECT(CCyclesControlStruct)
CONTAINS_FLAT_MEMBER(_currentfile, CurrentFile)
CONTAINS_FLAT_MEMBER(_pcurrent, CurrentPos)
CONTAINS_FLAT_MEMBER(_resultSequenceNumber, ResultSequenceNumber)
CONTAINS_FLAT_MEMBER(_isEmpty, IsEmpty)
END_WSI_SERIALIZATION_OBJECT()

AUTOCREATE_WSI_SERIALIZATION_OBJECT(CCyclesControlStruct)



class CToolsNetCyclesCtl: public IWSISerializableStruct<CCyclesControlStruct> {
public:
	void Init(const std::string& folder) {
		Filename() = folder + "\\ToolsNetCyclesCtl.txt";
	}
};





class AnsiString: public std::string {
public:
	int GetLength() const {
		return (int)this->size();
	}

	AnsiString Left(size_t length) const {
		return AnsiString(this->substr(0, length));
	}
	AnsiString Mid(size_t pos, size_t length) const {
		return AnsiString(this->substr(pos, length));
	}
	AnsiString Mid(size_t iFirst) const {
		return(Mid(iFirst, GetLength() - iFirst));
	}

	AnsiString SubString(size_t off, size_t count) {
		return substr(off, count);
	}

	AnsiString() {
	}
	AnsiString(const std::string& str) : std::string(str) {
	}
	AnsiString(const char * str) : std::string(str) {
	}
	AnsiString(const char * str, size_t len) : std::string(str, len) {
	}
	//AnsiString& operator=(const std::string& str) {
	//	return *this = str;
	//}
	//AnsiString& operator=(const char * str) {
	//	return *this = str;
	//}
	char& operator[](int j) {
		return std::string::operator[](j);
	}

	operator const char*() const {
		const char* val = this->c_str();
		return val;
	}

	const char* GetBuffer(size_t nMinBufferLength) {
		if(nMinBufferLength > size()) {
			resize(nMinBufferLength);
		}
		return c_str();
	}

	inline char GetAt(size_t j) {
		return data()[(int)j];
	}
	inline void SetAt(size_t j, char x) {
		(*this)[(int)j] = x;
	}
	inline size_t Length() {
		return size();
	}


	void Format(const char * format, ...) {
		char buffer[1024];

		va_list ap;
		va_start(ap, format);
		_vsnprintf_s(buffer, 1024, _TRUNCATE, format, ap);
		va_end(ap);

		*this = buffer;
	}
};



