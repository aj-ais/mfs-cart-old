
--USE [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF]
--GO


delete from [dbo].[Steps] where [SeqID] < 2000
delete from [dbo].[Sequences] where [SeqID] < 2000


set IDENTITY_INSERT [dbo].[Sequences] ON; 


DECLARE @scheduleType TABLE (prefix varchar(10), idOffset int, speedSuppressor int )
insert @scheduleType values('', 0, 1)
--insert @scheduleType values('AUDIT:', 500, 0)

DECLARE @stepType TABLE (prefix varchar(10), idOffset int, speedSuppressor int, [step#] int )
insert @stepType values('', 0, 1, 1)
--insert @scheduleType values('AUDIT:', 500, 0, 2)
insert @stepType values('AUDIT:', 0, 0, 2)


insert into [dbo].[Sequences]
(
	[SeqID]
	,[Description]
	,[Category1Label]
	,[Category4Label]
	,[TorqueUnits]
)
select [Torque Number] + idOffset as [SeqID], 
[Family] as [Description], 
CONCAT([prefix], [Flange Torque Schedule]) as [Category1Label], 
cast([Torque Number] as nvarchar(10)) + ' ' + [System Abbreviation] + ' ' + [Size] as [Category4Label],
'lb-ft' as [TorqueUnits]

FROM [dbo].[Sheet1$], @scheduleType



DECLARE @BarCodeDetails TABLE (
	[Category1Label] varchar(50), 
	[Category4Label] varchar(50), 
	BarCode	varchar(40)
)

INSERT INTO @BarCodeDetails
select CONCAT([prefix], [Flange Torque Schedule]) as [Category1Label], cast([Torque Number] as nvarchar(10)) + ' ' + [System Abbreviation] + ' ' + [Size] as [Category4Label], BarCode
FROM [dbo].[Sheet1$], @scheduleType where BarCode is not NULL

update s set s.Category3Label = b.BarCode from dbo.Sequences s join @BarCodeDetails b on s.Category1Label = b.Category1Label and s.Category4Label = b.Category4Label




insert into [dbo].[Steps] 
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
FROM [dbo].[Sheet1$] 

) as p UNPIVOT (
[Step#] for [PreTorque] in ([5], [10], [15], [20], [25], [30], [35], [40], [45], [50], [55], [60])
) as unp

where [PreTorque] < ([Torque] * 0.9)






insert into [dbo].[Steps] 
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
[Step#] = ROW_NUMBER() over (PARTITION BY [SeqID] order by [SeqID], [step#]) + ISNULL((select MAX([Step#]) from [Steps] where p.SeqID = SeqID), 0),
[Description], 
[NumberOfFasteners],
cast([Torque] as float) as [TargetTorque],
cast([Torque] as float)*1.15 AS [HighTqLim], 
cast([Torque] as float)*0.85 AS [LowTqLim], 
cast([Torque] as float)*0.45 AS [ThresholdTk], 
cast([Torque] as float)*0.65 AS [DownShiftTk], 
40 * speedSuppressor as [DownShiftSpd],
200 * speedSuppressor as [RunDownSpd], 
0 as [AngleEnable],
9999 as [Ang_H], 
0 as [Ang_L],
'lb-ft' as [TorqueUnits]


from (
select [Torque Number] + idOffset as [SeqID], 
CONCAT([prefix], SUBSTRING('FinalTrq. ' + [Size] + ' ' + [Family], 1, 50)) as [Description], 
[Bolt Quantity] as [NumberOfFasteners],
[Torque (Ft/Lbs)] as [Torque],
speedSuppressor,
[step#]
FROM [dbo].[Sheet1$], @stepType 

) as p





