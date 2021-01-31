// stdafx_crt.cpp : source file that includes just the standard includes
// compile without /clr.

#pragma unmanaged


#include "stdafx_crt.h" 


#define WSICLASSFACTORY_IMPL 

#include "FEPTelegrams.h"


#define OLE_DATE_IMPL

#include "OleDate.h"

#include "ToolsNet.h"


#include "Ws2tcpip.h"
#include "winsock2.h"

char g_sz_local_ip_address[16][64];


bool GetLocalMachineCredentials(SOCKET sock) {
	bool rc = false;
	DWORD bytes_returned;

	memset(g_sz_local_ip_address, 0, sizeof(g_sz_local_ip_address));

	//	Find out local ip address that is not loopback and is not down. 
	//	Use WSAIoctl with option SIO_GET_INTERFACE_LIST. 
	//	Use iiFlags field in returned INTERFACE_INFO to select proper ip address. 
	//	IFF_UP = 0x00000001; 
	//	IFF_BROADCAST = 0x00000002; 
	//	IFF_LOOPBACK = 0x00000004; 
	//	IFF_POINTTOPOINT = 0x00000008; 
	//	IFF_MULTICAST = 0x00000010; 

	INTERFACE_INFO interface_info[32];
	if(WSAIoctl(sock, SIO_GET_INTERFACE_LIST, 0, 0, interface_info, sizeof(interface_info), &bytes_returned, 0, 0) != 0) {
		OutputDebugString(TEXT("XSoftOpen::GetLocalMachineCredentials()-> Can not obtain interfaces list.\r\n"));
	}

	int nAddr = 0;

	unsigned int j;
	for(j = 0; j < bytes_returned / sizeof(INTERFACE_INFO); ++j) {
		if(interface_info[j].iiFlags & IFF_LOOPBACK) {
		}
		else
			if(interface_info[j].iiFlags & IFF_UP) {
				if(NULL != InetNtopA(AF_INET, &interface_info[j].iiAddress.AddressIn.sin_addr, g_sz_local_ip_address[nAddr], 64)) {
					rc = true;
					if(++nAddr > 15) {
						break;
					}
				}
			}
	}

	return rc;
}


void __stdcall GetLocalMachineIPAddress(char* buf) {
	if(strlen(g_sz_local_ip_address[0]) == 0) {
		SOCKET s = socket(AF_INET, SOCK_DGRAM, 0);
		GetLocalMachineCredentials(s);
		closesocket(s);
	}
	strcpy(buf, g_sz_local_ip_address[0]);
}

