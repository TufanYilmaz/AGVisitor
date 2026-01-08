using AGVisitor.Application.Interfaces;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AGVisitor.Infrastructure.Services;

/// <summary>
/// OCR service implementation using Tesseract for date extraction from documents.
/// 
/// ARCHITECTURAL DECISION:
/// - Uses Tesseract OCR library for text extraction
/// - Date patterns support multiple formats (dd.MM.yyyy, yyyy-MM-dd, etc.)
/// - Falls back gracefully if OCR fails
/// - Can be replaced with Azure Form Recognizer by implementing IOcrService
/// </summary>
public class TesseractOcrService : IOcrService
{
    private readonly string _tessdataPath;

    public TesseractOcrService(string tessdataPath = "tessdata")
    {
        _tessdataPath = tessdataPath;
    }

    public async Task<string> ExtractTextAsync(string filePath)
    {
        // Note: In production, you would use Tesseract.Net or similar library
        // For now, we provide a stub implementation that can be replaced
        
        await Task.CompletedTask;
        
        // Check if file exists
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Document file not found", filePath);

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        
        // For demo purposes, return empty string
        // In production, implement actual OCR:
        // using var engine = new TesseractEngine(_tessdataPath, "eng", EngineMode.Default);
        // using var img = Pix.LoadFromFile(filePath);
        // using var page = engine.Process(img);
        // return page.GetText();
        
        return string.Empty;
    }

    public async Task<List<DateTime>> ExtractDatesAsync(string text)
    {
        await Task.CompletedTask;
        
        var dates = new List<DateTime>();
        
        if (string.IsNullOrWhiteSpace(text))
            return dates;

        // Common date patterns
        var patterns = new[]
        {
            // dd.MM.yyyy
            @"\b(\d{1,2})\.(\d{1,2})\.(\d{4})\b",
            // dd/MM/yyyy
            @"\b(\d{1,2})/(\d{1,2})/(\d{4})\b",
            // yyyy-MM-dd
            @"\b(\d{4})-(\d{1,2})-(\d{1,2})\b",
            // dd-MM-yyyy
            @"\b(\d{1,2})-(\d{1,2})-(\d{4})\b"
        };

        var dateFormats = new[]
        {
            "dd.MM.yyyy",
            "d.M.yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "dd-MM-yyyy",
            "d-M-yyyy"
        };

        foreach (var pattern in patterns)
        {
            var matches = Regex.Matches(text, pattern);
            foreach (Match match in matches)
            {
                if (DateTime.TryParseExact(match.Value, dateFormats, 
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    dates.Add(date);
                }
            }
        }

        return dates.Distinct().OrderBy(d => d).ToList();
    }

    public async Task<(DateTime? ValidFrom, DateTime? ValidUntil)> ExtractDocumentDatesAsync(string filePath)
    {
        try
        {
            var text = await ExtractTextAsync(filePath);
            var dates = await ExtractDatesAsync(text);

            if (dates.Count == 0)
                return (null, null);

            if (dates.Count == 1)
            {
                // Single date - assume it's the validity/expiry date
                return (null, dates[0]);
            }

            // Multiple dates - assume first is ValidFrom, last is ValidUntil
            return (dates.First(), dates.Last());
        }
        catch
        {
            return (null, null);
        }
    }
}
