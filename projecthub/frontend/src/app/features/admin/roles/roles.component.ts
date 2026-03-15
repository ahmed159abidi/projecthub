import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Role, TypeUtilisateur } from '../../../core/models/models';

@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
<div class="page">
  <div class="page-header">
    <div>
      <h1 class="page-title">Rôles & Permissions</h1>
      <p class="page-sub">Gérez les permissions par type d'utilisateur et les rôles métiers</p>
    </div>
    <button class="btn-primary" (click)="showAdd=true">+ Nouveau rôle métier</button>
  </div>

  @if (showAdd) {
    <div class="add-bar">
      <input type="text" [(ngModel)]="newRoleName" placeholder="Nom du rôle..." class="add-input"/>
      <button class="btn-save" (click)="createRole()">Créer</button>
      <button class="btn-cancel" (click)="showAdd=false; newRoleName=''">Annuler</button>
    </div>
  }

  <div class="roles-grid">
    <h2 class="section-title">Permissions par Type d'Utilisateur</h2>
    <p class="section-sub">Ces réglages définissent les accès globaux aux modules du système.</p>
    
    <div class="types-list">
      @for (t of types(); track t.id) {
        <div class="type-card">
          <div class="type-header">
            <div class="type-icon">👤</div>
            <div class="type-meta">
              <div class="type-name">{{ t.nom }}</div>
              <div class="type-desc">{{ t.description }}</div>
            </div>
          </div>
          <div class="perms-grid">
            <label class="perm-item" [title]="'Autoriser la création de projets'">
              <input type="checkbox" [(ngModel)]="t.canCreateProject" (change)="updateType(t)">
              <span>Créer Projets</span>
            </label>
            <label class="perm-item">
              <input type="checkbox" [(ngModel)]="t.canCreateTask" (change)="updateType(t)">
              <span>Créer Tâches</span>
            </label>
            <label class="perm-item">
              <input type="checkbox" [(ngModel)]="t.canManageUsers" (change)="updateType(t)">
              <span>Gérer Users</span>
            </label>
            <label class="perm-item">
              <input type="checkbox" [(ngModel)]="t.canManageRoles" (change)="updateType(t)">
              <span>Gérer Permissions</span>
            </label>
            <label class="perm-item">
              <input type="checkbox" [(ngModel)]="t.canApproveConges" (change)="updateType(t)">
              <span>Approuver Congés</span>
            </label>
          </div>
        </div>
      }
    </div>

    <h2 class="section-title" style="margin-top:40px">Rôles Métiers</h2>
    <div class="roles-list">
      @for (r of roles(); track r.id) {
        <div class="role-card">
          <div class="role-icon">🛡️</div>
          <div class="role-info">
            <div class="role-name">{{ r.nom }}</div>
            <div class="role-perms">{{ r.permissionsCount }} utilisateurs assignés</div>
          </div>
          <div class="role-actions">
            <span class="role-status" [class.active]="r.actif">{{ r.actif ? 'Actif' : 'Inactif' }}</span>
            <button class="del-btn" (click)="deleteRole(r.id)">🗑️</button>
          </div>
        </div>
      }
    </div>
  </div>
</div>
  `,
  styles: [`
    .page { color:#e2e8f5; padding: 24px; }
    .page-header { display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:22px; }
    .page-title { font-size:22px; font-weight:800; letter-spacing:-0.5px; }
    .page-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 16px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; }
    
    .section-title { font-size:16px; font-weight:700; color:#e2e8f5; margin-bottom:4px; }
    .section-sub { font-size:12px; color:#5a6a88; margin-bottom:20px; }

    .types-list { display:grid; grid-template-columns:repeat(auto-fill, minmax(350px, 1fr)); gap:16px; }
    .type-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:18px; }
    .type-header { display:flex; gap:12px; margin-bottom:16px; align-items:center; }
    .type-icon { font-size:20px; width:36px; height:36px; background:rgba(67,233,123,0.1); border-radius:8px; display:flex; align-items:center; justify-content:center; }
    .type-name { font-weight:700; font-size:14px; color:#e2e8f5; }
    .type-desc { font-size:11px; color:#5a6a88; }
    
    .perms-grid { display:grid; grid-template-columns:1fr 1fr; gap:8px; }
    .perm-item { display:flex; align-items:center; gap:8px; font-size:12px; color:#8896b3; cursor:pointer; padding:6px; border-radius:6px; background:rgba(255,255,255,0.02); }
    .perm-item:hover { background:rgba(255,255,255,0.05); color:#e2e8f5; }
    .perm-item input { accent-color:#6c63ff; }

    .roles-list { display:flex; flex-direction:column; gap:10px; }
    .role-card { display:flex; align-items:center; gap:14px; background:#161b27; border:1px solid #1e2535; border-radius:11px; padding:12px 18px; }
    .role-icon { font-size:18px; width:34px; height:34px; background:rgba(108,99,255,0.1); border-radius:8px; display:flex; align-items:center; justify-content:center; }
    .role-info { flex:1; }
    .role-name { font-weight:700; font-size:13px; color:#e2e8f5; }
    .role-perms { font-size:11px; color:#5a6a88; }
    .role-actions { display:flex; align-items:center; gap:10px; }
    .role-status { font-size:10px; font-weight:600; padding:2px 8px; border-radius:10px; }
    .role-status.active { background:rgba(67,233,123,0.1); color:#43e97b; }
    .del-btn { background:none; border:1px solid #2a3347; border-radius:6px; width:26px; height:26px; cursor:pointer; font-size:12px; }
    
    .add-bar { display:flex; gap:10px; margin-bottom:20px; }
    .add-input { background:#161b27; border:1px solid #2a3347; border-radius:9px; padding:10px 14px; color:#e2e8f5; font-size:13px; outline:none; flex:1; max-width:300px; }
    .btn-save { background:#6c63ff; color:#fff; border:none; padding:9px 16px; border-radius:9px; font-weight:700; cursor:pointer; }
    .btn-cancel { background:#1e2535; border:1px solid #2a3347; color:#8896b3; padding:9px 14px; border-radius:9px; cursor:pointer; }
  `]
})
export class RolesComponent implements OnInit {
  roles = signal<Role[]>([]);
  types = signal<TypeUtilisateur[]>([]);
  showAdd = false;
  newRoleName = '';

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.api.getRoles().subscribe(r => this.roles.set(r));
    this.api.getTypesUtilisateurs().subscribe(t => this.types.set(t));
  }

  updateType(t: TypeUtilisateur) {
    this.api.updateTypeUtilisateur(t.id, t).subscribe();
  }

  createRole() {
    if (!this.newRoleName.trim()) return;
    this.api.createRole(this.newRoleName).subscribe(() => {
      this.newRoleName = '';
      this.showAdd = false;
      this.load();
    });
  }

  deleteRole(id: string) {
    if (!confirm('Supprimer ce rôle ?')) return;
    this.api.deleteRole(id).subscribe(() => this.load());
  }
}
