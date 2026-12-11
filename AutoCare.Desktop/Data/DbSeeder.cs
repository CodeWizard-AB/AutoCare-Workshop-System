using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using AutoCare.Desktop.Models;

namespace AutoCare.Desktop.Data;

public static class DbSeeder
{
    public static void SeedDefaultData()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        SeedUsers(db);
        SeedCustomersAndVehicles(db);
        SeedSuppliersAndParts(db);
        SeedPurchaseOrders(db);
        SeedServiceOrdersInvoicesAndPayments(db);
    }

    private static void SeedUsers(AppDbContext db)
    {
        if (db.Users.Count() >= 15) return;

        var staffList = new List<(string Name, string User, string Pass, string Role, string Phone)>
        {
            ("System Administrator", "admin", "admin123", "Admin", "01700000001"),
            ("Workshop Manager", "manager", "manager123", "Manager", "01700000002"),
            ("Front Desk Receptionist", "reception", "reception123", "Receptionist", "01700000003"),
            ("Senior Mechanic", "mechanic", "mechanic123", "Mechanic", "01700000004"),
            ("Ariful Islam", "ariful", "pass123", "Mechanic", "01711000005"),
            ("Mahmudul Hasan", "mahmud", "pass123", "Mechanic", "01711000006"),
            ("Sabbir Ahmed", "sabbir", "pass123", "Mechanic", "01711000007"),
            ("Tanvir Hossain", "tanvir", "pass123", "Mechanic", "01711000008"),
            ("Nusrat Jahan", "nusrat", "pass123", "Receptionist", "01711000009"),
            ("Farhana Akter", "farhana", "pass123", "Receptionist", "01711000010"),
            ("Rezaul Karim", "rezaul", "pass123", "Manager", "01711000011"),
            ("Mehedi Hasan", "mehedi", "pass123", "Mechanic", "01711000012"),
            ("Shakil Khan", "shakil", "pass123", "Mechanic", "01711000013"),
            ("Sumaiya Rahman", "sumaiya", "pass123", "Receptionist", "01711000014"),
            ("Zahidul Alam", "zahid", "pass123", "Admin", "01711000015")
        };

        foreach (var s in staffList)
        {
            if (!db.Users.Any(u => u.Username == s.User))
            {
                db.Users.Add(new User
                {
                    FullName = s.Name,
                    Username = s.User,
                    PasswordHash = HashPassword(s.Pass),
                    Role = s.Role,
                    Phone = s.Phone,
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddDays(-30)
                });
            }
        }
        db.SaveChanges();
    }

    private static void SeedCustomersAndVehicles(AppDbContext db)
    {
        if (db.Customers.Count() < 15)
        {
            var customers = new List<(string Name, string Phone, string Email, string Address)>
            {
                ("Rafiqul Islam", "01711220001", "rafiq.islam@example.com", "House 12, Road 4, Uttara, Dhaka"),
                ("Tahmid Chowdhury", "01711220002", "tahmid.c@example.com", "Flat 4B, Dhanmondi R/A, Dhaka"),
                ("Nasrin Sultana", "01711220003", "nasrin.s@example.com", "Banani Block C, Dhaka"),
                ("Kamrul Hasan", "01711220004", "kamrul.h@example.com", "Mirpur DOHS, Avenue 2, Dhaka"),
                ("Faisal Mahmud", "01711220005", "faisal.m@example.com", "Gulshan 2, Road 45, Dhaka"),
                ("Sharmin Akter", "01711220006", "sharmin.a@example.com", "Bashundhara R/A, Block D, Dhaka"),
                ("Mizanur Rahman", "01711220007", "mizan.r@example.com", "Mohammadpur, Iqbal Road, Dhaka"),
                ("Tariqul Alam", "01711220008", "tariq.a@example.com", "Badda Link Road, Dhaka"),
                ("Sadia Afrin", "01711220009", "sadia.afrin@example.com", "Lalmatia Block B, Dhaka"),
                ("Jubayer Hossain", "01711220010", "jubayer.h@example.com", "Khilgaon Chowdhurypara, Dhaka"),
                ("Anisur Rahman", "01711220011", "anisur.r@example.com", "Nikunja 2, Road 8, Dhaka"),
                ("Faruk Ahmed", "01711220012", "faruk.ahmed@example.com", "Tejgaon Industrial Area, Dhaka"),
                ("Rashedul Karim", "01711220013", "rashed.k@example.com", "Baridhara J Block, Dhaka"),
                ("Nadia Islam", "01711220014", "nadia.islam@example.com", "Wari, Rankin Street, Dhaka"),
                ("Shafiqul Alam", "01711220015", "shafiq.alam@example.com", "Eskaton Garden Road, Dhaka")
            };

            for (int i = 0; i < customers.Count; i++)
            {
                var c = customers[i];
                if (!db.Customers.Any(x => x.Phone == c.Phone))
                {
                    db.Customers.Add(new Customer
                    {
                        FullName = c.Name,
                        Phone = c.Phone,
                        Email = c.Email,
                        Address = c.Address,
                        CreatedAt = DateTime.Now.AddDays(-(25 - i))
                    });
                }
            }
            db.SaveChanges();
        }

        if (db.Vehicles.Count() < 15)
        {
            var allCustomers = db.Customers.OrderBy(c => c.Id).Take(15).ToList();
            var vehicles = new List<(string Plate, string Make, string Model, int Year, string Color, int Mileage)>
            {
                ("DHAKA-METRO-GA-15-4821", "Toyota", "Corolla Axio", 2018, "Silver", 48200),
                ("DHAKA-METRO-GHA-13-7742", "Honda", "Vezel Hybrid", 2019, "Pearl White", 39500),
                ("DHAKA-METRO-GA-21-1093", "Toyota", "Allion A15", 2017, "Wine Red", 61400),
                ("DHAKA-METRO-CHA-51-3310", "Toyota", "Noah X", 2016, "Black", 74800),
                ("DHAKA-METRO-GA-29-8854", "Mazda", "Axela", 2018, "Soul Red", 44100),
                ("DHAKA-METRO-GHA-17-6520", "Mitsubishi", "Outlander PHEV", 2020, "Titanium Grey", 31200),
                ("DHAKA-METRO-GA-19-4402", "Nissan", "X-Trail", 2018, "White", 52900),
                ("DHAKA-METRO-GA-33-9127", "Toyota", "Premio F", 2019, "Silver", 36700),
                ("DHAKA-METRO-KA-11-2084", "Hyundai", "Tucson", 2021, "Blue", 24300),
                ("DHAKA-METRO-GA-25-6719", "Honda", "Civic Turbo", 2019, "Grey", 41800),
                ("DHAKA-METRO-GHA-15-5501", "Toyota", "Harrier", 2018, "Black", 49600),
                ("DHAKA-METRO-GA-14-3988", "Toyota", "Fielder Hybrid", 2017, "White", 68900),
                ("DHAKA-METRO-CHA-53-7104", "Toyota", "HiAce GL", 2016, "Silver", 92400),
                ("DHAKA-METRO-GA-31-8420", "Suzuki", "Ciaz", 2020, "Brown", 28700),
                ("DHAKA-METRO-GHA-18-9932", "Kia", "Sportage", 2021, "White", 21500)
            };

            for (int i = 0; i < vehicles.Count && i < allCustomers.Count; i++)
            {
                var v = vehicles[i];
                if (!db.Vehicles.Any(x => x.RegistrationNumber == v.Plate))
                {
                    db.Vehicles.Add(new Vehicle
                    {
                        CustomerId = allCustomers[i].Id,
                        RegistrationNumber = v.Plate,
                        Make = v.Make,
                        Model = v.Model,
                        Year = v.Year,
                        Color = v.Color,
                        CurrentMileage = v.Mileage
                    });
                }
            }
            db.SaveChanges();
        }
    }

    private static void SeedSuppliersAndParts(AppDbContext db)
    {
        if (db.Suppliers.Count() < 15)
        {
            var suppliers = new List<(string Company, string Contact, string Phone, string Email, string Address)>
            {
                ("Dhaka Auto Parts Ltd.", "Kamal Uddin", "01811330001", "sales@dhakaautoparts.com", "Tejgaon I/A, Dhaka"),
                ("Navana Genuine Spares", "Rezaul Haque", "01811330002", "spares@navana-auto.com", "Tejgaon Link Road, Dhaka"),
                ("Bengal Lubricants & Oils", "Sajjad Hossain", "01811330003", "orders@bengallube.com", "Motijheel C/A, Dhaka"),
                ("Bangla Motor House", "Harun Or Rashid", "01811330004", "info@banglamotor.com", "Banglamotor, Dhaka"),
                ("Uttara Tire & Battery Hub", "Monirul Islam", "01811330005", "hub@uttaratire.com", "Sector 7, Uttara, Dhaka"),
                ("Nippon Japanese Parts BD", "Kenji Takahashi", "01811330006", "bd@nipponparts.com", "Gulshan 1, Dhaka"),
                ("Rahimafrooz Power Solutions", "Ziaul Ahsan", "01811330007", "auto@rahimafrooz.com", "Mohakhali C/A, Dhaka"),
                ("Apex Brake & Clutch Co.", " Delwar Hossain", "01811330008", "supply@apexbrake.com", "Dholaikhal, Dhaka"),
                ("Metro Filter & Belt Supply", "Mostafizur Rahman", "01811330009", "metrofilter@example.com", "Mirpur 10, Dhaka"),
                ("Prime AC & Cooling Systems", "ashraful Alam", "01811330010", "primeac@example.com", "Kakrail, Dhaka"),
                ("Continental Suspension BD", "Habibur Rahman", "01811330011", "info@contisuspension.com", "Badda, Dhaka"),
                ("Star Spark & Ignition Ltd.", "Nazmul Huda", "01811330012", "sales@starignition.com", "Elephant Road, Dhaka"),
                ("City Auto Glass & Body", "Liton Mia", "01811330013", "cityglass@example.com", "Gabtoli, Dhaka"),
                ("Global Hybrid Battery Care", "Samiul Bashir", "01811330014", "hybrid@globalbd.com", "Banani Road 11, Dhaka"),
                ("Eastern Bearings & Seals", "Farid Uddin", "01811330015", "eastern@bearingsbd.com", "Nawabpur Road, Dhaka")
            };

            foreach (var s in suppliers)
            {
                if (!db.Suppliers.Any(x => x.CompanyName == s.Company))
                {
                    db.Suppliers.Add(new Supplier
                    {
                        CompanyName = s.Company,
                        ContactPerson = s.Contact,
                        Phone = s.Phone,
                        Email = s.Email,
                        Address = s.Address
                    });
                }
            }
            db.SaveChanges();
        }

        if (db.SpareParts.Count() < 15)
        {
            // Includes 4 low-stock items (Stock <= MinStockLevel) so Low-Stock alerts trigger immediately
            var parts = new List<(string Code, string Name, string Cat, decimal Price, int Stock, int Min)>
            {
                ("OIL-5W30-4L", "Synthetic Engine Oil 5W-30 (4L)", "Lubricants", 3800m, 18, 5),
                ("OIL-0W20-4L", "Hybrid Engine Oil 0W-20 (4L)", "Lubricants", 4200m, 14, 5),
                ("FLT-OIL-TOY", "Toyota Genuine Oil Filter", "Filters", 650m, 25, 8),
                ("FLT-AIR-01", "Engine Air Intake Filter", "Filters", 950m, 4, 6),       // Low stock!
                ("FLT-CAB-02", "Cabin AC HEPA Filter", "Filters", 850m, 16, 5),
                ("BRK-PAD-F", "Front Ceramic Brake Pad Set", "Brakes", 3200m, 11, 4),
                ("BRK-PAD-R", "Rear Brake Shoe & Pad Set", "Brakes", 2600m, 3, 5),       // Low stock!
                ("BRK-FLD-DOT4", "DOT-4 Brake Fluid (500ml)", "Lubricants", 550m, 22, 6),
                ("SPK-IRID-4", "Denso Iridium Spark Plug (Set of 4)", "Ignition", 3600m, 9, 4),
                ("BAT-12V-45", "12V 45Ah Maintenance-Free Battery", "Electrical", 6800m, 2, 4), // Low stock!
                ("WIP-BLD-24", "All-Weather Silicone Wiper Blade Pair", "Body & Glass", 1100m, 19, 5),
                ("CLT-GRN-2L", "Long-Life Radiator Coolant (2L)", "Cooling", 900m, 15, 5),
                ("BLT-SRP-06", "6PK Serpentine Drive Belt", "Engine", 1450m, 8, 3),
                ("SHK-ABS-F", "Front Gas Shock Absorber Pair", "Suspension", 7500m, 6, 3),
                ("ATF-WS-4L", "Toyota ATF WS Transmission Fluid (4L)", "Lubricants", 4400m, 3, 5) // Low stock!
            };

            foreach (var p in parts)
            {
                if (!db.SpareParts.Any(x => x.PartCode == p.Code))
                {
                    db.SpareParts.Add(new SparePart
                    {
                        PartCode = p.Code,
                        Name = p.Name,
                        Category = p.Cat,
                        UnitPrice = p.Price,
                        StockQuantity = p.Stock,
                        MinStockLevel = p.Min
                    });
                }
            }
            db.SaveChanges();
        }
    }

    private static void SeedPurchaseOrders(AppDbContext db)
    {
        if (db.PurchaseOrders.Count() >= 15) return;

        var suppliers = db.Suppliers.OrderBy(s => s.Id).Take(15).ToList();
        var parts = db.SpareParts.OrderBy(p => p.Id).Take(15).ToList();
        if (!suppliers.Any() || !parts.Any()) return;

        int existing = db.PurchaseOrders.Count();
        for (int i = existing; i < 15; i++)
        {
            var supplier = suppliers[i % suppliers.Count];
            var part = parts[i % parts.Count];
            var qty = 5 + (i % 10);
            var unitCost = Math.Round(part.UnitPrice * 0.72m, 0);

            db.PurchaseOrders.Add(new PurchaseOrder
            {
                SupplierId = supplier.Id,
                OrderDate = DateTime.Now.AddDays(-(20 - i)),
                TotalCost = qty * unitCost,
                Status = i == 14 ? "Ordered" : "Received",
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        PartId = part.Id,
                        Quantity = qty,
                        UnitCost = unitCost
                    }
                }
            });
        }
        db.SaveChanges();
    }

    private static void SeedServiceOrdersInvoicesAndPayments(AppDbContext db)
    {
        if (db.ServiceOrders.Count() >= 15) return;

        var vehicles = db.Vehicles.OrderBy(v => v.Id).Take(15).ToList();
        var mechanics = db.Users.Where(u => u.Role == "Mechanic").OrderBy(u => u.Id).ToList();
        var staffReceiver = db.Users.FirstOrDefault(u => u.Role == "Receptionist") ?? db.Users.First();
        var parts = db.SpareParts.OrderBy(p => p.Id).ToList();

        if (!vehicles.Any() || !mechanics.Any() || parts.Count < 5) return;

        var scenarios = new List<(string Complaint, string Notes, string Status, int PartIdx, int Qty, string LaborDesc, decimal LaborFee)>
        {
            ("Routine 5,000 km oil & filter service", "Drained old oil, replaced filter, checked tire pressure.", "Delivered", 0, 1, "Full Engine Oil & Filter Service", 800m),
            ("Squeaking noise when braking", "Front brake pads worn down to 15%. Replaced pad set.", "Delivered", 5, 1, "Front Brake Pad Replacement & Rotor Clean", 1200m),
            ("Hybrid system check & oil change", "Scanned OBD2, no fault codes. Replaced 0W-20 oil.", "Delivered", 1, 1, "Hybrid Diagnostics & Oil Service", 1500m),
            ("AC cooling weak in afternoon traffic", "Cabin filter clogged with dust. Replaced HEPA filter.", "Completed", 4, 1, "AC Cabin Filter & Gas Pressure Check", 700m),
            ("Engine misfire at idle", "Cylinder 3 spark plug fouled. Replaced all 4 iridium plugs.", "Completed", 8, 1, "Spark Plug Replacement & Throttle Body Clean", 1400m),
            ("Car struggles to start in morning", "12V auxiliary battery voltage dropped to 10.8V. Replaced battery.", "Delivered", 9, 1, "Battery Replacement & Alternator Load Test", 600m),
            ("Transmission jerking between 2nd and 3rd gear", "ATF fluid degraded. Flushed and refilled Toyota ATF WS.", "Completed", 14, 1, "Automatic Transmission Fluid Flush", 1800m),
            ("Heavy clunking over speed breakers", "Front shock absorbers leaking oil. Replaced front pair.", "InProgress", 13, 1, "Front Suspension Strut Replacement", 2500m),
            ("Squealing belt noise on cold start", "Serpentine belt cracked. Installed new 6PK drive belt.", "InProgress", 12, 1, "Drive Belt Replacement & Tensioner Check", 900m),
            ("Engine overheating warning on highway", "Coolant level low, flushed radiator and refilled coolant.", "InProgress", 11, 2, "Cooling System Flush & Pressure Test", 1100m),
            ("Wipers streaking during rain", "Installed new silicone wiper blades and topped washer fluid.", "Delivered", 10, 1, "Wiper Blade Fitment & Windshield Check", 300m),
            ("Brake pedal feels spongy", "Bled brake lines and topped up DOT-4 brake fluid.", "Pending", 7, 1, "Four-Wheel Brake Bleeding Service", 850m),
            ("Scheduled 40,000 km major maintenance", "Replaced engine oil, oil filter, and air filter.", "Pending", 2, 1, "40k Major Inspection & Tune-up", 2000m),
            ("Rear drum brake grinding sound", "Rear brake shoes worn. Scheduled for replacement.", "Pending", 6, 1, "Rear Brake Overhaul", 1100m),
            ("Pre-trip long drive safety inspection", "Full multi-point inspection, air filter & fluid top-up.", "Pending", 3, 1, "Comprehensive 40-Point Safety Check", 1000m)
        };

        int startIdx = db.ServiceOrders.Count();
        for (int i = startIdx; i < 15; i++)
        {
            var sc = scenarios[i];
            var vehicle = vehicles[i % vehicles.Count];
            var mech = mechanics[i % mechanics.Count];
            var part = parts[sc.PartIdx % parts.Count];
            var orderNum = $"JOB-{DateTime.Now.Year}-{(i + 1):D3}";

            if (db.ServiceOrders.Any(o => o.OrderNumber == orderNum)) continue;

            var createdDate = DateTime.Now.AddDays(-(15 - i));
            var order = new ServiceOrder
            {
                OrderNumber = orderNum,
                VehicleId = vehicle.Id,
                MechanicId = mech.Id,
                Status = sc.Status,
                CustomerComplaint = sc.Complaint,
                InspectionNotes = sc.Status == "Pending" ? null : sc.Notes,
                OdometerAtService = vehicle.CurrentMileage,
                CreatedAt = createdDate,
                CompletedAt = sc.Status is "Completed" or "Delivered" ? createdDate.AddHours(4) : null,
                Items = new List<ServiceOrderItem>
                {
                    new ServiceOrderItem
                    {
                        PartId = part.Id,
                        Description = $"{part.Name} ({part.PartCode})",
                        ItemType = "Part",
                        Quantity = sc.Qty,
                        UnitPrice = part.UnitPrice,
                        LineTotal = part.UnitPrice * sc.Qty
                    },
                    new ServiceOrderItem
                    {
                        PartId = null,
                        Description = sc.LaborDesc,
                        ItemType = "Labor",
                        Quantity = 1,
                        UnitPrice = sc.LaborFee,
                        LineTotal = sc.LaborFee
                    }
                }
            };

            db.ServiceOrders.Add(order);
            db.SaveChanges();

            // Generate Invoices & Payments for Completed / Delivered jobs (and a few InProgress)
            if (sc.Status is "Completed" or "Delivered" || i < 10)
            {
                var invNum = $"INV-{DateTime.Now.Year}-{(i + 1):D3}";
                if (!db.Invoices.Any(inv => inv.InvoiceNumber == invNum))
                {
                    var partsTotal = part.UnitPrice * sc.Qty;
                    var laborTotal = sc.LaborFee;
                    var discount = (i % 3 == 0) ? 200m : 0m;
                    var grandTotal = (partsTotal + laborTotal) - discount;

                    string payStatus = sc.Status == "Delivered" ? "Paid"
                                     : sc.Status == "Completed" ? "Partial"
                                     : "Unpaid";

                    var invoice = new Invoice
                    {
                        InvoiceNumber = invNum,
                        ServiceOrderId = order.Id,
                        PartsTotal = partsTotal,
                        LaborTotal = laborTotal,
                        DiscountAmount = discount,
                        GrandTotal = grandTotal,
                        PaymentStatus = payStatus,
                        IssuedDate = createdDate.AddHours(5)
                    };

                    db.Invoices.Add(invoice);
                    db.SaveChanges();

                    if (payStatus is "Paid" or "Partial")
                    {
                        var paidAmount = payStatus == "Paid" ? grandTotal : Math.Round(grandTotal * 0.5m, 0);
                        string[] methods = { "Cash", "Card", "MobileBanking" };

                        db.Payments.Add(new Payment
                        {
                            InvoiceId = invoice.Id,
                            AmountPaid = paidAmount,
                            PaymentMethod = methods[i % methods.Length],
                            PaymentDate = createdDate.AddHours(6),
                            ReceivedByUserId = staffReceiver.Id
                        });
                        db.SaveChanges();
                    }
                }
            }
        }
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}