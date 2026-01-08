using AGVisitor.Application.DTOs;
using AGVisitor.Domain.Enums;
using MediatR;

namespace AGVisitor.Application.Features.Documents.Commands;

public record UploadDocumentCommand(
    Guid EmployeeId,
    DocumentType DocumentType,
    string Title,
    string FilePath,
    string OriginalFileName,
    string ContentType,
    long FileSize,
    DateTime? ValidFrom,
    DateTime? ValidUntil,
    string? Notes,
    bool ExtractDatesWithOcr = true
) : IRequest<Guid>;

public record UpdateDocumentCommand(
    Guid Id,
    string Title,
    DateTime? ValidFrom,
    DateTime? ValidUntil,
    string? Notes
) : IRequest<bool>;

public record DeleteDocumentCommand(Guid Id) : IRequest<bool>;
