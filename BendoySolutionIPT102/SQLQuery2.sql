CREATE OR ALTER PROCEDURE dbo.AddAttendance
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Course NVARCHAR(100)
AS
BEGIN
    INSERT INTO dbo.Attendance (FirstName, LastName, Course)
    VALUES (@FirstName, @LastName, @Course);
END