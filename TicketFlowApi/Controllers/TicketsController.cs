using Microsoft.AspNetCore.Mvc;
using TicketFlowApi.DTOs.Request;
using TicketFlowApi.DTOs.Response;
using TicketFlowApi.Model.Enums;
using TicketFlowApi.Repository.Interface;
using TicketFlowApi.Services.Interface;

namespace TicketFlowApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private  readonly ITicketService _ticketService;
    
    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost("BookTicket")]
    public async Task<IActionResult> Book([FromBody] BookTicketRequest request)
    {
        var result = await _ticketService.BookTicketsAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    [HttpPost("TransferTicket")]
    public async Task<IActionResult> Transfer([FromBody] TransferTicketRequest request)
    {
        var result = await _ticketService.TransferTicketAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    [HttpPost("CancelTicket")]
    public async Task<IActionResult> Cancel([FromBody] CancelTicketRequest request)
    {
        var result = await _ticketService.CancelTicketAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    [HttpGet("event/{eventId}")]
    public async Task<IActionResult> GetEventTickets(int eventId)
    {
        var result = await _ticketService.GetEventTicketsAsync(eventId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    [HttpGet("event-status/{eventId}/{status}")]
    public async Task<IActionResult> GetEventTicketsByStatus(TicketStatus status, int eventId)
    {
        var result = await _ticketService.GetEventTicketsByStatusAsync(eventId, status);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        
        return Ok(result);
    }
}