namespace ProjectHub.API.DTOs;

// ─── Auth ───────────────────────────────────────────────────────────────────
public record LoginRequest(string Email, string Password);

public record LoginResponse(
    string Token,
    string UserId,
    string Nom,
    string Email,
    string Role,
    string TypeUtilisateur,
    string? SocieteId,
    DateTime ExpiresAt
);

public record RegisterRequest(
    string Nom,
    string Email,
    string Password,
    string TypeUtilisateurId,
    string? SocieteId,
    string? RoleId
);

// ─── Utilisateur ────────────────────────────────────────────────────────────
public record UtilisateurDto(
    string Id,
    string Nom,
    string Email,
    string? TypeUtilisateur,
    string? TypeUtilisateurId,
    string? Societe,
    string? SocieteId,
    string? Role,
    string? RoleId,
    bool Actif,
    DateTime CreatedAt
);

public record CreateUtilisateurRequest(
    string Nom,
    string Email,
    string Password,
    string TypeUtilisateurId,
    string? SocieteId,
    string? RoleId
);

public record UpdateUtilisateurRequest(
    string Nom,
    string? TypeUtilisateurId,
    string? SocieteId,
    string? RoleId,
    bool Actif
);

// ─── Projet ─────────────────────────────────────────────────────────────────
public record ProjetDto(
    string Id,
    string Nom,
    string? Description,
    DateTime StartDate,
    DateTime? FinDate,
    string Status,
    string Priorite,
    string? ChefProjetNom,
    string UtilisateurId,
    int TachesCount,
    int MembresCount,
    bool Actif,
    DateTime CreatedAt
);

public record CreateProjetRequest(
    string Nom,
    string? Description,
    DateTime StartDate,
    DateTime? FinDate,
    string Status,
    string Priorite,
    string UtilisateurId
);

public record UpdateProjetRequest(
    string Nom,
    string? Description,
    DateTime? FinDate,
    string Status,
    string Priorite,
    bool Actif
);

// ─── Tache ──────────────────────────────────────────────────────────────────
public record TacheDto(
    string Id,
    string ProjetId,
    string? ProjetNom,
    string Titre,
    string? Description,
    string Statut,
    string Priorite,
    DateTime? DateLimite,
    double? TempsEstime,
    double? TempsReel,
    string? DevComment,
    string? TestComment,
    bool Actif,
    DateTime CreatedAt,
    List<string> AssignesNoms,
    List<string> AssignesIds
);

public record CreateTacheRequest(
    string ProjetId,
    string Titre,
    string? Description,
    string Statut,
    string Priorite,
    DateTime? DateLimite,
    double? TempsEstime,
    List<string> AssignesIds
);

public record UpdateTacheRequest(
    string Titre,
    string? Description,
    string Statut,
    string Priorite,
    DateTime? DateLimite,
    double? TempsEstime,
    double? TempsReel,
    string? DevComment,
    string? TestComment,
    bool Actif,
    List<string> AssignesIds
);

// ─── Chat ───────────────────────────────────────────────────────────────────
public record ChatMessageDto(
    string Id,
    string SenderId,
    string SenderNom,
    string SenderType,
    string ReceiverId,
    string ReceiverNom,
    string Content,
    DateTime SentAt,
    bool IsRead
);

public record SendMessageRequest(string ReceiverId, string Content);

// ─── Shared ─────────────────────────────────────────────────────────────────

// ─── Role ───────────────────────────────────────────────────────────────────
public record RoleDto(string Id, string Nom, bool Actif, int PermissionsCount);
public record CreateRoleRequest(string Nom);

// ─── Dashboard Stats ────────────────────────────────────────────────────────
public record DashboardStats(
    int TotalProjets,
    int ProjetsActifs,
    int TotalTaches,
    int TachesEnCours,
    int TotalUtilisateurs,
    int UtilisateursActifs,
    double TotalHeuresPointees,
    List<ProjetDto> RecentProjets,
    List<TacheDto> TachesPrioritaires
);

// ─── Pointage ───────────────────────────────────────────────────────────────
public record PointageDto(
    string Id,
    string UtilisateurId,
    string? UtilisateurNom,
    string TypeId,
    string? TypeNom,
    DateTime Date,
    TimeSpan HeureEntree,
    TimeSpan HeureSortie,
    double Duree,
    string? Note
);

public record CreatePointageRequest(
    string UtilisateurId,
    string TypeId,
    DateTime Date,
    TimeSpan HeureEntree,
    TimeSpan HeureSortie,
    string? Note
);

// ─── RH ─────────────────────────────────────────────────────────────────────
public record CongeDto(
    string Id,
    string UtilisateurId,
    string? UtilisateurNom,
    DateTime DateDebut,
    DateTime DateFin,
    string Type,
    string Statut,
    string? Motif,
    DateTime CreatedAt
);

public record CreateCongeRequest(
    DateTime DateDebut,
    DateTime DateFin,
    string Type,
    string? Motif
);

public record AbsenceDto(
    string Id,
    string UtilisateurId,
    string? UtilisateurNom,
    DateTime Date,
    string? Justification,
    bool Justifie,
    DateTime CreatedAt
);

// ─── Tests ──────────────────────────────────────────────────────────────────
public record TestDto(
    string Id,
    string Titre,
    string? Description,
    string Categorie,
    int DureeMinutes,
    int QuestionsCount,
    DateTime CreatedAt
);

public record QuestionDto(
    string Id,
    string Enonce,
    int Points,
    List<OptionDto> Options
);

public record OptionDto(
    string Id,
    string Texte,
    bool EstCorrecte
);

public record TestPassationDto(
    string Id,
    string TestTitre,
    string UtilisateurNom,
    double Score,
    DateTime CompletedAt
);

// ─── Notifications ─────────────────────────────────────────────────────────
public record NotificationDto(
    string Id,
    string Titre,
    string Message,
    string? Link,
    bool IsRead,
    DateTime CreatedAt
);

// ─── Pagination ─────────────────────────────────────────────────────────────
public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
