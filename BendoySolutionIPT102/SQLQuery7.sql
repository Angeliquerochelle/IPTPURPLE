CREATE PROCEDURE DeleteAttendance
    @Id INT
AS
BEGIN
    DELETE FROM Attendance
    WHERE Id = @Id
END