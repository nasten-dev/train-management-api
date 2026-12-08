using Microsoft.AspNetCore.Mvc;
using TrainAPI.Models;
using TrainAPI.Services;

namespace TrainAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainsController : ControllerBase
{
    private readonly ITrainService _trainService;

    public TrainsController(ITrainService trainService)
    {
        _trainService = trainService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? trainNo, string? from, string? to)
    {
        var result = await _trainService.GetAsync(trainNo, from, to);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _trainService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TrainSchedule model)
    {
        await _trainService.CreateAsync(model);
        return Ok(new { message = "Insert success" });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TrainSchedule model)
    {
        var updated = await _trainService.UpdateAsync(id, model);

        if (!updated)
            return NotFound(new { message = "Data not found" });

        return Ok(new { message = "Update success" });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _trainService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Data not found" });

        return Ok(new { message = "Delete success" });
    }
}
