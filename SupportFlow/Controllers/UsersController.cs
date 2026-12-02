using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportFlow.DTOs;
using SupportFlow.Enums;
using SupportFlow.Services;
using System.Security.Claims;

namespace SupportFlow.Controllers
{
    [ApiController]
    [Route("api/Users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        [Authorize(Roles = "Admin" )]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _userService.GetUsers());
        }
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null) return NotFound();

            bool isOwner = currentUserId == id.ToString();
            bool isAdmin = User.IsInRole("Admin");
            bool isAgentViewingCustomer = User.IsInRole("Agent") && user.Role == UserRole.Customer;
            if (!isOwner && !isAdmin && !isAgentViewingCustomer) return Forbid();
            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserDto user)
        {
            try
            {
                var createdUser = await _userService.AddUser(user);
                return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto user)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);
            bool isOwner = currentUserId == id.ToString();
            bool isAdmin = User.IsInRole("Admin");
            if (!isOwner && !isAdmin) return Forbid();
            try
            {
                var updatedUser = await _userService.UpdateUser(id, user);
                if (updatedUser == null)
                {
                    return NotFound($"User with ID {id} not found.");
                }
                return Ok(updatedUser);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleDto user)
        {
            
            try
            {
                var updatedUserRole = await _userService.UpdateUserRole(id, user);
                if (updatedUserRole == null)
                {
                    return NotFound($"User with ID {id} not found.");
                }
                return Ok(updatedUserRole);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var deleted = await _userService.DeleteUser(id);
            if (!deleted)
            {
                return NotFound($"User with ID {id} not found.");
            }
            return NoContent();
        }

    }
}
