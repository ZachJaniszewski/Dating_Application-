/*
 Pre-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be executed before the build script.	
 Use SQLCMD syntax to include a file in the pre-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the pre-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
DROP TABLE IF EXISTS tblMessages;
DROP TABLE IF EXISTS tblPersonInterests;
DROP TABLE IF EXISTS tblPersonHobbies;
DROP TABLE IF EXISTS tblPersonFoods;
DROP TABLE IF EXISTS tblMatches;
DROP TABLE IF EXISTS tblNotifications;
DROP TABLE IF EXISTS tblRejections;
DROP TABLE IF EXISTS tblPersonProfiles;
DROP TABLE IF EXISTS tblLocations;
DROP TABLE IF EXISTS tblInterests;
DROP TABLE IF EXISTS tblHobbies;
DROP TABLE IF EXISTS tblFoods;
DROP TABLE IF EXISTS tblUsers;
