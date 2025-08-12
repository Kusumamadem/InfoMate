import { Routes } from '@angular/router';
import { WelcomeComponent } from './components/welcome/welcome.component';
import { ChatComponent } from './components/chat/chat.component';

export const routes: Routes = [
  { path: '', component: WelcomeComponent },
  { path: 'chat', component: ChatComponent },
  { path: '**', redirectTo: '' }
];
