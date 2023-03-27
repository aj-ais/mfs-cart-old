USE [TorqueManagement]
GO

/****** Object:  Table [dbo].[torque_sequence]    Script Date: 1/25/2020 10:35:05 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[torque_sequence](
	[ID] [numeric](19, 0) NOT NULL,
	[AREA] [varchar](255) NULL,
	[BUILD] [varchar](255) NULL,
	[creation_date] [datetime2](7) NOT NULL,
	[creator_name] [varchar](255) NULL,
	[DESCRIPTION] [varchar](255) NULL,
	[model_year] [int] NULL,
	[PROGRAM] [varchar](255) NOT NULL,
	[STATION] [varchar](255) NOT NULL,
	[torque_units] [varchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UNQ_torque_sequence_0] UNIQUE NONCLUSTERED 
(
	[PROGRAM] ASC,
	[STATION] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

