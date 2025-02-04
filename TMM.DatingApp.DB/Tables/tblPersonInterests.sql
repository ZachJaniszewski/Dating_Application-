CREATE TABLE [dbo].[tblPersonInterests]
(
	[Id] int IDENTITY NOT NULL PRIMARY KEY,
	[PersonId] uniqueidentifier NULL,
	[InterestId] uniqueidentifier NULL
)
