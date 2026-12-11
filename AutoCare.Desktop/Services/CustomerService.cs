using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoCare.Desktop.Services;

public static class CustomerService
{
    public static List<Customer> SearchCustomers(string? query)
    {
        using var db = new AppDbContext();
        var q = db.Customers
            .Include(c => c.Vehicles)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLower();
            q = q.Where(c =>
                c.FullName.ToLower().Contains(term) ||
                c.Phone.ToLower().Contains(term) ||
                c.Vehicles.Any(v => v.RegistrationNumber.ToLower().Contains(term)));
        }

        return q.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public static (bool Success, string Message) AddCustomer(string fullName, string phone, string? email, string? address)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            return (false, "Full Name and Phone Number are required.");

        using var db = new AppDbContext();

        if (db.Customers.Any(c => c.Phone == phone.Trim()))
            return (false, "A customer with this phone number already exists.");

        db.Customers.Add(new Customer
        {
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim()
        });

        db.SaveChanges();
        return (true, "Customer registered successfully.");
    }

    public static (bool Success, string Message) AddVehicle(
        int customerId, string regNumber, string make, string model, int year, string? color, int mileage)
    {
        if (string.IsNullOrWhiteSpace(regNumber) || string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
            return (false, "Registration Number, Make, and Model are required.");

        using var db = new AppDbContext();
        var normalizedReg = regNumber.Trim().ToUpper();

        if (db.Vehicles.Any(v => v.RegistrationNumber == normalizedReg))
            return (false, $"Vehicle '{normalizedReg}' is already registered.");

        db.Vehicles.Add(new Vehicle
        {
            CustomerId = customerId,
            RegistrationNumber = normalizedReg,
            Make = make.Trim(),
            Model = model.Trim(),
            Year = year > 1950 ? year : DateTime.Now.Year,
            Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim(),
            CurrentMileage = mileage >= 0 ? mileage : 0
        });

        db.SaveChanges();
        return (true, "Vehicle added successfully.");
    }

    public static List<ServiceOrder> GetVehicleHistory(int vehicleId)
    {
        using var db = new AppDbContext();
        return db.ServiceOrders
            .Include(so => so.Mechanic)
            .Include(so => so.Items)
            .Include(so => so.Invoice)
            .Where(so => so.VehicleId == vehicleId)
            .OrderByDescending(so => so.CreatedAt)
            .ToList();
    }
}