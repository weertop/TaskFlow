import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { appConfig } from './app/app.config';

/*
 * Punto de entrada de la aplicacion Angular.
 * 
 * bootstrapApplication es el nuevo enfoque standalone (Angular 17+):
 * - No requiere AppModule (NgModule)
 * - La configuracion se pasa como un objeto ApplicationConfig
 * - Los componentes son standalone por defecto
 * 
 * Ventajas:
 * - Menos boilerplate
 * - Tree-shaking mas efectivo
 * - Mejor integracion con lazy loading
 */
bootstrapApplication(AppComponent, appConfig)
  .catch((err) => console.error('Error al iniciar la aplicacion:', err));
