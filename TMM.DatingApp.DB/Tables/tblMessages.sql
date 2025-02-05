CREATE TABLE [dbo].[tblMessages]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[MatchId] int NULL,
	[SenderId] int NULL,
	[Message] nvarchar(255) NULL,
	[IsRead] bit NULL,
	[DateSent] DateTime NULL
)
