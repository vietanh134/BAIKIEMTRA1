USE DPS_335;

INSERT INTO [335_Assignments] (MemberId, DeadlineId, Status, Comment, AssignedDate)
VALUES 
    (1, 1, 0, 'Chua bat dau', GETDATE()),
    (2, 1, 1, 'Dang xu ly', GETDATE()),
    (3, 2, 2, 'Da nop xong', GETDATE()),
    (1, 2, 3, 'Da bo cuoc', GETDATE()),
    (2, 3, 0, '', GETDATE()),
    (1, 3, 1, 'Gan xong', GETDATE());

SELECT 'Inserted 6 assignments successfully!';
SELECT * FROM [335_Assignments];
