
function prompt{'>'}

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


$fileName = join-path (get-location).Path 'FBTorques.xlsx'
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
    invoke-sqlcmd @sqlparams -inputfile ".\ImportTorqueSchedule.sql"
}
catch {
	logSqlExceptionString($_)
}


try {
    invoke-sqlcmd @sqlparams -inputfile ".\ImportTorqueElectricRoomV2.sql"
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




