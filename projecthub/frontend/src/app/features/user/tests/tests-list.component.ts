import { Component, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { Test, TestPassation } from '../../../core/models/models';

@Component({
  selector: 'app-tests-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="tests-container">
  <div class="tests-header">
    <h1>Évaluations & Tests</h1>
    <div class="tabs">
      <button [class.active]="activeTab() === 'tests'" (click)="activeTab.set('tests')">Tests Disponibles</button>
      <button [class.active]="activeTab() === 'results'" (click)="activeTab.set('results')">Mes Résultats</button>
    </div>
  </div>

  @if (activeTab() === 'tests') {
    <div class="test-grid">
      @for (t of tests(); track t.id) {
        <div class="test-card">
          <div class="test-icon">🧠</div>
          <div class="test-info">
            <h3>{{ t.titre }}</h3>
            <p>{{ t.description }}</p>
            <div class="test-meta">
              <span>⏱️ {{ t.dureeMinutes }} min</span>
              <span>❓ {{ t.questionsCount }} questions</span>
              <span class="category">{{ t.categorie }}</span>
            </div>
          </div>
          <button class="btn-start">Commencer</button>
        </div>
      }
    </div>
  } @else {
    <div class="results-table">
      <table>
        <thead>
          <tr>
            <th>Test</th>
            @if (auth.isAdmin()) { <th>Candidat</th> }
            <th>Score</th>
            <th>Date</th>
          </tr>
        </thead>
        <tbody>
          @for (r of results(); track r.id) {
            <tr>
              <td>{{ r.testTitre }}</td>
              @if (auth.isAdmin()) { <td>{{ r.utilisateurNom }}</td> }
              <td class="score">{{ r.score }} / 10</td>
              <td>{{ r.completedAt | date:'mediumDate' }}</td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  }
</div>
  `,
  styles: [`
    .tests-container { padding:24px; }
    .tests-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:32px; }
    .tests-header h1 { font-size:24px; font-weight:800; color:#e2e8f5; }
    .tabs { display:flex; gap:8px; background:#0f1117; padding:4px; border-radius:10px; border:1px solid #1e2535; }
    .tabs button { padding:8px 20px; border-radius:8px; border:none; background:transparent; color:#5a6a88; cursor:pointer; font-weight:600; }
    .tabs button.active { background:#1e2535; color:#e2e8f5; }

    .test-grid { display:grid; grid-template-columns:repeat(auto-fill, minmax(320px, 1fr)); gap:24px; }
    .test-card { background:#161b27; border:1px solid #1e2535; border-radius:16px; padding:24px; display:flex; flex-direction:column; gap:20px; transition:transform 0.2s; }
    .test-card:hover { transform:translateY(-4px); border-color:#6c63ff; }
    .test-icon { width:48px; height:48px; background:rgba(108,99,255,0.1); border-radius:12px; display:flex; align-items:center; justify-content:center; font-size:24px; }
    .test-info h3 { font-size:18px; color:#e2e8f5; margin-bottom:8px; }
    .test-info p { font-size:14px; color:#8896b3; line-height:1.5; height:42px; overflow:hidden; }
    .test-meta { display:flex; gap:12px; font-size:12px; color:#5a6a88; margin-top:16px; }
    .test-meta .category { background:rgba(67,233,123,0.1); color:#43e97b; padding:2px 8px; border-radius:4px; font-weight:700; }
    .btn-start { background:#6c63ff; color:#fff; border:none; padding:12px; border-radius:10px; font-weight:700; cursor:pointer; }

    .results-table { background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    table { width:100%; border-collapse:collapse; }
    th { text-align:left; padding:15px 20px; background:#0f1117; color:#5a6a88; font-size:12px; text-transform:uppercase; letter-spacing:1px; }
    td { padding:15px 20px; color:#e2e8f5; border-bottom:1px solid #1e2535; font-size:14px; }
    .score { color:#43e97b; font-weight:700; }
  `]
})
export class TestsListComponent implements OnInit {
  activeTab = signal<'tests' | 'results'>('tests');
  tests = signal<Test[]>([]);
  results = signal<TestPassation[]>([]);

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit() {
    this.api.getTests().subscribe(t => this.tests.set(t));
    this.api.getTestResults().subscribe(r => this.results.set(r));
  }
}
