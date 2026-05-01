using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Text.Json;
using TrainAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class TrainsController : ControllerBase
{
    private readonly IConfiguration _config;

    public TrainsController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? trainNo, string? from, string? to)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var result = await conn.QueryAsync<TrainSchedule>(
            "sp_GetTrains",
            new { TrainNo = trainNo, From = from, To = to },
            commandType: CommandType.StoredProcedure
        );

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var result = await conn.QueryFirstOrDefaultAsync<TrainSchedule>(
            @"SELECT 
                Id,
                TrainNo,
                Date,
                Time,
                Gate,
                FromLocation,
                ToLocation,
                Remark
            FROM TrainSchedules
            WHERE Id = @Id",
            new { Id = id }
        );

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TrainSchedule model)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var parameters = new DynamicParameters();

        parameters.Add("TrainNo", model.TrainNo, DbType.String);
        parameters.Add("Date", model.Date.Date, DbType.Date); 
        parameters.Add("Time", model.Time, DbType.Time);
        parameters.Add("Gate", model.Gate, DbType.String);
        parameters.Add("From", model.FromLocation, DbType.String);
        parameters.Add("To", model.ToLocation, DbType.String);
        parameters.Add("Remark", model.Remark, DbType.String);

        await conn.ExecuteAsync(
            "sp_InsertTrain",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return Ok(new { message = "Insert success" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TrainSchedule model)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var parameters = new
        {
            Id = id,
            TrainNo = model.TrainNo,
            Date = model.Date,
            Time = model.Time,
            Gate = model.Gate,
            From = model.FromLocation,
            To = model.ToLocation,
            Remark = model.Remark
        };

        var rowsAffected = await conn.ExecuteAsync(
            "sp_UpdateTrain",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        if (rowsAffected == 0)
            return NotFound(new { message = "Data not found" });

        return Ok(new { message = "Update success" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        var rowsAffected = await conn.ExecuteAsync(
            "sp_DeleteTrain",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );

        if (rowsAffected == 0)
            return NotFound(new { message = "Data not found" });

        return Ok(new { message = "Delete success" });
    }
}