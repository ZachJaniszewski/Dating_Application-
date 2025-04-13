CREATE TABLE [dbo].[tblNotifications]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[Type] NVARCHAR(50) NOT NULL,
	[SenderId] INT NOT NULL,
	[RecieverId] INT NOT NULL,
	[DateSent] DATETIME NOT NULL
)
