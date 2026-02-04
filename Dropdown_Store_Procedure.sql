-- Create Country Store Procedure
GO
CREATE PROCEDURE CountryDropdown
AS
BEGIN
	SELECT
		CountryId , CountryName
	FROM Countries
END
-- Create Country Store Procedure

-- Create State Store Procedure
GO
CREATE PROCEDURE StateDropdown
	@CountryId INT
AS
BEGIN
	SELECT
		StateId, StateName
	FROM States
	WHERE CountryId = @CountryId
END
-- Create State Store Procedure

-- Create City Store Procedure
Go
CREATE PROCEDURE CityDropdown
	@StateId INT
AS
BEGIN
	SELECT
		CityId , CityName
	FROM Cities
	WHERE StateId = @StateId
END
-- Create City Store Procedure