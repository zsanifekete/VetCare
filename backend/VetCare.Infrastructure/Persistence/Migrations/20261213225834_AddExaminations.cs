using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213225834_AddExaminations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Examinations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PetId = table.Column<Guid>(type: "uuid", nullable: false),
                VeterinarianId = table.Column<string>(type: "text", nullable: false),
                ExaminationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExaminationType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Diagnosis = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                Treatment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Examinations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Examinations_AspNetUsers_VeterinarianId",
                    column: x => x.VeterinarianId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Examinations_Pets_PetId",
                    column: x => x.PetId,
                    principalTable: "Pets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Examinations_ExaminationDate",
            table: "Examinations",
            column: "ExaminationDate");

        migrationBuilder.CreateIndex(
            name: "IX_Examinations_PetId",
            table: "Examinations",
            column: "PetId");

        migrationBuilder.CreateIndex(
            name: "IX_Examinations_VeterinarianId",
            table: "Examinations",
            column: "VeterinarianId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Examinations");
    }
}
