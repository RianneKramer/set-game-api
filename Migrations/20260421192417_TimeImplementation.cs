using Microsoft.EntityFrameworkCore.Migrations;
using NodaTime;

#nullable disable

namespace SetGameApi.Migrations
{
    /// <inheritdoc />
    public partial class TimeImplementation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Instant>(
                name: "StartedAt",
                table: "Games",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: NodaTime.Instant.FromUnixTimeTicks(0L));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartedAt",
                table: "Games");
        }
    }
}
