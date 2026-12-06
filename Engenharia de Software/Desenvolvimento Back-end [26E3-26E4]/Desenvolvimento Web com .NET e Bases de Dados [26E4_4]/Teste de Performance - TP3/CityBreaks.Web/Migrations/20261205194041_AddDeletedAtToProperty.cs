using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CityBreaks.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddDeletedAtToProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "deleted_at",
                table: "Properties",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Properties",
                keyColumn: "id",
                keyValue: 1,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "Properties",
                keyColumn: "id",
                keyValue: 2,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "Properties",
                keyColumn: "id",
                keyValue: 3,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "Properties",
                keyColumn: "id",
                keyValue: 4,
                column: "deleted_at",
                value: null);

            migrationBuilder.UpdateData(
                table: "Properties",
                keyColumn: "id",
                keyValue: 5,
                column: "deleted_at",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deleted_at",
                table: "Properties");
        }
    }
}
