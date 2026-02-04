-- Get all Employee
GO
CREATE PROCEDURE GetAllEmployees
AS
BEGIN
	SELECT 
		e.EmployeeId,
		e.FullName,
		e.UserName,
		e.Email,
		e.ImagePath,
		e.MobileNumber,
		e.JoiningDate,
		e.Position,
		cty.CityName,
		st.StateName,
		co.CountryName

	FROM Employees e
	INNER JOIN Cities cty ON e.CityId = cty.CityId
	INNER JOIN States st ON cty.StateId = st.StateId
	INNER JOIN Countries co ON st.CountryId = co.CountryId

	ORDER BY EmployeeId
END
-- Get all Employee


-- Add Employee
Go
CREATE PROCEDURE AddNewEmployee
(
	@FullName NVARCHAR(200),
	@UserName NVARCHAR(200),
	@Email NVARCHAR(200),
	@ImagePath NVARCHAR(500),
	@MobileNumber NVARCHAR(20),
	@JoiningDate DATETIME,
	@Position NVARCHAR(200),
	@CityId INT
)
AS
BEGIN 
	INSERT INTO Employees(FullName , UserName , Email , ImagePath , MobileNumber , JoiningDate , CityId)
	VALUES(@FullName , @UserName , @Email , @ImagePath , @MobileNumber , @JoiningDate , @CityId)
END
-- Add Employee


-- Edit Employee 
GO
CREATE PROCEDURE EditEmployee
(
	@EmployeeId INT,
	@FullName NVARCHAR(200),
	@UserName NVARCHAR(200),
	@Email NVARCHAR(200),
	@ImagePath NVARCHAR(500),
	@MobileNumber NVARCHAR(20),
	@JoiningDate DATETIME,
	@Position NVARCHAR(200),
	@CityId INT
)
AS
BEGIN
	UPDATE Employees SET FullName = @FullName ,UserName = @UserName,
					Email = @Email , ImagePath = @ImagePath , MobileNumber = @MobileNumber,
					JoiningDate = @JoiningDate , Position = @Position , CityId = @CityId
				WHERE EmployeeId = @EmployeeId
END

GO
CREATE PROCEDURE EditEmployeeId
(
	@EmployeeId INT
)
AS
BEGIN
	SELECT 
		e.EmployeeId,
		e.FullName,
		e.UserName,
		e.Email,
		e.ImagePath,
		e.MobileNumber,
		e.JoiningDate,
		e.Position,
		co.CountryId,
		st.StateId,
		cyt.CityId
	FROM Employees e
	INNER JOIN Cities cyt ON e.CityId = cyt.CityId
	INNER JOIN States st ON cyt.StateId = st.StateId
	INNER JOIN Countries co ON st.CountryId = co.CountryId
	Where e.EmployeeId = @EmployeeId
END
-- Edit Employee


-- Delete Employee
GO
CREATE PROCEDURE DeleteEmployee
(
	@EmployeeId INT
)
AS
BEGIN
	DELETE FROM Employees
		   WHERE EmployeeId = @EmployeeId
END
-- Delete Employee


-- Details Employee
GO
CREATE PROCEDURE GetDetailEmployee
(
	@EmployeeId INT
)
AS
BEGIN
	SELECT
		e.EmployeeId,
		e.FullName,
		e.UserName,
		e.Email,
		e.ImagePath,
		e.MobileNumber,
		e.JoiningDate,
		e.Position,
		co.CountryName,
		st.StateName,
		cyt.CityName
	FROM Employees e
	INNER JOIN Cities cyt ON e.CityId = cyt.CityId
	INNER JOIN States st ON cyt.StateId = st.StateId
	INNER JOIN Countries co ON st.CountryId = co.CountryId
	WHERE e.EmployeeId =  @EmployeeId

END
-- Details Employee


-- Duplicate Data for Add Employee
GO
CREATE PROCEDURE DuplicateData
(
	@UserName NVARCHAR(200),
	@Email NVARCHAR(200),
	@MobileNumber NVARCHAR(20)
)
AS
BEGIN
	SELECT 
		CASE	
			WHEN EXISTS (SELECT 1 FROM Employees WHERE UserName = @UserName) THEN 'UserName'
			WHEN EXISTS (SELECT 1 FROM Employees WHERE Email = @Email) THEN 'Email'
			WHEN EXISTS (SELECT 1 FROM Employees WHERE MobileNumber = @MobileNumber) THEN 'MobileNumber'
			ELSE ''
		END AS Duplicate
END
-- Duplicate Data for Add Employee


-- Duplicate Data By Id for Edit Employee
GO
CREATE PROCEDURE DuplicateDataId
(
	@EmployeeId INT,
	@UserName NVARCHAR(200),
	@Email NVARCHAR(200),
	@MobileNumber NVARCHAR(20)
)
AS
BEGIN
	IF EXISTS (
		SELECT 1 FROM Employees
		WHERE UserName = @UserName AND EmployeeId = @EmployeeId
	)
	SELECT 'UserName'

	ELSE IF EXISTS(
		SELECT 1 FROM Employees
		WHERE Email = @Email AND EmployeeId = @EmployeeId
	)
	SELECT 'Email'

	ELSE IF EXISTS(
		SELECT 1 FROM Employees
		WHERE MobileNumber = @MobileNumber AND EmployeeId = @EmployeeId
	)
	SELECT 'MobileNumber'
	ELSE
		SELECT 'Data are not edit.'
END
-- Duplicate Data By Id for Edit Employee