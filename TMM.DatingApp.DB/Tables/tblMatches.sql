CREATE TABLE [dbo].[tblMatches]
(
	[Id] INT IDENTITY NOT NULL PRIMARY KEY,
	[PersonId1] int NULL,
	[PersonId2] int NULL,
	[LocationId] int NULL,
	[IsActive] bit NULL,
	FOREIGN KEY (PersonId1) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (PersonId2) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (LocationId) REFERENCES tblLocation (Id)
)
