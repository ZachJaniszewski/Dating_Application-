CREATE TABLE [dbo].[tblMatches]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[PersonId1] int NULL,
	[PersonId2] int NULL,
	[LocationId] int NULL,
	[IsActive] bit NULL
)
