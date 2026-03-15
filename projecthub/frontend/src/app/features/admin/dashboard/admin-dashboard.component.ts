import { Component, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../../core/services/api.service';
import { DashboardStats } from '../../../core/models/models';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="dashboard">
  <div class="page-header">
    <div>
      <h1 class="page-title">Tableau de bord</h1>
      <p class="page-sub">Vue d'ensemble de votre espace de travail</p>
    </div>
    <button class="btn-primary">+ Nouveau projet</button>
  </div>

  @if (loading()) {
    <div class="loading-grid">
      @for (i of [1,2,3,4]; track i) { <div class="skeleton-card"></div> }
    </div>
  } @else if (stats()) {
    <!-- STAT CARDS -->
    <div class="stats-grid">
      <div class="stat-card c-purple">
        <div class="stat-header">
          <div class="stat-icon">📁</div>
          <div class="stat-trend up">↑ 12%</div>
        </div>
        <div class="stat-value">{{ stats()!.totalProjets }}</div>
        <div class="stat-label">Total Projets</div>
        <div class="stat-sub">{{ stats()!.projetsActifs }} actifs</div>
      </div>
      <div class="stat-card c-pink">
        <div class="stat-header">
          <div class="stat-icon">✅</div>
          <div class="stat-trend up">↑ 8%</div>
        </div>
        <div class="stat-value">{{ stats()!.totalTaches }}</div>
        <div class="stat-label">Total Tâches</div>
        <div class="stat-sub">{{ stats()!.tachesEnCours }} en cours</div>
      </div>
      <div class="stat-card c-green">
        <div class="stat-header">
          <div class="stat-icon">👥</div>
          <div class="stat-trend up">↑ 5%</div>
        </div>
        <div class="stat-value">{{ stats()!.totalUtilisateurs }}</div>
        <div class="stat-label">Utilisateurs</div>
        <div class="stat-sub">{{ stats()!.utilisateursActifs }} actifs</div>
      </div>
      <div class="stat-card c-orange">
        <div class="stat-header">
          <div class="stat-icon">⏱</div>
          <div class="stat-trend down">↓ 3%</div>
        </div>
        <div class="stat-value">{{ stats()!.totalHeuresPointees | number:'1.0-0' }}h</div>
        <div class="stat-label">Heures pointées</div>
        <div class="stat-sub">Ce mois-ci</div>
      </div>
    </div>

    <!-- RECENT PROJECTS TABLE -->
    <div class="card">
      <div class="card-header">
        <div>
          <div class="card-title">Projets récents</div>
          <div class="card-sub">{{ stats()!.recentProjets.length }} derniers projets</div>
        </div>
        <div class="header-tabs">
          <button class="tab active">Tous</button>
          <button class="tab">Actifs</button>
          <button class="tab">Terminés</button>
        </div>
      </div>
      <div class="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Projet</th>
              <th>Chef de projet</th>
              <th>Statut</th>
              <th>Priorité</th>
              <th>Tâches</th>
              <th>Membres</th>
              <th>Date début</th>
            </tr>
          </thead>
          <tbody>
            @for (p of stats()!.recentProjets; track p.id) {
              <tr>
                <td>
                  <div class="proj-name">{{ p.nom }}</div>
                  <div class="proj-desc">{{ p.description ?? 'Aucune description' }}</div>
                </td>
                <td>
                  <div class="chef-wrap">
                    <div class="avatar-xs">{{ p.chefProjetNom?.[0] ?? '?' }}</div>
                    <span>{{ p.chefProjetNom ?? 'N/A' }}</span>
                  </div>
                </td>
                <td><span class="badge" [class]="statusClass(p.status)">{{ p.status }}</span></td>
                <td><span class="prio" [class]="prioClass(p.priorite)">{{ p.priorite }}</span></td>
                <td>{{ p.tachesCount }}</td>
                <td>{{ p.membresCount }}</td>
                <td class="date-cell">{{ p.startDate | date:'dd MMM yyyy' }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>

    <!-- PRIORITY TASKS -->
    <div class="card" style="margin-top:18px">
      <div class="card-header">
        <div>
          <div class="card-title">Tâches prioritaires</div>
          <div class="card-sub">Tâches haute priorité non terminées</div>
        </div>
      </div>
      <div class="task-list">
        @for (t of stats()!.tachesPrioritaires; track t.id) {
          <div class="task-row">
            <div class="task-info">
              <div class="task-title">{{ t.titre }}</div>
              <div class="task-meta">{{ t.projetNom }} · Assigné à : {{ t.assignesNoms.join(', ') || 'Non assigné' }}</div>
            </div>
            <div class="task-right">
              <span class="badge" [class]="statusClass(t.statut)">{{ t.statut }}</span>
              <span class="prio" [class]="prioClass(t.priorite)">{{ t.priorite }}</span>
              @if (t.dateLimite) {
                <span class="deadline" [class.overdue]="isOverdue(t.dateLimite)">
                  📅 {{ t.dateLimite | date:'dd MMM' }}
                </span>
              }
            </div>
          </div>
        }
        @empty { <div class="empty-state">🎉 Aucune tâche haute priorité en attente !</div> }
      </div>
    </div>
  }
</div>
  `,
  styles: [`
    .dashboard { color:#e2e8f5; }
    .page-header { display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:26px; }
    .page-title { font-size:24px; font-weight:800; letter-spacing:-0.5px; color:#e2e8f5; }
    .page-sub { font-size:13px; color:#8896b3; margin-top:3px; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:10px 18px; border-radius:9px; font-size:13px; font-weight:700; cursor:pointer; font-family:inherit; transition:all 0.2s; }
    .btn-primary:hover { transform:translateY(-1px); box-shadow:0 6px 20px rgba(108,99,255,0.35); }

    .loading-grid { display:grid; grid-template-columns:repeat(4,1fr); gap:18px; margin-bottom:26px; }
    .skeleton-card { height:120px; background:#161b27; border-radius:12px; animation:pulse 1.5s ease-in-out infinite; }
    @keyframes pulse { 0%,100%{opacity:1} 50%{opacity:0.5} }

    .stats-grid { display:grid; grid-template-columns:repeat(4,1fr); gap:18px; margin-bottom:24px; }
    .stat-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:20px; position:relative; overflow:hidden; transition:transform 0.2s,box-shadow 0.2s; animation:fadeUp 0.4s ease both; }
    .stat-card:hover { transform:translateY(-2px); box-shadow:0 8px 28px rgba(0,0,0,0.35); }
    .stat-card::before { content:''; position:absolute; top:0; left:0; right:0; height:3px; border-radius:12px 12px 0 0; }
    .stat-card.c-purple::before { background:linear-gradient(90deg,#6c63ff,#8b84ff); }
    .stat-card.c-pink::before { background:linear-gradient(90deg,#ff6584,#ff9a9e); }
    .stat-card.c-green::before { background:linear-gradient(90deg,#43e97b,#38f9d7); }
    .stat-card.c-orange::before { background:linear-gradient(90deg,#f7971e,#ffd200); }
    .stat-card:nth-child(2){animation-delay:.08s} .stat-card:nth-child(3){animation-delay:.16s} .stat-card:nth-child(4){animation-delay:.24s}
    @keyframes fadeUp { from{opacity:0;transform:translateY(14px)} to{opacity:1;transform:translateY(0)} }
    .stat-header { display:flex; justify-content:space-between; margin-bottom:14px; }
    .stat-icon { font-size:24px; }
    .stat-trend { font-size:11px; font-weight:700; padding:3px 8px; border-radius:20px; }
    .stat-trend.up { background:rgba(67,233,123,0.12); color:#43e97b; }
    .stat-trend.down { background:rgba(246,78,96,0.12); color:#f64e60; }
    .stat-value { font-size:30px; font-weight:800; letter-spacing:-1px; margin-bottom:2px; }
    .stat-label { font-size:12px; color:#8896b3; font-weight:600; }
    .stat-sub { font-size:11px; color:#5a6a88; margin-top:8px; }

    .card { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    .card-header { padding:18px 20px 14px; display:flex; align-items:center; justify-content:space-between; border-bottom:1px solid #1e2535; }
    .card-title { font-weight:700; font-size:14px; color:#e2e8f5; }
    .card-sub { font-size:11px; color:#8896b3; margin-top:2px; }
    .header-tabs { display:flex; gap:2px; background:#1e2535; border-radius:8px; padding:3px; }
    .tab { padding:4px 12px; border-radius:6px; font-size:12px; font-weight:600; cursor:pointer; background:none; border:none; color:#8896b3; font-family:inherit; transition:all 0.2s; }
    .tab.active { background:#161b27; color:#e2e8f5; }

    .table-wrap { overflow-x:auto; }
    table { width:100%; border-collapse:collapse; }
    th { text-align:left; padding:10px 18px; font-size:11px; text-transform:uppercase; letter-spacing:0.8px; color:#5a6a88; font-weight:700; border-bottom:1px solid #1e2535; }
    td { padding:13px 18px; border-bottom:1px solid #1e2535; font-size:13px; vertical-align:middle; }
    tr:last-child td { border-bottom:none; }
    tr:hover td { background:rgba(255,255,255,0.02); }
    .proj-name { font-weight:600; color:#e2e8f5; }
    .proj-desc { font-size:11px; color:#5a6a88; margin-top:2px; }
    .chef-wrap { display:flex; align-items:center; gap:8px; }
    .avatar-xs { width:24px; height:24px; border-radius:50%; background:linear-gradient(135deg,#6c63ff,#ff6584); display:flex; align-items:center; justify-content:center; font-size:10px; font-weight:700; color:#fff; }
    .date-cell { color:#8896b3; font-size:12px; }

    .badge { display:inline-flex; padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; }
    .badge-actif { background:rgba(67,233,123,0.12); color:#43e97b; }
    .badge-revue { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .badge-attente { background:rgba(247,151,30,0.15); color:#f7971e; }
    .badge-livre,.badge-termine { background:rgba(13,202,240,0.12); color:#0dcaf0; }
    .badge-encours { background:rgba(108,99,255,0.15); color:#8b84ff; }
    .prio { display:inline-flex; padding:2px 8px; border-radius:10px; font-size:11px; font-weight:600; }
    .prio-haute { background:rgba(246,78,96,0.12); color:#f64e60; }
    .prio-moyenne { background:rgba(247,151,30,0.12); color:#f7971e; }
    .prio-faible { background:rgba(67,233,123,0.1); color:#43e97b; }

    .task-list { padding:4px 0; }
    .task-row { display:flex; align-items:center; justify-content:space-between; padding:13px 20px; border-bottom:1px solid #1e2535; transition:background 0.2s; }
    .task-row:last-child { border-bottom:none; }
    .task-row:hover { background:rgba(255,255,255,0.02); }
    .task-title { font-size:13px; font-weight:600; color:#e2e8f5; }
    .task-meta { font-size:11px; color:#5a6a88; margin-top:2px; }
    .task-right { display:flex; align-items:center; gap:8px; }
    .deadline { font-size:11px; color:#8896b3; }
    .deadline.overdue { color:#f64e60; }
    .empty-state { text-align:center; padding:30px; color:#5a6a88; font-size:14px; }
  `]
})
export class AdminDashboardComponent implements OnInit {
  stats = signal<DashboardStats | null>(null);
  loading = signal(true);

  constructor(private api: ApiService) {}

  ngOnInit() {
    this.api.getAdminStats().subscribe({
      next: (s) => { this.stats.set(s); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  statusClass(s: string): string {
    const map: Record<string,string> = {
      'Actif':'badge-actif','EnCours':'badge-encours','Revue':'badge-revue',
      'EnAttente':'badge-attente','Livre':'badge-livre','Termine':'badge-termine'
    };
    return map[s] ?? 'badge-revue';
  }

  prioClass(p: string): string {
    return { 'Haute':'prio-haute','Moyenne':'prio-moyenne','Faible':'prio-faible' }[p] ?? 'prio-moyenne';
  }

  isOverdue(date: string): boolean { return new Date(date) < new Date(); }
}
