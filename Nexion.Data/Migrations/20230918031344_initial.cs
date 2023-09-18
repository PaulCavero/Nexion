using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexion.Data.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bill",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Period = table.Column<string>(type: "TEXT", unicode: false, maxLength: 6, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    DateModified = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModifiedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Bill__3213E83FC459F805", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    DateModified = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModifiedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Client__3213E83F9852CE71", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Client_Bill",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    id_Client = table.Column<int>(type: "INTEGER", nullable: false),
                    id_Bill = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(16, 2)", nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, defaultValueSql: "('Pending')"),
                    Invoice_Paid = table.Column<DateTime>(type: "datetime", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    DateModified = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModifiedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Client_B__3213E83FC506EC68", x => x.id);
                    table.ForeignKey(
                        name: "FK__Client_Bi__id_Bi__3E52440B",
                        column: x => x.id_Bill,
                        principalTable: "Bill",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK__Client_Bi__id_Cl__3D5E1FD2",
                        column: x => x.id_Client,
                        principalTable: "Client",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Client_Bill_id_Bill",
                table: "Client_Bill",
                column: "id_Bill");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Bill_id_Client",
                table: "Client_Bill",
                column: "id_Client");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Client_Bill");

            migrationBuilder.DropTable(
                name: "Bill");

            migrationBuilder.DropTable(
                name: "Client");
        }
    }
}
