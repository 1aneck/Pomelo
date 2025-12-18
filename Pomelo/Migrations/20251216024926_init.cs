using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pomelo.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pickers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pickers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pomelos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pomelos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PickerPomelo",
                columns: table => new
                {
                    PickersId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PomelosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickerPomelo", x => new { x.PickersId, x.PomelosId });
                    table.ForeignKey(
                        name: "FK_PickerPomelo_Pickers_PickersId",
                        column: x => x.PickersId,
                        principalTable: "Pickers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PickerPomelo_Pomelos_PomelosId",
                        column: x => x.PomelosId,
                        principalTable: "Pomelos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wedges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PomeloId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickerId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wedges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wedges_Pickers_PickerId",
                        column: x => x.PickerId,
                        principalTable: "Pickers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Wedges_Pomelos_PomeloId",
                        column: x => x.PomeloId,
                        principalTable: "Pomelos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PickerPomelo_PomelosId",
                table: "PickerPomelo",
                column: "PomelosId");

            migrationBuilder.CreateIndex(
                name: "IX_Wedges_PickerId",
                table: "Wedges",
                column: "PickerId");

            migrationBuilder.CreateIndex(
                name: "IX_Wedges_PomeloId",
                table: "Wedges",
                column: "PomeloId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PickerPomelo");

            migrationBuilder.DropTable(
                name: "Wedges");

            migrationBuilder.DropTable(
                name: "Pickers");

            migrationBuilder.DropTable(
                name: "Pomelos");
        }
    }
}
