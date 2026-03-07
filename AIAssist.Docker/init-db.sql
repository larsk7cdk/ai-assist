-- Create AIAssist database if they don't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AIAssist-db')
BEGIN
    CREATE DATABASE AIAssist-db;
    PRINT 'Database AIAssist-db created successfully';
END
ELSE
BEGIN
    PRINT 'Database AIAssist-db already exists';
END
GO
