using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arsiv.Data.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Etiketler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiketler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Koleksiyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Koleksiyonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DosyaYolu = table.Column<string>(type: "TEXT", nullable: false),
                    Boyut = table.Column<long>(type: "INTEGER", nullable: false),
                    EklenmeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    KoleksiyonId = table.Column<int>(type: "INTEGER", nullable: true),
                    MedyaTipi = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    SayfaSayisi = table.Column<int>(type: "INTEGER", nullable: true),
                    Genislik = table.Column<int>(type: "INTEGER", nullable: true),
                    Yukseklik = table.Column<int>(type: "INTEGER", nullable: true),
                    Sure = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                    Video_Sure = table.Column<TimeSpan>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medyalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Medyalar_Koleksiyonlar_KoleksiyonId",
                        column: x => x.KoleksiyonId,
                        principalTable: "Koleksiyonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MedyaEtiketler",
                columns: table => new
                {
                    MedyaId = table.Column<int>(type: "INTEGER", nullable: false),
                    EtiketId = table.Column<int>(type: "INTEGER", nullable: false),
                    YapayZekaMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedyaEtiketler", x => new { x.MedyaId, x.EtiketId });
                    table.ForeignKey(
                        name: "FK_MedyaEtiketler_Etiketler_EtiketId",
                        column: x => x.EtiketId,
                        principalTable: "Etiketler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedyaEtiketler_Medyalar_MedyaId",
                        column: x => x.MedyaId,
                        principalTable: "Medyalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "YapayZekaKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedyaId = table.Column<int>(type: "INTEGER", nullable: false),
                    IstekTuru = table.Column<string>(type: "TEXT", nullable: false),
                    Yanit = table.Column<string>(type: "TEXT", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YapayZekaKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YapayZekaKayitlari_Medyalar_MedyaId",
                        column: x => x.MedyaId,
                        principalTable: "Medyalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Etiketler_Ad",
                table: "Etiketler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedyaEtiketler_EtiketId",
                table: "MedyaEtiketler",
                column: "EtiketId");

            migrationBuilder.CreateIndex(
                name: "IX_Medyalar_KoleksiyonId",
                table: "Medyalar",
                column: "KoleksiyonId");

            migrationBuilder.CreateIndex(
                name: "IX_YapayZekaKayitlari_MedyaId",
                table: "YapayZekaKayitlari",
                column: "MedyaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedyaEtiketler");

            migrationBuilder.DropTable(
                name: "YapayZekaKayitlari");

            migrationBuilder.DropTable(
                name: "Etiketler");

            migrationBuilder.DropTable(
                name: "Medyalar");

            migrationBuilder.DropTable(
                name: "Koleksiyonlar");
        }
    }
}
