using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Garage.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlitePersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Floors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Floors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    FloorEntityId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bays_Floors_FloorEntityId",
                        column: x => x.FloorEntityId,
                        principalTable: "Floors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSpots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SpotId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    SpotNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    SpotSize = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    HasEvCharger = table.Column<bool>(type: "INTEGER", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    BayEntityId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSpots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParkingSpots_Bays_BayEntityId",
                        column: x => x.BayEntityId,
                        principalTable: "Bays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LicensePlateNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CheckInTimestamp = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    CheckOutTimestamp = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    CarSize = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    RequiresEvCharging = table.Column<bool>(type: "INTEGER", nullable: false),
                    TotalFee = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    ParkingSpotEntityId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParkingSessions_ParkingSpots_ParkingSpotEntityId",
                        column: x => x.ParkingSpotEntityId,
                        principalTable: "ParkingSpots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bays_FloorEntityId_Name",
                table: "Bays",
                columns: new[] { "FloorEntityId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Floors_Name",
                table: "Floors",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_CheckInTimestamp",
                table: "ParkingSessions",
                column: "CheckInTimestamp");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_LicensePlateNumber",
                table: "ParkingSessions",
                column: "LicensePlateNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_LicensePlateNumber_CheckOutTimestamp",
                table: "ParkingSessions",
                columns: new[] { "LicensePlateNumber", "CheckOutTimestamp" },
                unique: true,
                filter: "\"CheckOutTimestamp\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSessions_ParkingSpotEntityId_CheckOutTimestamp",
                table: "ParkingSessions",
                columns: new[] { "ParkingSpotEntityId", "CheckOutTimestamp" },
                unique: true,
                filter: "\"CheckOutTimestamp\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpots_BayEntityId_SpotNumber",
                table: "ParkingSpots",
                columns: new[] { "BayEntityId", "SpotNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpots_SpotId",
                table: "ParkingSpots",
                column: "SpotId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpots_Status_SpotSize_HasEvCharger",
                table: "ParkingSpots",
                columns: new[] { "Status", "SpotSize", "HasEvCharger" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParkingSessions");

            migrationBuilder.DropTable(
                name: "ParkingSpots");

            migrationBuilder.DropTable(
                name: "Bays");

            migrationBuilder.DropTable(
                name: "Floors");
        }
    }
}
