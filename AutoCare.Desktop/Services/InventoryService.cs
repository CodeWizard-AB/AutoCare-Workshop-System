using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Desktop.Services;

public static class InventoryService
{
    public static List<SparePart> GetParts(string? search = null, bool lowStockOnly = false)
    {
        using var db = new AppDbContext();
        var query = db.SpareParts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.PartCode.ToLower().Contains(term) ||
                p.Name.ToLower().Contains(term) ||
                (p.Category != null && p.Category.ToLower().Contains(term)));
        }

        if (lowStockOnly)
        {
            query = query.Where(p => p.StockQuantity <= p.MinStockLevel);
        }

        return query.OrderBy(p => p.Name).ToList();
    }

    public static int GetLowStockCount()
    {
        using var db = new AppDbContext();
        return db.SpareParts.Count(p => p.StockQuantity <= p.MinStockLevel);
    }

    public static (bool Success, string Message) AddSparePart(
        string partCode, string name, string? category, decimal unitPrice, int initialStock, int minStockLevel)
    {
        if (string.IsNullOrWhiteSpace(partCode) || string.IsNullOrWhiteSpace(name))
            return (false, "Part Code and Name are required.");

        if (unitPrice < 0 || initialStock < 0 || minStockLevel < 0)
            return (false, "Price and stock quantities cannot be negative.");

        using var db = new AppDbContext();
        var code = partCode.Trim().ToUpper();

        if (db.SpareParts.Any(p => p.PartCode == code))
            return (false, $"Part code '{code}' already exists.");

        db.SpareParts.Add(new SparePart
        {
            PartCode = code,
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
            UnitPrice = unitPrice,
            StockQuantity = initialStock,
            MinStockLevel = minStockLevel
        });

        db.SaveChanges();
        return (true, "Spare part added to inventory.");
    }

    public static List<Supplier> GetSuppliers()
    {
        using var db = new AppDbContext();
        return db.Suppliers.OrderBy(s => s.CompanyName).ToList();
    }

    public static (bool Success, string Message) AddSupplier(
        string companyName, string? contactPerson, string phone, string? email, string? address)
    {
        if (string.IsNullOrWhiteSpace(companyName) || string.IsNullOrWhiteSpace(phone))
            return (false, "Company Name and Phone are required.");

        using var db = new AppDbContext();
        db.Suppliers.Add(new Supplier
        {
            CompanyName = companyName.Trim(),
            ContactPerson = string.IsNullOrWhiteSpace(contactPerson) ? null : contactPerson.Trim(),
            Phone = phone.Trim(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim()
        });

        db.SaveChanges();
        return (true, "Supplier registered successfully.");
    }

    public static List<PurchaseOrder> GetPurchaseOrders()
    {
        using var db = new AppDbContext();
        return db.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Items)
                .ThenInclude(i => i.Part)
            .OrderByDescending(po => po.OrderDate)
            .ToList();
    }

    public static (bool Success, string Message) CreateAndReceiveRestock(
        int supplierId, int partId, int quantity, decimal unitCost)
    {
        if (quantity <= 0)
            return (false, "Restock quantity must be at least 1.");

        if (unitCost < 0)
            return (false, "Unit cost cannot be negative.");

        using var db = new AppDbContext();
        var part = db.SpareParts.Find(partId);
        if (part == null)
            return (false, "Selected spare part was not found.");

        var purchaseOrder = new PurchaseOrder
        {
            SupplierId = supplierId,
            OrderDate = DateTime.Now,
            TotalCost = quantity * unitCost,
            Status = "Received",
            Items = new List<PurchaseOrderItem>
            {
                new PurchaseOrderItem
                {
                    PartId = partId,
                    Quantity = quantity,
                    UnitCost = unitCost
                }
            }
        };

        // Increment stock immediately upon receiving
        part.StockQuantity += quantity;

        db.PurchaseOrders.Add(purchaseOrder);
        db.SaveChanges();
        return (true, $"Restocked +{quantity} units of {part.Name}. New stock: {part.StockQuantity}.");
    }
}