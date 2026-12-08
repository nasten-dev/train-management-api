using System.Data;
using Dapper;
using TrainAPI.Infrastructure;
using TrainAPI.Models;

namespace TrainAPI.Repositories;

public class TrainRepository : ITrainRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TrainRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<TrainSchedule>> GetAsync(string? trainNo, string? from, string? to)
    {
        using var conn = _connectionFactory.CreateConnection();

        return await conn.QueryAsync<TrainSchedule>(
            "sp_GetTrains",
            new { TrainNo = trainNo, From = from, To = to },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<TrainSchedule?> GetByIdAsync(int id)
    {
        using var conn = _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT
                Id,
                TrainNo,
                Date,
                Time,
                Gate,
                FromLocation,
                ToLocation,
                Remark
            FROM TrainSchedules
            WHERE Id = @Id";

        return await conn.QueryFirstOrDefaultAsync<TrainSchedule>(sql, new { Id = id });
    }

    public async Task CreateAsync(TrainSchedule model)
    {
        using var conn = _connectionFactory.CreateConnection();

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
    }

    public async Task<int> UpdateAsync(int id, TrainSchedule model)
    {
        using var conn = _connectionFactory.CreateConnection();

        var parameters = new
        {
            Id = id,
            model.TrainNo,
            model.Date,
            model.Time,
            model.Gate,
            From = model.FromLocation,
            To = model.ToLocation,
            model.Remark
        };

        return await conn.ExecuteAsync(
            "sp_UpdateTrain",
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> DeleteAsync(int id)
    {
        using var conn = _connectionFactory.CreateConnection();

        return await conn.ExecuteAsync(
            "sp_DeleteTrain",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }
}
