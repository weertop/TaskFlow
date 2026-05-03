#!/bin/bash
# Script de migracion automatizada para SQL Server
# Uso: bash database/migrate.sh [server] [user] [password]

SERVER="${1:-localhost}"
USER="${2:-sa}"
PASSWORD="${3:-TuPassword123!}"

echo "=== TaskFlow Database Migration ==="
echo "Server: $SERVER"
echo "User: $USER"
echo ""

for script in database/sql/*.sql; do
    echo "Ejecutando: $script"
    sqlcmd -S "$SERVER" -U "$USER" -P "$PASSWORD" -i "$script" -C
    if [ $? -eq 0 ]; then
        echo "  OK: $script"
    else
        echo "  ERROR: $script"
        echo "  Revisa la conexion y las credenciales."
        exit 1
    fi
done

echo ""
echo "=== Migracion completada exitosamente ==="
echo "Base de datos: TaskFlowDb"
echo "Usuarios seed: 6 (admin@taskflow.com / otros)"
echo "Proyectos seed: 12"
echo "Tareas seed: 16"
echo ""
echo "Ahora puedes ejecutar:"
echo "  cd src/TaskFlow.Api && dotnet run"
