using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLThuvien.Migrations.Domain
{
    /// <inheritdoc />
    public partial class AddPhongColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Phong",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoaiPhong",
                table: "Phong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TrangThai",
                table: "Phong",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Phong");

            migrationBuilder.DropColumn(
                name: "LoaiPhong",
                table: "Phong");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "Phong");
        }
    }
}
