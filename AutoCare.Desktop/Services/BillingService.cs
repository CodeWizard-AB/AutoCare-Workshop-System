using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Desktop.Services;

public static class BillingService
{
    public static List<ServiceOrder> GetUnbilledOrders()
    {
        using var db = new AppDbContext();
        return db.ServiceOrders
            .Include(so => so.Vehicle)
                .ThenInclude(v => v.Customer)
            .Include(so => so.Items)
            .Where(so => so.Invoice == null)
            .OrderByDescending(so => so.CreatedAt)
            .ToList();
    }

    public static List<Invoice> GetAllInvoices()
    {
        using var db = new AppDbContext();
        return db.Invoices
            .Include(i => i.ServiceOrder)
                .ThenInclude(so => so.Vehicle)
                    .ThenInclude(v => v.Customer)
            .Include(i => i.ServiceOrder)
                .ThenInclude(so => so.Items)
            .Include(i => i.Payments)
                .ThenInclude(p => p.ReceivedByUser)
            .OrderByDescending(i => i.IssuedDate)
            .ToList();
    }

    public static (bool Success, string Message) GenerateInvoice(int serviceOrderId, decimal discountAmount)
    {
        if (discountAmount < 0)
            return (false, "Discount cannot be negative.");

        using var db = new AppDbContext();
        var order = db.ServiceOrders
            .Include(so => so.Items)
            .Include(so => so.Invoice)
            .FirstOrDefault(so => so.Id == serviceOrderId);

        if (order == null)
            return (false, "Service order not found.");

        if (order.Invoice != null)
            return (false, "An invoice already exists for this service order.");

        if (!order.Items.Any())
            return (false, "Cannot generate an invoice for a job card with zero parts or labor items.");

        var partsTotal = order.Items.Where(i => i.ItemType == "Part").Sum(i => i.LineTotal);
        var laborTotal = order.Items.Where(i => i.ItemType == "Labor").Sum(i => i.LineTotal);
        var subTotal = partsTotal + laborTotal;

        if (discountAmount > subTotal)
            return (false, "Discount cannot exceed the total bill amount.");

        var nextId = (db.Invoices.Max(i => (int?)i.Id) ?? 0) + 1;
        var invoiceNumber = $"INV-{DateTime.Now.Year}-{nextId:D3}";
        var grandTotal = subTotal - discountAmount;

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            ServiceOrderId = order.Id,
            PartsTotal = partsTotal,
            LaborTotal = laborTotal,
            DiscountAmount = discountAmount,
            GrandTotal = grandTotal,
            PaymentStatus = grandTotal == 0 ? "Paid" : "Unpaid",
            IssuedDate = DateTime.Now
        };

        db.Invoices.Add(invoice);
        db.SaveChanges();
        return (true, $"Invoice {invoiceNumber} generated for ৳ {grandTotal:N2}.");
    }

    public static (bool Success, string Message) RecordPayment(int invoiceId, decimal amountPaid, string paymentMethod)
    {
        if (amountPaid <= 0)
            return (false, "Payment amount must be greater than zero.");

        if (AuthService.CurrentUser == null)
            return (false, "No active user session.");

        using var db = new AppDbContext();
        var invoice = db.Invoices
            .Include(i => i.Payments)
            .Include(i => i.ServiceOrder)
            .FirstOrDefault(i => i.Id == invoiceId);

        if (invoice == null)
            return (false, "Invoice not found.");

        var alreadyPaid = invoice.Payments.Sum(p => p.AmountPaid);
        var balanceDue = invoice.GrandTotal - alreadyPaid;

        if (balanceDue <= 0)
            return (false, "This invoice is already paid in full.");

        if (amountPaid > balanceDue)
            return (false, $"Amount exceeds remaining balance of ৳ {balanceDue:N2}.");

        db.Payments.Add(new Payment
        {
            InvoiceId = invoice.Id,
            AmountPaid = amountPaid,
            PaymentMethod = paymentMethod,
            PaymentDate = DateTime.Now,
            ReceivedByUserId = AuthService.CurrentUser.Id
        });

        var newTotalPaid = alreadyPaid + amountPaid;
        invoice.PaymentStatus = newTotalPaid >= invoice.GrandTotal ? "Paid" : "Partial";

        // Automatically mark job card Delivered once paid in full
        if (invoice.PaymentStatus == "Paid" && invoice.ServiceOrder.Status == "Completed")
        {
            invoice.ServiceOrder.Status = "Delivered";
        }

        db.SaveChanges();
        return (true, $"Recorded ৳ {amountPaid:N2} via {paymentMethod}. Status: {invoice.PaymentStatus}.");
    }
}