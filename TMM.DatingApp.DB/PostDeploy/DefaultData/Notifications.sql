BEGIN
    INSERT INTO tblNotifications (Id, Type, SenderId, RecieverId, DateSent) VALUES
    -- New match notifications (not in tblMatches)
    (1, 'Match', 1, 3, '2025-05-01 08:00:00'),
    (2, 'Match', 2, 5, '2025-05-01 08:15:00'),
    (3, 'Match', 3, 6, '2025-05-01 08:30:00'),

    -- Message notifications (can be between any users)
    (4, 'Message', 4, 2, '2025-05-01 09:00:00'),
    (5, 'Message', 5, 4, '2025-05-01 09:05:00'),
    (6, 'Message', 6, 1, '2025-05-01 09:10:00');
END
