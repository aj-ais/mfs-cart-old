// stdafx_crt.h : include file for unmanaged standard system include files.
//

#pragma once



#include "stdafx_windows.h" 

#ifdef max 
#undef max 
#endif 

#ifdef min 
#undef min 
#endif 

#include <fcntl.h>
#include <stdlib.h>
#include <assert.h>

#include <math.h>

#include <Commdlg.h>


#include <ctime>
#include <ios>
#include <iomanip>
#include <iostream>
#include <sstream>
#include <fstream>
#include <map>
#include <set>
#include <utility>
#include <stack>
#include <vector>
#include <algorithm>
#include <functional>
#include <limits>

#if _MSC_VER > 1700
#include <unordered_map>
#endif


#include "IPCInterface.h"
#include "WSIParser.h" 

#pragma comment(lib, "Ws2_32.lib")
#pragma comment(lib, "Shell32.lib")
#pragma comment(lib, "Shlwapi.lib")
#pragma comment(lib, "DS7Singleton.lib")

#define APIEXP 

#define DEFAULT_BUFFER_SIZE (131072 + 1024)

void __stdcall GetLocalMachineIPAddress(char* buf); 

