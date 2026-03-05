CREATE PROCEDURE [dbo].[SearchAttendance]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Attendance
    WHERE FirstName LIKE '%' + @Keyword + '%'
       OR LastName LIKE '%' + @Keyword + '%'
       OR Course LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC;
END
