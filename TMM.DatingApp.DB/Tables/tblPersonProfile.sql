CREATE TABLE [dbo].[tblPersonProfile]
(
	[Id] uniqueidentifier NOT NULL PRIMARY KEY,
	[UserId] uniqueidentifier NULL,
	[FirstName] nvarchar(255) NULL,
	[LastName] nvarchar(255) NULL,
	[ProfilePicture] nvarchar(max) NULL,
	[Email] nvarchar(255) NULL,
	[Bio] nvarchar(max) NULL,
	FOREIGN KEY (UserId) REFERENCES tblUser (Id)
)
