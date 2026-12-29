using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVien.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ThemChuyenNganh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_Khoas_KhoaId",
                table: "SinhViens");

            migrationBuilder.DropIndex(
                name: "IX_SinhViens_KhoaId",
                table: "SinhViens");

            migrationBuilder.DropColumn(
                name: "KhoaId",
                table: "SinhViens");

            migrationBuilder.AddColumn<int>(
                name: "ChuyenNganhId",
                table: "SinhViens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NamThanhLap",
                table: "Khoas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TongSoGiangVien",
                table: "Khoas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChuyenNganhs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChuyenNganh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KhoaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenNganhs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChuyenNganhs_Khoas_KhoaId",
                        column: x => x.KhoaId,
                        principalTable: "Khoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_ChuyenNganhId",
                table: "SinhViens",
                column: "ChuyenNganhId");

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenNganhs_KhoaId",
                table: "ChuyenNganhs",
                column: "KhoaId");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_ChuyenNganhs_ChuyenNganhId",
                table: "SinhViens",
                column: "ChuyenNganhId",
                principalTable: "ChuyenNganhs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_ChuyenNganhs_ChuyenNganhId",
                table: "SinhViens");

            migrationBuilder.DropTable(
                name: "ChuyenNganhs");

            migrationBuilder.DropIndex(
                name: "IX_SinhViens_ChuyenNganhId",
                table: "SinhViens");

            migrationBuilder.DropColumn(
                name: "ChuyenNganhId",
                table: "SinhViens");

            migrationBuilder.DropColumn(
                name: "NamThanhLap",
                table: "Khoas");

            migrationBuilder.DropColumn(
                name: "TongSoGiangVien",
                table: "Khoas");

            migrationBuilder.AddColumn<int>(
                name: "KhoaId",
                table: "SinhViens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_KhoaId",
                table: "SinhViens",
                column: "KhoaId");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_Khoas_KhoaId",
                table: "SinhViens",
                column: "KhoaId",
                principalTable: "Khoas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
