using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectHub.API.Migrations
{
    /// <inheritdoc />
    public partial class AddChatAndTacheUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Utilisateurs_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Utilisateurs_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ReceiverId",
                table: "ChatMessages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages",
                column: "SenderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.UpdateData(
                table: "Societes",
                keyColumn: "Id",
                keyValue: "societe-main",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 3, 10, 11, 463, DateTimeKind.Utc).AddTicks(3179));

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-admin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 10, 11, 626, DateTimeKind.Utc).AddTicks(9539), "$2a$11$0h0ExpBUSLWIUXLFXWxT8OHsPWlUA3vKmY295stclIbyu1FBqXKtW" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-john",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 10, 11, 743, DateTimeKind.Utc).AddTicks(924), "$2a$11$SmmjaXOmkWXxD/npsHEoQuhoNBAW8pVdZE0MocifY8uOudw2q0r3q" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-superadmin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 3, 10, 11, 463, DateTimeKind.Utc).AddTicks(4753), "$2a$11$wuIZCQghRN7zyECgab/ju.pccOucHYbwRR.8cjnW9UYp3inmwq4ze" });
        }
    }
}
