using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/bills")]
[Authorize]
public class BillsController : ControllerBase
{
    private readonly IBillService _service;

    public BillsController(IBillService service) => _service = service;

    /// <summary>Get bills (paginated). Roles: Admin, Accountant, Receptionist</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Accountant,Receptionist")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams p)
        => Ok(await _service.GetAllPagedAsync(p));

    /// <summary>Get bill by ID. Roles: Admin, Accountant, Receptionist</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Accountant,Receptionist")]
    public async Task<IActionResult> GetById(int id)
    {
        var bill = await _service.GetByIdAsync(id);
        return bill is null ? NotFound() : Ok(bill);
    }

    /// <summary>Generate a new bill. Roles: Admin, Accountant, Receptionist</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Accountant,Receptionist")]
    public async Task<IActionResult> Create([FromBody] CreateBillDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.BillId }, created);
    }

    /// <summary>Update payment status (Unpaid → Paid / Partially Paid). Roles: Admin, Accountant</summary>
    [HttpPatch("{id:int}/pay")]
    [Authorize(Roles = "Admin,Accountant")]
    public async Task<IActionResult> UpdatePayment(int id, [FromBody] UpdateBillPaymentDto dto)
    {
        var updated = await _service.UpdatePaymentStatusAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }
}
