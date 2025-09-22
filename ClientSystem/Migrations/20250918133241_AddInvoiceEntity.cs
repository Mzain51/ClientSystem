using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClientSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Clients_ScheduleId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_ScheduleId_PeriodYear_PeriodMonth",
                table: "Invoices");

            migrationBuilder.RenameColumn(
                name: "ScheduleId",
                table: "Invoices",
                newName: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ClientId_PeriodMonth_PeriodYear",
                table: "Invoices",
                columns: new[] { "ClientId", "PeriodMonth", "PeriodYear" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Clients_ClientId",
                table: "Invoices",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Clients_ClientId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_ClientId_PeriodMonth_PeriodYear",
                table: "Invoices");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "Invoices",
                newName: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ScheduleId_PeriodYear_PeriodMonth",
                table: "Invoices",
                columns: new[] { "ScheduleId", "PeriodYear", "PeriodMonth" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Clients_ScheduleId",
                table: "Invoices",
                column: "ScheduleId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
