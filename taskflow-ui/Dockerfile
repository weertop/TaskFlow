# ============================================================================
# Dockerfile - TaskFlow UI (Frontend Angular con Nginx)
# ============================================================================
#
# Multi-stage build:
# 1. node: compila la app Angular
# 2. nginx: sirve los archivos estaticos
#
# Nginx es el servidor web estandar para SPAs en produccion.
# Ventajas: rapido, ligero, configurable, soporta compression gzip.
# ============================================================================

# ── Etapa 1: Build Angular ──
FROM node:20-alpine AS build
WORKDIR /app

# Copiar archivos de dependencias primero (cache)
COPY package.json package-lock.json* ./
RUN npm ci --legacy-peer-deps

# Copiar codigo fuente y compilar
COPY . .
RUN npm run build -- --configuration production

# ── Etapa 2: Servir con Nginx ──
FROM nginx:alpine AS runtime

# Copiar configuracion personalizada de nginx (SPA fallback)
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copiar los archivos compilados de Angular
COPY --from=build /app/dist /usr/share/nginx/html

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget --quiet --tries=1 --spider http://localhost:80/ || exit 1

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
