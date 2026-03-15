import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, shareReplay } from 'rxjs';
import {
  Utilisateur, CreateUtilisateurRequest, Projet, CreateProjetRequest,
  Tache, CreateTacheRequest, UpdateTacheRequest, Role, DashboardStats, UserStats,
  PagedResult, TypeUtilisateur, Societe, ChatMessage, ChatUser,
  Conge, CreateCongeRequest, Absence, Test, Question, TestPassation, Notification, Pointage
} from '../models/models';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private base = environment.apiUrl;
  private typesCache$?: Observable<TypeUtilisateur[]>;
  private rolesCache$?: Observable<Role[]>;
  private societesCache$?: Observable<Societe[]>;

  constructor(private http: HttpClient) {}

  // ─── Dashboard ─────────────────────────────────────────────────────────────
  getAdminStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.base}/dashboard/admin`);
  }
  getUserStats(): Observable<UserStats> {
    return this.http.get<UserStats>(`${this.base}/dashboard/user`);
  }

  // ─── Utilisateurs ──────────────────────────────────────────────────────────
  getUsers(page = 1, pageSize = 10, search = '', typeId = ''): Observable<PagedResult<Utilisateur>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search) params = params.set('search', search);
    if (typeId) params = params.set('typeId', typeId);
    return this.http.get<PagedResult<Utilisateur>>(`${this.base}/utilisateurs`, { params });
  }
  getUser(id: string): Observable<Utilisateur> {
    return this.http.get<Utilisateur>(`${this.base}/utilisateurs/${id}`);
  }
  getMe(): Observable<Utilisateur> {
    return this.http.get<Utilisateur>(`${this.base}/utilisateurs/me`);
  }
  createUser(req: CreateUtilisateurRequest): Observable<Utilisateur> {
    return this.http.post<Utilisateur>(`${this.base}/utilisateurs`, req);
  }
  updateUser(id: string, req: any): Observable<Utilisateur> {
    return this.http.put<Utilisateur>(`${this.base}/utilisateurs/${id}`, req);
  }
  deleteUser(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/utilisateurs/${id}`);
  }

  // ─── Projets ───────────────────────────────────────────────────────────────
  getProjets(page = 1, pageSize = 10, search = '', status = ''): Observable<PagedResult<Projet>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search) params = params.set('search', search);
    if (status) params = params.set('status', status);
    return this.http.get<PagedResult<Projet>>(`${this.base}/projets`, { params });
  }
  getProjet(id: string): Observable<Projet> {
    return this.http.get<Projet>(`${this.base}/projets/${id}`);
  }
  createProjet(req: CreateProjetRequest): Observable<Projet> {
    return this.http.post<Projet>(`${this.base}/projets`, req);
  }
  updateProjet(id: string, req: any): Observable<Projet> {
    return this.http.put<Projet>(`${this.base}/projets/${id}`, req);
  }
  deleteProjet(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/projets/${id}`);
  }

  // ─── Taches ────────────────────────────────────────────────────────────────
  getTaches(page = 1, pageSize = 10, projetId = '', statut = ''): Observable<PagedResult<Tache>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (projetId) params = params.set('projetId', projetId);
    if (statut) params = params.set('statut', statut);
    return this.http.get<PagedResult<Tache>>(`${this.base}/taches`, { params });
  }
  createTache(req: CreateTacheRequest): Observable<Tache> {
    return this.http.post<Tache>(`${this.base}/taches`, req);
  }
  updateTache(id: string, req: UpdateTacheRequest): Observable<Tache> {
    return this.http.put<Tache>(`${this.base}/taches/${id}`, req);
  }
  deleteTache(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/taches/${id}`);
  }

  // ─── Chat ──────────────────────────────────────────────────────────────────
  getChatUsers(): Observable<ChatUser[]> {
    return this.http.get<ChatUser[]>(`${this.base}/chat/users`);
  }
  getConversation(otherUserId: string): Observable<ChatMessage[]> {
    return this.http.get<ChatMessage[]>(`${this.base}/chat/messages/${otherUserId}`);
  }
  sendMessage(receiverId: string, content: string): Observable<ChatMessage> {
    return this.http.post<ChatMessage>(`${this.base}/chat/send`, { receiverId, content });
  }

  // ─── RH ────────────────────────────────────────────────────────────────────
  getConges(): Observable<Conge[]> {
    return this.http.get<Conge[]>(`${this.base}/rh/conges`);
  }
  createConge(req: CreateCongeRequest): Observable<Conge> {
    return this.http.post<Conge>(`${this.base}/rh/conges`, req);
  }
  updateCongeStatut(id: string, statut: string): Observable<void> {
    return this.http.put<void>(`${this.base}/rh/conges/${id}/statut`, `"${statut}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }
  getAbsences(): Observable<Absence[]> {
    return this.http.get<Absence[]>(`${this.base}/rh/absences`);
  }

  // ─── Tests ─────────────────────────────────────────────────────────────────
  getTests(): Observable<Test[]> {
    return this.http.get<Test[]>(`${this.base}/tests`);
  }
  getTestQuestions(testId: string): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.base}/tests/${testId}`);
  }
  submitTest(testId: string, responses: any[]): Observable<TestPassation> {
    return this.http.post<TestPassation>(`${this.base}/tests/submit/${testId}`, responses);
  }
  getTestResults(): Observable<TestPassation[]> {
    return this.http.get<TestPassation[]>(`${this.base}/tests/results`);
  }

  // ─── Notifications ─────────────────────────────────────────────────────────
  getNotifications(): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${this.base}/notifications`);
  }
  markNotificationAsRead(id: string): Observable<void> {
    return this.http.put<void>(`${this.base}/notifications/${id}/read`, {});
  }

  // ─── Roles ─────────────────────────────────────────────────────────────────
  getRoles(): Observable<Role[]> {
    if (!this.rolesCache$) {
      this.rolesCache$ = this.http.get<Role[]>(`${this.base}/roles`).pipe(shareReplay(1));
    }
    return this.rolesCache$;
  }
  createRole(nom: string): Observable<Role> {
    this.rolesCache$ = undefined;
    return this.http.post<Role>(`${this.base}/roles`, { nom });
  }
  deleteRole(id: string): Observable<void> {
    this.rolesCache$ = undefined;
    return this.http.delete<void>(`${this.base}/roles/${id}`);
  }

  // ─── Lookups ───────────────────────────────────────────────────────────────
  getTypesUtilisateurs(): Observable<TypeUtilisateur[]> {
    return this.http.get<TypeUtilisateur[]>(`${this.base}/utilisateurs/types`);
  }
  updateTypeUtilisateur(id: string, req: TypeUtilisateur): Observable<void> {
    return this.http.put<void>(`${this.base}/utilisateurs/types/${id}`, req);
  }
  getSocietes(): Observable<Societe[]> {
    if (!this.societesCache$) {
      this.societesCache$ = this.http.get<Societe[]>(`${this.base}/societes`).pipe(shareReplay(1));
    }
    return this.societesCache$;
  }

  // ─── Pointage ──────────────────────────────────────────────────────────────
  getPointages(userId?: string): Observable<Pointage[]> {
    let params = new HttpParams();
    if (userId) params = params.set('userId', userId);
    return this.http.get<Pointage[]>(`${this.base}/pointage`, { params });
  }
  getTypesPointage(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/pointage/types`);
  }
  createPointage(req: any): Observable<Pointage> {
    return this.http.post<Pointage>(`${this.base}/pointage`, req);
  }
}
