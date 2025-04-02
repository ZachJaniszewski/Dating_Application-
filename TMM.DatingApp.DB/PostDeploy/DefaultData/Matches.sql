BEGIN
	INSERT INTO tblMatches (Id, PersonId1, PersonId2, LocationId, IsActive) VALUES
	(1, 4, 2, 1, 1),  -- Steven and Mikayla meet at Location 1
	(2, 3, 4, 2, 1),  -- Zach and Dusko meet at Location 2
	(3, 5, 2, 3, 0),  -- Michael and Steven met at Location 3 (inactive)
	(4, 4, 5, 4, 1),  -- Mikayla and Michael meet at Location 4
	(5, 6, 1, 5, 1),  -- Mikayla and Michael meet at Location 4
	(6, 6, 3, 5, 1);  -- Dusko and Zach meet at Location 5
END