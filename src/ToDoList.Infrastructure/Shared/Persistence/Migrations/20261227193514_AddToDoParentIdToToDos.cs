using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoList.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddToDoParentIdToToDos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ToDoParentId",
                table: "ToDos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToDos_ToDoParentId",
                table: "ToDos",
                column: "ToDoParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDos_ToDos_ToDoParentId",
                table: "ToDos",
                column: "ToDoParentId",
                principalTable: "ToDos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDos_ToDos_ToDoParentId",
                table: "ToDos");

            migrationBuilder.DropIndex(
                name: "IX_ToDos_ToDoParentId",
                table: "ToDos");

            migrationBuilder.DropColumn(
                name: "ToDoParentId",
                table: "ToDos");
        }
    }
}
