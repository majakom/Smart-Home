using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHome.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAirQuality : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "air_quality_measurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceMessageId = table.Column<long>(type: "bigint", nullable: false),
                    SensorId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasuredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceivedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Pm25MicrogramsPerCubicMeter = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: true),
                    Pm10MicrogramsPerCubicMeter = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_air_quality_measurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_air_quality_measurements_sensors_SensorId",
                        column: x => x.SensorId,
                        principalTable: "sensors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_air_quality_measurements_SensorId_MeasuredAtUtc",
                table: "air_quality_measurements",
                columns: new[] { "SensorId", "MeasuredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_air_quality_measurements_SensorId_SourceMessageId",
                table: "air_quality_measurements",
                columns: new[] { "SensorId", "SourceMessageId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "air_quality_measurements");
        }
    }
}
