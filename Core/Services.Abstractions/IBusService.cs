using Shared.DTOs.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions;
public interface IBusService
{
    Task<IEnumerable<BusDto>> GetAllBusesAsync();
    Task<BusDto?> GetBusByIdAsync(int id);
    Task<BusDto> CreateBusAsync(BusDto bus);
    Task<BusDto?> UpdateBusAsync(int id, BusDto bus);
    Task<bool> DeleteBusAsync(int id);
}
