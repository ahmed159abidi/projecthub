import { Component, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { UserStats, Tache, Projet } from '../../../core/models/models';

@Component({
  selector: 'app-user-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="dashboard">
  <div class="welcome-banner">
    <div class="welcome-left">
      <div class="welcome-avatar">{{ initials() }}</div>
      <div>
        <h1 class="welcome-title">Bonjour, {{ firstName() }} 👋</h1>
        <p class="welcome-sub">{{ today | date:'EEEE d MMMM yyyy' }} · Voici un résumé de votre activité</p>
      </div>
    </div>
    <div class="welcome-actions">
      @if (auth.isAdmin()) {
        <a routerLink="/admin/dashboard" class="btn-secondary">Administration</a>
      }
      <a routerLink="/user/tasks" class="btn-primary">Voir mes tâches →</a>
    </div>
  </div>

  @if (stats()) {
    <div class="stats-grid">
      <div class="stat-card c-purple">
        <div class="stat-top"><span class="sico">📁</span><span class="strend up">+2</span></div>
        <div class="sval">{{ stats()!.mesProjets }}</div>
        <div class="slbl">Mes Projets</div>
      </div>
      <div class="stat-card c-pink">
        <div class="stat-top"><span class="sico">📋</span></div>
        <div class="sval">{{ stats()!.mesTaches }}</div>
        <div class="slbl">Tâches assignées</div>
      </div>
      <div class="stat-card c-green">
        <div class="stat-top"><span class="sico">✅</span></div>
        <div class="sval">{{ stats()!.tachesTerminees }}</div>
        <div class="slbl">Tâches terminées</div>
      </div>
      <div class="stat-card c-orange">
        <div class="stat-top"><span class="sico">⏱</span></div>
        <div class="sval">{{ stats()!.heures | number:'1.0-1' }}h</div>
        <div class="slbl">Heures pointées</div>
      </div>
    </div>
  }

  <div class="two-col">
    <!-- Tasks -->
    <div class="card">
      <div class="card-header">
        <div class="card-title">Mes tâches prioritaires</div>
        <a routerLink="/user/tasks" class="card-link">Voir tout →</a>
      </div>
      <div class="task-list">
        @for (t of tasks(); track t.id) {
          <div class="task-row">
            <div class="task-check" [class.done]="t.statut==='Termine'" (click)="toggleTask(t)">
              @if (t.statut==='Termine') { ✓ }
            </div>
            <div class="task-info">
              <div class="task-title" [class.done-text]="t.statut==='Termine'">{{ t.titre }}</div>
              <div class="task-meta">{{ t.projetNom }}</div>
            </div>
            <span class="prio" [class]="prioClass(t.priorite)">{{ t.priorite }}</span>
          </div>
        }
        @empty {
          <div class="empty-msg">🎉 Toutes vos tâches sont terminées !</div>
        }
      </div>
    </div>

    <!-- Projects -->
    <div class="card">
      <div class="card-header">
        <div class="card-title">Mes projets récents</div>
        <a routerLink="/user/projects" class="card-link">Voir tout →</a>
      </div>
      <div class="proj-list">
        @for (p of projects(); track p.id) {
          <div class="proj-row">
            <div class="proj-dot" [class]="statusDot(p.status)"></div>
            <div class="proj-info">
              <div class="proj-name">{{ p.nom }}</div>
              <div class="proj-meta">{{ p.tachesCount }} tâches · {{ p.membresCount }} membres</div>
            </div>
            <span class="proj-badge" [class]="statusClass(p.status)">{{ p.status }}</span>
          </div>
        }
        @empty {
          <div class="empty-msg">Aucun projet assigné.</div>
        }
      </div>
    </div>
  </div>
</div>
  `,
  styles: [`
    .dashboard { color:#e2e8f5; }
    .welcome-banner { display:flex; align-items:center; justify-content:space-between; background:linear-gradient(135deg,#161b27,#1a1f35); border:1px solid #1e2535; border-radius:14px; padding:22px 26px; margin-bottom:22px; }
    .welcome-left { display:flex; align-items:center; gap:14px; }
    .welcome-avatar { width:48px; height:48px; border-radius:50%; background:linear-gradient(135deg,#43e97b,#38f9d7); display:flex; align-items:center; justify-content:center; font-weight:800; font-size:16px; color:#0a2e1a; }
    .welcome-title { font-size:20px; font-weight:800; letter-spacing:-0.5px; }
    .welcome-sub { font-size:12px; color:#8896b3; margin-top:3px; }
    .welcome-actions { display:flex; gap:10px; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:9px 16px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; text-decoration:none; }
    .btn-secondary { background:rgba(255,255,255,0.05); color:#e2e8f5; border:1px solid #1e2535; padding:9px 16px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; text-decoration:none; }
    .btn-secondary:hover { background:rgba(255,255,255,0.08); }
    .stats-grid { display:grid; grid-template-columns:repeat(4,1fr); gap:16px; margin-bottom:22px; }
    .stat-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:18px; position:relative; overflow:hidden; }
    .stat-card::before { content:''; position:absolute; top:0; left:0; right:0; height:3px; }
    .c-purple::before { background:linear-gradient(90deg,#6c63ff,#8b84ff); }
    .c-pink::before { background:linear-gradient(90deg,#ff6584,#ff9a9e); }
    .c-green::before { background:linear-gradient(90deg,#43e97b,#38f9d7); }
    .c-orange::before { background:linear-gradient(90deg,#f7971e,#ffd200); }
    .stat-top { display:flex; align-items:center; justify-content:space-between; margin-bottom:12px; }
    .sico { font-size:22px; }
    .strend { font-size:11px; font-weight:700; padding:2px 7px; border-radius:10px; }
    .strend.up { background:rgba(67,233,123,0.12); color:#43e97b; }
    .sval { font-size:28px; font-weight:800; letter-spacing:-1px; margin-bottom:2px; }
    .slbl { font-size:12px; color:#8896b3; font-weight:500; }
    .two-col { display:grid; grid-template-columns:1fr 1fr; gap:16px; }
    .card { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    .card-header { display:flex; align-items:center; justify-content:space-between; padding:16px 18px; border-bottom:1px solid #1e2535; }
    .card-title { font-weight:700; font-size:14px; color:#e2e8f5; }
    .card-link { font-size:12px; color:#6c63ff; text-decoration:none; font-weight:600; }
    .task-list,.proj-list { padding:4px 0; }
    .task-row { display:flex; align-items:center; gap:10px; padding:11px 18px; border-bottom:1px solid #1e2535; }
    .task-row:last-child { border-bottom:none; }
    .task-check { width:18px; height:18px; border-radius:5px; border:2px solid #2a3347; display:flex; align-items:center; justify-content:center; font-size:10px; cursor:pointer; flex-shrink:0; transition:all 0.2s; }
    .task-check.done { background:#6c63ff; border-color:#6c63ff; color:#fff; }
    .task-info { flex:1; }
    .task-title { font-size:13px; font-weight:500; color:#e2e8f5; }
    .task-title.done-text { text-decoration:line-through; color:#5a6a88; }
    .task-meta { font-size:11px; color:#5a6a88; margin-top:1px; }
    .prio { font-size:10px; padding:2px 7px; border-radius:10px; font-weight:600; }
    .prio-haute { background:rgba(246,78,96,0.12); color:#f64e60; }
    .prio-moyenne { background:rgba(247,151,30,0.12); color:#f7971e; }
    .prio-faible { background:rgba(67,233,123,0.1); color:#43e97b; }
    .proj-row { display:flex; align-items:center; gap:10px; padding:11px 18px; border-bottom:1px solid #1e2535; }
    .proj-row:last-child { border-bottom:none; }
    .proj-dot { width:8px; height:8px; border-radius:50%; flex-shrink:0; }
    .dot-actif { background:#43e97b; }
    .dot-revue { background:#6c63ff; }
    .dot-attente { background:#f7971e; }
    .dot-livre { background:#0dcaf0; }
    .proj-info { flex:1; }
    .proj-name { font-size:13px; font-weight:600; color:#e2e8f5; }
    .proj-meta { font-size:11px; color:#5a6a88; margin-top:1px; }
    .proj-badge { font-size:11px; padding:2px 8px; border-radius:10px; font-weight:600; }
    .badge-actif { background:rgba(67,233,123,0.12); color:#43e97b; }
    .badge-revue { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .badge-attente { background:rgba(247,151,30,0.15); color:#f7971e; }
    .badge-livre { background:rgba(13,202,240,0.12); color:#0dcaf0; }
    .empty-msg { text-align:center; padding:24px; color:#5a6a88; font-size:13px; }
    @media (max-width:768px) { .stats-grid,.two-col { grid-template-columns:1fr 1fr; } }
  `]
})
export class UserDashboardComponent implements OnInit {
  stats = signal<UserStats | null>(null);
  tasks = signal<Tache[]>([]);
  projects = signal<Projet[]>([]);
  today = new Date();

  constructor(public auth: AuthService, private api: ApiService) {}

  ngOnInit() {
    this.api.getUserStats().subscribe(s => this.stats.set(s));
    this.api.getTaches(1, 6, '', '').subscribe(r => this.tasks.set(r.items));
    this.api.getProjets(1, 5).subscribe(r => this.projects.set(r.items));
  }

  firstName() {
    const user = this.auth.currentUser();
    return user?.nom ? user.nom.split(' ')[0] : 'Utilisateur';
  }

  initials() {
    const user = this.auth.currentUser();
    if (!user?.nom) return 'US';
    return user.nom.split(' ').map(n => n[0]).join('').toUpperCase().slice(0, 2);
  }
  prioClass(p: string) { return { Haute:'prio-haute', Moyenne:'prio-moyenne', Faible:'prio-faible' }[p] ?? 'prio-moyenne'; }
  statusDot(s: string) { return 'proj-dot dot-' + s.toLowerCase(); }
  statusClass(s: string) {
    return { Actif:'badge-actif', Revue:'badge-revue', EnAttente:'badge-attente', Livre:'badge-livre' }[s] ?? 'badge-revue';
  }
  toggleTask(t: Tache) {
    const newStatut = t.statut === 'Termine' ? 'EnCours' : 'Termine';
    this.api.updateTache(t.id, { ...t, statut: newStatut } as any).subscribe(() => {
      this.tasks.update(list => list.map(x => x.id === t.id ? { ...x, statut: newStatut } : x));
    });
  }
}
