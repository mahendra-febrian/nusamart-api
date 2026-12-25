namespace NusaMartApi.DTOs;

public record LoginRequest(string Email, string Password, int? BranchId = null);
public record BranchDto(int Id, string Code, string Name, string City);
public record LoginUserDto(int Id, string FullName, string Role, BranchDto? Branch);
public record LoginResponse(string Token, LoginUserDto User);

public record CategoryDto(int Id, string Name);
public record ProductDto(
    int Id,
    string Sku,
    string Name,
    int CategoryId,
    string CategoryName,
    long Price,
    long Stock,
    long MinStock,
    string? ImageUrl);

public record PaginatedResponse<T>(
    IEnumerable<T> Data,
    int Page,
    int Size,
    int TotalItems,
    int TotalPages);

public record CreateMemberRequest(string FullName, string Phone);
public record MemberDto(
    int Id,
    string MemberCode,
    string FullName,
    string Phone,
    int Points,
    DateOnly JoinedDate);

public record SaleSummaryDto(
    int Id,
    string InvoiceNo,
    DateOnly SaleDate,
    string BranchName,
    string? MemberName,
    long Subtotal,
    int Discount,
    long Total,
    string PaymentMethod);

public record SaleDetailItemDto(
    int Id,
    int ProductId,
    string Sku,
    string ProductName,
    long Qty,
    long UnitPrice,
    long LineTotal);

public record SaleDetailResponseDto(
    int Id,
    string InvoiceNo,
    DateOnly SaleDate,
    BranchDto Branch,
    string CashierName,
    MemberDto? Member,
    long Subtotal,
    int Discount,
    long Total,
    string PaymentMethod,
    IEnumerable<SaleDetailItemDto> Details);

public record CreateSaleItemRequest(
    string? Sku,
    long Qty);

public record CreateSaleRequest(
    string? MemberPhone,
    string? PaymentMethod,
    bool RedeemPoints,
    List<CreateSaleItemRequest>? Items);

public record CreatedSaleItemDto(
    int ProductId,
    string Sku,
    string Name,
    long Qty,
    long UnitPrice,
    long Subtotal);

public record CreateSaleResponseDto(
    int Id,
    string InvoiceNo,
    DateOnly SaleDate,
    int BranchId,
    int UserId,
    int? MemberId,
    string PaymentMethod,
    long Subtotal,
    int Discount,
    long Total,
    int PointsRedeemed,
    int PointsEarned,
    IEnumerable<CreatedSaleItemDto> Items);