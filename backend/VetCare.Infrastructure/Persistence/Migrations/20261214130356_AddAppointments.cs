using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214130356_AddAppointments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PetId = table.Column<Guid>(type: "uuid", nullable: false),
                VeterinarianId = table.Column<string>(type: "text", nullable: false),
                StartAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                EndAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AppointmentType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointments_AspNetUsers_VeterinarianId",
                    column: x => x.VeterinarianId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Appointments_Pets_PetId",
                    column: x => x.PetId,
                    principalTable: "Pets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_PetId",
            table: "Appointments",
            column: "PetId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_StartAt",
            table: "Appointments",
            column: "StartAt");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_Status",
            table: "Appointments",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_VeterinarianId",
            table: "Appointments",
            column: "VeterinarianId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");
    }
}
