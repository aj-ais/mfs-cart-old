USE [TorqueManagement]
GO

/****** Object:  Table [dbo].[torque_sequence_step]    Script Date: 1/25/2020 10:37:07 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[torque_sequence_step](
	[ID] [numeric](19, 0) NOT NULL,
	[angle_high] [float] NULL,
	[angle_low] [float] NULL,
	[angle_variance] [float] NULL,
	[build_sequence] [int] NULL,
	[downshift_speed] [float] NULL,
	[downshift_torque] [float] NULL,
	[dynamic_strategy_type] [smallint] NULL,
	[dynamic_torque] [float] NULL,
	[dynamic_torque_high] [float] NULL,
	[dynamic_torque_low] [float] NULL,
	[dynamic_variance] [float] NULL,
	[FNA] [varchar](255) NULL,
	[fna_description] [varchar](255) NULL,
	[no_static_audit] [bit] NULL,
	[PAD] [varchar](255) NULL,
	[part_number] [varchar](255) NULL,
	[QUANTITY] [int] NULL,
	[run_down_speed] [float] NULL,
	[run_down_speed_high] [float] NULL,
	[run_down_speed_low] [float] NULL,
	[rundown_mode] [smallint] NULL,
	[static_torque] [float] NULL,
	[static_torque_high] [float] NULL,
	[static_torque_low] [float] NULL,
	[static_variance] [float] NULL,
	[step_number] [int] NULL,
	[target_angle] [float] NULL,
	[target_torque] [float] NULL,
	[threshold_torque] [float] NULL,
	[torque_filter] [float] NULL,
	[trigger_torque] [float] NULL,
	[upc_code] [varchar](255) NULL,
	[torque_sequence_id] [numeric](19, 0) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[torque_sequence_step] ADD  DEFAULT ((0)) FOR [no_static_audit]
GO

ALTER TABLE [dbo].[torque_sequence_step]  WITH CHECK ADD  CONSTRAINT [trqsqncesteptrqsqnceid] FOREIGN KEY([torque_sequence_id])
REFERENCES [dbo].[torque_sequence] ([ID])
GO

ALTER TABLE [dbo].[torque_sequence_step] CHECK CONSTRAINT [trqsqncesteptrqsqnceid]
GO

