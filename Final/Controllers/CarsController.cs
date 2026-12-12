using Carentix.Application.DTOs;using Carentix.Application.Interfaces;using Carentix.Domain.Enums;using FluentValidation;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
using Carentix.Domain.Enums;
namespace Carentix.Controllers;
[ApiController][Route("api/cars")]
public class CarsController(ICarService cars,IValidator<CreateCarRequest> validator):ControllerBase{
 [HttpGet]public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=10,[FromQuery]string? search=null,[FromQuery]int? categoryId=null,[FromQuery]decimal? minPrice=null,[FromQuery]decimal? maxPrice=null,[FromQuery]string? fuelType=null,[FromQuery]string? transmission=null)=>Ok(await cars.GetAsync(page,pageSize,search,categoryId,minPrice,maxPrice,fuelType,transmission));
 [HttpGet("{id:int}")]public async Task<IActionResult> GetById(int id)=>Ok(await cars.GetByIdAsync(id));
 [Authorize(Roles="Admin")][HttpPost]public async Task<IActionResult> Create(CreateCarRequest r){await validator.ValidateAndThrowAsync(r);var id=await cars.CreateAsync(r);return CreatedAtAction(nameof(GetById),new{id},new{id});}
 [Authorize(Roles="Admin")][HttpPut("{id:int}")]public async Task<IActionResult> Update(int id,UpdateCarRequest r){await cars.UpdateAsync(id,r);return NoContent();}
 [Authorize(Roles="Admin")][HttpDelete("{id:int}")]public async Task<IActionResult> Delete(int id){await cars.DeleteAsync(id);return NoContent();}
}
