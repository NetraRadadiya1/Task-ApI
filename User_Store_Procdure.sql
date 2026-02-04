-- Create User Registration SP and Duplicate data
GO
CREATE PROCEDURE UserRegister
(
	@UserName NVARCHAR(100),
	@Email NVARCHAR(100),
	@Password NVARCHAR(MAX),
	@MobileNumber NVARCHAR(20)
)
AS
BEGIN
	SET NOCOUNT ON;

	-- Check Duplicate Users fields
		IF EXISTS (SELECT 1 FROM Users WHERE UserName = @UserName)
		BEGIN
			SELECT 'UserName' AS Duplicate
			RETURN;
		END

		IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
		BEGIN
			SELECT 'Email' AS Duplicate
			RETURN;
		END

		IF EXISTS (SELECT 1 FROM Users WHERE MobileNumber = @MobileNumber)
		BEGIN
			SELECT 'MobileNumber' AS Duplicate
			RETURN;
		END
	-- Check Duplicate Uses fields


	-- Password convert into hash
		DECLARE @PasswordHash VARBINARY(64);
		SET  @PasswordHash  = HASHBYTES('SHA2_512' , @Password)
	-- Password convert into hash


	-- User Data Insert
		INSERT INTO Users(UserName , Email , PasswordHash , MobileNumber ,IsActive)
		VALUES(@UserName , @Email , @PasswordHash , @MobileNumber , 1)
	-- User Data Insert

	SELECT 'Success' AS Duplicate
END
-- Create User Registration SP and Duplicate data


-- Create User Login SP
GO
CREATE PROCEDURE UserLogin
(
	@UserNameOrEmail NVARCHAR(100),
	@Password NVARCHAR(100)
)
AS
BEGIN
	SET NOCOUNT ON;

	-- Password Hash
		DECLARE @PaawordHash VARBINARY(64);
		SET @PaawordHash = HASHBYTES('SHA2_512' , @Password)
	-- Password Hash

	IF EXISTS (SELECT 1 FROM Users WHERE(Email = @UserNameOrEmail OR UserName = @UserNameOrEmail) AND PasswordHash = @PaawordHash AND IsActive = 1)

	BEGIN
		SELECT
			'Success' AS Status ,
			'Login Successful' AS Message;
		RETURN;
	END
	ELSE
	BEGIN
		SELECT
			'Error' AS Status,
			'Invalid UserName/Email AS Password' AS Message;
		RETURN;
	END
END
-- Create User Login SP


-- Register User
	EXEC UserRegister
		@UserName = 'Netra',
	  @Email = 'netra@gmail.com',
		@MobileNumber = '9876543210',
	   @Password = 'Netra1234';

-- Login User
	EXEC UserLogin
		@UserNameOrEmail = 'netra@gmail.com',
		@Password = 'Netra1234';




		/*
		Ansh - Ansh1234
		*/