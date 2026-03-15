import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { Utilisateur, TypeUtilisateur, Role, Societe } from '../../../core/models/models';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  template: `
<div class="page">
  <div class="page-header">
    <div>
      <h1 class="page-title">Gestion des utilisateurs</h1>
      <p class="page-sub">{{ total() }} utilisateurs enregistrés</p>
    </div>
    <button class="btn-primary" (click)="openModal()">+ Nouvel utilisateur</button>
  </div>

  <!-- Filters -->
  <div class="filters">
    <div class="search-input">
      <span>🔍</span>
      <input type="text" [(ngModel)]="search" placeholder="Rechercher par nom ou email..." (input)="onSearch()"/>
    </div>
    <select [(ngModel)]="typeFilter" (change)="onSearch()">
      <option value="">Tous les types</option>
      @for (t of types(); track t.id) {
        <option [value]="t.id">{{ t.nom }}</option>
      }
    </select>
  </div>

  <!-- Table -->
  <div class="card">
    @if (loading()) {
      <div class="table-loading">
        @for (i of [1,2,3,4,5]; track i) { <div class="sk-row"></div> }
      </div>
    } @else {
      <div class="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Utilisateur</th>
              <th>Type</th>
              <th>Rôle</th>
              <th>Société</th>
              <th>Statut</th>
              <th>Créé le</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (u of users(); track u.id) {
              <tr>
                <td>
                  <div class="user-cell">
                    <div class="avatar-sm">{{ u.nom[0].toUpperCase() }}</div>
                    <div>
                      <div class="user-name">{{ u.nom }}</div>
                      <div class="user-email">{{ u.email }}</div>
                    </div>
                  </div>
                </td>
                <td><span class="type-badge">{{ u.typeUtilisateur ?? '—' }}</span></td>
                <td>{{ u.role ?? '—' }}</td>
                <td>{{ u.societe ?? '—' }}</td>
                <td>
                  <span class="status-dot" [class.active]="u.actif" [class.inactive]="!u.actif">
                    {{ u.actif ? '● Actif' : '● Inactif' }}
                  </span>
                </td>
                <td class="date-cell">{{ u.createdAt | date:'dd/MM/yyyy' }}</td>
                <td>
                  <div class="action-btns">
                    <button class="action-btn edit" (click)="openEdit(u)" title="Modifier">✏️</button>
                    <button class="action-btn delete" (click)="deleteUser(u.id)" title="Désactiver">🗑️</button>
                  </div>
                </td>
              </tr>
            }
            @empty {
              <tr><td colspan="7" class="empty-td">Aucun utilisateur trouvé</td></tr>
            }
          </tbody>
        </table>
      </div>

      <!-- Pagination -->
      <div class="pagination">
        <span class="pag-info">{{ (page()-1)*pageSize+1 }}–{{ min(page()*pageSize, total()) }} sur {{ total() }}</span>
        <div class="pag-btns">
          <button [disabled]="page()===1" (click)="goPage(page()-1)">← Précédent</button>
          @for (p of pages(); track p) {
            <button [class.current]="p===page()" (click)="goPage(p)">{{ p }}</button>
          }
          <button [disabled]="page()>=totalPages()" (click)="goPage(page()+1)">Suivant →</button>
        </div>
      </div>
    }
  </div>
</div>

<!-- MODAL -->
@if (showModal()) {
  <div class="modal-overlay" (click)="closeModal()">
    <div class="modal" (click)="$event.stopPropagation()">
      <div class="modal-header">
        <h3>{{ editMode() ? 'Modifier l\'utilisateur' : 'Nouvel utilisateur' }}</h3>
        <button class="modal-close" (click)="closeModal()">✕</button>
      </div>
      <form [formGroup]="form" (ngSubmit)="submitForm()" class="modal-body">
        <div class="field-row">
          <div class="field">
            <label>Nom complet</label>
            <input type="text" formControlName="nom" placeholder="Ahmed Hajri"/>
            @if (inv('nom')) { <div class="ferr">Requis</div> }
          </div>
          <div class="field">
            <label>Email</label>
            <input type="email" formControlName="email" placeholder="ahmed@company.com"/>
            @if (inv('email')) { <div class="ferr">Email invalide</div> }
          </div>
        </div>

        @if (!editMode()) {
          <div class="field">
            <label>Mot de passe</label>
            <input type="password" formControlName="password" placeholder="Min. 6 caractères"/>
            @if (inv('password')) { <div class="ferr">Min. 6 caractères</div> }
          </div>
        }

        <div class="field-row">
          <div class="field">
            <label>Type d'utilisateur</label>
            <select formControlName="typeUtilisateurId">
              <option value="">Sélectionner</option>
              @for (t of types(); track t.id) {
                <option [value]="t.id">{{ t.nom }}</option>
              }
            </select>
          </div>
          <div class="field">
            <label>Rôle</label>
            <select formControlName="roleId">
              <option value="">Aucun rôle</option>
              @for (r of roles(); track r.id) {
                <option [value]="r.id">{{ r.nom }}</option>
              }
            </select>
          </div>
        </div>

        @if (auth.isSuperAdmin()) {
          <div class="field">
            <label>Société</label>
            <select formControlName="societeId">
              <option value="">Sélectionner une société</option>
              @for (s of societes(); track s.id) {
                <option [value]="s.id">{{ s.nom }}</option>
              }
            </select>
          </div>
        }

        @if (formError()) {
          <div class="form-err">⚠ {{ formError() }}</div>
        }

        <div class="modal-actions">
          <button type="button" class="btn-cancel" (click)="closeModal()">Annuler</button>
          <button type="submit" class="btn-save" [disabled]="saving()">
            {{ saving() ? 'Enregistrement...' : (editMode() ? 'Modifier' : 'Créer') }}
          </button>
        </div>
      </form>
    </div>
  </div>
}
  `,
  styles: [`
    .page { color:#e2e8f5; }
    .page-header { display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:22px; }
    .page-title { font-size:22px; font-weight:800; letter-spacing:-0.5px; }
    .page-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 16px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; }
    .btn-primary:hover { box-shadow:0 4px 16px rgba(108,99,255,0.35); }
    .filters { display:flex; gap:12px; margin-bottom:18px; }
    .search-input { display:flex; align-items:center; gap:8px; background:#161b27; border:1px solid #1e2535; border-radius:9px; padding:9px 14px; flex:1; }
    .search-input input { background:none; border:none; outline:none; color:#e2e8f5; font-size:13px; font-family:inherit; width:100%; }
    .search-input input::placeholder { color:#5a6a88; }
    .filters select { background:#161b27; border:1px solid #1e2535; border-radius:9px; padding:9px 14px; color:#e2e8f5; font-size:13px; font-family:inherit; outline:none; }
    .card { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    .table-loading { padding:20px; display:flex; flex-direction:column; gap:10px; }
    .sk-row { height:42px; background:#1e2535; border-radius:8px; animation:pulse 1.4s ease-in-out infinite; }
    @keyframes pulse { 0%,100%{opacity:1}50%{opacity:0.4} }
    .table-wrap { overflow-x:auto; }
    table { width:100%; border-collapse:collapse; }
    th { text-align:left; padding:10px 16px; font-size:11px; text-transform:uppercase; letter-spacing:0.8px; color:#5a6a88; font-weight:700; border-bottom:1px solid #1e2535; }
    td { padding:12px 16px; border-bottom:1px solid #1e2535; font-size:13px; vertical-align:middle; }
    tr:last-child td { border-bottom:none; }
    tr:hover td { background:rgba(255,255,255,0.02); }
    .user-cell { display:flex; align-items:center; gap:10px; }
    .avatar-sm { width:32px; height:32px; border-radius:50%; background:linear-gradient(135deg,#6c63ff,#ff6584); display:flex; align-items:center; justify-content:center; font-weight:700; font-size:12px; color:#fff; flex-shrink:0; }
    .user-name { font-weight:600; color:#e2e8f5; }
    .user-email { font-size:11px; color:#5a6a88; }
    .type-badge { background:rgba(108,99,255,0.12); color:#8b84ff; padding:2px 8px; border-radius:10px; font-size:11px; font-weight:600; }
    .status-dot { font-size:12px; font-weight:600; }
    .status-dot.active { color:#43e97b; }
    .status-dot.inactive { color:#f64e60; }
    .date-cell { color:#8896b3; font-size:12px; }
    .action-btns { display:flex; gap:6px; }
    .action-btn { background:none; border:1px solid #2a3347; border-radius:7px; width:30px; height:30px; cursor:pointer; font-size:13px; transition:all 0.2s; display:flex; align-items:center; justify-content:center; }
    .action-btn:hover { background:#252d3d; }
    .empty-td { text-align:center; padding:30px; color:#5a6a88; }
    .pagination { display:flex; align-items:center; justify-content:space-between; padding:14px 18px; border-top:1px solid #1e2535; }
    .pag-info { font-size:12px; color:#8896b3; }
    .pag-btns { display:flex; gap:4px; }
    .pag-btns button { background:#1e2535; border:1px solid #2a3347; color:#8896b3; padding:5px 10px; border-radius:7px; font-size:12px; cursor:pointer; font-family:inherit; transition:all 0.2s; }
    .pag-btns button:hover:not([disabled]) { background:#252d3d; color:#e2e8f5; }
    .pag-btns button.current { background:#6c63ff; border-color:#6c63ff; color:#fff; }
    .pag-btns button[disabled] { opacity:0.4; cursor:not-allowed; }

    /* Modal */
    .modal-overlay { position:fixed; inset:0; background:rgba(0,0,0,0.6); display:flex; align-items:center; justify-content:center; z-index:200; backdrop-filter:blur(4px); }
    .modal { background:#161b27; border:1px solid #2a3347; border-radius:14px; width:520px; max-width:95vw; box-shadow:0 24px 60px rgba(0,0,0,0.5); animation:slideUp 0.2s ease; }
    @keyframes slideUp { from{opacity:0;transform:translateY(16px)} to{opacity:1;transform:translateY(0)} }
    .modal-header { display:flex; align-items:center; justify-content:space-between; padding:18px 22px; border-bottom:1px solid #1e2535; }
    .modal-header h3 { font-size:16px; font-weight:700; color:#e2e8f5; }
    .modal-close { background:none; border:1px solid #2a3347; color:#8896b3; border-radius:7px; width:30px; height:30px; cursor:pointer; font-size:14px; }
    .modal-body { padding:22px; display:flex; flex-direction:column; gap:16px; }
    .field-row { display:grid; grid-template-columns:1fr 1fr; gap:14px; }
    .field { display:flex; flex-direction:column; gap:6px; }
    .field label { font-size:12px; font-weight:600; color:#8896b3; }
    .field input, .field select { background:#1e2535; border:1px solid #2a3347; border-radius:9px; padding:10px 12px; color:#e2e8f5; font-size:13px; font-family:inherit; outline:none; transition:border-color 0.2s; }
    .field input:focus, .field select:focus { border-color:#6c63ff; }
    .field input::placeholder { color:#5a6a88; }
    .ferr { font-size:11px; color:#f64e60; }
    .form-err { background:rgba(246,78,96,0.1); border:1px solid rgba(246,78,96,0.25); color:#f64e60; padding:10px 14px; border-radius:8px; font-size:13px; }
    .modal-actions { display:flex; justify-content:flex-end; gap:10px; padding-top:4px; }
    .btn-cancel { background:#1e2535; border:1px solid #2a3347; color:#8896b3; padding:9px 18px; border-radius:9px; font-size:13px; cursor:pointer; font-family:inherit; }
    .btn-save { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 22px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; }
    .btn-save:disabled { opacity:0.6; cursor:not-allowed; }
  `]
})
export class UsersComponent implements OnInit {
  users = signal<Utilisateur[]>([]);
  types = signal<TypeUtilisateur[]>([]);
  roles = signal<Role[]>([]);
  societes = signal<Societe[]>([]);
  loading = signal(true);
  total = signal(0);
  page = signal(1);
  pageSize = 10;
  totalPages = signal(1);
  showModal = signal(false);
  editMode = signal(false);
  saving = signal(false);
  formError = signal('');
  search = '';
  typeFilter = '';
  editId = '';

  form = this.fb.group({
    nom: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.minLength(6)]],
    typeUtilisateurId: ['', Validators.required],
    roleId: [''],
    societeId: ['']
  });

  constructor(private api: ApiService, public auth: AuthService, private fb: FormBuilder, private router: Router) {}

  ngOnInit() {
    // Safety check: only SuperAdmin and Admin can access this component
    const type = this.auth.currentUser()?.typeUtilisateur;
    if (type !== 'SuperAdmin' && type !== 'Admin') {
      this.router.navigate(['/admin/dashboard']);
      return;
    }

    this.loadAll();
    this.api.getTypesUtilisateurs().subscribe(t => this.types.set(t));
    this.api.getRoles().subscribe(r => this.roles.set(r));
    if (this.auth.isSuperAdmin()) {
      this.api.getSocietes().subscribe(s => this.societes.set(s));
    }
  }

  loadAll() {
    this.loading.set(true);
    this.api.getUsers(this.page(), this.pageSize, this.search, this.typeFilter).subscribe(r => {
      this.users.set(r.items);
      this.total.set(r.totalCount);
      this.totalPages.set(r.totalPages);
      this.loading.set(false);
    });
  }

  onSearch() { this.page.set(1); this.loadAll(); }
  goPage(p: number) { this.page.set(p); this.loadAll(); }
  pages() { return Array.from({length: this.totalPages()}, (_, i) => i + 1); }
  min(a: number, b: number) { return Math.min(a, b); }

  openModal() {
    this.editMode.set(false); this.editId = ''; this.formError.set('');
    this.form.reset(); this.form.get('password')!.addValidators(Validators.required);
    this.showModal.set(true);
  }

  openEdit(u: Utilisateur) {
    this.editMode.set(true); this.editId = u.id; this.formError.set('');
    this.form.get('password')!.clearValidators(); this.form.get('password')!.updateValueAndValidity();
    this.form.patchValue({ 
      nom: u.nom, 
      email: u.email, 
      typeUtilisateurId: u.typeUtilisateurId ?? '', 
      roleId: u.roleId ?? '',
      societeId: u.societeId ?? ''
    });
    this.showModal.set(true);
  }

  closeModal() { this.showModal.set(false); }

  inv(f: string) { const c = this.form.get(f); return !!(c?.invalid && c?.touched); }

  submitForm() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true); this.formError.set('');
    const v = this.form.value;
    const currentUser = this.auth.currentUser();

    // Use selected societeId if available, otherwise fallback to currentUser's society
    const targetSocieteId = v.societeId || currentUser?.societeId;

    const obs = this.editMode()
      ? this.api.updateUser(this.editId, { 
          nom: v.nom, 
          typeUtilisateurId: v.typeUtilisateurId, 
          roleId: v.roleId, 
          actif: true,
          societeId: targetSocieteId 
        })
      : this.api.createUser({ 
          nom: v.nom!, 
          email: v.email!, 
          password: v.password!, 
          typeUtilisateurId: v.typeUtilisateurId!, 
          roleId: v.roleId ?? undefined,
          societeId: targetSocieteId 
        });

    obs.subscribe({
      next: () => { this.saving.set(false); this.closeModal(); this.loadAll(); },
      error: (err) => { this.saving.set(false); this.formError.set(err.error?.message ?? 'Erreur serveur'); }
    });
  }

  deleteUser(id: string) {
    if (!confirm('Désactiver cet utilisateur ?')) return;
    this.api.deleteUser(id).subscribe(() => this.loadAll());
  }
}
