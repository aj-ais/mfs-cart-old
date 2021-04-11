
function prompt{'>'}

$currentLocation = (get-location).Path
write-host $currentLocation


$doInstallSqlServer=$false
$x=$error.count
try {
	import-module -ErrorAction stop -name sqlserver
}
catch {
	$doInstallSqlServer=$true
}
if(-not $doInstallSqlSErver) {
	$doInstallSqlServer = $x -ne $error.count
}

if($doInstallSqlServer) {
	[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls -bor [Net.SecurityProtocolType]::Tls11 -bor [Net.SecurityProtocolType]::Tls12
	Install-PackageProvider -Name NuGet
	install-module -Name SqlServer -AllowClobber
	install-module -Name ImportExcel -AllowClobber
	import-module sqlserver
}





# $sqlparams = @{'server'='(LocalDB)\MSSQLLocalDB';'Database'='C:\DS7CART\SEQUENCE\DS7CARTSEQUENCES.MDF'}
$sqlparams = @{'server'='(LocalDB)\MSSQLLocalDB';'Database'='C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES.MDF'}


$sqlcmdErrors = [System.Collections.ArrayList]@()



function logSqlExceptionString {
	param(
		[Parameter(Mandatory)]
		[string]$ex
		#[System.Management.Automation.ErrorRecord]$ex
	)
	$sqlcmdErrors.Add($ex)
}


try {
    invoke-sqlcmd -ErrorAction stop -server '(LocalDB)\MSSQLLocalDB' -inputfile ".\importFBDatabaseWorkFiles\SQLAttachDS7CartSequences.sql"
}
catch {
	logSqlExceptionString($_)
}



$fileName = join-path (get-location).Path 'importFBDatabaseWorkFiles\FBTorques.xlsx'
$workSheets = @('Sheet1', 'Sheet2', 'Sheet3')
$workSheets.foreach({
    try {
        Invoke-sqlcmd -ErrorAction stop @sqlparams -Query "drop table [dbo].$_$"
    }
    catch {
        logSqlExceptionString($_)
    }
})

$workSheets.foreach({
    try {
        $hashTable = import-excel -path $fileName -WorksheetName $_ -erroraction stop
        Write-SqlTableData -ServerInstance $sqlparams['server'] -Database $sqlparams['Database'] -inputdata $hashTable -schemaname 'dbo' -TableName "$_$" -force
    }
    catch {
        logSqlExceptionString($_)
    }
})



try {
    invoke-sqlcmd @sqlparams -inputfile ".\importFBDatabaseWorkFiles\SQLImportTorqueSchedule.sql"
}
catch {
	logSqlExceptionString($_)
}


try {
    invoke-sqlcmd @sqlparams -inputfile ".\importFBDatabaseWorkFiles\SQLImportTorqueElectricRoomV2.sql"
}
catch {
	logSqlExceptionString($_)
}



$sqlcmdErrors.foreach({
    write-host $_
})



$sqlselect = "select count(*) as cnt from dbo.sequences"
try {
    $sequencesCnt = Invoke-sqlcmd -ErrorAction stop @sqlparams -Query $sqlselect
}
catch {
	logSqlExceptionString($_)
}

$sequencesCnt = $sequencesCnt['cnt']

write-host ($sequencesCnt | ConvertTo-Json)


Write-Host "Press any key to exit..."
$Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")



