
USE [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES_ProgramData.MDF]
GO


delete from [dbo].[Steps] where ([SeqID] BETWEEN 2000 and 3000) or ([SeqID] BETWEEN 4000 and 5000)
delete from [dbo].[Sequences] where ([SeqID] BETWEEN 2000 and 3000) or ([SeqID] BETWEEN 4000 and 5000)


DECLARE @scheduleType TABLE (prefix varchar(10), idOffset int, speedSuppressor int )
insert @scheduleType values('', 0, 1)
--insert @scheduleType values('AUDIT:', 500, 0)

DECLARE @stepType TABLE (prefix varchar(10), idOffset int, speedSuppressor int, [step#] int )
insert @stepType values('', 0, 1, 1)
--insert @scheduleType values('AUDIT:', 500, 0, 2)
insert @stepType values('AUDIT:', 0, 0, 2)


set IDENTITY_INSERT [dbo].[Sequences] ON; 

insert into [dbo].[Sequences]
(
	[SeqID]
	,[Description]
	,[Category1Label]
	,[Category4Label]
	,[TorqueUnits]
)
select [Torque Number] as [SeqID], 
CONCAT('Bolt ', Bolt) as [Description], 
CONCAT([prefix], Station, ':', Building) as [Category1Label], 
CONCAT([Feeder-Equipment], ' ', [Source]) as [Category4Label],
Units as [TorqueUnits]

FROM (
select [Torque Number], Bolt, Station, Building, [Feeder-Equipment], [Source], Units from [dbo].[Sheet2$] 
union all
select [Torque Number], Bolt, Station, Building, [Feeder-Equipment], [Source], Units from [dbo].[Sheet3$] 
) x, @scheduleType



update [dbo].[Sequences] set [TorqueUnits] = 'lb-ft' where [TorqueUnits] LIKE('F.P%')
update [dbo].[Sequences] set [TorqueUnits] = 'lb-in' where [TorqueUnits] LIKE('I.P%')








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
CONCAT([prefix], [Description]) as [Description], 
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
[Units] as [TorqueUnits]


from (
select [Torque Number] as [SeqID], 
ROW_NUMBER() over (PARTITION BY [Torque Number] order by [Torque Number], y.[step#]) as [Step#],
CONCAT('Bolt ', Bolt) as [Description], 
[Quantity] as [NumberOfFasteners],
[Torque] as [Torque],
[Units] as [Units],
speedSuppressor,
[prefix]

FROM (
select [Torque Number], Bolt, Quantity, Torque, Units from [dbo].[Sheet2$] 
union all
select [Torque Number], Bolt, Quantity, Torque, Units from [dbo].[Sheet3$] 
) x, @stepType y

) as p


update [dbo].[Steps] set [TorqueUnits] = 'lb-ft' where [TorqueUnits] LIKE('F.P%')
update [dbo].[Steps] set [TorqueUnits] = 'lb-in' where [TorqueUnits] LIKE('I.P%')



