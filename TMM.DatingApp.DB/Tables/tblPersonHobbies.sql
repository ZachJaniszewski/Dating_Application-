CREATE TABLE [dbo].[tblPersonHobbies]
(
	[Id] INT IDENTITY NOT NULL PRIMARY KEY,
	[PersonId] int NULL,
	[HobbyId] int NULL,
	FOREIGN KEY (PersonId) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (HobbyId) REFERENCES tblHobby (Id)
)
