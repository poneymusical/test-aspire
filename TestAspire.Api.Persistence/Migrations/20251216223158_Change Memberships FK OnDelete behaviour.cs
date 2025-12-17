using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAspire.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMembershipsFKOnDeletebehaviour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Membership_Department_DepartmentId",
                table: "Membership");

            migrationBuilder.DropForeignKey(
                name: "FK_Membership_Person_PersonId",
                table: "Membership");

            migrationBuilder.AddForeignKey(
                name: "FK_Membership_Department_DepartmentId",
                table: "Membership",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Membership_Person_PersonId",
                table: "Membership",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Membership_Department_DepartmentId",
                table: "Membership");

            migrationBuilder.DropForeignKey(
                name: "FK_Membership_Person_PersonId",
                table: "Membership");

            migrationBuilder.AddForeignKey(
                name: "FK_Membership_Department_DepartmentId",
                table: "Membership",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Membership_Person_PersonId",
                table: "Membership",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
