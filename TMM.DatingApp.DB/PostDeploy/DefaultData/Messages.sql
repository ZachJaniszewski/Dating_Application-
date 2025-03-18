BEGIN
	INSERT INTO tblMessages (Id, MatchId, SenderId, Message, IsRead, DateSent) VALUES
	(1, 1, 2, 'Hey Mikayla, how are you?', 0, '2025-02-01 10:00:00'),
	(6, 1, 2, 'Test other user', 0, '2025-02-01 11:00:00'),
	(2, 1, 1, 'I am good, Steven! How about you?', 0, '2025-02-01 10:05:00'),
	(3, 2, 3, 'Hey Dusko, excited to meet up!', 1, '2025-02-02 15:30:00'),
	(4, 3, 5, 'Hey Steven, had a great time!', 1, '2025-02-03 18:45:00'),
	(5, 4, 2, 'Michael, what time should we meet?', 0, '2025-02-04 20:15:00');
END