CREATE TABLE [dbo].[tblMessages]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[MatchId] int NULL,
	[SenderId] uniqueidentifier NULL,
	[Message] nvarchar(255) NULL,
	[IsRead] bit NULL,
	[DateSent] DateTime NULL
)
