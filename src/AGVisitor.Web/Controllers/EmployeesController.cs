using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Employees.Commands;
using AGVisitor.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers;

[Authorize(Policy = "CompanyAdmin")]
public class EmployeesController : Controller
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Policy = "Employee")]
    public async Task<IActionResult> Index(int pageNumber = 1, string? search = null, string? department = null)
    {
        var result = await _mediator.Send(new GetEmployeesQuery(pageNumber, 10, search, department));
        ViewBag.Search = search;
        ViewBag.Department = department;
        return View(result);
    }

    [Authorize(Policy = "Employee")]
    public async Task<IActionResult> Details(Guid id)
    {
        var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (employee == null)
            return NotFound();

        var documents = await _mediator.Send(new GetEmployeeDocumentsQuery(id));
        ViewBag.Documents = documents;
        return View(employee);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var id = await _mediator.Send(new CreateEmployeeCommand(dto));
        TempData["Success"] = "Employee created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (employee == null)
            return NotFound();

        var dto = new UpdateEmployeeDto(
            employee.FullName,
            employee.Email,
            employee.Phone,
            employee.Department,
            employee.Position,
            employee.IsActive,
            employee.EmployeeNumber
        );
        ViewBag.EmployeeId = id;
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.EmployeeId = id;
            return View(dto);
        }

        var result = await _mediator.Send(new UpdateEmployeeCommand(id, dto));
        if (!result)
            return NotFound();

        TempData["Success"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteEmployeeCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Employee deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
