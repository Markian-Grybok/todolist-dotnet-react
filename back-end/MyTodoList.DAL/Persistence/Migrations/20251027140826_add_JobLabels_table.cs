using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTodoList.DAL.Migrations
{
    /// <inheritdoc />
    public partial class add_JobLabels_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobLabel");

            migrationBuilder.CreateTable(
                name: "JobLabels",
                schema: "job",
                columns: table => new
                {
                    JobId = table.Column<int>(type: "int", nullable: false),
                    LabelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobLabels", x => new { x.JobId, x.LabelId });
                    table.ForeignKey(
                        name: "FK_JobLabels_jobs_JobId",
                        column: x => x.JobId,
                        principalSchema: "job",
                        principalTable: "jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobLabels_labels_LabelId",
                        column: x => x.LabelId,
                        principalSchema: "label",
                        principalTable: "labels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobLabels_JobId_LabelId",
                schema: "job",
                table: "JobLabels",
                columns: new[] { "JobId", "LabelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobLabels_LabelId",
                schema: "job",
                table: "JobLabels",
                column: "LabelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobLabels",
                schema: "job");

            migrationBuilder.CreateTable(
                name: "JobLabel",
                columns: table => new
                {
                    JobsId = table.Column<int>(type: "int", nullable: false),
                    LabelsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobLabel", x => new { x.JobsId, x.LabelsId });
                    table.ForeignKey(
                        name: "FK_JobLabel_jobs_JobsId",
                        column: x => x.JobsId,
                        principalSchema: "job",
                        principalTable: "jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobLabel_labels_LabelsId",
                        column: x => x.LabelsId,
                        principalSchema: "label",
                        principalTable: "labels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobLabel_LabelsId",
                table: "JobLabel",
                column: "LabelsId");
        }
    }
}
