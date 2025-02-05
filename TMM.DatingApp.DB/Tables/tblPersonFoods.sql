CREATE TABLE [dbo].[tblPersonFoods]
(
	[Id] int NOT NULL PRIMARY KEY,
	[PersonId] int NULL,
	[FoodId] int,
	FOREIGN KEY (PersonId) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (FoodId) REFERENCES tblFood (Id)
)
