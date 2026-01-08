using AGVisitor.Domain.Entities;
using AGVisitor.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AGVisitor.Infrastructure.Data;

/// <summary>
/// Provides seed data for development and testing.
/// Includes sample companies and users for each role.
/// </summary>
public static class SeedData
{
    // Fixed GUIDs for consistent seeding
    private static readonly Guid PortalAdminId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid Company1Id = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Company2Id = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Company3Id = Guid.Parse("20000000-0000-0000-0000-000000000003");
    
    private static readonly Guid CompanyAdmin1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid CompanyAdmin2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid CompanyAdmin3Id = Guid.Parse("30000000-0000-0000-0000-000000000003");

    // User IDs for employees
    private static readonly Guid UserEmp1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid UserEmp2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid UserEmp3Id = Guid.Parse("40000000-0000-0000-0000-000000000003");
    private static readonly Guid UserEmp4Id = Guid.Parse("40000000-0000-0000-0000-000000000004");
    private static readonly Guid UserEmp5Id = Guid.Parse("40000000-0000-0000-0000-000000000005");
    private static readonly Guid UserEmp6Id = Guid.Parse("40000000-0000-0000-0000-000000000006");

    // Real Employee IDs
    private static readonly Guid Emp1Id = Guid.Parse("50000000-0000-0000-0000-000000000001");
    private static readonly Guid Emp2Id = Guid.Parse("50000000-0000-0000-0000-000000000002");
    private static readonly Guid Emp3Id = Guid.Parse("50000000-0000-0000-0000-000000000003");
    private static readonly Guid Emp4Id = Guid.Parse("50000000-0000-0000-0000-000000000004");
    private static readonly Guid Emp5Id = Guid.Parse("50000000-0000-0000-0000-000000000005");
    private static readonly Guid Emp6Id = Guid.Parse("50000000-0000-0000-0000-000000000006");

    /// <summary>
    /// Seeds the database with initial data.
    /// </summary>
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        var passwordHasher = new PasswordHasher<User>();
        var dummyUser = new User();
        string passwordHash = passwordHasher.HashPassword(dummyUser, "Password123!");

        await SeedCompanies(context);
        await SeedUsers(context, passwordHash);
        await SeedEmployees(context);
        await SeedVisitors(context);
        await SeedEmployeeDocuments(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCompanies(ApplicationDbContext context)
    {
        var companiesToSeed = new List<Company>
        {
            new Company { Id = Company1Id, Name = "Acme Technology Ltd.", TaxNumber = "1234567890", ContactEmail = "contact@acmetech.com", ContactPhone = "+90 212 555 0001", Address = "Levent, Istanbul, Turkey", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Company { Id = Company2Id, Name = "Global Logistics Inc.", TaxNumber = "0987654321", ContactEmail = "info@globallogistics.com", ContactPhone = "+90 216 555 0002", Address = "Kadıköy, Istanbul, Turkey", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Company { Id = Company3Id, Name = "Innovate Solutions Corp.", TaxNumber = "5678901234", ContactEmail = "support@innovatesolutions.com", ContactPhone = "+90 312 555 0003", Address = "Çankaya, Ankara, Turkey", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" }
        };

        foreach (var company in companiesToSeed)
        {
            var existing = await context.Companies.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Name == company.Name);
            if (existing == null)
            {
                await context.Companies.AddAsync(company);
            }
            else if (existing.Id != company.Id)
            {
                context.Companies.Remove(existing);
                await context.Companies.AddAsync(company);
            }
        }
    }

    private static async Task SeedUsers(ApplicationDbContext context, string passwordHash)
    {
        var usersToSeed = new List<User>
        {
            new User { Id = PortalAdminId, TenantId = null, Email = "admin@agvisitor.com", PasswordHash = passwordHash, Role = UserRole.PortalAdmin, FullName = "System Administrator", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = CompanyAdmin1Id, TenantId = Company1Id, Email = "admin@acmetech.com", PasswordHash = passwordHash, Role = UserRole.CompanyAdmin, FullName = "Ahmet Yılmaz", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = CompanyAdmin2Id, TenantId = Company2Id, Email = "admin@globallogistics.com", PasswordHash = passwordHash, Role = UserRole.CompanyAdmin, FullName = "Mehmet Kaya", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = CompanyAdmin3Id, TenantId = Company3Id, Email = "admin@innovatesolutions.com", PasswordHash = passwordHash, Role = UserRole.CompanyAdmin, FullName = "Ayşe Demir", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp1Id, TenantId = Company1Id, Email = "zeynep.ozturk@acmetech.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Zeynep Öztürk", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp2Id, TenantId = Company1Id, Email = "can.arslan@acmetech.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Can Arslan", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp3Id, TenantId = Company2Id, Email = "emre.celik@globallogistics.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Emre Çelik", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp4Id, TenantId = Company2Id, Email = "elif.sahin@globallogistics.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Elif Şahin", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp5Id, TenantId = Company3Id, Email = "berk.karaca@innovatesolutions.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Berk Karaca", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new User { Id = UserEmp6Id, TenantId = Company3Id, Email = "selin.yildiz@innovatesolutions.com", PasswordHash = passwordHash, Role = UserRole.CompanyEmployee, FullName = "Selin Yıldız", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "System" }
        };

        foreach (var user in usersToSeed)
        {
            var existingUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existingUser == null)
            {
                await context.Users.AddAsync(user);
            }
            else
            {
                if (existingUser.Id != user.Id)
                {
                    context.Users.Remove(existingUser);
                    await context.Users.AddAsync(user);
                }
                else if (existingUser.PasswordHash != passwordHash)
                {
                    existingUser.PasswordHash = passwordHash;
                    context.Users.Update(existingUser);
                }
            }
        }
    }

    private static async Task SeedEmployees(ApplicationDbContext context)
    {
        var employeesToSeed = new List<Employee>
        {
            new Employee { Id = Emp1Id, TenantId = Company1Id, UserId = UserEmp1Id, FullName = "Zeynep Öztürk", Email = "zeynep.ozturk@acmetech.com", Department = "Human Resources", Position = "HR Manager", EmployeeNumber = "EMP-001", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Employee { Id = Emp2Id, TenantId = Company1Id, UserId = UserEmp2Id, FullName = "Can Arslan", Email = "can.arslan@acmetech.com", Department = "IT", Position = "Software Engineer", EmployeeNumber = "EMP-002", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Employee { Id = Emp3Id, TenantId = Company2Id, UserId = UserEmp3Id, FullName = "Emre Çelik", Email = "emre.celik@globallogistics.com", Department = "Operations", Position = "Logistics Coordinator", EmployeeNumber = "EMP-101", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Employee { Id = Emp4Id, TenantId = Company2Id, UserId = UserEmp4Id, FullName = "Elif Şahin", Email = "elif.sahin@globallogistics.com", Department = "Finance", Position = "Accountant", EmployeeNumber = "EMP-102", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Employee { Id = Emp5Id, TenantId = Company3Id, UserId = UserEmp5Id, FullName = "Berk Karaca", Email = "berk.karaca@innovatesolutions.com", Department = "R&D", Position = "Research Scientist", EmployeeNumber = "EMP-201", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Employee { Id = Emp6Id, TenantId = Company3Id, UserId = UserEmp6Id, FullName = "Selin Yıldız", Email = "selin.yildiz@innovatesolutions.com", Department = "Marketing", Position = "Content Creator", EmployeeNumber = "EMP-202", CreatedDate = DateTime.UtcNow, CreatedBy = "System" }
        };

        foreach (var emp in employeesToSeed)
        {
            var existingEmp = await context.Employees.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Email == emp.Email);
            if (existingEmp == null)
            {
                await context.Employees.AddAsync(emp);
            }
            else if (existingEmp.Id != emp.Id)
            {
                context.Employees.Remove(existingEmp);
                await context.Employees.AddAsync(emp);
            }
        }
    }

    private static async Task SeedVisitors(ApplicationDbContext context)
    {
        var visitorsToSeed = new List<Visitor>
        {
            new Visitor { TenantId = Company1Id, FullName = "Murat Can", IdentityNumber = "11111111111", VisitorCompany = "Solar Systems Ltd.", Phone = "+90 532 000 0001", Email = "murat.can@solar.com", Purpose = "Maintenance", HostEmployeeId = Emp2Id, VisitDate = DateTime.UtcNow.AddHours(-2), CheckInTime = DateTime.UtcNow.AddHours(-2), CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new Visitor { TenantId = Company2Id, FullName = "Sibel Gök", IdentityNumber = "22222222222", VisitorCompany = "Express Cargo", Phone = "+90 533 000 0002", Email = "sibel.gok@expresscargo.com", Purpose = "Delivery", HostEmployeeId = Emp3Id, VisitDate = DateTime.UtcNow.AddMinutes(-45), CheckInTime = DateTime.UtcNow.AddMinutes(-45), CreatedDate = DateTime.UtcNow, CreatedBy = "System" }
        };

        foreach (var v in visitorsToSeed)
        {
            var exists = await context.Visitors.IgnoreQueryFilters().AnyAsync(x => x.FullName == v.FullName && x.TenantId == v.TenantId);
            if (!exists)
            {
                await context.Visitors.AddAsync(v);
            }
        }
    }

    private static async Task SeedEmployeeDocuments(ApplicationDbContext context)
    {
        var documentsToSeed = new List<EmployeeDocument>
        {
            new EmployeeDocument { Id = Guid.NewGuid(), TenantId = Company1Id, EmployeeId = Emp1Id, DocumentType = DocumentType.Other, Title = "KVKK Disclosure Form", FilePath = "/uploads/documents/kvkk_zeynep.pdf", OriginalFileName = "kvkk_signed.pdf", ContentType = "application/pdf", CreatedDate = DateTime.UtcNow, CreatedBy = "System" },
            new EmployeeDocument { Id = Guid.NewGuid(), TenantId = Company1Id, EmployeeId = Emp2Id, DocumentType = DocumentType.WorkPermit, Title = "Signed Employment Contract", FilePath = "/uploads/documents/contract_can.pdf", OriginalFileName = "contract_v2.pdf", ContentType = "application/pdf", ValidUntil = DateTime.UtcNow.AddYears(1), CreatedDate = DateTime.UtcNow, CreatedBy = "System" }
        };

        foreach (var doc in documentsToSeed)
        {
            var exists = await context.EmployeeDocuments.IgnoreQueryFilters().AnyAsync(x => x.Title == doc.Title && x.EmployeeId == doc.EmployeeId);
            if (!exists)
            {
                await context.EmployeeDocuments.AddAsync(doc);
            }
        }
    }

    /// <summary>
    /// Gets seed credentials info for display/testing.
    /// </summary>
    public static string GetCredentialsInfo() => "Password for all users: Password123!";
}
