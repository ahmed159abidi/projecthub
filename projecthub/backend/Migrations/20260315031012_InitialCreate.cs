using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectHub.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Societes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlanAbonnement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Societes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypesPointage",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypesPointage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypesUtilisateurs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypesUtilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModuleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permissions_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Permissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MotDePasse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cv = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeUtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SocieteId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Utilisateurs_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Utilisateurs_Societes_SocieteId",
                        column: x => x.SocieteId,
                        principalTable: "Societes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Utilisateurs_TypesUtilisateurs_TypeUtilisateurId",
                        column: x => x.TypeUtilisateurId,
                        principalTable: "TypesUtilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationsCandidat",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationsCandidat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationsCandidat_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pointages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TypeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HeureEntree = table.Column<TimeSpan>(type: "time", nullable: false),
                    HeureSortie = table.Column<TimeSpan>(type: "time", nullable: false),
                    Duree = table.Column<double>(type: "float", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pointages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pointages_TypesPointage_TypeId",
                        column: x => x.TypeId,
                        principalTable: "TypesPointage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pointages_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Projets",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priorite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projets_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MembresDuProjet",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProjetId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleProjet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembresDuProjet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MembresDuProjet_Projets_ProjetId",
                        column: x => x.ProjetId,
                        principalTable: "Projets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MembresDuProjet_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjetUtilisateurs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProjetId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjetUtilisateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjetUtilisateurs_Projets_ProjetId",
                        column: x => x.ProjetId,
                        principalTable: "Projets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjetUtilisateurs_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Taches",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProjetId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priorite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateLimite = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TempsEstime = table.Column<double>(type: "float", nullable: true),
                    TempsReel = table.Column<double>(type: "float", nullable: true),
                    DevComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Taches_Projets_ProjetId",
                        column: x => x.ProjetId,
                        principalTable: "Projets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attachements",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TacheId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProjetId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheminDuFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeDeFichier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachements_Taches_TacheId",
                        column: x => x.TacheId,
                        principalTable: "Taches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SousTaches",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TacheId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priorite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DevComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SousTaches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SousTaches_Taches_TacheId",
                        column: x => x.TacheId,
                        principalTable: "Taches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TacheAssignations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TacheId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TacheAssignations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TacheAssignations_Taches_TacheId",
                        column: x => x.TacheId,
                        principalTable: "Taches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TacheAssignations_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Actif", "Nom" },
                values: new object[,]
                {
                    { "module-proj", true, "Projets" },
                    { "module-task", true, "Tâches" },
                    { "module-user", true, "Utilisateurs" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Actif", "Nom" },
                values: new object[,]
                {
                    { "role-admin", true, "Administrateur" },
                    { "role-chef", true, "Chef de Projet" },
                    { "role-dev", true, "Développeur" },
                    { "role-user", true, "Utilisateur" }
                });

            migrationBuilder.InsertData(
                table: "Societes",
                columns: new[] { "Id", "Actif", "Address", "CreatedAt", "Nom", "PlanAbonnement" },
                values: new object[] { "societe-main", true, "Tunis, Tunisie", new DateTime(2026, 3, 15, 3, 10, 11, 463, DateTimeKind.Utc).AddTicks(3179), "ProjectHub Corp", "Enterprise" });

            migrationBuilder.InsertData(
                table: "TypesUtilisateurs",
                columns: new[] { "Id", "Actif", "Description", "Nom" },
                values: new object[,]
                {
                    { "type-admin", true, "Administrateur", "Admin" },
                    { "type-chef", true, "Chef de projet", "ChefProjet" },
                    { "type-dev", true, "Développeur", "Developer" },
                    { "type-superadmin", true, "Super administrateur système", "SuperAdmin" },
                    { "type-test", true, "Testeur", "Tester" },
                    { "type-user", true, "Candidat RH", "RH_Applicant" }
                });

            migrationBuilder.InsertData(
                table: "Utilisateurs",
                columns: new[] { "Id", "Actif", "CreatedAt", "Cv", "Email", "MotDePasse", "Nom", "RoleId", "SocieteId", "TypeUtilisateurId" },
                values: new object[,]
                {
                    { "user-admin", true, new DateTime(2026, 3, 15, 3, 10, 11, 626, DateTimeKind.Utc).AddTicks(9539), null, "admin@projecthub.com", "$2a$11$0h0ExpBUSLWIUXLFXWxT8OHsPWlUA3vKmY295stclIbyu1FBqXKtW", "Admin User", "role-admin", "societe-main", "type-admin" },
                    { "user-john", true, new DateTime(2026, 3, 15, 3, 10, 11, 743, DateTimeKind.Utc).AddTicks(924), null, "ahmed@projecthub.com", "$2a$11$SmmjaXOmkWXxD/npsHEoQuhoNBAW8pVdZE0MocifY8uOudw2q0r3q", "Ahmed Hajri", "role-chef", "societe-main", "type-chef" },
                    { "user-superadmin", true, new DateTime(2026, 3, 15, 3, 10, 11, 463, DateTimeKind.Utc).AddTicks(4753), null, "superadmin@projecthub.com", "$2a$11$wuIZCQghRN7zyECgab/ju.pccOucHYbwRR.8cjnW9UYp3inmwq4ze", "Super Admin", "role-admin", "societe-main", "type-superadmin" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsCandidat_UtilisateurId",
                table: "ApplicationsCandidat",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachements_TacheId",
                table: "Attachements",
                column: "TacheId");

            migrationBuilder.CreateIndex(
                name: "IX_MembresDuProjet_ProjetId",
                table: "MembresDuProjet",
                column: "ProjetId");

            migrationBuilder.CreateIndex(
                name: "IX_MembresDuProjet_UtilisateurId",
                table: "MembresDuProjet",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_ModuleId",
                table: "Permissions",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_RoleId",
                table: "Permissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Pointages_TypeId",
                table: "Pointages",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Pointages_UtilisateurId",
                table: "Pointages",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Projets_UtilisateurId",
                table: "Projets",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjetUtilisateurs_ProjetId",
                table: "ProjetUtilisateurs",
                column: "ProjetId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjetUtilisateurs_UtilisateurId",
                table: "ProjetUtilisateurs",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_SousTaches_TacheId",
                table: "SousTaches",
                column: "TacheId");

            migrationBuilder.CreateIndex(
                name: "IX_TacheAssignations_TacheId",
                table: "TacheAssignations",
                column: "TacheId");

            migrationBuilder.CreateIndex(
                name: "IX_TacheAssignations_UtilisateurId",
                table: "TacheAssignations",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Taches_ProjetId",
                table: "Taches",
                column: "ProjetId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Email",
                table: "Utilisateurs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_RoleId",
                table: "Utilisateurs",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_SocieteId",
                table: "Utilisateurs",
                column: "SocieteId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_TypeUtilisateurId",
                table: "Utilisateurs",
                column: "TypeUtilisateurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationsCandidat");

            migrationBuilder.DropTable(
                name: "Attachements");

            migrationBuilder.DropTable(
                name: "MembresDuProjet");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Pointages");

            migrationBuilder.DropTable(
                name: "ProjetUtilisateurs");

            migrationBuilder.DropTable(
                name: "SousTaches");

            migrationBuilder.DropTable(
                name: "TacheAssignations");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "TypesPointage");

            migrationBuilder.DropTable(
                name: "Taches");

            migrationBuilder.DropTable(
                name: "Projets");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Societes");

            migrationBuilder.DropTable(
                name: "TypesUtilisateurs");
        }
    }
}
