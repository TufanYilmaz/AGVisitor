using AGVisitor.Application.DTOs;
using AGVisitor.Application.Features.Companies.Commands;
using AGVisitor.Application.Features.Companies.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AGVisitor.Web.Controllers;

[Authorize(Policy = "PortalAdmin")]
public class CompaniesController : Controller
{
    private readonly IMediator _mediator;

    public CompaniesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int pageNumber = 1, string? search = null)
    {
        var result = await _mediator.Send(new GetCompaniesQuery(pageNumber, 10, search));
        ViewBag.Search = search;
        return View(result);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCompanyDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var id = await _mediator.Send(new CreateCompanyCommand(dto));
        TempData["Success"] = "Company created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var company = await _mediator.Send(new GetCompanyByIdQuery(id));
        if (company == null)
            return NotFound();

        var dto = new UpdateCompanyDto(
            company.Name,
            company.TaxNumber,
            company.IsActive,
            company.ContactEmail,
            company.ContactPhone,
            company.Address
        );
        ViewBag.CompanyId = id;
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UpdateCompanyDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CompanyId = id;
            return View(dto);
        }

        var result = await _mediator.Send(new UpdateCompanyCommand(id, dto));
        if (!result)
            return NotFound();

        TempData["Success"] = "Company updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteCompanyCommand(id));
        if (!result)
            return NotFound();

        TempData["Success"] = "Company deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
