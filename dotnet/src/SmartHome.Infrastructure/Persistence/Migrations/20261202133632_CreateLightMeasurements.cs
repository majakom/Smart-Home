using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateLightMeasurements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "light_measurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceMessageId = table.Column<long>(type: "bigint", nullable: false),
                    SensorId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasuredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceivedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IlluminanceLux = table.Column<decimal>(type: "numeric(11,5)", precision: 11, scale: 5, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_light_measurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_light_measurements_sensors_SensorId",
                        column: x => x.SensorId,
                        principalTable: "sensors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_light_measurements_SensorId_MeasuredAtUtc",
                table: "light_measurements",
                columns: new[] { "SensorId", "MeasuredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_light_measurements_SensorId_SourceMessageId",
                table: "light_measurements",
                columns: new[] { "SensorId", "SourceMessageId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "light_measurements");
        }
    }
}
