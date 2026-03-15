using Microsoft.EntityFrameworkCore;
using ProjectHub.API.Models;

namespace ProjectHub.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<Societe> Societes => Set<Societe>();
    public DbSet<TypeUtilisateur> TypesUtilisateurs => Set<TypeUtilisateur>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Projet> Projets => Set<Projet>();
    public DbSet<ProjetUtilisateur> ProjetUtilisateurs => Set<ProjetUtilisateur>();
    public DbSet<MembreDuProjet> MembresDuProjet => Set<MembreDuProjet>();
    public DbSet<Tache> Taches => Set<Tache>();
    public DbSet<SousTache> SousTaches => Set<SousTache>();
    public DbSet<TacheAssignation> TacheAssignations => Set<TacheAssignation>();
    public DbSet<Attachement> Attachements => Set<Attachement>();
    public DbSet<Pointage> Pointages => Set<Pointage>();
    public DbSet<TypePointage> TypesPointage => Set<TypePointage>();
    public DbSet<Application> ApplicationsCandidat => Set<Application>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Conge> Conges => Set<Conge>();
    public DbSet<Absence> Absences => Set<Absence>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<TestPassation> TestPassations => Set<TestPassation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global disable cascade delete for SQL Server cycles
        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Chat Message relationships
        modelBuilder.Entity<ChatMessage>()
            .HasOne(m => m.Sender)
            .WithMany(u => u.SentMessages)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatMessage>()
            .HasOne(m => m.Receiver)
            .WithMany(u => u.ReceivedMessages)
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraints
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email).IsUnique();

        // Relationships (explicitly set if needed, but the loop above handles most)
        modelBuilder.Entity<Utilisateur>()
            .HasOne(u => u.Societe)
            .WithMany(s => s.Utilisateurs)
            .HasForeignKey(u => u.SocieteId)
            .OnDelete(DeleteBehavior.SetNull);

        // ─── Seed Data ──────────────────────────────────────────────────────
        var superAdminTypeId = "type-superadmin";
        var adminTypeId = "type-admin";
        var userTypeId = "type-user";

        modelBuilder.Entity<TypeUtilisateur>().HasData(
            new TypeUtilisateur { 
                Id = superAdminTypeId, Nom = "SuperAdmin", Description = "Super administrateur système",
                CanCreateProject = true, CanCreateTask = true, CanManageUsers = true, CanManageRoles = true, CanApproveConges = true
            },
            new TypeUtilisateur { 
                Id = adminTypeId, Nom = "Admin", Description = "Administrateur",
                CanCreateProject = true, CanCreateTask = true, CanManageUsers = true, CanManageRoles = true, CanApproveConges = true
            },
            new TypeUtilisateur { 
                Id = "type-chef", Nom = "ChefProjet", Description = "Chef de projet",
                CanCreateProject = true, CanCreateTask = true, CanManageUsers = false, CanManageRoles = false, CanApproveConges = false
            },
            new TypeUtilisateur { 
                Id = "type-dev", Nom = "Developer", Description = "Développeur",
                CanCreateProject = false, CanCreateTask = false, CanManageUsers = false, CanManageRoles = false, CanApproveConges = false
            },
            new TypeUtilisateur { 
                Id = "type-test", Nom = "Tester", Description = "Testeur",
                CanCreateProject = false, CanCreateTask = false, CanManageUsers = false, CanManageRoles = false, CanApproveConges = false
            },
            new TypeUtilisateur { 
                Id = userTypeId, Nom = "RH_Applicant", Description = "Candidat RH",
                CanCreateProject = false, CanCreateTask = false, CanManageUsers = false, CanManageRoles = false, CanApproveConges = false
            }
        );

        var adminRoleId = "role-admin";
        var userRoleId = "role-user";
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = adminRoleId, Nom = "Administrateur" },
            new Role { Id = userRoleId, Nom = "Utilisateur" },
            new Role { Id = "role-chef", Nom = "Chef de Projet" },
            new Role { Id = "role-dev", Nom = "Développeur" }
        );

        var societeId = "societe-main";
        modelBuilder.Entity<Societe>().HasData(
            new Societe { Id = societeId, Nom = "ProjectHub Corp", Address = "Tunis, Tunisie", PlanAbonnement = "Enterprise" }
        );

        // Seed users — passwords are BCrypt hashes of "Admin@123" and "User@123"
        modelBuilder.Entity<Utilisateur>().HasData(
            new Utilisateur
            {
                Id = "user-superadmin",
                Nom = "Super Admin",
                Email = "superadmin@projecthub.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                TypeUtilisateurId = superAdminTypeId,
                SocieteId = societeId,
                RoleId = adminRoleId
            },
            new Utilisateur
            {
                Id = "user-admin",
                Nom = "Admin User",
                Email = "admin@projecthub.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                TypeUtilisateurId = adminTypeId,
                SocieteId = societeId,
                RoleId = adminRoleId
            },
            new Utilisateur
            {
                Id = "user-john",
                Nom = "Ahmed Hajri",
                Email = "ahmed@projecthub.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword("User@123"),
                TypeUtilisateurId = "type-chef",
                SocieteId = societeId,
                RoleId = "role-chef"
            }
        );

        var moduleId = "module-proj";
        modelBuilder.Entity<Module>().HasData(
            new Module { Id = moduleId, Nom = "Projets" },
            new Module { Id = "module-user", Nom = "Utilisateurs" },
            new Module { Id = "module-task", Nom = "Tâches" },
            new Module { Id = "module-rh", Nom = "RH" },
            new Module { Id = "module-test", Nom = "Évaluations" }
        );

        // Seed some Test data
        var testId = "test-tech-1";
        modelBuilder.Entity<Test>().HasData(
            new Test
            {
                Id = testId,
                Titre = "Test Technique FullStack",
                Description = "Évaluation des compétences Angular & .NET",
                Categorie = "Technique",
                DureeMinutes = 45
            }
        );

        var q1Id = "q-1";
        modelBuilder.Entity<Question>().HasData(
            new Question { Id = q1Id, TestId = testId, Enonce = "Qu'est-ce que l'injection de dépendances ?", Points = 5 },
            new Question { Id = "q-2", TestId = testId, Enonce = "Différence entre Observable et Promise ?", Points = 5 }
        );

        modelBuilder.Entity<Option>().HasData(
            new Option { Id = "opt-1-1", QuestionId = q1Id, Texte = "Un pattern de design", EstCorrecte = true },
            new Option { Id = "opt-1-2", QuestionId = q1Id, Texte = "Une base de données", EstCorrecte = false }
        );

        // Seed Types Pointage
        modelBuilder.Entity<TypePointage>().HasData(
            new TypePointage { Id = "tp-pres", Nom = "Présence" },
            new TypePointage { Id = "tp-conge", Nom = "Congé" },
            new TypePointage { Id = "tp-abs", Nom = "Absence" }
        );
    }
}
