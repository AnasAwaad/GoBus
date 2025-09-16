using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Services.Abstractions;
using Shared.DTOs.Bus;

namespace Services;
public class BusService(IUnitOfWork unitOfWork,IMapper mapper) : IBusService
{

    public async Task<IEnumerable<BusDto>> GetAllBusesAsync()
    {
        var buses = await unitOfWork.GetRepository<Bus, int>().GetAllAsync();

        return mapper.Map<IEnumerable<BusDto>>(buses);
    }

    public async Task<BusDto> CreateBusAsync(BusDto bus)
    {
        var busEntity = mapper.Map<Bus>(bus);

        await unitOfWork.GetRepository<Bus, int>().AddAsync(busEntity);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<BusDto>(busEntity);
    }

    public async Task<bool> DeleteBusAsync(int id)
    {
        var repo = unitOfWork.GetRepository<Bus, int>();
        var bus = await repo.GetByIdAsync(id);

        if(bus is null)
            return false;

        repo.Delete(bus);
        return true;
    }
    public Task<BusDto?> GetBusByIdAsync(int id)
    {
        var bus = unitOfWork.GetRepository<Bus, int>().GetByIdAsync(id);
        return mapper.Map<Task<BusDto?>>(bus);
    }

    public async Task<BusDto?> UpdateBusAsync(int id, BusDto bus)
    {
        var existingBus =await unitOfWork.GetRepository<Bus, int>().GetByIdAsync(id);
        if (existingBus is null)
            return null;
        
        mapper.Map(bus, existingBus);

        unitOfWork.GetRepository<Bus, int>().Update(existingBus);
        await unitOfWork.SaveChangesAsync();

        return bus;
    }
}
