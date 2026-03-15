import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { Projet, Tache, Utilisateur } from '../../../core/models/models';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  template: `
<div class="page">
  <div class="page-header">
    <div>
      <h1 class="page-title">Projets</h1>
      <p class="page-sub">{{ total() }} projets au total</p>
    </div>
    <button class="btn-primary" (click)="openModal()">+ Nouveau projet</button>
  </div>

  <div class="status-tabs">
    @for (s of statuses; track s.val) {
      <button class="stab" [class.active]="statusFilter===s.val" (click)="setStatus(s.val)">
        {{ s.label }}
      </button>
    }
  </div>

  <div class="filters">
    <div class="search-input"><span>🔍</span>
      <input type="text" [(ngModel)]="search" placeholder="Rechercher un projet..." (input)="onSearch()"/>
    </div>
  </div>

  <div class="projects-grid">
    @if (loading()) {
      @for (i of [1,2,3,4,5,6]; track i) { <div class="proj-sk"></div> }
    } @else {
      @for (p of projects(); track p.id) {
        <div class="proj-card">
          <div class="proj-card-top">
            <div class="proj-card-header">
              <span class="proj-status-dot" [class]="statusDot(p.status)"></span>
              <span class="proj-badge" [class]="statusClass(p.status)">{{ p.status }}</span>
            </div>
            <div class="proj-menu" (click)="toggleMenu(p.id)">⋮</div>
          </div>
          <div class="proj-card-body">
            <h3 class="proj-title">{{ p.nom }}</h3>
            <p class="proj-desc">{{ p.description ?? 'Aucune description disponible.' }}</p>
          </div>
          <div class="proj-card-meta">
            <div class="meta-item"><span>👤</span>{{ p.chefProjetNom ?? 'N/A' }}</div>
            <div class="meta-item"><span>✅</span>{{ p.tachesCount }} tâches</div>
            <div class="meta-item"><span>👥</span>{{ p.membresCount }} membres</div>
          </div>
          <div class="proj-card-footer">
            <span class="prio" [class]="prioClass(p.priorite)">{{ p.priorite }}</span>
            @if (p.finDate) {
              <span class="proj-deadline" [class.overdue]="isOverdue(p.finDate)">
                📅 {{ p.finDate | date:'dd MMM' }}
              </span>
            }
            <div class="proj-actions">
              <button class="icon-btn-sm" (click)="openTasks(p)" title="Tâches">📋</button>
              <button class="icon-btn-sm" (click)="openEdit(p)" title="Modifier">✏️</button>
              <button class="icon-btn-sm del" (click)="deleteProjet(p.id)" title="Supprimer">🗑️</button>
            </div>
          </div>
        </div>
      }
      @empty {
        <div class="empty-state" style="grid-column:1/-1">
          <div class="empty-icon">📁</div>
          <p>Aucun projet trouvé</p>
          <button class="btn-primary" (click)="openModal()">Créer le premier projet</button>
        </div>
      }
    }
  </div>

  @if (totalPages() > 1) {
    <div class="pag-row">
      <button [disabled]="page()===1" (click)="goPage(page()-1)">← Précédent</button>
      <span>{{ page() }} / {{ totalPages() }}</span>
      <button [disabled]="page()>=totalPages()" (click)="goPage(page()+1)">Suivant →</button>
    </div>
  }
</div>

<!-- MODAL -->
@if (showModal()) {
  <div class="modal-overlay" (click)="closeModal()">
    <div class="modal" (click)="$event.stopPropagation()">
      <div class="modal-header">
        <h3>{{ editMode() ? 'Modifier le projet' : 'Nouveau projet' }}</h3>
        <button class="modal-close" (click)="closeModal()">✕</button>
      </div>
      <form [formGroup]="form" (ngSubmit)="submitForm()" class="modal-body">
        <div class="field">
          <label>Nom du projet *</label>
          <input type="text" formControlName="nom" placeholder="Ex: Refonte portail client"/>
        </div>
        <div class="field">
          <label>Description</label>
          <textarea formControlName="description" rows="3" placeholder="Description détaillée..."></textarea>
        </div>
        <div class="field-row">
          <div class="field">
            <label>Date de début *</label>
            <input type="date" formControlName="startDate"/>
          </div>
          <div class="field">
            <label>Date de fin</label>
            <input type="date" formControlName="finDate"/>
          </div>
        </div>
        <div class="field-row">
          <div class="field">
            <label>Statut</label>
            <select formControlName="status">
              <option value="Actif">Actif</option>
              <option value="Revue">En revue</option>
              <option value="EnAttente">En attente</option>
              <option value="Livre">Livré</option>
            </select>
          </div>
          <div class="field">
            <label>Priorité</label>
            <select formControlName="priorite">
              <option value="Haute">Haute</option>
              <option value="Moyenne">Moyenne</option>
              <option value="Faible">Faible</option>
            </select>
          </div>
        </div>

        @if (formError()) {
          <div class="form-err">⚠ {{ formError() }}</div>
        }
        <div class="modal-actions">
          <button type="button" class="btn-cancel" (click)="closeModal()">Annuler</button>
          <button type="submit" class="btn-save" [disabled]="saving()">
            {{ saving() ? 'Enregistrement...' : 'Enregistrer' }}
          </button>
        </div>
      </form>
    </div>
  </div>
}

<!-- TASKS MODAL -->
@if (showTasksModal()) {
  <div class="modal-overlay" (click)="closeTasksModal()">
    <div class="modal tasks-modal" (click)="$event.stopPropagation()">
      <div class="modal-header">
        <h3>Tâches du projet: {{ selectedProject()?.nom }}</h3>
        <button class="modal-close" (click)="closeTasksModal()">✕</button>
      </div>
      <div class="modal-body">
        <div class="task-form-mini">
          <h4>Nouvelle tâche</h4>
          <div class="field-row">
            <input type="text" [(ngModel)]="newTask.titre" placeholder="Titre de la tâche..."/>
            <select [(ngModel)]="newTask.priorite">
              <option value="Haute">Haute</option>
              <option value="Moyenne">Moyenne</option>
              <option value="Faible">Faible</option>
            </select>
          </div>
          <div class="field">
            <label>Assigner à</label>
            <select multiple [(ngModel)]="newTask.assignesIds" style="height:80px">
              @for (u of users(); track u.id) {
                <option [value]="u.id">{{ u.nom }} ({{ u.typeUtilisateur }})</option>
              }
            </select>
            <small>Maintenez Ctrl pour sélectionner plusieurs personnes</small>
          </div>
          <button class="btn-save" (click)="createTask()" [disabled]="!newTask.titre || savingTask()">
            {{ savingTask() ? 'Création...' : 'Ajouter la tâche' }}
          </button>
        </div>

        <div class="tasks-list-mini">
          <h4>Tâches existantes ({{ projectTasks().length }})</h4>
          @for (t of projectTasks(); track t.id) {
            <div class="task-item-mini">
              <div class="task-info-mini">
                <div class="task-titre-mini">{{ t.titre }}</div>
                <div class="task-meta-mini">
                  <span class="prio-mini" [class]="prioClass(t.priorite)">{{ t.priorite }}</span>
                  · 👤 {{ t.assignesNoms.join(', ') || 'Non assignée' }}
                </div>
              </div>
              <button class="icon-btn-sm del" (click)="deleteTask(t.id)">🗑️</button>
            </div>
          } @empty {
            <div class="empty-mini">Aucune tâche pour ce projet.</div>
          }
        </div>
      </div>
    </div>
  </div>
}
  `,
  styles: [`
    .page { color:#e2e8f5; }
    .page-header { display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:20px; }
    .page-title { font-size:22px; font-weight:800; letter-spacing:-0.5px; }
    .page-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 16px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; }
    .status-tabs { display:flex; gap:4px; margin-bottom:16px; background:#161b27; border:1px solid #1e2535; border-radius:10px; padding:4px; width:fit-content; }
    .stab { background:none; border:none; color:#8896b3; padding:6px 14px; border-radius:7px; font-size:12px; font-weight:600; cursor:pointer; font-family:inherit; transition:all 0.2s; }
    .stab.active { background:#1e2535; color:#e2e8f5; }
    .filters { margin-bottom:18px; }
    .search-input { display:flex; align-items:center; gap:8px; background:#161b27; border:1px solid #1e2535; border-radius:9px; padding:9px 14px; max-width:360px; }
    .search-input input { background:none; border:none; outline:none; color:#e2e8f5; font-size:13px; font-family:inherit; width:100%; }
    .search-input input::placeholder { color:#5a6a88; }
    .projects-grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(280px,1fr)); gap:16px; margin-bottom:20px; }
    .proj-sk { height:200px; background:#161b27; border-radius:12px; animation:pulse 1.4s ease-in-out infinite; }
    @keyframes pulse { 0%,100%{opacity:1}50%{opacity:0.4} }
    .proj-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:18px; display:flex; flex-direction:column; gap:12px; transition:transform 0.2s,box-shadow 0.2s; }
    .proj-card:hover { transform:translateY(-2px); box-shadow:0 8px 28px rgba(0,0,0,0.3); }
    .proj-card-top { display:flex; align-items:center; justify-content:space-between; }
    .proj-card-header { display:flex; align-items:center; gap:8px; }
    .proj-status-dot { width:8px; height:8px; border-radius:50%; }
    .dot-actif { background:#43e97b; box-shadow:0 0 6px #43e97b; }
    .dot-revue { background:#6c63ff; }
    .dot-attente { background:#f7971e; }
    .dot-livre,.dot-termine { background:#0dcaf0; }
    .proj-badge { font-size:11px; padding:2px 8px; border-radius:10px; font-weight:600; }
    .badge-actif { background:rgba(67,233,123,0.12); color:#43e97b; }
    .badge-revue { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .badge-attente { background:rgba(247,151,30,0.15); color:#f7971e; }
    .badge-livre,.badge-termine { background:rgba(13,202,240,0.12); color:#0dcaf0; }
    .proj-menu { color:#5a6a88; cursor:pointer; font-size:18px; padding:2px 6px; border-radius:5px; }
    .proj-menu:hover { background:#1e2535; color:#e2e8f5; }
    .proj-title { font-size:15px; font-weight:700; color:#e2e8f5; }
    .proj-desc { font-size:12px; color:#8896b3; line-height:1.5; display:-webkit-box; -webkit-line-clamp:2; -webkit-box-orient:vertical; overflow:hidden; }
    .proj-card-meta { display:flex; flex-wrap:wrap; gap:10px; }
    .meta-item { display:flex; align-items:center; gap:5px; font-size:11px; color:#8896b3; }
    .proj-card-footer { display:flex; align-items:center; gap:8px; flex-wrap:wrap; }
    .prio { padding:2px 8px; border-radius:10px; font-size:11px; font-weight:600; }
    .prio-haute { background:rgba(246,78,96,0.12); color:#f64e60; }
    .prio-moyenne { background:rgba(247,151,30,0.12); color:#f7971e; }
    .prio-faible { background:rgba(67,233,123,0.1); color:#43e97b; }
    .proj-deadline { font-size:11px; color:#8896b3; }
    .proj-deadline.overdue { color:#f64e60; }
    .proj-actions { margin-left:auto; display:flex; gap:6px; }
    .icon-btn-sm { background:none; border:1px solid #2a3347; border-radius:6px; width:26px; height:26px; cursor:pointer; font-size:12px; }
    .icon-btn-sm:hover { background:#252d3d; }
    .empty-state { text-align:center; padding:50px 20px; color:#5a6a88; }
    .empty-icon { font-size:40px; margin-bottom:12px; }
    .pag-row { display:flex; align-items:center; gap:12px; justify-content:center; }
    .pag-row button { background:#161b27; border:1px solid #1e2535; color:#8896b3; padding:6px 14px; border-radius:8px; font-size:12px; cursor:pointer; font-family:inherit; }
    .pag-row button:hover:not([disabled]) { background:#1e2535; color:#e2e8f5; }
    .pag-row button[disabled] { opacity:0.4; cursor:not-allowed; }
    .pag-row span { font-size:13px; color:#8896b3; }

    .modal-overlay { position:fixed; inset:0; background:rgba(0,0,0,0.6); display:flex; align-items:center; justify-content:center; z-index:200; backdrop-filter:blur(4px); }
    .modal { background:#161b27; border:1px solid #2a3347; border-radius:14px; width:540px; max-width:95vw; box-shadow:0 24px 60px rgba(0,0,0,0.5); animation:slideUp 0.2s ease; }
    @keyframes slideUp { from{opacity:0;transform:translateY(16px)}to{opacity:1;transform:translateY(0)} }
    .modal-header { display:flex; align-items:center; justify-content:space-between; padding:18px 22px; border-bottom:1px solid #1e2535; }
    .modal-header h3 { font-size:16px; font-weight:700; color:#e2e8f5; }
    .modal-close { background:none; border:1px solid #2a3347; color:#8896b3; border-radius:7px; width:30px; height:30px; cursor:pointer; font-size:14px; }
    .modal-body { padding:22px; display:flex; flex-direction:column; gap:14px; }
    .field-row { display:grid; grid-template-columns:1fr 1fr; gap:14px; }
    .field { display:flex; flex-direction:column; gap:6px; }
    .field label { font-size:12px; font-weight:600; color:#8896b3; }
    .field input, .field select, .field textarea { background:#1e2535; border:1px solid #2a3347; border-radius:9px; padding:10px 12px; color:#e2e8f5; font-size:13px; font-family:inherit; outline:none; resize:vertical; }
    .field input:focus, .field select:focus, .field textarea:focus { border-color:#6c63ff; }
    .field input::placeholder, .field textarea::placeholder { color:#5a6a88; }
    .form-err { background:rgba(246,78,96,0.1); border:1px solid rgba(246,78,96,0.25); color:#f64e60; padding:10px 14px; border-radius:8px; font-size:13px; }
    .modal-actions { display:flex; justify-content:flex-end; gap:10px; }
    .btn-cancel { background:#1e2535; border:1px solid #2a3347; color:#8896b3; padding:9px 18px; border-radius:9px; font-size:13px; cursor:pointer; font-family:inherit; }
    .btn-save { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 22px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; }
    .btn-save:disabled { opacity:0.6; cursor:not-allowed; }

    .empty-mini { text-align:center; padding:20px; color:#5a6a88; font-size:13px; }
    .tasks-modal { width:600px; }
    .task-form-mini { background:rgba(255,255,255,0.03); border:1px solid #2a3347; border-radius:10px; padding:16px; margin-bottom:20px; display:flex; flex-direction:column; gap:12px; }
    .task-form-mini h4 { margin:0; font-size:14px; color:#8b84ff; }
    .tasks-list-mini { display:flex; flex-direction:column; gap:8px; max-height:300px; overflow-y:auto; }
    .tasks-list-mini h4 { margin:0 0 8px 0; font-size:14px; color:#e2e8f5; }
    .task-item-mini { display:flex; align-items:center; justify-content:space-between; background:#0f1117; border:1px solid #1e2535; border-radius:8px; padding:10px 14px; }
    .task-titre-mini { font-size:13px; font-weight:600; }
    .task-meta-mini { font-size:11px; color:#5a6a88; margin-top:2px; }
    .prio-mini { font-size:10px; font-weight:700; text-transform:uppercase; }
  `]
})
export class ProjectsComponent implements OnInit {
  projects = signal<Projet[]>([]);
  loading = signal(true);
  total = signal(0);
  page = signal(1);
  pageSize = 9;
  totalPages = signal(1);
  showModal = signal(false);
  editMode = signal(false);
  saving = signal(false);
  formError = signal('');
  search = '';
  statusFilter = '';
  editId = '';

  showTasksModal = signal(false);
  selectedProject = signal<Projet | null>(null);
  projectTasks = signal<Tache[]>([]);
  users = signal<Utilisateur[]>([]);
  savingTask = signal(false);

  newTask = {
    titre: '',
    priorite: 'Moyenne',
    assignesIds: [] as string[]
  };

  statuses = [
    { val: '', label: 'Tous' },
    { val: 'Actif', label: '● Actif' },
    { val: 'Revue', label: '◐ Revue' },
    { val: 'EnAttente', label: '⏸ En attente' },
    { val: 'Livre', label: '✓ Livré' }
  ];

  form = this.fb.group({
    nom: ['', Validators.required],
    description: [''],
    startDate: ['', Validators.required],
    finDate: [''],
    status: ['Actif'],
    priorite: ['Moyenne']
  });

  constructor(private api: ApiService, private auth: AuthService, private fb: FormBuilder) {}

  ngOnInit() { 
    this.loadAll(); 
    this.api.getUsers(1, 100).subscribe(r => this.users.set(r.items));
  }

  loadAll() {
    this.loading.set(true);
    this.api.getProjets(this.page(), this.pageSize, this.search, this.statusFilter).subscribe(r => {
      this.projects.set(r.items);
      this.total.set(r.totalCount);
      this.totalPages.set(r.totalPages);
      this.loading.set(false);
    });
  }

  onSearch() { this.page.set(1); this.loadAll(); }
  setStatus(s: string) { this.statusFilter = s; this.page.set(1); this.loadAll(); }
  goPage(p: number) { this.page.set(p); this.loadAll(); }
  toggleMenu(_: string) {}

  statusDot(s: string) { return 'proj-status-dot dot-' + s.toLowerCase(); }
  statusClass(s: string) {
    const map: Record<string,string> = { Actif:'badge-actif', Revue:'badge-revue', EnAttente:'badge-attente', Livre:'badge-livre' };
    return map[s] ?? 'badge-revue';
  }
  prioClass(p: string) { return { Haute:'prio-haute', Moyenne:'prio-moyenne', Faible:'prio-faible' }[p] ?? 'prio-moyenne'; }
  isOverdue(d: string) { return new Date(d) < new Date(); }

  openModal() {
    this.editMode.set(false); this.editId = ''; this.formError.set('');
    this.form.reset({ status: 'Actif', priorite: 'Moyenne' }); this.showModal.set(true);
  }
  openEdit(p: Projet) {
    this.editMode.set(true); this.editId = p.id; this.formError.set('');
    this.form.patchValue({ nom: p.nom, description: p.description ?? '', status: p.status, priorite: p.priorite,
      startDate: p.startDate?.split('T')[0], finDate: p.finDate?.split('T')[0] ?? '' });
    this.showModal.set(true);
  }
  closeModal() { this.showModal.set(false); }

  submitForm() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true); this.formError.set('');
    const v = this.form.value;
    const userId = this.auth.currentUser()!.userId;

    const obs = this.editMode()
      ? this.api.updateProjet(this.editId, { nom: v.nom, description: v.description, finDate: v.finDate, status: v.status, priorite: v.priorite, actif: true })
      : this.api.createProjet({ nom: v.nom!, description: v.description ?? undefined, startDate: v.startDate!, finDate: v.finDate ?? undefined, status: v.status!, priorite: v.priorite!, utilisateurId: userId });

    obs.subscribe({
      next: () => { this.saving.set(false); this.closeModal(); this.loadAll(); },
      error: (err) => { this.saving.set(false); this.formError.set(err.error?.message ?? 'Erreur serveur'); }
    });
  }

  deleteProjet(id: string) {
    if (!confirm('Archiver ce projet ?')) return;
    this.api.deleteProjet(id).subscribe(() => this.loadAll());
  }

  openTasks(p: Projet) {
    this.selectedProject.set(p);
    this.loadProjectTasks(p.id);
    this.showTasksModal.set(true);
  }

  closeTasksModal() { this.showTasksModal.set(false); }

  loadProjectTasks(projectId: string) {
    this.api.getTaches(1, 100, projectId).subscribe(r => this.projectTasks.set(r.items));
  }

  createTask() {
    if (!this.selectedProject()) return;
    this.savingTask.set(true);
    const req = {
      projetId: this.selectedProject()!.id,
      titre: this.newTask.titre,
      statut: 'EnCours',
      priorite: this.newTask.priorite,
      assignesIds: this.newTask.assignesIds
    };
    this.api.createTache(req as any).subscribe(() => {
      this.savingTask.set(false);
      this.newTask = { titre: '', priorite: 'Moyenne', assignesIds: [] };
      this.loadProjectTasks(this.selectedProject()!.id);
      this.loadAll(); 
    });
  }

  deleteTask(id: string) {
    if (!confirm('Supprimer cette tâche ?')) return;
    this.api.deleteTache(id).subscribe(() => this.loadProjectTasks(this.selectedProject()!.id));
  }
}
