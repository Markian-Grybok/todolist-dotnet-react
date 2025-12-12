using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTodoList.DAL.Migrations
{
    /// <inheritdoc />
    public partial class add_indexes_to_tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_jobs_ColumnId",
                schema: "job",
                table: "jobs");

            migrationBuilder.EnsureSchema(
                name: "comment");

            migrationBuilder.RenameTable(
                name: "comments",
                schema: "task",
                newName: "comments",
                newSchema: "comment");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                schema: "label",
                table: "labels",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_jobs_ColumnId_Position",
                schema: "job",
                table: "jobs",
                columns: new[] { "ColumnId", "Position" });

            migrationBuilder.CreateIndex(
                name: "IX_columns_Position",
                schema: "column",
                table: "columns",
                column: "Position");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_jobs_ColumnId_Position",
                schema: "job",
                table: "jobs");

            migrationBuilder.DropIndex(
                name: "IX_columns_Position",
                schema: "column",
                table: "columns");

            migrationBuilder.EnsureSchema(
                name: "task");

            migrationBuilder.RenameTable(
                name: "comments",
                schema: "comment",
                newName: "comments",
                newSchema: "task");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                schema: "label",
                table: "labels",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_jobs_ColumnId",
                schema: "job",
                table: "jobs",
                column: "ColumnId");
        }
    }
}
