using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFarmRepository
{
    Task AddAsync(Farm farm);

    Task<Farm> GetByIdAsync(string farmId);

    Task<List<Farm>> GetAllAsync();

    Task UpdateAsync(Farm farm);

    Task DeleteAsync(string farmId);
}