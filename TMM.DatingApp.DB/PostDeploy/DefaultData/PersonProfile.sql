BEGIN
	INSERT INTO tblPersonProfiles (Id, UserId, FirstName, LastName, ProfilePicture, Email, Bio, Gender, Birthday, Age, HomeLatitude, HomeLongitude, HomeLocationName)
	VALUES 
	(1, 1, 'Mary', 'Katherine', 'picture.png', 'test@fvtc.edu', 'Bio', 'Female', '1996-01-04 20:15:00', 28, 44.2619, -88.4154, 'Appleton, WI'),
	(2, 2, 'Steven', 'Jirschele', 'picture.png', '300076578@fvtc.edu', 'Bio', 'Male', '2003-09-04 20:15:00', 21, 44.2547, -88.4011, 'Fox Valley'),
	(3, 3, 'Mikayla', 'Peach', 'picture.png', 'mikayla.peach4538@fvtc.edu', 'Bio', 'Female', '2003-09-04 20:15:00', 21, 44.2500, -88.3900, 'Neenah, WI'),
	(4, 4, 'Zach', 'Janiszewski', 'picture.png', 'zachary.janiszewski8297@fvtc.edu', 'Bio', 'Male', '2003-09-04 20:15:00', 21, 44.2695, -88.4076, 'Oshkosh'),
	(5, 5, 'Dusko', 'Milanovik', 'picture.png', 'dusko.milanovic6134@fvtc.edu', 'Bio', 'Male', '2003-09-04 20:15:00', 21, 44.2431, -88.4251, 'Menasha, WI'),
	(6, 6, 'Michael', 'Dessables', 'picture.png', 'michael.dessables9883@fvtc.edu', 'Bio', 'Male', '2003-09-04 20:15:00', 21, 44.2841, -88.3909, 'Kaukauna, WI')
END