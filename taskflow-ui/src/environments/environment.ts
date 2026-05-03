/**
 * Configuracion de entorno para desarrollo local.
 *
 * PRINCIPIO: Externalizar configuracion.
 * Cambia estos valores sin tocar el codigo fuente.
 */
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5098/api',

  /** Feature flags: activar/desactivar funcionalidades */
  features: {
    /** Widget de articulos de Dev.to en el dashboard */
    devToFeed: true,
  },
};
