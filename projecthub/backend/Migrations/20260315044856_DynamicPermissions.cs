using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectHub.API.Migrations
{
    /// <inheritdoc />
    public partial class DynamicPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanApproveConges",
                table: "TypesUtilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanCreateProject",
                table: "TypesUtilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanCreateTask",
                table: "TypesUtilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageRoles",
                table: "TypesUtilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageUsers",
                table: "TypesUtilisateurs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Societes",
                keyColumn: "Id",
                keyValue: "societe-main",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 4, 48, 55, 908, DateTimeKind.Utc).AddTicks(691));

            migrationBuilder.UpdateData(
                table: "Tests",
                keyColumn: "Id",
                keyValue: "test-tech-1",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 4, 48, 56, 296, DateTimeKind.Utc).AddTicks(4323));

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-admin",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { true, true, true, true, true });

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-chef",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { false, true, true, false, false });

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-dev",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { false, false, false, false, false });

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-superadmin",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { true, true, true, true, true });

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-test",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { false, false, false, false, false });

            migrationBuilder.UpdateData(
                table: "TypesUtilisateurs",
                keyColumn: "Id",
                keyValue: "type-user",
                columns: new[] { "CanApproveConges", "CanCreateProject", "CanCreateTask", "CanManageRoles", "CanManageUsers" },
                values: new object[] { false, false, false, false, false });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-admin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 48, 56, 71, DateTimeKind.Utc).AddTicks(1184), "$2a$11$wQIlpdGtgfL91gcKAKhyau/8S0d5zOEgGXZO9nL4zvxaT1mlMgpmm" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-john",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 48, 56, 184, DateTimeKind.Utc).AddTicks(1575), "$2a$11$tfIDDis.TPfqYgSPR0GWMeuX90SlHFXYMYc6w3G45VkGuqmTSMEBu" });

            migrationBuilder.UpdateData(
                table: "Utilisateurs",
                keyColumn: "Id",
                keyValue: "user-superadmin",
                columns: new[] { "CreatedAt", "MotDePasse" },
                values: new object[] { new DateTime(2026, 3, 15, 4, 48, 55, 908, DateTimeKind.Utc).AddTicks(2789), "$2a$11$qgPfRWUN7ttIJP9jOzNLperUfUVfqNV6cdJiuAlC8jVuPXMI2Q8SC" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanApproveConges",
                table: "TypesUtilisateurs");

            migrationBuilder.DropColumn(
                name: "CanCreateProject",
                table: "TypesUtilisateurs");

            migrationBuilder.DropColumn(
                name: "CanCreateTask",
                table: "TypesUtilisateurs");

            migrationBuilder.DropColumn(
                name: "CanManageRoles",
                table: "TypesUtilisateurs");

            migrationBuilder.DropColumn(
                name: "CanManageUsers",
                table: "TypesUtilisateurs");

            migrationBuilder.UpdateData(
                table: "Societes",
                keyColumn: "Id",
                keyValue: "societe-main",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 4, 3, 5, 974, DateTimeKind.Utc).AddTicks(4919));

            migrationBuilder.UpdateData(
                table: "Tests",
                keyColumn: "Id",
                keyValue: "test-tech-1",
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 4, 3, 6, 358, DateTimeKind.Utc).AddTicks(7495));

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
        }
    }
}
