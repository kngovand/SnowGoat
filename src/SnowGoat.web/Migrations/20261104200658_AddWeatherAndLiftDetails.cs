using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SnowGoat.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddWeatherAndLiftDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiftDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResortId = table.Column<int>(type: "integer", nullable: false),
                    TotalLifts = table.Column<int>(type: "integer", nullable: true),
                    OpenLifts = table.Column<int>(type: "integer", nullable: true),
                    ClosedLifts = table.Column<int>(type: "integer", nullable: true),
                    ObservedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiftDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiftDetails_Resorts_ResortId",
                        column: x => x.ResortId,
                        principalTable: "Resorts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WeatherConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResortId = table.Column<int>(type: "integer", nullable: false),
                    TemperatureFahrenheit = table.Column<double>(type: "double precision", nullable: true),
                    Forecast = table.Column<string>(type: "text", nullable: true),
                    BaseDepth = table.Column<int>(type: "integer", nullable: true),
                    SnowfallLast24Hours = table.Column<double>(type: "double precision", nullable: true),
                    SnowfallLast48Hours = table.Column<double>(type: "double precision", nullable: true),
                    SnowfallLast7Days = table.Column<double>(type: "double precision", nullable: false),
                    ObservedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeatherConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeatherConditions_Resorts_ResortId",
                        column: x => x.ResortId,
                        principalTable: "Resorts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiftDetails_ResortId",
                table: "LiftDetails",
                column: "ResortId");

            migrationBuilder.CreateIndex(
                name: "IX_WeatherConditions_ResortId",
                table: "WeatherConditions",
                column: "ResortId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiftDetails");

            migrationBuilder.DropTable(
                name: "WeatherConditions");
        }
    }
}
