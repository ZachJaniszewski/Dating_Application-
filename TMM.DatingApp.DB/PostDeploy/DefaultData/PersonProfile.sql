BEGIN
	INSERT INTO tblPersonProfiles (Id, UserId, FirstName, LastName, ProfilePicture, Email, Bio, Gender)
	VALUES 
	(1, 1, 'Test First Name', 'Test Last Name', 'picture.png', 'test@fvtc.edu', 'Bio', 'Male'),
	(2, 2, 'Steven', 'Jirschele', 'picture.png', '300076578@fvtc.edu', 'Bio', 'Male'),
	(3, 3, 'Mikayla', 'Peach', 'picture.png', 'mikayla.peach4538@fvtc.edu', 'Bio', 'Female'),
	(4, 4, 'Zach', 'Janiszewski', 'picture.png', 'zachary.janiszewski8297@fvtc.edu', 'Bio', 'Male'),
	(5, 5, 'Dusko', 'Milanovik', 'picture.png', 'dusko.milanovic6134@fvtc.edu', 'Bio', 'Male'),
	(6, 6, 'Michael', 'Dessables', 'picture.png', 'michael.dessables9883@fvtc.edu', 'Bio', 'Male')
END