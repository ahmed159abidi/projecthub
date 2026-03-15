import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
<div class="auth-root">
  <!-- Left panel: branding -->
  <div class="auth-left">
    <div class="brand-content">
      <div class="brand-logo">
        <span class="logo-icon">🚀</span>
        <span class="logo-text">ProjectHub</span>
      </div>
      <h1 class="brand-headline">Gérez vos projets<br><span class="accent">avec précision</span></h1>
      <p class="brand-sub">Plateforme SaaS complète pour la gestion de projets, tâches, équipes et pointages.</p>
      <div class="feature-pills">
        <span class="pill">✓ Tableau de bord temps réel</span>
        <span class="pill">✓ Gestion des rôles</span>
        <span class="pill">✓ Suivi des tâches</span>
        <span class="pill">✓ Pointage automatique</span>
      </div>
    </div>
    <div class="brand-deco">
      <div class="deco-card deco-card--1">
        <div class="deco-dot green"></div>
        <span>3 projets actifs</span>
      </div>
      <div class="deco-card deco-card--2">
        <div class="deco-dot orange"></div>
        <span>12 tâches en cours</span>
      </div>
      <div class="deco-card deco-card--3">
        <div class="deco-dot purple"></div>
        <span>8 membres connectés</span>
      </div>
    </div>
  </div>

  <!-- Right panel: form -->
  <div class="auth-right">
    <div class="form-card">
      <div class="form-header">
        <h2>Bon retour 👋</h2>
        <p>Connectez-vous à votre espace de travail</p>
      </div>

      @if (error()) {
        <div class="alert alert--error">
          <span>⚠</span> {{ error() }}
        </div>
      }

      <form [formGroup]="form" (ngSubmit)="submit()" class="auth-form">
        <div class="field">
          <label>Adresse email</label>
          <div class="input-wrap" [class.input-focus]="emailFocused" [class.input-error]="isInvalid('email')">
            <span class="input-icon">✉</span>
            <input type="email" formControlName="email" placeholder="you@projecthub.com"
              (focus)="emailFocused=true" (blur)="emailFocused=false" autocomplete="email"/>
          </div>
          @if (isInvalid('email')) {
            <div class="field-error">Email invalide</div>
          }
        </div>

        <div class="field">
          <label>Mot de passe</label>
          <div class="input-wrap" [class.input-focus]="passFocused" [class.input-error]="isInvalid('password')">
            <span class="input-icon">🔒</span>
            <input [type]="showPass ? 'text' : 'password'" formControlName="password"
              placeholder="••••••••"
              (focus)="passFocused=true" (blur)="passFocused=false" autocomplete="current-password"/>
            <button type="button" class="pass-toggle" (click)="showPass=!showPass">
              {{ showPass ? '🙈' : '👁' }}
            </button>
          </div>
          @if (isInvalid('password')) {
            <div class="field-error">Mot de passe requis</div>
          }
        </div>

        <div class="form-options">
          <label class="checkbox-label">
            <input type="checkbox" formControlName="remember"/>
            <span class="checkmark"></span>
            Se souvenir de moi
          </label>
          <a href="#" class="forgot-link">Mot de passe oublié ?</a>
        </div>

        <button type="submit" class="btn-submit" [class.loading]="loading()">
          @if (loading()) {
            <span class="spinner"></span> Connexion en cours...
          } @else {
            Se connecter →
          }
        </button>
      </form>

      <div class="form-footer">
        <p>Pas encore de compte ? <a routerLink="/auth/register">Créer un compte</a></p>
      </div>

      <div class="demo-accounts">
        <p class="demo-title">Comptes de démonstration</p>
        <div class="demo-btns">
          <button class="demo-btn" (click)="fillDemo('admin')">
            <span class="demo-icon">👑</span>
            <span>
              <strong>Admin</strong>
              <small>admin&#64;projecthub.com</small>
            </span>
          </button>
          <button class="demo-btn" (click)="fillDemo('user')">
            <span class="demo-icon">👤</span>
            <span>
              <strong>Utilisateur</strong>
              <small>ahmed&#64;projecthub.com</small>
            </span>
          </button>
        </div>
      </div>
    </div>
  </div>
</div>
  `,
  styles: [`
    .auth-root {
      min-height: 100vh;
      display: flex;
      font-family: 'Plus Jakarta Sans', sans-serif;
      background: #0f1117;
    }

    /* ─── Left ─── */
    .auth-left {
      flex: 1;
      background: linear-gradient(145deg, #12172a 0%, #1a1f35 50%, #0f1117 100%);
      display: flex;
      flex-direction: column;
      justify-content: center;
      padding: 60px;
      position: relative;
      overflow: hidden;
    }
    .auth-left::before {
      content: '';
      position: absolute;
      width: 500px; height: 500px;
      background: radial-gradient(circle, rgba(108,99,255,0.12) 0%, transparent 70%);
      top: -100px; left: -100px;
      border-radius: 50%;
    }
    .auth-left::after {
      content: '';
      position: absolute;
      width: 400px; height: 400px;
      background: radial-gradient(circle, rgba(255,101,132,0.08) 0%, transparent 70%);
      bottom: -50px; right: -50px;
      border-radius: 50%;
    }
    .brand-content { position: relative; z-index: 1; }
    .brand-logo {
      display: flex; align-items: center; gap: 12px;
      margin-bottom: 40px;
    }
    .logo-icon {
      font-size: 28px;
      background: linear-gradient(135deg, #6c63ff, #ff6584);
      -webkit-background-clip: text; -webkit-text-fill-color: transparent;
    }
    .logo-text {
      font-size: 22px; font-weight: 800; color: #e2e8f5; letter-spacing: -0.5px;
    }
    .brand-headline {
      font-size: 42px; font-weight: 800; color: #e2e8f5;
      line-height: 1.15; margin-bottom: 18px; letter-spacing: -1.5px;
    }
    .accent {
      background: linear-gradient(90deg, #6c63ff, #ff6584);
      -webkit-background-clip: text; -webkit-text-fill-color: transparent;
    }
    .brand-sub { color: #8896b3; font-size: 15px; line-height: 1.7; max-width: 380px; margin-bottom: 32px; }
    .feature-pills { display: flex; flex-wrap: wrap; gap: 10px; }
    .pill {
      background: rgba(108,99,255,0.1);
      border: 1px solid rgba(108,99,255,0.25);
      color: #b8b0ff;
      padding: 6px 14px; border-radius: 20px; font-size: 12px; font-weight: 500;
    }
    .brand-deco {
      position: absolute; bottom: 60px; right: 60px; z-index: 1;
      display: flex; flex-direction: column; gap: 12px;
    }
    .deco-card {
      background: rgba(255,255,255,0.04);
      border: 1px solid rgba(255,255,255,0.08);
      backdrop-filter: blur(10px);
      padding: 10px 16px; border-radius: 10px;
      display: flex; align-items: center; gap: 10px;
      font-size: 13px; color: #8896b3;
      animation: floatCard 3s ease-in-out infinite;
    }
    .deco-card--2 { animation-delay: 0.5s; }
    .deco-card--3 { animation-delay: 1s; }
    @keyframes floatCard {
      0%,100% { transform: translateY(0); }
      50% { transform: translateY(-4px); }
    }
    .deco-dot {
      width: 8px; height: 8px; border-radius: 50%;
    }
    .deco-dot.green { background: #43e97b; box-shadow: 0 0 6px #43e97b; }
    .deco-dot.orange { background: #f7971e; box-shadow: 0 0 6px #f7971e; }
    .deco-dot.purple { background: #6c63ff; box-shadow: 0 0 6px #6c63ff; }

    /* ─── Right ─── */
    .auth-right {
      width: 480px;
      display: flex; align-items: center; justify-content: center;
      padding: 40px;
      background: #0f1117;
      border-left: 1px solid #1e2535;
    }
    .form-card { width: 100%; max-width: 380px; }
    .form-header { margin-bottom: 28px; }
    .form-header h2 {
      font-size: 26px; font-weight: 800; color: #e2e8f5;
      letter-spacing: -0.5px; margin-bottom: 6px;
    }
    .form-header p { color: #8896b3; font-size: 14px; }

    /* ─── Alert ─── */
    .alert {
      padding: 12px 16px; border-radius: 10px; font-size: 13px;
      margin-bottom: 20px; display: flex; align-items: center; gap: 8px;
    }
    .alert--error { background: rgba(246,78,96,0.1); border: 1px solid rgba(246,78,96,0.3); color: #f64e60; }

    /* ─── Fields ─── */
    .auth-form { display: flex; flex-direction: column; gap: 18px; }
    .field { display: flex; flex-direction: column; gap: 6px; }
    label { font-size: 13px; font-weight: 600; color: #b8c4d8; }
    .input-wrap {
      display: flex; align-items: center; gap: 10px;
      background: #161b27;
      border: 1px solid #2a3347;
      border-radius: 10px;
      padding: 12px 14px;
      transition: all 0.2s;
    }
    .input-wrap.input-focus { border-color: #6c63ff; box-shadow: 0 0 0 3px rgba(108,99,255,0.12); }
    .input-wrap.input-error { border-color: #f64e60; }
    .input-icon { font-size: 15px; flex-shrink: 0; }
    .input-wrap input {
      flex: 1; background: none; border: none; outline: none;
      color: #e2e8f5; font-size: 14px; font-family: inherit;
    }
    .input-wrap input::placeholder { color: #5a6a88; }
    .pass-toggle { background: none; border: none; cursor: pointer; font-size: 15px; padding: 0; }
    .field-error { font-size: 11px; color: #f64e60; }

    /* ─── Options ─── */
    .form-options { display: flex; align-items: center; justify-content: space-between; }
    .checkbox-label {
      display: flex; align-items: center; gap: 8px;
      font-size: 13px; color: #8896b3; cursor: pointer;
    }
    .checkbox-label input { display: none; }
    .checkmark {
      width: 16px; height: 16px; border-radius: 4px;
      border: 2px solid #2a3347;
      background: #161b27; flex-shrink: 0;
    }
    .forgot-link { font-size: 13px; color: #6c63ff; text-decoration: none; }
    .forgot-link:hover { text-decoration: underline; }

    /* ─── Submit ─── */
    .btn-submit {
      width: 100%; padding: 14px;
      background: linear-gradient(135deg, #6c63ff, #8b84ff);
      color: #fff; border: none; border-radius: 10px;
      font-size: 15px; font-weight: 700; font-family: inherit;
      cursor: pointer; transition: all 0.2s;
      display: flex; align-items: center; justify-content: center; gap: 8px;
      letter-spacing: 0.2px;
    }
    .btn-submit:hover { transform: translateY(-1px); box-shadow: 0 8px 24px rgba(108,99,255,0.4); }
    .btn-submit:active { transform: translateY(0); }
    .btn-submit.loading { opacity: 0.8; cursor: not-allowed; }
    .spinner {
      width: 16px; height: 16px;
      border: 2px solid rgba(255,255,255,0.3);
      border-top-color: #fff;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }
    @keyframes spin { to { transform: rotate(360deg); } }

    /* ─── Footer ─── */
    .form-footer {
      text-align: center; margin-top: 20px;
      font-size: 13px; color: #8896b3;
    }
    .form-footer a { color: #6c63ff; text-decoration: none; font-weight: 600; }
    .form-footer a:hover { text-decoration: underline; }

    /* ─── Demo accounts ─── */
    .demo-accounts {
      margin-top: 24px;
      padding: 16px;
      background: #161b27;
      border: 1px solid #2a3347;
      border-radius: 12px;
    }
    .demo-title { font-size: 11px; text-transform: uppercase; letter-spacing: 1px; color: #5a6a88; font-weight: 700; margin-bottom: 10px; }
    .demo-btns { display: flex; gap: 8px; }
    .demo-btn {
      flex: 1; display: flex; align-items: center; gap: 10px;
      background: #1e2535; border: 1px solid #2a3347;
      border-radius: 8px; padding: 10px 12px;
      cursor: pointer; text-align: left; transition: all 0.2s;
      color: inherit; font-family: inherit;
    }
    .demo-btn:hover { background: #252d3d; border-color: #6c63ff; }
    .demo-icon { font-size: 18px; }
    .demo-btn strong { display: block; font-size: 12px; color: #e2e8f5; }
    .demo-btn small { display: block; font-size: 10px; color: #5a6a88; }

    @media (max-width: 900px) {
      .auth-left { display: none; }
      .auth-right { width: 100%; }
    }
  `]
})
export class LoginComponent {
  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
    remember: [false]
  });

  loading = signal(false);
  error = signal('');
  showPass = false;
  emailFocused = false;
  passFocused = false;

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {}

  isInvalid(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c?.touched);
  }

  fillDemo(type: 'admin' | 'user'): void {
    if (type === 'admin') {
      this.form.patchValue({ email: 'admin@projecthub.com', password: 'Admin@123' });
    } else {
      this.form.patchValue({ email: 'ahmed@projecthub.com', password: 'User@123' });
    }
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    this.error.set('');

    this.auth.login({
      email: this.form.value.email!,
      password: this.form.value.password!
    }).subscribe({
      next: () => { this.loading.set(false); this.auth.redirectAfterLogin(); },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message ?? 'Connexion échouée. Vérifiez vos identifiants.');
      }
    });
  }
}
