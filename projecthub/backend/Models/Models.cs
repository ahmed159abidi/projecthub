namespace ProjectHub.API.Models;

// ─── Société ───────────────────────────────────────────────────────────────
public class Societe
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? PlanAbonnement { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = [];
}

// ─── TypeUtilisateur ───────────────────────────────────────────────────────
public class TypeUtilisateur
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty; // SuperAdmin | Admin | ChefProjet | Developer | Tester | RH_Applicant
    public string? Description { get; set; }
    public bool Actif { get; set; } = true;

    // Permissions dynamiques
    public bool CanCreateProject { get; set; } = false;
    public bool CanCreateTask { get; set; } = false;
    public bool CanManageUsers { get; set; } = false;
    public bool CanManageRoles { get; set; } = false;
    public bool CanApproveConges { get; set; } = false;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = [];
}

// ─── Utilisateur ───────────────────────────────────────────────────────────
public class Utilisateur
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty; // hashed
    public string? Cv { get; set; }
    public string TypeUtilisateurId { get; set; } = string.Empty;
    public string? SocieteId { get; set; }
    public string? RoleId { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TypeUtilisateur? TypeUtilisateur { get; set; }
    public Societe? Societe { get; set; }
    public Role? Role { get; set; }
    public ICollection<ProjetUtilisateur> ProjetsUtilisateurs { get; set; } = [];
    public ICollection<TacheAssignation> TachesAssignees { get; set; } = [];
    public ICollection<Pointage> Pointages { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
    public ICollection<ChatMessage> SentMessages { get; set; } = [];
    public ICollection<ChatMessage> ReceivedMessages { get; set; } = [];
    public ICollection<Conge> Conges { get; set; } = [];
    public ICollection<Absence> Absences { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<TestPassation> TestPassations { get; set; } = [];
}

// ─── RH: Congés & Absences ─────────────────────────────────────────────────
public class Conge
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UtilisateurId { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Type { get; set; } = "Annuel"; // Annuel | Maladie | RTT | Exceptionnel
    public string Statut { get; set; } = "EnAttente"; // EnAttente | Valide | Refuse
    public string? Motif { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Utilisateur? Utilisateur { get; set; }
}

public class Absence
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UtilisateurId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Justification { get; set; }
    public bool Justifie { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Utilisateur? Utilisateur { get; set; }
}

// ─── Tests & Scoring ───────────────────────────────────────────────────────
public class Test
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Categorie { get; set; } = "Technique"; // Technique | QCM | Psychotechnique
    public int DureeMinutes { get; set; } = 30;
    public bool Actif { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Question> Questions { get; set; } = [];
}

public class Question
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TestId { get; set; } = string.Empty;
    public string Enonce { get; set; } = string.Empty;
    public int Points { get; set; } = 1;

    public Test? Test { get; set; }
    public ICollection<Option> Options { get; set; } = [];
}

public class Option
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string QuestionId { get; set; } = string.Empty;
    public string Texte { get; set; } = string.Empty;
    public bool EstCorrecte { get; set; } = false;

    public Question? Question { get; set; }
}

public class TestPassation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TestId { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public double Score { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    public Test? Test { get; set; }
    public Utilisateur? Utilisateur { get; set; }
}

// ─── Notifications ─────────────────────────────────────────────────────────
public class Notification
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UtilisateurId { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Utilisateur? Utilisateur { get; set; }
}

// ─── Chat ──────────────────────────────────────────────────────────────────
public class ChatMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    public Utilisateur? Sender { get; set; }
    public Utilisateur? Receiver { get; set; }
}

// ─── Role ──────────────────────────────────────────────────────────────────
public class Role
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;

    public ICollection<Permission> Permissions { get; set; } = [];
    public ICollection<Utilisateur> Utilisateurs { get; set; } = [];
}

// ─── Module ────────────────────────────────────────────────────────────────
public class Module
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;

    public ICollection<Permission> Permissions { get; set; } = [];
}

// ─── Permission ────────────────────────────────────────────────────────────
public class Permission
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public string ModuleId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;

    public Module? Module { get; set; }
    public Role? Role { get; set; }
}

// ─── Projet ────────────────────────────────────────────────────────────────
public class Projet
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? FinDate { get; set; }
    public string Status { get; set; } = "Actif"; // Actif | Revue | EnAttente | Livre
    public string Priorite { get; set; } = "Moyenne"; // Haute | Moyenne | Faible
    public string UtilisateurId { get; set; } = string.Empty; // Chef de projet
    public bool Actif { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Utilisateur? ChefProjet { get; set; }
    public ICollection<ProjetUtilisateur> ProjetUtilisateurs { get; set; } = [];
    public ICollection<Tache> Taches { get; set; } = [];
    public ICollection<MembreDuProjet> Membres { get; set; } = [];
}

// ─── ProjetUtilisateur (Pivot N:M) ─────────────────────────────────────────
public class ProjetUtilisateur
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProjetId { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;

    public Projet? Projet { get; set; }
    public Utilisateur? Utilisateur { get; set; }
}

// ─── MembreDuProjet ────────────────────────────────────────────────────────
public class MembreDuProjet
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProjetId { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public string? RoleProjet { get; set; }
    public bool Actif { get; set; } = true;

    public Projet? Projet { get; set; }
    public Utilisateur? Utilisateur { get; set; }
}

// ─── Tache ─────────────────────────────────────────────────────────────────
public class Tache
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProjetId { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Statut { get; set; } = "EnCours";
    public string Priorite { get; set; } = "Moyenne";
    public DateTime? DateLimite { get; set; }
    public double? TempsEstime { get; set; }
    public double? TempsReel { get; set; }
    public string? DevComment { get; set; }
    public string? TestComment { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Projet? Projet { get; set; }
    public ICollection<SousTache> SousTaches { get; set; } = [];
    public ICollection<TacheAssignation> Assignations { get; set; } = [];
    public ICollection<Attachement> Attachements { get; set; } = [];
}

// ─── SousTache ─────────────────────────────────────────────────────────────
public class SousTache
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TacheId { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Statut { get; set; } = "EnCours";
    public string Priorite { get; set; } = "Moyenne";
    public string? DevComment { get; set; }
    public string? TestComment { get; set; }
    public bool Actif { get; set; } = true;

    public Tache? Tache { get; set; }
}

// ─── TacheAssignation (Pivot N:M) ──────────────────────────────────────────
public class TacheAssignation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TacheId { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;

    public Tache? Tache { get; set; }
    public Utilisateur? Utilisateur { get; set; }
}

// ─── Attachement ───────────────────────────────────────────────────────────
public class Attachement
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TacheId { get; set; } = string.Empty;
    public string ProjetId { get; set; } = string.Empty;
    public string CheminDuFichier { get; set; } = string.Empty;
    public string? TypeDeFichier { get; set; }
    public bool Actif { get; set; } = true;

    public Tache? Tache { get; set; }
}

// ─── Pointage ──────────────────────────────────────────────────────────────
public class Pointage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UtilisateurId { get; set; } = string.Empty;
    public string TypeId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan HeureEntree { get; set; }
    public TimeSpan HeureSortie { get; set; }
    public double Duree { get; set; }
    public string? Note { get; set; }
    public bool Actif { get; set; } = true;

    public Utilisateur? Utilisateur { get; set; }
    public TypePointage? Type { get; set; }
}

// ─── TypePointage ──────────────────────────────────────────────────────────
public class TypePointage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nom { get; set; } = string.Empty; // presence | maladie | conge | teletravail | formation
    public string? Description { get; set; }
    public bool Actif { get; set; } = true;

    public ICollection<Pointage> Pointages { get; set; } = [];
}

// ─── Application ───────────────────────────────────────────────────────────
public class Application
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UtilisateurId { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public string Statut { get; set; } = "EnAttente";
    public bool Actif { get; set; } = true;

    public Utilisateur? Utilisateur { get; set; }
}
