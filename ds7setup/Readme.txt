
Install steps: 

1) accessdatabaseengine_X64.exe
2) SqlLocalDB.msi
3) Release\ds7setup.msi

4) If this setup is for the first time on this system, then copy C:\ProgramData\DSCART2 to C:\ProgramData\DSCART. 
Otherwise merge C:\ProgramData\DSCART2 to C:\ProgramData\DSCART (what files to merge may depend on the virsion of setup).

5) If this setup is for the first time on this system, then right click on importFBDatabase.ps1, and select Run with PowerShell (Admin). 
If the slection is not available, restart Windows Explorer, and try again. 
This step installes sqlserver and importExcel modules. 

6) right click on importFBDatabase.ps1, and select Run with PowerShell, i.e. no admin option. The difference is that the (Admin) option starts in C:\WINDOWS\system32, and no Admin option starts in current folder. 


