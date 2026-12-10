using Core.Common.Pagination;
using Core.DTOs.Users;
using Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(CreateUserDto dto, CancellationToken cancellationToken)
        {
            UserDto user = await _userService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
        {
            UserDto user = await _userService.GetByIdAsync(id, cancellationToken);
            return Ok(user);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<UserDto>>> GetPaged([FromQuery] UserQueryParameters parameters, CancellationToken cancellationToken)
        {
            PagedResult<UserDto> result = await _userService.GetPagedAsync(parameters, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDto>> Update(int id, UpdateUserDto dto, CancellationToken cancellationToken)
        {
            UserDto user = await _userService.UpdateAsync(id, dto, cancellationToken);
            return Ok(user);
        }

        [HttpPatch("{id:int}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, ChangePasswordDto dto, CancellationToken cancellationToken)
        {
            await _userService.ChangePasswordAsync(id, dto, cancellationToken);
            return NoContent();
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<ActionResult<UserDto>> Deactivate(int id, CancellationToken cancellationToken)
        {
            UserDto user = await _userService.DeactivateAsync(id, cancellationToken);
            return Ok(user);
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<ActionResult<UserDto>> Activate(int id, CancellationToken cancellationToken)
        {
            UserDto user = await _userService.ActivateAsync(id, cancellationToken);
            return Ok(user);
        }
    }
}
