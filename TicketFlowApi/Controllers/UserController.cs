using Microsoft.AspNetCore.Mvc;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Services.Interface;

namespace TicketFlowApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        var result = await _userService.RegisterAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);   
    }
    
    [HttpGet("Tickets/{userId}")]
    public async Task<IActionResult> GetUserTickets(int userId)
    {
        var result = await _userService.GetUserWithTicketsAsync(userId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);  
    }

    [HttpGet("role/{role}")]
    public async Task<IActionResult> GetUserByRole(UserRole role)
    {
        var result = await _userService.GetUsersByRoleAsync(role);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result); 
    }

    [HttpGet("Role/{role}/{userId}")]
    public async Task<IActionResult> GetUserByRoleAndId(UserRole role, int id)
    {
        var result = await _userService.GetUserByIdAndRoleAsync(id, role);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }
    
}