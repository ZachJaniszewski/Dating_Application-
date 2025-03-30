CREATE TABLE [dbo].[tblPersonProfiles]
(
	[Id] int NOT NULL PRIMARY KEY,
	[UserId] int not null,
	[FirstName] nvarchar(255) not null,
	[LastName] nvarchar(255) not null,
	[ProfilePicture] nvarchar(max),
	[Email] nvarchar(255) not null,
	[Bio] nvarchar(max) not null,
    [Age] INT NOT NULL,
	[Gender] nvarchar(255) not null, 
    [Birthday] DATETIME NOT NULL
)
