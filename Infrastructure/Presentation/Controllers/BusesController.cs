using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.DTOs.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers;

[Route("api/[Controller]")]
[ApiController]
public class BusesController(IServiceManager serviceManager) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BusDto>>> GetAllBuses()
    {
        return Ok(await serviceManager.BusService.GetAllBusesAsync());
    }

}
