-- ============================================================================
-- 004_stored_procedures.sql
-- Stored Procedures de ejemplo para el dashboard.
-- 
-- PROPOSITO EDUCATIVO:
-- Los SPs centralizan logica de consulta en la BD.
-- EF Core puede llamarlos con FromSqlRaw() para queries complejas.
-- Ventajas: rendimiento (pre-compilados), seguridad (parametrizados),
-- y separacion de logica de datos compleja.
-- ============================================================================

USE [TaskFlowDb];
GO

-- ==============================
-- Dashboard: metricas de tareas
-- ==============================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetTaskMetrics]') AND type = 'P')
    DROP PROCEDURE [dbo].[sp_GetTaskMetrics];
GO

CREATE PROCEDURE [dbo].[sp_GetTaskMetrics]
    @UserId UNIQUEIDENTIFIER = NULL  -- Opcional: filtrar por usuario asignado
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        COUNT(DISTINCT p.Id)                              AS TotalProjects,
        COUNT(t.Id)                                       AS TotalTasks,
        COUNT(CASE WHEN t.Status = 'Done' THEN 1 END)     AS CompletedTasks,
        COUNT(CASE WHEN t.Status IN ('Todo', 'InProgress') THEN 1 END) AS PendingTasks,
        COUNT(CASE WHEN t.DueDate < SYSUTCDATETIME() 
                    AND t.Status NOT IN ('Done', 'Cancelled') THEN 1 END) AS OverdueTasks
    FROM [dbo].[Projects] p
    LEFT JOIN [dbo].[TaskItems] t ON t.ProjectId = p.Id
    WHERE p.IsActive = 1
      AND (@UserId IS NULL OR t.AssignedToId = @UserId);
END
GO

-- ==============================
-- Dashboard: tareas por estado
-- ==============================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetTasksByStatus]') AND type = 'P')
    DROP PROCEDURE [dbo].[sp_GetTasksByStatus];
GO

CREATE PROCEDURE [dbo].[sp_GetTasksByStatus]
    @UserId UNIQUEIDENTIFIER = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        t.Status,
        COUNT(1) AS Count
    FROM [dbo].[TaskItems] t
    INNER JOIN [dbo].[Projects] p ON p.Id = t.ProjectId
    WHERE p.IsActive = 1
      AND (@UserId IS NULL OR t.AssignedToId = @UserId)
    GROUP BY t.Status
    ORDER BY
        CASE t.Status
            WHEN 'Todo' THEN 1
            WHEN 'InProgress' THEN 2
            WHEN 'Review' THEN 3
            WHEN 'Done' THEN 4
            WHEN 'Cancelled' THEN 5
        END;
END
GO

-- ==============================
-- Dashboard: tareas por prioridad
-- ==============================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetTasksByPriority]') AND type = 'P')
    DROP PROCEDURE [dbo].[sp_GetTasksByPriority];
GO

CREATE PROCEDURE [dbo].[sp_GetTasksByPriority]
    @UserId UNIQUEIDENTIFIER = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        t.Priority,
        COUNT(1) AS Count
    FROM [dbo].[TaskItems] t
    INNER JOIN [dbo].[Projects] p ON p.Id = t.ProjectId
    WHERE p.IsActive = 1
      AND (@UserId IS NULL OR t.AssignedToId = @UserId)
    GROUP BY t.Priority
    ORDER BY
        CASE t.Priority
            WHEN 'Critical' THEN 1
            WHEN 'High' THEN 2
            WHEN 'Medium' THEN 3
            WHEN 'Low' THEN 4
        END;
END
GO

PRINT 'Stored procedures creados exitosamente.';
GO
