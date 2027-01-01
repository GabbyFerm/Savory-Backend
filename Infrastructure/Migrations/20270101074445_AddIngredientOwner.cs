using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIngredientOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Every ingredient that already exists gets an empty OwnerId, which means shared
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "Ingredients",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_OwnerId",
                table: "Ingredients",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_AspNetUsers_OwnerId",
                table: "Ingredients",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_AspNetUsers_OwnerId",
                table: "Ingredients");

            migrationBuilder.DropIndex(
                name: "IX_Ingredients_OwnerId",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Ingredients");
        }
    }
}
