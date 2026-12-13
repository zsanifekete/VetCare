using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213172240_AddPetEntity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Pets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Species = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Breed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                Weight = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                Color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                MicrochipNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pets_AspNetUsers_OwnerId",
                    column: x => x.OwnerId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Pets_MicrochipNumber",
            table: "Pets",
            column: "MicrochipNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Pets_OwnerId",
            table: "Pets",
            column: "OwnerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Pets");
    }
}
