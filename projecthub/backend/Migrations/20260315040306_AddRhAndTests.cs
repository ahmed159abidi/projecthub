using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRhAndTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Absences",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Justification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Justifie = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Absences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Absences_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conges",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conges_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Categorie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DureeMinutes = table.Column<int>(type: "int", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TestId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Enonce = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestPassations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TestId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UtilisateurId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestPassations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestPassations_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestPassations_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Options",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    QuestionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Texte = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstCorrecte = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Options_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Actif", "Nom" },
                values: new object[,]
                {
                    { "module-rh", true, "RH" },
                    { "module-test", true, "Évaluations" }
                });

            migrationBuilder.UpdateData(
                table: "Societes",
                keyColumn: "Id",
                keyValue: "societe-main",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 4, 3, 5, 974, DateTimeKind.Utc).AddTicks(4919));

            migrationBuilder.InsertData(
                table: "Tests",
                columns: new[] { "Id", "Actif", "Categorie", "CreatedAt", "Description", "DureeMinutes", "Titre" },
                values: new object[] { "test-tech-1", true, "Technique", new DateTime(2026, 3, 15, 4, 3, 6, 358, DateTimeKind.Utc).AddTicks(7495), "Évaluation des compétences Angular & .NET", 45, "Test Technique FullStack" });

            migrationBuilder.InsertData(
                table: "TypesPointage",
                columns: new[] { "Id", "Actif", "Description", "Nom" },
                values: new object[,]
                {
                    { "tp-abs", true, null, "Absence" },
                    { "tp-conge", true, null, "Congé" },
                    { "tp-pres", true, null, "Présence" }
                });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-admin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 3, 6, 136, DateTimeKind.Utc).AddTicks(9420), "$2a$11$ge5B2TeDIfNgV0athwVzbegoQH5TeMeW9TxzWsF.KTMZG0//mBY/W" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-john",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 3, 6, 247, DateTimeKind.Utc).AddTicks(4352), "$2a$11$5Ic61tmza2YEGFl5RWuTAOqYKlmVh.3ZgikYUufGfbXfZ9JLjCfg2" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-superadmin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 3, 5, 974, DateTimeKind.Utc).AddTicks(7051), "$2a$11$mWRvLXGDlP9FEHa.9OoAAuVlzvhxEzJxt1s18zUXIVYRez610FZJS" });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Enonce", "Points", "TestId" },
                values: new object[,]
                {
                    { "q-1", "Qu'est-ce que l'injection de dépendances ?", 5, "test-tech-1" },
                    { "q-2", "Différence entre Observable et Promise ?", 5, "test-tech-1" }
                });

            migrationBuilder.InsertData(
                table: "Options",
                columns: new[] { "Id", "EstCorrecte", "QuestionId", "Texte" },
                values: new object[,]
                {
                    { "opt-1-1", true, "q-1", "Un pattern de design" },
                    { "opt-1-2", false, "q-1", "Une base de données" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Absences_UtilisateurId",
                table: "Absences",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Conges_UtilisateurId",
                table: "Conges",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UtilisateurId",
                table: "Notifications",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Options_QuestionId",
                table: "Options",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_TestId",
                table: "Questions",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPassations_TestId",
                table: "TestPassations",
                column: "TestId");

            migrationBuilder.CreateIndex(
                name: "IX_TestPassations_UtilisateurId",
                table: "TestPassations",
                column: "UtilisateurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Absences");

            migrationBuilder.DropTable(
                name: "Conges");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Options");

            migrationBuilder.DropTable(
                name: "TestPassations");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Tests");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: "module-rh");

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: "module-test");

            migrationBuilder.DeleteData(
                table: "TypesPointage",
                keyColumn: "Id",
                keyValue: "tp-abs");

            migrationBuilder.DeleteData(
                table: "TypesPointage",
                keyColumn: "Id",
                keyValue: "tp-conge");

            migrationBuilder.DeleteData(
                table: "TypesPointage",
                keyColumn: "Id",
                keyValue: "tp-pres");

            migrationBuilder.UpdateData(
                table: "Societes",
                keyColumn: "Id",
                keyValue: "societe-main",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 3, 56, 46, 760, DateTimeKind.Utc).AddTicks(9214));

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-admin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 56, 46, 922, DateTimeKind.Utc).AddTicks(9834), "$2a$11$fMDB6Ii5ZBoE3Z1kzZWvheJtX6fetOouta70xHP/SOWamVpPlY29K" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-john",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 56, 47, 39, DateTimeKind.Utc).AddTicks(9114), "$2a$11$PcF2yy78tEmzjoRJq8hpieCHsqr9IV0.fXnm5FTNBEVoBbknUl7l." });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-superadmin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 56, 46, 761, DateTimeKind.Utc).AddTicks(755), "$2a$11$dKO8L9jXrmGtesJR9j57duwkHug6SJExTILsz232svcFj90z0ga4C" });
        }
    }
}
