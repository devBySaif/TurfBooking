using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurfBooking.BLL.DTOs;
using TurfBooking.BLL.Interfaces;
using TurfBooking.BLL.Services;

namespace TurfBooking.Controllers;

[ApiController]
[Route("api/customer")]
[Authorize(Roles = "Customer")]
public class CustomerController(ICustomerService customerService) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<IActionResult> ExecuteAsync(Func<Task<object?>> action)
    {
        try
        {
            var result = await action();
            return result is null ? NotFound() : Ok(result);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(CustomerRegisterDTO request)
    {
        try
        {
            var customer = await customerService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, customer);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("profile")]
    public Task<IActionResult> GetProfile() =>
        ExecuteAsync(async () => await customerService.GetProfileAsync(CurrentUserId));

    [HttpPut("profile")]
    public Task<IActionResult> UpdateProfile(CustomerProfileUpdateDTO request) =>
        ExecuteAsync(async () => await customerService.UpdateProfileAsync(CurrentUserId, request));

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDTO request)
    {
        try
        {
            var changed = await customerService.ChangePasswordAsync(CurrentUserId, request);
            return changed ? Ok(new { message = "Password updated successfully." }) : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("turf")]
    public Task<IActionResult> GetTurf() =>
        ExecuteAsync(async () => await customerService.GetTurfAsync());

    [HttpGet("slots")]
    public Task<IActionResult> GetSlots([FromQuery] string? day = null) =>
        ExecuteAsync(async () => await customerService.GetActiveSlotsAsync(day));

    [HttpGet("availability")]
    public Task<IActionResult> GetAvailability([FromQuery] DateOnly date) =>
        ExecuteAsync(async () => await customerService.GetAvailabilityAsync(date));

    [HttpPost("bookings")]
    public async Task<IActionResult> CreateBooking(CreateBookingDTO request)
    {
        try
        {
            var booking = await customerService.CreateBookingAsync(CurrentUserId, request);
            return StatusCode(StatusCodes.Status201Created, booking);
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("bookings")]
    public Task<IActionResult> GetBookings() =>
        ExecuteAsync(async () => await customerService.GetBookingsAsync(CurrentUserId));

    [HttpGet("bookings/history")]
    public Task<IActionResult> GetBookingHistory() =>
        ExecuteAsync(async () => await customerService.GetBookingHistoryAsync(CurrentUserId));

    [HttpGet("bookings/{id:int}")]
    public Task<IActionResult> GetBookingDetails(int id) =>
        ExecuteAsync(async () => await customerService.GetBookingDetailsAsync(CurrentUserId, id));

    [HttpPut("bookings/{id:int}/cancel")]
    public Task<IActionResult> CancelBooking(int id) =>
        ExecuteAsync(async () => await customerService.CancelBookingAsync(CurrentUserId, id));

    [HttpGet("payments")]
    public Task<IActionResult> GetPayments() =>
        ExecuteAsync(async () => await customerService.GetPaymentsAsync(CurrentUserId));

    [HttpGet("payments/{id:int}")]
    public Task<IActionResult> GetPaymentDetails(int id) =>
        ExecuteAsync(async () => await customerService.GetPaymentDetailsAsync(CurrentUserId, id));
}
