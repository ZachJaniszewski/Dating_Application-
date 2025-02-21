CREATE TABLE [dbo].[tblPersonProfiles]
(
	[Id] int NOT NULL PRIMARY KEY,
	[UserId] int NULL,
	[FirstName] nvarchar(255) NULL,
	[LastName] nvarchar(255) NULL,
	[ProfilePicture] nvarchar(max) NULL,
	[Email] nvarchar(255) NULL,
	[Bio] nvarchar(max) NULL,
	[Gender] nvarchar(255) NULL
)
