using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Employees.Queries;
using AGVisitor.Application.Features.Visitors.Commands;
using AGVisitor.Application.Features.Visitors.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AGVisitor.Web.Controllers;

[Authorize(Policy = "Employee")]
public class VisitorsController : Controller
{
    private readonly IMediator _mediator;

    public VisitorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int pageNumber = 1, string? search = null, DateTime? from = null, DateTime? to = null)
    {
        var result = await _mediator.Send(new GetVisitorsQuery(pageNumber, 10, search, from, to, null));
        ViewBag.Search = search;
        ViewBag.FromDate = from;
        ViewBag.ToDate = to;
        return View(result);
    }

    public async Task<IActionResult> Today()
    {
        var visitors = await _mediator.Send(new GetTodaysVisitorsQuery());
        return View(visitors);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var visitor = await _mediator.Send(new GetVisitorByIdQuery(id));
        if (visitor == null)
            return NotFound();

        return View(visitor);
    }

    public async Task<IActionResult> Create()
    {
        await LoadEmployeesForDropdown();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVisitorDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadEmployeesForDropdown();
            return View(dto);
        }

        var id = await _mediator.Send(new CreateVisitorCommand(dto));
        TempData["Success"] = "Visitor registered successfully.";
        return RedirectToAction(nameof(Today));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var visitor = await _mediator.Send(new GetVisitorByIdQuery(id));
        if (visitor == null || visitor.IsAnonymized)
            return NotFound();

        await LoadEmployeesForDropdown();
        
        var dto = new UpdateVisitorDto(
            visitor.FullName,
            visitor.IdentityNumber,
            visitor.VisitorCompany,
            visitor.Phone,
            visitor.Email,
            visitor.VisitDate,
            visitor.Purpose,
            visitor.HostEmployeeId
        );
        ViewBag.VisitorId = id;
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateVisitorDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadEmployeesForDropdown();
            ViewBag.VisitorId = id;
            return View(dto);
        }

        var result = await _mediator.Send(new UpdateVisitorCommand(id, dto));
        if (!result)
            return NotFound();

        TempData["Success"] = "Visitor updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(Guid id)
    {
        var result = await _mediator.Send(new CheckInVisitorCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Visitor checked in successfully.";
        return RedirectToAction(nameof(Today));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(Guid id)
    {
        var result = await _mediator.Send(new CheckOutVisitorCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Visitor checked out successfully.";
        return RedirectToAction(nameof(Today));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> Anonymize(Guid id)
    {
        var result = await _mediator.Send(new AnonymizeVisitorCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Visitor data anonymized per KVKK/GDPR request.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CompanyAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteVisitorCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Visitor deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEmployeesForDropdown()
    {
        var employees = await _mediator.Send(new GetEmployeesQuery(1, 100, null, null));
        ViewBag.Employees = new SelectList(employees.Items, "Id", "FullName");
    }
}
