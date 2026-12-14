using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214142434_AddVaccinations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Vaccinations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PetId = table.Column<Guid>(type: "uuid", nullable: false),
                VaccineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                VaccinationType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                AdministeredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                NextDueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                VeterinarianId = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vaccinations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vaccinations_AspNetUsers_VeterinarianId",
                    column: x => x.VeterinarianId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Vaccinations_Pets_PetId",
                    column: x => x.PetId,
                    principalTable: "Pets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Vaccinations_AdministeredAt",
            table: "Vaccinations",
            column: "AdministeredAt");

        migrationBuilder.CreateIndex(
            name: "IX_Vaccinations_NextDueDate",
            table: "Vaccinations",
            column: "NextDueDate");

        migrationBuilder.CreateIndex(
            name: "IX_Vaccinations_PetId",
            table: "Vaccinations",
            column: "PetId");

        migrationBuilder.CreateIndex(
            name: "IX_Vaccinations_PetId_NextDueDate",
            table: "Vaccinations",
            columns: new[] { "PetId", "NextDueDate" });

        migrationBuilder.CreateIndex(
            name: "IX_Vaccinations_VeterinarianId",
            table: "Vaccinations",
            column: "VeterinarianId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Vaccinations");
    }
}
