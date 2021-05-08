

--USE [C:\PROGRAMDATA\DS7CART\SEQUENCE\DS7CARTSEQUENCES.MDF]
--GO

DECLARE @stepType TABLE (prefix varchar(10), idOffset int, speedSuppressor int )
insert @stepType values('', 0, 1)
--insert @stepType values('AUDIT:', 0, 0)

update [dbo].[Sheet2$] set Equipment = 'N' where Equipment = 'Y'
update [dbo].[Sheet3$] set Equipment = 'N' where Equipment = 'Y'

update [dbo].Sheet2$ set [Units] = 'lb-ft' where [Units] LIKE('F.P%')
update [dbo].Sheet3$ set [Units] = 'lb-ft' where [Units] LIKE('F.P%')
update [dbo].Sheet2$ set [Units] = 'lb-in' where [Units] LIKE('I.P%')
update [dbo].Sheet3$ set [Units] = 'lb-in' where [Units] LIKE('I.P%')


DELETE t2
FROM dbo.Sheet2$ t2
JOIN dbo.Sequences s on
CONCAT(CASE t2.Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' Bolt ', t2.Bolt) = s.[Description]
AND 
t2.Building = s.Category1Label
AND 
CONCAT(t2.Station, ' ', CASE t2.Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', t2.Bolt) = s.[Category4Label]
AND 
t2.Units = s.TorqueUnits;

DELETE t3
FROM dbo.Sheet3$ t3
JOIN dbo.Sequences s 
ON CONCAT(CASE t3.Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' Bolt ', t3.Bolt) = s.[Description]
AND t3.Building = s.Category1Label
AND CONCAT(t3.Station, ' ', CASE t3.Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', t3.Bolt) = s.[Category4Label]
AND t3.Units = s.TorqueUnits;


set IDENTITY_INSERT [dbo].[Sequences] ON; 

insert into [dbo].[Sequences]
(
	[SeqID]
	,[Description]
	,[Category1Label]
	,[Category4Label]
	,[TorqueUnits]
)
select MAX([Torque Number 2]) as [SeqID], 
CONCAT(CASE Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' Bolt ', Bolt) as [Description], 
Building as [Category1Label], 
CONCAT(Station, ' ', CASE Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', Bolt) as [Category4Label],
Units as [TorqueUnits]

FROM (
select [Torque Number 2], Bolt, Station, Building, [Feeder-Equipment], [Source], Units, Equipment from [dbo].[Sheet2$] 
union all
select [Torque Number 2], Bolt, Station, Building, [Feeder-Equipment], [Source], Units, Equipment from [dbo].[Sheet3$] 
) x

group by Station, Building, Bolt, Units, Equipment


DECLARE @BarCodeDetails TABLE (
	[Category1Label] varchar(50), 
	[Category4Label] varchar(50), 
	BarCode	varchar(40)
)

INSERT INTO @BarCodeDetails
select Building as [Category1Label], CONCAT(Station, ' ', CASE Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', Bolt) as [Category4Label], BarCode
FROM (
select Building, Station, Equipment, Bolt, CONVERT(VARCHAR(40),BarCode) as BarCode from [dbo].[Sheet2$] where BarCode is not NULL
union all
select Building, Station, Equipment, Bolt, CONVERT(VARCHAR(40),BarCode) as BarCode from [dbo].[Sheet3$] where BarCode is not NULL
) x;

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
ROW_NUMBER() over (PARTITION BY [SeqID] order by [SeqID]) as [Step#],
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
select 
CONCAT([Feeder-Equipment], ' ', [Source], ' ', CASE Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', Bolt) as [Description], 
[Quantity] as [NumberOfFasteners],
[Torque] as [Torque],
[Units] as [Units],
[SeqID]

FROM 
(
select Station, Building, [Feeder-Equipment], [Source], Equipment, Bolt, Quantity, Torque, Units from [dbo].[Sheet2$] 
union all
select Station, Building, [Feeder-Equipment], [Source], Equipment, Bolt, Quantity, Torque, Units from [dbo].[Sheet3$] 
) x 
join [dbo].[Sequences] y

on [Category4Label]=CONCAT(Station, ' ', CASE Equipment WHEN 'Y' THEN 'Equipment' ELSE 'Feeder' END, ' ', Bolt) and [Category1Label]=Building

) as p, @stepType






