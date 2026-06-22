import { platformBrowser } from '@angular/platform-browser';
import { AppModule } from './app/app-module';

localStorage.removeItem('token');
localStorage.removeItem('user');

platformBrowser().bootstrapModule(AppModule, {})
  .catch(err => console.error(err));
