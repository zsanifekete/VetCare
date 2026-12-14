
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

public partial class _20261214151225_RemoveLegacyPetSpeciesAndBreed : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Breed",
            table: "Pets");

        migrationBuilder.DropColumn(
            name: "Species",
            table: "Pets");

        migrationBuilder.AlterColumn<Guid>(
            name: "SpeciesId",
            table: "Pets",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "SpeciesId",
            table: "Pets",
            type: "uuid",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.AddColumn<string>(
            name: "Breed",
            table: "Pets",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Species",
            table: "Pets",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");
    }
}
