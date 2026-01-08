namespace AGVisitor.Domain.Enums;

/// <summary>
/// Types of employee documents for compliance tracking.
/// </summary>
public enum DocumentType
{
    HealthCertificate = 1,
    SafetyTraining = 2,
    BackgroundCheck = 3,
    IdentityDocument = 4,
    WorkPermit = 5,
    InsuranceCertificate = 6,
    ProfessionalLicense = 7,
    Other = 99
}
