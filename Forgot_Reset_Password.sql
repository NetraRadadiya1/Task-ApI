-- Create Password Genrate Reset Token
GO
CREATE PROCEDURE ForgotPassword
(
	@Email NVARCHAR(100) 
)
AS
BEGIN
	IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)

	BEGIN
		DECLARE @token VARCHAR(100);
		SET @token = NEWID();

		DECLARE @expiretime DATETIME;
		SET @expiretime = DATEADD(HOUR , 2 , GETDATE());

		DELETE FROM PasswordReset WHERE Email = @Email;

		INSERT INTO PasswordReset(Email , Token , ExpirationTime)
		VALUES(@Email , @token , @expiretime);

		SELECT @token AS ResultToken;
	END

	ELSE
	BEGIN
		SELECT NULL AS ResultToken;
	END
END
-- Create password Genrate Reset Token


-- Password Validation
GO
CREATE PROCEDURE ValidateToken
(
	@token NVARCHAR(100)
)
AS
BEGIN
	SELECT
		Email
	FROM  PasswordReset
	WHERE Token = @token  AND ExpirationTime  > GETDATE();
END
-- Password validation


-- Create Reset Password with Token
GO		

CREATE PROCEDURE ResetToken
(
	@Token NVARCHAR(100),
	@NewPassword NVARCHAR(MAX)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Email NVARCHAR(100);
	DECLARE @PasswordHash VARBINARY(64);

	SELECT
		@Email = Email
	FROM PasswordReset
	WHERE Token = @Token
		AND ExpirationTime > GETDATE();

	IF @Email IS NULL
	BEGIN
		SELECT
			'InvalidOrExpireToken' AS Status;
		RETURN;
	END

	SET @PasswordHash = HASHBYTES('SHA2_512' , @NewPassword);

	UPDATE Users
	SET PasswordHash = @PasswordHash
	WHERE Email = @Email;

	DELETE FROM PasswordReset
	WHERE Email = @Email;

	SELECT 'Success' AS Status;
END
-- Create Reset Password with Token
