using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntegracaoDadosSaude.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialFHIRR4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TypeCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TypeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Outcome = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Recorded = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: false),
                    SourceObserverReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SourceSite = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    SourceBundleId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    FileHash = table.Column<string>(type: "char(64)", nullable: true),
                    Status = table.Column<string>(type: "varchar(16)", nullable: false),
                    InsertedCount = table.Column<int>(type: "int", nullable: false),
                    IgnoredCount = table.Column<int>(type: "int", nullable: false),
                    RejectedCount = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Practitioner",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Practitioner", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditEventAgents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuditEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WhoReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AltId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Requestor = table.Column<bool>(type: "bit", nullable: false),
                    TypeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TypeCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TypeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEventAgents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditEventAgents_AuditEvents_AuditEventId",
                        column: x => x.AuditEventId,
                        principalTable: "AuditEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditEventEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuditEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WhatReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEventEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditEventEntities_AuditEvents_AuditEventId",
                        column: x => x.AuditEventId,
                        principalTable: "AuditEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationAddress",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationAddress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationAddress_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationIdentifier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationIdentifier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationIdentifier_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationTelecom",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Value = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Use = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationTelecom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationTelecom_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationType_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AllergyIntolerances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClinicalStatusSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ClinicalStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VerificationStatusSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    VerificationStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Criticality = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RecordedDate = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllergyIntolerances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AllergyIntolerances_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Encounter",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ClassSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ClassCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ClassDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PeriodStart = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    PeriodEnd = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encounter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Encounter_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Encounter_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientIdentifier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientIdentifier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientIdentifier_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientName",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Use = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Family = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Given = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientName", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientName_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccessLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResourceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Outcome = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: false),
                    ActorRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RequestId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccessLogs_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccessLogs_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccessLogs_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerAddress",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Line = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerAddress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerAddress_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerIdentifier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerIdentifier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerIdentifier_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerName",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Use = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Family = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Given = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerName", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerName_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerRole_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PractitionerRole_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerTelecom",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Value = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Use = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerTelecom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerTelecom_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conditions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClinicalStatusSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ClinicalStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VerificationStatusSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    VerificationStatusCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OnsetDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    AbatementDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    RecordedDate = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conditions_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conditions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EncounterHospitalization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DischargeDispositionSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DischargeDispositionCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DischargeDispositionDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DischargeDispositionText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterHospitalization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterHospitalization_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EncounterReasonCode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterReasonCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterReasonCode_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EncounterType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterType_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Immunizations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    VaccineCodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    VaccineCodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    VaccineCodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VaccineCodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OccurrenceDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: false),
                    PrimarySource = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Immunizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Immunizations_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Immunizations_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicationRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RequesterPractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Intent = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MedicationCodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MedicationCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MedicationDisplay = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MedicationText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AuthoredOn = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    DosageInstructionJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicationRequests_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationRequests_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationRequests_Practitioner_RequesterPractitionerId",
                        column: x => x.RequesterPractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Observations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CategorySystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CategoryCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CategoryDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuantityValue = table.Column<decimal>(type: "decimal(38,18)", precision: 38, scale: 18, nullable: true),
                    QuantityUnit = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QuantitySystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QuantityCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ValueConceptSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ValueConceptCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ValueConceptDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ValueConceptText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValueString = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EffectiveDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    Issued = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Observations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Observations_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Observations_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Procedures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PerformedStart = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    PerformedEnd = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procedures_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Procedures_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EncounterParticipant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PractitionerRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PeriodStart = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true),
                    PeriodEnd = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncounterParticipant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncounterParticipant_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EncounterParticipant_PractitionerRole_PractitionerRoleId",
                        column: x => x.PractitionerRoleId,
                        principalTable: "PractitionerRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EncounterParticipant_Practitioner_PractitionerId",
                        column: x => x.PractitionerId,
                        principalTable: "Practitioner",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerRoleCode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerRoleCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerRoleCode_PractitionerRole_PractitionerRoleId",
                        column: x => x.PractitionerRoleId,
                        principalTable: "PractitionerRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PractitionerRoleSpecialty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PractitionerRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    System = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Display = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PractitionerRoleSpecialty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PractitionerRoleSpecialty_PractitionerRole_PractitionerRoleId",
                        column: x => x.PractitionerRoleId,
                        principalTable: "PractitionerRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicationAdministrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MedicationCodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MedicationCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MedicationDisplay = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MedicationText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EffectiveDateTime = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", nullable: false),
                    ReasonConditionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicationAdministrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicationAdministrations_Conditions_ReasonConditionId",
                        column: x => x.ReasonConditionId,
                        principalTable: "Conditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationAdministrations_Encounter_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationAdministrations_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicationRequestReasonCondition",
                columns: table => new
                {
                    MedicationRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConditionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicationRequestReasonCondition", x => new { x.MedicationRequestId, x.ConditionId });
                    table.ForeignKey(
                        name: "FK_MedicationRequestReasonCondition_Conditions_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "Conditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicationRequestReasonCondition_MedicationRequests_MedicationRequestId",
                        column: x => x.MedicationRequestId,
                        principalTable: "MedicationRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ObservationComponents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ObservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeSystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CodeValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CodeDisplay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuantityValue = table.Column<decimal>(type: "decimal(38,18)", precision: 38, scale: 18, nullable: true),
                    QuantityUnit = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QuantitySystem = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QuantityCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObservationComponents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ObservationComponents_Observations_ObservationId",
                        column: x => x.ObservationId,
                        principalTable: "Observations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcedureReasonCondition",
                columns: table => new
                {
                    ProcedureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConditionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureReasonCondition", x => new { x.ProcedureId, x.ConditionId });
                    table.ForeignKey(
                        name: "FK_ProcedureReasonCondition_Conditions_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "Conditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcedureReasonCondition_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_ActorUserId",
                table: "AccessLogs",
                column: "ActorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_OccurredAt",
                table: "AccessLogs",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_OrganizationId",
                table: "AccessLogs",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_PatientId",
                table: "AccessLogs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_PractitionerId",
                table: "AccessLogs",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessLogs_RequestId",
                table: "AccessLogs",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AllergyIntolerances_PatientId",
                table: "AllergyIntolerances",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEventAgents_AuditEventId",
                table: "AuditEventAgents",
                column: "AuditEventId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEventEntities_AuditEventId",
                table: "AuditEventEntities",
                column: "AuditEventId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEvents_Recorded",
                table: "AuditEvents",
                column: "Recorded");

            migrationBuilder.CreateIndex(
                name: "IX_AuditEvents_RequestId",
                table: "AuditEvents",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Conditions_EncounterId",
                table: "Conditions",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Conditions_PatientId",
                table: "Conditions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Encounter_OrganizationId",
                table: "Encounter",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Encounter_PatientId",
                table: "Encounter",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterHospitalization_EncounterId",
                table: "EncounterHospitalization",
                column: "EncounterId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EncounterParticipant_EncounterId",
                table: "EncounterParticipant",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterParticipant_PractitionerId",
                table: "EncounterParticipant",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterParticipant_PractitionerRoleId",
                table: "EncounterParticipant",
                column: "PractitionerRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterReasonCode_EncounterId",
                table: "EncounterReasonCode",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_EncounterType_EncounterId",
                table: "EncounterType",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Immunizations_EncounterId",
                table: "Immunizations",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Immunizations_PatientId",
                table: "Immunizations",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportHistory_FileHash",
                table: "ImportHistory",
                column: "FileHash");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationAdministrations_EncounterId",
                table: "MedicationAdministrations",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationAdministrations_PatientId",
                table: "MedicationAdministrations",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationAdministrations_ReasonConditionId",
                table: "MedicationAdministrations",
                column: "ReasonConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationRequestReasonCondition_ConditionId",
                table: "MedicationRequestReasonCondition",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationRequests_EncounterId",
                table: "MedicationRequests",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationRequests_PatientId",
                table: "MedicationRequests",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationRequests_RequesterPractitionerId",
                table: "MedicationRequests",
                column: "RequesterPractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_ObservationComponents_ObservationId",
                table: "ObservationComponents",
                column: "ObservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Observations_EncounterId",
                table: "Observations",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Observations_PatientId",
                table: "Observations",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationAddress_OrganizationId",
                table: "OrganizationAddress",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationIdentifier_OrganizationId",
                table: "OrganizationIdentifier",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationIdentifier_System_Value",
                table: "OrganizationIdentifier",
                columns: new[] { "System", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTelecom_OrganizationId",
                table: "OrganizationTelecom",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationType_OrganizationId",
                table: "OrganizationType",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientIdentifier_PatientId",
                table: "PatientIdentifier",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientIdentifier_System_Value",
                table: "PatientIdentifier",
                columns: new[] { "System", "Value" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientName_PatientId",
                table: "PatientName",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerAddress_PractitionerId",
                table: "PractitionerAddress",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerIdentifier_PractitionerId",
                table: "PractitionerIdentifier",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerIdentifier_System_Value",
                table: "PractitionerIdentifier",
                columns: new[] { "System", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerName_PractitionerId",
                table: "PractitionerName",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerRole_OrganizationId",
                table: "PractitionerRole",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerRole_PractitionerId_OrganizationId",
                table: "PractitionerRole",
                columns: new[] { "PractitionerId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerRoleCode_PractitionerRoleId",
                table: "PractitionerRoleCode",
                column: "PractitionerRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerRoleSpecialty_PractitionerRoleId",
                table: "PractitionerRoleSpecialty",
                column: "PractitionerRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_PractitionerTelecom_PractitionerId",
                table: "PractitionerTelecom",
                column: "PractitionerId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureReasonCondition_ConditionId",
                table: "ProcedureReasonCondition",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_EncounterId",
                table: "Procedures",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_PatientId",
                table: "Procedures",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessLogs");

            migrationBuilder.DropTable(
                name: "AllergyIntolerances");

            migrationBuilder.DropTable(
                name: "AuditEventAgents");

            migrationBuilder.DropTable(
                name: "AuditEventEntities");

            migrationBuilder.DropTable(
                name: "EncounterHospitalization");

            migrationBuilder.DropTable(
                name: "EncounterParticipant");

            migrationBuilder.DropTable(
                name: "EncounterReasonCode");

            migrationBuilder.DropTable(
                name: "EncounterType");

            migrationBuilder.DropTable(
                name: "Immunizations");

            migrationBuilder.DropTable(
                name: "ImportHistory");

            migrationBuilder.DropTable(
                name: "MedicationAdministrations");

            migrationBuilder.DropTable(
                name: "MedicationRequestReasonCondition");

            migrationBuilder.DropTable(
                name: "ObservationComponents");

            migrationBuilder.DropTable(
                name: "OrganizationAddress");

            migrationBuilder.DropTable(
                name: "OrganizationIdentifier");

            migrationBuilder.DropTable(
                name: "OrganizationTelecom");

            migrationBuilder.DropTable(
                name: "OrganizationType");

            migrationBuilder.DropTable(
                name: "PatientIdentifier");

            migrationBuilder.DropTable(
                name: "PatientName");

            migrationBuilder.DropTable(
                name: "PractitionerAddress");

            migrationBuilder.DropTable(
                name: "PractitionerIdentifier");

            migrationBuilder.DropTable(
                name: "PractitionerName");

            migrationBuilder.DropTable(
                name: "PractitionerRoleCode");

            migrationBuilder.DropTable(
                name: "PractitionerRoleSpecialty");

            migrationBuilder.DropTable(
                name: "PractitionerTelecom");

            migrationBuilder.DropTable(
                name: "ProcedureReasonCondition");

            migrationBuilder.DropTable(
                name: "AuditEvents");

            migrationBuilder.DropTable(
                name: "MedicationRequests");

            migrationBuilder.DropTable(
                name: "Observations");

            migrationBuilder.DropTable(
                name: "PractitionerRole");

            migrationBuilder.DropTable(
                name: "Conditions");

            migrationBuilder.DropTable(
                name: "Procedures");

            migrationBuilder.DropTable(
                name: "Practitioner");

            migrationBuilder.DropTable(
                name: "Encounter");

            migrationBuilder.DropTable(
                name: "Organization");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}
