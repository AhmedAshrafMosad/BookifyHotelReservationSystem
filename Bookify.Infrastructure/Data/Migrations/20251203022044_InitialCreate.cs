using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bookify.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Amenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    SizeInSqFt = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Floor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    View = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AdditionalNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypeAmenities",
                columns: table => new
                {
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    AmenityId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypeAmenities", x => new { x.RoomTypeId, x.AmenityId });
                    table.ForeignKey(
                        name: "FK_RoomTypeAmenities_Amenities_AmenityId",
                        column: x => x.AmenityId,
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomTypeAmenities_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualCheckInDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualCheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookingStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConfirmationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancellationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "USD"),
                    PaymentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentResponse = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LastFourDigits = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    CardType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "CreatedDate", "Description", "IconClass", "Name", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(644), "Free WiFi", "fa-wifi", "WiFi", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(647), "Air Conditioning", "fa-snowflake", "Air Conditioning", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(650), "Flat Screen TV", "fa-tv", "TV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(653), "Mini Bar", "fa-glass-martini", "Mini Bar", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(656), "Safety Deposit Box", "fa-lock", "Safe", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(660), "Breakfast Included", "fa-utensils", "Breakfast", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(663), "Sea View", "fa-water", "Sea View", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(666), "Private Balcony", "fa-door-open", "Balcony", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "CreatedDate", "Description", "ImageUrl", "IsActive", "Name", "PricePerNight", "SizeInSqFt", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1550), "Comfortable room with basic amenities", "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=900&q=80", true, "Standard Room", 150m, 25m, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1553) },
                    { 2, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1559), "Spacious room with premium amenities", "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?auto=format&fit=crop&w=900&q=80", true, "Deluxe Room", 250m, 35m, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1560) },
                    { 3, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1565), "Luxury suite with living area and premium services", null, true, "Suite", 450m, 60m, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1566) },
                    { 4, 5, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1572), "Large room perfect for families", null, true, "Family Room", 350m, 45m, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1573) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypeAmenities",
                columns: new[] { "AmenityId", "RoomTypeId", "CreatedDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2258) },
                    { 2, 1, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2262) },
                    { 3, 1, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2264) },
                    { 1, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2266) },
                    { 2, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2268) },
                    { 3, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2270) },
                    { 4, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2272) },
                    { 6, 2, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2273) },
                    { 1, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2275) },
                    { 2, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2277) },
                    { 3, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2279) },
                    { 4, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2281) },
                    { 5, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2283) },
                    { 6, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2284) },
                    { 7, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2286) },
                    { 8, 3, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2288) },
                    { 1, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2290) },
                    { 2, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2292) },
                    { 3, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2294) },
                    { 4, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2295) },
                    { 6, 4, new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2297) }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "AdditionalNotes", "CreatedDate", "Floor", "LastMaintenanceDate", "RoomNumber", "RoomTypeId", "Status", "UpdatedDate", "View" },
                values: new object[,]
                {
                    { 1, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1701), "1", null, "101", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1702), "City View" },
                    { 2, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1719), "1", null, "102", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1720), "City View" },
                    { 3, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1726), "1", null, "103", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1727), "City View" },
                    { 4, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1732), "1", null, "104", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1733), "City View" },
                    { 5, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1738), "1", null, "105", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1739), "City View" },
                    { 6, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1750), "1", null, "106", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1751), "Garden View" },
                    { 7, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1756), "1", null, "107", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1757), "Garden View" },
                    { 8, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1762), "1", null, "108", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1763), "Garden View" },
                    { 9, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1768), "1", null, "109", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1769), "Garden View" },
                    { 10, "Standard room with basic amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1784), "1", null, "1010", 1, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1784), "Garden View" },
                    { 11, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1796), "2", null, "201", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1797), "Sea View" },
                    { 12, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1803), "2", null, "202", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1804), "Sea View" },
                    { 13, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1809), "2", null, "203", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1810), "Sea View" },
                    { 14, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1815), "2", null, "204", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1816), "Sea View" },
                    { 15, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1821), "2", null, "205", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1822), "City View" },
                    { 16, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1827), "2", null, "206", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1828), "City View" },
                    { 17, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1833), "2", null, "207", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1834), "City View" },
                    { 18, "Deluxe room with premium amenities", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1844), "2", null, "208", 2, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1844), "City View" },
                    { 19, "Luxury suite with premium services", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1853), "3", null, "301", 3, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1854), "Sea View" },
                    { 20, "Luxury suite with premium services", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1859), "3", null, "302", 3, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1860), "Sea View" },
                    { 21, "Luxury suite with premium services", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1865), "3", null, "303", 3, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1866), "Sea View" },
                    { 22, "Luxury suite with premium services", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1871), "3", null, "304", 3, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1872), "Sea View" },
                    { 23, "Luxury suite with premium services", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1955), "3", null, "305", 3, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1956), "Sea View" },
                    { 24, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1967), "4", null, "401", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1968), "Sea View" },
                    { 25, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1973), "4", null, "402", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1974), "Sea View" },
                    { 26, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1979), "4", null, "403", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1980), "Sea View" },
                    { 27, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1985), "4", null, "404", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1986), "Garden View" },
                    { 28, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1991), "4", null, "405", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1992), "Garden View" },
                    { 29, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1997), "4", null, "406", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(1998), "Garden View" },
                    { 30, "Spacious family room", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2003), "4", null, "407", 4, "Available", new DateTime(2025, 12, 3, 2, 20, 39, 742, DateTimeKind.Utc).AddTicks(2004), "Garden View" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ConfirmationCode",
                table: "Bookings",
                column: "ConfirmationCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomTypeId",
                table: "Bookings",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_RoomTypeId",
                table: "Images",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TransactionId",
                table: "Payments",
                column: "TransactionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_RoomTypeId",
                table: "Reviews",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypeAmenities_AmenityId",
                table: "RoomTypeAmenities",
                column: "AmenityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "RoomTypeAmenities");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Amenities");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
