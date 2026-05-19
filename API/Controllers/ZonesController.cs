using Microsoft.AspNetCore.Mvc;
using Application.WarehouseZones.Commands;
using Application.WarehouseZones.DTOs;
using Application.Core;
using Application.WarehouseZones.Queries;
using Domain;
using MediatR;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZonesController : BaseApiController
    {
        [HttpPost]
        public async Task<ActionResult<Result<string>>> CreateZone([FromBody] WarehouseZoneDto createWarehouseZoneDto)
        {
            Result<string> result = await Mediator.Send(new AddWarehouseZone.Command(createWarehouseZoneDto));
            return HandleResult(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result<string>>> UpdateZone(Guid id, [FromBody] UpdateWarehouseZoneDto warehouseZoneDto)
        {
            Result<string> result = await Mediator.Send(new UpdateZone.Command(id, warehouseZoneDto));
            return HandleResult(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result<WarehouseZoneDto>>> GetZone(Guid id)
        {
            Result<WarehouseZoneDto> result = await Mediator.Send(new GetZoneDetails.Query(id));
            return HandleResult(result);
        }

        [HttpPost("{id}/activate")]
        public async Task<ActionResult<Result<Unit>>> Activate(Guid id)
        {
            Result<Unit> result = await Mediator.Send(new ActiveToggle.Command(id, true));
            return HandleResult(result);
        }
        [HttpPost("{id}/deactivate")]
        public async Task<ActionResult<Result<Unit>>> Deactivate(Guid id)
        {
            Result<Unit> result = await Mediator.Send(new ActiveToggle.Command(id, false));
            return HandleResult(result);
        }
        [HttpGet]
        public async Task<ActionResult<Result<PageList<WarehouseZoneDto>>>> GetActivities([FromQuery] ZoneParams zoneParams)
        {
            Result<PageList<WarehouseZoneDto>> result = await Mediator.Send(new GetZonesList.Query(zoneParams));
            Console.WriteLine("Get activities: " + result);
            return HandleResult(result);
        }
    }
}
