import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  {
    path: 'login',
    component: Login,
  },
  {
    path: 'register',
    component: Register,
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell/shell').then((m) => m.Shell),

    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/chat/chat/chat')
            .then((m) => m.Chat),
      },
      {
        path: 'chat/:conversationId',
        loadComponent: () =>
          import('./features/chat/chat/chat')
            .then((m) => m.Chat),
      },
    ],
  },
  {
    path: '**',
    redirectTo: '',
  },
];
