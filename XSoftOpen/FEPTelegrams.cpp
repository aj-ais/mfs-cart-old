
#pragma unmanaged

#include "stdafx_crt.h"

#define FD_SETSIZE 256

#include "winsock2.h"
#include "Ws2tcpip.h"
#include <Mstcpip.h>

#include "FEPTelegrams.h"


extern const char *_g_loop_ipaddress; 
extern wsi_gate _g_mygate;


BOOL _g_fepheader_is_open_protocol;


size_t FPMessageLastPowerFocusResultData998::ParseStringOfStageResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerFocusStageResult>& parsed_objects/*out*/) {
	if(number_of_values > 99) {
		number_of_values = 0; 
	}
	parsed_objects.resize(number_of_values); 

	if(!begin || begin >= end) {
		return 0; 
	}

	const char* ptr = begin;
	const char* ptr_end = end - 11; 

	std::vector<FPPowerFocusStageResult>::iterator it = parsed_objects.begin(); 
	while(ptr <= ptr_end && it < parsed_objects.end()) {
		sscanf(ptr, "%06d", &(*it)._TorqueValue);
		ptr += 6;
		sscanf(ptr, "%05d", &(*it)._AngleValue);
		ptr += 5;
		++it; 
	}

	return number_of_values; 
}


const char* ParseSpecialValue(const char* ptr/*in*/, const char* end/*in*/, FPPowerMACSVariable& it, int length = 0) {
	it._Name = std::string(ptr, ptr + 20);
	ptr += 20;
	it._Type = std::string(ptr, ptr + 2);
	ptr += 2;
	if(length == 0) {
		sscanf(ptr, "%02d", &length);
		ptr += 2;
	}
	if((ptr + length) <= end) {
		it._Value = std::string(ptr, ptr + length);
	}
	switch(it._Type[0]) {
	case 'I': case 'B':
	it._ValueInt = atoi(it._Value.c_str());
	break; 
	case 'F':
	it._ValueFloat = atof(it._Value.c_str());
	break; 
	}
	return ptr;
}


size_t FPMessageLastPowerMACSResultStationData::ParseStringOfSpecialValues(const char* begin/*in*/, const char* end/*in*/, size_t& number_of_values/*out*/, std::vector<FPPowerMACSVariable>& parsed_objects/*out*/) {
	if(!begin || begin >= end) {
		number_of_values = 0;
	}
	else {   
		if(!sscanf(begin, "%02d", &number_of_values)) {
			number_of_values = 0; 
		}
	}

	parsed_objects.resize(number_of_values);

	const char* ptr = begin;
	const char* ptr_end = end - 24;

	std::vector<FPPowerMACSVariable>::iterator it = parsed_objects.begin();
	while(ptr <= ptr_end && it < parsed_objects.end()) {
		ptr = ParseSpecialValue(ptr, end, (*it)); 
		++it;
	}

	return number_of_values;
}



size_t FPMessageLastPowerMACSResultBoltData::ParseStringOfSpecialValues(const char* begin/*in*/, const char* end/*in*/, size_t& number_of_values/*out*/, std::vector<FPPowerMACSSpecialStepVariable>& parsed_objects/*out*/) {
	if(!begin || begin >= end) {
		number_of_values = 0;
	}
	else {
		if(!sscanf(begin, "%02d", &number_of_values)) {
			number_of_values = 0;
		}
	}

	parsed_objects.resize(number_of_values);

	const char* ptr = begin;
	const char* ptr_end = end - 26;

	std::vector<FPPowerMACSSpecialStepVariable>::iterator it = parsed_objects.begin();
	while(ptr <= ptr_end && it < parsed_objects.end()) {
		ptr = ParseSpecialValue(ptr, end, (*it));
		if((ptr + 2) <= end) {
			if(sscanf(ptr, "%02d", &(*it)._StepNumber)) {
				(*it)._isvalid = true;
			}
			else {
				(*it)._StepNumber = -1;
			}
		}
		ptr += 2; 
		++it;
	}

	return number_of_values;
}


size_t FPMessageLastPowerMACSResultBoltData::ParseStringOfStepResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerMACSStepVariable>& parsed_objects/*out*/) {
	if(!begin || begin >= end) {
		number_of_values = 0;
	}

	parsed_objects.resize(number_of_values);

	size_t count = 0; 

	const char* ptr = begin;
	const char* ptr_end = end - 31;
	std::vector<FPPowerMACSStepVariable>::iterator it = parsed_objects.begin();
	while(ptr <= ptr_end && it < parsed_objects.end()) {
		ptr = ParseSpecialValue(ptr, end, (*it), 7);
		if((ptr + 2) <= end) {
			if(!sscanf(ptr, "%02d", &(*it)._StepNumber)) {
				(*it)._StepNumber = -1; 
			}
			++count; 
		}
		ptr += 2; 
		++it;
	}

	return count; 
}


size_t FPMessageLastPowerMACSResultBoltData::ParseStringOfBoltResults(const char* begin/*in*/, const char* end/*in*/, size_t number_of_values/*in*/, std::vector<FPPowerMACSBoltVariable>& parsed_objects/*out*/) {
	if(!begin || begin >= end) {
		number_of_values = 0;
	}

	parsed_objects.resize(number_of_values);

	size_t count = 0;

	const char* ptr = begin;
	const char* ptr_end = end - 31;
	std::vector<FPPowerMACSBoltVariable>::iterator it = parsed_objects.begin();
	while(ptr <= ptr_end && it < parsed_objects.end()) {
		ptr = ParseSpecialValue(ptr, end, (*it), 7);
		(*it)._isvalid = true; 
		++count; 
		++it;
	}

	return count;
}
