using EcommerceGP.Application.DTOs;
using EcommerceGP.Domain.Entities;
using EcommerceGP.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EcommerceGP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        // POST: api/user/register
        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register([FromBody] UserRegisterWithPasswordDto dto)
        {
            // Hash da senha
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Cpf = dto.Cpf,
                PasswordHash = passwordHash
            };
            var created = await _userRepository.CreateAsync(user);
            var response = new UserResponseDto
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email,
                Phone = created.Phone,
                Cpf = created.Cpf
            };
            return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
        }

        // POST: api/user/login
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] UserLoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Usuário ou senha inválidos");

            // Gerar JWT
            var token = JwtTokenHelper.GenerateToken(user);
            return Ok(token);
        }

        // GET: api/user/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> Get(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();
            var response = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Cpf = user.Cpf
            };
            return Ok(response);
        }
    }
}