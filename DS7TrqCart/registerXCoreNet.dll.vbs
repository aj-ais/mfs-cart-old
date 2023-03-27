'Burakou, Aliaksandr

Set FSO = CreateObject("Scripting.FileSystemObject")
Set WSShell = CreateObject("WScript.Shell")

on error resume next

sourceFolder = WSShell.ExpandEnvironmentStrings("%PROGRAMFILES%") & "\MFSIICART"
Set objFolder = FSO.GetFolder(sourceFolder)

If Not IsObject(objFolder) then
    sourceFolder = WSShell.ExpandEnvironmentStrings("%ProgramFiles(x86)%") & "\MFSIICART"
    Set objFolder = FSO.GetFolder(sourceFolder)
end if 

If Not IsObject(objFolder) then
    sourceFolder = WSShell.ExpandEnvironmentStrings("%ProgramW6432%") & "\MFSIICART"
    Set objFolder = FSO.GetFolder(sourceFolder)
end if 


winSrcFolder = WSShell.ExpandEnvironmentStrings("%windir%") & "\Microsoft.NET\Framework\v4.0.30319"
Set winFolder = FSO.GetFolder(winSrcFolder)

'MsgBox "action current dir.: " & WSShell.CurrentDirectory, vbInformation

if IsObject(winFolder) then 
	cmd = """" & winSrcFolder & "\regasm""" & " """ & sourceFolder & "\bin\XCoreNet.dll"""
	intReturn = WSShell.Run(cmd, 1, true)
	If intReturn <> 0 Then 
		Wscript.Echo "error calling " & cmd
		MsgBox "error calling " & cmd, vbInformation
	End If
Else
	MsgBox winSrcFolder & " does not exist", vbInformation
end if

