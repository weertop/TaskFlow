-- ============================================================================
-- 001_create_database.sql
-- Crear la base de datos si no existe.
-- Ejecutar como administrador del servidor SQL Server.
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'TaskFlowDb')
BEGIN
    CREATE DATABASE [TaskFlowDb]
    COLLATE Latin1_General_CI_AS;
    
    PRINT 'Base de datos TaskFlowDb creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos TaskFlowDb ya existe.';
END
GO

USE [TaskFlowDb];
GO
