using Microsoft.EntityFrameworkCore.Migrations;

namespace BeFit.Data;

// Sample accounts and the owners of the sample sessions from DemoData.cs.
// Every account has the password Haslo123! - admin@befit.pl is an administrator, anna@befit.pl and jan@befit.pl train.
// Sessions 2000-2999 go to Jan, all the others (also the ones added during the classes) to Anna.
public static class DemoOwners
{
    private const string PasswordHash = "AQAAAAIAAYagAAAAEBIwWpSo5g658vqQMfmCgZ45Qc/1KzK0UERjJqxyLhS/+UWxxsj80ZEt6PpAVw9ALA==";
    private const string AdministratorRoleId = "5d1f3a52-0b0e-4b8f-9a63-0f5d0c4a7e21";
    private const string AdminId = "8e1f2a3b-0001-4c5d-9e6f-7a8b9c0d1e01";
    private const string AnnaId = "8e1f2a3b-0002-4c5d-9e6f-7a8b9c0d1e02";
    private const string JanId = "8e1f2a3b-0003-4c5d-9e6f-7a8b9c0d1e03";

    public static void Up(MigrationBuilder migrationBuilder)
    {
        AddUser(migrationBuilder, AdminId, "admin@befit.pl");
        AddUser(migrationBuilder, AnnaId, "anna@befit.pl");
        AddUser(migrationBuilder, JanId, "jan@befit.pl");
        migrationBuilder.Sql($"INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES ('{AdminId}', '{AdministratorRoleId}');");

        migrationBuilder.Sql($"UPDATE Sessions SET CreatedById = CASE WHEN Id BETWEEN 2000 AND 2999 THEN '{JanId}' ELSE '{AnnaId}' END;");
    }

    public static void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE Sessions SET CreatedById = NULL;");
        migrationBuilder.Sql($"DELETE FROM AspNetUserRoles WHERE UserId = '{AdminId}';");
        migrationBuilder.Sql($"DELETE FROM AspNetUsers WHERE Id IN ('{AdminId}', '{AnnaId}', '{JanId}');");
    }

    private static void AddUser(MigrationBuilder migrationBuilder, string id, string email)
    {
        var normalized = email.ToUpperInvariant();
        migrationBuilder.Sql($"""
            INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash,
                SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
            VALUES ('{id}', '{email}', '{normalized}', '{email}', '{normalized}', 1, '{PasswordHash}',
                '{id.Replace("-", "").ToUpperInvariant()}', '{id}', 0, 0, 1, 0);
            """);
    }
}
