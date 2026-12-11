using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Desktop.Services;

public static class ServiceOrderService
{
    public static List<ServiceOrder> GetOrders(string? statusFilter = null)
    {
        using var db = new AppDbContext();
        var query = db.ServiceOrders
            .Include(so => so.Vehicle)
                .ThenInclude(v => v.Customer)
            .Include(so => so.Mechanic)
            .Include(so => so.Items)
            .Include(so => so.Invoice)
            .AsQueryable();

        // Mechanics see only jobs assigned to them per proposal RBAC
        if (AuthService.CurrentUser?.Role == "Mechanic")
        {
            var mechId = AuthService.CurrentUser.Id;
            query = query.Where(so => so.MechanicId == mechId);
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
        {
            query = query.Where(so => so.Status == statusFilter);
        }

        return query.OrderByDescending(so => so.CreatedAt).ToList();
    }

    public static List<Vehicle> GetAllVehicles()
    {
        using var db = new AppDbContext();
        return db.Vehicles
            .Include(v => v.Customer)
            .OrderBy(v => v.RegistrationNumber)
            .ToList();
    }

    public static List<User> GetActiveMechanics()
    {
        using var db = new AppDbContext();
        return db.Users
            .Where(u => u.Role == "Mechanic" && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToList();
    }

    public static (bool Success, string Message) CreateServiceOrder(
        int vehicleId, int? mechanicId, string complaint, int odometer)
    {
        if (vehicleId <= 0)
            return (false, "Please select a registered vehicle.");

        using var db = new AppDbContext();
        var vehicle = db.Vehicles.Find(vehicleId);
        if (vehicle == null)
            return (false, "Selected vehicle not found.");

        var nextId = (db.ServiceOrders.Max(o => (int?)o.Id) ?? 0) + 1;
        var orderNumber = $"JOB-{DateTime.Now.Year}-{nextId:D3}";

        var order = new ServiceOrder
        {
            OrderNumber = orderNumber,
            VehicleId = vehicleId,
            MechanicId = mechanicId,
            Status = "Pending",
            CustomerComplaint = string.IsNullOrWhiteSpace(complaint) ? "General inspection & service" : complaint.Trim(),
            OdometerAtService = odometer > 0 ? odometer : vehicle.CurrentMileage,
            CreatedAt = DateTime.Now
        };

        if (odometer > vehicle.CurrentMileage)
        {
            vehicle.CurrentMileage = odometer;
        }

        db.ServiceOrders.Add(order);
        db.SaveChanges();
        return (true, $"Service Order {orderNumber} created.");
    }

    public static (bool Success, string Message) UpdateJobDetails(
        int orderId, int? mechanicId, string status, string inspectionNotes)
    {
        using var db = new AppDbContext();
        var order = db.ServiceOrders.Find(orderId);
        if (order == null)
            return (false, "Service order not found.");

        order.MechanicId = mechanicId;
        order.Status = status;
        order.InspectionNotes = string.IsNullOrWhiteSpace(inspectionNotes) ? null : inspectionNotes.Trim();

        if (status is "Completed" or "Delivered" && order.CompletedAt == null)
        {
            order.CompletedAt = DateTime.Now;
        }

        db.SaveChanges();
        return (true, $"Updated {order.OrderNumber} ({status}).");
    }

    public static (bool Success, string Message) AddLaborItem(
        int orderId, string description, decimal laborCharge)
    {
        if (string.IsNullOrWhiteSpace(description) || laborCharge < 0)
            return (false, "Enter a valid labor description and charge.");

        using var db = new AppDbContext();
        db.ServiceOrderItems.Add(new ServiceOrderItem
        {
            ServiceOrderId = orderId,
            PartId = null,
            Description = description.Trim(),
            ItemType = "Labor",
            Quantity = 1,
            UnitPrice = laborCharge,
            LineTotal = laborCharge
        });

        db.SaveChanges();
        return (true, "Labor charge added to job card.");
    }

    public static (bool Success, string Message) AddPartItem(
        int orderId, int partId, int quantity)
    {
        if (quantity <= 0)
            return (false, "Quantity must be at least 1.");

        using var db = new AppDbContext();
        var part = db.SpareParts.Find(partId);
        if (part == null)
            return (false, "Selected spare part not found.");

        if (part.StockQuantity < quantity)
            return (false, $"Insufficient stock for {part.Name}. Available: {part.StockQuantity}.");

        // Deduct inventory automatically
        part.StockQuantity -= quantity;

        db.ServiceOrderItems.Add(new ServiceOrderItem
        {
            ServiceOrderId = orderId,
            PartId = part.Id,
            Description = $"{part.Name} ({part.PartCode})",
            ItemType = "Part",
            Quantity = quantity,
            UnitPrice = part.UnitPrice,
            LineTotal = part.UnitPrice * quantity
        });

        db.SaveChanges();
        return (true, $"Added {quantity}x {part.Name}. Remaining stock: {part.StockQuantity}.");
    }
}