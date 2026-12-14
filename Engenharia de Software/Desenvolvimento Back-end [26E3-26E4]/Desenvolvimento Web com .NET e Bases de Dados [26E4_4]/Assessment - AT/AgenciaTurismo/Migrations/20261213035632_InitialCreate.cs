using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgenciaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    data_cadastro = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PacotesTuristicos",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    titulo = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    data_inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    quantidade_dias = table.Column<int>(type: "INTEGER", nullable: false),
                    capacidade_maxima = table.Column<int>(type: "INTEGER", nullable: false),
                    preco = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacotesTuristicos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PaisesDestino",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    codigo_iso = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaisesDestino", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    cliente_id = table.Column<int>(type: "INTEGER", nullable: false),
                    pacote_turistico_id = table.Column<int>(type: "INTEGER", nullable: false),
                    data_reserva = table.Column<DateTime>(type: "TEXT", nullable: false),
                    contato_emergencia = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.id);
                    table.ForeignKey(
                        name: "FK_Reservas_Clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "Clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservas_PacotesTuristicos_pacote_turistico_id",
                        column: x => x.pacote_turistico_id,
                        principalTable: "PacotesTuristicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CidadesDestino",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    pais_destino_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CidadesDestino", x => x.id);
                    table.ForeignKey(
                        name: "FK_CidadesDestino_PaisesDestino_pais_destino_id",
                        column: x => x.pais_destino_id,
                        principalTable: "PaisesDestino",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PacotesDestinos",
                columns: table => new
                {
                    pacote_turistico_id = table.Column<int>(type: "INTEGER", nullable: false),
                    cidade_destino_id = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacotesDestinos", x => new { x.pacote_turistico_id, x.cidade_destino_id });
                    table.ForeignKey(
                        name: "FK_PacotesDestinos_CidadesDestino_cidade_destino_id",
                        column: x => x.cidade_destino_id,
                        principalTable: "CidadesDestino",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PacotesDestinos_PacotesTuristicos_pacote_turistico_id",
                        column: x => x.pacote_turistico_id,
                        principalTable: "PacotesTuristicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "id", "data_cadastro", "email", "nome" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ana.souza@email.com", "Ana Souza" },
                    { 2, new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "bruno.lima@email.com", "Bruno Lima" },
                    { 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "carla.mendes@email.com", "Carla Mendes" }
                });

            migrationBuilder.InsertData(
                table: "PacotesTuristicos",
                columns: new[] { "id", "capacidade_maxima", "data_inicio", "preco", "quantidade_dias", "titulo" },
                values: new object[,]
                {
                    { 1, 20, new DateTime(2027, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 450.00m, 7, "Encantos do Rio e Salvador" },
                    { 2, 3, new DateTime(2027, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 380.00m, 4, "Serra Gaúcha em Gramado" },
                    { 3, 15, new DateTime(2027, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 620.00m, 10, "Portugal Clássico" },
                    { 4, 10, new DateTime(2027, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 890.00m, 12, "Paris, Roma e Veneza" },
                    { 5, 12, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 310.00m, 5, "Buenos Aires Express" }
                });

            migrationBuilder.InsertData(
                table: "PaisesDestino",
                columns: new[] { "id", "codigo_iso", "nome" },
                values: new object[,]
                {
                    { 1, "BR", "Brasil" },
                    { 2, "PT", "Portugal" },
                    { 3, "FR", "França" },
                    { 4, "IT", "Itália" },
                    { 5, "AR", "Argentina" }
                });

            migrationBuilder.InsertData(
                table: "CidadesDestino",
                columns: new[] { "id", "nome", "pais_destino_id" },
                values: new object[,]
                {
                    { 1, "Rio de Janeiro", 1 },
                    { 2, "Salvador", 1 },
                    { 3, "Gramado", 1 },
                    { 4, "Lisboa", 2 },
                    { 5, "Porto", 2 },
                    { 6, "Paris", 3 },
                    { 7, "Roma", 4 },
                    { 8, "Veneza", 4 },
                    { 9, "Buenos Aires", 5 }
                });

            migrationBuilder.InsertData(
                table: "Reservas",
                columns: new[] { "id", "cliente_id", "contato_emergencia", "data_reserva", "pacote_turistico_id" },
                values: new object[,]
                {
                    { 1, 1, "José Souza - (21) 98888-1111", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 2, 2, "Marta Lima - (11) 97777-2222", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, 1, "José Souza - (21) 98888-1111", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, 3, "Paulo Mendes - (31) 96666-3333", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.InsertData(
                table: "PacotesDestinos",
                columns: new[] { "cidade_destino_id", "pacote_turistico_id" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 2 },
                    { 4, 3 },
                    { 5, 3 },
                    { 6, 4 },
                    { 7, 4 },
                    { 8, 4 },
                    { 9, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CidadesDestino_pais_destino_id",
                table: "CidadesDestino",
                column: "pais_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_PacotesDestinos_cidade_destino_id",
                table: "PacotesDestinos",
                column: "cidade_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_PaisesDestino_codigo_iso",
                table: "PaisesDestino",
                column: "codigo_iso",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_cliente_id_pacote_turistico_id_data_reserva",
                table: "Reservas",
                columns: new[] { "cliente_id", "pacote_turistico_id", "data_reserva" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_pacote_turistico_id",
                table: "Reservas",
                column: "pacote_turistico_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PacotesDestinos");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "CidadesDestino");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "PacotesTuristicos");

            migrationBuilder.DropTable(
                name: "PaisesDestino");
        }
    }
}
