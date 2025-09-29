using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResourceManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrgRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Dept = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ManagerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ProjectDuration = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjId);
                    table.ForeignKey(
                        name: "FK_Projects_Roles_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    ReportId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneratedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneratedByNavigationRoleId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.ReportId);
                    table.ForeignKey(
                        name: "FK_Reports_Roles_GeneratedByNavigationRoleId",
                        column: x => x.GeneratedByNavigationRoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "ResourceManager",
                columns: table => new
                {
                    ResourceManagerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BillingStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllocationDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceManager", x => x.ResourceManagerId);
                    table.ForeignKey(
                        name: "FK_ResourceManager_Roles_ResourceManagerId",
                        column: x => x.ResourceManagerId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Empid = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Dept = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CertificationExpiry = table.Column<DateOnly>(type: "date", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ResourceManagerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ProjectProjId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Empid);
                    table.ForeignKey(
                        name: "FK_Employees_Projects_ProjectProjId",
                        column: x => x.ProjectProjId,
                        principalTable: "Projects",
                        principalColumn: "ProjId");
                    table.ForeignKey(
                        name: "FK_Employees_ResourceManager_ResourceManagerId",
                        column: x => x.ResourceManagerId,
                        principalTable: "ResourceManager",
                        principalColumn: "ResourceManagerId");
                    table.ForeignKey(
                        name: "FK_Employees_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "ProjectResource",
                columns: table => new
                {
                    ProjId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ResourceManagerId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectResource", x => new { x.ProjId, x.ResourceManagerId });
                    table.ForeignKey(
                        name: "FK_ProjectResource_Projects_ProjId",
                        column: x => x.ProjId,
                        principalTable: "Projects",
                        principalColumn: "ProjId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectResource_ResourceManager_ResourceManagerId",
                        column: x => x.ResourceManagerId,
                        principalTable: "ResourceManager",
                        principalColumn: "ResourceManagerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    AlertId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    AlertMsg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    EmployeeEmpid = table.Column<string>(type: "nvarchar(20)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.AlertId);
                    table.ForeignKey(
                        name: "FK_Alerts_Employees_EmployeeEmpid",
                        column: x => x.EmployeeEmpid,
                        principalTable: "Employees",
                        principalColumn: "Empid");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeStatus",
                columns: table => new
                {
                    EmpStatusId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Employeestatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Empid = table.Column<string>(type: "nvarchar(20)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeStatus", x => x.EmpStatusId);
                    table.ForeignKey(
                        name: "FK_EmployeeStatus_Employees_Empid",
                        column: x => x.Empid,
                        principalTable: "Employees",
                        principalColumn: "Empid");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Empid = table.Column<string>(type: "nvarchar(20)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Users_Employees_Empid",
                        column: x => x.Empid,
                        principalTable: "Employees",
                        principalColumn: "Empid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_EmployeeEmpid",
                table: "Alerts",
                column: "EmployeeEmpid");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ProjectProjId",
                table: "Employees",
                column: "ProjectProjId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ResourceManagerId",
                table: "Employees",
                column: "ResourceManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_RoleId",
                table: "Employees",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeStatus_Empid",
                table: "EmployeeStatus",
                column: "Empid",
                unique: true,
                filter: "[Empid] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectResource_ResourceManagerId",
                table: "ProjectResource",
                column: "ResourceManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ManagerId",
                table: "Projects",
                column: "ManagerId",
                unique: true,
                filter: "[ManagerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_GeneratedByNavigationRoleId",
                table: "Reports",
                column: "GeneratedByNavigationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Empid",
                table: "Users",
                column: "Empid",
                unique: true,
                filter: "[Empid] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropTable(
                name: "EmployeeStatus");

            migrationBuilder.DropTable(
                name: "ProjectResource");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "ResourceManager");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
