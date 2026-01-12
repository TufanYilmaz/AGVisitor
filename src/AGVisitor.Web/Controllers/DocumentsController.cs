using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Documents.Commands;
using AGVisitor.Application.Features.Documents.Queries;
using AGVisitor.Application.Features.Employees.Queries;
using AGVisitor.Domain.Enums;
using AGVisitor.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AGVisitor.Web.Controllers;

[Authorize]
public class DocumentsController : Controller
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public DocumentsController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index(int pageNumber = 1)
    {
        var result = await _mediator.Send(new GetAllDocumentsQuery(pageNumber, 10));
        return View(result);
    }

    public async Task<IActionResult> Expiring()
    {
        var documents = await _mediator.Send(new GetExpiringDocumentsQuery(30));
        return View(documents);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var document = await _mediator.Send(new GetDocumentByIdQuery(id));
        if (document == null)
            return NotFound();

        return View(document);
    }

    public async Task<IActionResult> Upload(Guid? employeeId = null)
    {
        var role = _currentUser.Role;
        var myEmployeeId = _currentUser.EmployeeId;

        if (role == UserRole.CompanyEmployee.ToString())
        {
            employeeId = myEmployeeId;
        }

        if (employeeId.HasValue)
        {
            var employee = await _mediator.Send(new GetEmployeeByIdQuery(employeeId.Value));
            if (employee == null) return NotFound();
            ViewBag.EmployeeName = employee.FullName;
        }
        else
        {
            await LoadEmployeesForDropdown();
        }

        ViewBag.EmployeeId = employeeId;
        ViewBag.DocumentTypes = new SelectList(Enum.GetValues(typeof(DocumentType)));
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(UploadDocumentCommand command, IFormFile file)
    {
        // In a real app, you'd handle file storage here and set the FilePath in command.
        // For this demo, we'll assume the command already has basic info or we mock the path.
        
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("file", "Please select a file to upload.");
        }

        if (!ModelState.IsValid)
        {
            if (command.EmployeeId != Guid.Empty)
            {
                var employee = await _mediator.Send(new GetEmployeeByIdQuery(command.EmployeeId));
                if (employee != null) ViewBag.EmployeeName = employee.FullName;
            }
            else
            {
                await LoadEmployeesForDropdown();
            }
            ViewBag.EmployeeId = command.EmployeeId;
            ViewBag.DocumentTypes = new SelectList(Enum.GetValues(typeof(DocumentType)));
            return View(command);
        }

        // Mocking file save
        var fileName = Guid.NewGuid().ToString() + "_" + file!.FileName;
        var filePath = "/uploads/documents/" + fileName;

        var finalCommand = command with 
        { 
            FilePath = filePath, 
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length
        };

        var id = await _mediator.Send(finalCommand);
        TempData["Success"] = "Document uploaded successfully.";
        
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteDocumentCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Document deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEmployeesForDropdown()
    {
        var employees = await _mediator.Send(new GetEmployeesQuery(1, 100, null, null));
        ViewBag.Employees = new SelectList(employees.Items, "Id", "FullName");
    }
}
