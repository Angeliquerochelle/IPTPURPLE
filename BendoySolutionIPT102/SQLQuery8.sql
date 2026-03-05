CREATE PROCEDURE SearchAttendance
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Attendance
    WHERE FirstName LIKE '%' + @Keyword + '%'
       OR LastName LIKE '%' + @Keyword + '%'
       OR Course LIKE '%' + @Keyword + '%'
END