-- ============================================================================
-- 003_seed_data.sql
-- Datos semilla (placeholder) para desarrollo.
-- 
-- CREDENCIALES DE PRUEBA:
--   Email: admin@taskflow.com   Password: Test123!
--   Email: maria.garcia@taskflow.com  Password: Test123!
--   Email: ana.martinez@taskflow.com  Password: Test123!
--
-- NOTA: Las contrasenas estan hasheadas con BCrypt (workFactor=12).
-- Si necesitas regenerarlas, usa el endpoint /api/auth/register.
-- ============================================================================

USE [TaskFlowDb];
GO

-- ==============================
-- USUARIOS
-- ==============================
-- Hash BCrypt de "Test123!" (workFactor=12)
DECLARE @DefaultPwd NVARCHAR(MAX) = '$2a$12$LJ3m4ys3rxYsJlnk6OQxNe5mFHI5LqMEgYhK2H3bKfE8x1nOs7V0G';

-- Nota: Para generar hashes reales, ejecutar en el backend:
-- BCrypt.Net.BCrypt.HashPassword("Test123!", workFactor: 12);

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = 'admin@taskflow.com')
BEGIN
    INSERT INTO [Users] ([Id], [Username], [Email], [PasswordHash], [Role], [CreatedAt], [IsActive])
    VALUES
    ('A1B2C3D4-0001-4000-8000-000000000001', 'admin',          'admin@taskflow.com',            @DefaultPwd, 'Admin',     SYSUTCDATETIME(), 1),
    ('A1B2C3D4-0002-4000-8000-000000000002', 'maria.garcia',   'maria.garcia@taskflow.com',     @DefaultPwd, 'Manager',   SYSUTCDATETIME(), 1),
    ('A1B2C3D4-0003-4000-8000-000000000003', 'carlos.lopez',   'carlos.lopez@taskflow.com',     @DefaultPwd, 'Manager',   SYSUTCDATETIME(), 1),
    ('A1B2C3D4-0004-4000-8000-000000000004', 'ana.martinez',   'ana.martinez@taskflow.com',     @DefaultPwd, 'Developer', SYSUTCDATETIME(), 1),
    ('A1B2C3D4-0005-4000-8000-000000000005', 'javier.rodriguez','javier.rodriguez@taskflow.com',  @DefaultPwd, 'Developer', SYSUTCDATETIME(), 1),
    ('A1B2C3D4-0006-4000-8000-000000000006', 'lucia.fernandez','lucia.fernandez@taskflow.com',    @DefaultPwd, 'Developer', SYSUTCDATETIME(), 1);
    
    PRINT 'Usuarios insertados.';
END
GO

-- ==============================
-- PROYECTOS
-- ==============================
IF NOT EXISTS (SELECT 1 FROM [Projects])
BEGIN
    INSERT INTO [Projects] ([Id], [Name], [Description], [OwnerId], [CreatedAt], [IsActive])
    VALUES
    ('B2C3D4E5-0001-4000-8000-000000000001', N'Plataforma E-Commerce',       N'Tienda online con carrito, pagos y gestion de inventario',                         'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0002-4000-8000-000000000002', N'App Movil Delivery',           N'Aplicacion movil para pedidos a domicilio con tracking en tiempo real',            'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0003-4000-8000-000000000003', N'Sistema de Facturacion',       N'Sistema interno de facturacion electronica con integracion SAT',                  'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0004-4000-8000-000000000004', N'Portal de RRHH',               N'Portal de autoservicio para empleados: vacaciones, nominas, evaluaciones',         'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0005-4000-8000-000000000005', N'Dashboard Analytics',          N'Panel de metricas y KPIs con graficos interactivos',                               'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0006-4000-8000-000000000006', N'API de Integracion',           N'API gateway para conectar sistemas legacy con la nueva plataforma cloud',          'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0007-4000-8000-000000000007', N'App Bancaria Web',             N'Rediseno completo de la banca en linea con nuevo UI/UX',                           'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0008-4000-8000-000000000008', N'Sistema de Inventario',        N'Control de inventario con codigos QR y alertas de stock bajo',                    'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0009-4000-8000-000000000009', N'Plataforma de Cursos',         N'LMS para formacion interna con videos, quizzes y certificados',                    'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0010-4000-8000-000000000010', N'Red Social Corporativa',       N'Red social interna para comunicacion entre departamentos',                         'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0011-4000-8000-000000000011', N'Sistema de Tickets',           N'Helpdesk interno para soporte TI con SLA y escalacion automatica',                 'A1B2C3D4-0002-4000-8000-000000000002', SYSUTCDATETIME(), 1),
    ('B2C3D4E5-0012-4000-8000-000000000012', N'Monitor de Servidores',        N'Dashboard de monitoreo de infraestructura con alertas en tiempo real',             'A1B2C3D4-0003-4000-8000-000000000003', SYSUTCDATETIME(), 1);
    
    PRINT 'Proyectos insertados.';
END
GO

-- ==============================
-- TAREAS
-- ==============================
IF NOT EXISTS (SELECT 1 FROM [TaskItems])
BEGIN
    INSERT INTO [TaskItems] ([Id], [Title], [Description], [ProjectId], [AssignedToId], [Priority], [Status], [DueDate], [CreatedAt], [UpdatedAt])
    VALUES
    -- Proyecto 1: Plataforma E-Commerce
    ('C3D4E5F6-0001-4000-8000-000000000001', N'Disenar landing page',          N'Crear mockups en Figma',                              'B2C3D4E5-0001-4000-8000-000000000001', 'A1B2C3D4-0004-4000-8000-000000000004', 'High',     'Done',       DATEADD(DAY, -3, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0002-4000-8000-000000000002', N'Implementar carrito de compras', N'Carrito con session storage',                        'B2C3D4E5-0001-4000-8000-000000000001', 'A1B2C3D4-0005-4000-8000-000000000005', 'Critical', 'InProgress', DATEADD(DAY, 7, SYSUTCDATETIME()),  SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0003-4000-8000-000000000003', N'Integrar pasarela de pago',      N'Conectar Stripe y PayPal',                           'B2C3D4E5-0001-4000-8000-000000000001', 'A1B2C3D4-0006-4000-8000-000000000006', 'Critical', 'Review',     DATEADD(DAY, 14, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0004-4000-8000-000000000004', N'Crear catalogo de productos',    N'CRUD con categorias e imagenes',                     'B2C3D4E5-0001-4000-8000-000000000001', 'A1B2C3D4-0004-4000-8000-000000000004', 'High',     'Cancelled',  DATEADD(DAY, 10, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0005-4000-8000-000000000005', N'Sistema de resenas',             N'Calificar y comentar productos',                     'B2C3D4E5-0001-4000-8000-000000000001', 'A1B2C3D4-0005-4000-8000-000000000005', 'Medium',   'Todo',       DATEADD(DAY, 20, SYSUTCDATETIME()), SYSUTCDATETIME(), NULL),
    
    -- Proyecto 2: App Movil Delivery
    ('C3D4E5F6-0006-4000-8000-000000000006', N'Disenar UI movil',              N'Prototipo en Figma con Material Design 3',           'B2C3D4E5-0002-4000-8000-000000000002', 'A1B2C3D4-0004-4000-8000-000000000004', 'High',     'Done',       DATEADD(DAY, -5, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0007-4000-8000-000000000007', N'Implementar geolocalizacion',    N'Tracking GPS con Mapbox',                            'B2C3D4E5-0002-4000-8000-000000000002', 'A1B2C3D4-0005-4000-8000-000000000005', 'Critical', 'Done',       DATEADD(DAY, -1, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0008-4000-8000-000000000008', N'Notificaciones push',            N'Firebase Cloud Messaging',                           'B2C3D4E5-0002-4000-8000-000000000002', 'A1B2C3D4-0006-4000-8000-000000000006', 'High',     'InProgress', DATEADD(DAY, 5, SYSUTCDATETIME()),  SYSUTCDATETIME(), SYSUTCDATETIME()),
    
    -- Proyecto 3: Sistema de Facturacion
    ('C3D4E5F6-0009-4000-8000-000000000009', N'Generar CFDI 4.0',               N'Facturas electronicas SAT',                          'B2C3D4E5-0003-4000-8000-000000000003', 'A1B2C3D4-0004-4000-8000-000000000004', 'Critical', 'InProgress', DATEADD(DAY, 15, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0010-4000-8000-000000000010', N'Catalogo de productos SAT',      N'Claves fiscales',                                    'B2C3D4E5-0003-4000-8000-000000000003', 'A1B2C3D4-0005-4000-8000-000000000005', 'High',     'Todo',       DATEADD(DAY, 10, SYSUTCDATETIME()), SYSUTCDATETIME(), NULL),
    
    -- Proyecto 4: Portal de RRHH
    ('C3D4E5F6-0011-4000-8000-000000000011', N'Solicitud de vacaciones',        N'Flujo de aprobacion con notificaciones',             'B2C3D4E5-0004-4000-8000-000000000004', 'A1B2C3D4-0004-4000-8000-000000000004', 'High',     'Review',     DATEADD(DAY, 3, SYSUTCDATETIME()),  SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0012-4000-8000-000000000012', N'Consulta de nomina',             N'Recibos PDF historicos',                             'B2C3D4E5-0004-4000-8000-000000000004', 'A1B2C3D4-0006-4000-8000-000000000006', 'Medium',   'Cancelled',  DATEADD(DAY, 15, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    
    -- Proyecto 5: Dashboard Analytics
    ('C3D4E5F6-0013-4000-8000-000000000013', N'Conexion a data warehouse',      N'Snowflake y vistas materializadas',                   'B2C3D4E5-0005-4000-8000-000000000005', 'A1B2C3D4-0005-4000-8000-000000000005', 'Critical', 'Todo',       DATEADD(DAY, 5, SYSUTCDATETIME()),  SYSUTCDATETIME(), NULL),
    ('C3D4E5F6-0014-4000-8000-000000000014', N'Graficos D3.js',                 N'Lineas, barras, scatter, heatmap',                   'B2C3D4E5-0005-4000-8000-000000000005', 'A1B2C3D4-0006-4000-8000-000000000006', 'High',     'InProgress', DATEADD(DAY, 10, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    
    -- Proyecto 6: API de Integracion
    ('C3D4E5F6-0015-4000-8000-000000000015', N'Contratos OpenAPI 3.0',          N'Especificacion de endpoints',                        'B2C3D4E5-0006-4000-8000-000000000006', 'A1B2C3D4-0004-4000-8000-000000000004', 'High',     'Done',       DATEADD(DAY, -10, SYSUTCDATETIME()), SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('C3D4E5F6-0016-4000-8000-000000000016', N'Autenticacion OAuth2',           N'Flujo client_credentials',                            'B2C3D4E5-0006-4000-8000-000000000006', 'A1B2C3D4-0005-4000-8000-000000000005', 'Critical', 'Review',     DATEADD(DAY, 8, SYSUTCDATETIME()),  SYSUTCDATETIME(), SYSUTCDATETIME());
    
    PRINT 'Tareas insertadas.';
END
GO

PRINT 'Seed data completado.';
GO
