CREATE TABLE [dbo].[tblPersonFoods]
(
	[Id] uniqueidentifier NOT NULL PRIMARY KEY,
	[PersonId] uniqueidentifier NULL,
	[FoodId] int,
	FOREIGN KEY (PersonId) REFERENCES tblPersonProfile (Id),
	FOREIGN KEY (FoodId) REFERENCES tblFood (Id)
)
