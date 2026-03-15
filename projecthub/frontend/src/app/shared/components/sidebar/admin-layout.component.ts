import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  template: `
<div class="layout">
  <!-- SIDEBAR -->
  <aside class="sidebar" [class.collapsed]="collapsed()">
    <div class="sidebar-logo">
      <div class="logo-icon">🚀</div>
      @if (!collapsed()) {
        <span class="logo-text">ProjectHub</span>
        <span class="logo-badge" [class.super]="auth.isSuperAdmin()">
          {{ auth.isSuperAdmin() ? 'SuperAdmin' : 'Admin' }}
        </span>
      }
    </div>

    <nav class="sidebar-nav">
      <div class="nav-section" *ngIf="!collapsed()">Principal</div>
      <a routerLink="/admin/dashboard" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">📊</span>
        @if (!collapsed()) { <span>Tableau de bord</span> }
      </a>
      <a routerLink="/admin/projects" routerLinkActive="active" class="nav-item">
        <span class="nav-icon">📁</span>
        @if (!collapsed()) { <span>Projets</span><span class="nav-badge-item">8</span> }
      </a>
      @if (auth.isSuperAdmin() || auth.currentUser()?.typeUtilisateur === 'Admin') {
        <a routerLink="/admin/users" routerLinkActive="active" class="nav-item">
          <span class="nav-icon">👥</span>
          @if (!collapsed()) { <span>Utilisateurs</span> }
        </a>
        <a routerLink="/admin/roles" routerLinkActive="active" class="nav-item">
          <span class="nav-icon">🛡️</span>
          @if (!collapsed()) { <span>Rôles</span> }
        </a>
      }

      <div class="nav-section" *ngIf="!collapsed()">Personnel</div>
      <a routerLink="/user/dashboard" class="nav-item user-link">
        <span class="nav-icon">🏠</span>
        @if (!collapsed()) { <span>Espace Utilisateur</span> }
      </a>

      <div class="nav-section" *ngIf="!collapsed()">Système</div>
      <div class="nav-item" (click)="logout()">
        <span class="nav-icon">🚪</span>
        @if (!collapsed()) { <span>Déconnexion</span> }
      </div>
    </nav>

    <div class="sidebar-footer">
      @if (!collapsed()) {
        <div class="user-card">
          <div class="avatar">{{ initials() }}</div>
          <div class="user-info">
            <div class="user-name">{{ auth.currentUser()?.nom }}</div>
            <div class="user-role">{{ auth.currentUser()?.typeUtilisateur }}</div>
          </div>
        </div>
      }
      <button class="collapse-btn" (click)="collapsed.set(!collapsed())">
        {{ collapsed() ? '▶' : '◀' }}
      </button>
    </div>
  </aside>

  <!-- MAIN -->
  <div class="main-area">
    <header class="topbar">
      <div class="topbar-left">
        <button class="menu-btn" (click)="collapsed.set(!collapsed())">☰</button>
        <span class="page-title">Administration</span>
      </div>
      <div class="topbar-right">
        <div class="search-box">
          <span>🔍</span>
          <input type="text" placeholder="Rechercher..."/>
        </div>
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

    /* ─── Sidebar ─── */
    .sidebar { width:260px; background:#161b27; border-right:1px solid #1e2535; display:flex; flex-direction:column; transition:width 0.25s; overflow:hidden; flex-shrink:0; }
    .sidebar.collapsed { width:64px; }
    .sidebar-logo { display:flex; align-items:center; gap:12px; padding:20px 18px; border-bottom:1px solid #1e2535; min-height:64px; }
    .logo-icon { font-size:22px; flex-shrink:0; }
    .logo-text { font-weight:800; font-size:16px; color:#e2e8f5; white-space:nowrap; }
    .logo-badge { margin-left:auto; background:rgba(108,99,255,0.2); color:#8b84ff; font-size:10px; padding:2px 8px; border-radius:20px; font-weight:700; white-space:nowrap; }
    .logo-badge.super { background:linear-gradient(135deg,#f7971e,#ffd200); color:#000; }
    .sidebar-nav { flex:1; padding:12px 8px; display:flex; flex-direction:column; gap:2px; overflow-y:auto; }
    .nav-section { font-size:10px; text-transform:uppercase; letter-spacing:1.2px; color:#5a6a88; padding:12px 10px 4px; font-weight:700; }
    .nav-item { display:flex; align-items:center; gap:10px; padding:10px 12px; border-radius:9px; cursor:pointer; color:#8896b3; font-size:13px; font-weight:500; text-decoration:none; transition:all 0.2s; white-space:nowrap; }
    .nav-item:hover { background:#1e2535; color:#e2e8f5; }
    .nav-item.active { background:linear-gradient(90deg,rgba(108,99,255,0.2),rgba(108,99,255,0.05)); color:#8b84ff; border-left:3px solid #6c63ff; padding-left:9px; }
    .user-link { color:#43e97b; }
    .user-link:hover { background:rgba(67,233,123,0.1); color:#43e97b; }
    .nav-icon { font-size:16px; flex-shrink:0; width:20px; text-align:center; }
    .nav-badge-item { margin-left:auto; background:#6c63ff; color:#fff; font-size:10px; padding:1px 6px; border-radius:10px; font-weight:700; }
    .sidebar-footer { padding:12px; border-top:1px solid #1e2535; display:flex; flex-direction:column; gap:8px; }
    .user-card { display:flex; align-items:center; gap:10px; padding:10px; background:#1e2535; border-radius:10px; }
    .avatar { width:36px; height:36px; border-radius:50%; background:linear-gradient(135deg,#6c63ff,#ff6584); display:flex; align-items:center; justify-content:center; font-weight:700; font-size:13px; color:#fff; flex-shrink:0; }
    .avatar.sm { width:32px; height:32px; font-size:12px; cursor:pointer; }
    .user-info .user-name { font-size:13px; font-weight:600; color:#e2e8f5; white-space:nowrap; overflow:hidden; text-overflow:ellipsis; }
    .user-info .user-role { font-size:11px; color:#8896b3; }
    .collapse-btn { background:none; border:1px solid #2a3347; color:#8896b3; border-radius:6px; padding:4px 8px; cursor:pointer; font-size:12px; align-self:flex-end; }
    .collapse-btn:hover { background:#1e2535; color:#e2e8f5; }

    /* ─── Main ─── */
    .main-area { flex:1; display:flex; flex-direction:column; overflow:hidden; }
    .topbar { height:64px; background:#161b27; border-bottom:1px solid #1e2535; display:flex; align-items:center; padding:0 24px; gap:16px; position:sticky; top:0; z-index:50; }
    .topbar-left { display:flex; align-items:center; gap:12px; flex:1; }
    .menu-btn { background:none; border:1px solid #2a3347; color:#8896b3; border-radius:8px; width:34px; height:34px; cursor:pointer; font-size:16px; display:flex; align-items:center; justify-content:center; }
    .page-title { font-weight:700; font-size:16px; color:#e2e8f5; }
    .topbar-right { display:flex; align-items:center; gap:10px; }
    .search-box { display:flex; align-items:center; gap:8px; background:#1e2535; border:1px solid #2a3347; border-radius:8px; padding:7px 12px; width:200px; }
    .search-box input { background:none; border:none; outline:none; color:#e2e8f5; font-size:13px; width:100%; font-family:inherit; }
    .search-box input::placeholder { color:#5a6a88; }
    .icon-btn { background:#1e2535; border:1px solid #2a3347; color:#8896b3; border-radius:8px; width:34px; height:34px; cursor:pointer; font-size:15px; }
    .content { flex:1; padding:28px; overflow-y:auto; }
  `]
})
export class AdminLayoutComponent {
  collapsed = signal(false);
  constructor(public auth: AuthService) {}
  initials() { return this.auth.currentUser()?.nom?.split(' ').map(n => n[0]).join('').toUpperCase().slice(0,2) ?? 'AD'; }
  logout() { this.auth.logout(); }
}
