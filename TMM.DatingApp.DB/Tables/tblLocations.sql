CREATE TABLE [dbo].[tblLocations]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[Address] nvarchar(50) not null,
	[City] nvarchar(25) not null,
	[State] nvarchar(2) not null,
	[Zip] nvarchar(10) not null,
	[Phone] nvarchar(10) not null,
	[Rating] int not null
)
