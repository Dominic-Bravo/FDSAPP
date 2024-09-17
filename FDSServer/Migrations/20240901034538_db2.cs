using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FDSServer.Migrations
{
    /// <inheritdoc />
    public partial class db2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "flooddata",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sensor1 = table.Column<string>(type: "nchar(100)", nullable: true),
                    Sensor2 = table.Column<string>(type: "nchar(100)", nullable: true),
                    Sensor3 = table.Column<string>(type: "nchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_flooddata", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "flooddata");
        }
    }
}
