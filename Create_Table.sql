-- Create Database 
CREATE DATABASE FirstWebApiN
-- Create Database


-- Create Employee Table
CREATE TABLE Employees
(
	EmployeeId INT PRIMARY KEY IDENTITY(1,1),
	FullName NVARCHAR(200) NOT NULL, 
	UserName NVARCHAR(200) NOT NULL,
	Email NVARCHAR(200) NOT NULL,
	ImagePath NVARCHAR(500) NOT NULL,
	MobileNumber NVARCHAR(20) NOT NULL,
	JoiningDate DATETIME NOT NULL,
	Position NVARCHAR(200) NOT NULL,
	CityId Int NOT NULL
)
-- Create Employee Table


-- Create Country Table
CREATE TABLE Countries
(
	CountryId INT IDENTITY PRIMARY KEY,
	CountryName NVARCHAR(100) NOT NULL
)
-- Create Country Table


-- Create State Table
CREATE TABLE States
(
	StateId INT IDENTITY PRIMARY KEY,
	StateName NVARCHAR(100) NOT NULL,
	CountryId INT FOREIGN KEY REFERENCES Countries(CountryId)
)
-- Create State Table


-- Create City Table
CREATE TABLE Cities
(
	CityId INT IDENTITY PRIMARY KEY,
	CityName NVARCHAR(100) NOT NULL,
	StateId INT FOREIGN KEY REFERENCES States(StateId)
)
-- Create City Table


-- Create User Table
CREATE TABLE Users
(
	UserId INT PRIMARY KEY IDENTITY(1,1),
	UserName NVARCHAR(100) NOT NULL,
	Email NVARCHAR(100) NOT NULL,
	PasswordHash NVARCHAR(64) NOT NULL,
	MobileNumber NVARCHAR(20) NOT NULL,
	IsActive BIT DEFAULT 1
)
-- Create User Table


-- Create Password Reset Token Table
CREATE TABLE PasswordReset
(
	Email NVARCHAR(100) NOT NULL,
	Token NVARCHAR(100) NOT NULL,
	ExpirationTime DATETIME NOT NULL
)
-- Create Password Reset Token Table


DBCC CHECKIDENT ('Employees', RESEED, 0);

INSERT INTO Employees(FullName , UserName , Email , ImagePath, MobileNumber , JoiningDate , Position , CityId )
VALUES ('Diya Patel' , 'Diya' , 'diya@gmail.com ','Images/20615eb5-d5f1-4ec2-a375-f3610ef38155.jfif' , '7693256984' , '2025-11-27 12:30:00' , 'App Developer' , 40 )