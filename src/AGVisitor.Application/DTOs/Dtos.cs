using AGVisitor.Domain.Enums;

namespace AGVisitor.Application.DTOs;

// Company DTOs
public record CompanyDto(
    Guid Id,
    string Name,
    string TaxNumber,
    bool IsActive,
    string? ContactEmail,
    string? ContactPhone,
    string? Address,
    DateTime CreatedDate
);

public record CreateCompanyDto(
    string Name,
    string TaxNumber,
    string? ContactEmail,
    string? ContactPhone,
    string? Address
);

public record UpdateCompanyDto(
    string Name,
    string TaxNumber,
    bool IsActive,
    string? ContactEmail,
    string? ContactPhone,
    string? Address
);

// User DTOs
public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    UserRole Role,
    bool IsActive,
    Guid? TenantId,
    DateTime? LastLoginAt
);

public record CreateUserDto(
    string Email,
    string Password,
    string FullName,
    UserRole Role,
    Guid? TenantId
);

// Employee DTOs
public record EmployeeDto(
    Guid Id,
    string FullName,
    string Email,
    string? Phone,
    string Department,
    string Position,
    bool IsActive,
    string? EmployeeNumber,
    int DocumentCount,
    int ExpiredDocumentCount
);

public record CreateEmployeeDto(
    string FullName,
    string Email,
    string? Phone,
    string Department,
    string Position,
    string? EmployeeNumber,
    bool CreateUserAccount = false,
    string? Password = null
);

public record UpdateEmployeeDto(
    string FullName,
    string Email,
    string? Phone,
    string Department,
    string Position,
    bool IsActive,
    string? EmployeeNumber
);

// Visitor DTOs
public record VisitorDto(
    Guid Id,
    string FullName,
    string IdentityNumber,
    string? VisitorCompany,
    string? Phone,
    string? Email,
    DateTime VisitDate,
    DateTime? CheckInTime,
    DateTime? CheckOutTime,
    string? Purpose,
    string? BadgeNumber,
    Guid HostEmployeeId,
    string? HostEmployeeName,
    bool IsAnonymized
);

public record CreateVisitorDto(
    string FullName,
    string IdentityNumber,
    string? VisitorCompany,
    string? Phone,
    string? Email,
    DateTime VisitDate,
    string? Purpose,
    Guid HostEmployeeId
);

public record UpdateVisitorDto(
    string FullName,
    string IdentityNumber,
    string? VisitorCompany,
    string? Phone,
    string? Email,
    DateTime VisitDate,
    string? Purpose,
    Guid HostEmployeeId
);

// Document DTOs
public record EmployeeDocumentDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    DocumentType DocumentType,
    string Title,
    string OriginalFileName,
    long FileSize,
    DateTime? ValidFrom,
    DateTime? ValidUntil,
    bool IsExpired,
    bool IsExpiringWithin30Days,
    bool DatesExtractedByOcr,
    string? Notes,
    DateTime CreatedDate
);

public record UploadDocumentDto(
    Guid EmployeeId,
    DocumentType DocumentType,
    string Title,
    DateTime? ValidFrom,
    DateTime? ValidUntil,
    string? Notes,
    bool ExtractDatesWithOcr = true
);

// Dashboard DTOs
public record DashboardSummaryDto(
    int TotalVisitorsToday,
    int TotalVisitorsThisMonth,
    int ActiveEmployees,
    int ExpiredDocuments,
    int ExpiringDocuments,
    List<ChartDataPoint> VisitorsByDay,
    List<ChartDataPoint> DocumentsByType
);

public record ChartDataPoint(string Label, int Value);

// Auth DTOs
public record LoginDto(string Email, string Password);

public record LoginResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record RefreshTokenDto(string RefreshToken);

// Audit DTOs
public record AuditLogDto(
    Guid Id,
    string EntityName,
    string EntityId,
    AuditActionType ActionType,
    string? PerformedByName,
    DateTime PerformedAt,
    string? IpAddress
);
