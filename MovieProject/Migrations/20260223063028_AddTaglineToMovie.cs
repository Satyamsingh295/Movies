using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieProject.Migrations
{
    /// <inheritdoc />
    public partial class AddTaglineToMovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentEpisode",
                table: "UserTVShows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentSeason",
                table: "UserTVShows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastWatched",
                table: "UserTVShows",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tagline",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentEpisode",
                table: "UserTVShows");

            migrationBuilder.DropColumn(
                name: "CurrentSeason",
                table: "UserTVShows");

            migrationBuilder.DropColumn(
                name: "LastWatched",
                table: "UserTVShows");

            migrationBuilder.DropColumn(
                name: "Tagline",
                table: "Movies");
        }
    }
}
