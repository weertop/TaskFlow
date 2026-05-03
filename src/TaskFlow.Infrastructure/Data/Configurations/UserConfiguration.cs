using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data.Configurations;

/// <summary>
/// Configuracion Fluent API para la entidad User.
/// 
/// Ventajas sobre DataAnnotations:
/// 1. Separacion de concerns: la entidad no sabe como se persiste
/// 2. Mas expresivo: relaciones complejas se definen mejor aqui
/// 3. Mantiene las entidades limpias (POCO)
/// 4. Soporta todas las features de EF Core (DataAnnotations es limitado)
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        // Clave primaria: GUID en lugar de int autoincremental.
        // Ventaja: no se puede adivinar/enumerar IDs (seguridad basica).
        builder.HasKey(u => u.Id);

        // Indice unico para busquedas rapidas por email (login)
        builder.HasIndex(u => u.Email).IsUnique();

        // Indice unico para username
        builder.HasIndex(u => u.Username).IsUnique();

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.PasswordHash)
            .IsRequired();

        // Almacenar el enum como string para legibilidad en la BD.
        // Trade-off: ocupa mas espacio pero es mas facil de debuggear.
        // Para produccion con millones de registros, usar int.
        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Soft delete: queries automaticas filtran usuarios inactivos
        builder.HasQueryFilter(u => u.IsActive);
    }
}
