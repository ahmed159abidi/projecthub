import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-user-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  template: `
<div class="layout">
  <aside class="sidebar">
    <div class="sidebar-logo">
      <div class="logo-icon">🚀</div>
      <span class="logo-text">ProjectHub</span>
      <span class="logo-badge user">{{ auth.currentUser()?.typeUtilisateur }}</span>
    </div>

    <nav class="sidebar-nav">
      <div class="nav-section">Mon espace</div>
      <a routerLink="/user/dashboard" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">🏠</span><span>Tableau de bord</span>
      </a>

      <!-- Role-specific sections based on Cahier des Charges -->
      @if (auth.currentUser()?.typeUtilisateur === 'RH_Applicant') {
        <div class="nav-section">Recrutement</div>
        <a routerLink="/user/tests" routerLinkActive="active" class="nav-item">
          <span class="nav-icon">🧠</span><span>Mes Tests</span>
        </a>
      }

      @if (auth.currentUser()?.typeUtilisateur === 'Developer' || auth.currentUser()?.typeUtilisateur === 'ChefProjet' || auth.currentUser()?.typeUtilisateur === 'Tester') {
        <div class="nav-section">Projets & Tâches</div>
        <a routerLink="/user/projects" routerLinkActive="active" class="nav-item">
          <span class="nav-icon">📁</span><span>Mes Projets</span>
        </a>
        <a routerLink="/user/tasks" routerLinkActive="active" class="nav-item">
          <span class="nav-icon">✅</span><span>Mes Tâches</span>
        </a>
      }

      <div class="nav-section">RH & Personnel</div>
      <a routerLink="/user/rh" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">🌴</span><span>Congés & Absences</span>
      </a>
      <a routerLink="/user/pointage" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">🕒</span><span>Pointage</span>
      </a>

      <div class="nav-section">Communication</div>
      <a routerLink="/user/chat" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">💬</span><span>Messages</span>
      </a>

      @if (auth.isAdmin()) {
        <div class="nav-section">Administration</div>
        <a routerLink="/admin/dashboard" class="nav-item admin-link">
          <span class="nav-icon">🛡️</span><span>Espace Admin</span>
        </a>
      }

      <div class="nav-section">Compte</div>
      <div class="nav-item" (click)="logout()">
        <span class="nav-icon">🚪</span><span>Déconnexion</span>
      </div>
    </nav>

    <div class="sidebar-footer">
      <div class="user-card">
        <div class="avatar">{{ initials() }}</div>
        <div class="user-info">
          <div class="user-name">{{ auth.currentUser()?.nom }}</div>
          <div class="user-role">{{ auth.currentUser()?.role }}</div>
        </div>
      </div>
    </div>
  </aside>

  <div class="main-area">
    <header class="topbar">
      <div class="topbar-left">
        <span class="page-title">Mon espace de travail</span>
      </div>
      <div class="topbar-right">
        <div class="search-box"><span>🔍</span><input type="text" placeholder="Rechercher..."/></div>
        <button class="icon-btn">🔔</button>
        <div class="avatar sm">{{ initials() }}</div>
      </div>
    </header>
    <main class="content"><router-outlet/></main>
  </div>
</div>
  `,
  styles: [`
    :host { display:block; }
    .layout { display:flex; min-height:100vh; background:#0f1117; font-family:'Plus Jakarta Sans',sans-serif; }
    .sidebar { width:240px; background:#161b27; border-right:1px solid #1e2535; display:flex; flex-direction:column; flex-shrink:0; }
    .sidebar-logo { display:flex; align-items:center; gap:10px; padding:18px 16px; border-bottom:1px solid #1e2535; }
    .logo-icon { font-size:20px; }
    .logo-text { font-weight:800; font-size:15px; color:#e2e8f5; }
    .logo-badge { margin-left:auto; font-size:10px; padding:2px 8px; border-radius:20px; font-weight:700; }
    .logo-badge.user { background:rgba(67,233,123,0.15); color:#43e97b; }
    .sidebar-nav { flex:1; padding:10px 8px; display:flex; flex-direction:column; gap:2px; }
    .nav-section { font-size:10px; text-transform:uppercase; letter-spacing:1.2px; color:#5a6a88; padding:10px 10px 4px; font-weight:700; }
    .nav-item { display:flex; align-items:center; gap:10px; padding:10px 12px; border-radius:9px; cursor:pointer; color:#8896b3; font-size:13px; font-weight:500; text-decoration:none; transition:all 0.2s; }
    .nav-item:hover { background:#1e2535; color:#e2e8f5; }
    .nav-item.active { background:linear-gradient(90deg,rgba(67,233,123,0.15),rgba(67,233,123,0.04)); color:#43e97b; border-left:3px solid #43e97b; padding-left:9px; }
    .admin-link { color:#8b84ff; }
    .admin-link:hover { background:rgba(108,99,255,0.1); color:#8b84ff; }
    .nav-icon { font-size:15px; width:18px; text-align:center; }
    .sidebar-footer { padding:12px; border-top:1px solid #1e2535; }
    .user-card { display:flex; align-items:center; gap:10px; padding:10px; background:#1e2535; border-radius:10px; }
    .avatar { width:34px; height:34px; border-radius:50%; background:linear-gradient(135deg,#43e97b,#38f9d7); display:flex; align-items:center; justify-content:center; font-weight:700; font-size:12px; color:#0a2e1a; flex-shrink:0; }
    .avatar.sm { width:30px; height:30px; font-size:11px; cursor:pointer; }
    .user-info .user-name { font-size:12px; font-weight:600; color:#e2e8f5; }
    .user-info .user-role { font-size:10px; color:#8896b3; }
    .main-area { flex:1; display:flex; flex-direction:column; }
    .topbar { height:60px; background:#161b27; border-bottom:1px solid #1e2535; display:flex; align-items:center; padding:0 22px; gap:16px; }
    .topbar-left { flex:1; }
    .page-title { font-weight:700; font-size:15px; color:#e2e8f5; }
    .topbar-right { display:flex; align-items:center; gap:10px; }
    .search-box { display:flex; align-items:center; gap:8px; background:#1e2535; border:1px solid #2a3347; border-radius:8px; padding:6px 12px; width:180px; }
    .search-box input { background:none; border:none; outline:none; color:#e2e8f5; font-size:13px; width:100%; font-family:inherit; }
    .search-box input::placeholder { color:#5a6a88; }
    .icon-btn { background:#1e2535; border:1px solid #2a3347; color:#8896b3; border-radius:8px; width:32px; height:32px; cursor:pointer; }
    .content { flex:1; padding:24px; overflow-y:auto; }
  `]
})
export class UserLayoutComponent {
  constructor(public auth: AuthService) {}
  initials() { return this.auth.currentUser()?.nom?.split(' ').map(n => n[0]).join('').toUpperCase().slice(0,2) ?? 'US'; }
  logout() { this.auth.logout(); }
}
