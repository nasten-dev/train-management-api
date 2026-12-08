using TrainAPI.Models;
using TrainAPI.Repositories;

namespace TrainAPI.Services;

public class TrainService : ITrainService
{
    private readonly ITrainRepository _repository;

    public TrainService(ITrainRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<TrainSchedule>> GetAsync(string? trainNo, string? from, string? to)
        => _repository.GetAsync(trainNo, from, to);

    public Task<TrainSchedule?> GetByIdAsync(int id)
        => _repository.GetByIdAsync(id);

    public Task CreateAsync(TrainSchedule model)
    {
        // todo: Add business rule (Ex: Checking for duplicate data)
        return _repository.CreateAsync(model);
    }

    public async Task<bool> UpdateAsync(int id, TrainSchedule model)
    {
        // todo: Add business rule
        var rowsAffected = await _repository.UpdateAsync(id, model);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rowsAffected = await _repository.DeleteAsync(id);
        return rowsAffected > 0;
    }
}
