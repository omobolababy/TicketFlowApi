using Microsoft.AspNetCore.Mvc;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.Services.Interface;

namespace TicketFlowApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;
    
    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpPost("CreateEvent")]
    public async Task<IActionResult> Create([FromBody] CreateEventRequest request)
    {
        var result = await _eventService.CreateEventAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);  
    }

    [HttpGet("AvailableEvents")]
    public async Task<IActionResult> GetAvailableEvents()
    {
        var result = await _eventService.GetAvailableEventsAsync();
        
        return Ok(result); 
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllEvents()
    {
        var result = await _eventService.GetAllEventsAsync();
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEventById(int id)
    {
        var result = await _eventService.GetEventByIdAsync(id);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }
    
    [HttpGet("Bookings/{eventId}")]
    public async Task<IActionResult> GetAuditLog(int eventId)
    {
        var result = await _eventService.GetAuditLogAsync(eventId);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result); 
    }
}