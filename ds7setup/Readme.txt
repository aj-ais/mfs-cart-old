
Install steps: 

1) accessdatabaseengine_X64.exe
2) SqlLocalDB.msi
3) ds7setup.msi
4) If this is the first time on this system, then right click on importFBDatabase.ps1, and select Run with PowerShell (Admin). 
If the slection is not available, restart Windows Explorer, and try again. 
This step installes sqlserver and importExcel modules. 
5) right click on importFBDatabase.ps1, and select Run with PowerShell, i.e. no admin option. The difference is that the (Admin) option starts in C:\WINDOWS\system32, and no Admin option starts in current folder. 


