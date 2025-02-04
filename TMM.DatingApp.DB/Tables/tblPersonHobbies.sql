CREATE TABLE [dbo].[tblPersonHobbies]
(
	[Id] INT IDENTITY NOT NULL PRIMARY KEY,
	[PersonId] uniqueidentifier NULL,
	[HobbyId] int NULL,
	foreign key (PersonId) REFERENCES tblPersonProfile(Id)
)
