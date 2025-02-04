CREATE TABLE [dbo].[tblUser]
(
	[Id] uniqueidentifier NOT NULL PRIMARY KEY,
	[UserName] nvarchar(255) NULL,
	[Password] nvarchar(28) NULL
)
