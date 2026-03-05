CREATE PROCEDURE [dbo].[UpdateAttendance]
	@Id INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Course NVARCHAR(100)
AS
BEGIN
    UPDATE Attendance
    SET FirstName = @FirstName,
        LastName = @LastName,
        Course = @Course
    WHERE Id = @Id;
END
