import { Component, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { Conge, Absence, CreateCongeRequest } from '../../../core/models/models';

@Component({
  selector: 'app-rh',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="rh-container">
  <div class="rh-header">
    <h1>Gestion RH</h1>
    <div class="tabs">
      <button [class.active]="activeTab() === 'conges'" (click)="activeTab.set('conges')">Congés</button>
      <button [class.active]="activeTab() === 'absences'" (click)="activeTab.set('absences')">Absences</button>
    </div>
  </div>

  @if (activeTab() === 'conges') {
    <div class="tab-content">
      <div class="content-header">
        <h2>Demandes de Congés</h2>
        <button class="btn-add" (click)="showForm.set(true)">Nouvelle Demande</button>
      </div>

      @if (showForm()) {
        <div class="form-card">
          <h3>Faire une demande</h3>
          <div class="form-grid">
            <div class="form-group">
              <label>Date Début</label>
              <input type="date" [(ngModel)]="newConge.dateDebut">
            </div>
            <div class="form-group">
              <label>Date Fin</label>
              <input type="date" [(ngModel)]="newConge.dateFin">
            </div>
            <div class="form-group">
              <label>Type</label>
              <select [(ngModel)]="newConge.type">
                <option value="Annuel">Annuel</option>
                <option value="Maladie">Maladie</option>
                <option value="RTT">RTT</option>
              </select>
            </div>
          </div>
          <div class="form-actions">
            <button class="btn-cancel" (click)="showForm.set(false)">Annuler</button>
            <button class="btn-submit" (click)="submitConge()">Envoyer</button>
          </div>
        </div>
      }

      <div class="table-container">
        <table>
          <thead>
            <tr>
              @if (auth.isAdmin()) { <th>Utilisateur</th> }
              <th>Type</th>
              <th>Début</th>
              <th>Fin</th>
              <th>Statut</th>
              @if (auth.isAdmin()) { <th>Actions</th> }
            </tr>
          </thead>
          <tbody>
            @for (c of conges(); track c.id) {
              <tr>
                @if (auth.isAdmin()) { <td>{{ c.utilisateurNom }}</td> }
                <td>{{ c.type }}</td>
                <td>{{ c.dateDebut | date:'shortDate' }}</td>
                <td>{{ c.dateFin | date:'shortDate' }}</td>
                <td>
                  <span class="badge" [class]="c.statut.toLowerCase()">{{ c.statut }}</span>
                </td>
                @if (auth.isAdmin() && c.statut === 'EnAttente') {
                  <td>
                    <button class="btn-action approve" (click)="updateStatus(c.id, 'Valide')">✓</button>
                    <button class="btn-action reject" (click)="updateStatus(c.id, 'Refuse')">✕</button>
                  </td>
                }
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  } @else {
    <div class="tab-content">
      <div class="content-header">
        <h2>Suivi des Absences</h2>
      </div>
      <div class="table-container">
        <table>
          <thead>
            <tr>
              @if (auth.isAdmin()) { <th>Utilisateur</th> }
              <th>Date</th>
              <th>Justification</th>
              <th>Statut</th>
            </tr>
          </thead>
          <tbody>
            @for (a of absences(); track a.id) {
              <tr>
                @if (auth.isAdmin()) { <td>{{ a.utilisateurNom }}</td> }
                <td>{{ a.date | date:'mediumDate' }}</td>
                <td>{{ a.justification || '-' }}</td>
                <td>
                  <span class="badge" [class.valide]="a.justifie">{{ a.justifie ? 'Justifiée' : 'Non Justifiée' }}</span>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  }
</div>
  `,
  styles: [`
    .rh-container { padding:24px; }
    .rh-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:32px; }
    .rh-header h1 { font-size:24px; font-weight:800; color:#e2e8f5; }
    .tabs { display:flex; gap:8px; background:#0f1117; padding:4px; border-radius:10px; border:1px solid #1e2535; }
    .tabs button { padding:8px 20px; border-radius:8px; border:none; background:transparent; color:#5a6a88; cursor:pointer; font-weight:600; }
    .tabs button.active { background:#1e2535; color:#e2e8f5; }

    .content-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:20px; }
    .content-header h2 { font-size:18px; color:#e2e8f5; }
    .btn-add { background:#6c63ff; color:#fff; border:none; padding:10px 20px; border-radius:8px; font-weight:700; cursor:pointer; }

    .form-card { background:#161b27; border:1px solid #1e2535; border-radius:12px; padding:20px; margin-bottom:24px; }
    .form-grid { display:grid; grid-template-columns:repeat(3,1fr); gap:20px; margin:20px 0; }
    .form-group label { display:block; font-size:12px; color:#8896b3; margin-bottom:6px; }
    .form-group input, .form-group select { width:100%; background:#0f1117; border:1px solid #2a3347; border-radius:8px; padding:10px; color:#e2e8f5; }
    .form-actions { display:flex; justify-content:flex-end; gap:12px; }
    .btn-cancel { background:transparent; border:1px solid #2a3347; color:#e2e8f5; padding:8px 16px; border-radius:8px; cursor:pointer; }
    .btn-submit { background:#43e97b; color:#000; border:none; padding:8px 20px; border-radius:8px; font-weight:700; cursor:pointer; }

    .table-container { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    table { width:100%; border-collapse:collapse; }
    th { text-align:left; padding:15px 20px; background:#0f1117; color:#5a6a88; font-size:12px; text-transform:uppercase; letter-spacing:1px; }
    td { padding:15px 20px; color:#e2e8f5; border-bottom:1px solid #1e2535; font-size:14px; }
    .badge { padding:4px 10px; border-radius:20px; font-size:11px; font-weight:700; text-transform:uppercase; }
    .badge.enattente { background:rgba(247,151,30,0.1); color:#f7971e; }
    .badge.valide { background:rgba(67,233,123,0.1); color:#43e97b; }
    .badge.refuse { background:rgba(255,71,87,0.1); color:#ff4757; }

    .btn-action { width:32px; height:32px; border-radius:8px; border:none; cursor:pointer; margin-left:8px; font-weight:700; }
    .btn-action.approve { background:rgba(67,233,123,0.1); color:#43e97b; }
    .btn-action.reject { background:rgba(255,71,87,0.1); color:#ff4757; }
  `]
})
export class RhComponent implements OnInit {
  activeTab = signal<'conges' | 'absences'>('conges');
  conges = signal<Conge[]>([]);
  absences = signal<Absence[]>([]);
  showForm = signal(false);

  newConge: CreateCongeRequest = {
    dateDebut: '',
    dateFin: '',
    type: 'Annuel',
    motif: ''
  };

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.api.getConges().subscribe(c => this.conges.set(c));
    this.api.getAbsences().subscribe(a => this.absences.set(a));
  }

  submitConge() {
    this.api.createConge(this.newConge).subscribe(() => {
      this.showForm.set(false);
      this.loadData();
    });
  }

  updateStatus(id: string, statut: string) {
    this.api.updateCongeStatut(id, statut).subscribe(() => this.loadData());
  }
}
