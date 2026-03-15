// ─── Auth ────────────────────────────────────────────────────────────────────
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  userId: string;
  nom: string;
  email: string;
  role: string;
  typeUtilisateur: string;
  societeId?: string;
  expiresAt: string;
}

export interface RegisterRequest {
  nom: string;
  email: string;
  password: string;
  typeUtilisateurId: string;
  societeId?: string;
  roleId?: string;
}

// ─── Utilisateur ─────────────────────────────────────────────────────────────
export interface Utilisateur {
  id: string;
  nom: string;
  email: string;
  typeUtilisateur?: string;
  typeUtilisateurId?: string;
  societe?: string;
  societeId?: string;
  role?: string;
  roleId?: string;
  actif: boolean;
  createdAt: string;
}

export interface CreateUtilisateurRequest {
  nom: string;
  email: string;
  password: string;
  typeUtilisateurId: string;
  societeId?: string;
  roleId?: string;
}

// ─── Projet ──────────────────────────────────────────────────────────────────
export interface Projet {
  id: string;
  nom: string;
  description?: string;
  startDate: string;
  finDate?: string;
  status: string;
  priorite: string;
  chefProjetNom?: string;
  utilisateurId: string;
  tachesCount: number;
  membresCount: number;
  actif: boolean;
  createdAt: string;
}

export interface CreateProjetRequest {
  nom: string;
  description?: string;
  startDate: string;
  finDate?: string;
  status: string;
  priorite: string;
  utilisateurId: string;
}

// ─── Tache ────────────────────────────────────────────────────────────────────
export interface Tache {
  id: string;
  projetId: string;
  projetNom?: string;
  titre: string;
  description?: string;
  statut: string;
  priorite: string;
  dateLimite?: string;
  tempsEstime?: number;
  tempsReel?: number;
  devComment?: string;
  testComment?: string;
  actif: boolean;
  createdAt: string;
  assignesNoms: string[];
  assignesIds: string[];
}

export interface UpdateTacheRequest {
  titre: string;
  description?: string;
  statut: string;
  priorite: string;
  dateLimite?: string;
  tempsEstime?: number;
  tempsReel?: number;
  devComment?: string;
  testComment?: string;
  actif: boolean;
  assignesIds: string[];
}

export interface CreateTacheRequest {
  projetId: string;
  titre: string;
  description?: string;
  statut: string;
  priorite: string;
  dateLimite?: string;
  tempsEstime?: number;
  assignesIds: string[];
}

// ─── Chat ────────────────────────────────────────────────────────────────────
export interface ChatMessage {
  id: string;
  senderId: string;
  senderNom: string;
  senderType: string;
  receiverId: string;
  receiverNom: string;
  content: string;
  sentAt: string;
  isRead: boolean;
}

export interface ChatUser {
  id: string;
  nom: string;
  type: string;
}

// ─── RH ──────────────────────────────────────────────────────────────────────
export interface Conge {
  id: string;
  utilisateurId: string;
  utilisateurNom: string;
  dateDebut: string;
  dateFin: string;
  type: string;
  statut: string;
  motif?: string;
  createdAt: string;
}

export interface CreateCongeRequest {
  dateDebut: string;
  dateFin: string;
  type: string;
  motif?: string;
}

export interface Absence {
  id: string;
  utilisateurId: string;
  utilisateurNom: string;
  date: string;
  justification?: string;
  justifie: boolean;
  createdAt: string;
}

// ─── Tests ───────────────────────────────────────────────────────────────────
export interface Test {
  id: string;
  titre: string;
  description?: string;
  categorie: string;
  dureeMinutes: number;
  questionsCount: number;
  createdAt: string;
}

export interface Question {
  id: string;
  enonce: string;
  points: number;
  options: Option[];
}

export interface Option {
  id: string;
  texte: string;
  estCorrecte: boolean;
}

export interface TestPassation {
  id: string;
  testTitre: string;
  utilisateurNom: string;
  score: number;
  completedAt: string;
}

// ─── Notifications ───────────────────────────────────────────────────────────
export interface Notification {
  id: string;
  titre: string;
  message: string;
  link?: string;
  isRead: boolean;
  createdAt: string;
}

// ─── Pointage ────────────────────────────────────────────────────────────────
export interface Pointage {
  id: string;
  utilisateurId: string;
  utilisateurNom: string;
  typeId: string;
  typeNom: string;
  date: string;
  heureEntree: string;
  heureSortie: string;
  duree: number;
  note?: string;
}

// ─── Role ────────────────────────────────────────────────────────────────────
export interface Role {
  id: string;
  nom: string;
  actif: boolean;
  permissionsCount: number;
}

// ─── Dashboard ───────────────────────────────────────────────────────────────
export interface DashboardStats {
  totalProjets: number;
  projetsActifs: number;
  totalTaches: number;
  tachesEnCours: number;
  totalUtilisateurs: number;
  utilisateursActifs: number;
  totalHeuresPointees: number;
  recentProjets: Projet[];
  tachesPrioritaires: Tache[];
}

export interface UserStats {
  mesProjets: number;
  mesTaches: number;
  tachesTerminees: number;
  heures: number;
}

// ─── Paginated ───────────────────────────────────────────────────────────────
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// ─── Type Utilisateur ────────────────────────────────────────────────────────
export interface TypeUtilisateur {
  id: string;
  nom: string;
  description?: string;
  actif: boolean;
  canCreateProject: boolean;
  canCreateTask: boolean;
  canManageUsers: boolean;
  canManageRoles: boolean;
  canApproveConges: boolean;
}export interface Societe {
  id: string;
  nom: string;
  address?: string;
  planAbonnement?: string;
}
