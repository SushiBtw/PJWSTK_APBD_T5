using Cwiczenia5.DTOs;
using Cwiczenia5.Exceptions;
using Cwiczenia5.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cwiczenia5.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IDbService dbService) : ControllerBase
{
    private readonly IDbService _dbService = dbService;

    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        var result = await _dbService.GetAllPcsAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetPcComponents(int id)
    {
        try
        {
            var result = await _dbService.GetPcWithComponentsAsync(id);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc(CreatePcDto dto)
    {
        var result = await _dbService.CreatePcAsync(dto);
        return Created($"/api/pcs/{result.Id}", result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, UpdatePcDto dto)
    {
        try
        {
            var result = await _dbService.UpdatePcAsync(id, dto);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await _dbService.DeletePcAsync(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}