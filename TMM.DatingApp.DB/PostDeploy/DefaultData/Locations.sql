BEGIN
	INSERT INTO tblLocations (Id, Address, City, State, Zip, Phone, Rating) VALUES
	(1, '123 Tech St', 'Madison', 'WI', '53703', '6085551234', 4),
	(2, '456 Game Ave', 'Green Bay', 'WI', '54302', '9205555678', 5),
	(3, '789 Music Ln', 'Milwaukee', 'WI', '53202', '4145559012', 3),
	(4, '101 Travel Blvd', 'Appleton', 'WI', '54911', '9205553456', 4),
	(5, '202 Art Way', 'Oshkosh', 'WI', '54902', '9205556789', 5);
END