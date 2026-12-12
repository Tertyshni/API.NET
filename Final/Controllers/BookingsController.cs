using System.Security.Claims;using Carentix.Application.DTOs;using Carentix.Application.Interfaces;using Carentix.Domain.Enums;using FluentValidation;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
using Carentix.Domain.Enums;
namespace Carentix.Controllers;
[ApiController][Authorize][Route("api/bookings")]
public class BookingsController(IBookingService bookings,IValidator<CreateBookingRequest> validator):ControllerBase{
 private int UserId=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 [HttpGet]public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=10,[FromQuery]int? userId=null,[FromQuery]BookingStatus? status=null,[FromQuery]DateTime? from=null,[FromQuery]DateTime? to=null){var admin=User.IsInRole("Admin");return Ok(await bookings.GetAsync(page,pageSize,admin?userId:UserId,admin,status,from,to));}
 [HttpPost]public async Task<IActionResult> Create(CreateBookingRequest r){await validator.ValidateAndThrowAsync(r);return Ok(await bookings.CreateAsync(UserId,r));}
 [HttpPatch("{id:int}/cancel")]public async Task<IActionResult> Cancel(int id){await bookings.CancelAsync(id,UserId,User.IsInRole("Admin"));return NoContent();}
}
