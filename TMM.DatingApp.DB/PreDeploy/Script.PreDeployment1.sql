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
DROP TABLE IF EXISTS tblPersonProfile;
DROP TABLE IF EXISTS tblLocation;
DROP TABLE IF EXISTS tblInterest;
DROP TABLE IF EXISTS tblHobby;
DROP TABLE IF EXISTS tblFood;
DROP TABLE IF EXISTS tblUser;
