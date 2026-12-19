using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CounterQuote.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCountertopDetailsToJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AreaSquareFeet",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CornerCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CornerType",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Depth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EdgeCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EdgeLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "EdgeType",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "FabricationCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeInstallation",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "InstallationCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LHorizontalDepth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LHorizontalLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LVerticalLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LVerticalWidth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaterialCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfCorners",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Shape",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "SinkCutoutCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SinkCutouts",
                table: "Jobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCost",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ULeftLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ULeftWidth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UMiddleDepth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UMiddleLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "URightLength",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "URightWidth",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Width",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AreaSquareFeet",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "CornerCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "CornerType",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "Depth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "EdgeCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "EdgeLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "EdgeType",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "FabricationCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "IncludeInstallation",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "InstallationCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "LHorizontalDepth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "LHorizontalLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "LVerticalLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "LVerticalWidth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "MaterialCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "NumberOfCorners",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "Shape",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "SinkCutoutCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "SinkCutouts",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "TotalCost",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "ULeftLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "ULeftWidth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "UMiddleDepth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "UMiddleLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "URightLength",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "URightWidth",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Jobs");
        }
    }
}
