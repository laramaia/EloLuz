using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RedeLuz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizzesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Classroom",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CouncilAcronym",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CouncilState",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "InstitutionalCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LicenseNumber",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "AtualizadoPor",
                table: "Users",
                type: "text",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicProfileId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataNascimento",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "SpecialistProfileId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicProfileId",
                table: "Classrooms",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AtualizadoEm",
                table: "Classrooms",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AtualizadoPor",
                table: "Classrooms",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CriadoEm",
                table: "Classrooms",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "AcademicProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InstitutionalCode = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false),
                    QuestionMediaUrl = table.Column<string>(type: "text", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtualizadoPor = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpecialistProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LicenseNumber = table.Column<string>(type: "text", nullable: false),
                    CouncilAcronym = table.Column<string>(type: "text", nullable: false),
                    CouncilState = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialistProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuizOption",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizzId1 = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizzId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizOption", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuizOption_Quizzes_QuizzId",
                        column: x => x.QuizzId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuizOption_Quizzes_QuizzId1",
                        column: x => x.QuizzId1,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_AcademicProfileId",
                table: "Users",
                column: "AcademicProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_SpecialistProfileId",
                table: "Users",
                column: "SpecialistProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_AcademicProfileId",
                table: "Classrooms",
                column: "AcademicProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_Name",
                table: "Classrooms",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizOption_QuizzId",
                table: "QuizOption",
                column: "QuizzId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizOption_QuizzId1",
                table: "QuizOption",
                column: "QuizzId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_AcademicProfiles_AcademicProfileId",
                table: "Classrooms",
                column: "AcademicProfileId",
                principalTable: "AcademicProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_AcademicProfiles_AcademicProfileId",
                table: "Users",
                column: "AcademicProfileId",
                principalTable: "AcademicProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_SpecialistProfiles_SpecialistProfileId",
                table: "Users",
                column: "SpecialistProfileId",
                principalTable: "SpecialistProfiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_AcademicProfiles_AcademicProfileId",
                table: "Classrooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_AcademicProfiles_AcademicProfileId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_SpecialistProfiles_SpecialistProfileId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "AcademicProfiles");

            migrationBuilder.DropTable(
                name: "QuizOption");

            migrationBuilder.DropTable(
                name: "SpecialistProfiles");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_Users_AcademicProfileId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_SpecialistProfileId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Username",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_AcademicProfileId",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_Name",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "AcademicProfileId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DataNascimento",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SpecialistProfileId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AcademicProfileId",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "AtualizadoEm",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "AtualizadoPor",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "CriadoEm",
                table: "Classrooms");

            migrationBuilder.AlterColumn<DateTime>(
                name: "AtualizadoPor",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "Classroom",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CouncilAcronym",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CouncilState",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstitutionalCode",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LicenseNumber",
                table: "Users",
                type: "text",
                nullable: true);
        }
    }
}
