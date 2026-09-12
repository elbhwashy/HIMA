using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FarmService
{
    private readonly IFarmRepository repository;

    public FarmService(IFarmRepository repository)
    {
        this.repository = repository;
    }

    public async Task<Farm> CreateFarmAsync(CreateFarmRequest request)
    {
        ValidateCreateRequest(request);

        Farm farm = new Farm
        {
            Id = Guid.NewGuid().ToString("N"),

            OrganizationId = request.OrganizationId,

            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),

            Location = new FarmLocation
            {
                Country = request.Country?.Trim(),
                City = request.City?.Trim(),
                Address = request.Address?.Trim()
            },

            Area = request.Area,
            AreaUnit = request.AreaUnit,

            Status = FarmStatus.Active,

            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(farm);

        return farm;
    }

    public Task<List<Farm>> GetFarmsAsync()
    {
        return repository.GetAllAsync();
    }

    public Task<Farm> GetFarmAsync(string farmId)
    {
        return repository.GetByIdAsync(farmId);
    }

    private void ValidateCreateRequest(CreateFarmRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new Exception("Farm name is required.");

        if (request.Area < 0)
            throw new Exception("Farm area cannot be negative.");
    }
}