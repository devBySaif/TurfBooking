using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurfBooking.BLL.DTOs;
using TurfBooking.BLL.Interfaces;

namespace TurfBooking.Controllers;

[ApiController]
[Route("api/owner")]
[Authorize(Roles = "TurfOwner")]
public class OwnerController(IAuthService authService, IOwnerService ownerService) : ControllerBase
{
    private async Task<IActionResult> ExecuteAsync(Func<Task<object?>> action)
    {
        try
        {
            var result = await action();
            return result is null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPost("create-owner")]
    public Task<IActionResult> CreateOwner(OwnerCreateDto request) =>
        ExecuteAsync(async () => await authService.CreateOwnerAsync(request));

    [HttpGet("profile")]
    [HttpGet("")]
    public Task<IActionResult> Profile()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return ExecuteAsync(async () => await authService.CurrentAsync(userId));
    }

    [HttpGet("turf")]
    public Task<IActionResult> GetTurf() =>
        ExecuteAsync(async () => await ownerService.TurfAsync());

    [HttpPut("turf")]
    public Task<IActionResult> UpdateTurf(TurfUpdateDto request) =>
        ExecuteAsync(async () => await ownerService.UpdateTurfAsync(request));

    [HttpGet("slots")]
    public Task<IActionResult> GetSlots([FromQuery] string? day = null) =>
        ExecuteAsync(async () => await ownerService.SlotsAsync(day));

    [HttpGet("slots/available")]
    public Task<IActionResult> GetAvailableSlots([FromQuery] DateOnly date) =>
        ExecuteAsync(async () => await ownerService.AvailableSlotsAsync(date));

    [HttpGet("slots/{id:int}")]
    public Task<IActionResult> GetSlot(int id) =>
        ExecuteAsync(async () => await ownerService.SlotAsync(id));

    [HttpPost("slots")]
    public Task<IActionResult> CreateSlot(SlotCreateDto request) =>
        ExecuteAsync(async () => await ownerService.AddSlotAsync(request));

    [HttpPut("slots/{id:int}")]
    public Task<IActionResult> UpdateSlot(int id, SlotUpdateDto request) =>
        ExecuteAsync(async () => await ownerService.UpdateSlotAsync(id, request));

    [HttpPatch("slots/{id:int}/status")]
    public Task<IActionResult> UpdateSlotStatus(int id, SlotStatusDto request) =>
        ExecuteAsync(async () => await ownerService.SetSlotStatusAsync(id, request.IsActive));

    [HttpGet("bookings")]
    public async Task<IActionResult> GetBookings() => Ok(await ownerService.BookingsAsync());

    [HttpGet("bookings/{id:int}")]
    public Task<IActionResult> GetBooking(int id) =>
        ExecuteAsync(async () => await ownerService.BookingAsync(id));

    [HttpPut("bookings/{id:int}/approve")]
    public Task<IActionResult> ApproveBooking(int id) =>
        ExecuteAsync(async () => await ownerService.SetBookingAsync(id, "Approved"));

    [HttpPut("bookings/{id:int}/reject")]
    public Task<IActionResult> RejectBooking(int id) =>
        ExecuteAsync(async () => await ownerService.SetBookingAsync(id, "Rejected"));

    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments() => Ok(await ownerService.PaymentsAsync());

    [HttpGet("payments/{id:int}")]
    public Task<IActionResult> GetPayment(int id) =>
        ExecuteAsync(async () => await ownerService.PaymentAsync(id));

    [HttpPut("payments/{id:int}/confirm")]
    public Task<IActionResult> ConfirmPayment(int id, PaymentConfirmDto request) =>
        ExecuteAsync(async () => await ownerService.ConfirmPaymentAsync(id, request.PaymentMethod));
}
