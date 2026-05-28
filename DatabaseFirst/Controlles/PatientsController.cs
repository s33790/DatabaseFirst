using DatabaseFirst.DTOs;
using DatabaseFirst.Exceptions;
using DatabaseFirst.Models;
using DatabaseFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseFirst.Controlles;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IDbService _dbService;
    public PatientsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        try
        {
            var res = await _dbService.GetPatientInfo(search);
            
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [Route("{pesel}/bedassignments")]
    [HttpPost]
    public async Task<IActionResult> AssignBed(string pesel, [FromBody] AssignBedDto dto)
    {
        try
        {
            await _dbService.AssignBedToPatient(pesel, dto);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (BadRequestException e)
        {
            return BadRequest(e.Message);
        }
    }
}