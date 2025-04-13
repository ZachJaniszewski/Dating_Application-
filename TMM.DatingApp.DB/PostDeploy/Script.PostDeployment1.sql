/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
:r .\DefaultData\Foods.sql
:r .\DefaultData\Hobbies.sql
:r .\DefaultData\Interests.sql
:r .\DefaultData\Locations.sql
:r .\DefaultData\Notifications.sql
:r .\DefaultData\Rejections.sql
:r .\DefaultData\PersonProfile.sql
:r .\DefaultData\PersonFoods.sql
:r .\DefaultData\PersonHobbies.sql
:r .\DefaultData\PersonInterests.sql
:r .\DefaultData\Matches.sql
:r .\DefaultData\Messages.sql