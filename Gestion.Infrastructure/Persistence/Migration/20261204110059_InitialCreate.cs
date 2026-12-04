using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gestion.Infrastructure.Persistence.Migration;

/// <inheritdoc />
public partial class _20261204110059_InitialCreate : Microsoft.EntityFrameworkCore.Migrations.Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Ingredient",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                Types = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredient", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Recette",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Instructions = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recette", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Plat",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RecettesId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Price = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Plat", x => x.Id);
                table.ForeignKey(
                    name: "FK_Plat_Recette_RecettesId",
                    column: x => x.RecettesId,
                    principalTable: "Recette",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RecetteIngredients",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RecetteId = table.Column<Guid>(type: "uuid", nullable: false),
                IngredientId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecetteIngredients", x => x.Id);
                table.ForeignKey(
                    name: "FK_RecetteIngredients_Ingredient_IngredientId",
                    column: x => x.IngredientId,
                    principalTable: "Ingredient",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RecetteIngredients_Recette_RecetteId",
                    column: x => x.RecetteId,
                    principalTable: "Recette",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Plat_RecettesId",
            table: "Plat",
            column: "RecettesId");

        migrationBuilder.CreateIndex(
            name: "IX_RecetteIngredients_IngredientId",
            table: "RecetteIngredients",
            column: "IngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_RecetteIngredients_RecetteId",
            table: "RecetteIngredients",
            column: "RecetteId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Plat");

        migrationBuilder.DropTable(
            name: "RecetteIngredients");

        migrationBuilder.DropTable(
            name: "Ingredient");

        migrationBuilder.DropTable(
            name: "Recette");
    }
}
