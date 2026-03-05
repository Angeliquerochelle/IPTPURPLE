CREATE PROCEDURE UpdateAttendance
    @Id INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Course NVARCHAR(50)
AS
BEGIN
    UPDATE Attendance
    SET FirstName = @FirstName,
        LastName = @LastName,
        Course = @Course
    WHERE Id = @Id
END