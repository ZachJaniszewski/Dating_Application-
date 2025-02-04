CREATE TABLE [dbo].[tblPersonProfile]
(
	[Id] int identity NOT NULL PRIMARY KEY,
	[UserId] uniqueidentifier NULL,
	[FirstName] nvarchar(255) NULL,
	[LastName] nvarchar(255) NULL,
	[ProfilePicture] nvarchar(max) NULL,
	[Email] nvarchar(255) NULL,
	[Bio] nvarchar(max) NULL
)
