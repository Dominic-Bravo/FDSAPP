CREATE TABLE [dbo].[WaterData] (
    [Id]         INT            NOT NULL,
    [Timestamp]  DATETIME       NOT NULL,
    [WaterFlow]  DECIMAL (8, 2) NULL,
    [WaterLevel] DECIMAL (8, 2) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

