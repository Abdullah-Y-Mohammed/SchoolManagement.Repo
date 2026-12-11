using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Payments;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers;

[ApiController]
[Route("api/installments/{installmentId:int}/payments")]
[Authorize(Roles = "Admin")]
public class InstallmentsController(IPaymentService paymentService) : ControllerBase
{
    [HttpGet(Name ="GetPaymentsByInstallmentId")]
    public async Task<ActionResult<List<PaymentDto>>> GetPayments(
        int installmentId, CancellationToken ct)
        => Ok(await paymentService.GetByInstallmentIdAsync(installmentId, ct));

    [HttpPost(Name = "CreatePayment")]
    public async Task<ActionResult<PaymentDto>> CreatePayment(
        int installmentId, PaymentCreateDto dto, CancellationToken ct)
    {
        // المعرّف يأتي من المسار دائماً
        dto.InstallmentId = installmentId;

        var created = await paymentService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetPayments), new { installmentId }, created);
    }
}