namespace AGVisitor.Application.Interfaces;

/// <summary>
/// OCR (Optical Character Recognition) service interface.
/// Used to extract dates from uploaded documents.
/// </summary>
public interface IOcrService
{
    /// <summary>
    /// Extracts text from an image or PDF document.
    /// </summary>
    /// <param name="filePath">Path to the document file.</param>
    /// <returns>Extracted text content.</returns>
    Task<string> ExtractTextAsync(string filePath);
    
    /// <summary>
    /// Extracts date values from document text.
    /// </summary>
    /// <param name="text">Text to parse for dates.</param>
    /// <returns>List of extracted dates.</returns>
    Task<List<DateTime>> ExtractDatesAsync(string text);
    
    /// <summary>
    /// Attempts to infer ValidFrom and ValidUntil dates from a document.
    /// </summary>
    /// <param name="filePath">Path to the document.</param>
    /// <returns>Tuple of (ValidFrom, ValidUntil) - nullable values.</returns>
    Task<(DateTime? ValidFrom, DateTime? ValidUntil)> ExtractDocumentDatesAsync(string filePath);
}
