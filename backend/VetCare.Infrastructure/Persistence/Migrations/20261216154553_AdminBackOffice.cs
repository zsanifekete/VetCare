using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216154553_AdminBackOffice : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AuditLogEntries",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ActorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                ActorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EntityId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogEntries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ClinicSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                ClinicName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                PhoneNumber = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                Website = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                OpeningHours = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                TimeZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClinicSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ServiceOfferings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceOfferings", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogEntries_CreatedAt",
            table: "AuditLogEntries",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogEntries_EntityType_EntityId",
            table: "AuditLogEntries",
            columns: new[] { "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOfferings_IsActive",
            table: "ServiceOfferings",
            column: "IsActive");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceOfferings_Name",
            table: "ServiceOfferings",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuditLogEntries");

        migrationBuilder.DropTable(
            name: "ClinicSettings");

        migrationBuilder.DropTable(
            name: "ServiceOfferings");
    }
}
