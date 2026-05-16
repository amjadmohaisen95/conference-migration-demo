using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConferenceApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AllowanceType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllowanceType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnnualPlanStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualPlanStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceEndRequestStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceEndRequestStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceRequestStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceRequestStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContributionRequirement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContributionRequirement", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContributionType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContributionType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntityClassification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityClassification", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PayrollStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    LabelEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LabelAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Order = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayrollStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Topic",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Topic", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnnualPlan",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Goal = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnnualPlan_AnnualPlanStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "AnnualPlanStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conference",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CountryId = table.Column<long>(type: "bigint", nullable: true),
                    CityId = table.Column<long>(type: "bigint", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsAnnual = table.Column<bool>(type: "bit", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conference_ConferenceStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "ConferenceStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IdentityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employee_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganizerEntity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CountryId = table.Column<long>(type: "bigint", nullable: true),
                    CityId = table.Column<long>(type: "bigint", nullable: true),
                    EntityClassificationId = table.Column<int>(type: "int", nullable: true),
                    CommunicationAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizerEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizerEntity_EntityClassification_EntityClassificationId",
                        column: x => x.EntityClassificationId,
                        principalTable: "EntityClassification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceDepartment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceId = table.Column<long>(type: "bigint", nullable: false),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: false),
                    AnnualPlanId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceDepartment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceDepartment_AnnualPlan_AnnualPlanId",
                        column: x => x.AnnualPlanId,
                        principalTable: "AnnualPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceDepartment_Conference_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceDepartment_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceTopic",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceId = table.Column<long>(type: "bigint", nullable: false),
                    TopicId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceTopic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceTopic_Conference_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceTopic_Topic_TopicId",
                        column: x => x.TopicId,
                        principalTable: "Topic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceEmployee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceEmployee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceEmployee_Conference_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceEmployee_Employee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceParticipationRequest",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    ConferenceId = table.Column<long>(type: "bigint", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CountryId = table.Column<long>(type: "bigint", nullable: true),
                    Justification = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceParticipationRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceParticipationRequest_ConferenceRequestStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "ConferenceRequestStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceParticipationRequest_Conference_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceParticipationRequest_Employee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceOrganizerEntity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceId = table.Column<long>(type: "bigint", nullable: false),
                    OrganizerEntityId = table.Column<long>(type: "bigint", nullable: false),
                    ContributionTypeId = table.Column<int>(type: "int", nullable: true),
                    ContributionRequirementId = table.Column<int>(type: "int", nullable: true),
                    MinimumAttendance = table.Column<int>(type: "int", nullable: true),
                    MaximumAttendance = table.Column<int>(type: "int", nullable: true),
                    RegistrationFeeIndividual = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    RegistrationFeeTotal = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceOrganizerEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceOrganizerEntity_Conference_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conference",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConferenceOrganizerEntity_ContributionRequirement_ContributionRequirementId",
                        column: x => x.ContributionRequirementId,
                        principalTable: "ContributionRequirement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceOrganizerEntity_ContributionType_ContributionTypeId",
                        column: x => x.ContributionTypeId,
                        principalTable: "ContributionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceOrganizerEntity_OrganizerEntity_OrganizerEntityId",
                        column: x => x.OrganizerEntityId,
                        principalTable: "OrganizerEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceEndRequest",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConferenceParticipationId = table.Column<long>(type: "bigint", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Attachments = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceEndRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConferenceEndRequest_ConferenceEndRequestStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "ConferenceEndRequestStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConferenceEndRequest_ConferenceParticipationRequest_ConferenceParticipationId",
                        column: x => x.ConferenceParticipationId,
                        principalTable: "ConferenceParticipationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payroll",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: true),
                    AllowanceTypeId = table.Column<int>(type: "int", nullable: true),
                    DaysCount = table.Column<int>(type: "int", nullable: true),
                    Justification = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    PaymentIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConferenceEndRequestId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payroll", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payroll_AllowanceType_AllowanceTypeId",
                        column: x => x.AllowanceTypeId,
                        principalTable: "AllowanceType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payroll_ConferenceEndRequest_ConferenceEndRequestId",
                        column: x => x.ConferenceEndRequestId,
                        principalTable: "ConferenceEndRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payroll_Employee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payroll_PayrollStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "PayrollStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AllowanceType",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "نقدي", "Cash", 1 },
                    { 2, true, "تحويل بنكي", "Bank Transfer", 2 }
                });

            migrationBuilder.InsertData(
                table: "AnnualPlanStatus",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "مُرسل", "Submitted", 1 },
                    { 2, true, "موافق", "Approved", 2 },
                    { 3, true, "مرفوض", "Rejected", 3 }
                });

            migrationBuilder.InsertData(
                table: "ConferenceEndRequestStatus",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "مُرسل", "Submitted", 1 },
                    { 2, true, "مرفوض", "Rejected", 2 },
                    { 4, true, "مكتمل", "Completed", 4 },
                    { 5, true, "قيد المراجعة", "Under Review", 5 },
                    { 6, true, "تمت التسوية", "Settlement Done", 6 }
                });

            migrationBuilder.InsertData(
                table: "ConferenceRequestStatus",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "مرفوض", "Rejected", 1 },
                    { 2, true, "مُرسل", "Submitted", 2 },
                    { 3, true, "موافق", "Approved", 3 },
                    { 4, true, "مغلق", "Closed", 4 }
                });

            migrationBuilder.InsertData(
                table: "ConferenceStatus",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "مخطط", "Planned", 1 },
                    { 2, true, "نشط", "Active", 2 },
                    { 3, true, "مكتمل", "Completed", 3 },
                    { 4, true, "ملغي", "Cancelled", 4 }
                });

            migrationBuilder.InsertData(
                table: "ContributionRequirement",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "ورقة عمل", "Research Paper", 1 },
                    { 2, true, "عرض", "Presentation", 2 }
                });

            migrationBuilder.InsertData(
                table: "ContributionType",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "عضو", "Member", 1 },
                    { 2, true, "مشاركه بحكم الاختصاص", "Participation By Specialization", 2 },
                    { 3, true, "أخرى", "Other", 3 }
                });

            migrationBuilder.InsertData(
                table: "EntityClassification",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "حكومي", "Governmental", 1 },
                    { 2, true, "خاص", "Private", 2 }
                });

            migrationBuilder.InsertData(
                table: "PayrollStatus",
                columns: new[] { "Id", "IsActive", "LabelAr", "LabelEn", "Order" },
                values: new object[,]
                {
                    { 1, true, "قيد المراجعة", "Under Review", 1 },
                    { 2, true, "مرفوض", "Rejected", 2 },
                    { 3, true, "موافق", "Approved", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnualPlan_StatusId",
                table: "AnnualPlan",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_StartDate",
                table: "Conference",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_StatusId",
                table: "Conference",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceDepartment_AnnualPlanId",
                table: "ConferenceDepartment",
                column: "AnnualPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceDepartment_ConferenceId",
                table: "ConferenceDepartment",
                column: "ConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceDepartment_DepartmentId",
                table: "ConferenceDepartment",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceEmployee_ConferenceId_EmployeeId",
                table: "ConferenceEmployee",
                columns: new[] { "ConferenceId", "EmployeeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceEmployee_EmployeeId",
                table: "ConferenceEmployee",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceEndRequest_ConferenceParticipationId",
                table: "ConferenceEndRequest",
                column: "ConferenceParticipationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceEndRequest_StatusId",
                table: "ConferenceEndRequest",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceOrganizerEntity_ConferenceId",
                table: "ConferenceOrganizerEntity",
                column: "ConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceOrganizerEntity_ContributionRequirementId",
                table: "ConferenceOrganizerEntity",
                column: "ContributionRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceOrganizerEntity_ContributionTypeId",
                table: "ConferenceOrganizerEntity",
                column: "ContributionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceOrganizerEntity_OrganizerEntityId",
                table: "ConferenceOrganizerEntity",
                column: "OrganizerEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceParticipationRequest_ConferenceId",
                table: "ConferenceParticipationRequest",
                column: "ConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceParticipationRequest_EmployeeId",
                table: "ConferenceParticipationRequest",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceParticipationRequest_StatusId",
                table: "ConferenceParticipationRequest",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceTopic_ConferenceId_TopicId",
                table: "ConferenceTopic",
                columns: new[] { "ConferenceId", "TopicId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceTopic_TopicId",
                table: "ConferenceTopic",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_DepartmentId",
                table: "Employee",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizerEntity_EntityClassificationId",
                table: "OrganizerEntity",
                column: "EntityClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_AllowanceTypeId",
                table: "Payroll",
                column: "AllowanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_ConferenceEndRequestId",
                table: "Payroll",
                column: "ConferenceEndRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_EmployeeId",
                table: "Payroll",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_StatusId",
                table: "Payroll",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConferenceDepartment");

            migrationBuilder.DropTable(
                name: "ConferenceEmployee");

            migrationBuilder.DropTable(
                name: "ConferenceOrganizerEntity");

            migrationBuilder.DropTable(
                name: "ConferenceTopic");

            migrationBuilder.DropTable(
                name: "Payroll");

            migrationBuilder.DropTable(
                name: "AnnualPlan");

            migrationBuilder.DropTable(
                name: "ContributionRequirement");

            migrationBuilder.DropTable(
                name: "ContributionType");

            migrationBuilder.DropTable(
                name: "OrganizerEntity");

            migrationBuilder.DropTable(
                name: "Topic");

            migrationBuilder.DropTable(
                name: "AllowanceType");

            migrationBuilder.DropTable(
                name: "ConferenceEndRequest");

            migrationBuilder.DropTable(
                name: "PayrollStatus");

            migrationBuilder.DropTable(
                name: "AnnualPlanStatus");

            migrationBuilder.DropTable(
                name: "EntityClassification");

            migrationBuilder.DropTable(
                name: "ConferenceEndRequestStatus");

            migrationBuilder.DropTable(
                name: "ConferenceParticipationRequest");

            migrationBuilder.DropTable(
                name: "ConferenceRequestStatus");

            migrationBuilder.DropTable(
                name: "Conference");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "ConferenceStatus");

            migrationBuilder.DropTable(
                name: "Department");
        }
    }
}
