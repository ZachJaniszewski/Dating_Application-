CREATE TABLE [dbo].[tblMatches]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[PersonId1] int not null,
	[PersonId2] int not null,
	[LocationId] int not null,
	[IsActive] bit not null
)
