// ═══════════════════════════════════════════════════════════════════════════
//  USER PROJECTS & TASKS (src/app/features/user/projects/user-projects.component.ts)
// ═══════════════════════════════════════════════════════════════════════════
import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { Projet, Tache } from '../../../core/models/models';

@Component({
  selector: 'app-user-projects',
  standalone: true,
  imports: [CommonModule],
  template: `
<div class="page">
  <div class="page-header">
    <h1 class="page-title">Mes Projets</h1>
    <p class="page-sub">{{ total() }} projets assignés</p>
  </div>

  <div class="projects-grid">
    @if (loading()) {
      @for (i of [1,2,3]; track i) { <div class="sk-card"></div> }
    } @else {
      @for (p of projects(); track p.id) {
        <div class="proj-card">
          <div class="proj-top">
            <span class="proj-status" [class]="statusClass(p.status)">{{ p.status }}</span>
            <span class="prio" [class]="prioClass(p.priorite)">{{ p.priorite }}</span>
          </div>
          <h3 class="proj-name">{{ p.nom }}</h3>
          <p class="proj-desc">{{ p.description ?? 'Aucune description.' }}</p>
          <div class="proj-meta-row">
            <span>✅ {{ p.tachesCount }} tâches</span>
            <span>👥 {{ p.membresCount }} membres</span>
            @if (p.finDate) { <span [class.red]="isOverdue(p.finDate)">📅 {{ p.finDate | date:'dd MMM' }}</span> }
          </div>
          <div class="proj-footer">
            <span>Chef: {{ p.chefProjetNom ?? 'N/A' }}</span>
            <span>Depuis {{ p.startDate | date:'MMM yyyy' }}</span>
          </div>
        </div>
      }
      @empty { <div class="empty" style="grid-column:1/-1">Aucun projet assigné pour l'instant.</div> }
    }
  </div>
</div>
  `,
  styles: [`
    .page { color:#e2e8f5; padding: 24px; }
    .page-header { margin-bottom:22px; }
    .page-title { font-size:22px; font-weight:800; letter-spacing:-0.5px; }
    .page-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .sk-card { height:200px; background:#161b27; border-radius:12px; animation:pulse 1.4s ease infinite; }
    @keyframes pulse { 0%,100%{opacity:1}50%{opacity:0.4} }
    .projects-grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(280px,1fr)); gap:16px; }
    .proj-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:18px; display:flex; flex-direction:column; gap:10px; transition:transform 0.2s; }
    .proj-card:hover { transform:translateY(-2px); }
    .proj-top { display:flex; gap:8px; }
    .proj-status,.prio { font-size:11px; padding:2px 8px; border-radius:10px; font-weight:600; }
    .badge-actif { background:rgba(67,233,123,0.12); color:#43e97b; }
    .badge-revue { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .badge-attente { background:rgba(247,151,30,0.15); color:#f7971e; }
    .badge-livre { background:rgba(13,202,240,0.12); color:#0dcaf0; }
    .prio-haute { background:rgba(246,78,96,0.12); color:#f64e60; }
    .prio-moyenne { background:rgba(247,151,30,0.12); color:#f7971e; }
    .prio-faible { background:rgba(67,233,123,0.1); color:#43e97b; }
    .proj-name { font-size:15px; font-weight:700; color:#e2e8f5; }
    .proj-desc { font-size:12px; color:#8896b3; line-height:1.5; }
    .proj-meta-row { display:flex; flex-wrap:wrap; gap:10px; font-size:11px; color:#8896b3; }
    .red { color:#f64e60; }
    .proj-footer { display:flex; justify-content:space-between; font-size:11px; color:#5a6a88; border-top:1px solid #1e2535; padding-top:10px; }
    .empty { text-align:center; padding:40px; color:#5a6a88; }
  `]
})
export class UserProjectsComponent implements OnInit {
  projects = signal<Projet[]>([]);
  loading = signal(true);
  total = signal(0);
  constructor(private api: ApiService) {}
  ngOnInit() {
    this.api.getProjets(1, 20).subscribe(r => {
      this.projects.set(r.items); this.total.set(r.totalCount); this.loading.set(false);
    });
  }
  statusClass(s: string) { return { Actif:'badge-actif', Revue:'badge-revue', EnAttente:'badge-attente', Livre:'badge-livre' }[s] ?? ''; }
  prioClass(p: string) { return { Haute:'prio-haute', Moyenne:'prio-moyenne', Faible:'prio-faible' }[p] ?? ''; }
  isOverdue(d: string) { return new Date(d) < new Date(); }
}

@Component({
  selector: 'app-user-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
<div class="page">
  <div class="page-header">
    <h1 class="page-title">Mes Tâches</h1>
    <p class="page-sub">{{ total() }} tâches assignées</p>
  </div>

  <div class="filter-row">
    @for (s of statuses; track s.val) {
      <button class="ftab" [class.active]="statusFilter===s.val" (click)="setFilter(s.val)">{{ s.label }}</button>
    }
  </div>

  <div class="tasks-list">
    @if (loading()) {
      @for (i of [1,2,3,4]; track i) { <div class="sk-row"></div> }
    } @else {
      @for (t of tasks(); track t.id) {
        <div class="task-card" [class.done-card]="t.statut==='Termine'">
          <div class="task-left">
            <div class="check" [class.done]="t.statut==='Termine'" (click)="toggleTask(t)">
              @if (t.statut==='Termine') { ✓ }
            </div>
            <div class="task-info">
              <div class="task-title" [class.done-text]="t.statut==='Termine'">{{ t.titre }}</div>
              <div class="task-meta">
                📁 {{ t.projetNom ?? 'Projet inconnu' }}
                @if (t.dateLimite) { · 📅 {{ t.dateLimite | date:'dd MMM' }} }
                @if (t.assignesNoms.length) { · 👤 {{ t.assignesNoms.join(', ') }} }
              </div>
            </div>
          </div>
          <div class="task-right">
            <span class="prio" [class]="prioClass(t.priorite)">{{ t.priorite }}</span>
            <span class="status-badge" [class]="statusClass(t.statut)">{{ t.statut }}</span>
          </div>
        </div>
      }
      @empty { <div class="empty">✅ Aucune tâche trouvée pour ce filtre.</div> }
    }
  </div>
</div>
  `,
  styles: [`
    .page { color:#e2e8f5; padding: 24px; }
    .page-header { margin-bottom:20px; }
    .page-title { font-size:22px; font-weight:800; letter-spacing:-0.5px; }
    .page-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .filter-row { display:flex; gap:4px; margin-bottom:18px; flex-wrap:wrap; }
    .ftab { background:#161b27; border:1px solid #1e2535; color:#8896b3; padding:6px 14px; border-radius:8px; font-size:12px; font-weight:600; cursor:pointer; font-family:inherit; transition:all 0.2s; }
    .ftab:hover { background:#1e2535; color:#e2e8f5; }
    .ftab.active { background:#6c63ff; border-color:#6c63ff; color:#fff; }
    .tasks-list { display:flex; flex-direction:column; gap:8px; }
    .sk-row { height:62px; background:#161b27; border-radius:10px; animation:pulse 1.4s ease infinite; }
    @keyframes pulse { 0%,100%{opacity:1}50%{opacity:0.4} }
    .task-card { display:flex; align-items:center; justify-content:space-between; background:#161b27; border:1px solid #1e2535; border-radius:11px; padding:14px 18px; transition:all 0.2s; }
    .task-card:hover { border-color:#2a3347; }
    .task-card.done-card { opacity:0.6; }
    .task-left { display:flex; align-items:center; gap:12px; flex:1; }
    .check { width:20px; height:20px; border-radius:5px; border:2px solid #2a3347; display:flex; align-items:center; justify-content:center; font-size:11px; cursor:pointer; flex-shrink:0; transition:all 0.2s; }
    .check.done { background:#6c63ff; border-color:#6c63ff; color:#fff; }
    .task-info { flex:1; }
    .task-title { font-size:13px; font-weight:600; color:#e2e8f5; }
    .task-title.done-text { text-decoration:line-through; color:#5a6a88; }
    .task-meta { font-size:11px; color:#5a6a88; margin-top:3px; }
    .task-right { display:flex; align-items:center; gap:8px; }
    .prio { font-size:10px; padding:2px 7px; border-radius:10px; font-weight:600; }
    .prio-haute { background:rgba(246,78,96,0.12); color:#f64e60; }
    .prio-moyenne { background:rgba(247,151,30,0.12); color:#f7971e; }
    .prio-faible { background:rgba(67,233,123,0.1); color:#43e97b; }
    .status-badge { font-size:10px; padding:2px 7px; border-radius:10px; font-weight:600; }
    .s-encours { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .s-termine { background:rgba(67,233,123,0.12); color:#43e97b; }
    .s-revue { background:rgba(247,151,30,0.12); color:#f7971e; }
    .empty { text-align:center; padding:40px; color:#5a6a88; font-size:13px; }
  `]
})
export class UserTasksComponent implements OnInit {
  tasks = signal<Tache[]>([]);
  loading = signal(true);
  total = signal(0);
  statusFilter = '';
  statuses = [
    { val:'', label:'Toutes' }, { val:'EnCours', label:'En cours' },
    { val:'Revue', label:'En revue' }, { val:'Termine', label:'Terminées' }
  ];
  constructor(private api: ApiService) {}
  ngOnInit() { this.load(); }
  load() {
    this.loading.set(true);
    this.api.getTaches(1, 50, '', this.statusFilter).subscribe(r => {
      this.tasks.set(r.items); this.total.set(r.totalCount); this.loading.set(false);
    });
  }
  setFilter(s: string) { this.statusFilter = s; this.load(); }
  prioClass(p: string) { return { Haute:'prio-haute', Moyenne:'prio-moyenne', Faible:'prio-faible' }[p] ?? ''; }
  statusClass(s: string) { return { EnCours:'s-encours', Termine:'s-termine', Revue:'s-revue' }[s] ?? ''; }
  toggleTask(t: Tache) {
    const newStatut = t.statut === 'Termine' ? 'EnCours' : 'Termine';
    this.api.updateTache(t.id, { ...t, statut: newStatut } as any).subscribe(() => {
      this.tasks.update(list => list.map(x => x.id === t.id ? { ...x, statut: newStatut } : x));
    });
  }
}
