using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class InMemoryFarmRepository : IFarmRepository
{
    private readonly List<Farm> farms = new();

    public Task AddAsync(Farm farm)
    {
        farms.Add(farm);
        return Task.CompletedTask;
    }

    public Task<Farm> GetByIdAsync(string farmId)
    {
        Farm farm = farms.FirstOrDefault(x => x.Id == farmId);

        return Task.FromResult(farm);
    }

    public Task<List<Farm>> GetAllAsync()
    {
        return Task.FromResult(new List<Farm>(farms));
    }

    public Task UpdateAsync(Farm farm)
    {
        Farm existingFarm =
            farms.FirstOrDefault(x => x.Id == farm.Id);

        if (existingFarm != null)
        {
            int index = farms.IndexOf(existingFarm);

            farms[index] = farm;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(string farmId)
    {
        farms.RemoveAll(x => x.Id == farmId);

        return Task.CompletedTask;
    }
}