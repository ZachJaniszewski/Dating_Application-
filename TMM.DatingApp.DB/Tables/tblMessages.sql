CREATE TABLE [dbo].[tblMessages]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[MatchId] int not null,
	[SenderId] int not null,
	[Message] nvarchar(255) not null,
	[IsRead] bit not null,
	[DateSent] DateTime not null
)
