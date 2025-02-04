CREATE TABLE [dbo].[tblPersonInterests]
(
	[Id] int IDENTITY NOT NULL PRIMARY KEY,
	[PersonId] uniqueidentifier NULL,
	[InterestId] int NULL,
	FOREIGN KEY (PersonId) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (InterestId) REFERENCES tblInterest (Id)
)
