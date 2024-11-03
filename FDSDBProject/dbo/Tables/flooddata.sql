CREATE TABLE [dbo].[flooddata] (
    [Id]      INT            IDENTITY (1, 1) NOT NULL,
    [Sensor1] NVARCHAR (100) NULL,
    [Sensor2] NVARCHAR (100) NULL,
    [Sensor3] NVARCHAR (100) NULL,
    CONSTRAINT [PK_flooddata] PRIMARY KEY CLUSTERED ([Id] ASC)
);

