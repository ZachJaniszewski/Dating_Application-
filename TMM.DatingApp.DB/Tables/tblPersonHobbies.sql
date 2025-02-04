CREATE TABLE [dbo].[tblPersonHobbies]
(
	[Id] INT IDENTITY NOT NULL PRIMARY KEY,
	[PersonId] uniqueidentifier NULL,
	[HobbyId] int NULL,
	FOREIGN KEY (PersonId) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (HobbyId) REFERENCES tblHobby (Id)
)
