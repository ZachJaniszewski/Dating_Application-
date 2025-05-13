CREATE TABLE [dbo].[tblPersonProfiles]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[UserId] INT NOT NULL,
	[FirstName] NVARCHAR(255) NOT NULL,
	[LastName] NVARCHAR(255) NOT NULL,
	[ProfilePicture] NVARCHAR(MAX),
	[Email] NVARCHAR(255) NOT NULL,
	[Bio] NVARCHAR(MAX) NOT NULL,
    [Age] INT NOT NULL,
	[Gender] NVARCHAR(255) NOT NULL, 
    [Birthday] DATETIME NOT NULL,
    [HomeLatitude] FLOAT NULL,
    [HomeLongitude] FLOAT NULL,
    [HomeLocationName] NVARCHAR(255) NULL,
	[JobTitle] NVARCHAR(255) NULL
)
