using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTodoList.DAL.Migrations
{
    /// <inheritdoc />
    public partial class change_nameOfTableAndSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comments_tasks_JobId",
                schema: "task",
                table: "comments");

            migrationBuilder.DropForeignKey(
                name: "FK_JobLabel_tasks_JobsId",
                table: "JobLabel");

            migrationBuilder.DropForeignKey(
                name: "FK_tasks_columns_ColumnId",
                schema: "task",
                table: "tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tasks",
                schema: "task",
                table: "tasks");

            migrationBuilder.EnsureSchema(
                name: "job");

            migrationBuilder.RenameTable(
                name: "tasks",
                schema: "task",
                newName: "jobs",
                newSchema: "job");

            migrationBuilder.RenameIndex(
                name: "IX_tasks_ColumnId",
                schema: "job",
                table: "jobs",
                newName: "IX_jobs_ColumnId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_jobs",
                schema: "job",
                table: "jobs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_comments_jobs_JobId",
                schema: "task",
                table: "comments",
                column: "JobId",
                principalSchema: "job",
                principalTable: "jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobLabel_jobs_JobsId",
                table: "JobLabel",
                column: "JobsId",
                principalSchema: "job",
                principalTable: "jobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_jobs_columns_ColumnId",
                schema: "job",
                table: "jobs",
                column: "ColumnId",
                principalSchema: "column",
                principalTable: "columns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comments_jobs_JobId",
                schema: "task",
                table: "comments");

            migrationBuilder.DropForeignKey(
                name: "FK_JobLabel_jobs_JobsId",
                table: "JobLabel");

            migrationBuilder.DropForeignKey(
                name: "FK_jobs_columns_ColumnId",
                schema: "job",
                table: "jobs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_jobs",
                schema: "job",
                table: "jobs");

            migrationBuilder.RenameTable(
                name: "jobs",
                schema: "job",
                newName: "tasks",
                newSchema: "task");

            migrationBuilder.RenameIndex(
                name: "IX_jobs_ColumnId",
                schema: "task",
                table: "tasks",
                newName: "IX_tasks_ColumnId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tasks",
                schema: "task",
                table: "tasks",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_comments_tasks_JobId",
                schema: "task",
                table: "comments",
                column: "JobId",
                principalSchema: "task",
                principalTable: "tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_JobLabel_tasks_JobsId",
                table: "JobLabel",
                column: "JobsId",
                principalSchema: "task",
                principalTable: "tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_columns_ColumnId",
                schema: "task",
                table: "tasks",
                column: "ColumnId",
                principalSchema: "column",
                principalTable: "columns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
