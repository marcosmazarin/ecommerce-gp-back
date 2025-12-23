using EcommerceGP.Application.DTOs;
using EcommerceGP.Domain.Entities;
using EcommerceGP.Infrastructure.Repositories;
using Mapster;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace EcommerceGP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressRepository _addressRepository;

        public AddressController(IAddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }

        // GET: api/address/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AddressDto>> Get(Guid id)
        {
            var address = await _addressRepository.GetByIdAsync(id);
            if (address == null)
                return NotFound();

            var dto = new AddressDto
            {
                ZipCode = address.ZipCode,
                Street = address.Street,
                Number = address.Number,
                Complement = address.Complement,
                Neighborhood = address.Neighborhood,
                City = address.City,
                State = address.State
            };
            return Ok(dto);
        }

        // POST: api/address
        [HttpPost]
        public async Task<ActionResult<Address>> Create([FromBody] AddressDto dto, [FromQuery] Guid userId)
        {
            var address = new Address
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ZipCode = dto.ZipCode,
                Street = dto.Street,
                Number = dto.Number,
                Complement = dto.Complement,
                Neighborhood = dto.Neighborhood,
                City = dto.City,
                State = dto.State,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            Address created = await _addressRepository.CreateAsync(address);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created.Adapt<AddressDto>());
        }

        // PUT: api/address/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Address>> Update(Guid id, [FromBody] AddressDto dto)
        {
            var address = await _addressRepository.GetByIdAsync(id);
            if (address == null)
                return NotFound();

            address.ZipCode = dto.ZipCode;
            address.Street = dto.Street;
            address.Number = dto.Number;
            address.Complement = dto.Complement;
            address.Neighborhood = dto.Neighborhood;
            address.City = dto.City;
            address.State = dto.State;
            address.UpdatedAt = DateTime.UtcNow;

            var updated = await _addressRepository.UpdateAsync(address);
            return Ok(updated);
        }

        // DELETE: api/address/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var address = await _addressRepository.GetByIdAsync(id);
            if (address == null)
                return NotFound();

            await _addressRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}