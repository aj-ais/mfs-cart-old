


set IDENTITY_INSERT [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Sequences] ON
insert into [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Sequences]
(
	[SeqID]
	,[Description]
	,[Category1Label]
	,[Category4Label]
	,[TorqueUnits]
)
select [Torque Number] as [SeqID], 
[Family] as [Description], 
[Flange Torque Schedule] as [Category1Label], 
cast([Torque Number] as nvarchar(10)) + ' ' + [System Abbreviation] + ' ' + [Size] as [Category4Label],
'lb-ft' as [TorqueUnits]

FROM [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Sheet1$]





insert into [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Steps] 
(
	[SeqID]
	,[Step#]
	,[Description]
	,[NumberOfFasteners]
	,[TargetTorque]
	,[HighTqLim]
	,[LowTqLim]
	,[ThresholdTk]
	,[DownShiftTk]
	,[DownShiftSpd]
	,[RunDownSpd]
	,[AngleEnable]
	,[Ang_H]
	,[Ang_L]
	,[TorqueUnits]
)

select 
[SeqID], 
[Step#],
[Description], 
[NumberOfFasteners],
cast([PreTorque] as float) as [TargetTorque],
cast([PreTorque] as float)*1.15 AS [HighTqLim], 
cast([PreTorque] as float)*0.85 AS [LowTqLim], 
cast([PreTorque] as float)*0.45 AS [ThresholdTk], 
cast([PreTorque] as float)*0.65 AS [DownShiftTk], 
40 as [DownShiftSpd],
200 as [RunDownSpd], 
0 as [AngleEnable],
9999 as [Ang_H], 
0 as [Ang_L],
'lb-ft' as [TorqueUnits]


from (
select [Torque Number] as [SeqID], 
SUBSTRING('PreTrq. ' + [Size] + ' ' + [Family], 1, 50) as [Description], 
[Bolt Quantity] as [NumberOfFasteners],
1 as '5', 2 as '10', 3 as '15', 4 as '20', 5 as '25', 6 as '30', 7 as '35', 8 as '40', 9 as '45', 10 as '50', 11 as '55', 12 as '60', 
[Torque (Ft/Lbs)] as [Torque]
FROM [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Sheet1$] 

) as p UNPIVOT (
[Step#] for [PreTorque] in ([5], [10], [15], [20], [25], [30], [35], [40], [45], [50], [55], [60])
) as unp

where [PreTorque] < ([Torque] * 0.9)








insert into [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Steps] 
(
	[SeqID]
	,[Step#]
	,[Description]
	,[NumberOfFasteners]
	,[TargetTorque]
	,[HighTqLim]
	,[LowTqLim]
	,[ThresholdTk]
	,[DownShiftTk]
	,[DownShiftSpd]
	,[RunDownSpd]
	,[AngleEnable]
	,[Ang_H]
	,[Ang_L]
	,[TorqueUnits]
)

select 
[SeqID], 
[Step#] = (select MAX([Step#]) + 1 from [Steps] where p.SeqID = SeqID),
[Description], 
[NumberOfFasteners],
cast([Torque] as float) as [TargetTorque],
cast([Torque] as float)*1.15 AS [HighTqLim], 
cast([Torque] as float)*0.85 AS [LowTqLim], 
cast([Torque] as float)*0.45 AS [ThresholdTk], 
cast([Torque] as float)*0.65 AS [DownShiftTk], 
40 as [DownShiftSpd],
200 as [RunDownSpd], 
0 as [AngleEnable],
9999 as [Ang_H], 
0 as [Ang_L],
'lb-ft' as [TorqueUnits]


from (
select [Torque Number] as [SeqID], 
SUBSTRING('FinalTrq. ' + [Size] + ' ' + [Family], 1, 50) as [Description], 
[Bolt Quantity] as [NumberOfFasteners],
[Torque (Ft/Lbs)] as [Torque]
FROM [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].[Sheet1$] 

) as p

delete from [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].Steps where SeqID > 300
delete from [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].Sequences where SeqID > 300


delete from [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].Steps
delete from [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF].[dbo].Sequences





