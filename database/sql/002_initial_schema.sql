-- ============================================================================
-- 002_initial_schema.sql
-- Esquema inicial con tablas, indices, claves foraneas y restricciones.
-- 
-- DISENO:
-- - GUIDs como PK (seguridad, no enumerable)
-- - Soft delete en Users y Projects (IsActive)
-- - Enums como string (legibilidad en desarrollo)
-- - Indices compuestos para queries frecuentes
-- - Cascade delete de proyectos -> tareas
-- ============================================================================

USE [TaskFlowDb];
GO

-- ==============================
-- Tabla: Users
-- ==============================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]           UNIQUEIDENTIFIER    NOT NULL,
        [Username]     NVARCHAR(50)        NOT NULL,
        [Email]        NVARCHAR(100)       NOT NULL,
        [PasswordHash] NVARCHAR(MAX)       NOT NULL,
        [Role]         NVARCHAR(20)        NOT NULL,
        [CreatedAt]    DATETIME2(7)        NOT NULL DEFAULT SYSUTCDATETIME(),
        [IsActive]     BIT                 NOT NULL DEFAULT 1,
        
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [UQ_Users_Email] UNIQUE ([Email]),
        CONSTRAINT [UQ_Users_Username] UNIQUE ([Username])
    );
    
    PRINT 'Tabla Users creada.';
END
GO

-- ==============================
-- Tabla: Projects
-- ==============================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
BEGIN
    CREATE TABLE [dbo].[Projects] (
        [Id]          UNIQUEIDENTIFIER    NOT NULL,
        [Name]        NVARCHAR(100)       NOT NULL,
        [Description] NVARCHAR(500)       NULL,
        [OwnerId]     UNIQUEIDENTIFIER    NOT NULL,
        [CreatedAt]   DATETIME2(7)        NOT NULL DEFAULT SYSUTCDATETIME(),
        [IsActive]    BIT                 NOT NULL DEFAULT 1,
        
        CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_Projects_Users_OwnerId] 
            FOREIGN KEY ([OwnerId]) REFERENCES [dbo].[Users]([Id])
            ON DELETE NO ACTION  -- RESTRICT: no borrar usuario si tiene proyectos
    );
    
    PRINT 'Tabla Projects creada.';
END
GO

-- ==============================
-- Tabla: TaskItems
-- ==============================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TaskItems')
BEGIN
    CREATE TABLE [dbo].[TaskItems] (
        [Id]           UNIQUEIDENTIFIER    NOT NULL,
        [Title]        NVARCHAR(200)       NOT NULL,
        [Description]  NVARCHAR(2000)      NULL,
        [ProjectId]    UNIQUEIDENTIFIER    NOT NULL,
        [AssignedToId] UNIQUEIDENTIFIER    NULL,
        [Priority]     NVARCHAR(20)        NOT NULL,
        [Status]       NVARCHAR(20)        NOT NULL,
        [DueDate]      DATETIME2(7)        NULL,
        [CreatedAt]    DATETIME2(7)        NOT NULL DEFAULT SYSUTCDATETIME(),
        [UpdatedAt]    DATETIME2(7)        NULL,
        
        CONSTRAINT [PK_TaskItems] PRIMARY KEY CLUSTERED ([Id]),
        
        CONSTRAINT [FK_TaskItems_Projects_ProjectId]
            FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Projects]([Id])
            ON DELETE CASCADE,  -- Borrar proyecto -> borrar sus tareas
            
        CONSTRAINT [FK_TaskItems_Users_AssignedToId]
            FOREIGN KEY ([AssignedToId]) REFERENCES [dbo].[Users]([Id])
            ON DELETE SET NULL   -- Borrar usuario -> desasignar tareas
    );
    
    -- Indice compuesto: queries frecuentes de tareas por proyecto + estado
    CREATE NONCLUSTERED INDEX [IX_TaskItems_ProjectId_Status]
        ON [dbo].[TaskItems]([ProjectId], [Status]);
    
    PRINT 'Tabla TaskItems creada.';
END
GO

PRINT 'Esquema inicial completado exitosamente.';
GO
