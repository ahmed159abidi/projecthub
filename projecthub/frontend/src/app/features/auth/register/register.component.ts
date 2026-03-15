import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ApiService } from '../../../core/services/api.service';
import { TypeUtilisateur } from '../../../core/models/models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
<div class="auth-root">
  <div class="auth-left">
    <div class="brand-content">
      <div class="brand-logo">
        <span class="logo-text">🚀 ProjectHub</span>
      </div>
      <h1 class="brand-headline">Rejoignez<br><span class="accent">l'équipe</span></h1>
      <p class="brand-sub">Créez votre compte et commencez à gérer vos projets dès aujourd'hui.</p>
    </div>
  </div>

  <div class="auth-right">
    <div class="form-card">
      <div class="form-header">
        <h2>Créer un compte ✨</h2>
        <p>Remplissez les informations ci-dessous</p>
      </div>

      @if (error()) {
        <div class="alert alert--error">⚠ {{ error() }}</div>
      }

      <form [formGroup]="form" (ngSubmit)="submit()" class="auth-form">
        <div class="field">
          <label>Nom complet</label>
          <div class="input-wrap" [class.input-error]="isInvalid('nom')">
            <span class="input-icon">👤</span>
            <input type="text" formControlName="nom" placeholder="Ahmed Hajri"/>
          </div>
        </div>

        <div class="field">
          <label>Adresse email</label>
          <div class="input-wrap" [class.input-error]="isInvalid('email')">
            <span class="input-icon">✉</span>
            <input type="email" formControlName="email" placeholder="ahmed@company.com"/>
          </div>
        </div>

        <div class="field">
          <label>Mot de passe</label>
          <div class="input-wrap" [class.input-error]="isInvalid('password')">
            <span class="input-icon">🔒</span>
            <input [type]="showPass ? 'text' : 'password'" formControlName="password" placeholder="Min. 8 caractères"/>
            <button type="button" class="pass-toggle" (click)="showPass=!showPass">{{ showPass ? '🙈' : '👁' }}</button>
          </div>
          @if (isInvalid('password')) {
            <div class="field-error">Minimum 6 caractères requis</div>
          }
        </div>

        <div class="field">
          <label>Type de compte</label>
          <div class="input-wrap" [class.input-error]="isInvalid('typeUtilisateurId')">
            <span class="input-icon">🏷</span>
            <select formControlName="typeUtilisateurId">
              <option value="">Sélectionner un type</option>
              @for (t of types(); track t.id) {
                <option [value]="t.id">{{ t.nom }}</option>
              }
            </select>
          </div>
        </div>

        <button type="submit" class="btn-submit" [class.loading]="loading()">
          @if (loading()) {
            <span class="spinner"></span> Création en cours...
          } @else {
            Créer mon compte →
          }
        </button>
      </form>

      <div class="form-footer">
        <p>Déjà un compte ? <a routerLink="/auth/login">Se connecter</a></p>
      </div>
    </div>
  </div>
</div>
  `,
  styles: [`
    .auth-root { min-height:100vh; display:flex; font-family:'Plus Jakarta Sans',sans-serif; background:#0f1117; }
    .auth-left { flex:1; background:linear-gradient(145deg,#12172a,#1a1f35); display:flex; flex-direction:column; justify-content:center; padding:60px; position:relative; overflow:hidden; }
    .auth-left::before { content:''; position:absolute; width:400px; height:400px; background:radial-gradient(circle,rgba(67,233,123,0.1) 0%,transparent 70%); top:-50px; left:-50px; border-radius:50%; }
    .brand-content { position:relative; z-index:1; }
    .logo-text { font-size:22px; font-weight:800; color:#e2e8f5; }
    .brand-headline { font-size:42px; font-weight:800; color:#e2e8f5; line-height:1.15; margin:40px 0 18px; letter-spacing:-1.5px; }
    .accent { background:linear-gradient(90deg,#43e97b,#38f9d7); -webkit-background-clip:text; -webkit-text-fill-color:transparent; }
    .brand-sub { color:#8896b3; font-size:15px; line-height:1.7; }
    .auth-right { width:480px; display:flex; align-items:center; justify-content:center; padding:40px; background:#0f1117; border-left:1px solid #1e2535; }
    .form-card { width:100%; max-width:380px; }
    .form-header { margin-bottom:28px; }
    .form-header h2 { font-size:26px; font-weight:800; color:#e2e8f5; letter-spacing:-0.5px; margin-bottom:6px; }
    .form-header p { color:#8896b3; font-size:14px; }
    .alert { padding:12px 16px; border-radius:10px; font-size:13px; margin-bottom:20px; }
    .alert--error { background:rgba(246,78,96,0.1); border:1px solid rgba(246,78,96,0.3); color:#f64e60; }
    .auth-form { display:flex; flex-direction:column; gap:16px; }
    .field { display:flex; flex-direction:column; gap:6px; }
    label { font-size:13px; font-weight:600; color:#b8c4d8; }
    .input-wrap { display:flex; align-items:center; gap:10px; background:#161b27; border:1px solid #2a3347; border-radius:10px; padding:12px 14px; transition:all 0.2s; }
    .input-wrap:focus-within { border-color:#6c63ff; box-shadow:0 0 0 3px rgba(108,99,255,0.12); }
    .input-wrap.input-error { border-color:#f64e60; }
    .input-icon { font-size:15px; flex-shrink:0; }
    .input-wrap input, .input-wrap select { flex:1; background:none; border:none; outline:none; color:#e2e8f5; font-size:14px; font-family:inherit; }
    .input-wrap input::placeholder { color:#5a6a88; }
    .input-wrap select option { background:#161b27; }
    .pass-toggle { background:none; border:none; cursor:pointer; font-size:15px; padding:0; }
    .field-error { font-size:11px; color:#f64e60; }
    .btn-submit { width:100%; padding:14px; background:linear-gradient(135deg,#43e97b,#38f9d7); color:#0a2e1a; border:none; border-radius:10px; font-size:15px; font-weight:700; font-family:inherit; cursor:pointer; transition:all 0.2s; display:flex; align-items:center; justify-content:center; gap:8px; }
    .btn-submit:hover { transform:translateY(-1px); box-shadow:0 8px 24px rgba(67,233,123,0.3); }
    .btn-submit.loading { opacity:0.8; cursor:not-allowed; }
    .spinner { width:16px; height:16px; border:2px solid rgba(0,0,0,0.2); border-top-color:#0a2e1a; border-radius:50%; animation:spin 0.8s linear infinite; }
    @keyframes spin { to { transform:rotate(360deg); } }
    .form-footer { text-align:center; margin-top:20px; font-size:13px; color:#8896b3; }
    .form-footer a { color:#6c63ff; text-decoration:none; font-weight:600; }
    @media (max-width:900px) { .auth-left { display:none; } .auth-right { width:100%; } }
  `]
})
export class RegisterComponent implements OnInit {
  form = this.fb.group({
    nom: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    typeUtilisateurId: ['', Validators.required]
  });

  loading = signal(false);
  error = signal('');
  types = signal<TypeUtilisateur[]>([]);
  showPass = false;

  constructor(private fb: FormBuilder, private auth: AuthService, private api: ApiService) {}

  ngOnInit() {
    this.api.getTypesUtilisateurs().subscribe(t => this.types.set(t));
  }

  isInvalid(f: string) {
    const c = this.form.get(f);
    return !!(c?.invalid && c?.touched);
  }

  submit() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true); this.error.set('');
    const v = this.form.value;
    this.auth.register({ nom: v.nom!, email: v.email!, password: v.password!, typeUtilisateurId: v.typeUtilisateurId! }).subscribe({
      next: () => { this.loading.set(false); this.auth.redirectAfterLogin(); },
      error: (err) => { this.loading.set(false); this.error.set(err.error?.message ?? 'Erreur lors de la création du compte.'); }
    });
  }
}
