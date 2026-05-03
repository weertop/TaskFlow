using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaskItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedToId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskItems_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskItems_Users_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_OwnerId",
                table: "Projects",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_AssignedToId",
                table: "TaskItems",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_ProjectId_Status",
                table: "TaskItems",
                columns: new[] { "ProjectId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            // Seed data via SQL
            SeedUserData(migrationBuilder);
            SeedProjectData(migrationBuilder);
            SeedTaskData(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TaskItems");
            migrationBuilder.DropTable(name: "Projects");
            migrationBuilder.DropTable(name: "Users");
        }

        private static void SeedUserData(MigrationBuilder migrationBuilder)
        {
            // Hash BCrypt de "Test123!" (workFactor=12)
            var pwdHash = "$2a$12$LJ3m4ys3rxYsJlnk6OQxNe5mFHI5LqMEgYhK2H3bKfE8x1nOs7V0G";
            var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            // DESICION: Usar IDs fijos conocidos. En seed data es aceptable para
            // tener datos predecibles. En produccion los IDs se generan via Guid.NewGuid().
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Username", "Email", "PasswordHash", "Role", "CreatedAt", "IsActive" },
                values: new object[,]
                {
                    { Guid.Parse("a1b2c3d4-0001-4000-8000-000000000001"), "admin", "admin@taskflow.com", pwdHash, "Admin", now, true },
                    { Guid.Parse("a1b2c3d4-0002-4000-8000-000000000002"), "maria.garcia", "maria.garcia@taskflow.com", pwdHash, "Manager", now, true },
                    { Guid.Parse("a1b2c3d4-0003-4000-8000-000000000003"), "carlos.lopez", "carlos.lopez@taskflow.com", pwdHash, "Manager", now, true },
                    { Guid.Parse("a1b2c3d4-0004-4000-8000-000000000004"), "ana.martinez", "ana.martinez@taskflow.com", pwdHash, "Developer", now, true },
                    { Guid.Parse("a1b2c3d4-0005-4000-8000-000000000005"), "javier.rodriguez", "javier.rodriguez@taskflow.com", pwdHash, "Developer", now, true },
                    { Guid.Parse("a1b2c3d4-0006-4000-8000-000000000006"), "lucia.fernandez", "lucia.fernandez@taskflow.com", pwdHash, "Developer", now, true }
                });
        }

        private static void SeedProjectData(MigrationBuilder migrationBuilder)
        {
            var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var manager1 = Guid.Parse("a1b2c3d4-0002-4000-8000-000000000002");
            var manager2 = Guid.Parse("a1b2c3d4-0003-4000-8000-000000000003");

            // DESICION: Alternar managers como owners para tener distribucion realista.
            // Los proyectos se reparten 50/50 entre los dos managers del seed.
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Name", "Description", "OwnerId", "CreatedAt", "IsActive" },
                values: new object[,]
                {
                    { Guid.Parse("b2c3d4e5-0001-4000-8000-000000000001"), "Plataforma E-Commerce", "Tienda online con carrito, pagos y gestion de inventario", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0002-4000-8000-000000000002"), "App Movil Delivery", "Aplicacion movil para pedidos a domicilio con tracking en tiempo real", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0003-4000-8000-000000000003"), "Sistema de Facturacion", "Sistema interno de facturacion electronica con integracion SAT", manager2, now, true },
                    { Guid.Parse("b2c3d4e5-0004-4000-8000-000000000004"), "Portal de RRHH", "Portal de autoservicio para empleados: vacaciones, nominas, evaluaciones", manager2, now, true },
                    { Guid.Parse("b2c3d4e5-0005-4000-8000-000000000005"), "Dashboard Analytics", "Panel de metricas y KPIs para direccion general con graficos interactivos", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0006-4000-8000-000000000006"), "API de Integracion", "API gateway para conectar sistemas legacy con la nueva plataforma cloud", manager2, now, true },
                    { Guid.Parse("b2c3d4e5-0007-4000-8000-000000000007"), "App Bancaria Web", "Rediseno completo de la banca en linea con nuevo UI/UX", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0008-4000-8000-000000000008"), "Sistema de Inventario", "Control de inventario con codigos QR y alertas automaticas de stock bajo", manager2, now, true },
                    { Guid.Parse("b2c3d4e5-0009-4000-8000-000000000009"), "Plataforma de Cursos", "LMS para formacion interna con videos, quizzes y certificados", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0010-4000-8000-000000000010"), "Red Social Corporativa", "Red social interna tipo Yammer para comunicacion entre departamentos", manager2, now, true },
                    { Guid.Parse("b2c3d4e5-0011-4000-8000-000000000011"), "Sistema de Tickets", "Helpdesk interno para soporte TI con SLA y escalacion automatica", manager1, now, true },
                    { Guid.Parse("b2c3d4e5-0012-4000-8000-000000000012"), "Monitor de Servidores", "Dashboard de monitoreo de infraestructura con alertas en tiempo real", manager2, now, true }
                });
        }

        private static void SeedTaskData(MigrationBuilder migrationBuilder)
        {
            var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var pastDate = DateTime.UtcNow.AddDays(-3).ToString("yyyy-MM-dd HH:mm:ss");
            var futureDate7 = DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd HH:mm:ss");
            var futureDate14 = DateTime.UtcNow.AddDays(14).ToString("yyyy-MM-dd HH:mm:ss");

            var p1 = Guid.Parse("b2c3d4e5-0001-4000-8000-000000000001");
            var p2 = Guid.Parse("b2c3d4e5-0002-4000-8000-000000000002");
            var p3 = Guid.Parse("b2c3d4e5-0003-4000-8000-000000000003");
            var p6 = Guid.Parse("b2c3d4e5-0006-4000-8000-000000000006");

            var dev1 = Guid.Parse("a1b2c3d4-0004-4000-8000-000000000004");
            var dev2 = Guid.Parse("a1b2c3d4-0005-4000-8000-000000000005");
            var dev3 = Guid.Parse("a1b2c3d4-0006-4000-8000-000000000006");

            migrationBuilder.InsertData(
                table: "TaskItems",
                columns: new[] { "Id", "Title", "Description", "ProjectId", "AssignedToId", "Priority", "Status", "DueDate", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { Guid.Parse("c3d4e5f6-0001-4000-8000-000000000001"), "Disenar landing page", "Crear mockups en Figma para la pagina principal", p1, dev1, "High", "Done", pastDate, now, now },
                    { Guid.Parse("c3d4e5f6-0002-4000-8000-000000000002"), "Implementar carrito de compras", "Desarrollar logica de carrito con session storage", p1, dev2, "Critical", "InProgress", futureDate7, now, now },
                    { Guid.Parse("c3d4e5f6-0003-4000-8000-000000000003"), "Integrar pasarela de pago", "Conectar Stripe para pagos con tarjeta", p1, dev3, "Critical", "Review", futureDate14, now, now },
                    { Guid.Parse("c3d4e5f6-0004-4000-8000-000000000004"), "Crear catalogo de productos", "CRUD de productos con categorias e imagenes", p1, dev2, "High", "Todo", futureDate7, now, null },
                    { Guid.Parse("c3d4e5f6-0005-4000-8000-000000000005"), "Sistema de resenas", "Permitir calificar productos comprados", p1, dev1, "Medium", "Todo", futureDate14, now, null },
                    { Guid.Parse("c3d4e5f6-0006-4000-8000-000000000006"), "Disenar UI movil", "Prototipo en Figma con Material Design 3", p2, dev1, "High", "Done", pastDate, now, now },
                    { Guid.Parse("c3d4e5f6-0007-4000-8000-000000000007"), "Implementar geolocalizacion", "Tracking GPS del repartidor con Mapbox", p2, dev2, "Critical", "Done", pastDate, now, now },
                    { Guid.Parse("c3d4e5f6-0008-4000-8000-000000000008"), "Notificaciones push", "Integrar Firebase Cloud Messaging", p2, dev3, "High", "InProgress", futureDate7, now, now },
                    { Guid.Parse("c3d4e5f6-0009-4000-8000-000000000009"), "Generar CFDI 4.0", "Implementar facturas electronicas SAT", p3, dev1, "Critical", "InProgress", futureDate14, now, now },
                    { Guid.Parse("c3d4e5f6-0010-4000-8000-000000000010"), "Catalogo de productos SAT", "Catalogo con claves fiscales", p3, dev2, "High", "Todo", futureDate7, now, null },
                    { Guid.Parse("c3d4e5f6-0011-4000-8000-000000000011"), "Contratos OpenAPI 3.0", "Especificacion de todos los endpoints", p6, dev1, "High", "Done", pastDate, now, now },
                    { Guid.Parse("c3d4e5f6-0012-4000-8000-000000000012"), "Autenticacion OAuth2", "Flujo client_credentials y authorization_code", p6, dev2, "Critical", "Review", futureDate7, now, now },
                });
        }
    }
}
