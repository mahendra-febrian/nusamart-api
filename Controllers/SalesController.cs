using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NusaMartApi.Data;
using NusaMartApi.DTOs;
using NusaMartApi.Models;

namespace NusaMartApi.Controllers;

[ApiController]
[Route("sales")]
public class SalesController : ControllerBase
{
    private const int PointsPerBlock = 100;
    private const long DiscountPerBlock = 10_000L; // 100 points = Rp10.000
    private const long SpendPerEarnedPoint = 10_000L; // 1 point per Rp10.000 of total

    private static readonly HashSet<string> AllowedPaymentMethods =
        new(StringComparer.OrdinalIgnoreCase) { "CASH", "QRIS", "DEBIT" };

    private readonly NusaMartDbContext _db;

    public SalesController(NusaMartDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [Authorize(Roles = "Cashier")]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleRequest? request)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized(new { message = "Unauthorized" });

        var errors = new Dictionary<string, List<string>>();

        void AddError(string field, string msg)
        {
            if (!errors.TryGetValue(field, out var list))
            {
                list = new List<string>();
                errors[field] = list;
            }
            list.Add(msg);
        }

        if (request is null)
        {
            AddError("body", "Request body is required");
            return UnprocessableEntity(new { message = "Invalid field", errors });
        }

        if (string.IsNullOrWhiteSpace(request.PaymentMethod) ||
            !AllowedPaymentMethods.Contains(request.PaymentMethod.Trim()))
        {
            AddError("payment_method", "Must be CASH, QRIS, or DEBIT");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            AddError("items", "Must contain at least 1 item");
        }
        else
        {
            for (var i = 0; i < request.Items.Count; i++)
            {
                var item = request.Items[i];
                if (string.IsNullOrWhiteSpace(item.Sku))
                    AddError($"items.{i}.sku", "SKU is required");

                if (item.Qty < 1)
                    AddError($"items.{i}.qty", "Must be at least 1");
            }
        }

        if (request.RedeemPoints && string.IsNullOrWhiteSpace(request.MemberPhone))
        {
            AddError("member_phone", "Member phone is required when redeem_points is true");
        }

        if (errors.Count > 0)
            return UnprocessableEntity(new { message = "Invalid field", errors });

        var normalizedPaymentMethod = request!.PaymentMethod!.Trim().ToUpperInvariant();

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            Member? member = null;
            if (!string.IsNullOrWhiteSpace(request.MemberPhone))
            {
                var phone = request.MemberPhone.Trim();
                member = await _db.Members.FirstOrDefaultAsync(m => m.Phone == phone);
                if (member is null)
                {
                    AddError("member_phone", "Member not found");
                    return UnprocessableEntity(new { message = "Invalid field", errors });
                }
            }

            var distinctSkus = request.Items!
                .Select(i => i.Sku!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var productsBySku = await _db.Products
                .Where(p => p.DeletedAt == null && distinctSkus.Contains(p.Sku))
                .ToDictionaryAsync(p => p.Sku, StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < request.Items!.Count; i++)
            {
                var sku = request.Items[i].Sku!.Trim();
                if (!productsBySku.ContainsKey(sku))
                    AddError($"items.{i}.sku", $"Product with SKU '{sku}' not found");
            }

            if (errors.Count > 0)
                return UnprocessableEntity(new { message = "Invalid field", errors });

            var totalRequestedBySku = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < request.Items.Count; i++)
            {
                var item = request.Items[i];
                var sku = item.Sku!.Trim();
                var product = productsBySku[sku];

                totalRequestedBySku[sku] = totalRequestedBySku.GetValueOrDefault(sku) + item.Qty;

                if (product.Stock < totalRequestedBySku[sku])
                {
                    AddError($"items.{i}.qty", $"Insufficient stock for {product.Name} (available: {product.Stock})");
                    return UnprocessableEntity(new
                    {
                        message = $"Insufficient stock for {product.Name}",
                        errors
                    });
                }
            }

            long subtotal = 0;
            var saleDetails = new List<SaleDetail>();
            var responseItems = new List<CreatedSaleItemDto>();

            foreach (var item in request.Items)
            {
                var sku = item.Sku!.Trim();
                var product = productsBySku[sku];
                var unitPrice = product.Price;
                var lineSubtotal = unitPrice * item.Qty;

                subtotal += lineSubtotal;
                product.Stock -= item.Qty;

                saleDetails.Add(new SaleDetail
                {
                    ProductId = product.Id,
                    Qty = item.Qty,
                    UnitPrice = unitPrice
                });

                responseItems.Add(new CreatedSaleItemDto(
                    product.Id,
                    product.Sku,
                    product.Name,
                    item.Qty,
                    unitPrice,
                    lineSubtotal));
            }

            int pointsRedeemed = 0;
            long discount = 0;

            if (member is not null && request.RedeemPoints)
            {
                var maxBlocksByPoints = member.Points / PointsPerBlock;
                var maxBlocksBySubtotal = (int)(subtotal / DiscountPerBlock);
                var blocksToRedeem = Math.Min(maxBlocksByPoints, maxBlocksBySubtotal);

                if (blocksToRedeem > 0)
                {
                    pointsRedeemed = blocksToRedeem * PointsPerBlock;
                    discount = blocksToRedeem * DiscountPerBlock;
                    member.Points -= pointsRedeemed;
                }
            }

            var total = subtotal - discount;

            int pointsEarned = 0;
            if (member is not null)
            {
                pointsEarned = (int)(total / SpendPerEarnedPoint);
                member.Points += pointsEarned;
            }

            int branchId;
            if (int.TryParse(User.FindFirstValue("branch_id"), out var claimBranchId))
            {
                branchId = claimBranchId;
            }
            else
            {
                branchId = await _db.Branches
                    .OrderBy(b => b.Id)
                    .Select(b => b.Id)
                    .FirstAsync();
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var datePrefix = $"INV-{today:yyyyMMdd}-";

            var lastInvoiceToday = await _db.Sales
                .Where(s => s.InvoiceNo.StartsWith(datePrefix))
                .OrderByDescending(s => s.InvoiceNo)
                .Select(s => s.InvoiceNo)
                .FirstOrDefaultAsync();

            var nextSeq = 1;
            if (!string.IsNullOrEmpty(lastInvoiceToday) &&
                lastInvoiceToday.Length >= datePrefix.Length + 4 &&
                int.TryParse(lastInvoiceToday[datePrefix.Length..], out var parsedSeq))
            {
                nextSeq = parsedSeq + 1;
            }

            var invoiceNo = $"{datePrefix}{nextSeq:D4}";

            var sale = new Sale
            {
                InvoiceNo = invoiceNo,
                BranchId = branchId,
                UserId = userId,
                MemberId = member?.Id,
                SaleDate = today,
                Subtotal = subtotal,
                Discount = (int)discount,
                Total = total,
                PaymentMethod = normalizedPaymentMethod,
                SaleDetails = saleDetails
            };

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            var response = new CreateSaleResponseDto(
                sale.Id,
                sale.InvoiceNo,
                sale.SaleDate,
                sale.BranchId,
                sale.UserId,
                sale.MemberId,
                sale.PaymentMethod,
                sale.Subtotal,
                sale.Discount,
                sale.Total,
                pointsRedeemed,
                pointsEarned,
                responseItems);

            return CreatedAtAction(nameof(GetByInvoiceNo), new { invoice_no = sale.InvoiceNo }, response);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMySalesByDate([FromQuery] string? date)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized(new { message = "Unauthorized" });

        DateOnly targetDate;
        if (string.IsNullOrWhiteSpace(date))
        {
            targetDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }
        else if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out targetDate))
        {
            return BadRequest(new { message = "Invalid date format. Expected YYYY-MM-DD." });
        }

        var sales = await _db.Sales
            .Include(s => s.Branch)
            .Include(s => s.Member)
            .Where(s => s.UserId == userId && s.SaleDate == targetDate)
            .OrderByDescending(s => s.Id)
            .Select(s => new SaleSummaryDto(
                s.Id,
                s.InvoiceNo,
                s.SaleDate,
                s.Branch.Name,
                s.Member != null ? s.Member.FullName : null,
                s.Subtotal,
                s.Discount,
                s.Total,
                s.PaymentMethod))
            .ToListAsync();

        return Ok(sales);
    }

    [HttpGet("{invoice_no}")]
    public async Task<IActionResult> GetByInvoiceNo([FromRoute(Name = "invoice_no")] string invoiceNo)
    {
        var sale = await _db.Sales
            .Include(s => s.Branch)
            .Include(s => s.User)
            .Include(s => s.Member)
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(s => s.InvoiceNo == invoiceNo);

        if (sale is null)
            return NotFound(new { message = "Sale not found" });

        var response = new SaleDetailResponseDto(
            sale.Id,
            sale.InvoiceNo,
            sale.SaleDate,
            new BranchDto(sale.Branch.Id, sale.Branch.Code, sale.Branch.Name, sale.Branch.City),
            sale.User.FullName,
            sale.Member is null
                ? null
                : new MemberDto(
                    sale.Member.Id,
                    sale.Member.MemberCode,
                    sale.Member.FullName,
                    sale.Member.Phone,
                    sale.Member.Points,
                    sale.Member.JoinedDate),
            sale.Subtotal,
            sale.Discount,
            sale.Total,
            sale.PaymentMethod,
            sale.SaleDetails.Select(sd => new SaleDetailItemDto(
                sd.Id,
                sd.ProductId,
                sd.Product.Sku,
                sd.Product.Name,
                sd.Qty,
                sd.UnitPrice,
                sd.Qty * sd.UnitPrice))
        );

        return Ok(response);
    }
}