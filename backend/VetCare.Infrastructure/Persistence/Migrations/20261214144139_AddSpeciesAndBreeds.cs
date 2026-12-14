
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

public partial class _20261214144139_AddSpeciesAndBreeds : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "BreedId",
            table: "Pets",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SpeciesId",
            table: "Pets",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Species",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(
                    type: "character varying(100)",
                    maxLength: 100,
                    nullable: false),
                IsActive = table.Column<bool>(
                    type: "boolean",
                    nullable: false),
                CreatedAt = table.Column<DateTime>(
                    type: "timestamp with time zone",
                    nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Species", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Breeds",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SpeciesId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(
                    type: "character varying(150)",
                    maxLength: 150,
                    nullable: false),
                IsActive = table.Column<bool>(
                    type: "boolean",
                    nullable: false),
                CreatedAt = table.Column<DateTime>(
                    type: "timestamp with time zone",
                    nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Breeds", x => x.Id);

                table.ForeignKey(
                    name: "FK_Breeds_Species_SpeciesId",
                    column: x => x.SpeciesId,
                    principalTable: "Species",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Pets_BreedId",
            table: "Pets",
            column: "BreedId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_SpeciesId",
            table: "Pets",
            column: "SpeciesId");

        migrationBuilder.CreateIndex(
            name: "IX_Breeds_SpeciesId_Name",
            table: "Breeds",
            columns: new[] { "SpeciesId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Species_Name",
            table: "Species",
            column: "Name",
            unique: true);

        // Seed the species corresponding to the existing PetSpecies enum.
        migrationBuilder.Sql(
            """
            INSERT INTO "Species" ("Id", "Name", "IsActive", "CreatedAt")
            VALUES
                ('10000000-0000-0000-0000-000000000001', 'Dog', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000002', 'Cat', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000003', 'Rabbit', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000004', 'GuineaPig', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000005', 'Hamster', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000006', 'Bird', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000007', 'Reptile', TRUE, CURRENT_TIMESTAMP),
                ('10000000-0000-0000-0000-000000000008', 'Other', TRUE, CURRENT_TIMESTAMP);
            """);

        // Copy existing breed names into the normalized Breed table.
        // Names differing only in letter case are treated as the same breed.
        migrationBuilder.Sql(
            """
            INSERT INTO "Breeds"
                ("Id", "SpeciesId", "Name", "IsActive", "CreatedAt")
            SELECT
                gen_random_uuid(),
                s."Id",
                MIN(BTRIM(p."Breed")),
                TRUE,
                CURRENT_TIMESTAMP
            FROM "Pets" p
            INNER JOIN "Species" s
                ON s."Name" = p."Species"
            WHERE p."Breed" IS NOT NULL
                AND BTRIM(p."Breed") <> ''
            GROUP BY
                s."Id",
                LOWER(BTRIM(p."Breed"));
            """);

        // Assign the new SpeciesId to every existing pet.
        migrationBuilder.Sql(
            """
            UPDATE "Pets" p
            SET "SpeciesId" = s."Id"
            FROM "Species" s
            WHERE s."Name" = p."Species";
            """);

        // Assign the corresponding BreedId where the pet has a breed.
        migrationBuilder.Sql(
            """
            UPDATE "Pets" p
            SET "BreedId" = b."Id"
            FROM "Breeds" b
            WHERE p."SpeciesId" = b."SpeciesId"
                AND p."Breed" IS NOT NULL
                AND BTRIM(p."Breed") <> ''
                AND LOWER(BTRIM(p."Breed")) = LOWER(b."Name");
            """);

        migrationBuilder.AddForeignKey(
            name: "FK_Pets_Breeds_BreedId",
            table: "Pets",
            column: "BreedId",
            principalTable: "Breeds",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Pets_Species_SpeciesId",
            table: "Pets",
            column: "SpeciesId",
            principalTable: "Species",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Pets_Breeds_BreedId",
            table: "Pets");

        migrationBuilder.DropForeignKey(
            name: "FK_Pets_Species_SpeciesId",
            table: "Pets");

        migrationBuilder.DropTable(
            name: "Breeds");

        migrationBuilder.DropTable(
            name: "Species");

        migrationBuilder.DropIndex(
            name: "IX_Pets_BreedId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Pets_SpeciesId",
            table: "Pets");

        migrationBuilder.DropColumn(
            name: "BreedId",
            table: "Pets");

        migrationBuilder.DropColumn(
            name: "SpeciesId",
            table: "Pets");
    }
}
