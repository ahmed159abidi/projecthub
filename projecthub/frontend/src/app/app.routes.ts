import { Routes } from '@angular/router';
import { authGuard, adminGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/auth/login', pathMatch: 'full' },

  // ─── Auth ─────────────────────────────────────────────────────────────────
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes)
  },

  // ─── Admin ────────────────────────────────────────────────────────────────
  {
    path: 'admin',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./shared/components/sidebar/admin-layout.component')
      .then(m => m.AdminLayoutComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () => import('./features/admin/dashboard/admin-dashboard.component')
          .then(m => m.AdminDashboardComponent)
      },
      {
        path: 'users',
        loadComponent: () => import('./features/admin/users/users.component')
          .then(m => m.UsersComponent)
      },
      {
        path: 'projects',
        loadComponent: () => import('./features/admin/projects/projects.component')
          .then(m => m.ProjectsComponent)
      },
      {
        path: 'roles',
        loadComponent: () => import('./features/admin/roles/roles.component')
          .then(m => m.RolesComponent)
      }
    ]
  },

  // ─── User ─────────────────────────────────────────────────────────────────
  {
    path: 'user',
    canActivate: [authGuard],
    loadComponent: () => import('./shared/components/sidebar/user-layout.component')
      .then(m => m.UserLayoutComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () => import('./features/user/dashboard/user-dashboard.component')
          .then(m => m.UserDashboardComponent)
      },
      {
        path: 'projects',
        loadComponent: () => import('./features/user/projects/user-projects.component')
          .then(m => m.UserProjectsComponent)
      },
      {
        path: 'tasks',
        loadComponent: () => import('./features/user/tasks/user-tasks.component')
          .then(m => m.UserTasksComponent)
      },
      {
        path: 'pointage',
        loadComponent: () => import('./features/user/pointage/pointage.component')
          .then(m => m.PointageComponent)
      },
      {
        path: 'rh',
        loadComponent: () => import('./features/user/rh/rh.component')
          .then(m => m.RhComponent)
      },
      {
        path: 'tests',
        loadComponent: () => import('./features/user/tests/tests-list.component')
          .then(m => m.TestsListComponent)
      },
      {
        path: 'chat',
        loadComponent: () => import('./features/user/chat/chat.component')
          .then(m => m.ChatComponent)
      }
    ]
  },

  { path: '**', redirectTo: '/auth/login' }
];
