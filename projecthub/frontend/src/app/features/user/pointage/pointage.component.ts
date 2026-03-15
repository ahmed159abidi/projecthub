import { Component, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { Pointage } from '../../../core/models/models';

@Component({
  selector: 'app-pointage',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="page">
  <div class="page-header">
    <div>
      <h1 class="page-title">Pointage</h1>
      <p class="page-sub">Suivez votre temps de travail quotidien</p>
    </div>
    <button class="btn-primary" (click)="showForm.set(true)">+ Pointer aujourd'hui</button>
  </div>

  @if (showForm()) {
    <div class="form-card">
      <h3>Enregistrer mon pointage</h3>
      <div class="form-grid">
        <div class="field">
          <label>Type</label>
          <select [(ngModel)]="newPointage.typeId">
            @for (t of types(); track t.id) {
              <option [value]="t.id">{{ t.nom }}</option>
            }
          </select>
        </div>
        <div class="field">
          <label>Heure d'entrée</label>
          <input type="time" [(ngModel)]="newPointage.heureEntree">
        </div>
        <div class="field">
          <label>Heure de sortie</label>
          <input type="time" [(ngModel)]="newPointage.heureSortie">
        </div>
      </div>
      <div class="field" style="margin-top:12px;">
        <label>Note / Commentaire</label>
        <textarea [(ngModel)]="newPointage.note" rows="2" placeholder="Qu'avez-vous fait aujourd'hui ?"></textarea>
      </div>
      <div class="form-actions">
        <button class="btn-cancel" (click)="showForm.set(false)">Annuler</button>
        <button class="btn-submit" (click)="submit()">Enregistrer</button>
      </div>
    </div>
  }

  <div class="stats-row">
    <div class="stat-card">
      <span class="stat-label">Total Heures</span>
      <span class="stat-value">{{ totalHours() | number:'1.1-2' }}h</span>
    </div>
    <div class="stat-card">
      <span class="stat-label">Dernier pointage</span>
      <span class="stat-value">{{ pointages()[0]?.date | date:'dd MMM' }}</span>
    </div>
  </div>

  <div class="table-container">
    <table>
      <thead>
        <tr>
          <th>Date</th>
          <th>Type</th>
          <th>Entrée</th>
          <th>Sortie</th>
          <th>Durée</th>
          <th>Note</th>
        </tr>
      </thead>
      <tbody>
        @for (p of pointages(); track p.id) {
          <tr>
            <td>{{ p.date | date:'EEEE dd MMMM' }}</td>
            <td><span class="type-badge">{{ p.typeNom }}</span></td>
            <td>{{ p.heureEntree }}</td>
            <td>{{ p.heureSortie }}</td>
            <td class="dur">{{ p.duree | number:'1.1-2' }}h</td>
            <td class="note">{{ p.note || '-' }}</td>
          </tr>
        } @empty {
          <tr><td colspan="6" class="empty">Aucun pointage enregistré.</td></tr>
        }
      </tbody>
    </table>
  </div>
</div>
  `,
  styles: [`
    .page { padding:24px; color:#e2e8f5; }
    .page-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:32px; }
    .page-title { font-size:24px; font-weight:800; }
    .page-sub { font-size:12px; color:#8896b3; }
    .btn-primary { background:linear-gradient(135deg,#6c63ff,#8b84ff); color:#fff; border:none; padding:10px 20px; border-radius:8px; font-weight:700; cursor:pointer; }

    .form-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:24px; margin-bottom:32px; animation:slideIn 0.3s ease; }
    @keyframes slideIn { from{opacity:0;transform:translateY(-10px)}to{opacity:1;transform:translateY(0)} }
    .form-grid { display:grid; grid-template-columns:repeat(3,1fr); gap:20px; }
    .field label { display:block; font-size:12px; color:#8896b3; margin-bottom:6px; }
    .field input, .field select, .field textarea { width:100%; background:#0f1117; border:1px solid #2a3347; border-radius:8px; padding:10px; color:#e2e8f5; font-family:inherit; }
    .form-actions { display:flex; justify-content:flex-end; gap:12px; margin-top:20px; }
    .btn-cancel { background:transparent; border:1px solid #2a3347; color:#e2e8f5; padding:8px 16px; border-radius:8px; cursor:pointer; }
    .btn-submit { background:#43e97b; color:#000; border:none; padding:8px 20px; border-radius:8px; font-weight:700; cursor:pointer; }

    .stats-row { display:flex; gap:16px; margin-bottom:32px; }
    .stat-card { flex:1; background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:20px; display:flex; flex-direction:column; gap:4px; }
    .stat-label { font-size:12px; color:#8896b3; }
    .stat-value { font-size:24px; font-weight:800; color:#6c63ff; }

    .table-container { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    table { width:100%; border-collapse:collapse; }
    th { text-align:left; padding:15px 20px; background:#0f1117; color:#5a6a88; font-size:12px; text-transform:uppercase; letter-spacing:1px; }
    td { padding:15px 20px; border-bottom:1px solid #1e2535; font-size:14px; }
    .type-badge { background:rgba(108,99,255,0.1); color:#8b84ff; padding:3px 8px; border-radius:6px; font-size:11px; font-weight:700; }
    .dur { font-weight:700; color:#43e97b; }
    .note { color:#8896b3; font-style:italic; }
    .empty { text-align:center; padding:40px; color:#5a6a88; }
  `]
})
export class PointageComponent implements OnInit {
  pointages = signal<Pointage[]>([]);
  types = signal<any[]>([]);
  showForm = signal(false);
  totalHours = signal(0);

  newPointage = {
    typeId: '',
    date: new Date().toISOString().split('T')[0],
    heureEntree: '09:00',
    heureSortie: '18:00',
    note: ''
  };

  constructor(private api: ApiService, private auth: AuthService) {}

  ngOnInit() {
    this.loadData();
    this.api.getTypesPointage().subscribe(t => {
      this.types.set(t);
      if (t.length) this.newPointage.typeId = t[0].id;
    });
  }

  loadData() {
    this.api.getPointages().subscribe(p => {
      this.pointages.set(p);
      this.totalHours.set(p.reduce((acc, curr) => acc + curr.duree, 0));
    });
  }

  submit() {
    const req = {
      ...this.newPointage,
      utilisateurId: this.auth.currentUser()?.userId,
      date: new Date(this.newPointage.date).toISOString(),
      heureEntree: this.newPointage.heureEntree + ':00',
      heureSortie: this.newPointage.heureSortie + ':00'
    };

    this.api.createPointage(req).subscribe(() => {
      this.showForm.set(false);
      this.loadData();
    });
  }
}
