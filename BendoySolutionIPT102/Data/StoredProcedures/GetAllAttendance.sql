CREATE PROCEDURE [dbo].[GetAllAttendance]
	AS
BEGIN
    SELECT * FROM Attendance
    ORDER BY Id DESC;
END