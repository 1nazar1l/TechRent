using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechRent.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===== ПРЕДСТАВЛЕНИЯ =====

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW [dbo].[v_available_equipment]
AS
SELECT
    e.[Id],
    e.[Name],
    e.[Description],
    e.[ImageUrl],
    e.[PricePerDay],
    e.[Deposit],
    e.[AvailableQuantity],
    c.[Id] AS [CategoryId],
    c.[Name] AS [CategoryName],
    COALESCE(u.[UserName], u.[Email]) AS [SupplierName],
    CAST(ISNULL(AVG(CAST(r.[Rating] AS float)), 0) AS float) AS [AverageRating],
    COUNT(r.[Id]) AS [ReviewCount]
FROM [dbo].[Equipments] AS e
INNER JOIN [dbo].[Categories] AS c ON c.[Id] = e.[CategoryId]
LEFT JOIN [dbo].[AspNetUsers] AS u ON u.[Id] = e.[SupplierId]
LEFT JOIN [dbo].[Reviews] AS r ON r.[EquipmentId] = e.[Id] AND r.[IsApproved] = 1
WHERE e.[AvailableQuantity] > 0
GROUP BY
    e.[Id], e.[Name], e.[Description], e.[ImageUrl], e.[PricePerDay],
    e.[Deposit], e.[AvailableQuantity], c.[Id], c.[Name], u.[UserName], u.[Email];
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW [dbo].[v_booking_details]
AS
SELECT
    b.[Id],
    'RS-' + RIGHT('0000' + CAST(b.[Id] AS varchar(10)), 4) AS [BookingNumber],
    b.[StartDate],
    b.[EndDate],
    b.[Status],
    b.[TotalPrice],
    b.[DepositPaid],
    b.[DeliveryCost],
    b.[Fine],
    u.[Id] AS [ClientId],
    COALESCE(u.[UserName], u.[Email]) AS [ClientName],
    u.[Email] AS [ClientEmail],
    u.[PhoneNumber] AS [ClientPhone],
    e.[Id] AS [EquipmentId],
    e.[Name] AS [EquipmentName],
    c.[Id] AS [CategoryId],
    c.[Name] AS [CategoryName],
    b.[DeliveryAddress],
    o.[Id] AS [OfficeId],
    o.[Name] AS [OfficeName],
    o.[Address] AS [OfficeAddress],
    d.[Id] AS [DeliveryId],
    d.[Status] AS [DeliveryStatus],
    d.[Cost] AS [DeliveryRecordedCost]
FROM [dbo].[Bookings] AS b
INNER JOIN [dbo].[AspNetUsers] AS u ON u.[Id] = b.[UserId]
INNER JOIN [dbo].[Equipments] AS e ON e.[Id] = b.[EquipmentId]
INNER JOIN [dbo].[Categories] AS c ON c.[Id] = e.[CategoryId]
LEFT JOIN [dbo].[Offices] AS o ON o.[Id] = b.[OfficeId]
LEFT JOIN [dbo].[Deliveries] AS d ON d.[BookingId] = b.[Id];
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW [dbo].[v_supplier_stats]
AS
SELECT
    u.[Id] AS [SupplierId],
    COALESCE(u.[UserName], u.[Email]) AS [SupplierName],
    u.[Email] AS [SupplierEmail],
    (SELECT COUNT(*)
     FROM [dbo].[Equipments] AS e
     WHERE e.[SupplierId] = u.[Id]) AS [TotalEquipment],
    (SELECT COUNT(*)
     FROM [dbo].[Bookings] AS b
     INNER JOIN [dbo].[Equipments] AS e ON e.[Id] = b.[EquipmentId]
     WHERE e.[SupplierId] = u.[Id]
       AND b.[Status] = N'Подтверждено'
       AND b.[StartDate] <= GETDATE()
       AND b.[EndDate] >= GETDATE()) AS [ActiveRentals],
    (SELECT ISNULL(SUM(b.[TotalPrice]), 0)
     FROM [dbo].[Bookings] AS b
     INNER JOIN [dbo].[Equipments] AS e ON e.[Id] = b.[EquipmentId]
     WHERE e.[SupplierId] = u.[Id]
       AND b.[Status] IN (N'Подтверждено', N'Завершено')) AS [TotalRevenue],
    (SELECT CAST(ISNULL(AVG(CAST(r.[Rating] AS float)), 0) AS float)
     FROM [dbo].[Reviews] AS r
     INNER JOIN [dbo].[Equipments] AS e ON e.[Id] = r.[EquipmentId]
     WHERE e.[SupplierId] = u.[Id]
       AND r.[IsApproved] = 1) AS [AverageRating]
FROM [dbo].[AspNetUsers] AS u
WHERE EXISTS (SELECT 1 FROM [dbo].[Equipments] AS e WHERE e.[SupplierId] = u.[Id]);
");

            // ===== ХРАНИМЫЕ ПРОЦЕДУРЫ =====

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[sp_calculate_booking]
    @EquipmentId int,
    @StartDate date,
    @EndDate date,
    @DeliveryCost decimal(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PricePerDay int,
            @Deposit decimal(18,2),
            @AvailableQuantity int;

    SELECT
        @PricePerDay = [PricePerDay],
        @Deposit = [Deposit],
        @AvailableQuantity = [AvailableQuantity]
    FROM [dbo].[Equipments]
    WHERE [Id] = @EquipmentId;

    IF @PricePerDay IS NULL
        THROW 50001, N'Инвентарь с указанным идентификатором не найден.', 1;

    IF @EndDate < @StartDate
        THROW 50002, N'Дата окончания не может быть раньше даты начала.', 1;

    IF @AvailableQuantity <= 0
        THROW 50003, N'Инвентарь отсутствует в наличии.', 1;

    DECLARE @Days int = DATEDIFF(DAY, @StartDate, @EndDate) + 1;
    DECLARE @ServiceFee decimal(18,2) = 10;
    DECLARE @RentalPrice decimal(18,2) = CAST(@PricePerDay AS decimal(18,2)) * @Days;
    DECLARE @TotalDue decimal(18,2) = @RentalPrice + @ServiceFee + @Deposit + @DeliveryCost;

    SELECT
        @Days AS [Days],
        @PricePerDay AS [PricePerDay],
        @RentalPrice AS [RentalPrice],
        @ServiceFee AS [ServiceFee],
        @Deposit AS [Deposit],
        @DeliveryCost AS [DeliveryCost],
        @TotalDue AS [TotalDue];
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [dbo].[sp_report_revenue]
    @DateFrom date,
    @DateTo date
AS
BEGIN
    SET NOCOUNT ON;

    IF @DateTo < @DateFrom
        THROW 50004, N'Дата окончания периода не может быть раньше даты начала.', 1;

    SELECT
        c.[Id] AS [CategoryId],
        c.[Name] AS [CategoryName],
        COUNT(b.[Id]) AS [BookingsCount],
        ISNULL(SUM(b.[TotalPrice]), 0) AS [RentalRevenue],
        ISNULL(SUM(b.[DeliveryCost]), 0) AS [DeliveryRevenue],
        ISNULL(SUM(b.[TotalPrice] + b.[DeliveryCost]), 0) AS [TotalRevenue]
    FROM [dbo].[Categories] AS c
    LEFT JOIN [dbo].[Equipments] AS e ON e.[CategoryId] = c.[Id]
    LEFT JOIN [dbo].[Bookings] AS b ON b.[EquipmentId] = e.[Id]
        AND b.[Status] IN (N'Подтверждено', N'Завершено')
        AND b.[StartDate] >= @DateFrom
        AND b.[StartDate] < DATEADD(DAY, 1, @DateTo)
    GROUP BY c.[Id], c.[Name]
    ORDER BY [TotalRevenue] DESC;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_report_revenue];");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_calculate_booking];");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[v_supplier_stats];");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[v_booking_details];");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[v_available_equipment];");
        }
    }
}
