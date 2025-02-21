CREATE TABLE [dbo].[tblLocations]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[Address] nvarchar(50) NULL,
	[City] nvarchar(25) NULL,
	[State] nvarchar(2) NULL,
	[Zip] nvarchar(10) NULL,
	[Phone] nvarchar(10) NULL,
	[Rating] int NULL
)
